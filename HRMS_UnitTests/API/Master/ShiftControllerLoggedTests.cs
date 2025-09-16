//using FluentAssertions;
//using HRMS_Domain.Context;
//using HRMS_Domain.Models.DTOs.Masters;
//using HRMS_Domain.Models.Entity;
//using HRMS_Infrastructure.Repository.Masters;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.IO;
//using System.Linq;
//using System.Text.Json;
//using System.Threading;
//using System.Threading.Tasks;
//using Xunit;

//namespace HRMS_UnitTests.Infrastructure.Masters
//{
//    public class ShiftRepoIntegrationTests
//    {
//        private readonly HRMSDbContext _dbContext;
//        private readonly MasterRepo _repo;

//        // ✅ Always resolve to solution root
//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "Masters");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "ShiftRepoTestResults.txt");

//        private const int TestUserId = 4; // Dummy userId for tests

//        public ShiftRepoIntegrationTests()
//        {
//            var config = new ConfigurationBuilder()
//                .SetBasePath(Directory.GetCurrentDirectory())
//                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
//                .Build();

//            var options = new DbContextOptionsBuilder<HRMSDbContext>()
//                .UseNpgsql(config.GetConnectionString("DefaultConnection"))
//                .Options;

//            _dbContext = new HRMSDbContext(options);
//            _repo = new MasterRepo(_dbContext);
//        }

//        private async Task LogResult(string testName, bool passed, object inputData, int httpStatusCode, string? errorMessage = null)
//        {
//            Directory.CreateDirectory(LogDirectory);
//            var status = passed ? "PASS" : "FAIL";

//            var logEntry = $@"
//--------------------------------------------------
//Test Method : {testName}
//Status      : {status}
//Http Code   : {httpStatusCode}
//Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}
//Input Data  : {JsonSerializer.Serialize(inputData)}
//{(errorMessage != null ? $"Error       : {errorMessage}" : "")}
//--------------------------------------------------

//";
//            await File.AppendAllTextAsync(LogFile, logEntry);
//        }

//        // ---------------- CREATE ----------------
//        [Theory]
//        [InlineData("S001", 1, "Morning Shift", "08:00", "16:00")]
//        [InlineData("S002", 1, "Night Shift", "22:00", "06:00")]
//        public async Task CreateShiftAsync_ShouldStoreInDevDb(string shiftCode, short shiftTypeId, string shiftName, string start, string end)
//        {
//            var ct = new CancellationToken();
//            var dto = new ShiftInDto
//            {
//                ShiftCode = shiftCode,
//                ShiftTypeId = shiftTypeId,
//                ShiftName = shiftName,
//                StartTime = 9.5m,
//                EndTime = 18m,
//                CrossMidnight = false,
//                BreakMinutes = 30,
//                GraceInMinutes = 10,
//                GraceOutMinutes = 10,
//                MinHours = 7,
//                MaxHours = 9
//            };

//            try
//            {
//                var result = await _repo.CreateShiftAsync(dto, TestUserId, ct);
//                result.Should().BeTrue();

//                var inserted = await _dbContext.Shifts.FirstOrDefaultAsync(s => s.ShiftCode == shiftCode, ct);
//                inserted.Should().NotBeNull();
//                inserted!.IsActive.Should().BeTrue();

//                await LogResult(nameof(CreateShiftAsync_ShouldStoreInDevDb), true, dto, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(CreateShiftAsync_ShouldStoreInDevDb), false, dto, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- GET ----------------
//        [Theory]
//        [InlineData(true)]
//        public async Task GetShiftsAsync_Positive_ShouldReturn200(bool isActive)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetShiftsAsync(null, isActive, ct);
//                result.Should().NotBeEmpty();

//                await LogResult(nameof(GetShiftsAsync_Positive_ShouldReturn200), true, new { isActive }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetShiftsAsync_Positive_ShouldReturn200), false, new { isActive }, 500, ex.Message);
//                throw;
//            }
//        }

//        [Theory]
//        [InlineData(-999)]
//        public async Task GetShiftsAsync_Negative_ShouldReturn404(int shiftId)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetShiftsAsync(shiftId, true, ct);
//                if (!result.Any())
//                {
//                    await LogResult(nameof(GetShiftsAsync_Negative_ShouldReturn404), true, new { shiftId }, 404);
//                }
//                else
//                {
//                    await LogResult(nameof(GetShiftsAsync_Negative_ShouldReturn404), false, new { shiftId }, 200, "Unexpectedly found data");
//                }
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetShiftsAsync_Negative_ShouldReturn404), false, new { shiftId }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- UPDATE ----------------
//        [Theory]
//        [InlineData(2, "Updated Code", 1, "Updated Morning Shift")] // Replace 2 with valid ShiftId in Dev DB
//        public async Task UpdateShiftAsync_ShouldReturn200(int shiftId, string newCode, short shiftTypeId, string newName)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.Shifts.FindAsync(new object[] { shiftId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(UpdateShiftAsync_ShouldReturn200), false, new { shiftId, newCode, newName }, 404, $"Shift ID {shiftId} not found");
//                throw new KeyNotFoundException($"Shift with ID {shiftId} not found in Dev DB");
//            }

//            var dto = new ShiftUpdateDto
//            {
//                ShiftId = shiftId,
//                ShiftCode = newCode,
//                ShiftTypeId = shiftTypeId,
//                ShiftName = newName,
//                StartTime = existing.StartTime,
//                EndTime = existing.EndTime,
//                CrossMidnight = existing.CrossMidnight,
//                BreakMinutes = existing.BreakMinutes,
//                GraceInMinutes = existing.GraceInMinutes,
//                GraceOutMinutes = existing.GraceOutMinutes,
//                MinHours = existing.MinHours,
//                MaxHours = existing.MaxHours,
//                ReasonToEdit = "Updating shift"
//            };

//            try
//            {
//                var result = await _repo.UpdateShiftAsync(dto, TestUserId, ct);
//                result.Should().BeTrue();

//                var updated = await _dbContext.Shifts.FindAsync(new object[] { shiftId }, ct);
//                updated!.ShiftName.Should().Be(newName);

//                await LogResult(nameof(UpdateShiftAsync_ShouldReturn200), true, dto, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateShiftAsync_ShouldReturn200), false, dto, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- DELETE ----------------
//        [Theory]
//        [InlineData(2, "Test delete reason")] // Replace 2 with valid ShiftId in Dev DB
//        public async Task DeleteShiftAsync_ShouldReturn200(int shiftId, string reason)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.Shifts.FindAsync(new object[] { shiftId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(DeleteShiftAsync_ShouldReturn200), false, new { shiftId }, 404, $"Shift ID {shiftId} not found");
//                throw new KeyNotFoundException($"Shift with ID {shiftId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.DeleteShiftAsync(shiftId, TestUserId, reason, ct);
//                result.Should().BeTrue();

//                var deleted = await _dbContext.Shifts.FindAsync(new object[] { shiftId }, ct);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeleteShiftAsync_ShouldReturn200), true, new { shiftId, reason }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteShiftAsync_ShouldReturn200), false, new { shiftId, reason }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
