/*using FluentAssertions;
using HRMS_Application.Services.Attendance;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_Infrastructure.Repository.Audit;
using HRMS_UnitTests.TestHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_UnitTests.API.Attendance
{
    public class AttendancePolicyServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly HRMSDbContext _dbContext;
        private readonly AttendancePolicyService _policyService;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "AttendancePolicyService");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "PolicyServiceTestResults.txt");

        public AttendancePolicyServiceIntegrationTests()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = config.GetConnectionString("DefaultConnection");

            var options = new DbContextOptionsBuilder<HRMSDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            _dbContext = new HRMSDbContext(options);

            var repo = new AttendancePolicyRepository(_dbContext);
            var auditRepo = new AuditRepository(_dbContext);
            var fakeHttpContext = new FakeHttpContextAccessor(7, "Muralitharan", "HR Manager");
            var currentUser = new CurrentUserAccessor(fakeHttpContext, _dbContext);

            _policyService = new AttendancePolicyService(repo, auditRepo, _dbContext);
        }

        private async Task LogResult(string testName, bool passed, object inputData, int httpStatusCode, string? errorMessage = null)
        {
            Directory.CreateDirectory(LogDirectory);

            var status = passed ? "PASS" : "FAIL";
            var logEntry = new System.Text.StringBuilder();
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

        // ---------------- CREATE ----------------
        [Fact]
        public async Task CreatePolicyAsync_ShouldPass()
        {
            var dto = new AttendancePolicyCreateDto
            {
                PolicyName = $"Policy_{Guid.NewGuid():N}",
                Description = "Standard working hours policy",
                StandardWorkingHours = 8,
                MinWorkingHours = 6,
                MaxWorkingHours = 12,
                BreakTime = 1,
                IsBreakDeductible = true,
                GracePeriodMinutes = 15,
                MaxLateAllowedMinutes = 60,
                EarlyGoingAllowedMinutes = 30,
                OvertimeStartsAfter = 8,
                OvertimeMultiplier = 1.5m,
                MaxOvertimeHours = 4,
                WeekendOvertimeMultiplier = 2,
                HolidayOvertimeMultiplier = 2.5m,
                HalfDayThresholdHours = 4,
                EffectiveFrom = DateOnly.FromDateTime(DateTime.Today)
            };

            var result = await _policyService.CreateAsync(dto, 7,
                Guid.Parse("b875bb95-e2c6-4415-bdd0-da6d8b659193"), 1, "create test policy", default);

            result.Should().NotBeNull();
            result.PolicyName.Should().Be(dto.PolicyName);

            await LogResult(nameof(CreatePolicyAsync_ShouldPass), true, dto, 201);
        }

        // ---------------- GET ----------------
        [Fact]
        public async Task GetPolicyAsync_ShouldPass()
        {
            var existing = _dbContext.AttendancePolicies.First();
            var result = await _policyService.GetAsync(existing.PolicyId, default);

            result.Should().NotBeNull();
            result!.PolicyId.Should().Be(existing.PolicyId);

            await LogResult(nameof(GetPolicyAsync_ShouldPass), true, new { existing.PolicyId }, 200);
        }

        // ---------------- LIST ----------------
        [Fact]
        public async Task ListPoliciesAsync_ShouldPass()
        {
            var result = await _policyService.ListAsync(
                Guid.Parse("b875bb95-e2c6-4415-bdd0-da6d8b659193"), 1, true, null, default);

            result.Should().NotBeEmpty();
            await LogResult(nameof(ListPoliciesAsync_ShouldPass), true, new { Active = true }, 200);
        }

        // ---------------- UPDATE ----------------
        [Fact]
        public async Task UpdatePolicyAsync_ShouldPass()
        {
            var existing = _dbContext.AttendancePolicies
                .AsNoTracking()
                .First();

            var dto = new AttendancePolicyUpdateDto
            {
                PolicyName = $"Updated_{Guid.NewGuid()}",
                Description = "Updated test policy",
                EffectiveFrom = existing.EffectiveFrom,
                EffectiveTo = existing.EffectiveTo,
                IsActive = true
            };

            var result = await _policyService.UpdateAsync(existing.PolicyId, dto, 7, "update test", default);

            result.PolicyName.Should().Be(dto.PolicyName);

            await LogResult(nameof(UpdatePolicyAsync_ShouldPass), true, dto, 200);
        }


        // ---------------- ACTIVATE ----------------
        [Fact]
        public async Task ActivatePolicyAsync_ShouldPass()
        {
            var existing = _dbContext.AttendancePolicies.AsNoTracking().First();

            await _policyService.ActivateAsync(existing.PolicyId, true, 7, "activate test", default);

            var reloaded = await _dbContext.AttendancePolicies
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PolicyId == existing.PolicyId);

            reloaded!.IsActive.Should().BeTrue();

            await LogResult(nameof(ActivatePolicyAsync_ShouldPass), true, new { existing.PolicyId }, 200);
        }

        // ---------------- DELETE ----------------
        [Fact]
        public async Task DeletePolicyAsync_ShouldPass()
        {
            var existing = _dbContext.AttendancePolicies.AsNoTracking().First();

            await _policyService.DeleteAsync(existing.PolicyId, 7, "delete test", default);

            var reloaded = await _dbContext.AttendancePolicies
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PolicyId == existing.PolicyId);

            reloaded!.IsActive.Should().BeFalse();

            await LogResult(nameof(DeletePolicyAsync_ShouldPass), true, new { existing.PolicyId }, 200);
        }
    }
}
*/