namespace Rezervaciya
{
    public partial class MainForm : Form
    {
        private readonly WebConnect _webConnect;

        public MainForm(WebConnect webConnect)
        {
            InitializeComponent();
            _webConnect = webConnect!;
            this.Load += MainForm_Load!;
            dataGridView1.CellContentClick += DataGridView1_CellContentClick!;
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            await LoadProfile();
            await LoadRecordsGrid();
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

            if (result == DialogResult.Yes)
            {
                bool success = await _webConnect.Data.DeleteRecordAsync(record.Id);
                if (success)
                {
                    MessageBox.Show("Заявка удалена.");
                    await LoadRecordsGrid();
                }
                else
                {
                    MessageBox.Show(_webConnect.Data.LastErrorMessage, "Ошибка");
                }
            }
        }

        private async void addRecordBtn_Click(object sender, EventArgs e)
        {
            using (var recordForm = new RecordForm(_webConnect))
                recordForm.ShowDialog(this);

            await LoadRecordsGrid();
        }

        private void EraseAuthDataBtn_Click(object sender, EventArgs e)
        {
            _webConnect.Auth.Logout();
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        private async System.Threading.Tasks.Task LoadProfile()
            {
                try
                {
                    var profile = await _webConnect.Data.GetUserProfileAsync();
                    nameLabel.Text = profile != null && !string.IsNullOrEmpty(profile.Email)
                        ? $"Привет, {profile.Email.Split('@')[0]}!"
                        : "Привет, пользователь!";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки профиля: " + ex.Message);
                }
            }

        private async System.Threading.Tasks.Task LoadRecordsGrid()
        {
            try
            {
                dataGridView1.DataSource = null;
                var records = await _webConnect.Data.GetUserRecordsDisplayAsync();

                SetupGridForButtons();
                dataGridView1.DataSource = records;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заявок: " + ex.Message);
            }
        }
    }
}