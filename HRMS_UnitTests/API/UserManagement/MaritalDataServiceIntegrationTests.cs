//using FluentAssertions;
//using HRMS_Application.Services.UserManagement;
//using HRMS_Domain.Context;
//using HRMS_Domain.Models.DTOs.UserManagement;
//using HRMS_Infrastructure.Repository.Audit;
//using HRMS_Infrastructure.Repository.UserManagement;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//using Xunit;

//namespace HRMS_UnitTests.Application.UserManagement
//{
//    public class MaritalDataServiceIntegrationTests
//    {
//        private static readonly object _fileLock = new();
//        private readonly HRMSDbContext _dbContext;
//        private readonly MaritalDataServices _maritalDataService;

//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "UserManagementService");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "MaritalServiceTestResults.txt");

//        public static IEnumerable<object[]> CreateMaritalTestData =>
//            new List<object[]>
//            {
//                new object[]
//                {
//                    7, // userId
//                    "Married", // MaritalStatus
//                    DateTime.UtcNow.AddYears(-2), // WeddingDate
//                    true
//                }
//            };

//        public MaritalDataServiceIntegrationTests()
//        {
//            var config = new ConfigurationBuilder()
//                .SetBasePath(Directory.GetCurrentDirectory())
//                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
//                .Build();

//            var connectionString = config.GetConnectionString("DefaultConnection");

//            var options = new DbContextOptionsBuilder<HRMSDbContext>()
//                .UseNpgsql(connectionString)
//                .Options;

//            _dbContext = new HRMSDbContext(options);

//            var repo = new MaritalDataRepo(_dbContext);
//            var auditRepo = new AuditRepository(_dbContext);

//            _maritalDataService = new MaritalDataServices(repo, auditRepo);
//        }

//        private async Task LogResult(string testName, bool passed, object inputData, int statusCode, string? errorMessage = null)
//        {
//            Directory.CreateDirectory(LogDirectory);

//            var status = passed ? "PASS" : "FAIL";

//            var logEntry = new System.Text.StringBuilder();
//            logEntry.AppendLine("--------------------------------------------------");
//            logEntry.AppendLine($"Test Method : {testName}");
//            logEntry.AppendLine($"Status      : {status}");
//            logEntry.AppendLine($"Code        : {statusCode}");
//            logEntry.AppendLine($"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
//            logEntry.AppendLine($"Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}");

//            if (!passed && !string.IsNullOrEmpty(errorMessage))
//                logEntry.AppendLine($"Error       : {errorMessage}");

//            logEntry.AppendLine("--------------------------------------------------");
//            logEntry.AppendLine();

//            await File.AppendAllTextAsync(LogFile, logEntry.ToString());
//        }

//        // ---------------- CREATE ----------------
//        [Theory]
//        [MemberData(nameof(CreateMaritalTestData))]
//        public async Task CreateMaritalDataAsync_ShouldStoreInDevDb(int userId, string maritalStatus, DateTime weddingDate, bool isActive)
//        {
//            var dto = new MaritalDatumInDto
//            {
//                MaritalStatus = maritalStatus,
//                WeddingDate = weddingDate
//            };

//            try
//            {
//                var result = await _maritalDataService.CreateMaritalDataAsync(dto, userId, default);
//                result.Should().BeTrue();

//                var inserted = await _dbContext.MaritalData
//                    .FirstOrDefaultAsync(m => m.UserId == userId && m.MaritalStatus == maritalStatus);
//                inserted.Should().NotBeNull();

//                await LogResult(nameof(CreateMaritalDataAsync_ShouldStoreInDevDb), true, dto, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(CreateMaritalDataAsync_ShouldStoreInDevDb), false, dto, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- GET ----------------
//        [Theory]
//        [InlineData(7)]
//        public async Task GetMaritalDataListAsync_Positive_ShouldReturn200(int userId)
//        {
//            try
//            {
//                var result = await _maritalDataService.GetMaritalDataListAsync(userId, null, true, default);

//                result.Should().NotBeEmpty();

//                await LogResult(nameof(GetMaritalDataListAsync_Positive_ShouldReturn200), true, new { userId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetMaritalDataListAsync_Positive_ShouldReturn200), false, new { userId }, 500, ex.Message);
//                throw;
//            }
//        }

//        [Theory]
//        [InlineData(99999)]
//        public async Task GetMaritalDataListAsync_Negative_ShouldReturn404(int userId)
//        {
//            try
//            {
//                var result = await _maritalDataService.GetMaritalDataListAsync(userId, null, true, default);

//                if (!result.Any())
//                {
//                    await LogResult(nameof(GetMaritalDataListAsync_Negative_ShouldReturn404), true, new { userId }, 404);
//                }
//                else
//                {
//                    await LogResult(nameof(GetMaritalDataListAsync_Negative_ShouldReturn404), false, new { userId }, 200, "Unexpectedly found data");
//                }
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetMaritalDataListAsync_Negative_ShouldReturn404), false, new { userId }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- UPDATE ----------------
//        [Theory]
//        [InlineData(5, "Divorced", "Updated via test")]
//        public async Task UpdateMaritalDataAsync_ShouldReturn200(int maritalInfoId, string newStatus, string testNote)
//        {
//            var existing = await _dbContext.MaritalData.FirstOrDefaultAsync(m => m.MaritalInfoId == maritalInfoId);
//            if (existing == null)
//            {
//                await LogResult(nameof(UpdateMaritalDataAsync_ShouldReturn200), false,
//                    new { maritalInfoId, newStatus }, 404, $"Marital record with ID {maritalInfoId} not found in Dev DB");
//                throw new KeyNotFoundException($"Marital record with ID {maritalInfoId} not found in Dev DB");
//            }

//            var dto = new MaritalDatumInDto
//            {
//                MaritalInfoId = maritalInfoId,
//                MaritalStatus = newStatus,
//                WeddingDate = existing.WeddingDate
//            };

//            try
//            {
//                var result = await _maritalDataService.UpdateMaritalDataAsync(dto, 7, default);
//                result.Should().BeTrue();

//                var updated = await _dbContext.MaritalData.FindAsync(maritalInfoId);
//                updated!.MaritalStatus.Should().Be(newStatus);

//                await LogResult(nameof(UpdateMaritalDataAsync_ShouldReturn200), true, dto, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateMaritalDataAsync_ShouldReturn200), false, dto, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- DELETE ----------------
//        [Theory]
//        [InlineData(4, 7)]
//        public async Task DeleteMaritalDataAsync_ShouldReturn200(int maritalInfoId, int deletedBy)
//        {
//            var existing = await _dbContext.MaritalData.FirstOrDefaultAsync(m => m.MaritalInfoId == maritalInfoId);
//            if (existing == null)
//            {
//                await LogResult(nameof(DeleteMaritalDataAsync_ShouldReturn200), false,
//                    new { maritalInfoId, deletedBy }, 404, $"Marital record with ID {maritalInfoId} not found in Dev DB");
//                throw new KeyNotFoundException($"Marital record with ID {maritalInfoId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _maritalDataService.DeleteMaritalDataAsync(maritalInfoId, deletedBy, default);
//                result.Should().BeTrue();

//                var deleted = await _dbContext.MaritalData.FindAsync(maritalInfoId);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeleteMaritalDataAsync_ShouldReturn200), true, new { maritalInfoId, deletedBy }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteMaritalDataAsync_ShouldReturn200), false, new { maritalInfoId, deletedBy }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
