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
    public class PunchTypeServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly DbContextOptions<HRMSDbContext> _options;
        private readonly PunchTypeService _service;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory = Path.Combine(SolutionRoot, "TestLogs", "Attendance");
        private static readonly string LogFile = Path.Combine(LogDirectory, "PunchTypeServiceLifecycleResults.txt");

        public PunchTypeServiceIntegrationTests()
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
            var repo = new PunchTypeRepository(dbContext, auditRepo);
            _service = new PunchTypeService(repo);
        }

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

        [Fact(DisplayName = "Full PunchType Lifecycle - Create, Update, Get, List, Deactivate, Reactivate")]
        public async Task PunchType_FullLifecycle_ShouldWorkCorrectly()
        {
            // ---------- STEP 1: CREATE ----------
            var uniqueSuffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
            var uniqueName = $"PunchType_{uniqueSuffix}";

            var createDto = new PunchTypeCreateDto(uniqueName);
            var created = await _service.CreateAsync(createDto, 4, "integration create", default);

            created.Should().NotBeNull();
            created.PunchTypeName.Should().Be(uniqueName);
            await Log("CREATE", true, created);

            using (var ctx = CreateContext())
            {
                var dbCreated = await ctx.PunchTypeMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.PunchTypeId == created.PunchTypeId);
                dbCreated.Should().NotBeNull();
                dbCreated!.PunchTypeName.Should().Be(uniqueName);
                dbCreated.IsActive.Should().BeTrue();
            }

            // ---------- STEP 2: UPDATE ----------
            var updateSuffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
            var updatedName = $"UpdatedPT_{updateSuffix}";
            var updateDto = new PunchTypeUpdateDto(updatedName);

            var updated = await _service.UpdateAsync(created.PunchTypeId, updateDto, 4, "integration update", default);

            updated.Should().NotBeNull();
            updated.PunchTypeName.Should().Be(updatedName);
            await Log("UPDATE", true, updated);

            using (var ctx = CreateContext())
            {
                var dbUpdated = await ctx.PunchTypeMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.PunchTypeId == created.PunchTypeId);
                dbUpdated.Should().NotBeNull();
                dbUpdated!.PunchTypeName.Should().Be(updatedName);
            }

            // ---------- STEP 3: GET ----------
            var fetched = await _service.GetAsync(created.PunchTypeId, default);
            fetched.Should().NotBeNull();
            fetched!.PunchTypeId.Should().Be(created.PunchTypeId);
            fetched.PunchTypeName.Should().Be(updatedName);
            await Log("GET", true, fetched);

            // ---------- STEP 4: LIST ----------
            var pagedStatuses = await _service.ListAsync(isActive: null, q: null, page: 1, pageSize: 100);
            pagedStatuses.Should().NotBeNull();
            pagedStatuses.Items.Should().NotBeEmpty();
            pagedStatuses.Items.Should().Contain(x => x.PunchTypeId == created.PunchTypeId);
            await Log("LIST", true, new { Count = pagedStatuses.Items.Count });

            // ---------- STEP 5: DEACTIVATE ----------
            await _service.ActivateAsync(created.PunchTypeId, false, 4, "integration deactivate", default);

            using (var ctx = CreateContext())
            {
                var deactivated = await ctx.PunchTypeMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.PunchTypeId == created.PunchTypeId);
                deactivated.Should().NotBeNull();
                deactivated!.IsActive.Should().BeFalse();
                await Log("DEACTIVATE", true, new { deactivated.PunchTypeId, deactivated.IsActive });
            }

            // ---------- STEP 6: REACTIVATE ----------
            await _service.ActivateAsync(created.PunchTypeId, true, 4, "integration reactivate", default);

            using (var ctx = CreateContext())
            {
                var reactivated = await ctx.PunchTypeMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.PunchTypeId == created.PunchTypeId);
                reactivated.Should().NotBeNull();
                reactivated!.IsActive.Should().BeTrue();
                await Log("REACTIVATE", true, new { reactivated.PunchTypeId, reactivated.IsActive });
            }

            // ---------- CLEANUP ----------
            await _service.ActivateAsync(created.PunchTypeId, false, 4, "integration cleanup", default);

            using (var ctx = CreateContext())
            {
                var final = await ctx.PunchTypeMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.PunchTypeId == created.PunchTypeId);
                final.Should().NotBeNull();
                final!.IsActive.Should().BeFalse();
                await Log("CLEANUP", true, new { final.PunchTypeId, final.IsActive });
            }
        }
    }
}
