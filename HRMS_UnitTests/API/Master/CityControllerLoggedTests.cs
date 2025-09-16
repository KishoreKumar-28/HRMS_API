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
//    public class CityRepoIntegrationTests
//    {
//        private readonly HRMSDbContext _dbContext;
//        private readonly MasterRepo _repo;

//        // ✅ Always resolve to solution root
//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "Masters");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "CityRepoTestResults.txt");

//        private const int TestUserId = 4; // Dummy userId for tests

//        public CityRepoIntegrationTests()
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
//        [InlineData("Los Angeles")]
//        [InlineData("Houston")]
//        public async Task AddCityAsync_ShouldStoreInDevDb(string cityName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                await _repo.AddCityAsync(cityName, TestUserId, ct);

//                var inserted = await _dbContext.Cities.FirstOrDefaultAsync(c => c.CityName == cityName, ct);
//                inserted.Should().NotBeNull();
//                inserted!.IsActive.Should().BeTrue();

//                await LogResult(nameof(AddCityAsync_ShouldStoreInDevDb), true, new { cityName }, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(AddCityAsync_ShouldStoreInDevDb), false, new { cityName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- GET ----------------
//        [Theory]
//        [InlineData("Houston")]
//        public async Task GetCitiesAsync_Positive_ShouldReturn200(string cityName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetCitiesAsync(null, cityName, ct);
//                result.Should().NotBeEmpty();
//                result.Should().Contain(c => c.CityName == cityName);

//                await LogResult(nameof(GetCitiesAsync_Positive_ShouldReturn200), true, new { cityName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetCitiesAsync_Positive_ShouldReturn200), false, new { cityName }, 500, ex.Message);
//                throw;
//            }
//        }

//        [Theory]
//        [InlineData("NoSuchCity999")]
//        public async Task GetCitiesAsync_Negative_ShouldReturn404(string cityName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetCitiesAsync(null, cityName, ct);
//                if (!result.Any())
//                {
//                    await LogResult(nameof(GetCitiesAsync_Negative_ShouldReturn404), true, new { cityName }, 404);
//                }
//                else
//                {
//                    await LogResult(nameof(GetCitiesAsync_Negative_ShouldReturn404), false, new { cityName }, 200, "Unexpectedly found data");
//                }
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetCitiesAsync_Negative_ShouldReturn404), false, new { cityName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- UPDATE ----------------
//        [Theory]
//        [InlineData(3, "UpdatedHouston")] // Replace 3 with valid CityId in your Dev DB
//        public async Task UpdateCityAsync_ShouldReturn200(short cityId, string newCityName)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.Cities.FindAsync(new object[] { cityId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(UpdateCityAsync_ShouldReturn200), false, new { cityId, newCityName }, 404, $"City ID {cityId} not found");
//                throw new KeyNotFoundException($"City with ID {cityId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.UpdateCityAsync(cityId, newCityName, TestUserId, ct);
//                result.Should().BeTrue();

//                var updated = await _dbContext.Cities.FindAsync(new object[] { cityId }, ct);
//                updated!.CityName.Should().Be(newCityName);

//                await LogResult(nameof(UpdateCityAsync_ShouldReturn200), true, new { cityId, newCityName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateCityAsync_ShouldReturn200), false, new { cityId, newCityName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- DELETE ----------------
//        [Theory]
//        [InlineData(3)] // Replace 3 with valid CityId in your Dev DB
//        public async Task DeleteCityAsync_ShouldReturn200(short cityId)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.Cities.FindAsync(new object[] { cityId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(DeleteCityAsync_ShouldReturn200), false, new { cityId }, 404, $"City ID {cityId} not found");
//                throw new KeyNotFoundException($"City with ID {cityId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.DeleteCityAsync(cityId, TestUserId, ct);
//                result.Should().BeTrue();

//                var deleted = await _dbContext.Cities.FindAsync(new object[] { cityId }, ct);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeleteCityAsync_ShouldReturn200), true, new { cityId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteCityAsync_ShouldReturn200), false, new { cityId }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
