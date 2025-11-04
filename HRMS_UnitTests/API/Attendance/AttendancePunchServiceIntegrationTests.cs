//using FluentAssertions;
//using HRMS_Application.Interfaces.Attendance;
//using HRMS_Application.Interfaces.LeaveManagement;
//using HRMS_Application.Interfaces.UserManagement;
//using HRMS_Application.Services.Attendance;
//using HRMS_Domain.Constants;
//using HRMS_Domain.Models.DTOs.Attendance;
//using HRMS_Infrastructure.Interfaces.UserManagement;
//using HRMS_Infrastructure.Repository.Attendance;
//using HRMS_Infrastructure.Repository.Audit;
//using HRMS_UnitTests.TestHelpers;
//using Microsoft.Extensions.Options;
//using System.Text;
//using System.Text.Json;
//using System.Text.Json.Serialization;

//namespace HRMS_UnitTests.API.Attendance
//{
//    public class AttendancePunchServiceIntegrationTests : IClassFixture<TestDbFixture>
//    {
//        private static readonly object _fileLock = new();
//        private readonly AttendancePunchService _svc;
//        private readonly CompOffService compOffService;
//        private readonly ILeavePolicyService leavePolicyService;
//        private readonly IUserManagement userManagementService;

////        private static readonly string SolutionRoot =
////            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

////        private static readonly string LogDirectory =
////            Path.Combine(SolutionRoot, "TestLogs", "Attendance");

////        private static readonly string LogFile =
////            Path.Combine(LogDirectory, "AttendancePunchServiceLifecycleResults.txt");

////        public AttendancePunchServiceIntegrationTests(TestDbFixture f)
////        {
////            var db = f.CreateContext();
////            var audit = new AuditRepository(db);

////            var repo = new AttendancePunchRepository(db);
////            var locrepo = new AttendanceLocationRepository(db, audit);

////            var rules = new AttendanceRulesOptions
////            {
////                DefaultRequiredHours = 8,
////                GraceMinutes = 15,
////                MinHalfDayHours = 4
////            };

////            var options = new OptionsWrapper<AttendanceRulesOptions>(rules);

//            _svc = new AttendancePunchService(repo, options, locrepo, compOffService, leavePolicyService, userManagementService);
//        }
//        private Task Log(string step, bool passed, object? data = null, string? message = null)
//        {
//            Directory.CreateDirectory(LogDirectory);

////            var options = new JsonSerializerOptions
////            {
////                WriteIndented = true,
////                ReferenceHandler = ReferenceHandler.IgnoreCycles
////            };

////            var sb = new StringBuilder();
////            sb.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] STEP: {step}");
////            sb.AppendLine($"STATUS: {(passed ? "✅ PASS" : "❌ FAIL")}");
////            if (data != null)
////                sb.AppendLine($"DATA: {JsonSerializer.Serialize(data, options)}");
////            if (!string.IsNullOrEmpty(message))
////                sb.AppendLine($"MESSAGE: {message}");
////            sb.AppendLine("--------------------------------------------------");

////            lock (_fileLock)
////                File.AppendAllText(LogFile, sb.ToString());
////            return Task.CompletedTask;
////        }

////        [Fact(DisplayName = "Full Attendance Punch Flow - CheckIn → BreakOut → BreakIn → CheckOut")]
////        public async Task AttendancePunch_FullFlow_ShouldPass()
////        {
////            var userId = 35;
////            var dto = new PunchRequestDto(null, null, null);

////            // ---------- STEP 1: CHECK-IN ----------
////            var checkIn = await _svc.CheckInAsync(userId, dto, default);
////            checkIn.Punch.PunchTypeCode.Should().Be(AttendanceConstants.PTCheckIn);
////            await Log("CHECK-IN", true, checkIn);

////            // ---------- STEP 2: BREAK-OUT ----------
////            var breakOut = await _svc.BreakOutAsync(userId, dto, default);
////            breakOut.Punch.PunchTypeCode.Should().Be(AttendanceConstants.PTBreakOut);
////            await Log("BREAK-OUT", true, breakOut);

////            // ---------- STEP 3: BREAK-IN ----------
////            var breakIn = await _svc.BreakInAsync(userId, dto, default);
////            breakIn.Punch.PunchTypeCode.Should().Be(AttendanceConstants.PTBreakIn);
////            await Log("BREAK-IN", true, breakIn);

////            // ---------- STEP 4: CHECK-OUT ----------
////            var checkOut = await _svc.CheckOutAsync(userId, dto, default);
////            checkOut.Punch.PunchTypeCode.Should().Be(AttendanceConstants.PTCheckOut);
////            await Log("CHECK-OUT", true, checkOut);

////            // ---------- VALIDATE DAILY SUMMARY ----------
////            checkOut.Summary.Should().NotBeNull();
////            checkOut.Summary.TotalHours.Should().BeGreaterThanOrEqualTo(0);
////            await Log("SUMMARY", true, checkOut.Summary);
////        }
////    }
////}
