//using FluentAssertions;
//using HRMS_Domain.Context;
//using HRMS_Domain.Models.Entity;
//using HRMS_Infrastructure.Repository.Masters;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using Xunit;

//namespace HRMS_UnitTests.Infrastructure.Masters
//{
//    public class ShiftTypeRepoIntegrationTests
//    {
//        private readonly HRMSDbContext _dbContext;
//        private readonly MasterRepo _repo;

//        // ✅ Always resolve to solution root
//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "Masters");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "ShiftTypeRepoTestResults.txt");

//        private const int TestUserId = 4; // Dummy userId for tests

//        public ShiftTypeRepoIntegrationTests()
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
//Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}
//{(errorMessage != null ? $"Error       : {errorMessage}" : "")}
//--------------------------------------------------

//";
//            await File.AppendAllTextAsync(LogFile, logEntry);
//        }

//        // ---------------- CREATE ----------------
//        [Theory]
//        [InlineData("Morning Shift")]
//        [InlineData("Night Shift")]
//        public async Task AddShiftTypeAsync_ShouldStoreInDevDb(string shiftTypeName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                await _repo.AddShiftTypeAsync(shiftTypeName, TestUserId, ct);

//                var inserted = await _dbContext.ShiftTypes.FirstOrDefaultAsync(s => s.ShiftTypeName == shiftTypeName, ct);
//                inserted.Should().NotBeNull();
//                inserted!.IsActive.Should().BeTrue();

//                await LogResult(nameof(AddShiftTypeAsync_ShouldStoreInDevDb), true, new { shiftTypeName }, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(AddShiftTypeAsync_ShouldStoreInDevDb), false, new { shiftTypeName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- GET ----------------
//        [Theory]
//        [InlineData("Morning Shift")]
//        public async Task GetShiftTypesAsync_Positive_ShouldReturn200(string shiftTypeName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetShiftTypesAsync(null, shiftTypeName, ct);
//                result.Should().NotBeEmpty();
//                result.Should().Contain(s => s.ShiftTypeName == shiftTypeName);

//                await LogResult(nameof(GetShiftTypesAsync_Positive_ShouldReturn200), true, new { shiftTypeName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetShiftTypesAsync_Positive_ShouldReturn200), false, new { shiftTypeName }, 500, ex.Message);
//                throw;
//            }
//        }

//        [Theory]
//        [InlineData("NoSuchShiftType999")]
//        public async Task GetShiftTypesAsync_Negative_ShouldReturn404(string shiftTypeName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetShiftTypesAsync(null, shiftTypeName, ct);
//                if (!result.Any())
//                {
//                    await LogResult(nameof(GetShiftTypesAsync_Negative_ShouldReturn404), true, new { shiftTypeName }, 404);
//                }
//                else
//                {
//                    await LogResult(nameof(GetShiftTypesAsync_Negative_ShouldReturn404), false, new { shiftTypeName }, 200, "Unexpectedly found data");
//                }
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetShiftTypesAsync_Negative_ShouldReturn404), false, new { shiftTypeName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- UPDATE ----------------
//        [Theory]
//        [InlineData(2, "Updated Morning Shift")] // Replace 2 with a valid ShiftTypeId in Dev DB
//        public async Task UpdateShiftTypeAsync_ShouldReturn200(int shiftTypeId, string newShiftTypeName)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.ShiftTypes.FindAsync(new object[] { shiftTypeId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(UpdateShiftTypeAsync_ShouldReturn200), false, new { shiftTypeId, newShiftTypeName }, 404, $"ShiftType ID {shiftTypeId} not found");
//                throw new KeyNotFoundException($"ShiftType with ID {shiftTypeId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.UpdateShiftTypeAsync(shiftTypeId, newShiftTypeName, TestUserId, ct);
//                result.Should().BeTrue();

//                var updated = await _dbContext.ShiftTypes.FindAsync(new object[] { shiftTypeId }, ct);
//                updated!.ShiftTypeName.Should().Be(newShiftTypeName);

//                await LogResult(nameof(UpdateShiftTypeAsync_ShouldReturn200), true, new { shiftTypeId, newShiftTypeName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateShiftTypeAsync_ShouldReturn200), false, new { shiftTypeId, newShiftTypeName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- DELETE ----------------
//        [Theory]
//        [InlineData(2)] // Replace 2 with a valid ShiftTypeId in Dev DB
//        public async Task DeleteShiftTypeAsync_ShouldReturn200(int shiftTypeId)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.ShiftTypes.FindAsync(new object[] { shiftTypeId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(DeleteShiftTypeAsync_ShouldReturn200), false, new { shiftTypeId }, 404, $"ShiftType ID {shiftTypeId} not found");
//                throw new KeyNotFoundException($"ShiftType with ID {shiftTypeId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.DeleteShiftTypeAsync(shiftTypeId, TestUserId, ct);
//                result.Should().BeTrue();

//                var deleted = await _dbContext.ShiftTypes.FindAsync(new object[] { shiftTypeId }, ct);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeleteShiftTypeAsync_ShouldReturn200), true, new { shiftTypeId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteShiftTypeAsync_ShouldReturn200), false, new { shiftTypeId }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
