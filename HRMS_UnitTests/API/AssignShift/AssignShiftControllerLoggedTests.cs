//using FluentAssertions;
//using HRMS_Application.Services.AssignShiftUser;
//using HRMS_Domain.Context;
//using HRMS_Domain.Models.DTOs.AssignShift;
//using HRMS_Domain.Models.Entity;
//using HRMS_Infrastructure.Interfaces.AssignShiftUser;
//using Microsoft.EntityFrameworkCore;
//using Moq;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Text.Json;
//using System.Threading;
//using System.Threading.Tasks;
//using Xunit;

//namespace HRMS_UnitTests.Application.AssignShiftUser
//{
//    public class AssignShiftServiceTests
//    {
//        private readonly Mock<IAssignShiftRepo> _mockRepo;
//        private readonly HRMSDbContext _dbContext;
//        private readonly AssignShiftService _service;

//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "AssignShiftService");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "AssignShiftServiceTestResults.txt");

//        public AssignShiftServiceTests()
//        {
//            _mockRepo = new Mock<IAssignShiftRepo>();

//            var options = new DbContextOptionsBuilder<HRMSDbContext>()
//                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // in-memory DB for audit logs
//                .Options;

//            _dbContext = new HRMSDbContext(options);
//            _service = new AssignShiftService(_mockRepo.Object, _dbContext);
//        }

//        private async Task LogResult(string testName, bool passed, object inputData, int httpStatusCode, string? errorMessage = null)
//        {
//            Directory.CreateDirectory(LogDirectory);

//            var status = passed ? "PASS" : "FAIL";

//            var logEntry = new System.Text.StringBuilder();
//            logEntry.AppendLine("--------------------------------------------------");
//            logEntry.AppendLine($"Test Method : {testName}");
//            logEntry.AppendLine($"Status      : {status}");
//            logEntry.AppendLine($"Http Code   : {httpStatusCode}");
//            logEntry.AppendLine($"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
//            logEntry.AppendLine($"Input Data  : {JsonSerializer.Serialize(inputData)}");

//            if (!passed && !string.IsNullOrEmpty(errorMessage))
//                logEntry.AppendLine($"Error       : {errorMessage}");

//            logEntry.AppendLine("--------------------------------------------------");
//            logEntry.AppendLine();

//            await File.AppendAllTextAsync(LogFile, logEntry.ToString());
//        }

//        // ---------------- CREATE ----------------
//        [Fact]
//        public async Task AddAssignShift_ShouldCreateAuditLogs()
//        {
//            // Arrange
//            var dto = new AssignShiftDto
//            {
//                UserId = 4,
//                ShiftId = 2,
//                //ShiftDate = DateTime.UtcNow.Date
//            };
//            int userId = 6;

//            _mockRepo.Setup(r => r.AddAssignShift(It.IsAny<HRMS_Domain.Models.Entity.AssignShift>(), It.IsAny<CancellationToken>()))
//                     .Returns(Task.CompletedTask);

//            _mockRepo.Setup(r => r.UpdateAssignShift(It.IsAny<HRMS_Domain.Models.Entity.AssignShift>(), It.IsAny<CancellationToken>()))
//                     .Returns(Task.CompletedTask);

//            // Act
//            await _service.AddAssignShift(dto, userId);

//            // Flush context
//            await _dbContext.SaveChangesAsync();

//            // Assert
//            var logs = await _dbContext.AuditLogs.ToListAsync();

//            logs.Should().NotBeEmpty("audit log should be written when shifts are assigned");
//            logs.Should().OnlyContain(l => l.TableName == "AssignShift");
//            logs.Should().OnlyContain(l => l.AuditInfo == "New Shift Assigned");

//            //logs.Count.Should().Be((dto.ShiftDate - dto.ShiftDate).Days + 1);

//            // Extra: verify repo methods called
//            _mockRepo.Verify(r => r.AddAssignShift(It.IsAny<HRMS_Domain.Models.Entity.AssignShift>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
//            _mockRepo.Verify(r => r.UpdateAssignShift(It.IsAny<HRMS_Domain.Models.Entity.AssignShift>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
//        }


