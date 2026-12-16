namespace Rezervaciya
{
    public partial class RecordForm : Form
    {
        private readonly IDataService _dataService;
        private readonly IAuthService _authService;

        private List<Building> _buildings;
        private List<Auditorium> _currentAuditoriums;
        private List<TimeSlot> _timeSlots;
        private List<Record> _existingRecords;
        private List<Equipment> _equipments;

        public RecordForm(IDataService dataService, IAuthService authService)
        {
            InitializeComponent();
            _dataService = dataService;
            _authService = authService;

            this.Load += RecordForm_Load!;

            buildingsCB.SelectedIndexChanged += BuildingsCB_SelectedIndexChanged!;
            auditoriumsCB.SelectedIndexChanged += AuditoriumsCB_SelectedIndexChanged!;
            dateTimePicker1.ValueChanged += DatePicker_ValueChanged!;

            dataGridView1.CellFormatting += DataGridView1_CellFormatting!;
            dataGridView1.CellContentClick += DataGridView1_CellContentClick!;
        }

        private async void RecordForm_Load(object sender, EventArgs e)
        {
            _timeSlots = await _dataService.GetCollectionAsync<TimeSlot>("TimeSlots");
            _buildings = await _dataService.GetCollectionAsync<Building>("Buildings");
            _equipments = await _dataService.GetCollectionAsync<Equipment>("Equipment");

            buildingsCB.DataSource = _buildings;
            buildingsCB.DisplayMember = "Name";
            buildingsCB.ValueMember = "Id";

            equipmentCB.DataSource = _equipments;
            equipmentCB.DisplayMember = "Name";
            equipmentCB.ValueMember = "Id";

            SetupGridColumns();
        }

        private void SetupGridColumns()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TimeText", HeaderText = "Время", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AudText", HeaderText = "Аудитория", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StatusText", HeaderText = "Статус", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            dataGridView1.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "ActionButton",
                HeaderText = "Действие",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FlatStyle = FlatStyle.Flat
            });
        }

        private async void BuildingsCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (buildingsCB.SelectedItem is Building selectedBuilding)
            {
                await LoadAuditoriumsAsync(selectedBuilding.Id);
            }
        }

        private async Task LoadAuditoriumsAsync(string buildingId)
        {
            _currentAuditoriums = await _dataService.GetAuditoriumsByBuildingAsync(buildingId);
            auditoriumsCB.DataSource = _currentAuditoriums;
            auditoriumsCB.DisplayMember = "Name";
            auditoriumsCB.ValueMember = "Id";
        }

        private async void AuditoriumsCB_SelectedIndexChanged(object sender, EventArgs e) => await RefreshGrid();
        private async void DatePicker_ValueChanged(object sender, EventArgs e) => await RefreshGrid();

        private async Task RefreshGrid()
        {
            if (buildingsCB.SelectedItem == null || auditoriumsCB.SelectedItem == null) return;

            string selectedDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string buildingId = ((Building)buildingsCB.SelectedItem).Id;
            var selectedAud = (Auditorium)auditoriumsCB.SelectedItem;

            _existingRecords = await _dataService.GetRecordsForDateAsync(selectedDate, buildingId);

            var displayList = new List<SlotDisplay>();

            foreach (var time in _timeSlots)
            {
                var existing = _existingRecords.FirstOrDefault(r => r.AuditoriumId == selectedAud.Id && r.TimeSlotId == time.Id);

                string email = "";
                if (existing != null && _dataService.UsersCache.ContainsKey(existing.UserId))
                {
                    email = _dataService.UsersCache[existing.UserId];
                }

                displayList.Add(new SlotDisplay(time, selectedAud, existing, email));
            }

            dataGridView1.DataSource = displayList;
            UpdateRowColors();
        }

        private void UpdateRowColors()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.DataBoundItem is SlotDisplay slot)
                {
                    row.DefaultCellStyle.BackColor = slot.IsFree ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightCoral;
                }
            }
        }

        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "ActionButton" && e.RowIndex >= 0)
            {
                var slot = dataGridView1.Rows[e.RowIndex].DataBoundItem as SlotDisplay;
                if (slot == null) return;

                bool isMyRecord = slot.OriginalRecord?.UserId == _authService.UserUid;

                if (slot.IsFree)
                    e.Value = "Забронировать";
                else if (isMyRecord)
                    e.Value = "Отменить";
                else
                    e.Value = "Запросить";

                var cell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];
                cell.Style.BackColor = slot.IsFree ? System.Drawing.Color.Green : (isMyRecord ? System.Drawing.Color.DarkRed : System.Drawing.Color.Orange);
                cell.Style.ForeColor = System.Drawing.Color.White;
                cell.Style.SelectionBackColor = slot.IsFree ? System.Drawing.Color.Green : (isMyRecord ? System.Drawing.Color.DarkRed : System.Drawing.Color.Orange);
            }
        }

        private async void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.Columns[e.ColumnIndex].Name != "ActionButton") return;

            var slot = dataGridView1.Rows[e.RowIndex].DataBoundItem as SlotDisplay;
            if (slot == null) return;

            if (slot.IsFree)
                await BookSlotAsync(slot);
            else if (slot.OriginalRecord.UserId == _authService.UserUid)
                await CancelBookingAsync(slot);
            else
                await RequestBookingAsync(slot);
        }

        private async Task BookSlotAsync(SlotDisplay slot)
        {
            var result = MessageBox.Show(
                $"Забронировать {slot.AudText} на {slot.TimeText} ({dateTimePicker1.Value:dd.MM.yyyy})?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            var newRecord = new Record
            {
                Date = dateTimePicker1.Value.ToString("yyyy-MM-dd"),
                BuildingId = ((Building)buildingsCB.SelectedItem).Id,
                AuditoriumId = slot.AuditoriumId,
                TimeSlotId = slot.TimeSlotId,
                EquipmentId = equipmentCB.SelectedValue?.ToString() ?? ""
            };

            bool success = await _dataService.CreateRecordAsync(newRecord);

            if (success)
            {
                MessageBox.Show("Заявка успешно создана!");
                await RefreshGrid();
            }
            else
            {
                MessageBox.Show(_dataService.LastErrorMessage, "Ошибка");
            }
        }

        private async Task CancelBookingAsync(SlotDisplay slot)
        {
            if (slot.OriginalRecord == null)
            {
                MessageBox.Show("Ошибка: Данные о заявке не найдены.", "Ошибка");
                return;
            }

            if (slot.OriginalRecord.UserId != _authService.UserUid)
            {
                MessageBox.Show("Вы можете отменять только свои заявки!", "Доступ запрещен", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите отменить заявку на {slot.TimeText}?",
                "Отмена", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            bool success = await _dataService.DeleteRecordAsync(slot.OriginalRecord.Id);

            if (success)
            {
                MessageBox.Show("Заявка успешно отменена!");
                await RefreshGrid();
            }
            else
            {
                MessageBox.Show("Не удалось отменить заявку. Ошибка: " + _dataService.LastErrorMessage, "Ошибка");
            }
        }

        private async Task RequestBookingAsync(SlotDisplay slot)
        {
            if (slot.OriginalRecord == null) return;

            var result = MessageBox.Show($"Запросить аудиторию {slot.AudText} на {slot.TimeText}?",
                "Запрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            var request = new Request
            {
                TargetRecordId = slot.OriginalRecord.Id,
                Date = dateTimePicker1.Value.ToString("yyyy-MM-dd"),
                BuildingId = ((Building)buildingsCB.SelectedItem).Id,
                AuditoriumId = slot.AuditoriumId,
                TimeSlotId = slot.TimeSlotId,
                EquipmentId = equipmentCB.SelectedValue?.ToString() ?? ""
            };

            bool success = await _dataService.CreateRequestAsync(request);
            if (success)
            {
                MessageBox.Show("Запрос отправлен администратору!");
                await RefreshGrid();
            }
            else
            {
                MessageBox.Show(_dataService.LastErrorMessage);
            }
        }
    }
}