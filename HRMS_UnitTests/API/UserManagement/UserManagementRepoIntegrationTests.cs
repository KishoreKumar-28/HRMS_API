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
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace HRMS_UnitTests.Infrastructure.UserManagement
{
    public class UserManagementRepoIntegrationTests
    {
        private readonly HRMSDbContext _dbContext;
        private readonly UserManagementRepo _repo;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "UserManagement");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "UserRepoTestResults.txt");

        public UserManagementRepoIntegrationTests()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = config.GetConnectionString("DefaultConnection");

            var options = new DbContextOptionsBuilder<HRMSDbContext>()
                .UseNpgsql(connectionString) // Or UseSqlServer(connectionString) if SQL Server
                .Options;

            _dbContext = new HRMSDbContext(options);
            _repo = new UserManagementRepo(_dbContext);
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
        [Theory]
        [InlineData("UserRepoTest9", "userrepo9@test.com", "pwd123", "EMPX09", 4)]
        [InlineData("UserRepoTest10", "userrepo10@test.com", "pwd456", "EMPX10", 6)]
        public async Task CreateUserAsync_ShouldStoreInDevDb(string userName, string email, string password, string employeeCode, int createdBy)
        {
            var dto = new UserInDto
            {
                UserName = userName,
                Email = email,
                Password = password,
                EmployeeCode = employeeCode,
                RoleId=4,
                BranchId = 1,
                DepartmentId = 1,
                TeamId = 1,
                WeekScheduleId = 1,
                ShiftId = 2,
                DesignationId = 1,
                ReportingTo=7,
                CreatedBy = createdBy,
                IsActive = true
            };

            try
            {
                var result = await _repo.CreateUserAsync(dto);
                result.Should().BeTrue();

                var inserted = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
                inserted.Should().NotBeNull();

                await LogResult(nameof(CreateUserAsync_ShouldStoreInDevDb), true, dto, 201);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(CreateUserAsync_ShouldStoreInDevDb), false, dto, 500, ex.Message);
                throw;
            }
        }

        // ---------------- GET ----------------
        [Theory]
        [InlineData("UserRepoTest4")]
        public async Task GetUserListAsync_Positive_ShouldReturn200(string userName)
        {
            try
            {
                var result = await _repo.GetUserListAsync(userName: userName, isActive: true);
                result.Should().NotBeEmpty();

                await LogResult(nameof(GetUserListAsync_Positive_ShouldReturn200), true, new { userName }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetUserListAsync_Positive_ShouldReturn200), false, new { userName }, 500, ex.Message);
                throw;
            }
        }

        [Theory]
        [InlineData("NoSuchUser9999")]
        public async Task GetUserListAsync_Negative_ShouldReturn404(string userName)
        {
            try
            {
                var result = await _repo.GetUserListAsync(userName: userName, isActive: true);
                if (!result.Any())
                {
                    await LogResult(nameof(GetUserListAsync_Negative_ShouldReturn404), true, new { userName }, 404);
                }
                else
                {
                    await LogResult(nameof(GetUserListAsync_Negative_ShouldReturn404), false, new { userName }, 200, "Unexpectedly found data");
                }
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetUserListAsync_Negative_ShouldReturn404), false, new { userName }, 500, ex.Message);
                throw;
            }
        }

        [Theory]
        [InlineData(26, "UpdatedUserName", "updateduser@test.com", "newpwd123", "EMP999", 4)]
        public async Task UpdateUserAsync_ShouldReturn200(int userId, string newUserName, string email, string password, string employeeCode, int editedBy)
        {
            // Arrange: fetch the user from DB
            var existingUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (existingUser == null)
            {
                await LogResult(nameof(UpdateUserAsync_ShouldReturn200), false,
                    new { userId, newUserName, email, employeeCode, editedBy },
                    404, $"User with ID {userId} not found in Dev DB");
                throw new KeyNotFoundException($"User with ID {userId} not found in Dev DB");
            }

            var dto = new UserInDto
            {
                UserId = userId,               
                UserName = newUserName,
                Email = email,
                Password = password,
                EmployeeCode = employeeCode,
                RoleId=(short)existingUser.RoleId,
                BranchId = (short)existingUser.BranchId,
                DepartmentId = (short)existingUser.DepartmentId,
                TeamId = (short)existingUser.TeamId,
                WeekScheduleId = (short)existingUser.WeekScheduleId,
                ShiftId = (short)existingUser.ShiftId,
                DesignationId = (short)existingUser.DesignationId,
                ReportingTo= (int)existingUser.ReportingTo,
                EditedBy = editedBy,
                IsActive = true
            };

            try
            {
                // Act
                var result = await _repo.UpdateUserAsync(dto);
                result.Should().BeTrue();

                // Assert
                var updated = await _dbContext.Users.FindAsync(userId);
                updated!.UserName.Should().Be(newUserName);
                updated.Email.Should().Be(email);

                await LogResult(nameof(UpdateUserAsync_ShouldReturn200), true, dto, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateUserAsync_ShouldReturn200), false, dto, 500, ex.Message);
                throw;
            }
        }


        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(27, 6, "Test delete")] // pass an existing UserId from Dev DB
        public async Task DeleteUserAsync_ShouldReturn200(int userId, int deletedBy, string reasonText)
        {
            // Arrange: fetch user by UserId
            var existingUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (existingUser == null)
            {
                await LogResult(nameof(DeleteUserAsync_ShouldReturn200), false,
                    new { userId, deletedBy, reasonText },
                    404, $"User with ID {userId} not found in Dev DB");
                throw new KeyNotFoundException($"User with ID {userId} not found in Dev DB");
            }

            try
            {
                // Act
                var result = await _repo.DeleteUserAsync(userId, deletedBy, reasonText);
                result.Should().BeTrue();

                // Assert
                var deleted = await _dbContext.Users.FindAsync(userId);
                deleted!.IsActive.Should().BeFalse();

                await LogResult(nameof(DeleteUserAsync_ShouldReturn200), true, new { userId, deletedBy, reasonText }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteUserAsync_ShouldReturn200), false, new { userId, deletedBy, reasonText }, 500, ex.Message);
                throw;
            }
        }

    }
}
