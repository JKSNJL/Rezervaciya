using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Auth.Repository;
using Firebase.Database;
using Firebase.Database.Query;
using System;
using System.Threading.Tasks;

namespace Rezervaciya
{
    public class WebConnect
    {
        private readonly FirebaseAuthClient _authClient;
        private readonly string _databaseUrl;
        private FirebaseClient _dbClient;

        public class UserProfile
        {
            public string Email { get; set; }
        }

        public WebConnect()
        {
            string apiKey = "AIzaSyDvsNIARZE1rUQaes1tjuREjBsW7G1Q90c";
            string authDomain = "rezervaciya.firebaseapp.com";
            _databaseUrl = "https://rezervaciya-default-rtdb.firebaseio.com/";

            var config = new FirebaseAuthConfig
            {
                ApiKey = apiKey,
                AuthDomain = authDomain,
                Providers = new FirebaseAuthProvider[] { new EmailProvider() },
                UserRepository = new FileUserRepository("RezervaciyaApp")
            };

            _authClient = new FirebaseAuthClient(config);
        }

        public string CurrentUserEmail => _authClient.User?.Info?.Email;

        public string UserUid => _authClient.User?.Uid;

        //инит бдшки
        private void InitDbClient(string idToken)
        {
            _dbClient = new FirebaseClient(_databaseUrl, new FirebaseOptions
            {
                AuthTokenAsyncFactory = () => Task.FromResult(idToken)
            });
        }

        //стирает файл для автовхода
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

        #region async Task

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
                //этот костыль здесь из-за того что в стоке firebase только почты принемает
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
            if (_dbClient == null || string.IsNullOrEmpty(UserUid))
                return null;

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
            catch
            {
                return null;
            }
        }
        
        #endregion
    }
}