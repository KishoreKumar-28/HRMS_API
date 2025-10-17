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
    public class AttendanceLocationServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly string _connectionString;
        private readonly DbContextOptions<HRMSDbContext> _options;
        private readonly AttendanceLocationService _locationService;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "Attendance");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "LocationServiceTestResults.txt");

        public AttendanceLocationServiceIntegrationTests()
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
            var repo = new AttendanceLocationRepository(dbContext, auditRepo);
            _locationService = new AttendanceLocationService(repo);
        }

        private HRMSDbContext CreateNewContext() => new(_options);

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
                File.AppendAllTextAsync(LogFile, logEntry.ToString());
            }

            return Task.CompletedTask;
        }

        [Fact(DisplayName = "Full Location Lifecycle - Create, Update, Get, List, Activate, Delete")]
        public async Task AttendanceLocation_FullLifecycle_ShouldWorkWithoutAffectingExistingData()
        {
            // ---------- STEP 1: CREATE ----------
            var createDto = new LocationCreateDto($"Loc_{Guid.NewGuid():N}", 12.9m, 77.6m, 100, false, true);
            var created = await _locationService.CreateAsync(createDto, 4, "integration create test", default);
            created.Should().NotBeNull();
            await LogResult("CREATE", true, created);

            using (var verifyCtx = CreateNewContext())
            {
                var dbCreated = await verifyCtx.AttendanceLocations
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.LocationId == created.LocationId);
                dbCreated.Should().NotBeNull();
                dbCreated!.LocationName.Should().Be(createDto.LocationName);
            }

            // ---------- STEP 2: UPDATE ----------
            var updateDto = new LocationUpdateDto($"Updated_{Guid.NewGuid():N}", 13.5m, 77.8m, 150, true, true);
            var updated = await _locationService.UpdateAsync(created.LocationId, updateDto, 4, "integration update test", default);
            updated.Should().NotBeNull();
            updated.LocationName.Should().Be(updateDto.LocationName);
            await LogResult("UPDATE", true, updated);

            using (var verifyCtx = CreateNewContext())
            {
                var dbUpdated = await verifyCtx.AttendanceLocations
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.LocationId == created.LocationId);
                dbUpdated.Should().NotBeNull();
                dbUpdated!.LocationName.Should().Be(updateDto.LocationName);
                dbUpdated.Latitude.Should().Be(updateDto.Latitude);
                dbUpdated.Longitude.Should().Be(updateDto.Longitude);
            }

            // ---------- STEP 3: GET ----------
            var fetched = await _locationService.GetAsync(created.LocationId, default);
            fetched.Should().NotBeNull();
            fetched!.LocationId.Should().Be(created.LocationId);
            fetched.LocationName.Should().Be(updateDto.LocationName);
            await LogResult("GET", true, fetched);

            // ---------- STEP 4: LIST ----------
            var all = await _locationService.ListAsync(true, null, default);
            all.Should().Contain(x => x.LocationId == created.LocationId);
            await LogResult("LIST", true, new { Count = all.Count, ContainsCreated = true });

            // ---------- STEP 5: DELETE ----------
            await _locationService.DeleteAsync(created.LocationId, 4, "integration delete test", default);
            using (var verifyCtx = CreateNewContext())
            {
                var deletedEntity = await verifyCtx.AttendanceLocations
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.LocationId == created.LocationId);
                deletedEntity.Should().NotBeNull();
                deletedEntity!.IsActive.Should().BeFalse();
                await LogResult("DELETE", true, new { created.LocationId, deletedEntity.IsActive });
            }

            // ---------- STEP 6: ACTIVATE ----------
            await _locationService.ActivateAsync(created.LocationId, true, 4, "integration activate test", default);
            using (var verifyCtx = CreateNewContext())
            {
                var reactivated = await verifyCtx.AttendanceLocations
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.LocationId == created.LocationId);
                reactivated.Should().NotBeNull();
                reactivated!.IsActive.Should().BeTrue();
                await LogResult("ACTIVATE", true, new { reactivated.LocationId, reactivated.IsActive });
            }

            // ---------- CLEANUP ----------
            await _locationService.ActivateAsync(created.LocationId, false, 4, "integration deactivate cleanup", default);
            using (var verifyCtx = CreateNewContext())
            {
                var final = await verifyCtx.AttendanceLocations
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.LocationId == created.LocationId);
                final.Should().NotBeNull();
                final!.IsActive.Should().BeFalse();
                await LogResult("CLEANUP", true, new { final.LocationId, final.IsActive });
            }
        }
    }
}
