using Microsoft.AspNetCore.Mvc;

namespace PGBackend.Models
{
    public class GymListResponse
    {
        public required int Id { get; set; }

        public required string Name { get; set; }
    }
}
