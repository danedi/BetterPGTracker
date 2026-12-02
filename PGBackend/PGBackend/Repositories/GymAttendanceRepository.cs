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

        /// <summary>Readings for the UK calendar day <paramref name="date"/>.</summary>
        public Task<IEnumerable<GymAttendanceEntry>> GetDaysDataAsync(int gymId, DateOnly date, CancellationToken cancellationToken)
            => GetBetweenAsync(gymId, GymTime.StartOfDayUtc(date), GymTime.StartOfDayUtc(date.AddDays(1)), cancellationToken);

        /// <summary>Readings for the 7 UK calendar days starting at <paramref name="weekStart"/>.</summary>
        public Task<IEnumerable<GymAttendanceEntry>> GetWeeksDataAsync(int gymId, DateOnly weekStart, CancellationToken cancellationToken)
            => GetBetweenAsync(gymId, GymTime.StartOfDayUtc(weekStart), GymTime.StartOfDayUtc(weekStart.AddDays(7)), cancellationToken);

        /// <summary>Readings from <paramref name="startUtc"/> (inclusive) to <paramref name="endUtc"/> (exclusive).</summary>
        private async Task<IEnumerable<GymAttendanceEntry>> GetBetweenAsync(int gymId, DateTime startUtc, DateTime endUtc, CancellationToken cancellationToken)
        {
            using var dbContext = await dbContextFactory_.CreateDbContextAsync(cancellationToken);
            return await dbContext.GymAttendanceEntries
                .Where(g => g.GymId == gymId && g.LastRefreshed >= startUtc && g.LastRefreshed < endUtc)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> GymExistsAsync(int gymId, CancellationToken cancellationToken)
        {
            using var dbContext = await dbContextFactory_.CreateDbContextAsync(cancellationToken);
            return await dbContext.GymAttendanceEntries.AnyAsync(g => g.GymId == gymId, cancellationToken);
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
