using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PGBackend.Models;
using PGBackend.Repositories;

namespace PGBackend.Controllers
{
    [Route("api/GymAttendance")]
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

    }
}
