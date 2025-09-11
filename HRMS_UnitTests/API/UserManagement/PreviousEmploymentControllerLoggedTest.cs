using FluentAssertions;
using HRMS_API.Controllers.UserManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace HRMS_UnitTests.API.UserManagement
{
    public class PreviousEmploymentControllerLoggedTests
    {
        private readonly Mock<IPreviousEmploymentService> _mockService;
        private readonly PreviousEmploymentController _controller;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "PreviousEmployment");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "PreviousEmploymentEndpointTestResults.txt");

        public PreviousEmploymentControllerLoggedTests()
        {
            _mockService = new Mock<IPreviousEmploymentService>();

            var httpContextAccessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
            httpContextAccessor.HttpContext.User = new ClaimsPrincipal(
                new ClaimsIdentity(new[] { new Claim("uid", "1") }, "mock"));

            var currentUser = new CurrentUserAccessor(httpContextAccessor);
            _controller = new PreviousEmploymentController(_mockService.Object, currentUser);
        }

        private async Task LogResult(string testName, bool passed, object inputData, string? errorMessage = null)
        {
            Directory.CreateDirectory(LogDirectory);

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

        // ---------------- GET ----------------
        [Theory]
        [InlineData(1, "Company1")]
        [InlineData(2, "Company2")]
        public async Task GetPreviousEmploymentList_ShouldReturnOk(int id, string companyName)
        {
            try
            {
                var expectedList = new List<PreviousEmploymentDto>
                {
                    new() { Id = id, CompanyName = companyName, IsActive = true, CreatedBy = 1, CreatedByName = "Admin", CreatedAt = DateTime.UtcNow }
                };

                _mockService.Setup(s => s.GetPreviousEmploymentsAsync(
                        It.IsAny<int?>(),
                        It.IsAny<int?>(),
                        It.IsAny<int?>(),
                        It.IsAny<bool?>(),
                        It.IsAny<CancellationToken>()))
                    .ReturnsAsync(expectedList);

                var result = await _controller.GetPreviousEmploymentList(CancellationToken.None);

                var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                var list = ok.Value.Should().BeAssignableTo<IEnumerable<PreviousEmploymentDto>>().Subject;
                list.Should().ContainSingle(d => d.CompanyName == companyName);

                await LogResult(nameof(GetPreviousEmploymentList_ShouldReturnOk), true, new { id, companyName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetPreviousEmploymentList_ShouldReturnOk), false, new { id, companyName }, ex.Message);
                throw;
            }
        }

        // ---------------- CREATE ----------------
        [Theory]
        [InlineData(1, "Company1")]
        [InlineData(2, "Company2")]
        public async Task CreatePreviousEmployment_ShouldReturnOk(int userId, string companyName)
        {
            var dto = new PreviousEmploymentInDto
            {
                UserId = userId,
                CompanyName = companyName,
                FromDate = DateTime.UtcNow.AddYears(-2),
                ToDate = DateTime.UtcNow,
                RoleId = 1,
                DesignationId = 1,
                Salary = 50000,
                FunctionalArea = "IT",
                Location = "NY",
                Others = "N/A"
            };

            try
            {
                _mockService.Setup(s => s.CreatePreviousEmploymentAsync(dto, 1, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(true);

                var result = await _controller.CreatePreviousEmploymentAsync(dto, CancellationToken.None);

                var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                ok.Value.Should().Be("Previous employment created successfully.");

                await LogResult(nameof(CreatePreviousEmployment_ShouldReturnOk), true, dto);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(CreatePreviousEmployment_ShouldReturnOk), false, dto, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(1, "UpdatedCompany1")]
        [InlineData(2, "UpdatedCompany2")]
        public async Task UpdatePreviousEmployment_ShouldReturnOk(int id, string companyName)
        {
            var dto = new PreviousEmploymentUpdateDto
            {
                Id = id,
                CompanyName = companyName,
                FromDate = DateTime.UtcNow.AddYears(-3),
                ToDate = DateTime.UtcNow,
                RoleId = 2,
                DesignationId = 2,
                Salary = 60000,
                FunctionalArea = "Finance",
                Location = "LA",
                Others = "Updated"
            };

            try
            {
                _mockService.Setup(s => s.UpdatePreviousEmploymentAsync(dto, 1, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(true);

                var result = await _controller.UpdatePreviousEmploymentAsync(dto, CancellationToken.None);

                var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                ok.Value.Should().Be("Previous employment updated successfully.");

                await LogResult(nameof(UpdatePreviousEmployment_ShouldReturnOk), true, dto);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdatePreviousEmployment_ShouldReturnOk), false, dto, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(1, 1, "Reason1")]
        [InlineData(2, 2, "Reason2")]
        public async Task DeletePreviousEmployment_ShouldReturnOk(int id, int deletedBy, string reason)
        {
            try
            {
                _mockService.Setup(s => s.DeletePreviousEmploymentAsync(id, deletedBy, reason, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(true);

                var result = await _controller.DeletePreviousEmployment(id, deletedBy, reason, CancellationToken.None);

                var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                ok.Value.Should().Be("Previous employment deleted successfully.");

                await LogResult(nameof(DeletePreviousEmployment_ShouldReturnOk), true, new { id, deletedBy, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeletePreviousEmployment_ShouldReturnOk), false, new { id, deletedBy, reason }, ex.Message);
                throw;
            }
        }
    }
}
