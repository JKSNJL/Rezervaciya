using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Auth.Repository;
using Firebase.Database;
using Firebase.Database.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rezervaciya
{
    public class FirebaseSettings
    {
        public string ApiKey { get; set; }
        public string AuthDomain { get; set; }
        public string DatabaseUrl { get; set; }
    }

    public class WebConnect
    {
        private readonly FirebaseAuthClient _authClient;
        private readonly string _databaseUrl;
        private FirebaseClient _dbClient;

        public WebConnect(FirebaseSettings settings)
        {
            _databaseUrl = settings.DatabaseUrl;

            var config = new FirebaseAuthConfig
            {
                ApiKey = settings.ApiKey,
                AuthDomain = settings.AuthDomain,
                Providers = [new EmailProvider()],
                UserRepository = new FileUserRepository("RezervaciyaApp")
            };

            _authClient = new FirebaseAuthClient(config);
        }

        public string CurrentUserEmail => _authClient.User?.Info?.Email;
        public string UserUid => _authClient.User?.Uid;

        private void InitDbClient(string idToken)
        {
            _dbClient = new FirebaseClient(_databaseUrl, new FirebaseOptions
            {
                AuthTokenAsyncFactory = () => Task.FromResult(idToken)
            });
        }

        public void ClearDiskSession()
        {
            try { new FileUserRepository("RezervaciyaApp").DeleteUser(); }
            catch { }
        }

        public void Logout()
        {
            _authClient.SignOut();
            _dbClient = null;
        }

        #region Auth Methods

        public async Task<bool> TryAutoLoginAsync()
        {
            if (_authClient.User == null) return false;

            try
            {
                string idToken = await _authClient.User.GetIdTokenAsync(true);
                InitDbClient(idToken);
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> CheckLoginAndPasswordAsync(string login, string password)
        {
            try
            {
                string virtualEmail = $"{login}@rezervaciya.local";
                UserCredential userCredential = await _authClient.SignInWithEmailAndPasswordAsync(virtualEmail, password);
                string idToken = await userCredential.User.GetIdTokenAsync();

                InitDbClient(idToken);
                return true;
            }
            catch (FirebaseAuthException ex)
            {
                throw new Exception("Ошибка входа: " + ex.Reason);
            }
        }

        public async Task<UserProfile> GetUserProfileAsync()
        {
            if (_dbClient == null || string.IsNullOrEmpty(UserUid)) return null;

            try
            {
                UserProfile profile = await _dbClient.Child("Users").Child(UserUid).OnceSingleAsync<UserProfile>();

                if (profile == null || string.IsNullOrEmpty(profile.Email))
                {
                    profile = new UserProfile { Email = CurrentUserEmail };
                    await _dbClient.Child("Users").Child(UserUid).PutAsync(profile);
                }
                return profile;
            }
            catch { return null; }
        }

        #endregion

        #region Data Methods

        // загружает заявки текущего пользователя и сразу склеивает их с названиями
        public async Task<List<RecordDisplay>> GetUserRecordsDisplayAsync()
        {
            if (_dbClient == null || string.IsNullOrEmpty(UserUid))
                return new List<RecordDisplay>();

            try
            {
                var recordItems = await _dbClient
                    .Child("Records")
                    .OrderBy("UserId")
                    .EqualTo(UserUid)
                    .OnceAsync<Record>();

                if (recordItems.Count == 0)
                    return new List<RecordDisplay>();

                var timeTask = _dbClient.Child("TimeSlots").OnceAsync<TimeSlot>();
                var buildTask = _dbClient.Child("Buildings").OnceAsync<Building>();
                var audTask = _dbClient.Child("Auditoriums").OnceAsync<Auditorium>();

                await Task.WhenAll(timeTask, buildTask, audTask);

                var times = timeTask.Result.ToDictionary(x => x.Key, x => x.Object);
                var builds = buildTask.Result.ToDictionary(x => x.Key, x => x.Object);
                var auds = audTask.Result.ToDictionary(x => x.Key, x => x.Object);

                var result = new List<RecordDisplay>();
                foreach (var item in recordItems)
                {
                    var rec = item.Object;

                    times.TryGetValue(rec.TimeSlotId ?? "", out var time);
                    builds.TryGetValue(rec.BuildingId ?? "", out var build);
                    auds.TryGetValue(rec.AuditoriumId ?? "", out var aud);

                    result.Add(new RecordDisplay(rec, time, build, aud));
                }

                return result.OrderByDescending(r => r.Date).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Ошибка: " + ex.Message);
                return new List<RecordDisplay>();
            }
        }

        #endregion
    }
}