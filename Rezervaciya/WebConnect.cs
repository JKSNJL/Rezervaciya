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

        public string LastErrorMessage { get; private set; } = "";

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
            catch (Exception ex)
            {
                LastErrorMessage = "Ошибка загрузки профиля: " + ex.Message;
                return null;
            }
        }

        #endregion

        #region Data Methods

        public async Task<List<TimeSlot>> GetTimeSlotsAsync()
        {
            if (_dbClient == null) return new List<TimeSlot>();
            try
            {
                var items = await _dbClient.Child("TimeSlots").OnceAsync<TimeSlot>();
                var list = new List<TimeSlot>();
                foreach (var item in items)
                {
                    var slot = item.Object;
                    slot.Id = item.Key;
                    list.Add(slot);
                }
                return list.OrderBy(s => s.Order).ToList();
            }
            catch (Exception ex)
            {
                LastErrorMessage = "Ошибка загрузки времени: " + ex.Message;
                return new List<TimeSlot>();
            }
        }

        public async Task<List<Equipment>> GetEquipmentAsync()
        {
            if (_dbClient == null) return new List<Equipment>();
            try
            {
                var items = await _dbClient.Child("Equipment").OnceAsync<Equipment>();
                return items.Select(x => { x.Object.Id = x.Key; return x.Object; }).ToList();
            }
            catch (Exception ex)
            {
                LastErrorMessage = "Ошибка загрузки оборудования: " + ex.Message;
                return new List<Equipment>();
            }
        }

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
                var eqTask = _dbClient.Child("Equipment").OnceAsync<Equipment>(); 

                await Task.WhenAll(timeTask, buildTask, audTask, eqTask);

                var times = timeTask.Result.ToDictionary(x => x.Key, x => x.Object);
                var builds = buildTask.Result.ToDictionary(x => x.Key, x => x.Object);
                var auds = audTask.Result.ToDictionary(x => x.Key, x => x.Object);
                var eqs = eqTask.Result.ToDictionary(x => x.Key, x => x.Object); 

                var result = new List<RecordDisplay>();
                foreach (var item in recordItems)
                {
                    var rec = item.Object;
                    rec.Id = item.Key; 

                    times.TryGetValue(rec.TimeSlotId ?? "", out var time);
                    builds.TryGetValue(rec.BuildingId ?? "", out var build);
                    auds.TryGetValue(rec.AuditoriumId ?? "", out var aud);
                    eqs.TryGetValue(rec.EquipmentId ?? "", out var eq); 

                    result.Add(new RecordDisplay(rec, time, build, aud, eq));
                }

                return result.Where(r => r.Status == "Active").OrderByDescending(r => r.Date).ToList();
            }
            catch (Exception ex)
            {
                LastErrorMessage = "Ошибка загрузки заявок: " + ex.Message;
                return new List<RecordDisplay>();
            }
        }

        public async Task<List<Building>> GetBuildingsAsync()
        {
            if (_dbClient == null) return new List<Building>();
            try
            {
                var items = await _dbClient.Child("Buildings").OnceAsync<Building>();
                return items.Select(x => { x.Object.Id = x.Key; return x.Object; }).ToList();
            }
            catch (Exception ex)
            {
                LastErrorMessage = "Ошибка загрузки корпусов: " + ex.Message;
                return new List<Building>();
            }
        }

        public async Task<List<Auditorium>> GetAuditoriumsByBuildingAsync(string buildingId)
        {
            if (_dbClient == null) return new List<Auditorium>();
            try
            {
                var building = await _dbClient.Child("Buildings").Child(buildingId).OnceSingleAsync<Building>();
                if (building?.AuditoriumsIds == null) return new List<Auditorium>();

                var auds = new List<Auditorium>();
                foreach (var id in building.AuditoriumsIds.Keys)
                {
                    var aud = await _dbClient.Child("Auditoriums").Child(id).OnceSingleAsync<Auditorium>();
                    if (aud != null)
                    {
                        aud.Id = id;
                        auds.Add(aud);
                    }
                }
                return auds;
            }
            catch (Exception ex)
            {
                LastErrorMessage = "Ошибка загрузки аудиторий: " + ex.Message;
                return new List<Auditorium>();
            }
        }

        public async Task<List<Record>> GetRecordsForDateAsync(string date, string buildingId)
        {
            if (_dbClient == null) return new List<Record>();
            try
            {
                var allRecords = await _dbClient.Child("Records").OnceAsync<Record>();
                return allRecords
                    .Select(x => { x.Object.Id = x.Key; return x.Object; })
                    .Where(r => r.Date == date && r.BuildingId == buildingId && r.Status == "Active")
                    .ToList();
            }
            catch (Exception ex)
            {
                LastErrorMessage = "Ошибка загрузки записей: " + ex.Message;
                return new List<Record>();
            }
        }

        public async Task<bool> CreateRecordAsync(Record record)
        {
            if (_dbClient == null) return false;
            try
            {
                record.UserId = UserUid;
                record.Status = "Active";
                await _dbClient.Child("Records").PostAsync(record);
                return true;
            }
            catch (Exception ex)
            {
                LastErrorMessage = "Ошибка создания заявки: " + ex.Message;
                return false;
            }
        }

        public async Task<bool> CancelRecordAsync(string recordId)
        {
            if (_dbClient == null) return false;
            try
            {
                await _dbClient.Child("Records").Child(recordId).Child("Status").PutAsync("Cancelled");
                return true;
            }
            catch (Exception ex)
            {
                LastErrorMessage = "Ошибка отмены заявки: " + ex.Message;
                return false;
            }
        }

        #endregion
    }
}