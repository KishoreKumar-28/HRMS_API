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
//    public class TeamRepoIntegrationTests
//    {
//        private readonly HRMSDbContext _dbContext;
//        private readonly MasterRepo _repo;

//        // ✅ Always resolve to solution root
//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "Masters");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "TeamRepoTestResults.txt");

//        private const int TestUserId = 4; // Dummy userId for tests

//        public TeamRepoIntegrationTests()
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
//        [InlineData("Engineering")]
//        [InlineData("Finance")]
//        public async Task AddTeamAsync_ShouldStoreInDevDb(string teamName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                await _repo.AddTeamAsync(teamName, TestUserId, ct);

//                var inserted = await _dbContext.Teams.FirstOrDefaultAsync(t => t.TeamName == teamName, ct);
//                inserted.Should().NotBeNull();
//                inserted!.IsActive.Should().BeTrue();

//                await LogResult(nameof(AddTeamAsync_ShouldStoreInDevDb), true, new { teamName }, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(AddTeamAsync_ShouldStoreInDevDb), false, new { teamName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- GET ----------------
//        [Theory]
//        [InlineData("Engineering")]
//        public async Task GetTeamsAsync_Positive_ShouldReturn200(string teamName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetTeamsAsync(null, teamName, ct);
//                result.Should().NotBeEmpty();
//                result.Should().Contain(t => t.TeamName == teamName);

//                await LogResult(nameof(GetTeamsAsync_Positive_ShouldReturn200), true, new { teamName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetTeamsAsync_Positive_ShouldReturn200), false, new { teamName }, 500, ex.Message);
//                throw;
//            }
//        }

//        [Theory]
//        [InlineData("NoSuchTeam999")]
//        public async Task GetTeamsAsync_Negative_ShouldReturn404(string teamName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetTeamsAsync(null, teamName, ct);
//                if (!result.Any())
//                {
//                    await LogResult(nameof(GetTeamsAsync_Negative_ShouldReturn404), true, new { teamName }, 404);
//                }
//                else
//                {
//                    await LogResult(nameof(GetTeamsAsync_Negative_ShouldReturn404), false, new { teamName }, 200, "Unexpectedly found data");
//                }
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetTeamsAsync_Negative_ShouldReturn404), false, new { teamName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- UPDATE ----------------
//        [Theory]
//        [InlineData(3, "UpdatedEngineering")] // Replace 3 with valid TeamId in your Dev DB
//        public async Task UpdateTeamAsync_ShouldReturn200(short teamId, string newTeamName)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.Teams.FindAsync(new object[] { teamId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(UpdateTeamAsync_ShouldReturn200), false, new { teamId, newTeamName }, 404, $"Team ID {teamId} not found");
//                throw new KeyNotFoundException($"Team with ID {teamId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.UpdateTeamAsync(teamId, newTeamName, TestUserId, ct);
//                result.Should().BeTrue();

//                var updated = await _dbContext.Teams.FindAsync(new object[] { teamId }, ct);
//                updated!.TeamName.Should().Be(newTeamName);

//                await LogResult(nameof(UpdateTeamAsync_ShouldReturn200), true, new { teamId, newTeamName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateTeamAsync_ShouldReturn200), false, new { teamId, newTeamName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- DELETE ----------------
//        [Theory]
//        [InlineData(3)] // Replace 3 with valid TeamId in your Dev DB
//        public async Task DeleteTeamAsync_ShouldReturn200(short teamId)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.Teams.FindAsync(new object[] { teamId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(DeleteTeamAsync_ShouldReturn200), false, new { teamId }, 404, $"Team ID {teamId} not found");
//                throw new KeyNotFoundException($"Team with ID {teamId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.DeleteTeamAsync(teamId, TestUserId, ct);
//                result.Should().BeTrue();

//                var deleted = await _dbContext.Teams.FindAsync(new object[] { teamId }, ct);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeleteTeamAsync_ShouldReturn200), true, new { teamId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteTeamAsync_ShouldReturn200), false, new { teamId }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
