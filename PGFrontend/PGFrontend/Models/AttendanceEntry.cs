namespace PGFrontend.Models
{
    /// <summary>One attendance reading as returned by the /api/gyms/{gymId}/day and /week endpoints.</summary>
    public sealed record AttendanceEntry(
        int GymId,
        string GymName,
        DateTime LastRefreshed,
        int? TotalPeopleInGym,
        int? TotalPeopleInClasses);
}
