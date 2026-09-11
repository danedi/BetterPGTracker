using Microsoft.AspNetCore.Mvc;

namespace PGBackend.Models
{
    public class GymListResponse
    {
        [FromBody]
        public required int Id { get; set; }

        [FromBody]
        public required string Name { get; set; }
    }
}
