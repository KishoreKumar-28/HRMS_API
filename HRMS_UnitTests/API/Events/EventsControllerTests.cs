using FluentAssertions;
using HRMS_API.Controllers;
using HRMS_Application.Interfaces.Event;
using HRMS_Application.Services.Events;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Event;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace HRMS_UnitTests.Controllers
{
    //public class EventsControllerTests
    //{
    //    private readonly Mock<IEventService> _mockEventService;
    //    private readonly Mock<CurrentUserAccessor> _mockUserAccessor;
    //    private readonly EventsController _controller;

    //    private static readonly string SolutionRoot =
    //        Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

    //    private static readonly string LogDirectory =
    //        Path.Combine(SolutionRoot, "TestLogs", "EventsController");

    //    private static readonly string LogFile =
    //        Path.Combine(LogDirectory, "EventsControllerTestResults.txt");

    //    public EventsControllerTests()
    //    {
    //        _mockEventService = new Mock<IEventService>();
    //        _mockUserAccessor = new Mock<CurrentUserAccessor>();
    //        _controller = new EventsController(_mockEventService.Object, _mockUserAccessor.Object);
    //    }

    //    private async Task LogResult(string testName, bool passed, object inputData, int httpStatusCode, string? errorMessage = null)
    //    {
    //        Directory.CreateDirectory(LogDirectory);

    //        var status = passed ? "PASS" : "FAIL";

    //        var logEntry = new System.Text.StringBuilder();
    //        logEntry.AppendLine("--------------------------------------------------");
    //        logEntry.AppendLine($"Test Method : {testName}");
    //        logEntry.AppendLine($"Status      : {status}");
    //        logEntry.AppendLine($"Http Code   : {httpStatusCode}");
    //        logEntry.AppendLine($"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
    //        logEntry.AppendLine($"Input Data  : {JsonSerializer.Serialize(inputData)}");

    //        if (!passed && !string.IsNullOrEmpty(errorMessage))
    //            logEntry.AppendLine($"Error       : {errorMessage}");

    //        logEntry.AppendLine("--------------------------------------------------");
    //        logEntry.AppendLine();

    //        await File.AppendAllTextAsync(LogFile, logEntry.ToString());
    //    }

    //    // ---------------- CREATE EVENT TESTS ----------------

    //    [Fact]
    //    public async Task CreateEvent_WithValidData_ShouldReturn201Created()
    //    {
    //        // Arrange
    //        var eventDto = new EventDto
    //        {
    //            CompanyId = Guid.Parse("6ab94c55-6713-4e09-bfa2-4440e9544c86"),
    //            BranchId = 1,
    //            Title = "Annual Company Meeting",
    //            Description = "Yearly meeting for all employees",
    //            EventType = "Corporate",
    //            Location = "Conference Hall A",
    //            Content = "Annual review and planning session",
    //            MediaUrl = "https://example.com/meeting.jpg",
    //            Latitude = 12.9716m,
    //            Longitude = 77.5946m,
    //            RadiusMeters = 100,
    //            StartTime = DateTime.UtcNow.AddDays(30),
    //            EndTime = DateTime.UtcNow.AddDays(30).AddHours(2),
    //            IsActive = true
    //        };

    //        int expectedEventId = 123;
    //        int userId = 456;

    //        _mockUserAccessor.Setup(u => u.UserIdInt()).Returns(userId);
    //        _mockEventService.Setup(s => s.CreateEvent(eventDto, userId, It.IsAny<CancellationToken>()))
    //                       .ReturnsAsync(expectedEventId);

    //        try
    //        {
    //            // Act
    //            var result = await _controller.CreateEvent(eventDto);

    //            // Assert
    //            var createdResult = result.Should().BeOfType<ObjectResult>().Subject;
    //            createdResult.StatusCode.Should().Be(StatusCodes.Status201Created);

    //            var responseValue = createdResult.Value as dynamic;
    //            responseValue.Should().NotBeNull();

    //            // Verify service was called with correct parameters
    //            _mockEventService.Verify(s => s.CreateEvent(eventDto, userId, It.IsAny<CancellationToken>()), Times.Once);
    //            _mockUserAccessor.Verify(u => u.UserIdInt(), Times.Once);

    //            await LogResult(nameof(CreateEvent_WithValidData_ShouldReturn201Created), true, eventDto, 201);
    //        }
    //        catch (Exception ex)
    //        {
    //            await LogResult(nameof(CreateEvent_WithValidData_ShouldReturn201Created), false, eventDto, 500, ex.Message);
    //            throw;
    //        }
    //    }

    //    [Fact]
    //    public async Task CreateEvent_WithNullDto_ShouldReturn400BadRequest()
    //    {
    //        // Arrange
    //        EventDto? nullDto = null;
    //        int userId = 456;

    //        _mockUserAccessor.Setup(u => u.UserIdInt()).Returns(userId);

    //        try
    //        {
    //            // Act
    //            var result = await _controller.CreateEvent(nullDto);

    //            // Assert
    //            var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
    //            badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    //            badRequestResult.Value.Should().Be("Invalid event data");

    //            // Verify service was not called
    //            _mockEventService.Verify(s => s.CreateEvent(It.IsAny<EventDto>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);

    //            await LogResult(nameof(CreateEvent_WithNullDto_ShouldReturn400BadRequest), true, new { dto = "null" }, 400);
    //        }
    //        catch (Exception ex)
    //        {
    //            await LogResult(nameof(CreateEvent_WithNullDto_ShouldReturn400BadRequest), false, new { dto = "null" }, 500, ex.Message);
    //            throw;
    //        }
    //    }

    //    [Fact]
    //    public async Task CreateEvent_WithInvalidUserId_ShouldReturn401Unauthorized()
    //    {
    //        // Arrange
    //        var eventDto = new EventDto
    //        {
    //            CompanyId = Guid.Parse("6ab94c55-6713-4e09-bfa2-4440e9544c86"),
    //            BranchId = 1,
    //            Title = "Test Event",
    //            Description = "Test Description",
    //            EventType = "Meeting",
    //            Location = "Test Location",
    //            Content = "Test content",
    //            StartTime = DateTime.UtcNow.AddDays(7),
    //            EndTime = DateTime.UtcNow.AddDays(7).AddHours(1)
    //        };

    //        int invalidUserId = 0; // or negative value

    //        _mockUserAccessor.Setup(u => u.UserIdInt()).Returns(invalidUserId);

    //        try
    //        {
    //            // Act
    //            var result = await _controller.CreateEvent(eventDto);

    //            // Assert
    //            var unauthorizedResult = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
    //            unauthorizedResult.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
    //            unauthorizedResult.Value.Should().Be("Invalid user information in token");

    //            // Verify service was not called
    //            _mockEventService.Verify(s => s.CreateEvent(It.IsAny<EventDto>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);

    //            await LogResult(nameof(CreateEvent_WithInvalidUserId_ShouldReturn401Unauthorized), true, eventDto, 401);
    //        }
    //        catch (Exception ex)
    //        {
    //            await LogResult(nameof(CreateEvent_WithInvalidUserId_ShouldReturn401Unauthorized), false, eventDto, 500, ex.Message);
    //            throw;
    //        }
    //    }

    //    [Fact]
    //    public async Task CreateEvent_ServiceThrowsException_ShouldPropagateException()
    //    {
    //        // Arrange
    //        var eventDto = new EventDto
    //        {
    //            CompanyId = Guid.Parse("6ab94c55-6713-4e09-bfa2-4440e9544c86"),
    //            BranchId = 1,
    //            Title = "Test Event",
    //            Description = "Test Description",
    //            EventType = "Training",
    //            Location = "Test Location",
    //            Content = "Test content",
    //            StartTime = DateTime.UtcNow.AddDays(7),
    //            EndTime = DateTime.UtcNow.AddDays(7).AddHours(2)
    //        };

    //        int userId = 456;
    //        var expectedException = new InvalidOperationException("Database connection failed");

    //        _mockUserAccessor.Setup(u => u.UserIdInt()).Returns(userId);
    //        _mockEventService.Setup(s => s.CreateEvent(eventDto, userId, It.IsAny<CancellationToken>()))
    //                       .ThrowsAsync(expectedException);

    //        try
    //        {
    //            // Act & Assert
    //            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.CreateEvent(eventDto));
    //            exception.Message.Should().Be("Database connection failed");

    //            // Verify service was called
    //            _mockEventService.Verify(s => s.CreateEvent(eventDto, userId, It.IsAny<CancellationToken>()), Times.Once);

    //            await LogResult(nameof(CreateEvent_ServiceThrowsException_ShouldPropagateException), true, eventDto, 500, expectedException.Message);
    //        }
    //        catch (Exception ex)
    //        {
    //            await LogResult(nameof(CreateEvent_ServiceThrowsException_ShouldPropagateException), false, eventDto, 500, ex.Message);
    //            throw;
    //        }
    //    }

    //    [Fact]
    //    public async Task CreateEvent_WithCancellationToken_ShouldPassTokenToService()
    //    {
    //        // Arrange
    //        var eventDto = new EventDto
    //        {
    //            CompanyId = Guid.Parse("6ab94c55-6713-4e09-bfa2-4440e9544c86"),
    //            BranchId = 2,
    //            Title = "Test Event with Token",
    //            Description = "Test Description",
    //            EventType = "Workshop",
    //            Location = "Test Location",
    //            Content = "Workshop content",
    //            MediaUrl = "https://example.com/workshop.png",
    //            Latitude = 0m,
    //            Longitude = 0m,
    //            RadiusMeters = 20,
    //            StartTime = DateTime.UtcNow.AddDays(7),
    //            EndTime = DateTime.UtcNow.AddDays(7).AddHours(3)
    //        };

    //        int expectedEventId = 789;
    //        int userId = 456;
    //        var cancellationToken = new CancellationToken();

    //        _mockUserAccessor.Setup(u => u.UserIdInt()).Returns(userId);
    //        _mockEventService.Setup(s => s.CreateEvent(eventDto, userId, cancellationToken))
    //                       .ReturnsAsync(expectedEventId);

    //        try
    //        {
    //            // Act
    //            var result = await _controller.CreateEvent(eventDto, cancellationToken);

    //            // Assert
    //            var createdResult = result.Should().BeOfType<ObjectResult>().Subject;
    //            createdResult.StatusCode.Should().Be(StatusCodes.Status201Created);

    //            // Verify service was called with the specific cancellation token
    //            _mockEventService.Verify(s => s.CreateEvent(eventDto, userId, cancellationToken), Times.Once);

    //            await LogResult(nameof(CreateEvent_WithCancellationToken_ShouldPassTokenToService), true, eventDto, 201);
    //        }
    //        catch (Exception ex)
    //        {
    //            await LogResult(nameof(CreateEvent_WithCancellationToken_ShouldPassTokenToService), false, eventDto, 500, ex.Message);
    //            throw;
    //        }
    //    }

    //    [Theory]
    //    [InlineData(-1)]
    //    [InlineData(-100)]
    //    [InlineData(0)]
    //    public async Task CreateEvent_WithInvalidUserIds_ShouldReturn401Unauthorized(int invalidUserId)
    //    {
    //        // Arrange
    //        var eventDto = new EventDto
    //        {
    //            CompanyId = Guid.Parse("6ab94c55-6713-4e09-bfa2-4440e9544c86"),
    //            BranchId = 3,
    //            Title = "Invalid User Test Event",
    //            Description = "Test Description for invalid user",
    //            EventType = "Conference",
    //            Location = "Test Location",
    //            Content = "Conference content",
    //            StartTime = DateTime.UtcNow.AddDays(7),
    //            EndTime = DateTime.UtcNow.AddDays(7).AddHours(4)
    //        };

    //        _mockUserAccessor.Setup(u => u.UserIdInt()).Returns(invalidUserId);

    //        try
    //        {
    //            // Act
    //            var result = await _controller.CreateEvent(eventDto);

    //            // Assert
    //            var unauthorizedResult = result.Should().BeOfType<UnauthorizedObjectResult>().Subject;
    //            unauthorizedResult.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
    //            unauthorizedResult.Value.Should().Be("Invalid user information in token");

    //            // Verify service was not called
    //            _mockEventService.Verify(s => s.CreateEvent(It.IsAny<EventDto>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);

    //            await LogResult($"{nameof(CreateEvent_WithInvalidUserIds_ShouldReturn401Unauthorized)}_{invalidUserId}", true, eventDto, 401);
    //        }
    //        catch (Exception ex)
    //        {
    //            await LogResult($"{nameof(CreateEvent_WithInvalidUserIds_ShouldReturn401Unauthorized)}_{invalidUserId}", false, eventDto, 500, ex.Message);
    //            throw;
    //        }
    //    }
    //}

    //public class EventTypeServiceTests
    //{
    //    private readonly Mock<IEventTypeRepo> _repoMock;
    //    private readonly HRMSDbContext _dbContext;
    //    private readonly EventTypeService _service;

    //    public EventTypeServiceTests()
    //    {
    //        _repoMock = new Mock<IEventTypeRepo>();

    //        var options = new DbContextOptionsBuilder<HRMSDbContext>()
    //            .UseInMemoryDatabase(Guid.NewGuid().ToString())
    //            .Options;
    //        _dbContext = new HRMSDbContext(options);

    //        var auditRepoMock = new Mock<IEventAuditLogRepo>();
    //        auditRepoMock.Setup(r => r.AddAsync(It.IsAny<EventAuditLog>(), default))
    //            .Callback<EventAuditLog, System.Threading.CancellationToken>((log, ct) =>
    //            {
    //                _dbContext.EventAuditLogs.Add(log);
    //                _dbContext.SaveChanges();
    //            })
    //            .ReturnsAsync(1L);

    //        _service = new EventTypeService(_repoMock.Object, auditRepoMock.Object);
    //    }

    //    [Fact]
    //    public async Task CreateEventType_ShouldStoreEntityAndAuditLog()
    //    {
    //        var dto = new EventTypeDto { CompanyId = Guid.NewGuid(), EventName = "Conference" };

    //        // With this line:
    //        _repoMock.Setup(r => r.AddAsync(It.IsAny<EventType>(), default)).Returns(Task.FromResult<short>(10));
    //        var result = await _service.CreateEventType(dto, 4);

    //        result.Should().Be(10);
    //        _dbContext.EventAuditLogs.First().Action.Should().Be("CREATE");
    //    }

    //    [Fact]
    //    public async Task UpdateEventType_ShouldUpdateEntityAndAuditLog()
    //    {
    //        var existing = new EventType { EventTypeId = 1, CompanyId = Guid.NewGuid(), EventName = "Old" };
    //        var dto = new EventTypeDto { EventName = "Updated", CompanyId = existing.CompanyId, IsActive = true };

    //        _repoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(existing);
    //        _repoMock.Setup(r => r.UpdateAsync(existing, default)).Returns(Task.CompletedTask);

    //        await _service.UpdateEventType(1, dto, 4);

    //        existing.EventName.Should().Be("Updated");
    //        _dbContext.EventAuditLogs.First().Action.Should().Be("UPDATE");
    //    }

    //    [Fact]
    //    public async Task DeleteEventType_ShouldDeleteEntityAndAuditLog()
    //    {
    //        var existing = new EventType { EventTypeId = 1, CompanyId = Guid.NewGuid(), EventName = "Old" };

    //        _repoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(existing);
    //        _repoMock.Setup(r => r.DeleteAsync(existing, default)).Returns(Task.CompletedTask);

    //        await _service.DeleteEventType(1, 4);

    //        _dbContext.EventAuditLogs.First().Action.Should().Be("DELETE");
    //    }

    //    [Fact]
    //    public async Task GetEventTypeById_ShouldReturnDto()
    //    {
    //        var existing = new EventType { EventTypeId = 1, CompanyId = Guid.NewGuid(), EventName = "Workshop" };
    //        _repoMock.Setup(r => r.GetByIdAsync(1, default)).ReturnsAsync(existing);

    //        var dto = await _service.GetEventTypeById(1);

    //        dto!.EventName.Should().Be("Workshop");
    //    }

    //    [Fact]
    //    public async Task GetAllEventTypes_ShouldReturnList()
    //    {
    //        var companyId = Guid.NewGuid();
    //        var list = new[] { new EventType { EventTypeId = 1, CompanyId = companyId, EventName = "Test" } };
    //        _repoMock.Setup(r => r.GetAllAsync(companyId, default)).ReturnsAsync(list);

    //        var result = await _service.GetAllEventTypes(companyId);

    //        result.Should().ContainSingle();
    //    }
    //}
}