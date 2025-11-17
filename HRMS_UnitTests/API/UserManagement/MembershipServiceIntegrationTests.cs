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
    public class MembershipServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly HRMSDbContext _dbContext;
        private readonly MembershipService _membershipService;
        private readonly IStatusRepository _statusRepository;
        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "UserManagementService");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "MembershipServiceTestResults.txt");

        public static IEnumerable<object[]> CreateMembershipTestData =>
            new List<object[]>
            {
                new object[]
                {
                    7, // userId
                    "Test Member",
                    $"M{new Random().Next(5000, 9999)}",
                    "HealthTest",
                    "Fitness",
                    "Active",
                    DateTime.UtcNow.AddYears(-1),
                    1,
                    0,
                    "Initial subscription",
                    true
                }
            };

        public MembershipServiceIntegrationTests()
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

            var repo = new MembershipRepo(_dbContext);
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
            var notify =new NotificationService(notifRepo, deviceRepo, deviceTypeRepo, fbApp, currentUser);
            _membershipService = new MembershipService(repo, auditRepo, statusRepo, masterRepo,currentUser, userRepo, notify);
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
        [MemberData(nameof(CreateMembershipTestData))]
        public async Task CreateMembershipAsync_ShouldStoreInDevDb(
            int userId,
            string name,
            string membershipNo,
            string category,
            string subCategory,
            string status,
            DateTime membershipFrom,
            int tenureYears,
            int tenureMonths,
            string notes,
            bool isActive)
        {
            var dto = new MembershipInDto
            {
                IsMember=true,
                UserId = userId,
                Name = name,
                MembershipNo = membershipNo,
                Category = category,
                SubCategory = subCategory,
                Status = isActive,
                MembershipFrom = membershipFrom,
                MembershipTenureYears = tenureYears,
                MembershipTenureMonths = tenureMonths,
                Notes = notes
            };

            try
            {
                var result = await _membershipService.CreateMembershipAsync(dto, default);
                result.Should().BeTrue();

                var inserted = await _dbContext.Memberships
                    .FirstOrDefaultAsync(m => m.MembershipNo == membershipNo);
                inserted.Should().NotBeNull();

                await LogResult(nameof(CreateMembershipAsync_ShouldStoreInDevDb), true, dto, 201);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(CreateMembershipAsync_ShouldStoreInDevDb), false, dto, 500, ex.Message);
                throw;
            }
        }

        // ---------------- GET ----------------
        [Theory]
        [InlineData(7)]
        public async Task GetMembershipListAsync_Positive_ShouldReturn200(int userId)
        {
            try
            {
                var result = await _membershipService.GetMembershipListAsync(userId, null, true, default);

                result.Should().NotBeEmpty();

                await LogResult(nameof(GetMembershipListAsync_Positive_ShouldReturn200), true, new { userId }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetMembershipListAsync_Positive_ShouldReturn200), false, new { userId }, 500, ex.Message);
                throw;
            }
        }

        [Theory]
        [InlineData(99999)]
        public async Task GetMembershipListAsync_Negative_ShouldReturn404(int userId)
        {
            try
            {
                var result = await _membershipService.GetMembershipListAsync(userId, null, true, default);

                if (!result.Any())
                {
                    await LogResult(nameof(GetMembershipListAsync_Negative_ShouldReturn404), true, new { userId }, 404);
                }
                else
                {
                    await LogResult(nameof(GetMembershipListAsync_Negative_ShouldReturn404), false, new { userId }, 200, "Unexpectedly found data");
                }
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetMembershipListAsync_Negative_ShouldReturn404), false, new { userId }, 500, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(1, "UPDATED_NAME", "UPDATED_CATEGORY")]
        public async Task UpdateMembershipAsync_ShouldReturn200(int membershipId, string newName, string newCategory)
        {
            var existing = await _dbContext.Memberships.FirstOrDefaultAsync(m => m.MembershipId == membershipId);
            if (existing == null)
            {
                await LogResult(nameof(UpdateMembershipAsync_ShouldReturn200), false,
                    new { membershipId, newName, newCategory }, 404, $"Membership with ID {membershipId} not found in Dev DB");
                throw new KeyNotFoundException($"Membership with ID {membershipId} not found in Dev DB");
            }

            var dto = new MembershipInDto
            {
                MembershipId = membershipId,
                IsMember=existing.IsMember,
                UserId = existing.UserId,
                Name = newName,
                MembershipNo = existing.MembershipNo,
                Category = newCategory,
                SubCategory = existing.SubCategory,
                Status = existing.Status,
                MembershipFrom = (DateTime)existing.MembershipFrom,
                MembershipTenureYears = existing.MembershipTenureYears,
                MembershipTenureMonths = existing.MembershipTenureMonths,
                Notes = existing.Notes
            };

            try
            {
                var result = await _membershipService.UpdateMembershipAsync(dto, default);
                result.Should().BeTrue();

                var updated = await _dbContext.Memberships.FindAsync(membershipId);
                updated!.Name.Should().Be(newName);
                updated.Category.Should().Be(newCategory);

                await LogResult(nameof(UpdateMembershipAsync_ShouldReturn200), true, dto, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateMembershipAsync_ShouldReturn200), false, dto, 500, ex.Message);
                throw;
            }
        }

       //  ---------------- DELETE ----------------
        [Theory]
        [InlineData(1, 7)]
        public async Task DeleteMembershipAsync_ShouldReturn200(int membershipId, int deletedBy)
        {
            var existing = await _dbContext.Memberships.FirstOrDefaultAsync(m => m.MembershipId == membershipId);
            if (existing == null)
            {
                await LogResult(nameof(DeleteMembershipAsync_ShouldReturn200), false,
                    new { membershipId, deletedBy }, 404, $"Membership with ID {membershipId} not found in Dev DB");
                throw new KeyNotFoundException($"Membership with ID {membershipId} not found in Dev DB");
            }

            try
            {
                var result = await _membershipService.DeleteMembershipAsync(membershipId, deletedBy, default);
                result.Should().BeTrue();

                var deleted = await _dbContext.Memberships.FindAsync(membershipId);
                deleted!.IsActive.Should().BeFalse();

                await LogResult(nameof(DeleteMembershipAsync_ShouldReturn200), true, new { membershipId, deletedBy }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteMembershipAsync_ShouldReturn200), false, new { membershipId, deletedBy }, 500, ex.Message);
                throw;
            }
        }
    }
}
