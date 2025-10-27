/*using FluentAssertions;
using HRMS_Application.Services.Attendance;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_Infrastructure.Repository.Audit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace HRMS_UnitTests.API.Attendance
{
    public sealed class EmployeeAttendancePolicyServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly string _connectionString;
        private readonly DbContextOptions<HRMSDbContext> _options;
        private readonly EmployeeAttendancePolicyService _service;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;
        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "Attendance");
        private static readonly string LogFile =
            Path.Combine(LogDirectory, "EmployeeAttendancePolicyLifecycle.txt");

        public EmployeeAttendancePolicyServiceIntegrationTests()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            _connectionString = config.GetConnectionString("DefaultConnection")!;
            _options = new DbContextOptionsBuilder<HRMSDbContext>()
                .UseNpgsql(_connectionString)
                .Options;

            var db = new HRMSDbContext(_options);
            var audit = new AuditRepository(db);
            var repo = new EmployeeAttendancePolicyRepository(db);
            _service = new EmployeeAttendancePolicyService(repo, audit, db);
        }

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
                File.AppendAllText(LogFile, logEntry.ToString());
            return Task.CompletedTask;
        }

        [Fact(DisplayName = "EmployeeAttendancePolicy - Full Lifecycle (Create, Update, Get, List, Deactivate, Reactivate)")]
        public async Task EmployeeAttendancePolicy_FullLifecycle_ShouldWork()
        {
            var ct = CancellationToken.None;

            // ---------- CREATE ----------
            var createDto = new EmployeeAttendancePolicyCreateDto
            {
                UserId = 4,
                PolicyId = 1,
                EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),
                EffectiveTo = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(1))
            };

            var created = await _service.CreateAsync(createDto, createdBy: 4, reasonText: "integration create", ct);
            created.Should().NotBeNull();
            created.UserId.Should().Be(createDto.UserId);
            await LogResult("CREATE", true, created);

            // ---------- GET ----------
            var fetched = await _service.GetAsync(created.MappingId, ct);
            fetched.Should().NotBeNull();
            fetched!.PolicyId.Should().Be(createDto.PolicyId);
            await LogResult("GET", true, fetched);

            // ---------- LIST ----------
            var list = await _service.ListAsync(created.UserId, true, ct);
            list.Should().NotBeNull();
            list.Should().Contain(x => x.MappingId == created.MappingId);
            await LogResult("LIST", true, new { Count = list.Count });

            // ---------- UPDATE ----------
            var updateDto = new EmployeeAttendancePolicyUpdateDto
            {
                PolicyId = 2,
                EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-2)),
                EffectiveTo = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(2)),
                IsActive = true
            };

            var updated = await _service.UpdateAsync(created.MappingId, updateDto, editedBy: 4, reasonText: "integration update", ct);
            updated.Should().NotBeNull();
            updated.PolicyId.Should().Be(updateDto.PolicyId);
            await LogResult("UPDATE", true, updated);

            // ---------- DEACTIVATE ----------
            await _service.ActivateAsync(created.MappingId, active: false, editedBy: 4, reasonText: "integration deactivate", ct);
            var listAfterDeactivate = await _service.ListAsync(created.UserId, false, ct);
            listAfterDeactivate.Should().Contain(x => x.MappingId == created.MappingId);
            await LogResult("DEACTIVATE", true, new { Count = listAfterDeactivate.Count });

            // ---------- REACTIVATE ----------
            await _service.ActivateAsync(created.MappingId, active: true, editedBy: 4, reasonText: "integration reactivate", ct);
            var listAfterReactivate = await _service.ListAsync(created.UserId, true, ct);
            listAfterReactivate.Should().Contain(x => x.MappingId == created.MappingId);
            await LogResult("REACTIVATE", true, new { Count = listAfterReactivate.Count });

            // ---------- CLEANUP ----------
            await _service.DeleteAsync(created.MappingId, editedBy: 4, reasonText: "integration cleanup", ct);
            var listAfterCleanup = await _service.ListAsync(created.UserId, false, ct);
            listAfterCleanup.Should().Contain(x => x.MappingId == created.MappingId);
            await LogResult("CLEANUP", true, new { Count = listAfterCleanup.Count });
        }
    }
}
*/