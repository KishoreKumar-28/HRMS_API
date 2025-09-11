using FluentAssertions;
using HRMS_API.Controllers.AssignShiftController;
using HRMS_Application.Interfaces.AssignShift;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using Xunit;

namespace HRMS_UnitTests.API.AssignShift
{
    public class AssignShiftControllerTests
    {
        private readonly Mock<IAssignShiftService> _mockService;
        private readonly AssignShiftController _controller;

        public AssignShiftControllerTests()
        {
            _mockService = new Mock<IAssignShiftService>();

            // Mock HttpContext with a valid user id
            var httpContextAccessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
            httpContextAccessor.HttpContext.User = new ClaimsPrincipal(
                new ClaimsIdentity(new[] { new Claim("uid", "1") }, "mock"));

            var currentUser = new CurrentUserAccessor(httpContextAccessor);

            _controller = new AssignShiftController(_mockService.Object, currentUser);
        }

        // ---------------- CREATE ----------------
        [Fact]
        public async Task Add_ShouldReturn201_WhenValidRequest()
        {
            var dto = new AssignShiftDto
            {
                UserId = 1,
                ShiftId = 2,
                EffectiveFrom = DateTime.Today,
                EffectiveTo = DateTime.Today.AddDays(2)
            };

            _mockService.Setup(s => s.AddAssignShift(dto, 1, It.IsAny<CancellationToken>()))
                        .Returns(Task.CompletedTask);

            var result = await _controller.Add(dto);

            var created = result.Should().BeOfType<ObjectResult>().Subject;
            created.StatusCode.Should().Be(StatusCodes.Status201Created);
        }

        [Fact]
        public async Task Add_ShouldReturnBadRequest_WhenDtoIsNull()
        {
            var result = await _controller.Add(null);

            var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
            badRequest.Value.Should().Be("Request body is empty.");
        }

        // ---------------- UPDATE ----------------
        [Fact]
        public async Task Update_ShouldReturnOk_WhenValidRequest()
        {
            var dto = new UpdateAssignShiftDto
            {
                UserId = 1,
                ShiftId = 2,
                EffectiveFrom = DateTime.Today,
                EffectiveTo = DateTime.Today.AddDays(2)
            };

            _mockService.Setup(s => s.UpdateAssignShift(It.IsAny<UpdateAssignShiftDto>(), 1, It.IsAny<CancellationToken>()))
                        .Returns(Task.CompletedTask);

            var result = await _controller.Update(dto.UserId, (short)dto.ShiftId, dto.EffectiveFrom, dto.EffectiveTo);

            var ok = result.Should().BeOfType<OkObjectResult>().Subject;
            // Fix: Use Contains for message property
            ok.Value.ToString().Should().Contain("Shift(s) updated successfully.");
        }

        [Fact]
        public async Task Update_ShouldReturnBadRequest_WhenUserIdIsInvalid()
        {
            var result = await _controller.Update(0, 1, DateTime.Today, DateTime.Today);

            var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
            badRequest.Value.Should().Be("Query parameter 'userId' must be greater than 0.");
        }

        [Fact]
        public async Task Update_ShouldReturnBadRequest_WhenShiftIdIsInvalid()
        {
            var result = await _controller.Update(1, 0, DateTime.Today, DateTime.Today);

            var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
            badRequest.Value.Should().Be("Query parameter 'shiftId' must be greater than 0.");
        }

        [Fact]
        public async Task Update_ShouldReturnBadRequest_WhenEffectiveFromAfterEffectiveTo()
        {
            var result = await _controller.Update(1, 1, DateTime.Today.AddDays(2), DateTime.Today);

            var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
            badRequest.Value.Should().Be("'effectiveFrom' date cannot be later than 'effectiveTo' date.");
        }

        // ---------------- GET ----------------
        [Fact]
        public async Task Get_ShouldReturnOk_WithData()
        {
            _mockService.Setup(s => s.GetAssignShifts(null, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new List<AssignShiftDto>
                        {
                            new AssignShiftDto { AssignShiftId = 1, UserId = 1, ShiftId = 2 }
                        });

            var result = await _controller.Get(null);

            var ok = result.Should().BeOfType<OkObjectResult>().Subject;
            var response = ok.Value;

            // Fix: Use reflection to get property values from anonymous object
            var success = (bool)response.GetType().GetProperty("Success").GetValue(response, null);
            var message = (string)response.GetType().GetProperty("Message").GetValue(response, null);

            success.Should().BeTrue();
            message.Should().Be("Records retrieved successfully.");
        }

        [Fact]
        public async Task Get_ShouldReturnOk_WithNoData()
        {
            _mockService.Setup(s => s.GetAssignShifts(null, It.IsAny<CancellationToken>()))
                        .ReturnsAsync(new List<AssignShiftDto>());

            var result = await _controller.Get(null);

            var ok = result.Should().BeOfType<OkObjectResult>().Subject;
            var response = ok.Value;

            // Fix: Use reflection to get property values from anonymous object
            var success = (bool)response.GetType().GetProperty("Success").GetValue(response, null);
            var message = (string)response.GetType().GetProperty("Message").GetValue(response, null);

            success.Should().BeTrue();
            message.Should().Be("No records found.");
        }

        // ---------------- DELETE ----------------
        [Fact]
        public async Task Delete_ShouldReturnNoContent_WhenValidRequest()
        {
            _mockService.Setup(s => s.DeleteAssignShift(1, 1, It.IsAny<CancellationToken>()))
                        .Returns(Task.CompletedTask);

            var result = await _controller.Delete(1);

            result.Should().BeOfType<NoContentResult>();
        }

        [Fact]
        public async Task Delete_ShouldReturnBadRequest_WhenInvalidId()
        {
            var result = await _controller.Delete(0);

            var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
            badRequest.Value.Should().Be("Invalid AssignShiftId.");
        }
    }
}