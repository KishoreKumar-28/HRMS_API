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
//    public class DesignationRepoIntegrationTests
//    {
//        private readonly HRMSDbContext _dbContext;
//        private readonly MasterRepo _repo;

//        // ✅ Always resolve to solution root
//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "Masters");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "DesignationRepoTestResults.txt");

//        private const int TestUserId = 4; // Dummy userId for tests

//        public DesignationRepoIntegrationTests()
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
//        [InlineData("Software Engineer")]
//        [InlineData("Project Manager")]
//        public async Task AddDesignationAsync_ShouldStoreInDevDb(string designationName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                await _repo.AddDesignationAsync(designationName, TestUserId, ct);

//                var inserted = await _dbContext.Designations.FirstOrDefaultAsync(d => d.DesignationName == designationName, ct);
//                inserted.Should().NotBeNull();
//                inserted!.IsActive.Should().BeTrue();

//                await LogResult(nameof(AddDesignationAsync_ShouldStoreInDevDb), true, new { designationName }, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(AddDesignationAsync_ShouldStoreInDevDb), false, new { designationName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- GET ----------------
//        [Theory]
//        [InlineData("Project Manager")]
//        public async Task GetDesignationsAsync_Positive_ShouldReturn200(string designationName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetDesignationsAsync(null, designationName, ct);
//                result.Should().NotBeEmpty();
//                result.Should().Contain(d => d.DesignationName == designationName);

//                await LogResult(nameof(GetDesignationsAsync_Positive_ShouldReturn200), true, new { designationName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetDesignationsAsync_Positive_ShouldReturn200), false, new { designationName }, 500, ex.Message);
//                throw;
//            }
//        }

//        [Theory]
//        [InlineData("NoSuchDesignation999")]
//        public async Task GetDesignationsAsync_Negative_ShouldReturn404(string designationName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetDesignationsAsync(null, designationName, ct);
//                if (!result.Any())
//                {
//                    await LogResult(nameof(GetDesignationsAsync_Negative_ShouldReturn404), true, new { designationName }, 404);
//                }
//                else
//                {
//                    await LogResult(nameof(GetDesignationsAsync_Negative_ShouldReturn404), false, new { designationName }, 200, "Unexpectedly found data");
//                }
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetDesignationsAsync_Negative_ShouldReturn404), false, new { designationName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- UPDATE ----------------
//        [Theory]
//        [InlineData(3, "Updated Manager")] // Replace 3 with valid DesignationId in your Dev DB
//        public async Task UpdateDesignationAsync_ShouldReturn200(short designationId, string newDesignationName)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.Designations.FindAsync(new object[] { designationId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(UpdateDesignationAsync_ShouldReturn200), false, new { designationId, newDesignationName }, 404, $"Designation ID {designationId} not found");
//                throw new KeyNotFoundException($"Designation with ID {designationId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.UpdateDesignationAsync(designationId, newDesignationName, TestUserId, ct);
//                result.Should().BeTrue();

//                var updated = await _dbContext.Designations.FindAsync(new object[] { designationId }, ct);
//                updated!.DesignationName.Should().Be(newDesignationName);

//                await LogResult(nameof(UpdateDesignationAsync_ShouldReturn200), true, new { designationId, newDesignationName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateDesignationAsync_ShouldReturn200), false, new { designationId, newDesignationName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- DELETE ----------------
//        [Theory]
//        [InlineData(3)] // Replace 3 with valid DesignationId in your Dev DB
//        public async Task DeleteDesignationAsync_ShouldReturn200(short designationId)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.Designations.FindAsync(new object[] { designationId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(DeleteDesignationAsync_ShouldReturn200), false, new { designationId }, 404, $"Designation ID {designationId} not found");
//                throw new KeyNotFoundException($"Designation with ID {designationId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.DeleteDesignationAsync(designationId, TestUserId, ct);
//                result.Should().BeTrue();

//                var deleted = await _dbContext.Designations.FindAsync(new object[] { designationId }, ct);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeleteDesignationAsync_ShouldReturn200), true, new { designationId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteDesignationAsync_ShouldReturn200), false, new { designationId }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
