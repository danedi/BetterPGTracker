using Microsoft.EntityFrameworkCore;
using PGBackend.Models;

namespace PGBackend.Repositories
{
    public class GymAttendanceRepository : IGymAttendanceRepository
    {
        private IDbContextFactory<GymDbContext> dbContextFactory_;

        public GymAttendanceRepository(IDbContextFactory<GymDbContext> dbContextFactory)
        {
            dbContextFactory_ = dbContextFactory;
        }

        public async Task<IEnumerable<GymAttendanceEntry>> GetDaysDataAsync(int gymId, DateOnly date, CancellationToken cancellationToken)
        {
            using var dbContext = await dbContextFactory_.CreateDbContextAsync(cancellationToken);
            return await dbContext.GymAttendanceEntries.Where(g => g.GymId == gymId && DateOnly.FromDateTime(g.LastRefreshed) == date).ToListAsync();
        }

        public async Task<IEnumerable<GymAttendanceEntry>> GetWeeksDataAsync(int gymId, DateOnly weekStart, CancellationToken cancellationToken)
        {
            using var dbContext = await dbContextFactory_.CreateDbContextAsync(cancellationToken);
            return await dbContext.GymAttendanceEntries.Where(g => g.GymId == gymId && DateOnly.FromDateTime(g.LastRefreshed) >= weekStart && DateOnly.FromDateTime(g.LastRefreshed) < weekStart.AddDays(7)).ToListAsync();
        }

        public async Task<IEnumerable<GymListResponse>> GetListOfGymsAsync(CancellationToken cancellationToken)
        {
            using var dbContext = await dbContextFactory_.CreateDbContextAsync(cancellationToken);
            return await dbContext.GymAttendanceEntries
                .GroupBy(g => new { g.GymId, g.GymName })
                .Select(g => new GymListResponse{ Id = g.Key.GymId, Name = g.Key.GymName })
                .OrderBy(g => g.Id)
                .ToListAsync(cancellationToken);
        }
    }
}
