/*using FluentAssertions;
using HRMS_Application.Services.Attendance;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_UnitTests.TestHelpers;
using Microsoft.Extensions.Options;
using System.Text;

namespace HRMS_UnitTests.API.Attendance
{
    public class AttendancePunchServiceIntegrationTests : IClassFixture<TestDbFixture>
    {
        private static readonly object _fileLock = new();
        private readonly AttendancePunchService _svc;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "AttendancePunchService");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "PunchServiceTestResults.txt");

        public AttendancePunchServiceIntegrationTests(TestDbFixture f)
        {
            var db = f.CreateContext();
            var repo = new AttendancePunchRepository(db);
            var locrepo = new AttendanceLocationRepository(db);

            var rules = new AttendanceRulesOptions
            {
                DefaultRequiredHours = 8,
                GraceMinutes = 15,
                MinHalfDayHours = 4
            };

            var options = new OptionsWrapper<AttendanceRulesOptions>(rules);

            _svc = new AttendancePunchService(repo, options, locrepo);
        }

        private async Task LogResult(string testName, bool passed, object inputData, int httpStatusCode, string? errorMessage = null)
        {
            Directory.CreateDirectory(LogDirectory);

            var status = passed ? "PASS" : "FAIL";
            var logEntry = new StringBuilder();
            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine($"Test Method : {testName}");
            logEntry.AppendLine($"Status      : {status}");
            logEntry.AppendLine($"Http Code   : {httpStatusCode}");
            logEntry.AppendLine($"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            logEntry.AppendLine($"Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}");

            if (!passed && !string.IsNullOrEmpty(errorMessage))
                logEntry.AppendLine($"Error       : {errorMessage}");

            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine();

            lock (_fileLock)
            {
                File.AppendAllTextAsync(LogFile, logEntry.ToString());
            }
        }

        // ---------------- FULL PUNCH FLOW ----------------
        [Fact]
        public async Task PunchFlow_ShouldPass()
        {
            var uid = 35;
            var dto = new PunchRequestDto(null, null, null);

            // --- Check In ---
            var checkIn = await _svc.CheckInAsync(uid, dto, default);
            checkIn.Punch.PunchTypeCode.Should().Be(AttendanceConstants.PTCheckIn);
            await LogResult(nameof(PunchFlow_ShouldPass) + "_CheckIn", true, dto, 201);

            // --- Break Out ---
            var breakOut = await _svc.BreakOutAsync(uid, dto, default);
            breakOut.Punch.PunchTypeCode.Should().Be(AttendanceConstants.PTBreakOut);
            await LogResult(nameof(PunchFlow_ShouldPass) + "_BreakOut", true, dto, 201);

            // --- Break In ---
            var breakIn = await _svc.BreakInAsync(uid, dto, default);
            breakIn.Punch.PunchTypeCode.Should().Be(AttendanceConstants.PTBreakIn);
            await LogResult(nameof(PunchFlow_ShouldPass) + "_BreakIn", true, dto, 201);

            // --- Check Out ---
            var checkOut = await _svc.CheckOutAsync(uid, dto, default);
            checkOut.Punch.PunchTypeCode.Should().Be(AttendanceConstants.PTCheckOut);
            await LogResult(nameof(PunchFlow_ShouldPass) + "_CheckOut", true, dto, 201);
        }
    }
}
*/