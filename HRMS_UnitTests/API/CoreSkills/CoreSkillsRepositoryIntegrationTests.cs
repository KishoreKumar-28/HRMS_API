//using FluentAssertions;
//using HRMS_Domain.Context;
//using HRMS_Domain.Models.DTOs.CoreSkills;
//using HRMS_Infrastructure.Repository.CoreSkillsRepository;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Text.Json;
//using System.Threading.Tasks;

//namespace HRMS_UnitTests.API.CoreSkills
//{
//    public class CoreSkillsRepositoryIntegrationTests
//    {
//        private readonly HRMSDbContext _dbContext;
//        private readonly CoreSkillsRepository _repo;

//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "CoreSkills");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "CoreSkillsRepoTestResults.txt");

//        public CoreSkillsRepositoryIntegrationTests()
//        {
//            var config = new ConfigurationBuilder()
//                .SetBasePath(Directory.GetCurrentDirectory())
//                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
//                .Build();

//            var connectionString = config.GetConnectionString("DefaultConnection");
//            var options = new DbContextOptionsBuilder<HRMSDbContext>()
//                .UseNpgsql(connectionString)
//                .Options;

//            _dbContext = new HRMSDbContext(options);
//            _repo = new CoreSkillsRepository(_dbContext);
//        }

//        private async Task LogResult(string testName, bool passed, object inputData, int httpStatusCode, string? error = null)
//        {
//            Directory.CreateDirectory(LogDirectory);

//            var status = passed ? "PASS" : "FAIL";
//            var entry = $"--------------------------------------------------\n" +
//                        $"Test Method : {testName}\n" +
//                        $"Status      : {status}\n" +
//                        $"Http Code   : {httpStatusCode}\n" +
//                        $"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
//                        $"Input Data  : {JsonSerializer.Serialize(inputData)}\n";
//            if (!passed && !string.IsNullOrEmpty(error))
//                entry += $"Error       : {error}\n";
//            entry += "--------------------------------------------------\n\n";

//            await File.AppendAllTextAsync(LogFile, entry);
//        }

//        // ---------- CREATE ----------
//        [Theory]
//        [InlineData("IntegrationSkill", "Integration Notes", 2, 4)]
//        public async Task AddCoreSkill_ShouldCreateSkill(string skillName, string notes, int level, int userId)
//        {
//            var dto = new CoreSkillsDto
//            {
//                SkillName = skillName,
//                Notes = notes,
//                LevelOfProficiency = level
//            };

//            try
//            {
//                await _repo.AddCoreSkill(dto, userId);

//                var inserted = await _dbContext.CoreSkills
//                    .FirstOrDefaultAsync(c => c.SkillName == skillName);

//                inserted.Should().NotBeNull();
//                inserted!.CreatedBy.Should().Be(userId);

//                await LogResult(nameof(AddCoreSkill_ShouldCreateSkill), true, dto, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(AddCoreSkill_ShouldCreateSkill), false, dto, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------- READ ----------
//        [Theory]
//        [InlineData(4)]
//        public async Task GetCoreSkills_ShouldReturnActiveSkills(int userId)
//        {
//            try
//            {
//                var result = await _repo.GetCoreSkills(userId);
//                result.Should().NotBeNull().And.OnlyContain(s => s.IsActive == true);

//                await LogResult(nameof(GetCoreSkills_ShouldReturnActiveSkills), true, new { userId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetCoreSkills_ShouldReturnActiveSkills), false, new { userId }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------- UPDATE ----------
//        [Theory]
//        [InlineData(9, "IntegrationSkill-Updated", "Integration Notes Updated", 3, 4)]
//        public async Task UpdateCoreSkill_ShouldEditExistingSkill(
//     int skillId, string newName, string notes, int level, int userId)
//        {
//            // Ensure the record exists before updating
//            var existing = await _dbContext.CoreSkills.FindAsync(skillId);
//            existing.Should().NotBeNull("Skill ID {0} must exist for update", skillId);

//            var dto = new CoreSkillsDto
//            {
//                SkillId = skillId,
//                SkillName = newName,
//                Notes = notes,
//                LevelOfProficiency = level
//            };

//            try
//            {
//                await _repo.UpdateCoreSkill(dto, userId);

//                var updated = await _dbContext.CoreSkills.FindAsync(skillId);
//                updated!.SkillName.Should().Be(newName);
//                updated.Notes.Should().Be(notes);

//                await LogResult(nameof(UpdateCoreSkill_ShouldEditExistingSkill), true, dto, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateCoreSkill_ShouldEditExistingSkill), false, dto, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------- DELETE ----------
//        [Theory]
//        [InlineData(9, 4)]
//        public async Task DeleteCoreSkill_ShouldSoftDeleteExistingSkill(int skillId, int userId)
//        {
//            // Ensure the record exists before deleting
//            var existing = await _dbContext.CoreSkills.FindAsync(skillId);
//            existing.Should().NotBeNull("Skill ID {0} must exist for delete", skillId);

//            try
//            {
//                await _repo.DeleteCoreSkill(skillId, userId);

//                var deleted = await _dbContext.CoreSkills.FindAsync(skillId);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeleteCoreSkill_ShouldSoftDeleteExistingSkill), true,
//                    new { skillId, userId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteCoreSkill_ShouldSoftDeleteExistingSkill), false,
//                    new { skillId, userId }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------- STATUS UPDATE ----------
//        [Theory]
//        [InlineData(1, 3, 4)] // skillId, statusId, userId
//        public async Task UpdateCoreSkillStatus_ShouldChangeStatus(int skillId, int statusId, int userId)
//        {
//            try
//            {
//                await _repo.UpdateCoreSkillStatus(skillId, statusId, userId);

//                var updated = await _dbContext.CoreSkills.FindAsync(skillId);
//                updated!.StatusId.Should().Be(statusId);

//                await LogResult(nameof(UpdateCoreSkillStatus_ShouldChangeStatus), true, new { skillId, statusId, userId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateCoreSkillStatus_ShouldChangeStatus), false, new { skillId, statusId, userId }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------- GET BY STATUS ----------
//        [Theory]
//        [InlineData(null, 3, 4)]
//        public async Task GetCoreSkillByStatus_ShouldReturn(int? skillId, int statusId, int userId)
//        {
//            try
//            {
//                var result = await _repo.GetCoreSkillByStatus(skillId, statusId, userId);
//                result.Should().NotBeNull();

//                await LogResult(nameof(GetCoreSkillByStatus_ShouldReturn), true, new { skillId, statusId, userId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetCoreSkillByStatus_ShouldReturn), false, new { skillId, statusId, userId }, 500, ex.Message);
//                throw;
//            }
//        }

//    }
//}
