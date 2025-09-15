//using FluentAssertions;
//using HRMS_Domain.Context;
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
//    public class DepartmentRepoIntegrationTests
//    {
//        private readonly HRMSDbContext _dbContext;
//        private readonly MasterRepo _repo;

//        // ✅ Always resolve to solution root
//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "Masters");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "DepartmentRepoTestResults.txt");

//        private const int TestUserId = 4; // Dummy userId for tests

//        public DepartmentRepoIntegrationTests()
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
//        [InlineData("HR")]
//        [InlineData("Finance")]
//        public async Task AddDepartmentAsync_ShouldStoreInDevDb(string departmentName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                await _repo.AddDepartmentAsync(departmentName, TestUserId, ct);

//                var inserted = await _dbContext.Departments.FirstOrDefaultAsync(d => d.DepartmentName == departmentName, ct);
//                inserted.Should().NotBeNull();
//                inserted!.IsActive.Should().BeTrue();

//                await LogResult(nameof(AddDepartmentAsync_ShouldStoreInDevDb), true, new { departmentName }, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(AddDepartmentAsync_ShouldStoreInDevDb), false, new { departmentName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- GET ----------------
//        [Theory]
//        [InlineData("Finance")]
//        public async Task GetDepartmentsAsync_Positive_ShouldReturn200(string departmentName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetDepartmentsAsync(null, departmentName, ct);
//                result.Should().NotBeEmpty();
//                result.Should().Contain(d => d.DepartmentName == departmentName);

//                await LogResult(nameof(GetDepartmentsAsync_Positive_ShouldReturn200), true, new { departmentName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetDepartmentsAsync_Positive_ShouldReturn200), false, new { departmentName }, 500, ex.Message);
//                throw;
//            }
//        }

//        [Theory]
//        [InlineData("NoSuchDepartment999")]
//        public async Task GetDepartmentsAsync_Negative_ShouldReturn404(string departmentName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetDepartmentsAsync(null, departmentName, ct);
//                if (!result.Any())
//                {
//                    await LogResult(nameof(GetDepartmentsAsync_Negative_ShouldReturn404), true, new { departmentName }, 404);
//                }
//                else
//                {
//                    await LogResult(nameof(GetDepartmentsAsync_Negative_ShouldReturn404), false, new { departmentName }, 200, "Unexpectedly found data");
//                }
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetDepartmentsAsync_Negative_ShouldReturn404), false, new { departmentName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- UPDATE ----------------
//        [Theory]
//        [InlineData(3, "UpdatedFinance")] // Replace 3 with valid DepartmentId in your Dev DB
//        public async Task UpdateDepartmentAsync_ShouldReturn200(short departmentId, string newDepartmentName)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.Departments.FindAsync(new object[] { departmentId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(UpdateDepartmentAsync_ShouldReturn200), false, new { departmentId, newDepartmentName }, 404, $"Department ID {departmentId} not found");
//                throw new KeyNotFoundException($"Department with ID {departmentId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.UpdateDepartmentAsync(departmentId, newDepartmentName, TestUserId, ct);
//                result.Should().BeTrue();

//                var updated = await _dbContext.Departments.FindAsync(new object[] { departmentId }, ct);
//                updated!.DepartmentName.Should().Be(newDepartmentName);

//                await LogResult(nameof(UpdateDepartmentAsync_ShouldReturn200), true, new { departmentId, newDepartmentName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateDepartmentAsync_ShouldReturn200), false, new { departmentId, newDepartmentName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- DELETE ----------------
//        [Theory]
//        [InlineData(3)] // Replace 3 with valid DepartmentId in your Dev DB
//        public async Task DeleteDepartmentAsync_ShouldReturn200(short departmentId)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.Departments.FindAsync(new object[] { departmentId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(DeleteDepartmentAsync_ShouldReturn200), false, new { departmentId }, 404, $"Department ID {departmentId} not found");
//                throw new KeyNotFoundException($"Department with ID {departmentId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.DeleteDepartmentAsync(departmentId, TestUserId, ct);
//                result.Should().BeTrue();

//                var deleted = await _dbContext.Departments.FindAsync(new object[] { departmentId }, ct);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeleteDepartmentAsync_ShouldReturn200), true, new { departmentId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteDepartmentAsync_ShouldReturn200), false, new { departmentId }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
