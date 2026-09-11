namespace PGBackend.Models
{
    public class GymAttendanceEntry
    {
        public int GymId { get; set; }
        public required AttendanceResponse AttendanceResponse { get; set; }
    }
}
