using FluentAssertions;
using HRMS_Application.Services.Attendance;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_Infrastructure.Repository.Audit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace HRMS_UnitTests.API.Attendance
{
    public class AttendanceDeviceServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly string _connectionString;
        private readonly DbContextOptions<HRMSDbContext> _options;
        private readonly AttendanceDeviceService _deviceService;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "Attendance");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "DeviceServiceLifecycleResults.txt");

        public AttendanceDeviceServiceIntegrationTests()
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
            var auditRepo = new AuditRepository(dbContext);
            var repo = new AttendanceDeviceRepository(dbContext, auditRepo);
            _deviceService = new AttendanceDeviceService(repo);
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

        [Fact(DisplayName = "Full Device Lifecycle - Create, Update, Get, List, Deactivate, Reactivate")]
        public async Task AttendanceDevice_FullLifecycle_ShouldWork_Correctly()
        {
            // ---------- STEP 1: CREATE ----------
            var createDto = new AttendanceDeviceCreateDto($"Device_{Guid.NewGuid():N}", 1);
            var created = await _deviceService.CreateAsync(createDto, createdBy: 4, reason: "integration create test");

            created.Should().NotBeNull();
            created.DeviceName.Should().Be(createDto.DeviceName);
            await LogResult("CREATE", true, created);

            using (var verifyCtx = CreateNewContext())
            {
                var dbCreated = await verifyCtx.AttendanceDevices
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DeviceId == created.DeviceId);
                dbCreated.Should().NotBeNull();
                dbCreated!.DeviceName.Should().Be(createDto.DeviceName);
                dbCreated.IsActive.Should().BeTrue();
            }

            // ---------- STEP 2: UPDATE ----------
            var updateDto = new AttendanceDeviceUpdateDto($"Updated_{Guid.NewGuid():N}", 1);
            var updated = await _deviceService.UpdateAsync(created.DeviceId, updateDto, editedBy: 4, reason: "integration update test");

            updated.Should().NotBeNull();
            updated.DeviceId.Should().Be(created.DeviceId);
            updated.DeviceName.Should().Be(updateDto.DeviceName);
            await LogResult("UPDATE", true, updated);

            using (var verifyCtx = CreateNewContext())
            {
                var dbUpdated = await verifyCtx.AttendanceDevices
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DeviceId == created.DeviceId);
                dbUpdated.Should().NotBeNull();
                dbUpdated!.DeviceName.Should().Be(updateDto.DeviceName);
            }

            // ---------- STEP 3: GET ----------
            var fetched = await _deviceService.GetAsync(created.DeviceId);
            fetched.Should().NotBeNull();
            fetched!.DeviceId.Should().Be(created.DeviceId);
            fetched.DeviceName.Should().Be(updateDto.DeviceName);
            await LogResult("GET", true, fetched);

            // ---------- STEP 4: LIST ----------
            var pagedDevices = await _deviceService.ListAsync(isActive: null, q: null, page: 1, pageSize: 100);
            pagedDevices.Should().NotBeNull();
            pagedDevices.Items.Should().NotBeEmpty();
            pagedDevices.Items.Should().Contain(x => x.DeviceId == created.DeviceId);
            await LogResult("LIST", true, new { Count = pagedDevices.Items.Count, ContainsCreated = true });

            // ---------- STEP 5: DEACTIVATE (Soft Delete) ----------
            await _deviceService.ActivateAsync(created.DeviceId, active: false, editedBy: 4, reason: "integration deactivate test");

            using (var verifyCtx = CreateNewContext())
            {
                var deactivated = await verifyCtx.AttendanceDevices
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DeviceId == created.DeviceId);
                deactivated.Should().NotBeNull();
                deactivated!.IsActive.Should().BeFalse();
                await LogResult("DEACTIVATE", true, new { deactivated.DeviceId, deactivated.IsActive });
            }

            // ---------- STEP 6: REACTIVATE ----------
            await _deviceService.ActivateAsync(created.DeviceId, active: true, editedBy: 4, reason: "integration reactivate test");

            using (var verifyCtx = CreateNewContext())
            {
                var reactivated = await verifyCtx.AttendanceDevices
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DeviceId == created.DeviceId);
                reactivated.Should().NotBeNull();
                reactivated!.IsActive.Should().BeTrue();
                await LogResult("REACTIVATE", true, new { reactivated.DeviceId, reactivated.IsActive });
            }

            // ---------- CLEANUP ----------
            await _deviceService.ActivateAsync(created.DeviceId, active: false, editedBy: 4, reason: "integration cleanup test");

            using (var verifyCtx = CreateNewContext())
            {
                var final = await verifyCtx.AttendanceDevices
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DeviceId == created.DeviceId);
                final!.IsActive.Should().BeFalse();
                await LogResult("CLEANUP", true, new { final.DeviceId, final.IsActive });
            }
        }
    }
}
