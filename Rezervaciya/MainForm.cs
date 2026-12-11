using System;
using System.Windows.Forms;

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
            await LoadProfile();
            await LoadRecordsGrid();
        }

        // 👇 1. Загрузка профиля (приветствие)
        private async System.Threading.Tasks.Task LoadProfile()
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

        // 👇 2. Загрузка таблицы заявок
        private async System.Threading.Tasks.Task LoadRecordsGrid()
        {
            try
            {
                var records = await _webConnect.GetUserRecordsDisplayAsync();
                dataGridView1.DataSource = records;
                SetupGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заявок: " + ex.Message);
            }
        }

        // 👇 3. Открытие RecordForm и обновление таблицы после её закрытия
        private async void addRecordBtn_Click(object sender, EventArgs e)
        {
            // Открываем форму модально
            using (var recordForm = new RecordForm(_webConnect))
            {
                recordForm.ShowDialog(this);
            } // Ждем, пока форма закроется

            // Как только форма закрылась, обновляем таблицу
            await LoadRecordsGrid();
        }

        private void SetupGrid()
        {
            if (dataGridView1.Columns["Id"] != null) dataGridView1.Columns["Id"].Visible = false;
            if (dataGridView1.Columns["Date"] != null) dataGridView1.Columns["Date"].HeaderText = "Дата";
            if (dataGridView1.Columns["Time"] != null) dataGridView1.Columns["Time"].HeaderText = "Время";
            if (dataGridView1.Columns["Building"] != null) dataGridView1.Columns["Building"].HeaderText = "Корпус";
            if (dataGridView1.Columns["Auditorium"] != null) dataGridView1.Columns["Auditorium"].HeaderText = "Аудитория";
            if (dataGridView1.Columns["Equipment"] != null) dataGridView1.Columns["Equipment"].HeaderText = "Оборудование";
            if (dataGridView1.Columns["Status"] != null) dataGridView1.Columns["Status"].HeaderText = "Статус";

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void EraseAuthDataBtn_Click(object sender, EventArgs e)
        {
            _webConnect.Logout();
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }
    }
}