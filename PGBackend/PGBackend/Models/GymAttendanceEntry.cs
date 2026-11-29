namespace PGBackend.Models
{
    public class GymAttendanceEntry
    {
        public int Id { get; set; }
        public int GymId { get; set; }
        public required string GymName { get; set; }
        public required DateTime LastRefreshed { get; set; }
        public required int? TotalPeopleInGym { get; set; }
        public required int? TotalPeopleInClasses { get; set; }
    }
}
