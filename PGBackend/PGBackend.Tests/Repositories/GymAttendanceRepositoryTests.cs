using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using PGBackend.Models;
using PGBackend.Repositories;
using Xunit;

namespace PGBackend.Tests.Repositories
{
    /// <summary>
    /// Runs the repository's queries against an in-memory SQLite database, so EF Core translates them
    /// to real SQL. Each test gets its own empty database.
    /// </summary>
    public sealed class GymAttendanceRepositoryTests : IDisposable
    {
        private const int GymAId = 42;
        private const int GymBId = 7;

        private readonly SqliteConnection connection_;
        private readonly PooledDbContextFactory<GymDbContext> dbContextFactory_;
        private readonly GymAttendanceRepository repository_;

        public GymAttendanceRepositoryTests()
        {
            // An in-memory SQLite database only lives while its connection is open.
            connection_ = new SqliteConnection("DataSource=:memory:");
            connection_.Open();

            var options = new DbContextOptionsBuilder<GymDbContext>().UseSqlite(connection_).Options;
            dbContextFactory_ = new PooledDbContextFactory<GymDbContext>(options);

            using (var dbContext = dbContextFactory_.CreateDbContext())
            {
                dbContext.Database.EnsureCreated();
            }

            repository_ = new GymAttendanceRepository(dbContextFactory_);
        }

        public void Dispose() => connection_.Dispose();

        private static GymAttendanceEntry Entry(int gymId, DateTime refreshed, string? name = null) => new()
        {
            GymId = gymId,
            GymName = name ?? $"Gym {gymId}",
            LastRefreshed = DateTime.SpecifyKind(refreshed, DateTimeKind.Utc),
            TotalPeopleInGym = 10,
            TotalPeopleInClasses = 0
        };

        private async Task Seed(params GymAttendanceEntry[] entries)
        {
            await using var dbContext = await dbContextFactory_.CreateDbContextAsync(TestContext.Current.CancellationToken);
            dbContext.GymAttendanceEntries.AddRange(entries);
            await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        private static DateTime[] Times(IEnumerable<GymAttendanceEntry> entries)
            => entries.Select(e => e.LastRefreshed).Order().ToArray();

        // ---- GetDaysDataAsync ----

        [Fact]
        public async Task GetDaysData_ReturnsOnlyThatGymsEntriesOnThatDay()
        {
            await Seed(
                Entry(GymAId, new DateTime(2026, 11, 28, 9, 0, 0)),
                Entry(GymAId, new DateTime(2026, 11, 28, 18, 30, 0)),
                Entry(GymAId, new DateTime(2026, 11, 27, 12, 0, 0)), // previous day
                Entry(GymAId, new DateTime(2026, 11, 29, 12, 0, 0)), // next day
                Entry(GymBId, new DateTime(2026, 11, 28, 12, 0, 0))  // other gym
            );

            var entries = await repository_.GetDaysDataAsync(GymAId, new DateOnly(2026, 11, 28), TestContext.Current.CancellationToken);

            Assert.Equal(
                [new DateTime(2026, 11, 28, 9, 0, 0), new DateTime(2026, 11, 28, 18, 30, 0)],
                Times(entries));
            Assert.All(entries, e => Assert.Equal(GymAId, e.GymId));
        }

        [Fact]
        public async Task GetDaysData_IncludesLastSecondOfDayButNotMidnightAfter()
        {
            await Seed(
                Entry(GymAId, new DateTime(2026, 11, 28, 0, 0, 0)),
                Entry(GymAId, new DateTime(2026, 11, 28, 23, 59, 59)),
                Entry(GymAId, new DateTime(2026, 11, 29, 0, 0, 0))
            );

            var entries = await repository_.GetDaysDataAsync(GymAId, new DateOnly(2026, 11, 28), TestContext.Current.CancellationToken);

            Assert.Equal(
                [new DateTime(2026, 11, 28, 0, 0, 0), new DateTime(2026, 11, 28, 23, 59, 59)],
                Times(entries));
        }

        // ---- GetWeeksDataAsync ----

        [Fact]
        public async Task GetWeeksData_ReturnsSevenDaysFromStart()
        {
            await Seed(
                Entry(GymAId, new DateTime(2026, 11, 22, 23, 59, 59)), // day before start
                Entry(GymAId, new DateTime(2026, 11, 23, 0, 0, 0)),    // start day
                Entry(GymAId, new DateTime(2026, 11, 29, 23, 59, 59)), // 6th day after start
                Entry(GymAId, new DateTime(2026, 11, 30, 0, 0, 0)),    // 7th day after start
                Entry(GymBId, new DateTime(2026, 11, 25, 12, 0, 0))    // other gym, mid-week
            );

            var entries = await repository_.GetWeeksDataAsync(GymAId, new DateOnly(2026, 11, 23), TestContext.Current.CancellationToken);

            Assert.Equal(
                [new DateTime(2026, 11, 23, 0, 0, 0), new DateTime(2026, 11, 29, 23, 59, 59)],
                Times(entries));
            Assert.All(entries, e => Assert.Equal(GymAId, e.GymId));
        }

        // ---- GetListOfGymsAsync ----

        [Fact]
        public async Task GetListOfGyms_ReturnsEachGymOnceSortedById()
        {
            await Seed(
                Entry(GymAId, new DateTime(2026, 11, 28, 9, 0, 0)),
                Entry(GymAId, new DateTime(2026, 11, 28, 10, 0, 0)),
                Entry(GymBId, new DateTime(2026, 11, 28, 9, 0, 0)),
                Entry(GymBId, new DateTime(2026, 11, 28, 10, 0, 0))
            );

            var gyms = await repository_.GetListOfGymsAsync(TestContext.Current.CancellationToken);

            (int Id, string Name)[] expected = [(GymBId, "Gym 7"), (GymAId, "Gym 42")];
            Assert.Equal(expected, gyms.Select(g => (g.Id, g.Name)));
        }

        [Fact]
        public async Task GetListOfGyms_RenamedGym_UsesLatestName()
        {
            // Seeded out of time order so the result can't depend on insertion order.
            await Seed(
                Entry(GymAId, new DateTime(2026, 11, 28, 9, 0, 0), "New Name"),
                Entry(GymAId, new DateTime(2026, 11, 1, 9, 0, 0), "Old Name"),
                Entry(GymAId, new DateTime(2026, 11, 14, 9, 0, 0), "Old Name")
            );

            var gyms = await repository_.GetListOfGymsAsync(TestContext.Current.CancellationToken);

            var gym = Assert.Single(gyms);
            Assert.Equal(GymAId, gym.Id);
            Assert.Equal("New Name", gym.Name);
        }

        [Fact]
        public async Task GetListOfGyms_EmptyDatabase_ReturnsEmpty()
        {
            var gyms = await repository_.GetListOfGymsAsync(TestContext.Current.CancellationToken);

            Assert.Empty(gyms);
        }
    }
}
