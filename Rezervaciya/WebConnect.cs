using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Auth.Repository;
using Firebase.Database;
using Firebase.Database.Query;

namespace Rezervaciya
{
    public class FirebaseSettings
    {
        public required string ApiKey { get; set; }
        public required string AuthDomain { get; set; }
        public required string DatabaseUrl { get; set; }
    }

    public class WebConnect
    {
        public IAuthService Auth { get; }
        public IDataService Data { get; }

        public WebConnect(FirebaseSettings settings)
        {
            Auth = new AuthService(settings);

            Data = new DataService(settings, Auth);
        }
    }

    public interface IAuthService
        {
            string CurrentUserEmail { get; }
            string UserUid { get; }
            Task<bool> TryAutoLoginAsync();
            Task<bool> CheckLoginAndPasswordAsync(string login, string password);
            Task<bool> IsUserAdminAsync();
            Task<string> GetIdTokenAsync();
            void Logout();
            void ClearDiskSession();
        }

    public interface IDataService
    {
        string LastErrorMessage { get; }
        Dictionary<string, string> UsersCache { get; }

        Task<UserProfile> GetUserProfileAsync();
        Task<List<T>> GetCollectionAsync<T>(string nodeName) where T : class, new();
        Task<List<RecordDisplay>> GetUserRecordsDisplayAsync();
        Task<List<Auditorium>> GetAuditoriumsByBuildingAsync(string buildingId);
        Task<List<Record>> GetRecordsForDateAsync(string date, string buildingId);
        Task<bool> CreateRecordAsync(Record record);
        Task<bool> DeleteRecordAsync(string recordId);
    }

    public class AuthService : IAuthService
    {
        private readonly FirebaseAuthClient _authClient;

        public AuthService(FirebaseSettings settings)
        {
            var config = new FirebaseAuthConfig
            {
                ApiKey = settings.ApiKey,
                AuthDomain = settings.AuthDomain,
                Providers = [new EmailProvider()],
                UserRepository = new FileUserRepository("RezervaciyaApp")
            };
            _authClient = new FirebaseAuthClient(config);
        }

        public string CurrentUserEmail => _authClient.User.Info.Email!;
        public string UserUid => _authClient.User.Uid!;

        public async Task<string> GetIdTokenAsync()
        {
            if (_authClient.User == null) return null;
            return await _authClient.User.GetIdTokenAsync(true);
        }

        public async Task<bool> TryAutoLoginAsync()
        {
            if (_authClient.User == null) return false;
            try
            {
                await _authClient.User.GetIdTokenAsync(true);
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> CheckLoginAndPasswordAsync(string login, string password)
        {
            try
            {
                string virtualEmail = $"{login}@rezervaciya.local";
                await _authClient.SignInWithEmailAndPasswordAsync(virtualEmail, password);
                return true;
            }
            catch (FirebaseAuthException ex)
            {
                throw new Exception("Ошибка входа: " + ex.Reason);
            }
        }

        public Task<bool> IsUserAdminAsync()
        {
            string email = CurrentUserEmail;
            if (string.IsNullOrEmpty(email)) return Task.FromResult(false);

            // "костыль" для админа
            return Task.FromResult(email.StartsWith("admin", StringComparison.OrdinalIgnoreCase));
        }

        public void ClearDiskSession()
        {
            try { new FileUserRepository("RezervaciyaApp").DeleteUser(); }
            catch { }
        }

        public void Logout() => _authClient.SignOut();
    }

    public class DataService : IDataService
    {
        private readonly FirebaseClient _dbClient;
        private readonly IAuthService _authService;

        public string LastErrorMessage { get; private set; } = "";
        public Dictionary<string, string> UsersCache { get; private set; } = new Dictionary<string, string>();

        public DataService(FirebaseSettings settings, IAuthService authService)
        {
            _authService = authService;
            _dbClient = new FirebaseClient(settings.DatabaseUrl, new FirebaseOptions
            {
                AuthTokenAsyncFactory = () => _authService.GetIdTokenAsync()
            });
        }

        public async Task<UserProfile> GetUserProfileAsync()
        {
            if (string.IsNullOrEmpty(_authService.UserUid)) return null!;
            try
            {
                var profile = await _dbClient.Child("Users").Child(_authService.UserUid).OnceSingleAsync<UserProfile>();
                if (profile == null || string.IsNullOrEmpty(profile.Email))
                {
                    profile = new UserProfile { Email = _authService.CurrentUserEmail };
                    await _dbClient.Child("Users").Child(_authService.UserUid).PutAsync(profile);
                }
                return profile;
            }
            catch (Exception ex)
            {
                LastErrorMessage = "Ошибка загрузки профиля: " + ex.Message;
                return null!;
            }
        }

        public async Task<List<T>> GetCollectionAsync<T>(string nodeName) where T : class, new()
        {
            try
            {
                var items = await _dbClient.Child(nodeName).OnceAsync<T>();
                var list = new List<T>();

                foreach (var item in items)
                {
                    var obj = item.Object;
                    var idProperty = typeof(T).GetProperty("Id");
                    if (idProperty != null && idProperty.CanWrite)
                        idProperty.SetValue(obj, item.Key);
                    list.Add(obj);
                }

                if (typeof(T) == typeof(TimeSlot))
                    return list.OrderBy(x => ((TimeSlot)(object)x).Order).ToList();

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
            if (string.IsNullOrEmpty(_authService.UserUid)) return new List<RecordDisplay>();

            try
            {
                var recordItems = await _dbClient.Child("Records")
                    .OrderBy("UserId").EqualTo(_authService.UserUid).OnceAsync<Record>();

                if (recordItems.Count == 0) return new List<RecordDisplay>();

                var timesTask = GetCollectionAsync<TimeSlot>("TimeSlots");
                var buildsTask = GetCollectionAsync<Building>("Buildings");
                var audsTask = GetCollectionAsync<Auditorium>("Auditoriums");
                var eqsTask = GetCollectionAsync<Equipment>("Equipment");

                await Task.WhenAll(timesTask, buildsTask, audsTask, eqsTask);

                var times = timesTask.Result.ToDictionary(x => x.Id);
                var builds = buildsTask.Result.ToDictionary(x => x.Id);
                var auds = audsTask.Result.ToDictionary(x => x.Id);
                var eqs = eqsTask.Result.ToDictionary(x => x.Id);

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
            try
            {
                var building = await _dbClient.Child("Buildings").Child(buildingId).OnceSingleAsync<Building>();
                if (building?.AuditoriumsIds == null) return new List<Auditorium>();

                var allAuds = await GetCollectionAsync<Auditorium>("Auditoriums");
                return allAuds.Where(a => building.AuditoriumsIds.ContainsKey(a.Id)).ToList();
            }
            catch (Exception ex)
            {
                LastErrorMessage = "Ошибка загрузки аудиторий: " + ex.Message;
                return new List<Auditorium>();
            }
        }

        public async Task<List<Record>> GetRecordsForDateAsync(string date, string buildingId)
        {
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
            try
            {
                record.UserId = _authService.UserUid;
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
    }
}