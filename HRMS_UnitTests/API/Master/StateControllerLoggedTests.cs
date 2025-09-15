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
//    public class StateRepoIntegrationTests
//    {
//        private readonly HRMSDbContext _dbContext;
//        private readonly MasterRepo _repo;

//        // ✅ Always resolve to solution root
//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "Masters");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "StateRepoTestResults.txt");

//        private const int TestUserId = 4; // Dummy userId for tests

//        public StateRepoIntegrationTests()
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
//        [InlineData("California")]
//        [InlineData("Texas")]
//        public async Task CreateStateAsync_ShouldStoreInDevDb(string stateName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                await _repo.AddStateAsync(stateName, TestUserId, ct);

//                var inserted = await _dbContext.States.FirstOrDefaultAsync(s => s.StateName == stateName, ct);
//                inserted.Should().NotBeNull();
//                inserted!.IsActive.Should().BeTrue();

//                await LogResult(nameof(CreateStateAsync_ShouldStoreInDevDb), true, new { stateName }, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(CreateStateAsync_ShouldStoreInDevDb), false, new { stateName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- GET ----------------
//        [Theory]
//        [InlineData("Texas")]
//        public async Task GetStatesAsync_Positive_ShouldReturn200(string stateName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetStatesAsync(null, stateName, ct);
//                result.Should().NotBeEmpty();
//                result.Should().Contain(s => s.StateName == stateName);

//                await LogResult(nameof(GetStatesAsync_Positive_ShouldReturn200), true, new { stateName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetStatesAsync_Positive_ShouldReturn200), false, new { stateName }, 500, ex.Message);
//                throw;
//            }
//        }

//        [Theory]
//        [InlineData("NoSuchState999")]
//        public async Task GetStatesAsync_Negative_ShouldReturn404(string stateName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetStatesAsync(null, stateName, ct);
//                if (!result.Any())
//                {
//                    await LogResult(nameof(GetStatesAsync_Negative_ShouldReturn404), true, new { stateName }, 404);
//                }
//                else
//                {
//                    await LogResult(nameof(GetStatesAsync_Negative_ShouldReturn404), false, new { stateName }, 200, "Unexpectedly found data");
//                }
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetStatesAsync_Negative_ShouldReturn404), false, new { stateName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- UPDATE ----------------
//        [Theory]
//        [InlineData(3, "UpdatedTexas")]
//        public async Task UpdateStateAsync_ShouldReturn200(short stateId, string newStateName)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.States.FindAsync(new object[] { stateId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(UpdateStateAsync_ShouldReturn200), false, new { stateId, newStateName }, 404, $"State ID {stateId} not found");
//                throw new KeyNotFoundException($"State with ID {stateId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.UpdateStateAsync(stateId, newStateName, TestUserId, ct);
//                result.Should().BeTrue();

//                var updated = await _dbContext.States.FindAsync(new object[] { stateId }, ct);
//                updated!.StateName.Should().Be(newStateName);

//                await LogResult(nameof(UpdateStateAsync_ShouldReturn200), true, new { stateId, newStateName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateStateAsync_ShouldReturn200), false, new { stateId, newStateName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- DELETE ----------------
//        [Theory]
//        [InlineData(3)]
//        public async Task DeleteStateAsync_ShouldReturn200(short stateId)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.States.FindAsync(new object[] { stateId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(DeleteStateAsync_ShouldReturn200), false, new { stateId }, 404, $"State ID {stateId} not found");
//                throw new KeyNotFoundException($"State with ID {stateId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.DeleteStateAsync(stateId, TestUserId, ct);
//                result.Should().BeTrue();

//                var deleted = await _dbContext.States.FindAsync(new object[] { stateId }, ct);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeleteStateAsync_ShouldReturn200), true, new { stateId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteStateAsync_ShouldReturn200), false, new { stateId }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
