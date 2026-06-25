
namespace VolunteerPortal.Shared
{
    public class Event
    {
        public int? Id { get; set; }
        public string? Author { get; set; }
        public string? EventName { get; set; }
        public string? EventLocation { get; set; }
        public DateTime? EventDate { get; set; }
        public int? Capacity { get; set; }
        public List<int>? Volunteers { get; set; }
        public List<string>? Feedback { get; set; }
    }
}
