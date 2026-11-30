using PGBackend.Models;

namespace PGBackend.Repositories
{
    public interface IGymAttendanceRepository
    {
        Task<IEnumerable<GymAttendanceEntry>> GetDaysDataAsync(int gymId, DateOnly date, CancellationToken cancellationToken);
        Task<IEnumerable<GymAttendanceEntry>> GetWeeksDataAsync(int gymId, DateOnly weekStart, CancellationToken cancellationToken);
        Task<IEnumerable<GymListResponse>> GetListOfGymsAsync(CancellationToken cancellationToken);
    }
}
