using FluentAssertions;
using HRMS_API.Controllers.Masters;
using HRMS_Application.Interfaces.Masters;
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
                _mockService.Setup(s => s.GetRolesAsync(null, null))
                            .ReturnsAsync(new[] { new Role { RoleId = 1, RoleName = expectedRole } });

                var result = await _controller.GetRoles(null, null);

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
                _mockService.Setup(s => s.AddRoleAsync(roleName, 1))
                            .Returns(Task.CompletedTask);

                var result = await _controller.AddRole(roleName);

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
                _mockService.Setup(s => s.UpdateRoleAsync(id, newName, 1))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateRole(id, newName);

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
                _mockService.Setup(s => s.DeleteRoleAsync(id, 1))
                            .ReturnsAsync(true);

                var result = await _controller.DeleteRole(id);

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
                _mockService.Setup(s => s.GetCountriesAsync(null, null))
                            .ReturnsAsync(new[] { new Country { CountryId = 1, CountryName = expectedCountry, IsActive = true } });

                var result = await _controller.GetCountries(null, null);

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
                _mockService.Setup(s => s.AddCountryAsync(countryName, 1))
                            .Returns(Task.CompletedTask);

                var result = await _controller.AddCountry(countryName);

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
                _mockService.Setup(s => s.UpdateCountryAsync(id, newName, 1))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateCountry(id, newName);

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
                _mockService.Setup(s => s.DeleteCountryAsync(id, 1))
                            .ReturnsAsync(true);

                var result = await _controller.DeleteCountry(id);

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
                _mockService.Setup(s => s.GetStatesAsync(null, null))
                            .ReturnsAsync(new[] { new State { StateId = 1, StateName = expectedState, IsActive = true } });

                var result = await _controller.GetStates(null, null);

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
                _mockService.Setup(s => s.AddStateAsync(stateName, 1))
                            .Returns(Task.CompletedTask);

                var result = await _controller.AddState(stateName);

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
                _mockService.Setup(s => s.UpdateStateAsync(id, newName, 1))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateState(id, newName);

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
                _mockService.Setup(s => s.DeleteStateAsync(id, 1))
                            .ReturnsAsync(true);

                var result = await _controller.DeleteState(id);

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
                _mockService.Setup(s => s.GetCitiesAsync(null, null))
                            .ReturnsAsync(new[] { new City { CityId = 1, CityName = expectedCity, IsActive = true } });

                var result = await _controller.GetCities(null, null);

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
                _mockService.Setup(s => s.AddCityAsync(cityName, 1))
                            .Returns(Task.CompletedTask);

                var result = await _controller.AddCity(cityName);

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
                _mockService.Setup(s => s.UpdateCityAsync(id, newName, 1))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateCity(id, newName);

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
                _mockService.Setup(s => s.DeleteCityAsync(id, 1))
                            .ReturnsAsync(true);

                var result = await _controller.DeleteCity(id);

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
                _mockService.Setup(s => s.GetDepartmentsAsync(null, null))
                            .ReturnsAsync(new[] { new Department { DepartmentId = 1, DepartmentName = expectedDepartment, IsActive = true } });

                var result = await _controller.GetDepartments(null, null);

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
                _mockService.Setup(s => s.AddDepartmentAsync(departmentName, 1))
                            .Returns(Task.CompletedTask);

                var result = await _controller.AddDepartment(departmentName);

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
                _mockService.Setup(s => s.UpdateDepartmentAsync(id, newName, 1))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateDepartment(id, newName);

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
                _mockService.Setup(s => s.DeleteDepartmentAsync(id, 1))
                            .ReturnsAsync(true);

                var result = await _controller.DeleteDepartment(id);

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
                _mockService.Setup(s => s.GetDesignationsAsync(null, null))
                            .ReturnsAsync(new[] { new Designation { DesignationId = 1, DesignationName = expectedDesignation, IsActive = true } });

                var result = await _controller.GetDesignations(null, null);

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
                _mockService.Setup(s => s.AddDesignationAsync(designationName, 1))
                            .Returns(Task.CompletedTask);

                var result = await _controller.AddDesignation(designationName);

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
                _mockService.Setup(s => s.UpdateDesignationAsync(id, newName, 1))
                            .ReturnsAsync(true);

                var result = await _controller.UpdateDesignation(id, newName);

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
                _mockService.Setup(s => s.DeleteDesignationAsync(id, 1))
                            .ReturnsAsync(true);

                var result = await _controller.DeleteDesignation(id);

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


    }
}
