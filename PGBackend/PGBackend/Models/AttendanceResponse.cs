using Microsoft.AspNetCore.Mvc;

namespace PGBackend.Models
{
    public class AttendanceResponse
    {
        [FromBody]
        public required int? TotalPeopleInGym { get; set; }

        [FromBody]
        public required int? TotalPeopleInClasses { get; set; }

        [FromBody]
        public required DateTime LastRefreshed { get; set; }

        [FromBody]
        public required int? MaximumCapacity { get; set; }
    }
}
