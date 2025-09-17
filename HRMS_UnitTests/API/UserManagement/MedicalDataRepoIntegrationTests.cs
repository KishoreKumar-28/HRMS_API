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
//    public class MedicalDataRepoIntegrationTests
//    {
//        private readonly HRMSDbContext _dbContext;
//        private readonly MedicalDataRepo _repo;

//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "UserManagement");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "MedicalDataTestResults.txt");

//        public MedicalDataRepoIntegrationTests()
//        {
//            var config = new ConfigurationBuilder()
//                .SetBasePath(Directory.GetCurrentDirectory())
//                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
//                .Build();

//            var connectionString = config.GetConnectionString("DefaultConnection");

//            var options = new DbContextOptionsBuilder<HRMSDbContext>()
//                .UseNpgsql(connectionString) // Or UseSqlServer if SQL Server
//                .Options;

//            _dbContext = new HRMSDbContext(options);
//            _repo = new MedicalDataRepo(_dbContext);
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
//        public async Task CreateMedicalDataAsync_ShouldCreateWithDynamicValues()
//        {
//            var latestUser = await _dbContext.Users
//                .OrderByDescending(u => u.UserId)
//                .FirstOrDefaultAsync();

//            if (latestUser == null)
//            {
//                await LogResult(nameof(CreateMedicalDataAsync_ShouldCreateWithDynamicValues), false,
//                    new { Error = "No users found" }, 404, "No users found in DB");
//                throw new InvalidOperationException("No users found in DB. Please run CreateUser test first.");
//            }

//            var dto = new MedicalDatumInDto
//            {
//                UserId = latestUser.UserId,
//                BloodGroup = new[] { "A+", "B+", "O+", "AB-" }[new Random().Next(0, 4)],
//                EyePowerRight = $"{new Random().Next(0, 5)}.{new Random().Next(0, 99)}",
//                EyePowerLeft = $"{new Random().Next(0, 5)}.{new Random().Next(0, 99)}",
//                Height = new Random().Next(150, 190),
//                Weight = new Random().Next(50, 100),
//                Hospitalization = "None",
//                History = "No major illness",
//                CreatedBy = latestUser.CreatedBy,
//                IsActive = true
//            };

//            try
//            {
//                var result = await _repo.CreateMedicalDataAsync(dto);
//                result.Should().BeTrue();

//                var inserted = await _dbContext.MedicalData
//                    .OrderByDescending(m => m.MedicalId)
//                    .FirstOrDefaultAsync();

//                inserted.Should().NotBeNull();

//                await LogResult(nameof(CreateMedicalDataAsync_ShouldCreateWithDynamicValues), true, dto, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(CreateMedicalDataAsync_ShouldCreateWithDynamicValues), false, dto, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- UPDATE ----------------
//        [Fact]
//        public async Task UpdateMedicalDataAsync_ShouldUpdateWithDynamicValues()
//        {
//            var latestMedical = await _dbContext.MedicalData
//                .OrderByDescending(m => m.MedicalId)
//                .FirstOrDefaultAsync();

//            if (latestMedical == null)
//            {
//                await LogResult(nameof(UpdateMedicalDataAsync_ShouldUpdateWithDynamicValues), false,
//                    new { Error = "No medical data found" }, 404, "No medical data found in DB");
//                throw new InvalidOperationException("No medical data found in DB. Please run CreateMedicalData test first.");
//            }

//            var dto = new MedicalDatumInDto
//            {
//                MedicalId = latestMedical.MedicalId,
//                UserId = latestMedical.UserId,
//                BloodGroup = "A1B+",
//                EyePowerRight = "1.75",
//                EyePowerLeft = "1.25",
//                Height = latestMedical.Height + 1,
//                Weight = latestMedical.Weight + 2,
//                Hospitalization = "Minor surgery",
//                History = "Updated medical history",
//                EditedBy = latestMedical.CreatedBy,
//                IsActive = true
//            };

//            try
//            {
//                var result = await _repo.UpdateMedicalDataAsync(dto);
//                result.Should().BeTrue();

//                var updated = await _dbContext.MedicalData.FindAsync(latestMedical.MedicalId);
//                updated!.History.Should().Be("Updated medical history");

//                await LogResult(nameof(UpdateMedicalDataAsync_ShouldUpdateWithDynamicValues), true, dto, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateMedicalDataAsync_ShouldUpdateWithDynamicValues), false, dto, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- DELETE ----------------
//        [Fact]
//        public async Task DeleteMedicalDataAsync_ShouldDeleteLatestRecord()
//        {
//            var latestMedical = await _dbContext.MedicalData
//                .OrderByDescending(m => m.MedicalId)
//                .FirstOrDefaultAsync();

//            if (latestMedical == null)
//            {
//                await LogResult(nameof(DeleteMedicalDataAsync_ShouldDeleteLatestRecord), false,
//                    new { Error = "No medical data found" }, 404, "No medical data found in DB");
//                throw new InvalidOperationException("No medical data found in DB. Please run CreateMedicalData test first.");
//            }

//            try
//            {
//                var result = await _repo.DeleteMedicalDataAsync(
//                    latestMedical.MedicalId,
//                    deletedBy: (int)latestMedical.CreatedBy,
//                    reasonText: $"Deleted_{Guid.NewGuid():N}".Substring(0, 12));

//                result.Should().BeTrue();

//                var deleted = await _dbContext.MedicalData.FindAsync(latestMedical.MedicalId);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeleteMedicalDataAsync_ShouldDeleteLatestRecord), true,
//                    new { latestMedical.MedicalId, latestMedical.UserId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteMedicalDataAsync_ShouldDeleteLatestRecord), false,
//                    new { latestMedical.MedicalId }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
