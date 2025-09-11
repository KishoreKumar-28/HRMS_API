using FluentAssertions;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Repository.UserManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace HRMS_UnitTests.Infrastructure.UserManagement
{
    public class PersonalDataRepoIntegrationTests
    {
        private readonly HRMSDbContext _dbContext;
        private readonly PersonalDataRepo _repo;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "UserManagement");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "PersonalDataTestResults.txt");

        public PersonalDataRepoIntegrationTests()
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
            _repo = new PersonalDataRepo(_dbContext);
        }

        private async Task LogResult(
            string testName,
            bool passed,
            object inputData,
            int httpStatusCode,
            string? errorMessage = null)
        {
            Directory.CreateDirectory(LogDirectory);

            var status = passed ? "PASS" : "FAIL";

            var logEntry = new System.Text.StringBuilder();
            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine($"Test Method : {testName}");
            logEntry.AppendLine($"Status      : {status}");
            logEntry.AppendLine($"Http Code   : {httpStatusCode}");
            logEntry.AppendLine($"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            logEntry.AppendLine($"Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}");

            if (!passed && !string.IsNullOrEmpty(errorMessage))
            {
                logEntry.AppendLine($"Error       : {errorMessage}");
            }

            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine();

            await File.AppendAllTextAsync(LogFile, logEntry.ToString());
        }

        // ---------------- CREATE ----------------
        [Fact]
        public async Task CreatePersonalDataAsync_ShouldCreateWithDynamicValues()
        {
            var latestUser = await _dbContext.Users
                .OrderByDescending(u => u.UserId)
                .FirstOrDefaultAsync();

            if (latestUser == null)
            {
                await LogResult(nameof(CreatePersonalDataAsync_ShouldCreateWithDynamicValues), false,
                    new { Error = "No users found" }, 404, "No users found in DB");
                throw new InvalidOperationException("No users found in DB. Please run CreateUser test first.");
            }

            var dto = new PersonalDatumInDto
            {
                UserId = latestUser.UserId,
                Name = $"Dynamic_{Guid.NewGuid():N}".Substring(0, 12),
                OfficialEmail = $"official_{Guid.NewGuid():N}@test.com",
                PersonalEmail = $"personal_{Guid.NewGuid():N}@test.com",
                CountryOfBirth = new[] { "India", "Qatar", "UAE" }[new Random().Next(0, 3)],
                CreatedBy = latestUser.CreatedBy,
                IsActive = true
            };

            try
            {
                var result = await _repo.CreatePersonalDataAsync(dto);
                result.Should().BeTrue();

                var inserted = await _dbContext.PersonalData
                    .OrderByDescending(p => p.PersonalId)
                    .FirstOrDefaultAsync();

                inserted.Should().NotBeNull();

                await LogResult(nameof(CreatePersonalDataAsync_ShouldCreateWithDynamicValues), true, dto, 201);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(CreatePersonalDataAsync_ShouldCreateWithDynamicValues), false, dto, 500, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Fact]
        public async Task UpdatePersonalDataAsync_ShouldUpdateWithDynamicValues()
        {
            var latestPersonal = await _dbContext.PersonalData
                .OrderByDescending(p => p.PersonalId)
                .FirstOrDefaultAsync();

            if (latestPersonal == null)
            {
                await LogResult(nameof(UpdatePersonalDataAsync_ShouldUpdateWithDynamicValues), false,
                    new { Error = "No personal data found" }, 404, "No personal data found in DB");
                throw new InvalidOperationException("No personal data found in DB. Please run CreatePersonalData test first.");
            }

            var dto = new PersonalDatumInDto
            {
                PersonalId = latestPersonal.PersonalId,
                UserId = latestPersonal.UserId,
                Name = $"Updated_{Guid.NewGuid():N}".Substring(0, 12),
                OfficialEmail = $"updated_{Guid.NewGuid():N}@test.com",
                PersonalEmail = $"updated_{Guid.NewGuid():N}@test.com",
                CountryOfBirth = "UpdatedCountry",
                EditedBy = latestPersonal.CreatedBy,
                IsActive = true
            };

            try
            {
                var result = await _repo.UpdatePersonalDataAsync(dto);
                result.Should().BeTrue();

                var updated = await _dbContext.PersonalData.FindAsync(latestPersonal.PersonalId);
                updated!.Name.Should().Be(dto.Name);

                await LogResult(nameof(UpdatePersonalDataAsync_ShouldUpdateWithDynamicValues), true, dto, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdatePersonalDataAsync_ShouldUpdateWithDynamicValues), false, dto, 500, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Fact]
        public async Task DeletePersonalDataAsync_ShouldDeleteLatestRecord()
        {
            var latestPersonal = await _dbContext.PersonalData
                .OrderByDescending(p => p.PersonalId)
                .FirstOrDefaultAsync();

            if (latestPersonal == null)
            {
                await LogResult(nameof(DeletePersonalDataAsync_ShouldDeleteLatestRecord), false,
                    new { Error = "No personal data found" }, 404, "No personal data found in DB");
                throw new InvalidOperationException("No personal data found in DB. Please run CreatePersonalData test first.");
            }

            try
            {
                var result = await _repo.DeletePersonalDataAsync(
                    latestPersonal.PersonalId,
                    deletedBy: (int)latestPersonal.CreatedBy, 
                    reasonText: $"Deleted_{Guid.NewGuid():N}".Substring(0, 12));

                result.Should().BeTrue();

                var deleted = await _dbContext.PersonalData.FindAsync(latestPersonal.PersonalId);
                deleted!.IsActive.Should().BeFalse();

                await LogResult(nameof(DeletePersonalDataAsync_ShouldDeleteLatestRecord), true,
                    new { latestPersonal.PersonalId, latestPersonal.UserId }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeletePersonalDataAsync_ShouldDeleteLatestRecord), false,
                    new { latestPersonal.PersonalId }, 500, ex.Message);
                throw;
            }
        }
    }
}
