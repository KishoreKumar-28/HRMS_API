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
//    public class LanguageRepoIntegrationTests
//    {
//        private readonly HRMSDbContext _dbContext;
//        private readonly MasterRepo _repo;

//        // ✅ Always resolve to solution root
//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "Masters");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "LanguageRepoTestResults.txt");

//        private const int TestUserId = 4; // Dummy userId for tests

//        public LanguageRepoIntegrationTests()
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
//        [InlineData("English")]
//        [InlineData("French")]
//        public async Task AddLanguageAsync_ShouldStoreInDevDb(string languageName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                await _repo.AddLanguageAsync(languageName, TestUserId, ct);

//                var inserted = await _dbContext.Languages.FirstOrDefaultAsync(l => l.LanguageName == languageName, ct);
//                inserted.Should().NotBeNull();
//                inserted!.IsActive.Should().BeTrue();

//                await LogResult(nameof(AddLanguageAsync_ShouldStoreInDevDb), true, new { languageName }, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(AddLanguageAsync_ShouldStoreInDevDb), false, new { languageName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- GET ----------------
//        [Theory]
//        [InlineData("French")]
//        public async Task GetLanguagesAsync_Positive_ShouldReturn200(string languageName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetLanguagesAsync(null, languageName, ct);
//                result.Should().NotBeEmpty();
//                result.Should().Contain(l => l.LanguageName == languageName);

//                await LogResult(nameof(GetLanguagesAsync_Positive_ShouldReturn200), true, new { languageName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetLanguagesAsync_Positive_ShouldReturn200), false, new { languageName }, 500, ex.Message);
//                throw;
//            }
//        }

//        [Theory]
//        [InlineData("NoSuchLanguage999")]
//        public async Task GetLanguagesAsync_Negative_ShouldReturn404(string languageName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetLanguagesAsync(null, languageName, ct);
//                if (!result.Any())
//                {
//                    await LogResult(nameof(GetLanguagesAsync_Negative_ShouldReturn404), true, new { languageName }, 404);
//                }
//                else
//                {
//                    await LogResult(nameof(GetLanguagesAsync_Negative_ShouldReturn404), false, new { languageName }, 200, "Unexpectedly found data");
//                }
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetLanguagesAsync_Negative_ShouldReturn404), false, new { languageName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- UPDATE ----------------
//        [Theory]
//        [InlineData(3, "UpdatedFrench")] // Replace 3 with valid LanguageId in your Dev DB
//        public async Task UpdateLanguageAsync_ShouldReturn200(short languageId, string newLanguageName)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.Languages.FindAsync(new object[] { languageId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(UpdateLanguageAsync_ShouldReturn200), false, new { languageId, newLanguageName }, 404, $"Language ID {languageId} not found");
//                throw new KeyNotFoundException($"Language with ID {languageId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.UpdateLanguageAsync(languageId, newLanguageName, TestUserId, ct);
//                result.Should().BeTrue();

//                var updated = await _dbContext.Languages.FindAsync(new object[] { languageId }, ct);
//                updated!.LanguageName.Should().Be(newLanguageName);

//                await LogResult(nameof(UpdateLanguageAsync_ShouldReturn200), true, new { languageId, newLanguageName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateLanguageAsync_ShouldReturn200), false, new { languageId, newLanguageName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- DELETE ----------------
//        [Theory]
//        [InlineData(3)] 
//        public async Task DeleteLanguageAsync_ShouldReturn200(short languageId)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.Languages.FindAsync(new object[] { languageId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(DeleteLanguageAsync_ShouldReturn200), false, new { languageId }, 404, $"Language ID {languageId} not found");
//                throw new KeyNotFoundException($"Language with ID {languageId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.DeleteLanguageAsync(languageId, TestUserId, ct);
//                result.Should().BeTrue();

//                var deleted = await _dbContext.Languages.FindAsync(new object[] { languageId }, ct);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeleteLanguageAsync_ShouldReturn200), true, new { languageId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteLanguageAsync_ShouldReturn200), false, new { languageId }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
