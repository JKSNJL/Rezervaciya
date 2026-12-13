using Microsoft.Extensions.Configuration;

namespace Rezervaciya
{
    public class AppContext : ApplicationContext
    {
        private readonly WebConnect _webConnect;

        public AppContext()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration config = builder.Build();
            var settings = config.GetSection("Firebase").Get<FirebaseSettings>();

            _webConnect = new WebConnect(settings!);
            Application.Idle += OnIdle!;
        }

        private async void OnIdle(object sender, EventArgs e)
        {
            Application.Idle -= OnIdle!;

            if (await _webConnect.Auth.TryAutoLoginAsync())
                await OpenFormBasedOnRole();
            else
                ShowForm(new LoginForm(_webConnect));
        }

        private async System.Threading.Tasks.Task OpenFormBasedOnRole()
        {
            try
            {
                bool isAdmin = await _webConnect.Auth.IsUserAdminAsync();

                if (isAdmin)
                    ShowForm(new AdminForm(_webConnect));
                else
                    ShowForm(new MainForm(_webConnect));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка проверки роли:\n" + ex.Message, "Ошибка");
                ShowForm(new LoginForm(_webConnect));
            }
        }

        private void ShowForm(Form form)
        {
            form.FormClosed += async (sender, e) =>
            {
                switch (form.DialogResult)
                {
                    case DialogResult.OK:
                        await OpenFormBasedOnRole();
                        break;

                    case DialogResult.Retry:
                        ShowForm(new LoginForm(_webConnect));
                        break;

                    default:
                        ExitThread();
                        break;
                }
            };

            this.MainForm = form;
            form.Show();
        }
    }
}