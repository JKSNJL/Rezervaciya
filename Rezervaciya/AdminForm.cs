namespace Rezervaciya
{
    public partial class AdminForm : Form
    {
        private readonly IAdminService _adminService;
        private readonly IAuthService _authService;

        private AdminReferences _refs;
        private List<RecordDisplay> _allRecords;
        private RecordFilter _currentFilter = new RecordFilter();

        public AdminForm(IAdminService adminService, IAuthService authService)
        {
            InitializeComponent();
            _adminService = adminService;
            _authService = authService;

            this.Load += AdminForm_Load;

            filterBuildingCB.SelectedIndexChanged += FilterBuildingCB_SelectedIndexChanged;
            filterAuditoriumCB.SelectedIndexChanged += Filter_Changed;
            filterTimeSlotCB.SelectedIndexChanged += Filter_Changed;
            filterEquipmentCB.SelectedIndexChanged += Filter_Changed;
            filterUserCB.SelectedIndexChanged += Filter_Changed;
            filterDatePicker.ValueChanged += Filter_Changed;

            dataGridView1.CellContentClick += DataGridView1_CellContentClick;
            requestsGrid.CellContentClick += RequestsGrid_CellContentClick;
            logoutBtn.Click += LogoutBtn_Click;
            btnRegister.Click += BtnRegister_Click;
        }

        private async void AdminForm_Load(object sender, EventArgs e)
        {
            _refs = await _adminService.GetReferencesAsync();
            SetupGridColumns();
            SetupRequestsGrid();
            FillComboBoxes();
            await LoadRecords();
            await LoadRequests();
        }

        private void FillComboBoxes()
        {
            var buildingsFilter = new List<Building> { new Building { Id = "", Name = "Все корпуса" } };
            buildingsFilter.AddRange(_refs.Buildings);
            filterBuildingCB.DataSource = buildingsFilter;
            filterBuildingCB.DisplayMember = "Name";
            filterBuildingCB.ValueMember = "Id";

            var usersFilter = new Dictionary<string, string> { { "", "Все пользователи" } };
            foreach (var u in _refs.Users) usersFilter[u.Key] = u.Value;
            filterUserCB.DataSource = usersFilter.ToList();
            filterUserCB.DisplayMember = "Value";
            filterUserCB.ValueMember = "Key";

            var timesFilter = new List<TimeSlot> { new TimeSlot { Id = "", TimeRange = "Все время" } };
            timesFilter.AddRange(_refs.TimeSlots);
            filterTimeSlotCB.DataSource = timesFilter;
            filterTimeSlotCB.DisplayMember = "TimeRange";
            filterTimeSlotCB.ValueMember = "Id";

            var eqFilter = new List<Equipment> { new Equipment { Id = "", Name = "Все оборудование" } };
            eqFilter.AddRange(_refs.Equipments);
            filterEquipmentCB.DataSource = eqFilter;
            filterEquipmentCB.DisplayMember = "Name";
            filterEquipmentCB.ValueMember = "Id";

            FillAuditoriumsFilter("");
        }

        private void FillAuditoriumsFilter(string buildingId)
        {
            var auds = new List<Auditorium> { new Auditorium { Id = "", Name = "Все аудитории" } };
            var source = _refs.Auditoriums;

            if (!string.IsNullOrEmpty(buildingId))
            {
                var building = _refs.Buildings.FirstOrDefault(b => b.Id == buildingId);
                if (building?.AuditoriumsIds != null)
                    source = source.Where(a => building.AuditoriumsIds.ContainsKey(a.Id)).ToList();
            }

            auds.AddRange(source);
            filterAuditoriumCB.DataSource = auds;
            filterAuditoriumCB.DisplayMember = "Name";
            filterAuditoriumCB.ValueMember = "Id";
        }

        private async void FilterBuildingCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            string buildingId = filterBuildingCB.SelectedValue?.ToString() ?? "";
            FillAuditoriumsFilter(buildingId);
            await ApplyFilters();
        }

        private async void Filter_Changed(object sender, EventArgs e) => await ApplyFilters();

        private async Task LoadRecords()
        {
            _allRecords = await _adminService.GetFilteredRecordsAsync(new RecordFilter());
            dataGridView1.DataSource = _allRecords;
        }

        private async Task ApplyFilters()
        {
            _currentFilter = new RecordFilter
            {
                BuildingName = GetName(_refs.Buildings, filterBuildingCB, b => b.Id, b => b.Name),
                AuditoriumName = GetName(_refs.Auditoriums, filterAuditoriumCB, a => a.Id, a => a.Name),
                TimeRange = GetName(_refs.TimeSlots, filterTimeSlotCB, t => t.Id, t => t.TimeRange),
                EquipmentName = GetName(_refs.Equipments, filterEquipmentCB, e => e.Id, e => e.Name),
                UserId = filterUserCB.SelectedValue?.ToString() ?? "",
                Date = filterDatePicker.Checked ? filterDatePicker.Value.ToString("yyyy-MM-dd") : null
            };

            var filtered = await _adminService.GetFilteredRecordsAsync(_currentFilter);
            dataGridView1.DataSource = filtered;
        }

        private static string GetName<T>(IEnumerable<T> source, ComboBox combo, Func<T, string> idSelector, Func<T, string> nameSelector)
        {
            string id = combo.SelectedValue?.ToString() ?? "";
            if (string.IsNullOrEmpty(id)) return null;

            var item = source.FirstOrDefault(x => idSelector(x) == id);
            return item != null ? nameSelector(item) : null;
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

            bool success = await _adminService.DeleteRecordAsync(record.Id);
            if (success)
            {
                MessageBox.Show("Заявка удалена.");
                await LoadRecords();
            }
            else
            {
                MessageBox.Show(_adminService.LastErrorMessage);
            }
        }

        private async Task LoadRequests()
        {
            var requests = await _adminService.GetAllRequestsAsync();
            requestsGrid.DataSource = requests;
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

                bool success = await _adminService.ApproveRequestAsync(request);
                if (success)
                {
                    MessageBox.Show("Запрос одобрен! Заявка переоформлена.");
                    await LoadRequests();
                    await LoadRecords();
                }
                else MessageBox.Show(_adminService.LastErrorMessage);
            }
            else if (colName == "RejectButton")
            {
                var result = MessageBox.Show($"Отклонить запрос от {request.FromUserEmail}?", "Отклонение", MessageBoxButtons.YesNo);
                if (result != DialogResult.Yes) return;

                bool success = await _adminService.RejectRequestAsync(request.Id);
                if (success)
                {
                    MessageBox.Show("Запрос отклонен.");
                    await LoadRequests();
                }
                else MessageBox.Show(_adminService.LastErrorMessage);
            }
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            _authService.Logout();
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        private async void BtnRegister_Click(object sender, EventArgs e)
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
                bool success = await _adminService.RegisterUserAsync(login, password);
                if (success)
                {
                    MessageBox.Show($"Пользователь {login} успешно зарегистрирован!");
                    txtLogin.Clear();
                    txtPassword.Clear();

                    _refs = await _adminService.GetReferencesAsync();
                    FillComboBoxes();
                }
                else
                {
                    MessageBox.Show("Не удалось зарегистрировать пользователя: " + _adminService.LastErrorMessage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка регистрации", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}