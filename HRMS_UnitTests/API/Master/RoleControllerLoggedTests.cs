using FluentAssertions;
using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Repository.Audit; 
using HRMS_Infrastructure.Repository.Masters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace HRMS_UnitTests.Infrastructure.Masters
{
    public class RoleRepoIntegrationTests
    {
        private readonly HRMSDbContext _dbContext;
        private readonly MasterRepo _repo;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "Masters");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "RoleRepoTestResults.txt");

        public RoleRepoIntegrationTests()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var options = new DbContextOptionsBuilder<HRMSDbContext>()
                .UseNpgsql(config.GetConnectionString("DefaultConnection"))
                .Options;

            _dbContext = new HRMSDbContext(options);

           
            var mockAuditRepo = new Mock<IAuditRepository>();

            // (Optional) setup expected behavior for AddAsync if needed
            mockAuditRepo
                .Setup(a => a.AddAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<object>(),
                    It.IsAny<object>(),
                    It.IsAny<string>(),
                    It.IsAny<int>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(1); // simulate success

           
            _repo = new MasterRepo(_dbContext, mockAuditRepo.Object);
        }

        private async Task LogResult(string testName, bool passed, object inputData, int httpStatusCode, string? errorMessage = null)
        {
            Directory.CreateDirectory(LogDirectory);

            var status = passed ? "PASS" : "FAIL";

            var logEntry = $@"
--------------------------------------------------
Test Method : {testName}
Status      : {status}
Http Code   : {httpStatusCode}
Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}
Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}
{(errorMessage != null ? $"Error       : {errorMessage}" : "")}
--------------------------------------------------

";

            await File.AppendAllTextAsync(LogFile, logEntry);
        }

        // ---------------- CREATE ----------------
        [Theory]
        [InlineData("HR")]
        [InlineData("Finance")]
        public async Task AddRoleAsync_ShouldAddRoleToDatabase(string roleName)
        {
            var ct = new CancellationToken();
            var role = new Role
            {
                RoleName = roleName,
                IsActive = true,
                CreatedBy = 4,
                CreatedAt = DateTime.UtcNow,
                CompanyId = Guid.NewGuid()
            };

            try
            {
                var added = await _repo.AddRoleAsync(role, ct);
                added.Should().NotBeNull();
                added.RoleId.Should().BeGreaterThan(0);
                added.RoleName.Should().Be(roleName);

                await LogResult(nameof(AddRoleAsync_ShouldAddRoleToDatabase), true, new { roleName }, 201);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(AddRoleAsync_ShouldAddRoleToDatabase), false, new { roleName }, 500, ex.Message);
                throw;
            }
        }

        // ---------------- GET ----------------
        [Fact]
        public async Task GetRolesAsync_ShouldReturnActiveRoles()
        {
            var ct = new CancellationToken();
            var companyId = Guid.NewGuid();

            var newRole = new Role
            {
                RoleName = "QA Tester",
                CompanyId = companyId,
                CreatedBy = 4,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            await _repo.AddRoleAsync(newRole, ct);

            try
            {
                var result = await _repo.GetRolesAsync(null, null, companyId, ct);
                result.Should().NotBeNull();
                result.Should().Contain(r => r.RoleName == "QA Tester");

                await LogResult(nameof(GetRolesAsync_ShouldReturnActiveRoles), true, new { companyId }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(GetRolesAsync_ShouldReturnActiveRoles), false, new { companyId }, 500, ex.Message);
                throw;
            }
        }

        // ---------------- UPDATE ----------------
        [Fact]
        public async Task UpdateRoleAsync_ShouldModifyRoleName()
        {
            var ct = new CancellationToken();

            var role = new Role
            {
                RoleName = "TempRole",
                IsActive = true,
                CompanyId = Guid.NewGuid(),
                CreatedBy = 4,
                CreatedAt = DateTime.UtcNow
            };
            var created = await _repo.AddRoleAsync(role, ct);

            created.RoleName = "UpdatedTempRole";
            created.EditedBy = 4;
            created.EditedAt = DateTime.UtcNow;

            try
            {
                await _repo.UpdateRoleAsync(created, ct);

                var updated = await _repo.GetRoleByIdAsync(created.RoleId, ct);
                updated!.RoleName.Should().Be("UpdatedTempRole");

                await LogResult(nameof(UpdateRoleAsync_ShouldModifyRoleName), true, new { created.RoleId }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(UpdateRoleAsync_ShouldModifyRoleName), false, new { created.RoleId }, 500, ex.Message);
                throw;
            }
        }

        // ---------------- DELETE ----------------
        [Fact]
        public async Task DeleteRoleAsync_ShouldSetIsActiveFalse()
        {
            var ct = new CancellationToken();

            var role = new Role
            {
                RoleName = "SoftDeleteTest",
                IsActive = true,
                CompanyId = Guid.NewGuid(),
                CreatedBy = 4,
                CreatedAt = DateTime.UtcNow
            };
            var created = await _repo.AddRoleAsync(role, ct);

            created.IsActive = false;
            created.EditedBy = 4;
            created.EditedAt = DateTime.UtcNow;

            try
            {
                await _repo.DeleteRoleAsync(created, ct);

                var deleted = await _repo.GetRoleByIdAsync(created.RoleId, ct);
                deleted!.IsActive.Should().BeFalse();

                await LogResult(nameof(DeleteRoleAsync_ShouldSetIsActiveFalse), true, new { created.RoleId }, 200);
            }
            catch (Exception ex)
            {
                await LogResult(nameof(DeleteRoleAsync_ShouldSetIsActiveFalse), false, new { created.RoleId }, 500, ex.Message);
                throw;
            }
        }
    }
}
