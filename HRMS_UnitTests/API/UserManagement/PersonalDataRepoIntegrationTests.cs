//using FluentAssertions;
//using HRMS_Application.Interfaces.UserManagement;
//using HRMS_Application.Services.UserManagement;
//using HRMS_Domain.Context;
//using HRMS_Domain.Models.DTOs.UserManagement;
//using HRMS_Domain.Utilities.JWT;
//using HRMS_Infrastructure.Repository.Audit;
//using HRMS_Infrastructure.Repository.UserManagement;
//using HRMS_UnitTests.TestHelpers;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//using Xunit;

//namespace HRMS_UnitTests.Application.UserManagement
//{
//    public class PersonalDataServiceIntegrationTests
//    {
//        private static readonly object _fileLock = new();
//        private readonly HRMSDbContext _dbContext;
//        private readonly PersonalDataService _personalDataService;

//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "UserManagementService");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "PersonalServiceTestResults.txt");

//        public static IEnumerable<object[]> CreatePersonalTestData =>
//            new List<object[]>
//            {
//                new object[]
//                {
//                    7, // userId
//                    "Murali Kumar",
//                    "MK",
//                    new DateTime(1990, 1, 1),
//                    "murali.official@test.com",
//                    "murali.personal@test.com",
//                    "India",
//                    "Tamil Nadu",
//                    "Chennai",
//                    "B.Tech",
//                    false,
//                    "Hindu",
//                    true
//                }
//            };

//        public PersonalDataServiceIntegrationTests()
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

//            var repo = new PersonalDataRepo(_dbContext);
//            var auditRepo = new AuditRepository(_dbContext);
//            var fakeHttpContext = new FakeHttpContextAccessor(7, "Muralitharan", "Admin");
//            var currentUser = new CurrentUserAccessor(fakeHttpContext, _dbContext);

//            _personalDataService = new PersonalDataService(repo, auditRepo, currentUser);
//        }

//        private async Task LogResult(
//            string testName,
//            bool passed,
//            object inputData,
//            int statusCode,
//            string? errorMessage = null)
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
//        [MemberData(nameof(CreatePersonalTestData))]
//        public async Task CreatePersonalDataAsync_ShouldStoreInDevDb(
//            int userId,
//            string name,
//            string shortName,
//            DateTime dob,
//            string officialEmail,
//            string personalEmail,
//            string countryOfBirth,
//            string domicileState,
//            string placeOfBirth,
//            string highQualification,
//            bool isSpeciallyAbled,
//            string religion,
//            bool isActive)
//        {
//            var dto = new PersonalDatumInDto
//            {
//                UserId = userId,
//                Name = name,
//                ShortName = shortName,
//                Dob = dob,
//                OfficialEmail = officialEmail,
//                PersonalEmail = personalEmail,
//                CountryOfBirth = countryOfBirth,
//                DomicileState = domicileState,
//                PlaceOfBirth = placeOfBirth,
//                HighQualification = highQualification,
//                IsSpeciallyAbled = isSpeciallyAbled,
//                Religion = religion,
//                IsActive = isActive,
//                CreatedBy = 7
                
//            };

//            try
//            {
//                var result = await _personalDataService.CreatePersonalDataAsync(dto, default);
//                result.Should().BeTrue();

//                var inserted = await _dbContext.PersonalData
//                    .FirstOrDefaultAsync(p => p.OfficialEmail == officialEmail);
//                inserted.Should().NotBeNull();

//                await LogResult(nameof(CreatePersonalDataAsync_ShouldStoreInDevDb), true, dto, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(CreatePersonalDataAsync_ShouldStoreInDevDb), false, dto, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- GET ----------------
//        [Theory]
//        [InlineData(7)]
//        public async Task GetPersonalDataListAsync_Positive_ShouldReturn200(int userId)
//        {
//            try
//            {
//                var result = await _personalDataService.GetPersonalDataListAsync(
//                    userId,
//                    null,
//                    true,
//                    default);

//                result.Should().NotBeEmpty();

//                await LogResult(nameof(GetPersonalDataListAsync_Positive_ShouldReturn200), true, new { userId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetPersonalDataListAsync_Positive_ShouldReturn200), false, new { userId }, 500, ex.Message);
//                throw;
//            }
//        }

//        [Theory]
//        [InlineData(99999)]
//        public async Task GetPersonalDataListAsync_Negative_ShouldReturn404(int userId)
//        {
//            try
//            {
//                var result = await _personalDataService.GetPersonalDataListAsync(
//                    userId,
//                    null,
//                    true,
//                    default);

