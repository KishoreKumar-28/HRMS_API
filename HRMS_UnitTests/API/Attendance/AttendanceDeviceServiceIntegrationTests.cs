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
            Path.Combine(SolutionRoot, "TestLogs", "AttendanceDeviceService");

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

            // Initialize one-time service context
            var dbContext = new HRMSDbContext(_options);
            var auditRepo = new AuditRepository(dbContext);
            var repo = new AttendanceDeviceRepository(dbContext, auditRepo);
            _deviceService = new AttendanceDeviceService(repo);
        }

        private HRMSDbContext CreateNewContext()
        {
            return new HRMSDbContext(_options);
        }

        private async Task LogResult(string step, bool passed, object? data = null, string? message = null)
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
                File.AppendAllTextAsync(LogFile, logEntry.ToString());
            }
        }

        [Fact(DisplayName = "Full Device Lifecycle - Create, Update, Get, List, Delete, Activate")]
        public async Task AttendanceDevice_FullLifecycle_ShouldWorkWithoutAffectingExistingData()
        {
            // ---------- STEP 1: CREATE ----------
            var createDto = new AttendanceDeviceCreateDto($"Device_{Guid.NewGuid():N}", 1, true);
            var created = await _deviceService.CreateAsync(createDto, 4, "integration create test", default);

            created.Should().NotBeNull();
            await LogResult("CREATE", true, created);

            using (var verifyCtx = CreateNewContext())
            {
                var dbCreated = await verifyCtx.AttendanceDevices
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DeviceId == created.DeviceId);
                dbCreated.Should().NotBeNull();
                dbCreated!.DeviceName.Should().Be(createDto.DeviceName);
            }

            // ---------- STEP 2: UPDATE ----------
            var updateDto = new AttendanceDeviceUpdateDto($"Updated_{Guid.NewGuid():N}", 1, true);
            var updated = await _deviceService.UpdateAsync(created.DeviceId, updateDto, 4, "integration update test", default);

            updated.Should().NotBeNull();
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
            var fetched = await _deviceService.GetAsync(created.DeviceId, default);
            fetched.Should().NotBeNull();
            fetched!.DeviceId.Should().Be(created.DeviceId);
            fetched.DeviceName.Should().Be(updateDto.DeviceName);
            await LogResult("GET", true, fetched);

            // ---------- STEP 4: LIST ----------
            var allDevices = await _deviceService.ListAsync(null, null, default);
            allDevices.Should().Contain(x => x.DeviceId == created.DeviceId);
            await LogResult("LIST", true, new { Count = allDevices.Count, ContainsCreated = true });

            // ---------- STEP 5: DELETE ----------
            await _deviceService.DeleteAsync(created.DeviceId, 4, "integration delete test", default);

            using (var verifyCtx = CreateNewContext())
            {
                var deletedEntity = await verifyCtx.AttendanceDevices
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DeviceId == created.DeviceId);
                deletedEntity.Should().NotBeNull();
                deletedEntity!.IsActive.Should().BeFalse();
                await LogResult("DELETE", true, new { created.DeviceId, deletedEntity.IsActive });
            }

            // ---------- STEP 6: ACTIVATE ----------
            await _deviceService.ActivateAsync(created.DeviceId, true, 4, "integration activate test", default);

            using (var verifyCtx = CreateNewContext())
            {
                var reactivatedEntity = await verifyCtx.AttendanceDevices
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DeviceId == created.DeviceId);
                reactivatedEntity.Should().NotBeNull();
                reactivatedEntity!.IsActive.Should().BeTrue();
                await LogResult("ACTIVATE", true, new { reactivatedEntity.DeviceId, reactivatedEntity.IsActive });
            }

            // ---------- CLEANUP ----------
            await _deviceService.ActivateAsync(created.DeviceId, false, 4, "integration deactivate cleanup", default);

            using (var verifyCtx = CreateNewContext())
            {
                var finalEntity = await verifyCtx.AttendanceDevices
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DeviceId == created.DeviceId);
                finalEntity!.IsActive.Should().BeFalse();
                await LogResult("CLEANUP", true, new { finalEntity.DeviceId, finalEntity.IsActive });
            }
        }
    }
}
*/