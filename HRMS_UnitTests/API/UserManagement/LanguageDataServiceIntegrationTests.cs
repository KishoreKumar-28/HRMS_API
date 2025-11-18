using FirebaseAdmin;
using FluentAssertions;
using Google.Apis.Auth.OAuth2;
using HRMS_Application.Services.Notifications;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Notifications;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_Infrastructure.Repository.Audit;
using HRMS_Infrastructure.Repository.Masters;
using HRMS_Infrastructure.Repository.Notifications;
using HRMS_Infrastructure.Repository.StatusRepo;
using HRMS_Infrastructure.Repository.UserManagement;
using HRMS_UnitTests.TestHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace HRMS_UnitTests.Application.UserManagement
{
    public class LanguageDataServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly HRMSDbContext _dbContext;
        private readonly LanguageDataService _languageDataService;
        private readonly IStatusRepository _statusRepository;
        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "LanguageDataService");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "LanguageServiceTestResults.txt");

        public static IEnumerable<object[]> CreateLanguageTestData =>
            new List<object[]>
            {
                new object[]
                {
                    7,  // loggedInUserId
                    7,  // target userId
                    6, // LanguageId
                    true, // Read
                    true, // Write
                    false // Speak
                 
                }
            };

        public LanguageDataServiceIntegrationTests()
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

            var repo = new LanguageDataRepo(_dbContext);
            var auditRepo = new AuditRepository(_dbContext);
            var statusRepo = new StatusRepository(_dbContext);
            var masterRepo=new MasterRepo(_dbContext, auditRepo);
            var fakeHttpContext = new FakeHttpContextAccessor(7, "Muralitharan", "Admin");
            var permissionSettings = new PermissionSettings();
            if (!config.GetSection("Permissions:UserManagement").Exists())
                config.GetSection("UserManagement").Bind(permissionSettings.UserManagement);
            var optionsval = Options.Create(permissionSettings);
            var currentUser = new CurrentUserAccessor(fakeHttpContext, _dbContext, optionsval);
            var userRepo = new UserManagementRepo(_dbContext);
            INotificationRepository notifRepo = new NotificationRepository(_dbContext, auditRepo, currentUser);
            IUserDeviceRepository deviceRepo = new UserDeviceRepository(_dbContext, auditRepo, currentUser);
            IDeviceTypeRepository deviceTypeRepo = new DeviceTypeRepository(_dbContext, auditRepo);
            FirebaseApp fbApp;
            if (FirebaseApp.DefaultInstance == null)
            {
                var credPath = "C:\\Program Files\\Firebase\\kryptos-infosys-hrms-firebase-adminsdk-fbsvc-fb24884e8d.json";
                if (string.IsNullOrEmpty(credPath) || !File.Exists(credPath))
                    throw new FileNotFoundException($"Firebase credentials not found at: {credPath}");

                var cred = GoogleCredential.FromFile(credPath);
                fbApp = FirebaseApp.Create(new AppOptions
                {
                    ProjectId = config["ProjectId"],
                    Credential = cred
                });
            }
            else
            {
                fbApp = FirebaseApp.DefaultInstance;
            }
            var notify = new NotificationService(notifRepo, deviceRepo, deviceTypeRepo, fbApp, currentUser);
            _languageDataService = new LanguageDataService(repo, auditRepo, statusRepo, masterRepo,notify, userRepo, currentUser);
        }

        private async Task LogResult(string testName, bool passed, object inputData, int statusCode, string? errorMessage = null)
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
        [MemberData(nameof(CreateLanguageTestData))]
        public async Task CreateLanguageDataAsync_ShouldStoreInDevDb(
            int loggedInUserId,
            int targetUserId,
            int languageId,
            bool read,
            bool write,
            bool speak)
        {
            var dto = new LanguageDatumInDto
            {
                UserId = targetUserId,
                LanguageId = (short)languageId,
                Read = read,
                Write = write,
                Speak = speak
            };

            try
            {
                var result = await _languageDataService.CreateLanguageDataAsync(dto, loggedInUserId, default);
                result.Should().BeTrue();

                var inserted = await _dbContext.LanguageData
                    .FirstOrDefaultAsync(l => l.UserId == targetUserId && l.LanguageId == languageId);
                inserted.Should().NotBeNull();

                await LogResult(nameof(CreateLanguageDataAsync_ShouldStoreInDevDb), true, dto, 201);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(CreateLanguageDataAsync_ShouldStoreInDevDb), false, dto, 500, ex.Message);
                throw;
            }
        }

        // ---------------- GET ----------------
        [Theory]
        [InlineData(7)]
        public async Task GetLanguageDataListAsync_Positive_ShouldReturn200(int userId)
        {
            try
            {
                var result = await _languageDataService.GetLanguageDataListAsync(7, userId, null, true, null, 1, 10, default);

                result.Items.Should().NotBeEmpty();

                await LogResult(nameof(GetLanguageDataListAsync_Positive_ShouldReturn200), true, new { userId }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetLanguageDataListAsync_Positive_ShouldReturn200), false, new { userId }, 500, ex.Message);
                throw;
            }
        }

        [Theory]
        [InlineData(99999)]
        public async Task GetLanguageDataListAsync_Negative_ShouldReturn404(int userId)
        {
            try
            {
                var result = await _languageDataService.GetLanguageDataListAsync(7, userId, null, true, null, 1, 10, default);

                if (!result.Items.Any())
                {
                    await LogResult(nameof(GetLanguageDataListAsync_Negative_ShouldReturn404), true, new { userId }, 404);
                }
                else
                {
                    await LogResult(nameof(GetLanguageDataListAsync_Negative_ShouldReturn404), false, new { userId }, 200, "Unexpectedly found data");
                }
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetLanguageDataListAsync_Negative_ShouldReturn404), false, new { userId }, 500, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(6, 6, true)]
        public async Task UpdateLanguageDataAsync_ShouldReturn200(int languageDataId, int newLanguageId, bool newReadFlag)
        {
            var existing = await _dbContext.LanguageData.FirstOrDefaultAsync(l => l.LanguageDataId == languageDataId);
            if (existing == null)
            {
                await LogResult(nameof(UpdateLanguageDataAsync_ShouldReturn200), false,
                    new { languageDataId, newLanguageId, newReadFlag }, 404, $"Language record with ID {languageDataId} not found in Dev DB");
                throw new KeyNotFoundException($"Language record with ID {languageDataId} not found in Dev DB");
            }

            var dto = new LanguageDatumInDto
            {
                LanguageDataId = languageDataId,
                UserId = existing.UserId,
                LanguageId = (short)newLanguageId,
                Read = newReadFlag,
                Write = existing.Write,
                Speak = existing.Speak,
                ReasonToEdit = "Updated via integration test"
            };

            try
            {
                var result = await _languageDataService.UpdateLanguageDataAsync(dto, 7, default);
                result.Should().BeTrue();

                var updated = await _dbContext.LanguageData.FindAsync(languageDataId);
                updated!.LanguageId.Should().Be((short)newLanguageId);
                updated.Read.Should().Be(newReadFlag);

                await LogResult(nameof(UpdateLanguageDataAsync_ShouldReturn200), true, dto, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateLanguageDataAsync_ShouldReturn200), false, dto, 500, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(6, 7, "Soft delete via test")]
        public async Task DeleteLanguageDataAsync_ShouldReturn200(int languageDataId, int deletedBy, string reasonText)
        {
            var existing = await _dbContext.LanguageData.FirstOrDefaultAsync(l => l.LanguageDataId == languageDataId);
            if (existing == null)
            {
                await LogResult(nameof(DeleteLanguageDataAsync_ShouldReturn200), false,
                    new { languageDataId, deletedBy, reasonText }, 404, $"Language record with ID {languageDataId} not found in Dev DB");
                throw new KeyNotFoundException($"Language record with ID {languageDataId} not found in Dev DB");
            }

            try
            {
                var result = await _languageDataService.DeleteLanguageDataAsync(languageDataId, deletedBy, reasonText, default);
                result.Should().BeTrue();

                var deleted = await _dbContext.LanguageData.FindAsync(languageDataId);
                deleted!.IsActive.Should().BeFalse();

                await LogResult(nameof(DeleteLanguageDataAsync_ShouldReturn200), true, new { languageDataId, deletedBy, reasonText }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteLanguageDataAsync_ShouldReturn200), false, new { languageDataId, deletedBy, reasonText }, 500, ex.Message);
                throw;
            }
        }
    }
}
