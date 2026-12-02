using System;
using System.Windows.Forms;

namespace Rezervaciya
{
    public partial class LoginForm : Form
    {
        private readonly WebConnect _webConnect;

        public LoginForm(WebConnect webConnect)
        {
            InitializeComponent();
            passwordField.PasswordChar = '*';
            _webConnect = webConnect;
        }

        private void loadMainForm()
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private async void loginBtn_Click(object sender, EventArgs e)
        {
            try
            {
                bool isSuccess = await _webConnect.checkLoginAndPasswordAsync(
                    loginField.Text.Trim(),
                    passwordField.Text
                );

                if (isSuccess)
                {
                    if (!checkBox1.Checked)
                        _webConnect.clearSavedCredentials();

                    loadMainForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }
    }
}