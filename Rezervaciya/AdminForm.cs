using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rezervaciya
{
    public partial class AdminForm : Form
    {
        private readonly WebConnect _webConnect;
        private List<Building> _buildings;
        private List<Auditorium> _currentAuditoriums;
        private List<TimeSlot> _timeSlots;
        private List<Equipment> _equipments;
        private Dictionary<string, string> _users;

        public AdminForm(WebConnect webConnect)
        {
            InitializeComponent();
            _webConnect = webConnect!;

            this.Load += AdminForm_Load;

            buildingCB.SelectedIndexChanged += BuildingCB_SelectedIndexChanged;
            dataGridView1.CellContentClick += DataGridView1_CellContentClick;
            addRecordBtn.Click += AddRecordBtn_Click;
            logoutBtn.Click += LogoutBtn_Click;
        }

        private async void AdminForm_Load(object sender, EventArgs e)
        {
            await LoadReferences();
            SetupGridColumns();
            await LoadRecords();
            requestsGrid.CellContentClick += RequestsGrid_CellContentClick;
            await LoadRequests();
        }

        private async Task LoadReferences()
        {
            _timeSlots = await _webConnect.Data.GetCollectionAsync<TimeSlot>("TimeSlots");
            _buildings = await _webConnect.Data.GetCollectionAsync<Building>("Buildings");
            _equipments = await _webConnect.Data.GetCollectionAsync<Equipment>("Equipment");
            _users = await _webConnect.Data.GetAllUsersAsync();

            buildingCB.DataSource = _buildings;
            buildingCB.DisplayMember = "Name";
            buildingCB.ValueMember = "Id";

            timeSlotCB.DataSource = _timeSlots;
            timeSlotCB.DisplayMember = "TimeRange";
            timeSlotCB.ValueMember = "Id";

            equipmentCB.DataSource = _equipments;
            equipmentCB.DisplayMember = "Name";
            equipmentCB.ValueMember = "Id";

            userCB.DataSource = _users.ToList();
            userCB.DisplayMember = "Value";
            userCB.ValueMember = "Key";
        }

        private async void BuildingCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (buildingCB.SelectedItem is Building selected)
            {
                _currentAuditoriums = await _webConnect.Data.GetAuditoriumsByBuildingAsync(selected.Id);
                auditoriumCB.DataSource = _currentAuditoriums;
                auditoriumCB.DisplayMember = "Name";
                auditoriumCB.ValueMember = "Id";
            }
        }

        private async Task LoadRecords()
        {
            var records = await _webConnect.Data.GetAllRecordsDisplayAsync();
            dataGridView1.DataSource = records;
        }

        private void SetupGridColumns()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Date", HeaderText = "Дата", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Time", HeaderText = "Время", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Building", HeaderText = "Корпус", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Auditorium", HeaderText = "Аудитория", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Equipment", HeaderText = "Оборудование", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UserEmail", HeaderText = "Пользователь", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            dataGridView1.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "DeleteButton",
                HeaderText = "Действие",
                Text = "Удалить",
                UseColumnTextForButtonValue = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FlatStyle = FlatStyle.Flat
            });
        }

        private async void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.Columns[e.ColumnIndex].Name != "DeleteButton") return;

            var record = dataGridView1.Rows[e.RowIndex].DataBoundItem as RecordDisplay;
            if (record == null) return;

            var result = MessageBox.Show($"Удалить заявку пользователя {record.UserEmail} на {record.Date}?",
                "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            bool success = await _webConnect.Data.DeleteRecordAsync(record.Id);
            if (success)
            {
                MessageBox.Show("Заявка удалена.");
                await LoadRecords();
            }
            else
            {
                MessageBox.Show(_webConnect.Data.LastErrorMessage);
            }
        }

        private async void AddRecordBtn_Click(object sender, EventArgs e)
        {
            if (userCB.SelectedValue == null || buildingCB.SelectedValue == null ||
                auditoriumCB.SelectedValue == null || timeSlotCB.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedUserId = userCB.SelectedValue.ToString();
            string selectedUserEmail = userCB.Text;

            var newRecord = new Record
            {
                Date = dateTimePicker1.Value.ToString("yyyy-MM-dd"),
                BuildingId = buildingCB.SelectedValue.ToString(),
                AuditoriumId = auditoriumCB.SelectedValue.ToString(),
                TimeSlotId = timeSlotCB.SelectedValue.ToString(),
                EquipmentId = equipmentCB.SelectedValue?.ToString() ?? ""
            };

            bool success = await _webConnect.Data.CreateRecordForUserAsync(newRecord, selectedUserId);

            if (success)
            {
                MessageBox.Show($"Заявка успешно создана для пользователя {selectedUserEmail}!");
                await LoadRecords();
            }
            else
            {
                MessageBox.Show(_webConnect.Data.LastErrorMessage, "Ошибка");
            }
        }

        private async Task LoadRequests()
        {
            var requests = await _webConnect.Data.GetAllRequestsDisplayAsync();
            requestsGrid.DataSource = requests;
            SetupRequestsGrid();
        }

        private void SetupRequestsGrid()
        {
            requestsGrid.AutoGenerateColumns = false;
            requestsGrid.AllowUserToAddRows = false;
            requestsGrid.Columns.Clear();

            requestsGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FromUserEmail", HeaderText = "Кто просит", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            requestsGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Date", HeaderText = "Дата", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            requestsGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Time", HeaderText = "Время", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            requestsGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Auditorium", HeaderText = "Аудитория", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            requestsGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Equipment", HeaderText = "Оборудование", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            requestsGrid.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "ApproveButton",
                HeaderText = "Одобрить",
                Text = "Одобрить",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat
            });

            requestsGrid.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "RejectButton",
                HeaderText = "Отклонить",
                Text = "Отклонить",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat
            });
        }

        private async void RequestsGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var request = requestsGrid.Rows[e.RowIndex].DataBoundItem as RequestDisplay;
            if (request == null) return;

            string colName = requestsGrid.Columns[e.ColumnIndex].Name;

            if (colName == "ApproveButton")
            {
                var result = MessageBox.Show($"Одобрить запрос от {request.FromUserEmail}?", "Одобрение", MessageBoxButtons.YesNo);
                if (result != DialogResult.Yes) return;

                bool success = await _webConnect.Data.ApproveRequestAsync(request);
                if (success)
                {
                    MessageBox.Show("Запрос одобрен! Заявка переоформлена.");
                    await LoadRequests();
                    await LoadRecords();
                }
                else MessageBox.Show(_webConnect.Data.LastErrorMessage);
            }
            else if (colName == "RejectButton")
            {
                var result = MessageBox.Show($"Отклонить запрос от {request.FromUserEmail}?", "Отклонение", MessageBoxButtons.YesNo);
                if (result != DialogResult.Yes) return;

                bool success = await _webConnect.Data.RejectRequestAsync(request.Id);
                if (success)
                {
                    MessageBox.Show("Запрос отклонен.");
                    await LoadRequests();
                }
                else MessageBox.Show(_webConnect.Data.LastErrorMessage);
            }
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            _webConnect.Auth.Logout();
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен быть не менее 6 символов.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string uid = await _webConnect.Auth.RegisterAsync(login, password);
                if (string.IsNullOrEmpty(uid))
                {
                    MessageBox.Show("Не удалось создать аккаунт.");
                    return;
                }

                string email = $"{login}@rezervaciya.local";
                bool saved = await _webConnect.Data.SaveUserProfileAsync(uid, email);

                if (saved)
                {
                    MessageBox.Show($"Пользователь {login} успешно зарегистрирован!");
                    txtLogin.Clear();
                    txtPassword.Clear();

                    await LoadReferences();
                }
                else
                {
                    MessageBox.Show("Аккаунт создан, но не удалось сохранить профиль: " + _webConnect.Data.LastErrorMessage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка регистрации", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}