using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PGBackend.Models;
using PGBackend.Repositories;

namespace PGBackend.Tests.Fakes
{
    /// <summary>
    /// Stand-in for <see cref="IGymAttendanceRepository"/> that returns the given entries only when
    /// asked for exactly the given gym and date, and nothing otherwise.
    /// </summary>
    internal sealed class FakeGymAttendanceRepository : IGymAttendanceRepository
    {
        private readonly int gymId_;
        private readonly DateOnly date_;
        private readonly IEnumerable<GymAttendanceEntry> entries_;

        public FakeGymAttendanceRepository(int gymId, DateOnly date, IEnumerable<GymAttendanceEntry> entries)
        {
            gymId_ = gymId;
            date_ = date;
            entries_ = entries;
        }

        public Task<IEnumerable<GymAttendanceEntry>> GetDaysDataAsync(int gymId, DateOnly date, CancellationToken cancellationToken)
            => Task.FromResult(gymId == gymId_ && date == date_ ? entries_ : []);

        public Task<IEnumerable<GymAttendanceEntry>> GetWeeksDataAsync(int gymId, DateOnly weekStart, CancellationToken cancellationToken)
            => Task.FromResult(gymId == gymId_ && weekStart == date_ ? entries_ : []);

        public Task<IEnumerable<GymListResponse>> GetListOfGymsAsync(CancellationToken cancellationToken)
            => Task.FromResult<IEnumerable<GymListResponse>>([new GymListResponse { Id = gymId_, Name = $"Gym {gymId_}" }]);
    }
}
