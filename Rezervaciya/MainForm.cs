namespace Rezervaciya
{
    public partial class MainForm : Form
    {
        private readonly WebConnect _webConnect;

        public MainForm(WebConnect webConnect)
        {
            InitializeComponent();
            _webConnect = webConnect;
            this.Load += MainForm_Load;

        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                var profile = await _webConnect.GetUserProfileAsync();

                nameLabel.Text = profile != null && !string.IsNullOrEmpty(profile.Email)
                    ? $"Привет, {profile.Email.Split('@')[0]}!"
                    : "Привет, пользователь!";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки профиля: " + ex.Message);
            }
        }

        private void EraseAuthDataBtn_Click(object sender, EventArgs e)
        {
            _webConnect.Logout();
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }
    }
}