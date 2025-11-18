using FluentAssertions;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Repository.Audit;
using HRMS_Infrastructure.Repository.UserManagement;
using HRMS_UnitTests.TestHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace HRMS_UnitTests.Application.UserManagement
{
    public class PassportDataServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly HRMSDbContext _dbContext;
        private readonly PassportDataServices _passportDataService;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "UserManagementService");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "PassportServiceTestResults.txt");

        public static IEnumerable<object[]> CreatePassportTestData =>
            new List<object[]>
            {
                new object[]
                {
                    7, // userId
                    true,
                    $"P{new Random().Next(1000, 9999)}",
                    "Murali Passport",
                    "Chennai",
                    DateTime.UtcNow.AddYears(-5),
                    DateTime.UtcNow.AddYears(5),
                    "ECNR",
                    true
                }
            };

        public PassportDataServiceIntegrationTests()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = config.GetConnectionString("DefaultConnection");

            var options = new DbContextOptionsBuilder<HRMSDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            _dbContext = new HRMSDbContext(options);

            var repo = new PassportDataRepo(_dbContext);
            var auditRepo = new AuditRepository(_dbContext);
            var fakeHttpContext = new FakeHttpContextAccessor(7, "Muralitharan", "Admin");
            var permissionSettings = new PermissionSettings();
            if (!config.GetSection("Permissions:UserManagement").Exists())
                config.GetSection("UserManagement").Bind(permissionSettings.UserManagement);
            var optionsval = Options.Create(permissionSettings);
            var currentUser = new CurrentUserAccessor(fakeHttpContext, _dbContext, optionsval);

            _passportDataService = new PassportDataServices(repo, auditRepo, currentUser);
        }

        private async Task LogResult(
            string testName,
            bool passed,
            object inputData,
            int statusCode,
            string? errorMessage = null)
        {
            Directory.CreateDirectory(LogDirectory);

            var status = passed ? "PASS" : "FAIL";

            var logEntry = new System.Text.StringBuilder();
            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine($"Test Method : {testName}");
            logEntry.AppendLine($"Status      : {status}");
            logEntry.AppendLine($"Code        : {statusCode}");
            logEntry.AppendLine($"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            logEntry.AppendLine($"Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}");

            if (!passed && !string.IsNullOrEmpty(errorMessage))
                logEntry.AppendLine($"Error       : {errorMessage}");

            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine();

            await File.AppendAllTextAsync(LogFile, logEntry.ToString());
        }

        // ---------------- CREATE ----------------
        [Theory]
        [MemberData(nameof(CreatePassportTestData))]
        public async Task CreatePassportDataAsync_ShouldStoreInDevDb(
            int userId,
            bool hasPassport,
            string passportNumber,
            string name,
            string placeOfIssue,
            DateTime issuedOn,
            DateTime validityExpired,
            string ecnrstatus,
            bool isActive)
        {
            var dto = new PassportDatumInDto
            {
                UserId = userId,
                HasPassport = hasPassport,
                PassportNumber = passportNumber,
                Name = name,
                PlaceOfIssue = placeOfIssue,
                IssuedOn = issuedOn,
                ValidityExpired = validityExpired,
                Ecnrstatus = true,
                
            };

            try
            {
                var result = await _passportDataService.CreatePassportDataAsync(dto, default);
                result.Should().BeTrue();

                var inserted = await _dbContext.PassportData
                    .FirstOrDefaultAsync(p => p.PassportNumber == passportNumber);
                inserted.Should().NotBeNull();

                await LogResult(nameof(CreatePassportDataAsync_ShouldStoreInDevDb), true, dto, 201);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(CreatePassportDataAsync_ShouldStoreInDevDb), false, dto, 500, ex.Message);
                throw;
            }
        }

        // ---------------- GET ----------------
        [Theory]
        [InlineData(7)]
        public async Task GetPassportDataListAsync_Positive_ShouldReturn200(int userId)
        {
            try
            {
                var result = await _passportDataService.GetPassportDataListAsync(
                    userId,
                    null,
                    true,
                    default);

                result.Should().NotBeEmpty();

                await LogResult(nameof(GetPassportDataListAsync_Positive_ShouldReturn200), true, new { userId }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetPassportDataListAsync_Positive_ShouldReturn200), false, new { userId }, 500, ex.Message);
                throw;
            }
        }

        [Theory]
        [InlineData(99999)]
        public async Task GetPassportDataListAsync_Negative_ShouldReturn404(int userId)
        {
            try
            {
                var result = await _passportDataService.GetPassportDataListAsync(
                    userId,
                    null,
                    true,
                    default);

                if (!result.Any())
                {
                    await LogResult(nameof(GetPassportDataListAsync_Negative_ShouldReturn404), true, new { userId }, 404);
                }
                else
                {
                    await LogResult(nameof(GetPassportDataListAsync_Negative_ShouldReturn404), false, new { userId }, 200, "Unexpectedly found data");
                }
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetPassportDataListAsync_Negative_ShouldReturn404), false, new { userId }, 500, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(7, "UPDATED_NAME", "UPDATED_PLACE")]
        public async Task UpdatePassportDataAsync_ShouldReturn200(int passportId, string newName, string newPlace)
        {
            var existing = await _dbContext.PassportData.FirstOrDefaultAsync(p => p.PassportId == passportId);
            if (existing == null)
            {
                await LogResult(nameof(UpdatePassportDataAsync_ShouldReturn200), false,
                    new { passportId, newName, newPlace }, 404, $"Passport with ID {passportId} not found in Dev DB");
                throw new KeyNotFoundException($"Passport with ID {passportId} not found in Dev DB");
            }

            var dto = new PassportDatumInDto
            {
                PassportId = passportId,
                UserId = existing.UserId,
                HasPassport = existing.HasPassport,
                PassportNumber = existing.PassportNumber,
                Name = newName,
                PlaceOfIssue = newPlace,
                IssuedOn = existing.IssuedOn,
                ValidityExpired = existing.ValidityExpired,
                Ecnrstatus = existing.Ecnrstatus,
                
                ReasonToEdit="Running Test through Test project"
            };

            try
            {
                var result = await _passportDataService.UpdatePassportDataAsync(dto, default);
                result.Should().BeTrue();

                var updated = await _dbContext.PassportData.FindAsync(passportId);
                updated!.Name.Should().Be(newName);
                updated.PlaceOfIssue.Should().Be(newPlace);

                await LogResult(nameof(UpdatePassportDataAsync_ShouldReturn200), true, dto, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdatePassportDataAsync_ShouldReturn200), false, dto, 500, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(7, 7, "Test delete passport")]
        public async Task DeletePassportDataAsync_ShouldReturn200(int passportId, int deletedBy, string reasonText)
        {
            var existing = await _dbContext.PassportData.FirstOrDefaultAsync(p => p.PassportId == passportId);
            if (existing == null)
            {
                await LogResult(nameof(DeletePassportDataAsync_ShouldReturn200), false,
                    new { passportId, deletedBy, reasonText }, 404, $"Passport with ID {passportId} not found in Dev DB");
                throw new KeyNotFoundException($"Passport with ID {passportId} not found in Dev DB");
            }

            try
            {
                var result = await _passportDataService.DeletePassportDataAsync(passportId, deletedBy, reasonText, default);
                result.Should().BeTrue();

                var deleted = await _dbContext.PassportData.FindAsync(passportId);
                deleted!.IsActive.Should().BeFalse();

                await LogResult(nameof(DeletePassportDataAsync_ShouldReturn200), true, new { passportId, deletedBy, reasonText }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeletePassportDataAsync_ShouldReturn200), false, new { passportId, deletedBy, reasonText }, 500, ex.Message);
                throw;
            }
        }
    }
}
