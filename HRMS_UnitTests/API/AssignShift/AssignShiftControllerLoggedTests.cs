//using FluentAssertions;
//using HRMS_Domain.Context;
//using HRMS_Domain.Models.DTOs.AssignShift;
//using HRMS_Domain.Models.Entity;
//using HRMS_Infrastructure.Repository.AssignShiftRepository;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Text.Json;
//using System.Threading.Tasks;
//using Xunit;

//namespace HRMS_UnitTests.Infrastructure.AssignShift
//{
//    public class AssignShiftRepoIntegrationTests
//    {
//        private readonly HRMSDbContext _dbContext;
//        private readonly AssignShiftRepository _repo;

//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "AssignShift");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "AssignShiftRepoTestResults.txt");

//        public AssignShiftRepoIntegrationTests()
//        {
//            var config = new ConfigurationBuilder()
//                .SetBasePath(Directory.GetCurrentDirectory())
//                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
//                .Build();

//            var connectionString = config.GetConnectionString("DefaultConnection");

//            var options = new DbContextOptionsBuilder<HRMSDbContext>()
//                .UseNpgsql(connectionString) // or UseSqlServer(connectionString)
//                .Options;

//            _dbContext = new HRMSDbContext(options);
//            _repo = new AssignShiftRepository(_dbContext);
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
//            {
//                logEntry.AppendLine($"Error       : {errorMessage}");
//            }

//            logEntry.AppendLine("--------------------------------------------------");
//            logEntry.AppendLine();

//            await File.AppendAllTextAsync(LogFile, logEntry.ToString());
//        }

//        // --------------- CREATE ----------------
//        [Fact]
//        public async Task AddAssignShift_ShouldAddRecords()
//        {
//            var dto = new AssignShiftDto
//            {
//                UserId = 4,
//                ShiftId = 2,
//                EffectiveFrom = DateTime.UtcNow.Date,
//                EffectiveTo = DateTime.UtcNow.Date.AddDays(2)
//            };
//            int userId = 4;

//            try
//            {
//                await _repo.AddAssignShift(dto, userId);

//                var addedShifts = await _dbContext.AssignShifts
//                    .Where(s => s.UserId == dto.UserId
//                                && s.ShiftId == dto.ShiftId
//                                && s.EffectiveFrom >= dto.EffectiveFrom.Date
//                                && s.EffectiveTo <= dto.EffectiveTo.Date
//                                && s.IsActive)
//                    .ToListAsync();

//                addedShifts.Should().HaveCount(3);

//                await LogResult(nameof(AddAssignShift_ShouldAddRecords), true, dto, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(AddAssignShift_ShouldAddRecords), false, dto, 500, ex.Message);
//                throw;
//            }
//        }

//        // --------------- UPDATE ----------------
//        [Fact]
//        public async Task UpdateAssignShift_ShouldModifyExistingRecords()
//        {
//            var baseDate = DateTime.UtcNow.Date;
//            var userId = 4;
//            short originalShiftId = 2;
//            short newShiftId = 3;
//            var createdBy = 6;

//            var shiftsToInsert = new List<HRMS_Domain.Models.Entity.AssignShift>();
//            for (var date = baseDate; date <= baseDate.AddDays(2); date = date.AddDays(1))
//            {
//                shiftsToInsert.Add(new HRMS_Domain.Models.Entity.AssignShift
//                {
//                    UserId = userId,
//                    ShiftId = originalShiftId,
//                    IsActive = true,
//                    CreatedBy = createdBy,
//                    CreatedAt = DateTime.UtcNow,
//                    EffectiveFrom = date,
//                    EffectiveTo = date
//                });
//            }
//            await _dbContext.AssignShifts.AddRangeAsync(shiftsToInsert);
//            await _dbContext.SaveChangesAsync();

//            var dto = new UpdateAssignShiftDto
//            {
//                UserId = userId,
//                ShiftId = newShiftId,
//                EffectiveFrom = baseDate,
//                EffectiveTo = baseDate.AddDays(2)
//            };

//            try
//            {
//                await _repo.UpdateAssignShift(dto, createdBy);

//                var updatedShifts = await _dbContext.AssignShifts
//                    .Where(s => s.UserId == userId
//                                && s.IsActive
//                                && s.EffectiveFrom >= dto.EffectiveFrom.Date
//                                && s.EffectiveFrom <= dto.EffectiveTo.Date)
//                    .ToListAsync();

//                updatedShifts.Should().OnlyContain(s => s.ShiftId == newShiftId);

//                await LogResult(nameof(UpdateAssignShift_ShouldModifyExistingRecords), true, dto, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateAssignShift_ShouldModifyExistingRecords), false, dto, 500, ex.Message);
//                throw;
//            }
//        }

//        // --------------- GET ----------------
//        [Fact]
//        public async Task GetAssignShifts_ShouldReturnActiveShifts()
//        {
//            var userId = 4;
//            short shiftId = 2;
//            var createdBy = 6;
//            var date = DateTime.UtcNow.Date;

//            var activeShift = new HRMS_Domain.Models.Entity.AssignShift
//            {
//                UserId = userId,
//                ShiftId = shiftId,
//                IsActive = true,
//                CreatedBy = createdBy,
//                CreatedAt = DateTime.UtcNow,
//                EffectiveFrom = date,
//                EffectiveTo = date
//            };
//            var inactiveShift = new HRMS_Domain.Models.Entity.AssignShift
//            {
//                UserId = userId,
//                ShiftId = shiftId,
//                IsActive = false,
//                CreatedBy = createdBy,
//                CreatedAt = DateTime.UtcNow,
//                EffectiveFrom = date.AddDays(-1),
//                EffectiveTo = date.AddDays(-1)
//            };
//            await _dbContext.AssignShifts.AddRangeAsync(activeShift, inactiveShift);
//            await _dbContext.SaveChangesAsync();

//            try
//            {
//                var shifts = await _repo.GetAssignShifts(null);

//                shifts.Should().NotBeEmpty();
//                shifts.Should().OnlyContain(s => s.IsActive);

//                await LogResult(nameof(GetAssignShifts_ShouldReturnActiveShifts), true, new { }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetAssignShifts_ShouldReturnActiveShifts), false, new { }, 500, ex.Message);
//                throw;
//            }
//        }

//        // --------------- DELETE ----------------
//        [Fact]
//        public async Task DeleteAssignShift_ShouldSoftDeleteShift()
//        {
//            var userId = 4;
//            short shiftId = 2;
//            var createdBy = 6;
//            var deleteBy = 6;
//            var date = DateTime.UtcNow.Date;

//            var shiftToDelete = new HRMS_Domain.Models.Entity.AssignShift
//            {
//                UserId = userId,
//                ShiftId = shiftId,
//                IsActive = true,
//                CreatedBy = createdBy,
//                CreatedAt = DateTime.UtcNow,
//                EffectiveFrom = date,
//                EffectiveTo = date
//            };
//            await _dbContext.AssignShifts.AddAsync(shiftToDelete);
//            await _dbContext.SaveChangesAsync();

//            try
//            {
//                await _repo.DeleteAssignShift(shiftToDelete.AssignShiftId, deleteBy);

//                var deletedShift = await _dbContext.AssignShifts.FindAsync(shiftToDelete.AssignShiftId);
//                deletedShift.Should().NotBeNull();
//                deletedShift!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeleteAssignShift_ShouldSoftDeleteShift), true, new { shiftId = shiftToDelete.AssignShiftId, deletedBy = deleteBy }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteAssignShift_ShouldSoftDeleteShift), false, new { shiftId = shiftToDelete.AssignShiftId, deletedBy = deleteBy }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
