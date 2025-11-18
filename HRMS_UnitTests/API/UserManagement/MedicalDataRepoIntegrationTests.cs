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
    public class MedicalDataServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly HRMSDbContext _dbContext;
        private readonly MedicalDataServices _medicalDataService;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "UserManagementService");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "MedicalServiceTestResults.txt");

        public static IEnumerable<object[]> CreateMedicalTestData =>
            new List<object[]>
            {
                new object[]
                {
                    7, // userId
                    "AB+", // blood group
                    1.45m, // EyePowerRight
                    0.95m, // EyePowerLeft
                    173.5m, // Height
                    70.2m, // Weight
                    "Yes", // Hospitalization
                    "History - Surgery in 2024", // History
                    true // isActive
                }
            };

        public MedicalDataServiceIntegrationTests()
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

            var repo = new MedicalDataRepo(_dbContext);
            var auditRepo = new AuditRepository(_dbContext);
            var fakeHttpContext = new FakeHttpContextAccessor(7, "Muralitharan", "Admin");
            var permissionSettings = new PermissionSettings();
            if (!config.GetSection("Permissions:UserManagement").Exists())
                config.GetSection("UserManagement").Bind(permissionSettings.UserManagement);
            var optionsval = Options.Create(permissionSettings);
            var currentUser = new CurrentUserAccessor(fakeHttpContext, _dbContext, optionsval);
            _medicalDataService = new MedicalDataServices(repo, auditRepo);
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
        [MemberData(nameof(CreateMedicalTestData))]
        public async Task CreateMedicalDataAsync_ShouldStoreInDevDb(
            int userId,
            string bloodGroup,
            string eyeRight,
            string eyeLeft,
            string height,
            string weight,
            string hospitalization,
            string history,
            bool isActive)
        {
            var dto = new MedicalDatumInDto
            {
                UserId = userId,
                BloodGroup = bloodGroup,
                EyePowerRight = eyeRight.ToString(),
                EyePowerLeft = eyeLeft.ToString(),
                Height = height.ToString(),
                Weight = weight.ToString(),
                Hospitalization = hospitalization,
                History = history
            };

            try
            {
                var result = await _medicalDataService.CreateMedicalDataAsync(dto, userId, default);
                result.Should().BeTrue();

                var inserted = await _dbContext.MedicalData
                    .FirstOrDefaultAsync(m => m.UserId == userId && m.BloodGroup == bloodGroup);
                inserted.Should().NotBeNull();

                await LogResult(nameof(CreateMedicalDataAsync_ShouldStoreInDevDb), true, dto, 201);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(CreateMedicalDataAsync_ShouldStoreInDevDb), false, dto, 500, ex.Message);
                throw;
            }
        }

        // ---------------- GET ----------------
        [Theory]
        [InlineData(6)]
        public async Task GetMedicalDataListAsync_Positive_ShouldReturn200(int userId)
        {
            try
            {
                var result = await _medicalDataService.GetMedicalDataListAsync(userId, null, true, default);

                result.Should().NotBeEmpty();

                await LogResult(nameof(GetMedicalDataListAsync_Positive_ShouldReturn200), true, new { userId }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetMedicalDataListAsync_Positive_ShouldReturn200), false, new { userId }, 500, ex.Message);
                throw;
            }
        }

        [Theory]
        [InlineData(99999)]
        public async Task GetMedicalDataListAsync_Negative_ShouldReturn404(int userId)
        {
            try
            {
                var result = await _medicalDataService.GetMedicalDataListAsync(userId, null, true, default);

                if (!result.Any())
                {
                    await LogResult(nameof(GetMedicalDataListAsync_Negative_ShouldReturn404), true, new { userId }, 404);
                }
                else
                {
                    await LogResult(nameof(GetMedicalDataListAsync_Negative_ShouldReturn404), false, new { userId }, 200, "Unexpectedly found data");
                }
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetMedicalDataListAsync_Negative_ShouldReturn404), false, new { userId }, 500, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(1, "AB+", "Updated History")]
        public async Task UpdateMedicalDataAsync_ShouldReturn200(int medicalId, string newBloodGroup, string newHistory)
        {
            var existing = await _dbContext.MedicalData.FirstOrDefaultAsync(m => m.MedicalId == medicalId);
            if (existing == null)
            {
                await LogResult(nameof(UpdateMedicalDataAsync_ShouldReturn200), false,
                    new { medicalId, newBloodGroup, newHistory }, 404, $"Medical record with ID {medicalId} not found in Dev DB");
                throw new KeyNotFoundException($"Medical record with ID {medicalId} not found in Dev DB");
            }

            var dto = new MedicalDatumInDto
            {
                MedicalId = medicalId,
                BloodGroup = newBloodGroup,
                EyePowerRight = existing.EyePowerRight,
                EyePowerLeft = existing.EyePowerLeft,
                Height = existing.Height,
                Weight = existing.Weight,
                Hospitalization = existing.Hospitalization,
                History = newHistory
            };

            try
            {
                var result = await _medicalDataService.UpdateMedicalDataAsync(dto, 7, default);
                result.Should().BeTrue();

                var updated = await _dbContext.MedicalData.FindAsync(medicalId);
                updated!.BloodGroup.Should().Be(newBloodGroup);
                updated.History.Should().Be(newHistory);

                await LogResult(nameof(UpdateMedicalDataAsync_ShouldReturn200), true, dto, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateMedicalDataAsync_ShouldReturn200), false, dto, 500, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(2, 7)]
        public async Task DeleteMedicalDataAsync_ShouldReturn200(int medicalId, int deletedBy)
        {
            var existing = await _dbContext.MedicalData.FirstOrDefaultAsync(m => m.MedicalId == medicalId);
            if (existing == null)
            {
                await LogResult(nameof(DeleteMedicalDataAsync_ShouldReturn200), false,
                    new { medicalId, deletedBy }, 404, $"Medical record with ID {medicalId} not found in Dev DB");
                throw new KeyNotFoundException($"Medical record with ID {medicalId} not found in Dev DB");
            }

            try
            {
                var result = await _medicalDataService.DeleteMedicalDataAsync(medicalId, deletedBy, default);
                result.Should().BeTrue();

                var deleted = await _dbContext.MedicalData.FindAsync(medicalId);
                deleted!.IsActive.Should().BeFalse();

                await LogResult(nameof(DeleteMedicalDataAsync_ShouldReturn200), true, new { medicalId, deletedBy }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteMedicalDataAsync_ShouldReturn200), false, new { medicalId, deletedBy }, 500, ex.Message);
                throw;
            }
        }
    }
}
