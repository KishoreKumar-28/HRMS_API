using FluentAssertions;
using HRMS_Application.Services.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_UnitTests.TestHelpers;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_UnitTests.API.Attendance
{
    public class AttendancePunchServiceIntegrationTests : IClassFixture<TestDbFixture>
    {
        private readonly AttendancePunchService _svc;

        public AttendancePunchServiceIntegrationTests(TestDbFixture f)
        {
            var db = f.CreateContext();
            var repo = new AttendancePunchRepository(db);
            var locrepo = new AttendanceLocationRepository(db);

            var rules = new AttendanceRulesOptions
            {
                DefaultRequiredHours = 8,
                GraceMinutes = 15,
                MinHalfDayHours = 4,
                StatusCodeMap = new()
        {
            { "Present", "P" },
            { "Absent", "A" },
            { "FirstHalf", "FH" },
            { "SecondHalf", "SH" }
        }
            };

            var options = new OptionsWrapper<AttendanceRulesOptions>(rules);

            _svc = new AttendancePunchService(repo, (IOptionsSnapshot<AttendanceRulesOptions>)options, locrepo);
        }

        [Fact]
        public async Task PunchFlow_ShouldPass()
        {
            var uid = 4;
            var dto = new PunchRequestDto(null, null, null);

            var checkIn = await _svc.CheckInAsync(uid, dto, default);
            checkIn.Punch.PunchTypeCode.Should().Be("CHECK_IN");

            var breakOut = await _svc.BreakOutAsync(uid, dto, default);
            breakOut.Punch.PunchTypeCode.Should().Be("BREAK_OUT");

            var breakIn = await _svc.BreakInAsync(uid, dto, default);
            breakIn.Punch.PunchTypeCode.Should().Be("BREAK_IN");

            var checkOut = await _svc.CheckOutAsync(uid, dto, default);
            checkOut.Punch.PunchTypeCode.Should().Be("CHECK_OUT");
        }
    }
}
