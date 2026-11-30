using Microsoft.AspNetCore.Mvc;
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

            if (entries == null || !entries.Any())
            {
                return NotFound();
            }

            return Ok(entries);
        }

        [HttpGet("{gymId}/week")]
        public async Task<IActionResult> GetWeeksData(int gymId, [FromQuery] DateOnly weekStart, CancellationToken cancellationToken)
        {
            var entries = await gymAttendanceRepository_.GetWeeksDataAsync(gymId, weekStart, cancellationToken);

            if (entries == null || !entries.Any())
            {
                return NotFound();
            }

            return Ok(entries);
        }

        [HttpGet]
        public async Task<IActionResult> GetListOfGyms(CancellationToken cancellationToken)
        {
            var gyms = await gymAttendanceRepository_.GetListOfGymsAsync(cancellationToken);
            return Ok(gyms);
        }
    }
}
