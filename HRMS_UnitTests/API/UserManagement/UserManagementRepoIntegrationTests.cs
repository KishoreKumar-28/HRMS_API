////using FluentAssertions;
////using HRMS_Application.Services.UserManagement;
////using HRMS_Domain.Context;
////using HRMS_Domain.Models.DTOs.UserManagement;
////using HRMS_Domain.Utilities.JWT;
////using HRMS_Infrastructure.Repository.Audit;
////using HRMS_Infrastructure.Repository.UserManagement;
////using HRMS_UnitTests.TestHelpers;
////using Microsoft.EntityFrameworkCore;
////using Microsoft.Extensions.Configuration;
////using System;
////using System.IO;
////using System.Linq;
////using System.Threading.Tasks;
////using Xunit;

////namespace HRMS_UnitTests.Application.UserManagement
////{
////    public class UserManagementServiceIntegrationTests
////    {
////        private static readonly object _fileLock = new();
////        private readonly HRMSDbContext _dbContext;
////        private readonly UserManagementService _userManagementService;

////        private static readonly string SolutionRoot =
////            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

////        private static readonly string LogDirectory =
////            Path.Combine(SolutionRoot, "TestLogs", "UserManagementService");

////        private static readonly string LogFile =
////            Path.Combine(LogDirectory, "UserServiceTestResults.txt");
////        public static IEnumerable<object[]> CreateUserTestData =>
////        new List<object[]>
////        {
////        new object[]
////        {
////            $"UserSvc_{new Random().Next(1000, 9999)}",
////            $"usersvc_{Guid.NewGuid():N}@test.com",
////            "pwd123",
////            $"EMP{new Random().Next(1000, 9999)}",
////            7
////        }
////        };
////        public static IEnumerable<object[]> UpdateUserTestData =>
////        new List<object[]>
////        {
////        new object[] { 26, $"UpdatedUser_{Guid.NewGuid()}", $"updated_{Guid.NewGuid()}@test.com", "newpwd123", $"EMP{new Random().Next(1000, 9999)}",7 }
////        };
////        public UserManagementServiceIntegrationTests()
////        {
////            var config = new ConfigurationBuilder()
////                .SetBasePath(Directory.GetCurrentDirectory())
////                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
////                .Build();

////            var connectionString = config.GetConnectionString("DefaultConnection");

////            var options = new DbContextOptionsBuilder<HRMSDbContext>()
////                .UseNpgsql(connectionString)
////                .Options;

////            _dbContext = new HRMSDbContext(options);


////            var userRepo = new UserManagementRepo(_dbContext);
////            var auditRepo = new AuditRepository(_dbContext);

//            var passportRepo = new PassportDataRepo(_dbContext);
//            var personalRepo = new PersonalDataRepo(_dbContext);
//            var drivingRepo = new DrivingDataRepo(_dbContext);
//            var medicalRepo = new MedicalDataRepo(_dbContext);
//            var fakeHttpContext = new FakeHttpContextAccessor(7, "Muralitharan", "Admin");
//            var currentUser = new CurrentUserAccessor(fakeHttpContext, _dbContext);
//            //_userManagementService = new UserManagementService(userRepo, auditRepo, currentUser, personalRepo, drivingRepo, medicalRepo, passportRepo);
//        }

////        private async Task LogResult(
////            string testName,
////            bool passed,
////            object inputData,
////            int httpStatusCode,
////            string? errorMessage = null)
////        {
////            Directory.CreateDirectory(LogDirectory);

////            var status = passed ? "PASS" : "FAIL";

////            var logEntry = new System.Text.StringBuilder();
////            logEntry.AppendLine("--------------------------------------------------");
////            logEntry.AppendLine($"Test Method : {testName}");
////            logEntry.AppendLine($"Status      : {status}");
////            logEntry.AppendLine($"Http Code   : {httpStatusCode}");
////            logEntry.AppendLine($"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
////            logEntry.AppendLine($"Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}");

////            if (!passed && !string.IsNullOrEmpty(errorMessage))
////                logEntry.AppendLine($"Error       : {errorMessage}");

