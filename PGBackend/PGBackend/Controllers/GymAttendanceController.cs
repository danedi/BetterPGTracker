using Microsoft.AspNetCore.Mvc;
using PGBackend.Models;
using PGBackend.Repositories;

namespace PGBackend.Controllers
{
    [Route("api/gyms")]
    [ApiController]
    public class GymAttendanceController : ControllerBase
    {
        IGymAttendanceRepository gymAttendanceRepository_;

        public GymAttendanceController(IGymAttendanceRepository gymAttendanceRepository)
        {
            gymAttendanceRepository_ = gymAttendanceRepository;
        }

        [HttpGet("{gymId}/day")]
        public async Task<IActionResult> GetDaysData(int gymId, [FromQuery] DateOnly date, CancellationToken cancellationToken)
        {
            var entries = await gymAttendanceRepository_.GetDaysDataAsync(gymId, date, cancellationToken);
            return await OkUnlessUnknownGymAsync(gymId, entries, cancellationToken);
        }

        [HttpGet("{gymId}/week")]
        public async Task<IActionResult> GetWeeksData(int gymId, [FromQuery] DateOnly weekStart, CancellationToken cancellationToken)
        {
            var entries = await gymAttendanceRepository_.GetWeeksDataAsync(gymId, weekStart, cancellationToken);
            return await OkUnlessUnknownGymAsync(gymId, entries, cancellationToken);
        }

        [HttpGet]
        public async Task<IActionResult> GetListOfGyms(CancellationToken cancellationToken)
        {
            var gyms = await gymAttendanceRepository_.GetListOfGymsAsync(cancellationToken);
            return Ok(gyms);
        }

        /// <summary>
        /// A known gym with no readings in the period is a valid, empty result (200 with an empty list).
        /// Only a gym we have never recorded anything for is a 404. The gym is only looked up when
        /// there are no entries, so the usual request costs no extra query.
        /// </summary>
        private async Task<IActionResult> OkUnlessUnknownGymAsync(int gymId, IEnumerable<GymAttendanceEntry> entries, CancellationToken cancellationToken)
        {
            if (!entries.Any() && !await gymAttendanceRepository_.GymExistsAsync(gymId, cancellationToken))
            {
                return NotFound();
            }

            return Ok(entries);
        }
    }
}
