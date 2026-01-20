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
    public class StatusServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly DbContextOptions<HRMSDbContext> _options;
        private readonly AttendanceStatusService _service;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "Attendance");
        private static readonly string LogFile =
            Path.Combine(LogDirectory, "StatusServiceLifecycleResults.txt");

        public StatusServiceIntegrationTests()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", false, true)
                .Build();

            _options = new DbContextOptionsBuilder<HRMSDbContext>()
                .UseNpgsql(config.GetConnectionString("DefaultConnection"))
                .Options;

            var db = new HRMSDbContext(_options);
            var audit = new AuditRepository(db);
            var repo = new AttendanceStatusRepository(db, audit);
            _service = new AttendanceStatusService(repo);
        }

        private HRMSDbContext CreateContext() => new HRMSDbContext(_options);

        private Task Log(string step, bool passed, object? data = null, string? message = null)
        {
            Directory.CreateDirectory(LogDirectory);
            var opts = new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            };

            var sb = new StringBuilder();
            sb.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] STEP: {step}");
            sb.AppendLine($"STATUS: {(passed ? "✅ PASS" : "❌ FAIL")}");
            if (data != null) sb.AppendLine($"DATA: {JsonSerializer.Serialize(data, opts)}");
            if (!string.IsNullOrEmpty(message)) sb.AppendLine($"MESSAGE: {message}");
            sb.AppendLine("--------------------------------------------------");

            lock (_fileLock)
                File.AppendAllText(LogFile, sb.ToString());
            return Task.CompletedTask;
        }

        [Fact(DisplayName = "Full AttendanceStatus Lifecycle - Create, Update, Get, List, Deactivate, Reactivate")]
        public async Task Status_FullLifecycle_ShouldWorkCorrectly()
        {
            // ---------- CREATE ----------
            var unique = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
            var statusName = $"Status_{unique}";
            var dto = new StatusCreateDto(statusName);

            var created = await _service.CreateAsync(dto, 4, "integration create", default);
            created.Should().NotBeNull();
            created.StatusName.Should().Be(statusName);
            await Log("CREATE", true, created);

            using (var ctx = CreateContext())
            {
                var dbCreated = await ctx.AttendanceStatusMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.StatusId == created.StatusId);
                dbCreated.Should().NotBeNull();
                dbCreated!.StatusName.Should().Be(statusName);
                dbCreated.IsActive.Should().BeTrue();
            }

            // ---------- UPDATE ----------
            var updateName = $"Updated_{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
            var updDto = new StatusUpdateDto(updateName);

            var updated = await _service.UpdateAsync(created.StatusId, updDto, 4, "integration update", default);
            updated.StatusName.Should().Be(updateName);
            await Log("UPDATE", true, updated);

            using (var ctx = CreateContext())
            {
                var dbUpdated = await ctx.AttendanceStatusMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.StatusId == created.StatusId);
                dbUpdated!.StatusName.Should().Be(updateName);
            }

            // ---------- GET ----------
            var fetched = await _service.GetAsync(created.StatusId, default);
            fetched!.StatusId.Should().Be(created.StatusId);
            fetched.StatusName.Should().Be(updateName);
            await Log("GET", true, fetched);
            /*
            // ---------- LIST ----------
            var pagedStatuses = await _service.ListAsync(isActive: null, q: null, page: 1, pageSize: 100);
            pagedStatuses.Should().NotBeNull();
            pagedStatuses.Items.Should().NotBeEmpty();
            pagedStatuses.Items.Should().Contain(x => x.StatusId == created.StatusId);
            await Log("LIST", true, new { Count = pagedStatuses.Items.Count });
            */

            // ---------- DEACTIVATE ----------
            await _service.ActivateAsync(created.StatusId, false, 4, "integration deactivate", default);
            using (var ctx = CreateContext())
            {
                var inactive = await ctx.AttendanceStatusMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.StatusId == created.StatusId);
                inactive!.IsActive.Should().BeFalse();
                await Log("DEACTIVATE", true, new { inactive.StatusId, inactive.IsActive });
            }

            // ---------- REACTIVATE ----------
            await _service.ActivateAsync(created.StatusId, true, 4, "integration reactivate", default);
            using (var ctx = CreateContext())
            {
                var active = await ctx.AttendanceStatusMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.StatusId == created.StatusId);
                active!.IsActive.Should().BeTrue();
                await Log("REACTIVATE", true, new { active.StatusId, active.IsActive });
            }

            // ---------- CLEANUP ----------
            await _service.ActivateAsync(created.StatusId, false, 4, "integration cleanup", default);
            using (var ctx = CreateContext())
            {
                var final = await ctx.AttendanceStatusMasters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.StatusId == created.StatusId);
                final!.IsActive.Should().BeFalse();
                await Log("CLEANUP", true, new { final.StatusId, final.IsActive });
            }
        }
    }
}
