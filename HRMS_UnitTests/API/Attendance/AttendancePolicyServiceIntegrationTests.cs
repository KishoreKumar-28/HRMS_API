////using FluentAssertions;
////using HRMS_Application.Services.Attendance;
////using HRMS_Domain.Context;
////using HRMS_Domain.Models.DTOs.Attendance;
////using HRMS_Infrastructure.Repository.Attendance;
////using HRMS_Infrastructure.Repository.Audit;
////using Microsoft.EntityFrameworkCore;
////using Microsoft.Extensions.Configuration;
////using System;
////using System.IO;
////using System.Linq;
////using System.Text;
////using System.Threading.Tasks;
////using Xunit;

////namespace HRMS_UnitTests.API.Attendance
////{
////    public class AttendancePolicyServiceIntegrationTests
////    {
////        private static readonly object _fileLock = new();
////        private readonly string _connectionString;
////        private readonly DbContextOptions<HRMSDbContext> _options;
////        private readonly AttendancePolicyService _policyService;

////        private static readonly string SolutionRoot =
////            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

////        private static readonly string LogDirectory =
////            Path.Combine(SolutionRoot, "TestLogs", "Attendance");

////        private static readonly string LogFile =
////            Path.Combine(LogDirectory, "PolicyServiceLifecycleResults.txt");

////        public AttendancePolicyServiceIntegrationTests()
////        {
////            var config = new ConfigurationBuilder()
////                .SetBasePath(Directory.GetCurrentDirectory())
////                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
////                .Build();

////            _connectionString = config.GetConnectionString("DefaultConnection")!;
////            _options = new DbContextOptionsBuilder<HRMSDbContext>()
////                .UseNpgsql(_connectionString)
////                .Options;

////            var dbContext = new HRMSDbContext(_options);
////            var auditRepo = new AuditRepository(dbContext);
////            var repo = new AttendancePolicyRepository(dbContext, auditRepo);
////            _policyService = new AttendancePolicyService(repo);
////        }

////        private HRMSDbContext CreateNewContext()
////        {
////            return new HRMSDbContext(_options);
////        }

////        private Task LogResult(string step, bool passed, object? data = null, string? message = null)
////        {
////            Directory.CreateDirectory(LogDirectory);

////            var logEntry = new StringBuilder();
////            logEntry.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] STEP: {step}");
////            logEntry.AppendLine($"STATUS: {(passed ? "✅ PASS" : "❌ FAIL")}");
////            if (data != null)
////                logEntry.AppendLine($"DATA: {System.Text.Json.JsonSerializer.Serialize(data)}");
////            if (!string.IsNullOrEmpty(message))
////                logEntry.AppendLine($"MESSAGE: {message}");
////            logEntry.AppendLine("--------------------------------------------------");

////            lock (_fileLock)
////            {
////                File.AppendAllTextAsync(LogFile, logEntry.ToString());
////            }

////            return Task.CompletedTask;
////        }

////        [Fact(DisplayName = "Full Policy Lifecycle - Create, Update, Get, List, Delete, Activate, Cleanup")]
////        public async Task AttendancePolicy_FullLifecycle_ShouldWorkWithoutAffectingExistingData()
////        {
////            var companyId = Guid.Parse("b875bb95-e2c6-4415-bdd0-da6d8b659193");
////            short branchId = 1;
////            int userId = 7;

////            // ---------- STEP 1: CREATE ----------
////            var createDto = new AttendancePolicyCreateDto
////            {
////                PolicyName = $"Policy_{Guid.NewGuid():N}",
////                Description = "Integration test policy",
////                StandardWorkingHours = 8,
////                MinWorkingHours = 6,
////                MaxWorkingHours = 12,
////                BreakTime = 1,
////                IsBreakDeductible = true,
////                GracePeriodMinutes = 15,
////                MaxLateAllowedMinutes = 60,
////                EarlyGoingAllowedMinutes = 30,
////                OvertimeStartsAfter = 8,
////                OvertimeMultiplier = 1.5m,
////                MaxOvertimeHours = 4,
////                WeekendOvertimeMultiplier = 2m,
////                HolidayOvertimeMultiplier = 2.5m,
////                HalfDayThresholdHours = 4,
////                EffectiveFrom = DateOnly.FromDateTime(DateTime.Today)
////            };

