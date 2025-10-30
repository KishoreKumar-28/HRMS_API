/*using FluentAssertions;
using HRMS_Application.Services.Attendance;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Repository.Attendance;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace HRMS_UnitTests.API.Attendance
{
    public sealed class AttendanceServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly string _connectionString;
        private readonly DbContextOptions<HRMSDbContext> _options;
        private readonly AttendanceService _attendanceService;
        private readonly CurrentUserAccessor _me;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;
        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "Attendance");
        private static readonly string LogFile =
            Path.Combine(LogDirectory, "AttendanceServiceLifecycleResults.txt");

        public AttendanceServiceIntegrationTests()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            _connectionString = config.GetConnectionString("DefaultConnection")!;
            _options = new DbContextOptionsBuilder<HRMSDbContext>()
                .UseNpgsql(_connectionString)
                .Options;

            var dbContext = new HRMSDbContext(_options);
            var httpContextAccessor = new HttpContextAccessor();

            var fakeUser = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
        new Claim("UserId", "4"),
        new Claim("CompanyId", "1"),
        new Claim("BranchId", "1"),
        new Claim("UserName", "IntegrationTester"),
        new Claim("Email", "tester@example.com")
    }, "mock"));

            httpContextAccessor.HttpContext = new DefaultHttpContext
            {
                User = fakeUser
            };

            _me = new CurrentUserAccessor(httpContextAccessor, dbContext);

            var repo = new AttendanceRepository(dbContext, _me);
            _attendanceService = new AttendanceService(repo);
        }
        private HRMSDbContext CreateNewContext() => new HRMSDbContext(_options);

        private Task LogResult(string step, bool passed, object? data = null, string? message = null)
        {
            Directory.CreateDirectory(LogDirectory);

            var logEntry = new StringBuilder();
            logEntry.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] STEP: {step}");
            logEntry.AppendLine($"STATUS: {(passed ? "✅ PASS" : "❌ FAIL")}");
            if (data != null)
                logEntry.AppendLine($"DATA: {System.Text.Json.JsonSerializer.Serialize(data)}");
            if (!string.IsNullOrEmpty(message))
                logEntry.AppendLine($"MESSAGE: {message}");
            logEntry.AppendLine("--------------------------------------------------");

            lock (_fileLock)
            {
                File.AppendAllText(LogFile, logEntry.ToString());
            }

            return Task.CompletedTask;
        }

        [Fact(DisplayName = "AttendanceService - Full Workflow (List, Summary, Calendar, LateEarlyReport)")]
        public async Task AttendanceService_FullWorkflow_ShouldReturnData()
        {
            var ct = CancellationToken.None;
            var from = new DateOnly(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            var to = from.AddMonths(1).AddDays(-1);

            // ---------- STEP 1: Attendance List ----------
            var req = new AttendanceListRequestDto(
                Page: 1,
                PageSize: 10,
                UserId: 4,
                DepartmentId: null,
                DivisionId: null,
                FromDate: from,
                ToDate: to,
                EmployeeCode: null,
                SearchText: null
            );

            var list = await _attendanceService.GetAttendanceListAsync(req, _me, ct, canViewAll: true, canViewOwn: false);

            list.Should().NotBeNull();
            list.Items.Should().NotBeNull();
            list.Items.Should().NotBeEmpty();
            await LogResult("AttendanceList", true, new { list.TotalCount, Count = list.Items.Count });

            // ---------- STEP 2: Summary ----------
            var summaryReq = new AttendanceSummaryRequestDto(
                UserId: 4,
                DepartmentId: null,
                DivisionId: null,
                Year: DateTime.UtcNow.Year,
                Month: DateTime.UtcNow.Month,
                FromDate: null,
                ToDate: null,
                EmployeeCode: null,
                SearchText: null
            );

            var summary = await _attendanceService.GetSummaryAsync(summaryReq, _me, ct, canViewAll: true, canViewOwn: false);
            summary.Should().NotBeNull();
            summary.Items.Should().NotBeEmpty();
            await LogResult("AttendanceSummary", true, new { Count = summary.TotalCount });

            // ---------- STEP 3: Calendar ----------
            var calendar = await _attendanceService.GetCalendarAsync(
                userId: 4,
                year: DateTime.UtcNow.Year,
                month: DateTime.UtcNow.Month,
                ct);

            calendar.Should().NotBeNull();
            calendar.Days.Should().NotBeEmpty();
            await LogResult("AttendanceCalendar", true, new { calendar.Days.Count });

            // ---------- STEP 4: Late/Early Report ----------
            var report = await _attendanceService.GetLateEarlyReportAsync(from, to, _me, ct,1,10);
            report.Should().NotBeNull();
            await LogResult("LateEarlyReport", true, new { Count = report.TotalCount });
        }
    }
}
*/