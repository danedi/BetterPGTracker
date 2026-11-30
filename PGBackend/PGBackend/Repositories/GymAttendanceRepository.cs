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
            return await dbContext.GymAttendanceEntries.Where(g => g.GymId == gymId && DateOnly.FromDateTime(g.LastRefreshed) == date).ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<GymAttendanceEntry>> GetWeeksDataAsync(int gymId, DateOnly weekStart, CancellationToken cancellationToken)
        {
            using var dbContext = await dbContextFactory_.CreateDbContextAsync(cancellationToken);
            return await dbContext.GymAttendanceEntries.Where(g => g.GymId == gymId && DateOnly.FromDateTime(g.LastRefreshed) >= weekStart && DateOnly.FromDateTime(g.LastRefreshed) < weekStart.AddDays(7)).ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<GymListResponse>> GetListOfGymsAsync(CancellationToken cancellationToken)
        {
            using var dbContext = await dbContextFactory_.CreateDbContextAsync(cancellationToken);
            return await dbContext.GymAttendanceEntries
                .GroupBy(g => g.GymId)
                .Select(g => new GymListResponse
                {
                    Id = g.Key,
                    // Use the most recently recorded name in case PureGym renames a gym.
                    Name = g.OrderByDescending(e => e.LastRefreshed).Select(e => e.GymName).First()
                })
                .OrderBy(g => g.Id)
                .ToListAsync(cancellationToken);
        }
    }
}
