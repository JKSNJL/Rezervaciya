using System;
using System.Windows.Forms;

namespace Rezervaciya
{
    public class AppContext : ApplicationContext
    {
        private readonly WebConnect _webConnect;
        public AppContext()
        {
            _webConnect = new WebConnect();

            Application.Idle += OnIdle;
        }

        private async void OnIdle(object sender, EventArgs e)
        {
            Application.Idle -= OnIdle;

            if (await _webConnect.tryAutoLoginAsync())
                ShowMainForm();
            else
                ShowLoginForm();
        }

        private void ShowLoginForm()
        {
            var loginForm = new LoginForm(_webConnect);

            loginForm.FormClosed += (sender, e) =>
            {
                if (loginForm.DialogResult == DialogResult.OK)
                    ShowMainForm();
                else
                    ExitThread();   
            };

            this.MainForm = loginForm;
            loginForm.Show();
        }

        private void ShowMainForm()
        {
            var mainForm = new MainForm(_webConnect);

            mainForm.FormClosed += (sender, e) =>
            {
                if (mainForm.DialogResult == DialogResult.Retry)
                    ShowLoginForm(); 
                else
                    ExitThread();   
            };

            this.MainForm = mainForm;
            mainForm.Show();
        }
    }
}