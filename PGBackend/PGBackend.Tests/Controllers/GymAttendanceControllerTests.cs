using System;
using System.Collections.Generic;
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
        private const int GymId = 42;
        private static readonly DateOnly Date = new(2026, 11, 28);

        private static readonly GymAttendanceEntry[] Entries =
        [
            new()
            {
                GymId = GymId,
                GymName = "Gym 42",
                LastRefreshed = new DateTime(2026, 11, 28, 9, 0, 0, DateTimeKind.Utc),
                TotalPeopleInGym = 15,
                TotalPeopleInClasses = 0
            }
        ];

        [Fact]
        public async Task GetDaysData_WithEntries_ReturnsOkWithEntries()
        {
            var controller = new GymAttendanceController(new FakeGymAttendanceRepository(GymId, Date, Entries));

            var result = await controller.GetDaysData(GymId, Date, TestContext.Current.CancellationToken);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(Entries, Assert.IsAssignableFrom<IEnumerable<GymAttendanceEntry>>(ok.Value));
        }

        [Fact]
        public async Task GetDaysData_WithNoEntries_ReturnsNotFound()
        {
            var controller = new GymAttendanceController(new FakeGymAttendanceRepository(GymId, Date, []));

            var result = await controller.GetDaysData(GymId, Date, TestContext.Current.CancellationToken);

            Assert.IsType<NotFoundResult>(result);
        }

        [Theory]
        [InlineData(7, 2026, 11, 28)]  // different gym, same date
        [InlineData(42, 2026, 11, 27)] // same gym, different date
        public async Task GetDaysData_ForDifferentGymOrDate_ReturnsNotFound(int gymId, int year, int month, int day)
        {
            var controller = new GymAttendanceController(new FakeGymAttendanceRepository(GymId, Date, Entries));

            var result = await controller.GetDaysData(gymId, new DateOnly(year, month, day), TestContext.Current.CancellationToken);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetWeeksData_WithEntries_ReturnsOkWithEntries()
        {
            var controller = new GymAttendanceController(new FakeGymAttendanceRepository(GymId, Date, Entries));

            var result = await controller.GetWeeksData(GymId, Date, TestContext.Current.CancellationToken);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(Entries, Assert.IsAssignableFrom<IEnumerable<GymAttendanceEntry>>(ok.Value));
        }

        [Fact]
        public async Task GetWeeksData_WithNoEntries_ReturnsNotFound()
        {
            var controller = new GymAttendanceController(new FakeGymAttendanceRepository(GymId, Date, []));

            var result = await controller.GetWeeksData(GymId, Date, TestContext.Current.CancellationToken);

            Assert.IsType<NotFoundResult>(result);
        }

        [Theory]
        [InlineData(7, 2026, 11, 28)]  // different gym, same week start
        [InlineData(42, 2026, 11, 21)] // same gym, different week start
        public async Task GetWeeksData_ForDifferentGymOrWeekStart_ReturnsNotFound(int gymId, int year, int month, int day)
        {
            var controller = new GymAttendanceController(new FakeGymAttendanceRepository(GymId, Date, Entries));

            var result = await controller.GetWeeksData(gymId, new DateOnly(year, month, day), TestContext.Current.CancellationToken);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetListOfGyms_ReturnsOkWithGyms()
        {
            var controller = new GymAttendanceController(new FakeGymAttendanceRepository(GymId, Date, Entries));

            var result = await controller.GetListOfGyms(TestContext.Current.CancellationToken);

            var ok = Assert.IsType<OkObjectResult>(result);
            var gym = Assert.Single(Assert.IsAssignableFrom<IEnumerable<GymListResponse>>(ok.Value));
            Assert.Equal(GymId, gym.Id);
            Assert.Equal("Gym 42", gym.Name);
        }
    }
}
