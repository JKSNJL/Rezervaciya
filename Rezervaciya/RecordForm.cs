using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Rezervaciya
{
    public partial class RecordForm : Form
    {
        private readonly WebConnect _webConnect;
        private List<Building> _buildings;
        private List<Auditorium> _currentAuditoriums;
        private List<TimeSlot> _timeSlots;
        private List<Record> _existingRecords;
        private List<Equipment> _equipments;

        public RecordForm(WebConnect webConnect)
        {
            InitializeComponent();
            _webConnect = webConnect;

            this.Load += RecordForm_Load;
            buildingsCB.SelectedIndexChanged += BuildingsCB_SelectedIndexChanged;
            auditoriumsCB.SelectedIndexChanged += AuditoriumsCB_SelectedIndexChanged;
            dateTimePicker1.ValueChanged += DatePicker_ValueChanged;
            dataGridView1.CellDoubleClick += DataGridView1_CellDoubleClick;
        }

        private async void RecordForm_Load(object sender, EventArgs e)
        {
            _timeSlots = await _webConnect.GetTimeSlotsAsync();
            _buildings = await _webConnect.GetBuildingsAsync();
            _equipments = await _webConnect.GetEquipmentAsync();

            buildingsCB.DataSource = _buildings;
            buildingsCB.DisplayMember = "Name";
            buildingsCB.ValueMember = "Id";

            equipmentCB.DataSource = _equipments;
            equipmentCB.DisplayMember = "Name";
            equipmentCB.ValueMember = "Id";
        }

        private async void BuildingsCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (buildingsCB.SelectedItem is Building selectedBuilding)
            {
                _currentAuditoriums = await _webConnect.GetAuditoriumsByBuildingAsync(selectedBuilding.Id);
                auditoriumsCB.DataSource = _currentAuditoriums;
                auditoriumsCB.DisplayMember = "Name";
                auditoriumsCB.ValueMember = "Id";
            }
        }

        private async void AuditoriumsCB_SelectedIndexChanged(object sender, EventArgs e) => await RefreshGrid();
        private async void DatePicker_ValueChanged(object sender, EventArgs e) => await RefreshGrid();

        private async System.Threading.Tasks.Task RefreshGrid()
        {
            if (buildingsCB.SelectedItem == null || auditoriumsCB.SelectedItem == null)
            {
                dataGridView1.DataSource = null;
                return;
            }

            string selectedDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string buildingId = ((Building)buildingsCB.SelectedItem).Id;
            var selectedAud = (Auditorium)auditoriumsCB.SelectedItem;

            _existingRecords = await _webConnect.GetRecordsForDateAsync(selectedDate, buildingId);

            var displayList = new List<SlotDisplay>();

            foreach (var time in _timeSlots)
            {
                var existing = _existingRecords.FirstOrDefault(r => r.AuditoriumId == selectedAud.Id && r.TimeSlotId == time.Id);
                displayList.Add(new SlotDisplay(time, selectedAud, existing));
            }

            dataGridView1.DataSource = displayList;
            SetupGridUI();
        }

        private void SetupGridUI()
        {
            if (dataGridView1.Columns["TimeSlotId"] != null) dataGridView1.Columns["TimeSlotId"].Visible = false;
            if (dataGridView1.Columns["AuditoriumId"] != null) dataGridView1.Columns["AuditoriumId"].Visible = false;
            if (dataGridView1.Columns["OriginalRecord"] != null) dataGridView1.Columns["OriginalRecord"].Visible = false;

            if (dataGridView1.Columns["TimeText"] != null) dataGridView1.Columns["TimeText"].HeaderText = "Время";
            if (dataGridView1.Columns["AudText"] != null) dataGridView1.Columns["AudText"].HeaderText = "Аудитория";
            if (dataGridView1.Columns["StatusText"] != null) dataGridView1.Columns["StatusText"].HeaderText = "Статус";

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.DataBoundItem is SlotDisplay slot)
                {
                    row.DefaultCellStyle.BackColor = slot.IsFree ? System.Drawing.Color.LightGreen : System.Drawing.Color.LightCoral;
                }
            }
        }

        private async void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var slot = (SlotDisplay)dataGridView1.Rows[e.RowIndex].DataBoundItem;

            if (!slot.IsFree)
            {
                MessageBox.Show("Это время уже занято.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Забронировать {slot.AudText} на {slot.TimeText} ({dateTimePicker1.Value:dd.MM.yyyy})?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                var newRecord = new Record
                {
                    Date = dateTimePicker1.Value.ToString("yyyy-MM-dd"),
                    BuildingId = ((Building)buildingsCB.SelectedItem).Id,
                    AuditoriumId = slot.AuditoriumId,
                    TimeSlotId = slot.TimeSlotId,
                    EquipmentId = equipmentCB.SelectedValue?.ToString() ?? ""
                };

                bool success = await _webConnect.CreateRecordAsync(newRecord);

                if (success)
                {
                    MessageBox.Show("Заявка успешно создана!");
                    await RefreshGrid();
                }
                else
                {
                    MessageBox.Show(_webConnect.LastErrorMessage);
                }
            }
        }
    }
}