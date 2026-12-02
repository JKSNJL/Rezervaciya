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