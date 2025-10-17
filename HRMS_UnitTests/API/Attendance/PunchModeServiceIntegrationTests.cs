using FluentAssertions;
using HRMS_Application.Services.Attendance;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_Infrastructure.Repository.Audit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HRMS_UnitTests.API.Attendance
{
    public class PunchModeServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly DbContextOptions<HRMSDbContext> _options;
        private readonly PunchModeService _service;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory = Path.Combine(SolutionRoot, "TestLogs", "Attendance");
        private static readonly string LogFile = Path.Combine(LogDirectory, "PunchModeServiceLifecycleResults.txt");

        public PunchModeServiceIntegrationTests()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", false, true)
                .Build();

            _options = new DbContextOptionsBuilder<HRMSDbContext>()
                .UseNpgsql(config.GetConnectionString("DefaultConnection"))
                .Options;

            var dbContext = new HRMSDbContext(_options);
            var auditRepo = new AuditRepository(dbContext);
            var repo = new PunchModeRepository(dbContext, auditRepo);
            _service = new PunchModeService(repo);
        }

        // ✅ Corrected helper method
        private HRMSDbContext CreateContext() => new HRMSDbContext(_options);

        private Task Log(string step, bool passed, object? data = null, string? message = null)
        {
            Directory.CreateDirectory(LogDirectory);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            };

            var sb = new StringBuilder();
            sb.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] STEP: {step}");
            sb.AppendLine($"STATUS: {(passed ? "✅ PASS" : "❌ FAIL")}");
            if (data != null) sb.AppendLine($"DATA: {JsonSerializer.Serialize(data, options)}");
            if (!string.IsNullOrEmpty(message)) sb.AppendLine($"MESSAGE: {message}");
            sb.AppendLine("--------------------------------------------------");

            lock (_fileLock)
            {
                File.AppendAllText(LogFile, sb.ToString());
            }

            return Task.CompletedTask;
        }

        [Fact(DisplayName = "Full PunchMode Lifecycle - Create, Update, Get, List, Deactivate, Reactivate")]
        public async Task PunchMode_FullLifecycle_ShouldWorkCorrectly()
        {
            // ---------- STEP 1: CREATE ----------
            var uniqueSuffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
            var uniqueName = $"PunchMode_{uniqueSuffix}";

            var createDto = new PunchModeCreateDto(uniqueName);
            var created = await _service.CreateAsync(createDto, 4, "integration create", default);

            created.Should().NotBeNull();
            created.PunchModeName.Should().Be(uniqueName);
            await Log("CREATE", true, created);

            using (var ctx = CreateContext())
            {
                var dbCreated = await ctx.PunchModeMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.PunchModeId == created.PunchModeId);
                dbCreated.Should().NotBeNull();
                dbCreated!.PunchModeName.Should().Be(uniqueName);
                dbCreated.IsActive.Should().BeTrue();
            }

            // ---------- STEP 2: UPDATE ----------
            var updateSuffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
            var updatedName = $"UpdatedMode_{updateSuffix}";
            var updateDto = new PunchModeUpdateDto(updatedName);

            var updated = await _service.UpdateAsync(created.PunchModeId, updateDto, 4, "integration update", default);

            updated.Should().NotBeNull();
            updated.PunchModeName.Should().Be(updatedName);
            await Log("UPDATE", true, updated);

            using (var ctx = CreateContext())
            {
                var dbUpdated = await ctx.PunchModeMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.PunchModeId == created.PunchModeId);
                dbUpdated.Should().NotBeNull();
                dbUpdated!.PunchModeName.Should().Be(updatedName);
            }

            // ---------- STEP 3: GET ----------
            var fetched = await _service.GetAsync(created.PunchModeId, default);
            fetched.Should().NotBeNull();
            fetched!.PunchModeId.Should().Be(created.PunchModeId);
            fetched.PunchModeName.Should().Be(updatedName);
            await Log("GET", true, fetched);

            // ---------- STEP 4: LIST ----------
            var pagedStatuses = await _service.ListAsync(isActive: null, q: null, page: 1, pageSize: 100);
            pagedStatuses.Should().NotBeNull();
            pagedStatuses.Items.Should().NotBeEmpty();
            pagedStatuses.Items.Should().Contain(x => x.PunchModeId == created.PunchModeId);
            await Log("LIST", true, new { Count = pagedStatuses.Items.Count });

            // ---------- STEP 5: DEACTIVATE ----------
            await _service.ActivateAsync(created.PunchModeId, false, 4, "integration deactivate", default);

            using (var ctx = CreateContext())
            {
                var deactivated = await ctx.PunchModeMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.PunchModeId == created.PunchModeId);
                deactivated.Should().NotBeNull();
                deactivated!.IsActive.Should().BeFalse();
                await Log("DEACTIVATE", true, new { deactivated.PunchModeId, deactivated.IsActive });
            }

            // ---------- STEP 6: REACTIVATE ----------
            await _service.ActivateAsync(created.PunchModeId, true, 4, "integration reactivate", default);

            using (var ctx = CreateContext())
            {
                var reactivated = await ctx.PunchModeMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.PunchModeId == created.PunchModeId);
                reactivated.Should().NotBeNull();
                reactivated!.IsActive.Should().BeTrue();
                await Log("REACTIVATE", true, new { reactivated.PunchModeId, reactivated.IsActive });
            }

            // ---------- CLEANUP ----------
            await _service.ActivateAsync(created.PunchModeId, false, 4, "integration cleanup", default);

            using (var ctx = CreateContext())
            {
                var final = await ctx.PunchModeMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.PunchModeId == created.PunchModeId);
                final.Should().NotBeNull();
                final!.IsActive.Should().BeFalse();
                await Log("CLEANUP", true, new { final.PunchModeId, final.IsActive });
            }
        }
    }
}
