//using FluentAssertions;
//using HRMS_Domain.Context;
//using HRMS_Domain.Models.DTOs.UserManagement;
//using HRMS_Domain.Models.Entity;
//using HRMS_Infrastructure.Repository.UserManagement;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//using Xunit;

//namespace HRMS_UnitTests.Infrastructure.UserManagement
//{
//    public class PassportDataRepoIntegrationTests
//    {
//        private readonly HRMSDbContext _dbContext;
//        private readonly PassportDataRepo _repo;

//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "UserManagement");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "PassportDataTestResults.txt");

//        public PassportDataRepoIntegrationTests()
//        {
//            var config = new ConfigurationBuilder()
//                .SetBasePath(Directory.GetCurrentDirectory())
//                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
//                .Build();

//            var connectionString = config.GetConnectionString("DefaultConnection");

//            var options = new DbContextOptionsBuilder<HRMSDbContext>()
//                .UseNpgsql(connectionString) // Or UseSqlServer if applicable
//                .Options;

//            _dbContext = new HRMSDbContext(options);
//            _repo = new PassportDataRepo(_dbContext);
//        }

//        private async Task LogResult(
//            string testName,
//            bool passed,
//            object inputData,
//            int httpStatusCode,
//            string? errorMessage = null)
//        {
//            Directory.CreateDirectory(LogDirectory);

//            var status = passed ? "PASS" : "FAIL";

//            var logEntry = new System.Text.StringBuilder();
//            logEntry.AppendLine("--------------------------------------------------");
//            logEntry.AppendLine($"Test Method : {testName}");
//            logEntry.AppendLine($"Status      : {status}");
//            logEntry.AppendLine($"Http Code   : {httpStatusCode}");
//            logEntry.AppendLine($"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
//            logEntry.AppendLine($"Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}");

//            if (!passed && !string.IsNullOrEmpty(errorMessage))
//            {
//                logEntry.AppendLine($"Error       : {errorMessage}");
//            }

//            logEntry.AppendLine("--------------------------------------------------");
//            logEntry.AppendLine();

//            await File.AppendAllTextAsync(LogFile, logEntry.ToString());
//        }

//        // ---------------- CREATE ----------------
//        [Fact]
//        public async Task CreatePassportDataAsync_ShouldCreateWithDynamicValues()
//        {
//            var latestUser = await _dbContext.Users
//                .OrderByDescending(u => u.UserId)
//                .FirstOrDefaultAsync();

//            if (latestUser == null)
//            {
//                await LogResult(nameof(CreatePassportDataAsync_ShouldCreateWithDynamicValues), false,
//                    new { Error = "No users found" }, 404, "No users found in DB");
//                throw new InvalidOperationException("No users found in DB. Please run CreateUser test first.");
//            }

//            var dto = new PassportDatumInDto
//            {
//                UserId = latestUser.UserId,
//                HasPassport = true,
//                PassportNumber = $"P{Guid.NewGuid():N}".Substring(0, 10),
//                Name = $"Passport_{Guid.NewGuid():N}".Substring(0, 12),
//                PlaceOfIssue = new[] { "Doha", "Delhi", "Dubai" }[new Random().Next(0, 3)],
//                IssuedOn = DateTime.UtcNow.AddYears(-5),
//                ValidityExpired = DateTime.UtcNow.AddYears(5),
//                Ecnrstatus = true,
//                CreatedBy = latestUser.CreatedBy,
//                IsActive = true
//            };

//            try
//            {
//                var result = await _repo.CreatePassportDataAsync(dto);
//                result.Should().BeTrue();

//                var inserted = await _dbContext.PassportData
//                    .OrderByDescending(p => p.PassportId)
//                    .FirstOrDefaultAsync();

//                inserted.Should().NotBeNull();

//                await LogResult(nameof(CreatePassportDataAsync_ShouldCreateWithDynamicValues), true, dto, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(CreatePassportDataAsync_ShouldCreateWithDynamicValues), false, dto, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- UPDATE ----------------
//        [Fact]
//        public async Task UpdatePassportDataAsync_ShouldUpdateWithDynamicValues()
//        {
//            var latestPassport = await _dbContext.PassportData
//                .OrderByDescending(p => p.PassportId)
//                .FirstOrDefaultAsync();

//            if (latestPassport == null)
//            {
//                await LogResult(nameof(UpdatePassportDataAsync_ShouldUpdateWithDynamicValues), false,
//                    new { Error = "No passport data found" }, 404, "No passport data found in DB");
//                throw new InvalidOperationException("No passport data found in DB. Please run CreatePassportData test first.");
//            }

//            var dto = new PassportDatumInDto
//            {
//                PassportId = latestPassport.PassportId,
//                UserId = latestPassport.UserId,
//                HasPassport = true,
//                PassportNumber = $"UPDATED_{Guid.NewGuid():N}".Substring(0, 10),
//                Name = $"Updated_{Guid.NewGuid():N}".Substring(0, 12),
//                PlaceOfIssue = "UpdatedPlace",
//                IssuedOn = DateTime.UtcNow.AddYears(-3),
//                ValidityExpired = DateTime.UtcNow.AddYears(7),
//                Ecnrstatus = false,
//                EditedBy = latestPassport.CreatedBy,
//                IsActive = true
//            };

//            try
//            {
//                var result = await _repo.UpdatePassportDataAsync(dto);
//                result.Should().BeTrue();

//                var updated = await _dbContext.PassportData.FindAsync(latestPassport.PassportId);
//                updated!.PassportNumber.Should().Be(dto.PassportNumber);

//                await LogResult(nameof(UpdatePassportDataAsync_ShouldUpdateWithDynamicValues), true, dto, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdatePassportDataAsync_ShouldUpdateWithDynamicValues), false, dto, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- DELETE ----------------
//        [Fact]
//        public async Task DeletePassportDataAsync_ShouldDeleteLatestRecord()
//        {
//            var latestPassport = await _dbContext.PassportData
//                .OrderByDescending(p => p.PassportId)
//                .FirstOrDefaultAsync();

//            if (latestPassport == null)
//            {
//                await LogResult(nameof(DeletePassportDataAsync_ShouldDeleteLatestRecord), false,
//                    new { Error = "No passport data found" }, 404, "No passport data found in DB");
//                throw new InvalidOperationException("No passport data found in DB. Please run CreatePassportData test first.");
//            }

//            try
//            {
//                var result = await _repo.DeletePassportDataAsync(
//                    latestPassport.PassportId,
//                    deletedBy: (int)latestPassport.CreatedBy,
//                    reasonText: $"Deleted_{Guid.NewGuid():N}".Substring(0, 12));

//                result.Should().BeTrue();

//                var deleted = await _dbContext.PassportData.FindAsync(latestPassport.PassportId);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeletePassportDataAsync_ShouldDeleteLatestRecord), true,
//                    new { latestPassport.PassportId, latestPassport.UserId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeletePassportDataAsync_ShouldDeleteLatestRecord), false,
//                    new { latestPassport.PassportId }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
