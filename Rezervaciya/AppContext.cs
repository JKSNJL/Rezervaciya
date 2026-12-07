using Microsoft.Extensions.Configuration;

namespace Rezervaciya
{
    //нужен для управления стартом приложения и сменой форм (ВАЖНО входная точка)
    public class AppContext : ApplicationContext
    {
        private readonly WebConnect _webConnect;

        //конструктор с конфигом
        public AppContext()
        {
            //>>>
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration config = builder.Build();

            var settings = config.GetSection("Firebase").Get<FirebaseSettings>();
            //<<<

            _webConnect = new WebConnect(settings);
            Application.Idle += OnIdle;
        }

        //автовход
        private async void OnIdle(object sender, EventArgs e)
        {
            Application.Idle -= OnIdle;

            if (await _webConnect.TryAutoLoginAsync())
                ShowForm(new MainForm(_webConnect));
            else
                ShowForm(new LoginForm(_webConnect));
        }

        private void ShowForm(Form form)
        {
            form.FormClosed += (sender, e) =>
            {
                switch (form.DialogResult)
                {
                    case DialogResult.OK:
                        ShowForm(new MainForm(_webConnect));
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