//                if (!result.Any())
//                {
//                    await LogResult(nameof(GetPersonalDataListAsync_Negative_ShouldReturn404), true, new { userId }, 404);
//                }
//                else
//                {
//                    await LogResult(nameof(GetPersonalDataListAsync_Negative_ShouldReturn404), false, new { userId }, 200, "Unexpectedly found data");
//                }
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetPersonalDataListAsync_Negative_ShouldReturn404), false, new { userId }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- UPDATE ----------------
//        [Theory]
//        [InlineData(10, "Updated Name", "UpdatedEmail@test.com")]
//        public async Task UpdatePersonalDataAsync_ShouldReturn200(int personalId, string newName, string newEmail)
//        {
//            var existing = await _dbContext.PersonalData.FirstOrDefaultAsync(p => p.PersonalId == personalId);
//            if (existing == null)
//            {
//                await LogResult(nameof(UpdatePersonalDataAsync_ShouldReturn200), false,
//                    new { personalId, newName, newEmail }, 404, $"PersonalData with ID {personalId} not found in Dev DB");
//                throw new KeyNotFoundException($"PersonalData with ID {personalId} not found in Dev DB");
//            }

//            var dto = new PersonalDatumInDto
//            {
//                PersonalId = personalId,
//                UserId = existing.UserId,
//                Name = newName,
//                ShortName = existing.ShortName,
//                Dob = existing.Dob,
//                OfficialEmail = newEmail,
//                PersonalEmail = existing.PersonalEmail,
//                CountryOfBirth = existing.CountryOfBirth,
//                DomicileState = existing.DomicileState,
//                PlaceOfBirth = existing.PlaceOfBirth,
//                HighQualification = existing.HighQualification,
//                IsSpeciallyAbled = existing.IsSpeciallyAbled,
//                Religion = existing.Religion,
//                EditedBy = 7,
//                IsActive = true,
//                ReasonToEdit = "Running Test through Test project"
//            };

//            try
//            {
//                var result = await _personalDataService.UpdatePersonalDataAsync(dto, default);
//                result.Should().BeTrue();

//                var updated = await _dbContext.PersonalData.FindAsync(personalId);
//                updated!.Name.Should().Be(newName);
//                updated.OfficialEmail.Should().Be(newEmail);

//                await LogResult(nameof(UpdatePersonalDataAsync_ShouldReturn200), true, dto, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdatePersonalDataAsync_ShouldReturn200), false, dto, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- DELETE ----------------
//        [Theory]
//        [InlineData(10, 7, "Test delete personal")]
//        public async Task DeletePersonalDataAsync_ShouldReturn200(int personalId, int deletedBy, string reasonText)
//        {
//            var existing = await _dbContext.PersonalData.FirstOrDefaultAsync(p => p.PersonalId == personalId);
//            if (existing == null)
//            {
//                await LogResult(nameof(DeletePersonalDataAsync_ShouldReturn200), false,
//                    new { personalId, deletedBy, reasonText }, 404, $"PersonalData with ID {personalId} not found in Dev DB");
//                throw new KeyNotFoundException($"PersonalData with ID {personalId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _personalDataService.DeletePersonalDataAsync(personalId, deletedBy, reasonText, default);
//                result.Should().BeTrue();

//                var deleted = await _dbContext.PersonalData.FindAsync(personalId);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeletePersonalDataAsync_ShouldReturn200), true, new { personalId, deletedBy, reasonText }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeletePersonalDataAsync_ShouldReturn200), false, new { personalId, deletedBy, reasonText }, 500, ex.Message);
//                throw;
//            }
//        }

//        [Theory]
//        [InlineData(null, null, null, true, 1, 2)] // page 1, size 2, active only
//        public async Task GetPersonalDataListPagedAsync_Positive_ShouldReturn200(
//    string? searchText,
//    int? userId,
//    int? personalId,
//    bool? isActive,
//    int pageNo,
//    int pageSize)
//        {
//            try
//            {
//                // Act
//                var result = await _personalDataService.GetPersonalDataListPagedAsync(
//                    searchText,
//                    userId,
//                    personalId,
//                    isActive,
//                    pageNo,
//                    pageSize,
//                    default);

//                // Assert
//                result.Should().NotBeNull();
//                result.Items.Should().NotBeEmpty();
//                result.PageNo.Should().Be(pageNo);
//                result.PageSize.Should().Be(pageSize);

//                await LogResult(nameof(GetPersonalDataListPagedAsync_Positive_ShouldReturn200),
//                    true,
//                    new { searchText, userId, personalId, isActive, pageNo, pageSize },
//                    200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetPersonalDataListPagedAsync_Positive_ShouldReturn200),
//                    false,
//                    new { searchText, userId, personalId, isActive, pageNo, pageSize },
//                    500,
//                    ex.Message);
//                throw;
//            }
//        }

//    }
//}
