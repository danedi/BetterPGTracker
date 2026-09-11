using Microsoft.EntityFrameworkCore;
using PGBackend.Models;

namespace PGBackend
{
    public class GymDbContext(DbContextOptions<GymDbContext> options) : DbContext(options)
    {
        public DbSet<GymAttendanceEntry> GymAttendanceEntries { get; set;  }
    }
}
