using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PGBackend.Controllers;
using PGBackend.Models;
using PGBackend.Tests.Fakes;
using Xunit;

namespace PGBackend.Tests.Controllers
{
    public class GymAttendanceControllerTests
    {
        private const int GymId = 42;          // the gym the fake knows about
        private const int UnknownGymId = 99;
        private static readonly DateOnly Date = new(2026, 11, 23);

        private static IEnumerable<GymAttendanceEntry> AssertOkWithEntries(IActionResult result)
        {
            var ok = Assert.IsType<OkObjectResult>(result);
            return Assert.IsAssignableFrom<IEnumerable<GymAttendanceEntry>>(ok.Value);
        }

        // ---- GetDaysData ----

        [Fact]
        public async Task GetDaysData_WithData_ReturnsOkWithRequestedGymAndDay()
        {
            var controller = new GymAttendanceController(new FakeGymAttendanceRepository());

            var result = await controller.GetDaysData(GymId, Date, TestContext.Current.CancellationToken);

            var entry = Assert.Single(AssertOkWithEntries(result));
            Assert.Equal(GymId, entry.GymId);
            Assert.Equal(Date, DateOnly.FromDateTime(entry.LastRefreshed));
        }

        [Fact]
        public async Task GetDaysData_KnownGymWithNoData_ReturnsOkWithEmptyList()
        {
            var controller = new GymAttendanceController(new FakeGymAttendanceRepository(hasData: false));

            var result = await controller.GetDaysData(GymId, Date, TestContext.Current.CancellationToken);

            Assert.Empty(AssertOkWithEntries(result));
        }

        [Fact]
        public async Task GetDaysData_UnknownGym_ReturnsNotFound()
        {
            var controller = new GymAttendanceController(new FakeGymAttendanceRepository(hasData: false));

            var result = await controller.GetDaysData(UnknownGymId, Date, TestContext.Current.CancellationToken);

            Assert.IsType<NotFoundResult>(result);
        }

        // ---- GetWeeksData ----

        [Fact]
        public async Task GetWeeksData_WithData_ReturnsOkWithRequestedGymAndWeek()
        {
            var controller = new GymAttendanceController(new FakeGymAttendanceRepository());

            var result = await controller.GetWeeksData(GymId, Date, TestContext.Current.CancellationToken);

            var entries = AssertOkWithEntries(result).ToList();
            Assert.All(entries, e => Assert.Equal(GymId, e.GymId));
            Assert.Equal(
                Enumerable.Range(0, 7).Select(day => Date.AddDays(day)),
                entries.Select(e => DateOnly.FromDateTime(e.LastRefreshed)));
        }

        [Fact]
        public async Task GetWeeksData_KnownGymWithNoData_ReturnsOkWithEmptyList()
        {
            var controller = new GymAttendanceController(new FakeGymAttendanceRepository(hasData: false));

            var result = await controller.GetWeeksData(GymId, Date, TestContext.Current.CancellationToken);

            Assert.Empty(AssertOkWithEntries(result));
        }

        [Fact]
        public async Task GetWeeksData_UnknownGym_ReturnsNotFound()
        {
            var controller = new GymAttendanceController(new FakeGymAttendanceRepository(hasData: false));

            var result = await controller.GetWeeksData(UnknownGymId, Date, TestContext.Current.CancellationToken);

            Assert.IsType<NotFoundResult>(result);
        }

        // ---- GetListOfGyms ----

        [Fact]
        public async Task GetListOfGyms_ReturnsOkWithGyms()
        {
            var controller = new GymAttendanceController(new FakeGymAttendanceRepository());

            var result = await controller.GetListOfGyms(TestContext.Current.CancellationToken);

            var ok = Assert.IsType<OkObjectResult>(result);
            var gym = Assert.Single(Assert.IsAssignableFrom<IEnumerable<GymListResponse>>(ok.Value));
            Assert.Equal(FakeGymAttendanceRepository.ListedGym.Id, gym.Id);
            Assert.Equal(FakeGymAttendanceRepository.ListedGym.Name, gym.Name);
        }
    }
}
