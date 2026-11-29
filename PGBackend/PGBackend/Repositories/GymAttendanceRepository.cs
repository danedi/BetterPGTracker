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
    }
}