//            var created = await _policyService.CreateAsync(createDto, userId, companyId, branchId, default);
//            created.Should().NotBeNull();
//            await LogResult("CREATE", true, created);

////            using (var verifyCtx = CreateNewContext())
////            {
////                var dbCreated = await verifyCtx.AttendancePolicies
////                    .AsNoTracking()
////                    .FirstOrDefaultAsync(x => x.PolicyId == created.PolicyId);
////                dbCreated.Should().NotBeNull();
////                dbCreated!.PolicyName.Should().Be(createDto.PolicyName);
////            }

////            // ---------- STEP 2: UPDATE ----------
////            var updateDto = new AttendancePolicyUpdateDto
////            {
////                PolicyName = $"Updated_{Guid.NewGuid():N}",
////                Description = "Updated integration policy",
////                EffectiveFrom = created.EffectiveFrom,
////                EffectiveTo = created.EffectiveTo,
////                IsActive = true
////            };

//            var updated = await _policyService.UpdateAsync(created.PolicyId, updateDto, userId, default);
//            updated.Should().NotBeNull();
//            updated.PolicyName.Should().Be(updateDto.PolicyName);
//            await LogResult("UPDATE", true, updated);

////            using (var verifyCtx = CreateNewContext())
////            {
////                var dbUpdated = await verifyCtx.AttendancePolicies
////                    .AsNoTracking()
////                    .FirstOrDefaultAsync(x => x.PolicyId == created.PolicyId);
////                dbUpdated.Should().NotBeNull();
////                dbUpdated!.PolicyName.Should().Be(updateDto.PolicyName);
////            }

////            // ---------- STEP 3: GET ----------
////            var fetched = await _policyService.GetAsync(created.PolicyId, default);
////            fetched.Should().NotBeNull();
////            fetched!.PolicyId.Should().Be(created.PolicyId);
////            fetched.PolicyName.Should().Be(updateDto.PolicyName);
////            await LogResult("GET", true, fetched);

//            // ---------- STEP 4: LIST ----------
//            var allPolicies = await _policyService.ListPagedAsync(companyId, branchId, true, null, 1, 100, default);
//            allPolicies.Items.Should().Contain(x => x.PolicyId == created.PolicyId);
//            await LogResult("LIST", true, new { Count = allPolicies.TotalCount, ContainsCreated = true });

//            // ---------- STEP 5: DELETE ----------
//            await _policyService.DeleteAsync(created.PolicyId, default);

////            using (var verifyCtx = CreateNewContext())
////            {
////                var deleted = await verifyCtx.AttendancePolicies
////                    .AsNoTracking()
////                    .FirstOrDefaultAsync(x => x.PolicyId == created.PolicyId);
////                deleted.Should().NotBeNull();
////                deleted!.IsActive.Should().BeFalse();
////                await LogResult("DELETE", true, new { deleted.PolicyId, deleted.IsActive });
////            }

//            // ---------- STEP 6: ACTIVATE ----------
//            await _policyService.ActivateAsync(created.PolicyId, true, userId, default);

////            using (var verifyCtx = CreateNewContext())
////            {
////                var reactivated = await verifyCtx.AttendancePolicies
////                    .AsNoTracking()
////                    .FirstOrDefaultAsync(x => x.PolicyId == created.PolicyId);
////                reactivated.Should().NotBeNull();
////                reactivated!.IsActive.Should().BeTrue();
////                await LogResult("ACTIVATE", true, new { reactivated.PolicyId, reactivated.IsActive });
////            }

//            // ---------- CLEANUP ----------
//            await _policyService.ActivateAsync(created.PolicyId, false, userId, default);

////            using (var verifyCtx = CreateNewContext())
////            {
////                var finalEntity = await verifyCtx.AttendancePolicies
////                    .AsNoTracking()
////                    .FirstOrDefaultAsync(x => x.PolicyId == created.PolicyId);
////                finalEntity.Should().NotBeNull();
////                finalEntity!.IsActive.Should().BeFalse();
////                await LogResult("CLEANUP", true, new { finalEntity.PolicyId, finalEntity.IsActive });
////            }
////        }
////    }
////}
