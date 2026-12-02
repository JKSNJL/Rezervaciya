using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Database;
using Firebase.Auth.Repository;

namespace Rezervaciya
{ 
    public class WebConnect
    {
        private readonly FirebaseAuthClient _authClient;
        private readonly string _databaseUrl;
        private FirebaseClient _dbClient;

        public WebConnect()
        {
            string apiKey = "AIzaSyDvsNIARZE1rUQaes1tjuREjBsW7G1Q90c";
            string authDomain = "rezervaciya.firebaseapp.com"; 
            _databaseUrl = "https://rezervaciya-default-rtdb.firebaseio.com/";

            var config = new FirebaseAuthConfig
            {
                ApiKey = apiKey,
                AuthDomain = authDomain,
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                },

                UserRepository = new FileUserRepository("RezervaciyaApp")
            };

            _authClient = new FirebaseAuthClient(config);
        }

        public void clearSavedCredentials()
        {
            _authClient.SignOut();
            _dbClient = null;
        }

        public async Task<bool> tryAutoLoginAsync()
        {
            if (_authClient.User != null)
            {
                try
                {
                    var idToken = await _authClient.User.GetIdTokenAsync(true);

                    _dbClient = new FirebaseClient(
                        _databaseUrl,
                        new FirebaseOptions
                        {
                            AuthTokenAsyncFactory = () => Task.FromResult(idToken)
                        });

                    return true;
                }
                catch
                {
                    return false;
                }
            }
            return false;
        }

        public async Task<bool> checkLoginAndPasswordAsync(string login, string password)
        {
            try
            {
                string virtualEmail = $"{login}@rezervaciya.local";

                var userCredential = await _authClient.SignInWithEmailAndPasswordAsync(virtualEmail, password);

                // Получаем токен для доступа к базе данных
                // В 4.x токен достается через userCredential.User.GetIdTokenAsync()
                string idToken = await userCredential.User.GetIdTokenAsync();

                _dbClient = new FirebaseClient(
                    _databaseUrl,
                    new FirebaseOptions
                    {
                        AuthTokenAsyncFactory = () => Task.FromResult(idToken)
                    });

                return true;
            }
            catch (FirebaseAuthException ex)
            {
                throw new Exception("Ошибка входа: " + ex.Reason);
            }
        }

        public async Task registerAsync(string login, string password)
        {
            string virtualEmail = $"{login}@rezervaciya.local";
            await _authClient.CreateUserWithEmailAndPasswordAsync(virtualEmail, password, login);
        }
    }
}