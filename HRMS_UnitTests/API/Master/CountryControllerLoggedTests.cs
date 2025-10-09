using FluentAssertions;
using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Repository.Masters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace HRMS_UnitTests.Infrastructure.Masters
{
    public class CountryRepoIntegrationTests
    {
        private readonly HRMSDbContext _dbContext;
        private readonly MasterRepo _repo;

        private static readonly string LogDirectory =
            Path.Combine(AppContext.BaseDirectory, "TestLogs", "Master");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "CountryRepoTestResults.txt");

        private const int TestUserId = 4; // Dummy userId for tests

        public CountryRepoIntegrationTests()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var options = new DbContextOptionsBuilder<HRMSDbContext>()
                .UseNpgsql(config.GetConnectionString("DefaultConnection"))
                .Options;

            _dbContext = new HRMSDbContext(options);
            var mockAuditRepo = new Mock<IAuditRepository>();
        }

        private async Task LogResult(string testName, bool passed, object inputData, int httpStatusCode, string? errorMessage = null)
        {
            Directory.CreateDirectory(LogDirectory);
            var status = passed ? "PASS" : "FAIL";

            var logEntry = $@"
--------------------------------------------------
Test Method : {testName}
Status      : {status}
Http Code   : {httpStatusCode}
Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}
Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}
{(errorMessage != null ? $"Error       : {errorMessage}" : "")}
--------------------------------------------------
";

            await File.AppendAllTextAsync(LogFile, logEntry);
        }

        // ---------------- CREATE ----------------
        [Theory]
        [InlineData("USA")]
        public async Task CreateCountryAsync_ShouldStoreInDevDb(string countryName)
        {
            var ct = new CancellationToken();

            var country = new Country
            {
                CountryName = countryName,
                IsActive = true,
                CreatedBy = TestUserId,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                await _repo.AddCountryAsync(country, ct);

                var inserted = await _dbContext.Countries.FirstOrDefaultAsync(c => c.CountryName == countryName, ct);
                inserted.Should().NotBeNull();
                inserted!.IsActive.Should().BeTrue();

                await LogResult(nameof(CreateCountryAsync_ShouldStoreInDevDb), true, new { countryName }, 201);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(CreateCountryAsync_ShouldStoreInDevDb), false, new { countryName }, 500, ex.Message);
                throw;
            }
        }

        // ---------------- GET ----------------
        [Theory]
        [InlineData("India")]
        public async Task GetCountriesAsync_Positive_ShouldReturn200(string countryName)
        {
            var ct = new CancellationToken();
            try
            {
                var result = await _repo.GetCountriesAsync(null, countryName, ct);
                result.Should().NotBeEmpty();
                result.Should().Contain(c => c.CountryName == countryName);

                await LogResult(nameof(GetCountriesAsync_Positive_ShouldReturn200), true, new { countryName }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetCountriesAsync_Positive_ShouldReturn200), false, new { countryName }, 500, ex.Message);
                throw;
            }
        }

        [Theory]
        [InlineData("NoSuchCountry999")]
        public async Task GetCountriesAsync_Negative_ShouldReturn404(string countryName)
        {
            var ct = new CancellationToken();
            try
            {
                var result = await _repo.GetCountriesAsync(null, countryName, ct);
                if (!result.Any())
                {
                    await LogResult(nameof(GetCountriesAsync_Negative_ShouldReturn404), true, new { countryName }, 404);
                }
                else
                {
                    await LogResult(nameof(GetCountriesAsync_Negative_ShouldReturn404), false, new { countryName }, 200, "Unexpectedly found data");
                }
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetCountriesAsync_Negative_ShouldReturn404), false, new { countryName }, 500, ex.Message);
                throw;
            }
        }

        
        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(4, "Russia")] // Replace with actual CountryId in Dev DB
        public async Task UpdateCountryAsync_ShouldUpdateCountry(short countryId, string newCountryName)
        {
            var ct = new CancellationToken();
            var existing = await _dbContext.Countries.FindAsync(new object[] { countryId }, ct);
            if (existing == null)
            {
                await LogResult(nameof(UpdateCountryAsync_ShouldUpdateCountry), false, new { countryId, newCountryName }, 404, $"Country ID {countryId} not found");
                throw new KeyNotFoundException($"Country with ID {countryId} not found in Dev DB");
            }

            try
            {
                // Call update without assigning to a variable
                existing.CountryName = newCountryName;
                await _repo.UpdateCountryAsync(existing, ct);

                var updated = await _dbContext.Countries.FindAsync(new object[] { countryId }, ct);
                updated!.CountryName.Should().Be(newCountryName);

                await LogResult(nameof(UpdateCountryAsync_ShouldUpdateCountry), true, new { countryId, newCountryName }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateCountryAsync_ShouldUpdateCountry), false, new { countryId, newCountryName }, 500, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(4)] // Replace with actual CountryId in Dev DB
        public async Task DeleteCountryAsync_ShouldReturn200(short countryId)
        {
            var ct = new CancellationToken();
            var existing = await _dbContext.Countries.FindAsync(new object[] { countryId }, ct);
            if (existing == null)
            {
                await LogResult(nameof(DeleteCountryAsync_ShouldReturn200), false, new { countryId }, 404, $"Country ID {countryId} not found");
                throw new KeyNotFoundException($"Country with ID {countryId} not found in Dev DB");
            }

            try
            {
                // Update object state before deletion
                existing.IsActive = false;
                existing.EditedBy = TestUserId;
                existing.EditedAt = DateTime.UtcNow;

                // Call delete (void) without assigning
                await _repo.DeleteCountryAsync(existing, ct);

                // Verify deletion
                var deleted = await _dbContext.Countries.FindAsync(new object[] { countryId }, ct);
                deleted!.IsActive.Should().BeFalse();

                await LogResult(nameof(DeleteCountryAsync_ShouldReturn200), true, new { countryId }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteCountryAsync_ShouldReturn200), false, new { countryId }, 500, ex.Message);
                throw;
            }
        }

    }
}