////            logEntry.AppendLine("--------------------------------------------------");
////            logEntry.AppendLine();
////            lock (_fileLock)
////            {
////                File.AppendAllTextAsync(LogFile, logEntry.ToString());
////            }
////        }

////        // ---------------- CREATE ----------------
////        [Theory]
////        [MemberData(nameof(CreateUserTestData))]
////        public async Task CreateUserAsync_ShouldStoreInDevDb(string userName, string email, string password, string employeeCode, int createdBy)
////        {
////            var dto = new UserInDto
////            {
////                UserName = userName,
////                Email = email,
////                Password = password,
////                EmployeeCode = employeeCode,
////                CompanyId = Guid.Parse("b875bb95-e2c6-4415-bdd0-da6d8b659193"),
////                RoleId = 4,
////                BranchId = 1,
////                DepartmentId = 1,
////                TeamId = 1,
////                WeekScheduleId = 1,
////                ShiftId = 2,
////                DesignationId = 1,
////                ReportingTo = 7,
////                CreatedBy = createdBy,
////                IsActive = true
////            };

////            try
////            {
////                var result = await _userManagementService.CreateUserAsync(dto, default);
////                result.Should().BeTrue();

////                var inserted = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
////                inserted.Should().NotBeNull();

////                await LogResult(nameof(CreateUserAsync_ShouldStoreInDevDb), true, dto, 201);
////            }
////            catch (Exception ex)
////            {
////                await LogResult(nameof(CreateUserAsync_ShouldStoreInDevDb), false, dto, 500, ex.Message);
////                throw;
////            }
////        }

////        // ---------------- GET ----------------
////        [Theory]
////        [InlineData("Muralitharan")]
////        public async Task GetUserListAsync_Positive_ShouldReturn200(string userName)
////        {
////            try
////            {
////                var result = await _userManagementService.GetUserListAsync(
////                    companyId: null,
////                    branchId: null,
////                    userId: null,
////                    userName: userName,
////                    departmentId: null,
////                    teamId: null,
////                    reportingToId: null,
////                    isActive: true,
////                    ct: default);

////                result.Should().NotBeEmpty();

////                await LogResult(nameof(GetUserListAsync_Positive_ShouldReturn200), true, new { userName }, 200);
////            }
////            catch (Exception ex)
////            {
////                await LogResult(nameof(GetUserListAsync_Positive_ShouldReturn200), false, new { userName }, 500, ex.Message);
////                throw;
////            }
////        }

////        [Theory]
////        [InlineData("NoSuchSvcUser9999")]
////        public async Task GetUserListAsync_Negative_ShouldReturn404(string userName)
////        {
////            try
////            {
////                var result = await _userManagementService.GetUserListAsync(
////                    companyId: Guid.Parse("b875bb95-e2c6-4415-bdd0-da6d8b659193"),
////                    branchId: null,
////                    userId: null,
////                    userName: userName,
////                    departmentId: null,
////                    teamId: null,
////                    reportingToId: null,
////                    isActive: true,
////                    ct: default);

////                if (!result.Any())
////                {
////                    await LogResult(nameof(GetUserListAsync_Negative_ShouldReturn404), true, new { userName }, 404);
////                }
////                else
////                {
////                    await LogResult(nameof(GetUserListAsync_Negative_ShouldReturn404), false, new { userName }, 200, "Unexpectedly found data");
////                }
////            }
////            catch (Exception ex)
////            {
////                await LogResult(nameof(GetUserListAsync_Negative_ShouldReturn404), false, new { userName }, 500, ex.Message);
////                throw;
////            }
////        }

////        // ---------------- UPDATE ----------------
////        [Theory]
////        [MemberData(nameof(UpdateUserTestData))]
////        public async Task UpdateUserAsync_ShouldReturn200(int userId, string newUserName, string email, string password, string employeeCode, int editedBy)
////        {
////            var existingUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == userId);
////            if (existingUser == null)
////            {
////                await LogResult(nameof(UpdateUserAsync_ShouldReturn200), false,
////                    new { userId, newUserName, email, employeeCode, editedBy },
////                    404, $"User with ID {userId} not found in Dev DB");
////                throw new KeyNotFoundException($"User with ID {userId} not found in Dev DB");
////            }