//        // ---------------- UPDATE ----------------
//        [Fact]
//        public async Task UpdateAssignShift_ShouldWriteAuditLog()
//        {
//            var baseDate = DateTime.UtcNow.Date;

//            var existingShifts = new List<HRMS_Domain.Models.Entity.AssignShift>
//            {
//                new  HRMS_Domain.Models.Entity.AssignShift
//                {
//                    AssignShiftId = 1,
//                    UserId = 10,
//                    ShiftId = 100,
//                    IsActive = true,
//                    CreatedBy = 1,
//                    CreatedAt = DateTime.UtcNow
//                }
//            };

//            _mockRepo.Setup(r => r.GetAssignShifts(It.IsAny<CancellationToken>()))
//                     .ReturnsAsync(existingShifts);

//            _mockRepo.Setup(r => r.UpdateAssignShift(It.IsAny<HRMS_Domain.Models.Entity.AssignShift>(), It.IsAny<CancellationToken>()))
//                     .Returns(Task.CompletedTask);

//            var dto = new UpdateAssignShiftDto
//            {
//                UserId = 10,
//                ShiftId = 200,
//                ShiftDate = baseDate 
//            };

//            try
//            {
//                await _service.UpdateAssignShift(dto, 99);

//                var logs = _dbContext.AuditLogs.ToList();
//                logs.Should().ContainSingle();

//                await LogResult(nameof(UpdateAssignShift_ShouldWriteAuditLog), true, dto, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateAssignShift_ShouldWriteAuditLog), false, dto, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- GET ----------------
//        [Fact]
//        public async Task GetAssignShifts_ShouldFilterById()
//        {
//            var shifts = new List<  HRMS_Domain.Models.Entity.AssignShift>
//            {
//                new HRMS_Domain.Models.Entity.AssignShift { AssignShiftId = 1, UserId = 10, ShiftId = 1, IsActive = true, CreatedBy = 1, CreatedAt = DateTime.UtcNow },
//                new HRMS_Domain.Models.Entity.AssignShift { AssignShiftId = 2, UserId = 11, ShiftId = 2, IsActive = true, CreatedBy = 1, CreatedAt = DateTime.UtcNow }
//            };

//            _mockRepo.Setup(r => r.GetAssignShifts(It.IsAny<CancellationToken>()))
//                     .ReturnsAsync(shifts);

//            try
//            {
//                var result = await _service.GetAssignShifts(1);

//                //result.Should().ContainSingle(r => r.AssignShiftId == 1);

//                await LogResult(nameof(GetAssignShifts_ShouldFilterById), true, new { assignShiftId = 1 }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetAssignShifts_ShouldFilterById), false, new { assignShiftId = 1 }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- DELETE ----------------
//        [Fact]
//        public async Task DeleteAssignShift_ShouldSoftDeleteAndLog()
//        {
//            var shift = new HRMS_Domain.Models.Entity.AssignShift
//            {
//                AssignShiftId = 1,
//                UserId = 10,
//                ShiftId = 5,
//                IsActive = true,
//                CreatedBy = 1,
//                CreatedAt = DateTime.UtcNow
//            };

//            _mockRepo.Setup(r => r.GetAssignShiftById(1, It.IsAny<CancellationToken>()))
//                     .ReturnsAsync(shift);

//            _mockRepo.Setup(r => r.UpdateAssignShift(It.IsAny<HRMS_Domain.Models.Entity.AssignShift>(), It.IsAny<CancellationToken>()))
//                     .Returns(Task.CompletedTask);

//            try
//            {
//                await _service.DeleteAssignShift(1, 99);

//                shift.IsActive.Should().BeFalse();

//                var logs = _dbContext.AuditLogs.ToList();
//                logs.Should().ContainSingle();

//                await LogResult(nameof(DeleteAssignShift_ShouldSoftDeleteAndLog), true, new { assignShiftId = 1 }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteAssignShift_ShouldSoftDeleteAndLog), false, new { assignShiftId = 1 }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
