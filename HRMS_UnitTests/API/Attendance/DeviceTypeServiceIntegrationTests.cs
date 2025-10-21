using FluentAssertions;
using HRMS_Application.Services.Attendance;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Infrastructure.Repository.Audit;
using HRMS_Infrastructure.Repository.Attendance;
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
    public class DeviceTypeServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly string _connectionString;
        private readonly DbContextOptions<HRMSDbContext> _options;
        private readonly DeviceTypeService _service;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "Attendance");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "DeviceTypeLifecycleResults.txt");

        public DeviceTypeServiceIntegrationTests()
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
            var repo = new DeviceTypeRepository(db, audit);
            _service = new DeviceTypeService(repo);
        }

        private HRMSDbContext CreateContext() => new HRMSDbContext(_options);

        private Task LogResult(string step, bool passed, object? data = null, string? message = null)
        {
            Directory.CreateDirectory(LogDirectory);

            var log = new StringBuilder();
            log.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] STEP: {step}");
            log.AppendLine($"STATUS: {(passed ? "✅ PASS" : "❌ FAIL")}");
            if (data != null)
                log.AppendLine($"DATA: {System.Text.Json.JsonSerializer.Serialize(data, new System.Text.Json.JsonSerializerOptions
                {
                    WriteIndented = true,
                    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
                })}");
            if (!string.IsNullOrEmpty(message))
                log.AppendLine($"MESSAGE: {message}");
            log.AppendLine("--------------------------------------------------");

            lock (_fileLock)
            {
                File.AppendAllText(LogFile, log.ToString());
            }

            return Task.CompletedTask;
        }

        [Fact(DisplayName = "Full DeviceType Lifecycle - Create, Update, Get, List, Deactivate, Reactivate")]
        public async Task DeviceType_FullLifecycle_ShouldWorkCorrectly()
        {
            // ---------- STEP 1: CREATE ----------
            // Generate unique name under 30 chars
            var uniqueSuffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(); // 6-char random
            var uniqueName = $"BioReader_{uniqueSuffix}"; // Always < 30 chars

            var createDto = new DeviceTypeCreateDto(uniqueName);
            var created = await _service.CreateAsync(createDto, 4, "integration create", default);

            created.Should().NotBeNull();
            created.DeviceTypeName.Should().Be(uniqueName);
            await LogResult("CREATE", true, created);

            using (var ctx = CreateContext())
            {
                var dbCreated = await ctx.DeviceTypeMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DeviceTypeId == created.DeviceTypeId);
                dbCreated.Should().NotBeNull();
                dbCreated!.DeviceTypeName.Should().Be(uniqueName);
                dbCreated.IsActive.Should().BeTrue();
            }

            // ---------- STEP 2: UPDATE ----------
            var updateSuffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
            var updatedName = $"UpdatedType_{updateSuffix}"; // under 30 chars
            var updateDto = new DeviceTypeUpdateDto(updatedName);

            var updated = await _service.UpdateAsync(created.DeviceTypeId, updateDto, 4, "integration update", default);

            updated.Should().NotBeNull();
            updated.DeviceTypeName.Should().Be(updatedName);
            await LogResult("UPDATE", true, updated);

            using (var ctx = CreateContext())
            {
                var dbUpdated = await ctx.DeviceTypeMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DeviceTypeId == created.DeviceTypeId);
                dbUpdated.Should().NotBeNull();
                dbUpdated!.DeviceTypeName.Should().Be(updatedName);
            }

            // ---------- STEP 3: GET ----------
            var fetched = await _service.GetAsync(created.DeviceTypeId, default);
            fetched.Should().NotBeNull();
            fetched!.DeviceTypeId.Should().Be(created.DeviceTypeId);
            fetched.DeviceTypeName.Should().Be(updatedName);
            await LogResult("GET", true, fetched);

            // ---------- STEP 4: LIST ----------
            var pagedStatuses = await _service.ListAsync(isActive: null, q: null, page: 1, pageSize: 100);
            pagedStatuses.Should().NotBeNull();
            pagedStatuses.Items.Should().NotBeEmpty();
            pagedStatuses.Items.Should().Contain(x => x.DeviceTypeId == created.DeviceTypeId);
            await LogResult("LIST", true, new { Count = pagedStatuses.Items.Count });

            // ---------- STEP 5: DEACTIVATE ----------
            await _service.ActivateAsync(created.DeviceTypeId, false, 4, "integration deactivate", default);

            using (var ctx = CreateContext())
            {
                var deactivated = await ctx.DeviceTypeMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DeviceTypeId == created.DeviceTypeId);
                deactivated.Should().NotBeNull();
                deactivated!.IsActive.Should().BeFalse();
                await LogResult("DEACTIVATE", true, new { deactivated.DeviceTypeId, deactivated.IsActive });
            }

            // ---------- STEP 6: REACTIVATE ----------
            await _service.ActivateAsync(created.DeviceTypeId, true, 4, "integration reactivate", default);

            using (var ctx = CreateContext())
            {
                var reactivated = await ctx.DeviceTypeMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DeviceTypeId == created.DeviceTypeId);
                reactivated.Should().NotBeNull();
                reactivated!.IsActive.Should().BeTrue();
                await LogResult("REACTIVATE", true, new { reactivated.DeviceTypeId, reactivated.IsActive });
            }

            // ---------- CLEANUP ----------
            await _service.ActivateAsync(created.DeviceTypeId, false, 4, "integration cleanup", default);

            using (var ctx = CreateContext())
            {
                var final = await ctx.DeviceTypeMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.DeviceTypeId == created.DeviceTypeId);
                final.Should().NotBeNull();
                final!.IsActive.Should().BeFalse();
                await LogResult("CLEANUP", true, new { final.DeviceTypeId, final.IsActive });
            }
        }
    }
}
