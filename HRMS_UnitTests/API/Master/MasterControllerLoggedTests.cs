using FluentAssertions;
using HRMS_API.Controllers.Masters;
using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace HRMS_UnitTests.API.Masters
{
    public class MasterControllerLoggedTests
    {
        private readonly Mock<IMasterService> _mockService;
        private readonly MasterController _controller;
        private readonly CurrentUserAccessor _user;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "Masters");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "MasterEndpointTestResults.txt");

        public MasterControllerLoggedTests()
        {
            _mockService = new Mock<IMasterService>();

            // Mock current user (uid = 1)
            var httpContextAccessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
            httpContextAccessor.HttpContext.User = new ClaimsPrincipal(
                new ClaimsIdentity(new[] { new Claim("uid", "1") }, "mock"));

            var currentUser = new CurrentUserAccessor(httpContextAccessor);
            _controller = new MasterController(_mockService.Object, currentUser);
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
            logEntry.AppendLine($"Input Data  : {JsonSerializer.Serialize(inputData)}");

            if (!passed && !string.IsNullOrEmpty(errorMessage))
                logEntry.AppendLine($"Error       : {errorMessage}");

            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine();

            await File.AppendAllTextAsync(LogFile, logEntry.ToString());
        }

        #region Role Tests

        // ---------------- GET ----------------
        [Theory]
        [InlineData("Admin")]
        [InlineData("Manager")]
        public async Task GetRoles_ShouldReturnOk(string expectedRole)
        {
            try
            {
                _mockService.Setup(s => s.GetRolesAsync(null, null, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(new[] { new Role { RoleId = 1, RoleName = expectedRole } });

                var result = await _controller.GetRoles(null, null, CancellationToken.None);

                var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
                var roles = ok.Value.Should().BeAssignableTo<IEnumerable<Role>>().Subject;
                roles.Should().ContainSingle(r => r.RoleName == expectedRole);

                await LogResult(nameof(GetRoles_ShouldReturnOk), true, new { expectedRole });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetRoles_ShouldReturnOk), false, new { expectedRole }, ex.Message);
                throw;
            }
        }

        // ---------------- CREATE ----------------
        [Theory]
        [InlineData("HR")]
        [InlineData("Finance")]
        public async Task AddRole_ShouldReturnCreated(string roleName)
        {
            try
            {
                _mockService.Setup(s => s.AddRoleAsync(roleName, 1, It.IsAny<CancellationToken>()))
                            .Returns(Task.CompletedTask);

                var result = await _controller.AddRole(roleName, CancellationToken.None);

                var created = result.Should().BeOfType<StatusCodeResult>().Subject;
                created.StatusCode.Should().Be(StatusCodes.Status201Created);

                await LogResult(nameof(AddRole_ShouldReturnCreated), true, new { roleName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(AddRole_ShouldReturnCreated), false, new { roleName }, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(1, "UpdatedAdmin")]
        [InlineData(2, "UpdatedManager")]
        public async Task UpdateRole_ShouldReturnOk(short id, string newName)
        {
            try
            {
                _mockService.Setup(s => s.UpdateRoleAsync(id, newName, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateRole(id, newName, CancellationToken.None);

                result.Should().BeOfType<OkResult>();

                await LogResult(nameof(UpdateRole_ShouldReturnOk), true, new { id, newName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateRole_ShouldReturnOk), false, new { id, newName }, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public async Task DeleteRole_ShouldReturnNoContent(short id)
        {
            try
            {
                _mockService.Setup(s => s.DeleteRoleAsync(id, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.DeleteRole(id, CancellationToken.None);

                result.Should().BeOfType<NoContentResult>();

                await LogResult(nameof(DeleteRole_ShouldReturnNoContent), true, new { id });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteRole_ShouldReturnNoContent), false, new { id }, ex.Message);
                throw;
            }
        }

        #endregion
        #region Country Tests

        // ---------------- GET ----------------
        [Theory]
        [InlineData("India")]
        [InlineData("USA")]
        public async Task GetCountries_ShouldReturnOk(string expectedCountry)
        {
            try
            {
                _mockService.Setup(s => s.GetCountriesAsync(null, null, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(new[] { new Country { CountryId = 1, CountryName = expectedCountry, IsActive = true } });

                var result = await _controller.GetCountries(null, null, CancellationToken.None);

                var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
                var countries = ok.Value.Should().BeAssignableTo<IEnumerable<Country>>().Subject;
                countries.Should().ContainSingle(c => c.CountryName == expectedCountry);

                await LogResult(nameof(GetCountries_ShouldReturnOk), true, new { expectedCountry });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetCountries_ShouldReturnOk), false, new { expectedCountry }, ex.Message);
                throw;
            }
        }

        // ---------------- CREATE ----------------
        [Theory]
        [InlineData("Germany")]
        [InlineData("Canada")]
        public async Task AddCountry_ShouldReturnCreated(string countryName)
        {
            try
            {
                _mockService.Setup(s => s.AddCountryAsync(countryName, 1, It.IsAny<CancellationToken>()))
                            .Returns(Task.CompletedTask);

                var result = await _controller.AddCountry(countryName, CancellationToken.None);

                var created = result.Should().BeOfType<StatusCodeResult>().Subject;
                created.StatusCode.Should().Be(StatusCodes.Status201Created);

                await LogResult(nameof(AddCountry_ShouldReturnCreated), true, new { countryName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(AddCountry_ShouldReturnCreated), false, new { countryName }, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(1, "Bharat")]
        [InlineData(2, "United States")]
        public async Task UpdateCountry_ShouldReturnOk(short id, string newName)
        {
            try
            {
                _mockService.Setup(s => s.UpdateCountryAsync(id, newName, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateCountry(id, newName, CancellationToken.None);

                result.Should().BeOfType<OkResult>();

                await LogResult(nameof(UpdateCountry_ShouldReturnOk), true, new { id, newName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateCountry_ShouldReturnOk), false, new { id, newName }, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public async Task DeleteCountry_ShouldReturnNoContent(short id)
        {
            try
            {
                _mockService.Setup(s => s.DeleteCountryAsync(id, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.DeleteCountry(id, CancellationToken.None);

                result.Should().BeOfType<NoContentResult>();

                await LogResult(nameof(DeleteCountry_ShouldReturnNoContent), true, new { id });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteCountry_ShouldReturnNoContent), false, new { id }, ex.Message);
                throw;
            }
        }

        #endregion
        #region State Tests

        // ---------------- GET ----------------
        [Theory]
        [InlineData("Tamil Nadu")]
        [InlineData("California")]
        public async Task GetStates_ShouldReturnOk(string expectedState)
        {
            try
            {
                _mockService.Setup(s => s.GetStatesAsync(null, null, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(new[] { new State { StateId = 1, StateName = expectedState, IsActive = true } });

                var result = await _controller.GetStates(null, null, CancellationToken.None);

                var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
                var states = ok.Value.Should().BeAssignableTo<IEnumerable<State>>().Subject;
                states.Should().ContainSingle(s => s.StateName == expectedState);

                await LogResult(nameof(GetStates_ShouldReturnOk), true, new { expectedState });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetStates_ShouldReturnOk), false, new { expectedState }, ex.Message);
                throw;
            }
        }

        // ---------------- CREATE ----------------
        [Theory]
        [InlineData("Karnataka")]
        [InlineData("Texas")]
        public async Task AddState_ShouldReturnCreated(string stateName)
        {
            try
            {
                _mockService.Setup(s => s.AddStateAsync(stateName, 1, It.IsAny<CancellationToken>()))
                            .Returns(Task.CompletedTask);

                var result = await _controller.AddState(stateName, CancellationToken.None);

                var created = result.Should().BeOfType<StatusCodeResult>().Subject;
                created.StatusCode.Should().Be(StatusCodes.Status201Created);

                await LogResult(nameof(AddState_ShouldReturnCreated), true, new { stateName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(AddState_ShouldReturnCreated), false, new { stateName }, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(1, "Kerala")]
        [InlineData(2, "New York")]
        public async Task UpdateState_ShouldReturnOk(short id, string newName)
        {
            try
            {
                _mockService.Setup(s => s.UpdateStateAsync(id, newName, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateState(id, newName, CancellationToken.None);

                result.Should().BeOfType<OkResult>();

                await LogResult(nameof(UpdateState_ShouldReturnOk), true, new { id, newName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateState_ShouldReturnOk), false, new { id, newName }, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public async Task DeleteState_ShouldReturnNoContent(short id)
        {
            try
            {
                _mockService.Setup(s => s.DeleteStateAsync(id, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.DeleteState(id, CancellationToken.None);

                result.Should().BeOfType<NoContentResult>();

                await LogResult(nameof(DeleteState_ShouldReturnNoContent), true, new { id });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteState_ShouldReturnNoContent), false, new { id }, ex.Message);
                throw;
            }
        }

        #endregion

        #region City Tests

        // ---------------- GET ----------------
        [Theory]
        [InlineData("Chennai")]
        [InlineData("New York")]
        public async Task GetCities_ShouldReturnOk(string expectedCity)
        {
            try
            {
                _mockService.Setup(s => s.GetCitiesAsync(null, null, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(new[] { new City { CityId = 1, CityName = expectedCity, IsActive = true } });

                var result = await _controller.GetCities(null, null, CancellationToken.None);

                var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
                var cities = ok.Value.Should().BeAssignableTo<IEnumerable<City>>().Subject;
                cities.Should().ContainSingle(c => c.CityName == expectedCity);

                await LogResult(nameof(GetCities_ShouldReturnOk), true, new { expectedCity });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetCities_ShouldReturnOk), false, new { expectedCity }, ex.Message);
                throw;
            }
        }

        // ---------------- CREATE ----------------
        [Theory]
        [InlineData("Berlin")]
        [InlineData("Toronto")]
        public async Task AddCity_ShouldReturnCreated(string cityName)
        {
            try
            {
                _mockService.Setup(s => s.AddCityAsync(cityName, 1, It.IsAny<CancellationToken>()))
                            .Returns(Task.CompletedTask);

                var result = await _controller.AddCity(cityName, CancellationToken.None);

                var created = result.Should().BeOfType<StatusCodeResult>().Subject;
                created.StatusCode.Should().Be(StatusCodes.Status201Created);

                await LogResult(nameof(AddCity_ShouldReturnCreated), true, new { cityName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(AddCity_ShouldReturnCreated), false, new { cityName }, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(1, "UpdatedChennai")]
        [InlineData(2, "UpdatedNewYork")]
        public async Task UpdateCity_ShouldReturnOk(short id, string newName)
        {
            try
            {
                _mockService.Setup(s => s.UpdateCityAsync(id, newName, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateCity(id, newName, CancellationToken.None);

                result.Should().BeOfType<OkResult>();

                await LogResult(nameof(UpdateCity_ShouldReturnOk), true, new { id, newName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateCity_ShouldReturnOk), false, new { id, newName }, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public async Task DeleteCity_ShouldReturnNoContent(short id)
        {
            try
            {
                _mockService.Setup(s => s.DeleteCityAsync(id, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.DeleteCity(id, CancellationToken.None);

                result.Should().BeOfType<NoContentResult>();

                await LogResult(nameof(DeleteCity_ShouldReturnNoContent), true, new { id });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteCity_ShouldReturnNoContent), false, new { id }, ex.Message);
                throw;
            }
        }

        #endregion
        #region Department Tests

        // ---------------- GET ----------------
        [Theory]
        [InlineData("IT")]
        [InlineData("Finance")]
        public async Task GetDepartments_ShouldReturnOk(string expectedDepartment)
        {
            try
            {
                _mockService.Setup(s => s.GetDepartmentsAsync(null, null, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(new[] { new Department { DepartmentId = 1, DepartmentName = expectedDepartment, IsActive = true } });

                var ct = CancellationToken.None;
                var result = await _controller.GetDepartments(null, null, ct);

                var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
                var departments = ok.Value.Should().BeAssignableTo<IEnumerable<Department>>().Subject;
                departments.Should().ContainSingle(d => d.DepartmentName == expectedDepartment);

                await LogResult(nameof(GetDepartments_ShouldReturnOk), true, new { expectedDepartment });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetDepartments_ShouldReturnOk), false, new { expectedDepartment }, ex.Message);
                throw;
            }
        }

        // ---------------- CREATE ----------------
        [Theory]
        [InlineData("HR")]
        [InlineData("Operations")]
        public async Task AddDepartment_ShouldReturnCreated(string departmentName)
        {
            try
            {
                _mockService.Setup(s => s.AddDepartmentAsync(departmentName, 1, It.IsAny<CancellationToken>()))
                            .Returns(Task.CompletedTask);

                var ct = CancellationToken.None;
                var result = await _controller.AddDepartment(departmentName, ct);

                var created = result.Should().BeOfType<StatusCodeResult>().Subject;
                created.StatusCode.Should().Be(StatusCodes.Status201Created);

                await LogResult(nameof(AddDepartment_ShouldReturnCreated), true, new { departmentName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(AddDepartment_ShouldReturnCreated), false, new { departmentName }, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(1, "UpdatedIT")]
        [InlineData(2, "UpdatedFinance")]
        public async Task UpdateDepartment_ShouldReturnOk(short id, string newName)
        {
            try
            {
                _mockService.Setup(s => s.UpdateDepartmentAsync(id, newName, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var ct = CancellationToken.None;
                var result = await _controller.UpdateDepartment(id, newName, ct);

                result.Should().BeOfType<OkResult>();

                await LogResult(nameof(UpdateDepartment_ShouldReturnOk), true, new { id, newName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateDepartment_ShouldReturnOk), false, new { id, newName }, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public async Task DeleteDepartment_ShouldReturnNoContent(short id)
        {
            try
            {
                _mockService.Setup(s => s.DeleteDepartmentAsync(id, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var ct = CancellationToken.None;
                var result = await _controller.DeleteDepartment(id, ct);

                result.Should().BeOfType<NoContentResult>();

                await LogResult(nameof(DeleteDepartment_ShouldReturnNoContent), true, new { id });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteDepartment_ShouldReturnNoContent), false, new { id }, ex.Message);
                throw;
            }
        }

        #endregion

        #region Designation Tests

        // ---------------- GET ----------------
        [Theory]
        [InlineData("Manager")]
        [InlineData("Developer")]
        public async Task GetDesignations_ShouldReturnOk(string expectedDesignation)
        {
            try
            {
                _mockService.Setup(s => s.GetDesignationsAsync(null, null, CancellationToken.None))
                            .ReturnsAsync(new[] { new Designation { DesignationId = 1, DesignationName = expectedDesignation, IsActive = true } });

                var result = await _controller.GetDesignations(null, null, CancellationToken.None);

                var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
                var designations = ok.Value.Should().BeAssignableTo<IEnumerable<Designation>>().Subject;
                designations.Should().ContainSingle(d => d.DesignationName == expectedDesignation);

                await LogResult(nameof(GetDesignations_ShouldReturnOk), true, new { expectedDesignation });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetDesignations_ShouldReturnOk), false, new { expectedDesignation }, ex.Message);
                throw;
            }
        }

        // ---------------- CREATE ----------------
        [Theory]
        [InlineData("Team Lead")]
        [InlineData("Tester")]
        public async Task AddDesignation_ShouldReturnCreated(string designationName)
        {
            try
            {
                _mockService.Setup(s => s.AddDesignationAsync(designationName, 1, CancellationToken.None))
                            .Returns(Task.CompletedTask);

                var result = await _controller.AddDesignation(designationName, CancellationToken.None);

                var created = result.Should().BeOfType<StatusCodeResult>().Subject;
                created.StatusCode.Should().Be(StatusCodes.Status201Created);

                await LogResult(nameof(AddDesignation_ShouldReturnCreated), true, new { designationName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(AddDesignation_ShouldReturnCreated), false, new { designationName }, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(1, "UpdatedManager")]
        [InlineData(2, "UpdatedDeveloper")]
        public async Task UpdateDesignation_ShouldReturnOk(short id, string newName)
        {
            try
            {
                _mockService.Setup(s => s.UpdateDesignationAsync(id, newName, 1, CancellationToken.None))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateDesignation(id, newName, CancellationToken.None);

                result.Should().BeOfType<OkResult>();

                await LogResult(nameof(UpdateDesignation_ShouldReturnOk), true, new { id, newName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateDesignation_ShouldReturnOk), false, new { id, newName }, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public async Task DeleteDesignation_ShouldReturnNoContent(short id)
        {
            try
            {
                _mockService.Setup(s => s.DeleteDesignationAsync(id, 1, CancellationToken.None))
                            .ReturnsAsync(true);

                var result = await _controller.DeleteDesignation(id, CancellationToken.None);

                result.Should().BeOfType<NoContentResult>();

                await LogResult(nameof(DeleteDesignation_ShouldReturnNoContent), true, new { id });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteDesignation_ShouldReturnNoContent), false, new { id }, ex.Message);
                throw;
            }
        }

        #endregion


        #region Language Tests

        // ---------------- GET ----------------
        [Theory]
        [InlineData("English")]
        [InlineData("French")]
        public async Task GetLanguages_ShouldReturnOk(string expectedLanguage)
        {
            try
            {
                _mockService.Setup(s => s.GetLanguagesAsync(null, null, CancellationToken.None))
                            .ReturnsAsync(new[] { new Language { LanguageId = 1, LanguageName = expectedLanguage, IsActive = true } });

                var result = await _controller.GetLanguages(null, null, CancellationToken.None);

                var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
                var languages = ok.Value.Should().BeAssignableTo<IEnumerable<Language>>().Subject;
                languages.Should().ContainSingle(l => l.LanguageName == expectedLanguage);

                await LogResult(nameof(GetLanguages_ShouldReturnOk), true, new { expectedLanguage });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetLanguages_ShouldReturnOk), false, new { expectedLanguage }, ex.Message);
                throw;
            }
        }

        // ---------------- CREATE ----------------
        [Theory]
        [InlineData("Spanish")]
        [InlineData("German")]
        public async Task AddLanguage_ShouldReturnCreated(string languageName)
        {
            try
            {
                _mockService.Setup(s => s.AddLanguageAsync(languageName, 1, CancellationToken.None))
                            .Returns(Task.CompletedTask);

                var result = await _controller.AddLanguage(languageName, CancellationToken.None);

                var created = result.Should().BeOfType<StatusCodeResult>().Subject;
                created.StatusCode.Should().Be(StatusCodes.Status201Created);

                await LogResult(nameof(AddLanguage_ShouldReturnCreated), true, new { languageName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(AddLanguage_ShouldReturnCreated), false, new { languageName }, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(1, "UpdatedEnglish")]
        [InlineData(2, "UpdatedFrench")]
        public async Task UpdateLanguage_ShouldReturnOk(short id, string newName)
        {
            try
            {
                _mockService.Setup(s => s.UpdateLanguageAsync(id, newName, 1, CancellationToken.None))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateLanguage(id, newName, CancellationToken.None);

                result.Should().BeOfType<OkResult>();

                await LogResult(nameof(UpdateLanguage_ShouldReturnOk), true, new { id, newName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateLanguage_ShouldReturnOk), false, new { id, newName }, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public async Task DeleteLanguage_ShouldReturnNoContent(short id)
        {
            try
            {
                _mockService.Setup(s => s.DeleteLanguageAsync(id, 1, CancellationToken.None))
                            .ReturnsAsync(true);

                var result = await _controller.DeleteLanguage(id, CancellationToken.None);

                result.Should().BeOfType<NoContentResult>();

                await LogResult(nameof(DeleteLanguage_ShouldReturnNoContent), true, new { id });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteLanguage_ShouldReturnNoContent), false, new { id }, ex.Message);
                throw;
            }
        }

        #endregion

        #region Team Tests

        // ---------------- GET ----------------
        [Theory]
        [InlineData("Alpha")]
        [InlineData("Beta")]
        public async Task GetTeams_ShouldReturnOk(string expectedTeam)
        {
            try
            {
                _mockService.Setup(s => s.GetTeamsAsync(null, null, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(new[] { new Team { TeamId = 1, TeamName = expectedTeam, IsActive = true } });

                var result = await _controller.GetTeams(null, null, CancellationToken.None);

                var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
                var teams = ok.Value.Should().BeAssignableTo<IEnumerable<Team>>().Subject;
                teams.Should().ContainSingle(t => t.TeamName == expectedTeam);

                await LogResult(nameof(GetTeams_ShouldReturnOk), true, new { expectedTeam });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetTeams_ShouldReturnOk), false, new { expectedTeam }, ex.Message);
                throw;
            }
        }

        // ---------------- CREATE ----------------
        [Theory]
        [InlineData("Gamma")]
        [InlineData("Delta")]
        public async Task AddTeam_ShouldReturnCreated(string teamName)
        {
            try
            {
                _mockService.Setup(s => s.AddTeamAsync(teamName, 1, It.IsAny<CancellationToken>()))
                            .Returns(Task.CompletedTask);

                var result = await _controller.AddTeam(teamName, CancellationToken.None);

                var created = result.Should().BeOfType<StatusCodeResult>().Subject;
                created.StatusCode.Should().Be(StatusCodes.Status201Created);

                await LogResult(nameof(AddTeam_ShouldReturnCreated), true, new { teamName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(AddTeam_ShouldReturnCreated), false, new { teamName }, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(1, "UpdatedAlpha")]
        [InlineData(2, "UpdatedBeta")]
        public async Task UpdateTeam_ShouldReturnOk(short id, string newName)
        {
            try
            {
                _mockService.Setup(s => s.UpdateTeamAsync(id, newName, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateTeam(id, newName, CancellationToken.None);

                result.Should().BeOfType<OkResult>();

                await LogResult(nameof(UpdateTeam_ShouldReturnOk), true, new { id, newName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateTeam_ShouldReturnOk), false, new { id, newName }, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public async Task DeleteTeam_ShouldReturnNoContent(short id)
        {
            try
            {
                _mockService.Setup(s => s.DeleteTeamAsync(id, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.DeleteTeam(id, CancellationToken.None);

                result.Should().BeOfType<NoContentResult>();

                await LogResult(nameof(DeleteTeam_ShouldReturnNoContent), true, new { id });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteTeam_ShouldReturnNoContent), false, new { id }, ex.Message);
                throw;
            }
        }

        #endregion

        #region Shift Tests

        // ---------------- GET ----------------
        [Theory]
        [InlineData(1, "Morning Shift")]
        [InlineData(2, "Night Shift")]
        public async Task GetShifts_ShouldReturnOk(short shiftId, string shiftName)
        {
            try
            {
                _mockService.Setup(s => s.GetShiftsAsync(shiftId, null, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(new[] { new ShiftDto { ShiftId = shiftId, ShiftName = shiftName } });

                var result = await _controller.GetShiftList(CancellationToken.None, shiftId);

                var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                var shifts = ok.Value.Should().BeAssignableTo<IEnumerable<ShiftDto>>().Subject;
                shifts.Should().ContainSingle(s => s.ShiftName == shiftName);

                await LogResult(nameof(GetShifts_ShouldReturnOk), true, new { shiftId, shiftName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetShifts_ShouldReturnOk), false, new { shiftId, shiftName }, ex.Message);
                throw;
            }
        }


        // ---------------- CREATE ----------------
        [Theory]
        [InlineData("Morning")]
        [InlineData("Evening")]
        public async Task CreateShift_ShouldReturnOk(string shiftName)
        {
            try
            {
                var dto = new ShiftInDto { ShiftName = shiftName };
                _mockService.Setup(s => s.CreateShiftAsync(dto, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.CreateShiftAsync(dto, CancellationToken.None);

                var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                ok.Value.Should().Be("Shift record created successfully.");

                await LogResult(nameof(CreateShift_ShouldReturnOk), true, new { shiftName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(CreateShift_ShouldReturnOk), false, new { shiftName }, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(1, "UpdatedMorning")]
        [InlineData(2, "UpdatedEvening")]
        public async Task UpdateShift_ShouldReturnOk(short shiftId, string updatedName)
        {
            try
            {
                var dto = new ShiftUpdateDto { ShiftId = shiftId, ShiftName = updatedName };
                _mockService.Setup(s => s.UpdateShiftAsync(dto, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateShiftAsync(dto, CancellationToken.None);

                result.Should().BeOfType<OkObjectResult>()
                      .Which.Value.Should().Be("Shift record updated successfully.");

                await LogResult(nameof(UpdateShift_ShouldReturnOk), true, new { shiftId, updatedName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateShift_ShouldReturnOk), false, new { shiftId, updatedName }, ex.Message);
                throw;
            }
        }


        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(1, "Reason A")]
        [InlineData(2, "Reason B")]
        public async Task DeleteShift_ShouldReturnOk(short shiftId, string reason)
        {
            try
            {
                _mockService.Setup(s => s.DeleteShiftAsync(shiftId, 1, reason, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.DeleteShift(shiftId, 1, reason, CancellationToken.None);

                result.Should().BeOfType<OkObjectResult>()
                      .Which.Value.Should().Be("Shift record deleted successfully.");

                await LogResult(nameof(DeleteShift_ShouldReturnOk), true, new { shiftId, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteShift_ShouldReturnOk), false, new { shiftId, reason }, ex.Message);
                throw;
            }
        }

        #endregion
        #region AchievementTypes
        // ---------------- GET ----------------
        [Theory]
        [InlineData("Best Performer")]
        [InlineData("Top Innovator")]
        public async Task GetAchievementTypes_ShouldReturnOk(string expectedType)
        {
            try
            {
                _mockService.Setup(s => s.GetAchievementTypesAsync(null, null, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(new[]
                            {
                        new AchievementType { AchievementTypeId = 1, TypeName = expectedType, IsActive = true }
                            });

                var result = await _controller.GetAchievementTypes(null, null, CancellationToken.None);

                var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
                var types = ok.Value.Should().BeAssignableTo<IEnumerable<AchievementType>>().Subject;
                types.Should().ContainSingle(t => t.TypeName == expectedType);

                await LogResult(nameof(GetAchievementTypes_ShouldReturnOk), true, new { expectedType });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetAchievementTypes_ShouldReturnOk), false, new { expectedType }, ex.Message);
                throw;
            }
        }

        // ---------------- CREATE ----------------
        [Theory]
        [InlineData("Employee of the Month")]
        [InlineData("Star Performer")]
        public async Task AddAchievementType_ShouldReturnCreated(string typeName)
        {
            try
            {
                _mockService.Setup(s => s.AddAchievementTypeAsync(typeName, 1, It.IsAny<CancellationToken>()))
                            .Returns(Task.CompletedTask);

                var result = await _controller.AddAchievementType(typeName, CancellationToken.None);

                var created = result.Should().BeOfType<StatusCodeResult>().Subject;
                created.StatusCode.Should().Be(StatusCodes.Status201Created);

                await LogResult(nameof(AddAchievementType_ShouldReturnCreated), true, new { typeName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(AddAchievementType_ShouldReturnCreated), false, new { typeName }, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Theory]
        [InlineData(1, "Updated Performer")]
        [InlineData(2, "Updated Innovator")]
        public async Task UpdateAchievementType_ShouldReturnOk(int id, string newName)
        {
            try
            {
                _mockService.Setup(s => s.UpdateAchievementTypeAsync(id, newName, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateAchievementType(id, newName, CancellationToken.None);

                result.Should().BeOfType<OkResult>();

                await LogResult(nameof(UpdateAchievementType_ShouldReturnOk), true, new { id, newName });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateAchievementType_ShouldReturnOk), false, new { id, newName }, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public async Task DeleteAchievementType_ShouldReturnNoContent(int id)
        {
            try
            {
                _mockService.Setup(s => s.DeleteAchievementTypeAsync(id, 1, It.IsAny<CancellationToken>()))
                            .ReturnsAsync(true);

                var result = await _controller.DeleteAchievementType(id, CancellationToken.None);

                result.Should().BeOfType<NoContentResult>();

                await LogResult(nameof(DeleteAchievementType_ShouldReturnNoContent), true, new { id });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteAchievementType_ShouldReturnNoContent), false, new { id }, ex.Message);
                throw;
            }
        }
        #endregion

    }
}

