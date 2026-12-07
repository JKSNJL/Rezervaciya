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

            try
            {
                var timeSlots = await _webConnect.GetTimeSlotsAsync();

                // Привязываем данные к DataGridView
                dataGridView1.DataSource = timeSlots;

                // Настройка внешнего вида таблицы (чтобы выглядело аккуратно)
                SetupGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки времени: " + ex.Message);
            }
        }

        private void EraseAuthDataBtn_Click(object sender, EventArgs e)
        {
            _webConnect.Logout();
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        private void SetupGrid()
        {
            // Скрываем технические колонки, которые не нужны пользователю
            if (dataGridView1.Columns["Id"] != null)
                dataGridView1.Columns["Id"].Visible = false;

            if (dataGridView1.Columns["Order"] != null)
                dataGridView1.Columns["Order"].Visible = false;

            if (dataGridView1.Columns["TimeRange"] != null)
                dataGridView1.Columns["TimeRange"].Visible = false; // Скрываем сырой текст

            // Настраиваем заголовок для красивой колонки
            if (dataGridView1.Columns["DisplayTime"] != null)
            {
                dataGridView1.Columns["DisplayTime"].HeaderText = "Время";
                dataGridView1.Columns["DisplayTime"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }
    }
}