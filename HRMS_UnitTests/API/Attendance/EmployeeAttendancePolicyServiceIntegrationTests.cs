using FluentAssertions;
using HRMS_Application.Services.Attendance;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_Infrastructure.Repository.Audit;
using HRMS_UnitTests.TestHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HRMS_UnitTests.API.Attendance
{
    public class EmployeeAttendancePolicyServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly HRMSDbContext _dbContext;
        private readonly EmployeeAttendancePolicyService _empPolicyService;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "EmployeeAttendancePolicyService");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "EmpPolicyServiceTestResults.txt");

        public EmployeeAttendancePolicyServiceIntegrationTests()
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

            var repo = new EmployeeAttendancePolicyRepository(_dbContext);
            var auditRepo = new AuditRepository(_dbContext);
            var fakeHttpContext = new FakeHttpContextAccessor(7, "Muralitharan", "HR Manager");
            var currentUser = new CurrentUserAccessor(fakeHttpContext, _dbContext);

            _empPolicyService = new EmployeeAttendancePolicyService(repo, auditRepo, _dbContext);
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
        public async Task CreateEmployeePolicyAsync_ShouldPass()
        {
            var dto = new EmployeeAttendancePolicyCreateDto
            {
                UserId = 7,
                PolicyId = 1,
                EffectiveFrom = DateOnly.FromDateTime(DateTime.Today.AddDays(new Random().Next(1, 1000))),
                EffectiveTo = DateOnly.FromDateTime(DateTime.Today).AddMonths(3)
            };

            var result = await _empPolicyService.CreateAsync(dto, 7, "assign test policy", default);

            result.Should().NotBeNull();
            result.UserId.Should().Be(dto.UserId);

            await LogResult(nameof(CreateEmployeePolicyAsync_ShouldPass), true, dto, 201);
        }


        // ---------------- GET ----------------
        [Fact]
        public async Task GetEmployeePolicyAsync_ShouldPass()
        {
            var existing = _dbContext.EmployeeAttendancePolicies
                .AsNoTracking()
                .First();

            var result = await _empPolicyService.GetAsync(existing.MappingId, default);

            result.Should().NotBeNull();
            result!.MappingId.Should().Be(existing.MappingId);

            await LogResult(nameof(GetEmployeePolicyAsync_ShouldPass), true, new { existing.MappingId }, 200);
        }

        // ---------------- LIST ----------------
        [Fact]
        public async Task ListEmployeePoliciesAsync_ShouldPass()
        {
            var result = await _empPolicyService.ListAsync(7, true, default);
            result.Should().NotBeEmpty();

            await LogResult(nameof(ListEmployeePoliciesAsync_ShouldPass), true, new { UserId = 7 }, 200);
        }

        // ---------------- UPDATE ----------------
        [Fact]
        public async Task UpdateEmployeePolicyAsync_ShouldPass()
        {
            var existing = _dbContext.EmployeeAttendancePolicies
                .AsNoTracking()
                .First();

            var dto = new EmployeeAttendancePolicyUpdateDto
            {
                PolicyId = existing.PolicyId,
                EffectiveFrom = existing.EffectiveFrom,
                EffectiveTo = DateOnly.FromDateTime(DateTime.Today).AddMonths(6),
                IsActive = true
            };

            var result = await _empPolicyService.UpdateAsync(existing.MappingId, dto, 7, "update test", default);

            result.EffectiveTo.Should().Be(dto.EffectiveTo);
            await LogResult(nameof(UpdateEmployeePolicyAsync_ShouldPass), true, dto, 200);
        }

        // ---------------- ACTIVATE ----------------
        [Fact]
        public async Task ActivateEmployeePolicyAsync_ShouldPass()
        {
            var existing = _dbContext.EmployeeAttendancePolicies
                .AsNoTracking()
                .First();

            await _empPolicyService.ActivateAsync(existing.MappingId, true, 7, "activate test", default);

            var reloaded = await _empPolicyService.GetAsync(existing.MappingId, default);
            reloaded!.IsActive.Should().BeTrue();

            await LogResult(nameof(ActivateEmployeePolicyAsync_ShouldPass), true, new { existing.MappingId }, 200);
        }

        // ---------------- DELETE ----------------
        [Fact]
        public async Task DeleteEmployeePolicyAsync_ShouldPass()
        {
            var existing = _dbContext.EmployeeAttendancePolicies
                .AsNoTracking()
                .First();

            await _empPolicyService.DeleteAsync(existing.MappingId, 7, "delete test", default);

            var reloaded = await _empPolicyService.GetAsync(existing.MappingId, default);
            reloaded!.IsActive.Should().BeFalse();

            await LogResult(nameof(DeleteEmployeePolicyAsync_ShouldPass), true, new { existing.MappingId }, 200);
        }
    }
}
