namespace Rezervaciya
{
    internal class TemplateDB
    {
        
    }

    public class TimeSlot
    {
        public string Id { get; set; }
        public int Order { get; set; }
        public string TimeRange { get; set; }

        public string DisplayTime => $"🕒 {TimeRange}";
    }
}
