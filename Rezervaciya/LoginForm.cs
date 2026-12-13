namespace Rezervaciya
{
    public partial class LoginForm : Form
    {
        private readonly WebConnect _webConnect;

        public LoginForm(WebConnect webConnect)
        {
            InitializeComponent();
            _webConnect = webConnect;
        }

        private async void LoginBtn_Click(object sender, EventArgs e)
        {
            try
            {
                bool isSuccess = await _webConnect.Auth.CheckLoginAndPasswordAsync(loginField.Text.Trim(), passwordField.Text);
                if (isSuccess)
                {
                    if (!checkBox1.Checked) _webConnect.Auth.ClearDiskSession();

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка"); }
        }
    }
}