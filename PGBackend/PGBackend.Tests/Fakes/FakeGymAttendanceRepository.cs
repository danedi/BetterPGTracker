using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using PGBackend.Models;
using PGBackend.Repositories;

namespace PGBackend.Tests.Fakes
{
    /// <summary>
    /// Stand-in for <see cref="IGymAttendanceRepository"/> that echoes each request back as entries
    /// built from the gym id and date it was asked for, so tests can check what the caller requested.
    /// The day query returns one entry; the week query returns one entry per day for seven days.
    /// </summary>
    internal sealed class FakeGymAttendanceRepository : IGymAttendanceRepository
    {
        /// <summary>The single gym returned by <see cref="GetListOfGymsAsync"/>.</summary>
        public static readonly GymListResponse ListedGym = new() { Id = 42, Name = "Gym 42" };

        private readonly bool hasData_;

        /// <param name="hasData">When false, the day and week queries return no entries (the gym still exists).</param>
        public FakeGymAttendanceRepository(bool hasData = true)
        {
            hasData_ = hasData;
        }

        public Task<IEnumerable<GymAttendanceEntry>> GetDaysDataAsync(int gymId, DateOnly date, CancellationToken cancellationToken)
            => Task.FromResult<IEnumerable<GymAttendanceEntry>>(hasData_ ? [Entry(gymId, date)] : []);

        public Task<IEnumerable<GymAttendanceEntry>> GetWeeksDataAsync(int gymId, DateOnly weekStart, CancellationToken cancellationToken)
            => Task.FromResult<IEnumerable<GymAttendanceEntry>>(hasData_
                ? Enumerable.Range(0, 7).Select(day => Entry(gymId, weekStart.AddDays(day))).ToList()
                : []);

        public Task<IEnumerable<GymListResponse>> GetListOfGymsAsync(CancellationToken cancellationToken)
            => Task.FromResult<IEnumerable<GymListResponse>>([ListedGym]);

        /// <summary>The only gym that exists is <see cref="ListedGym"/>, matching the gym list.</summary>
        public Task<bool> GymExistsAsync(int gymId, CancellationToken cancellationToken)
            => Task.FromResult(gymId == ListedGym.Id);

        private static GymAttendanceEntry Entry(int gymId, DateOnly date) => new()
        {
            GymId = gymId,
            GymName = $"Gym {gymId}",
            LastRefreshed = date.ToDateTime(new TimeOnly(12, 0), DateTimeKind.Utc),
            TotalPeopleInGym = 10,
            TotalPeopleInClasses = 0
        };
    }
}
