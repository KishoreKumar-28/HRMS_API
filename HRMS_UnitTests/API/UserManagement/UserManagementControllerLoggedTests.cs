using FluentAssertions;
using HRMS_API.Controllers.UserManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.IO;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace HRMS_UnitTests.API.UserManagement
{
    public class UserManagementControllerLoggedTests
    {
        private readonly Mock<IUserManagementService> _mockService;
        private readonly UserManagementController _controller;
        private static readonly string SolutionRoot =
    Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;
     
        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "User");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "UserEndpointTestResults.txt");
        public UserManagementControllerLoggedTests()
        {
            _mockService = new Mock<IUserManagementService>();

            var httpContextAccessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
            httpContextAccessor.HttpContext.User = new ClaimsPrincipal(
                new ClaimsIdentity(new[] { new Claim("uid", "1") }, "mock"));

            var currentUser = new CurrentUserAccessor(httpContextAccessor);
            _controller = new UserManagementController(_mockService.Object, currentUser);
        }

        private async Task LogResult(
     string testName,
     bool passed,
     object inputData,
     string? errorMessage = null)
        {
            Directory.CreateDirectory(LogDirectory); // Ensure folder exists

            var status = passed ? "PASS" : "FAIL";

            var logEntry = new System.Text.StringBuilder();
            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine($"Test Method : {testName}");
            logEntry.AppendLine($"Status      : {status}");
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
        [InlineData("User2", "user1@example.com", "pwd123", "EMP001", 1)]
        [InlineData("User3", "user3@example.com", "pwd456", "EMP002", 2)]
        public async Task CreateUser_ShouldReturnOk(string userName, string email, string password, string employeeCode, int createdBy)
        {
            
            var dto = new UserInDto
            {
                UserName = userName,
                Email = email,
                Password = password,
                EmployeeCode = employeeCode,
                BranchId = 1,
                DepartmentId = 1,
                TeamId = 1,
                WeekScheduleId = 1,
                ShiftId = 1,
                DesignationId = 1,
                CreatedBy = createdBy
            };

            try
            {
                _mockService.Setup(s => s.CreateUserAsync(dto, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.CreateUser(dto, CancellationToken.None);

                var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                ok.Value.Should().Be("User created successfully.");

               
                await LogResult(nameof(CreateUser_ShouldReturnOk), true, new { userName, email, password, employeeCode, createdBy });
            }
            catch (System.Exception ex)
            {
                await LogResult(nameof(CreateUser_ShouldReturnOk), false, new { userName, email, password, employeeCode, createdBy }, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(1, "Updated1", "updated1@example.com", "pwd789", "EMP100", 99)]
        [InlineData(2, "Updated2", "updated2@example.com", "pwd999", "EMP200", 100)]
        public async Task UpdateUser_ShouldReturnOk(int userId, string userName, string email, string password, string employeeCode, int editedBy)
        {
            var dto = new UserInDto
            {
                UserId = userId,
                UserName = userName,
                Email = email,
                Password = password,
                EmployeeCode = employeeCode,
                BranchId = 1,
                DepartmentId = 1,
                TeamId = 1,
                WeekScheduleId = 1,
                ShiftId = 1,
                DesignationId = 1,
                EditedBy = editedBy
            };

            try
            {
                _mockService.Setup(s => s.UpdateUserAsync(dto, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateUser(dto, CancellationToken.None);

                var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                ok.Value.Should().Be("User updated successfully.");

                await LogResult(nameof(UpdateUser_ShouldReturnOk), true, new { userName, email, password, employeeCode, editedBy });
            }
            catch (System.Exception ex)
            {
                await LogResult(nameof(UpdateUser_ShouldReturnOk), false, new { userName, email, password, employeeCode, editedBy }, ex.Message);
                throw;
            }
        }

        // ---------------- GET ----------------
        [Theory]
        [InlineData("TestUser1")]
        [InlineData("TestUser2")]
        public async Task GetUserList_ShouldReturnOk(string expectedName)
        {
            try
            {
                _mockService.Setup(s => s.GetUserListAsync(null, null, null, null, null, null, null, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(new[] { new UserDto { UserId = 1, UserName = expectedName } });

                var result = await _controller.GetUserListAsync(CancellationToken.None);

                var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                var users = ok.Value.Should().BeAssignableTo<IEnumerable<UserDto>>().Subject;
                users.Should().ContainSingle(u => u.UserName == expectedName);

                await LogResult(nameof(GetUserList_ShouldReturnOk), true,new { expectedName });
            }
            catch (System.Exception ex)
            {
                await LogResult(nameof(GetUserList_ShouldReturnOk), false, new { expectedName }, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(1, 77, "Testing delete")]
        [InlineData(2, 88, "Another delete")]
        public async Task DeleteUser_ShouldReturnOk(int userId, int deletedBy, string reason)
        {
            try
            {
                _mockService.Setup(s => s.DeleteUserAsync(userId, deletedBy, reason, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.SoftDeleteUser(userId, deletedBy, reason, CancellationToken.None);

                var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                ok.Value.Should().Be("User deleted successfully.");

                await LogResult(nameof(DeleteUser_ShouldReturnOk), true,new { userId, deletedBy, reason });
            }
            catch (System.Exception ex)
            {
                await LogResult(nameof(DeleteUser_ShouldReturnOk), false, new { userId, deletedBy, reason }, ex.Message);
                throw;
            }
        }
    }
}
