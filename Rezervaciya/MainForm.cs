namespace Rezervaciya
{
    public partial class MainForm : Form
    {
        private readonly IDataService _dataService;
        private readonly IAuthService _authService;

        public MainForm(IDataService dataService, IAuthService authService)
        {
            InitializeComponent();
            _dataService = dataService;
            _authService = authService;

            this.Load += MainForm_Load!;
            dataGridView1.CellContentClick += DataGridView1_CellContentClick!;
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await LoadProfile();
            await LoadRecordsGrid();
        }

        private async Task LoadProfile()
        {
            try
            {
                var profile = await _dataService.GetUserProfileAsync();
                nameLabel.Text = profile != null && !string.IsNullOrEmpty(profile.Email)
                    ? $"Привет, {profile.Email.Split('@')[0]}!" : "Привет, пользователь!";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки профиля: " + ex.Message);
            }
        }

        private async Task LoadRecordsGrid()
        {
            try
            {
                dataGridView1.DataSource = null;
                var records = await _dataService.GetUserRecordsDisplayAsync();

                SetupGridForButtons();
                dataGridView1.DataSource = records;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заявок: " + ex.Message);
            }
        }

        private void SetupGridForButtons()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Date", HeaderText = "Дата", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Time", HeaderText = "Время", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Building", HeaderText = "Корпус", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Auditorium", HeaderText = "Аудитория", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Equipment", HeaderText = "Оборудование", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            dataGridView1.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "CancelButton",
                HeaderText = "Действие",
                DataPropertyName = "ActionText",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FlatStyle = FlatStyle.Flat
            });
        }

        private async void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.Columns[e.ColumnIndex].Name != "CancelButton") return;

            var record = dataGridView1.Rows[e.RowIndex].DataBoundItem as RecordDisplay;
            if (record == null) return;

            var result = MessageBox.Show($"Вы уверены, что хотите удалить заявку на {record.Date}?",
                "Удаление заявки", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            bool success = await _dataService.DeleteRecordAsync(record.Id);
            if (success)
            {
                MessageBox.Show("Заявка удалена.");
                await LoadRecordsGrid();
            }
            else
            {
                MessageBox.Show(_dataService.LastErrorMessage, "Ошибка");
            }
        }

        private async void AddRecordBtn_Click(object sender, EventArgs e)
        {
            using (var recordForm = new RecordForm(_dataService, _authService))
            {
                recordForm.ShowDialog(this);
            }

            await LoadRecordsGrid();
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            _authService.Logout();
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }
    }
}