using PGBackend.Models;

namespace PGBackend.Repositories
{
    public interface IGymAttendanceRepository
    {
        Task<IEnumerable<GymAttendanceEntry>> GetDaysDataAsync(int gymId, DateOnly date, CancellationToken cancellationToken);
        Task<IEnumerable<GymAttendanceEntry>> GetWeeksDataAsync(int gymId, DateOnly weekStart, CancellationToken cancellationToken);
        Task<IEnumerable<GymListResponse>> GetListOfGymsAsync(CancellationToken cancellationToken);

        /// <summary>Whether any reading has ever been recorded for the gym.</summary>
        Task<bool> GymExistsAsync(int gymId, CancellationToken cancellationToken);
    }
}