//            var dto = new UserUpdateInDto
//            {
//                UserId = userId,
//                UserName = newUserName,
//                Email = email,
//                Password = password,
//                EmployeeCode = employeeCode,
//                CompanyId = (Guid)existingUser.CompanyId,
//                RoleId = (short)existingUser.RoleId,
//                BranchId = (short)existingUser.BranchId,
//                DepartmentId = (short)existingUser.DepartmentId,
//                TeamId = (short)existingUser.TeamId,
//                WeekScheduleId = (short)existingUser.WeekScheduleId,
//                ShiftId = (short)existingUser.ShiftId,
//                DesignationId = (short)existingUser.DesignationId,
//                ReportingTo = (int)existingUser.ReportingTo,
//                EditedBy = editedBy,
//                IsActive = true
//            };

//            try
//            {
//                await LogResult(nameof(UpdateUserAsync_ShouldReturn200), false,
//                    new { userId, newUserName, email, employeeCode, editedBy },
//                    404, $"User with ID {userId} not found in Dev DB");
//                throw new KeyNotFoundException($"User with ID {userId} not found in Dev DB");
//            }

//            var dto = new UserInDto
//            {
//                UserId = userId,
//                UserName = newUserName,
//                Email = email,
//                Password = password,
//                EmployeeCode = employeeCode,
//                CompanyId = (Guid)existingUser.CompanyId,
//                RoleId = (short)existingUser.RoleId,
//                BranchId = (short)existingUser.BranchId,
//                DepartmentId = (short)existingUser.DepartmentId,
//                TeamId = (short)existingUser.TeamId,
//                WeekScheduleId = (short)existingUser.WeekScheduleId,
//                ShiftId = (short)existingUser.ShiftId,
//                DesignationId = (short)existingUser.DesignationId,
//                ReportingTo = (int)existingUser.ReportingTo,
//                EditedBy = editedBy,
//                IsActive = true
//            };

//            try
//            {
//                var result = await _userManagementService.UpdateUserAsync(dto, default);
//                result.Should().BeTrue();

////                var updated = await _dbContext.Users.FindAsync(userId);
////                updated!.UserName.Should().Be(newUserName);
////                updated.Email.Should().Be(email);

////                await LogResult(nameof(UpdateUserAsync_ShouldReturn200), true, dto, 200);
////            }
////            catch (Exception ex)
////            {
////                await LogResult(nameof(UpdateUserAsync_ShouldReturn200), false, dto, 500, ex.Message);
////                throw;
////            }
////        }

////        // ---------------- DELETE ----------------
////        [Theory]
////        [InlineData(27, 6, "Test delete")]
////        public async Task DeleteUserAsync_ShouldReturn200(int userId, int deletedBy, string reasonText)
////        {
////            var existingUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == userId);
////            if (existingUser == null)
////            {
////                await LogResult(nameof(DeleteUserAsync_ShouldReturn200), false,
////                    new { userId, deletedBy, reasonText },
////                    404, $"User with ID {userId} not found in Dev DB");
////                throw new KeyNotFoundException($"User with ID {userId} not found in Dev DB");
////            }

////            try
////            {
////                var result = await _userManagementService.DeleteUserAsync(userId, deletedBy, reasonText, default);
////                result.Should().BeTrue();

////                var deleted = await _dbContext.Users.FindAsync(userId);
////                deleted!.IsActive.Should().BeFalse();

////                await LogResult(nameof(DeleteUserAsync_ShouldReturn200), true, new { userId, deletedBy, reasonText }, 200);
////            }
////            catch (Exception ex)
////            {
////                await LogResult(nameof(DeleteUserAsync_ShouldReturn200), false, new { userId, deletedBy, reasonText }, 500, ex.Message);
////                throw;
////            }
////        }
////    }
////}
