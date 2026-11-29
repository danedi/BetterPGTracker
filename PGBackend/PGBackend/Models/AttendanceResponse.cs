namespace PGBackend.Models
{
    public class AttendanceResponse
    {
        public required int? TotalPeopleInGym { get; set; }

        public required int? TotalPeopleInClasses { get; set; }

        public required DateTime LastRefreshed { get; set; }

        public required int? MaximumCapacity { get; set; }
    }
}
