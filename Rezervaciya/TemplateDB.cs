namespace Rezervaciya
{
    #region BDModels
    public class UserProfile { public string Email { get; set; } }
    public class TimeSlot { public string Id { get; set; } public int Order { get; set; } public string TimeRange { get; set; } }
    public class Auditorium { public string Id { get; set; } public string Name { get; set; } public int Capacity { get; set; } public string Equipment { get; set; } }
    public class Building { public string Id { get; set; } public string Name { get; set; } public Dictionary<string, bool> AuditoriumsIds { get; set; } }
    public class Equipment { public string Id { get; set; } public string Name { get; set; } }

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

    public class Request
    {
        public string Id { get; set; }
        public string FromUserId { get; set; }       
        public string TargetRecordId { get; set; }  
        public string Date { get; set; }
        public string BuildingId { get; set; }
        public string AuditoriumId { get; set; }
        public string TimeSlotId { get; set; }
        public string EquipmentId { get; set; }
        public string Status { get; set; }          
    }

    #endregion

    #region ViewModel
    public class RecordDisplay
    {
        public string Id { get; set; }
        public string UserId { get; set; }    
        public string UserEmail { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string Building { get; set; }
        public string Auditorium { get; set; }
        public string Equipment { get; set; }
        public string Status { get; set; }
        public string ActionText => "Отменить";

        public RecordDisplay() { }

        public RecordDisplay(Record rec, TimeSlot time, Building build, Auditorium aud, Equipment eq, string userEmail = "")
        {
            Id = rec.Id;
            UserId = rec.UserId;
            UserEmail = userEmail;
            Date = rec.Date;
            Time = time?.TimeRange ?? rec.TimeSlotId;
            Building = build?.Name ?? rec.BuildingId;
            Auditorium = aud?.Name ?? rec.AuditoriumId;
            Equipment = eq?.Name ?? (string.IsNullOrEmpty(rec.EquipmentId) ? "Нет" : rec.EquipmentId);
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

        public string ButtonText => IsFree ? "Забронировать" : "Отменить";

        public SlotDisplay() { }

        public SlotDisplay(TimeSlot time, Auditorium aud, Record existing, string userEmail = "")
        {
            TimeSlotId = time.Id;
            AuditoriumId = aud.Id;
            TimeText = time.TimeRange;
            AudText = aud.Name;
            IsFree = existing == null;
            OriginalRecord = existing;

            if (IsFree)
            {
                StatusText = "Свободно";
            }
            else
            {
                StatusText = string.IsNullOrEmpty(userEmail)
                    ? "Занято"
                    : $"Занято ({userEmail})";
            }
        }
    }

    public class RequestDisplay
    {
        public string Id { get; set; }
        public string FromUserEmail { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string Building { get; set; }
        public string Auditorium { get; set; }
        public string Equipment { get; set; }
        public string TargetRecordId { get; set; }
        public Request OriginalRequest { get; set; }

        public RequestDisplay() { }

        public RequestDisplay(Request req, string email, TimeSlot time, Building build, Auditorium aud, Equipment eq)
        {
            Id = req.Id;
            FromUserEmail = email;
            Date = req.Date;
            Time = time?.TimeRange ?? req.TimeSlotId;
            Building = build?.Name ?? req.BuildingId;
            Auditorium = aud?.Name ?? req.AuditoriumId;
            Equipment = eq?.Name ?? req.EquipmentId;
            TargetRecordId = req.TargetRecordId;
            OriginalRequest = req;
        }
    }

    #endregion
}