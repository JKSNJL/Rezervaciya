using System.Collections.Generic;

namespace Rezervaciya
{
    #region Models for Firebase Database

    // Модель пользователя
    public class UserProfile
    {
        public string Email { get; set; }
    }

    // Модель времени
    public class TimeSlot
    {
        public string Id { get; set; }
        public int Order { get; set; }
        public string TimeRange { get; set; }
    }

    // Модель аудитории
    public class Auditorium
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public string Equipment { get; set; }
    }

    // Модель корпуса
    public class Building
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public Dictionary<string, bool> AuditoriumsIds { get; set; }
    }

    // Модель самой заявки (как она хранится в БД)
    public class Record
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string BuildingId { get; set; }
        public string AuditoriumId { get; set; }
        public string TimeSlotId { get; set; }
        public string EquipmentId { get; set; }
        public string Date { get; set; }
        public string Status { get; set; }
    }

    #endregion

    #region Display Model (Для отображения в DataGridView)

    // Этот класс содержит уже "склеенные" данные (текст вместо ID)
    public class RecordDisplay
    {
        public string Date { get; set; }
        public string Time { get; set; }
        public string Building { get; set; }
        public string Auditorium { get; set; }
        public string Equipment { get; set; }
        public string Status { get; set; }

        // Пустой конструктор для DataGridView
        public RecordDisplay() { }

        // Конструктор для удобной склейки данных в WebConnect
        public RecordDisplay(Record rec, TimeSlot time, Building build, Auditorium aud)
        {
            Date = rec.Date;
            Time = time?.TimeRange ?? rec.TimeSlotId;
            Building = build?.Name ?? rec.BuildingId;
            Auditorium = aud?.Name ?? rec.AuditoriumId;
            Equipment = string.IsNullOrEmpty(rec.EquipmentId) ? "Нет" : rec.EquipmentId;
            Status = rec.Status;
        }
    }

    public class SlotDisplay
    {
        public string TimeSlotId { get; set; }
        public string AuditoriumId { get; set; }
        public string TimeText { get; set; }
        public string AudText { get; set; }
        public string StatusText { get; set; }
        public bool IsFree { get; set; }
        public Record OriginalRecord { get; set; }

        public SlotDisplay() { }

        public SlotDisplay(TimeSlot time, Auditorium aud, Record existing)
        {
            TimeSlotId = time.Id;
            AuditoriumId = aud.Id;
            TimeText = time.TimeRange;
            AudText = aud.Name;
            IsFree = existing == null;
            StatusText = existing == null ? "Свободно" : $"Занято ({existing.UserId})";
            OriginalRecord = existing;
        }
    }

    #endregion
}