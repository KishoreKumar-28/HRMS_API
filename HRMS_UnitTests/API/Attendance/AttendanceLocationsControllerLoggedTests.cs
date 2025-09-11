using FluentAssertions;
using HRMS_API.Controllers.Attendance;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;

namespace HRMS_UnitTests.API.Attendance
{
    public class AttendanceLocationsControllerLoggedTests
    {
        private readonly Mock<IAttendanceLocationService> _mockService;
        private readonly AttendanceLocationsController _controller;
        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "AttendanceLocation");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "AttendanceLocationEndpointTestResults.txt");

        public AttendanceLocationsControllerLoggedTests()
        {
            _mockService = new Mock<IAttendanceLocationService>();

            var httpContextAccessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
            httpContextAccessor.HttpContext.User = new ClaimsPrincipal(
                new ClaimsIdentity(new[] { new Claim("uid", "10") }, "mock"));

            var currentUser = new CurrentUserAccessor(httpContextAccessor);
            _controller = new AttendanceLocationsController(_mockService.Object, currentUser);
        }

        private async Task LogResult(
            string testName,
            bool passed,
            object inputData,
            string? errorMessage = null)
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

        // ---------------- GET/LIST ----------------
        [Theory]
        [InlineData(1, "LocationA")]
        [InlineData(null, "LocationB")]
        public async Task GetOrList_ShouldReturnOk(int? id, string expectedName)
        {
            try
            {
                if (id.HasValue && id.Value > 0)
                {
                    var dto = new LocationOutDto(id.Value, expectedName, 12.34m, 56.78m, 100, true, true);
                    _mockService.Setup(s => s.GetAsync(id.Value, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(dto);

                    var result = await _controller.GetOrList(id, null, null, CancellationToken.None);

                    var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                    var value = ok.Value.Should().BeAssignableTo<LocationOutDto>().Subject;
                    value.LocationName.Should().Be(expectedName);

                    await LogResult(nameof(GetOrList_ShouldReturnOk), true, new { id, expectedName });
                }
                else
                {
                    var list = new List<LocationOutDto>
                    {
                        new LocationOutDto(2, expectedName, 12.34m, 56.78m, 100, true, true)
                    };
                    _mockService.Setup(s => s.ListAsync(null, null, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(list);

                    var result = await _controller.GetOrList(null, null, null, CancellationToken.None);

                    var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                    var value = ok.Value.Should().BeAssignableTo<IReadOnlyList<LocationOutDto>>().Subject;
                    value.Should().ContainSingle(x => x.LocationName == expectedName);

                    await LogResult(nameof(GetOrList_ShouldReturnOk), true, new { id, expectedName });
                }
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetOrList_ShouldReturnOk), false, new { id, expectedName }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task GetOrList_ShouldReturnNotFound_WhenIdNotExists()
        {
            int id = 999;
            try
            {
                _mockService.Setup(s => s.GetAsync(id, It.IsAny<CancellationToken>()))
                    .ReturnsAsync((LocationOutDto?)null);

                var result = await _controller.GetOrList(id, null, null, CancellationToken.None);

                result.Should().BeOfType<NotFoundResult>();

                await LogResult(nameof(GetOrList_ShouldReturnNotFound_WhenIdNotExists), true, new { id });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetOrList_ShouldReturnNotFound_WhenIdNotExists), false, new { id }, ex.Message);
                throw;
            }
        }

        // ---------------- CREATE ----------------
        [Fact]
        public async Task Create_ShouldReturnOk()
        {
            var dto = new LocationCreateDto("HQ", 12.34m, 56.78m, 100, true, true);
            var outDto = new LocationOutDto(1, "HQ", 12.34m, 56.78m, 100, true, true);

            try
            {
                _mockService.Setup(s => s.CreateAsync(dto, 10, It.IsAny<string>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(outDto);

                var result = await _controller.Create(dto, CancellationToken.None);

                var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                var value = ok.Value.Should().BeAssignableTo<LocationOutDto>().Subject;
                value.LocationName.Should().Be("HQ");

                await LogResult(nameof(Create_ShouldReturnOk), true, new { dto });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Create_ShouldReturnOk), false, new { dto }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Create_ShouldThrow_WhenDtoIsNull()
        {
            try
            {
                Func<Task> act = async () => await _controller.Create(null!, CancellationToken.None);

                await act.Should().ThrowAsync<ArgumentNullException>();

                await LogResult(nameof(Create_ShouldThrow_WhenDtoIsNull), true, new { dto = (object?)null });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Create_ShouldThrow_WhenDtoIsNull), false, new { dto = (object?)null }, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Fact]
        public async Task Update_ShouldReturnOk()
        {
            int id = 1;
            var dto = new LocationUpdateDto("Updated", 11.11m, 22.22m, 200, false, false);
            var outDto = new LocationOutDto(id, "Updated", 11.11m, 22.22m, 200, false, false);
            string reason = "Update location";

            try
            {
                _mockService.Setup(s => s.UpdateAsync(id, dto, 10, reason, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(outDto);

                var result = await _controller.Update(id, dto, reason, CancellationToken.None);

                var ok = result.Should().BeOfType<OkObjectResult>().Subject;
                var value = ok.Value.Should().BeAssignableTo<LocationOutDto>().Subject;
                value.LocationName.Should().Be("Updated");

                await LogResult(nameof(Update_ShouldReturnOk), true, new { id, dto, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Update_ShouldReturnOk), false, new { id, dto, reason }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Update_ShouldReturnBadRequest_WhenIdInvalid()
        {
            int id = 0;
            var dto = new LocationUpdateDto("Name", 1, 1, 1, false, true);
            string reason = "reason";
            try
            {
                var result = await _controller.Update(id, dto, reason, CancellationToken.None);

                var bad = result.Should().BeOfType<BadRequestObjectResult>().Subject;
                bad.Value.Should().Be("id must be greater than zero.");

                await LogResult(nameof(Update_ShouldReturnBadRequest_WhenIdInvalid), true, new { id, dto, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Update_ShouldReturnBadRequest_WhenIdInvalid), false, new { id, dto, reason }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Update_ShouldThrow_WhenReasonMissing()
        {
            int id = 1;
            var dto = new LocationUpdateDto("Name", 1, 1, 1, false, true);
            string? reason = null;
            try
            {
                Func<Task> act = async () => await _controller.Update(id, dto, reason, CancellationToken.None);

                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("*X-Reason header is required*");

                await LogResult(nameof(Update_ShouldThrow_WhenReasonMissing), true, new { id, dto, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Update_ShouldThrow_WhenReasonMissing), false, new { id, dto, reason }, ex.Message);
                throw;
            }
        }

        // ---------------- ACTIVATE ----------------
        [Fact]
        public async Task Activate_ShouldReturnNoContent()
        {
            int id = 1;
            bool active = true;
            string reason = "activate";
            try
            {
                _mockService.Setup(s => s.ActivateAsync(id, active, 10, reason, It.IsAny<CancellationToken>()))
                    .Returns(Task.CompletedTask);

                var result = await _controller.Activate(id, active, reason, CancellationToken.None);

                result.Should().BeOfType<NoContentResult>();

                await LogResult(nameof(Activate_ShouldReturnNoContent), true, new { id, active, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Activate_ShouldReturnNoContent), false, new { id, active, reason }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Activate_ShouldReturnBadRequest_WhenIdInvalid()
        {
            int id = 0;
            bool active = true;
            string reason = "activate";
            try
            {
                var result = await _controller.Activate(id, active, reason, CancellationToken.None);

                var bad = result.Should().BeOfType<BadRequestObjectResult>().Subject;
                bad.Value.Should().Be("id must be greater than zero.");

                await LogResult(nameof(Activate_ShouldReturnBadRequest_WhenIdInvalid), true, new { id, active, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Activate_ShouldReturnBadRequest_WhenIdInvalid), false, new { id, active, reason }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Activate_ShouldThrow_WhenReasonMissing()
        {
            int id = 1;
            bool active = true;
            string? reason = null;
            try
            {
                Func<Task> act = async () => await _controller.Activate(id, active, reason, CancellationToken.None);

                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("*X-Reason header is required*");

                await LogResult(nameof(Activate_ShouldThrow_WhenReasonMissing), true, new { id, active, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Activate_ShouldThrow_WhenReasonMissing), false, new { id, active, reason }, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Fact]
        public async Task Delete_ShouldReturnNoContent()
        {
            int id = 1;
            string reason = "delete";
            try
            {
                _mockService.Setup(s => s.DeleteAsync(id, 10, reason, It.IsAny<CancellationToken>()))
                    .Returns(Task.CompletedTask);

                var result = await _controller.Delete(id, reason, CancellationToken.None);

                result.Should().BeOfType<NoContentResult>();

                await LogResult(nameof(Delete_ShouldReturnNoContent), true, new { id, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Delete_ShouldReturnNoContent), false, new { id, reason }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Delete_ShouldReturnBadRequest_WhenIdInvalid()
        {
            int id = 0;
            string reason = "delete";
            try
            {
                var result = await _controller.Delete(id, reason, CancellationToken.None);

                var bad = result.Should().BeOfType<BadRequestObjectResult>().Subject;
                bad.Value.Should().Be("id must be greater than zero.");

                await LogResult(nameof(Delete_ShouldReturnBadRequest_WhenIdInvalid), true, new { id, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Delete_ShouldReturnBadRequest_WhenIdInvalid), false, new { id, reason }, ex.Message);
                throw;
            }
        }

        [Fact]
        public async Task Delete_ShouldThrow_WhenReasonMissing()
        {
            int id = 1;
            string? reason = null;
            try
            {
                Func<Task> act = async () => await _controller.Delete(id, reason, CancellationToken.None);

                await act.Should().ThrowAsync<ArgumentException>()
                    .WithMessage("*X-Reason header is required*");

                await LogResult(nameof(Delete_ShouldThrow_WhenReasonMissing), true, new { id, reason });
            }
            catch (Exception ex)
            {
                await LogResult(nameof(Delete_ShouldThrow_WhenReasonMissing), false, new { id, reason }, ex.Message);
                throw;
            }
        }
    }
}
