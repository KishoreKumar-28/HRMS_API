using FirebaseAdmin;
using FluentAssertions;
using Google.Apis.Auth.OAuth2;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.Notifications;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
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
using System.ComponentModel;

namespace HRMS_UnitTests.API.UserManagement
{
    public class DrivingDataServiceIntegrationTests
    {
        private readonly HRMSDbContext _dbContext;
        private readonly DrivingDataService _drivingDataService;
        private readonly IStatusRepository _statusRepository;
        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "UserManagementService");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "DrivingDataServiceTestResults.txt");
        public static IEnumerable<object[]> CreateDrivingDataTestData => new List<object[]>
        {
            new object[]
            {
                7,
                "TN01-2025-0002", 
                "FEB",           
                "2030",          
                "Ramanathapuram"
            }
        };
        public DrivingDataServiceIntegrationTests()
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

            var repo = new DrivingDataRepo(_dbContext);
            var auditRepo = new AuditRepository(_dbContext);
            var statusRepo = new StatusRepository(_dbContext);
            var masterRepo = new MasterRepo(_dbContext, auditRepo);
            var fakeHttpContext = new FakeHttpContextAccessor(7, "Muralitharan", "Admin");
            var permissionSettings = new PermissionSettings();
            if (!config.GetSection("Permissions:UserManagement").Exists())
                config.GetSection("UserManagement").Bind(permissionSettings.UserManagement);
            var optionsval = Options.Create(permissionSettings);
            var currentUser = new CurrentUserAccessor(fakeHttpContext, _dbContext, optionsval);
            var userRepo = new UserManagementRepo(_dbContext);
            IAuditRepository auditRepository = new AuditRepository(_dbContext);
            INotificationRepository notifRepo = new NotificationRepository(_dbContext, auditRepository, currentUser);
            IUserDeviceRepository deviceRepo = new UserDeviceRepository(_dbContext, auditRepository, currentUser);
            IDeviceTypeRepository deviceTypeRepo = new DeviceTypeRepository(_dbContext, auditRepository);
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
            _drivingDataService = new DrivingDataService(repo, auditRepo);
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

        [Theory]
        [MemberData(nameof(CreateDrivingDataTestData))]
        public async Task CreateDrivingDataAsync_ShouldStoreInDevDb(
            int userId,
            string licenseNo,
            string validFrom,
            string validYear,
            string placeOfIssue)
        {
            var dto = new DrivingDatumInDto
            {
                UserId = userId,
                HasLicense = true,
                LicenseNo = licenseNo,
                ValidMonth = validFrom,
                FourWheeler = true,
                TwoWheeler = false,
                International = false,
                National = true,
                PlaceOfIssue = placeOfIssue,
                ValidYear = validYear
            };
            try
            {
                var ok = await _drivingDataService.CreateDrivingDataAsync(dto, userId, default);
                ok.Should().BeTrue("service should create a new driving data record");
                var inserted = await _dbContext.DrivingData
                       .FirstOrDefaultAsync(m => m.LicenseNo == licenseNo);
                inserted.Should().NotBeNull();

                await LogResult(nameof(CreateDrivingDataAsync_ShouldStoreInDevDb), true, dto, 201);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(CreateDrivingDataAsync_ShouldStoreInDevDb), false, dto, 500, ex.Message);
                throw;

            }
        }

        // ---------------- GET ----------------
        [Theory]
        [InlineData(7)]
        public async Task GetDrivingDataListAsync_Positive_ShouldReturn200(int userId)
        {
            try
            {
                var result = await _drivingDataService.GetDrivingDataListAsync(userId,userId, null, true, default);

                result.Should().NotBeNull();

                await LogResult(nameof(GetDrivingDataListAsync_Positive_ShouldReturn200), true, new { userId }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetDrivingDataListAsync_Positive_ShouldReturn200), false, new { userId }, 500, ex.Message);
                throw;
            }
        }

        [Theory]
        [InlineData(99999)]
        public async Task GetDrivingDataListAsync_Negative_ShouldReturn404(int userId)
        {
            try
            {
                var result = await _drivingDataService.GetDrivingDataListAsync(userId, userId, null, true, default);

                if (result.Items == null || !result.Items.Any())
                {
                    await LogResult(nameof(GetDrivingDataListAsync_Negative_ShouldReturn404), true, new { userId }, 404);
                }
                else
                {
                    await LogResult(nameof(GetDrivingDataListAsync_Negative_ShouldReturn404), false, new { userId }, 200, "Unexpectedly found data");
                }
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetDrivingDataListAsync_Negative_ShouldReturn404), false, new { userId }, 500, ex.Message);
                throw;
            }
        }

        [Theory]
        [InlineData(7, "2040", "JAN")]
        public async Task UpdateDrivingDataAsync_ShouldReturn200(int dlId, string validYear, string validMonth)
        {
            var existing = await _dbContext.DrivingData.FirstOrDefaultAsync(m => m.Dlid == dlId);
            if (existing == null)
            {
                await LogResult(nameof(UpdateDrivingDataAsync_ShouldReturn200), false,
                    new { dlId, validYear, validMonth }, 404, $"Driving license with ID {dlId} not found in Dev DB");
                throw new KeyNotFoundException($"Driving license with ID {dlId} not found in Dev DB");
            }

            var dto = new DrivingDatumInDto
            {
                Dlid = dlId,
                UserId = existing.UserId,
                HasLicense = true,
                LicenseNo = existing.LicenseNo,
                ValidMonth = validMonth,
                FourWheeler = true,
                TwoWheeler = false,
                International = false,
                National = true,
                PlaceOfIssue = existing.PlaceOfIssue,
                ValidYear = validYear
                
            };

            try
            {
                var result = await _drivingDataService.UpdateDrivingDataAsync(dto, existing.UserId, default);
                result.Should().BeTrue();

                var updated = await _dbContext.DrivingData.FindAsync(dlId);
                updated!.ValidMonth.Should().Be(validMonth);
                updated.ValidYear.Should().Be(validYear);

                await LogResult(nameof(UpdateDrivingDataAsync_ShouldReturn200), true, dto, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateDrivingDataAsync_ShouldReturn200), false, dto, 500, ex.Message);
                throw;
            }
        }

        //  ---------------- DELETE ----------------
        [Theory]
        [InlineData(2, 7)]
        public async Task DeleteDrivingDatAsync_ShouldReturn200(int dlId, int deletedBy)
        {
            var existing = await _dbContext.DrivingData.FirstOrDefaultAsync(m => m.Dlid == dlId);
            if (existing == null)
            {
                await LogResult(nameof(DeleteDrivingDatAsync_ShouldReturn200), false,
                    new { dlId, deletedBy }, 404, $"Driving data with ID {dlId} not found in Dev DB");
                throw new KeyNotFoundException($"Driving data  with ID {dlId} not found in Dev DB");
            }

            try
            {
                var result = await _drivingDataService.DeleteDrivingDataAsync(dlId, deletedBy, default);
                result.Should().BeTrue();

                var deleted = await _dbContext.DrivingData.FindAsync(dlId);
                deleted!.IsActive.Should().BeFalse();

                await LogResult(nameof(DeleteDrivingDatAsync_ShouldReturn200), true, new { dlId, deletedBy }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteDrivingDatAsync_ShouldReturn200), false, new { dlId, deletedBy }, 500, ex.Message);
                throw;
            }
        }

    }
}
