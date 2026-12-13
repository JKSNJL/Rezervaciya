using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Auth.Repository;
using Firebase.Database;
using Firebase.Database.Query;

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
        public Dictionary<string, string> UsersCache { get; private set; } = new Dictionary<string, string>();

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
            UsersCache.Clear();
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

        //костыль для админа
        public Task<bool> IsUserAdminAsync()
        {
            string email = CurrentUserEmail; 
    
            if (string.IsNullOrEmpty(email))
                return Task.FromResult(false);

            bool isAdmin = email.StartsWith("admin", StringComparison.OrdinalIgnoreCase);

            return Task.FromResult(isAdmin);
        }

        #endregion

        #region Data Methods

        // (Дженерик для полей)
        public async Task<List<T>> GetCollectionAsync<T>(string nodeName) where T : class, new()
        {
            if (_dbClient == null) return new List<T>();

            try
            {
                var items = await _dbClient.Child(nodeName).OnceAsync<T>();
                var list = new List<T>();

                foreach (var item in items)
                {
                    var obj = item.Object;
                    var idProperty = typeof(T).GetProperty("Id");

                    if (idProperty != null && idProperty.CanWrite)
                    {
                        idProperty.SetValue(obj, item.Key);
                    }

                    list.Add(obj);
                }

                if (typeof(T) == typeof(TimeSlot))
                {
                    return list.OrderBy(x => ((TimeSlot)(object)x).Order).ToList();
                }

                return list;
            }
            catch (Exception ex)
            {
                LastErrorMessage = $"Ошибка загрузки узла {nodeName}: " + ex.Message;
                return new List<T>();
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
                if (UsersCache.Count == 0)
                {
                    var users = await _dbClient.Child("Users").OnceAsync<UserProfile>();
                    foreach (var u in users)
                        UsersCache[u.Key] = u.Object.Email;
                }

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

        public async Task<bool> DeleteRecordAsync(string recordId)
        {
            if (_dbClient == null) return false;
            try
            {
                await _dbClient.Child("Records").Child(recordId).DeleteAsync();
                return true;
            }
            catch (Exception ex)
            {
                LastErrorMessage = "Ошибка удаления заявки: " + ex.Message;
                return false;
            }
        }

        #endregion
    }
}