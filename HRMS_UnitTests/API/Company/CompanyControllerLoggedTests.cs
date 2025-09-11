using FluentAssertions;
using HRMS_API.Controllers.CompanyController;
using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_UnitTests.API.Company
{
    public class CompanyControllerLoggedTests
    {
        private readonly Mock<ICompanyService> _mockService;
        private readonly CompanyController _controller;
        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "Company");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "CompanyEndpointTestResults.txt");

        public CompanyControllerLoggedTests()
        {
            _mockService = new Mock<ICompanyService>();

            var httpContextAccessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
            httpContextAccessor.HttpContext.User = new ClaimsPrincipal(
                new ClaimsIdentity(new[] { new Claim("uid", "1") }, "mock"));

            var currentUser = new CurrentUserAccessor(httpContextAccessor);
            _controller = new CompanyController(_mockService.Object, currentUser);
        }

        private async Task LogResult(string testName, bool passed, object inputData, string? errorMessage = null)
        {
            Directory.CreateDirectory(LogDirectory);
            var status = passed ? "PASS" : "FAIL";

            var sb = new StringBuilder();
            sb.AppendLine("--------------------------------------------------");
            sb.AppendLine($"Test Method : {testName}");
            sb.AppendLine($"Status      : {status}");
            sb.AppendLine($"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}");
            if (!passed && errorMessage != null)
                sb.AppendLine($"Error       : {errorMessage}");
            sb.AppendLine("--------------------------------------------------\n");

            await File.AppendAllTextAsync(LogFile, sb.ToString());
        }

        // ---------- GET ----------
        [Theory]
        [InlineData(null)]
        [InlineData((short)1)]
        public async Task Get_ShouldReturnOkOrNotFound(short? companyId)
        {
            try
            {
                if (companyId == null)
                {
                    _mockService.Setup(s => s.GetCompanies(companyId))
                                .ReturnsAsync(new List<HRMS_Domain.Models.Entity.Company>()); 
                }
                else
                {
                    _mockService.Setup(s => s.GetCompanies(companyId))
                                .ReturnsAsync(new List<HRMS_Domain.Models.Entity.Company>
                                { new HRMS_Domain.Models.Entity.Company { CompanyId = 1, Name = "Kryptos" } });
                }

                var result = await _controller.Get(companyId);

                if (companyId == null)
                {
                    result.Should().BeOfType<NotFoundObjectResult>();
                }
                else
                {
                    var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                    var companies = ok.Value.Should().BeAssignableTo<IEnumerable<HRMS_Domain.Models.Entity.Company>>().Subject;
                    companies.Should().ContainSingle(c => c.Name == "Kryptos");
                }

                await LogResult(nameof(Get_ShouldReturnOkOrNotFound), true, new { companyId });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Get_ShouldReturnOkOrNotFound), false, new { companyId }, ex.Message);
                throw;
            }
        }


        [Theory]
        [InlineData("NewCompany")]
        public async Task Add_ShouldReturnCreated(string companyName)
        {
            try
            {
                _mockService.Setup(s => s.AddCompany(companyName, It.IsAny<int>()))
                            .Returns(Task.CompletedTask);

                var result = await _controller.Add(companyName);

                result.Should().BeOfType<StatusCodeResult>()
                      .Which.StatusCode.Should().Be(StatusCodes.Status201Created);

                await LogResult(nameof(Add_ShouldReturnCreated), true, new { companyName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Add_ShouldReturnCreated), false, new { companyName }, ex.Message);
                throw;
            }
        }



        [Fact]
        public async Task Add_ShouldReturnBadRequest_WhenCompanyNameInvalid()
        {
            try
            {
                var result = await _controller.Add(string.Empty);
                result.Should().BeOfType<BadRequestObjectResult>()
                      .Which.Value.Should().Be("Invalid company data.");

                await LogResult(nameof(Add_ShouldReturnBadRequest_WhenCompanyNameInvalid), true, new { companyName = "" });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Add_ShouldReturnBadRequest_WhenCompanyNameInvalid), false, new { companyName = "" }, ex.Message);
                throw;
            }
        }

        // ---------- UPDATE ----------
        [Theory]
        [InlineData((short)1, "UpdatedCompany")]
        public async Task Update_ShouldReturnOk(short companyId, string companyName)
        {
            try
            {
                _mockService.Setup(s => s.UpdateCompany(companyId, companyName, It.IsAny<int>()))
                            .Returns(Task.CompletedTask);

                var result = await _controller.Update(companyId, companyName);

                result.Should().BeOfType<OkResult>();
                await LogResult(nameof(Update_ShouldReturnOk), true, new { companyId, companyName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Update_ShouldReturnOk), false, new { companyId, companyName }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Update_ShouldReturnBadRequest_WhenCompanyIdInvalid()
        {
            try
            {
                var result = await _controller.Update(0, "Invalid");
                result.Should().BeOfType<BadRequestObjectResult>()
                      .Which.Value.Should().Be("Invalid CompanyId");

                await LogResult(nameof(Update_ShouldReturnBadRequest_WhenCompanyIdInvalid), true, new { companyId = 0 });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Update_ShouldReturnBadRequest_WhenCompanyIdInvalid), false, new { companyId = 0 }, ex.Message);
                throw;
            }
        }

        // ---------- DELETE ----------
        [Theory]
        [InlineData((short)1)]
        public async Task Delete_ShouldReturnNoContent(short companyId)
        {
            try
            {
                _mockService.Setup(s => s.DeleteCompany(companyId, It.IsAny<int>()))
                            .Returns(Task.CompletedTask);

                var result = await _controller.Delete(companyId);
                result.Should().BeOfType<NoContentResult>();

                await LogResult(nameof(Delete_ShouldReturnNoContent), true, new { companyId });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Delete_ShouldReturnNoContent), false, new { companyId }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Delete_ShouldReturnBadRequest_WhenCompanyIdInvalid()
        {
            try
            {
                var result = await _controller.Delete(0);
                result.Should().BeOfType<BadRequestObjectResult>()
                      .Which.Value.Should().Be("Invalid CompanyId");

                await LogResult(nameof(Delete_ShouldReturnBadRequest_WhenCompanyIdInvalid), true, new { companyId = 0 });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Delete_ShouldReturnBadRequest_WhenCompanyIdInvalid), false, new { companyId = 0 }, ex.Message);
                throw;
            }
        }

    }
}
