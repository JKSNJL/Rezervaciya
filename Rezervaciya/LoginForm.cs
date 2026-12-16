namespace Rezervaciya
{
    public partial class LoginForm : Form
    {
        private readonly IAuthService _authService;

        public LoginForm(IAuthService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        private async void LoginBtn_Click(object sender, EventArgs e)
        {
            try
            {
                bool isSuccess = await _authService.CheckLoginAndPasswordAsync(
                    loginField.Text.Trim(),
                    passwordField.Text
                );

                if (isSuccess)
                {
                    if (!checkBox1.Checked)
                        _authService.ClearDiskSession();

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }
    }
}