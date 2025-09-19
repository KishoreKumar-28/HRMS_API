using FluentAssertions;
using HRMS_Application.Services.Events;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Event;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace HRMS_UnitTests.Application.Events
{
    public class EventFeedbackServiceTests
    {
        private readonly Mock<IFeedbackRepo> _feedbackRepoMock;
        private readonly Mock<IUserManagement> _userRepoMock;
        private readonly HRMSDbContext _dbContext;
        private readonly EventFeedbackService _service;

        private readonly Guid _companyId = Guid.Parse("6ab94c55-6713-4e09-bfa2-4440e9544c86");

        public EventFeedbackServiceTests()
        {
            _feedbackRepoMock = new Mock<IFeedbackRepo>();
            _userRepoMock = new Mock<IUserManagement>();

            var options = new DbContextOptionsBuilder<HRMSDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _dbContext = new HRMSDbContext(options);

            var auditRepoMock = new Mock<IEventAuditLogRepo>();
            auditRepoMock.Setup(r => r.AddAsync(It.IsAny<EventAuditLog>(), default))
                .Callback<EventAuditLog, System.Threading.CancellationToken>((log, ct) =>
                {
                    _dbContext.EventAuditLogs.Add(log);
                    _dbContext.SaveChanges();
                })
                .ReturnsAsync(1L);

            _service = new EventFeedbackService(
                _feedbackRepoMock.Object,
                _userRepoMock.Object,
                auditRepoMock.Object
            );
        }

        [Fact]
        public async Task CreateFeedback_ShouldReturnFeedbackId_AndStoreAuditLog()
        {
            var userId = 4;
            var dto = new FeedbackDto
            {
                EventId = 1,
                Comments = "test"
            };

            _userRepoMock.Setup(r => r.GetByIdAsync(userId, default))
                         .ReturnsAsync(new User { UserId = userId, CompanyId = _companyId, BranchId = 1 });

            _feedbackRepoMock.Setup(r => r.AddAsync(It.IsAny<EventFeedback>(), default))
                             .Callback<EventFeedback, System.Threading.CancellationToken>((f, ct) => f.FeedbackId = 100)
                             .ReturnsAsync(100);

            var result = await _service.CreateFeedback(dto, userId);

            result.Should().Be(100);
            var auditLog = _dbContext.EventAuditLogs.FirstOrDefault();
            auditLog.Should().NotBeNull();
            auditLog!.Action.Should().Be("CREATE");
            auditLog.EntityType.Should().Be("EventFeedback");
            auditLog.UserId.Should().Be(userId);
        }

        [Fact]
        public async Task UpdateFeedback_ShouldUpdateAndStoreAuditLog()
        {
            var feedbackId = 1;
            var dto = new FeedbackDto { Comments = "Updated test" };
            var existing = new EventFeedback
            {
                FeedbackId = feedbackId,
                EventId = 1,
                UserId = 4,
                CompanyId = _companyId,
                BranchId = 1,
                Comments = "Old test",
                IsActive = true
            };

            _feedbackRepoMock.Setup(r => r.GetByIdAsync(feedbackId, default))
                             .ReturnsAsync(existing);

            _feedbackRepoMock.Setup(r => r.UpdateAsync(It.IsAny<EventFeedback>(), default))
                             .Returns(Task.FromResult(1));

            var userId = 4;
            await _service.UpdateFeedback(feedbackId, dto, userId);

            existing.Comments.Should().Be("Updated test");
            var auditLog = _dbContext.EventAuditLogs.FirstOrDefault();
            auditLog.Should().NotBeNull();
            auditLog!.Action.Should().Be("UPDATE");
            auditLog.UserId.Should().Be(userId);
        }

        [Fact]
        public async Task DeleteFeedback_ShouldMarkInactive_AndStoreAuditLog()
        {
            var feedbackId = 100;
            var existing = new EventFeedback
            {
                FeedbackId = feedbackId,
                EventId = 1,
                UserId = 4,
                CompanyId = _companyId,
                BranchId = 1,
                IsActive = true
            };

            _feedbackRepoMock.Setup(r => r.GetByIdAsync(feedbackId, default))
                             .ReturnsAsync(existing);

            _feedbackRepoMock.Setup(r => r.UpdateAsync(It.IsAny<EventFeedback>(), default))
                             .Returns(Task.FromResult(1));
            var userId = 4;
            await _service.DeleteFeedback(feedbackId, userId);

            existing.IsActive.Should().BeFalse();
            var auditLog = _dbContext.EventAuditLogs.FirstOrDefault();
            auditLog.Should().NotBeNull();
            auditLog!.Action.Should().Be("DELETE");
            auditLog.UserId.Should().Be(userId);
        }

        [Fact]
        public async Task GetFeedbackById_ShouldReturnFeedbackDto()
        {
            var feedbackId = 100;
            var existing = new EventFeedback
            {
                FeedbackId = feedbackId,
                EventId = 1,
                UserId = 4,
                CompanyId = _companyId,
                BranchId = 1,
                Comments = "test",
                CreatedAt = DateTime.UtcNow
            };

            _feedbackRepoMock.Setup(r => r.GetByIdAsync(feedbackId, default))
                             .ReturnsAsync(existing);

            var result = await _service.GetFeedbackById(feedbackId);

            result.Should().NotBeNull();
            result!.FeedbackId.Should().Be(feedbackId);
            result.Comments.Should().Be("test");
        }

        [Fact]
        public async Task GetFeedbacksByEventShouldReturnListOfDtos()
        {
            var eventId = 1;
            var list = new[]
            {
                new EventFeedback { FeedbackId = 1, EventId = eventId, UserId = 4, Comments = "test" },
                new EventFeedback { FeedbackId = 2, EventId = eventId, UserId = 6, Comments = "good" }
            };

            _feedbackRepoMock.Setup(r => r.GetByEventIdAsync(eventId, default))
                             .ReturnsAsync(list);

            var result = await _service.GetFeedbacksByEvent(eventId);

            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetFeedbacksByUserShouldReturnListOfDtos()
        {
            var userId = 4;
            var list = new[]
            {
                new EventFeedback { FeedbackId = 3, EventId = 1, UserId = userId, Comments = "test" }
            };

            _feedbackRepoMock.Setup(r => r.GetByUserIdAsync(userId, default))
                             .ReturnsAsync(list);

            var result = await _service.GetFeedbacksByUser(userId);

            result.Should().ContainSingle();
            result.First().Comments.Should().Be("test");
        }
    }
   
}