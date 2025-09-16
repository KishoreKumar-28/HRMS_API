//using FluentAssertions;
//using HRMS_Domain.Context;
//using HRMS_Infrastructure.Repository.Masters;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using System;
//using System.IO;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using Xunit;

//namespace HRMS_UnitTests.Infrastructure.Masters
//{
//    public class RoleRepoIntegrationTests
//    {
//        private readonly HRMSDbContext _dbContext;
//        private readonly MasterRepo _repo;

//        // ✅ Always resolve to solution root
//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "Masters");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "RoleRepoTestResults.txt");

//        public RoleRepoIntegrationTests()
//        {
//            var config = new ConfigurationBuilder()
//                .SetBasePath(Directory.GetCurrentDirectory())
//                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
//                .Build();

//            var options = new DbContextOptionsBuilder<HRMSDbContext>()
//                .UseNpgsql(config.GetConnectionString("DefaultConnection"))
//                .Options;

//            _dbContext = new HRMSDbContext(options);
//            _repo = new MasterRepo(_dbContext);
//        }

//        private async Task LogResult(string testName, bool passed, object inputData, int httpStatusCode, string? errorMessage = null)
//        {
//            Directory.CreateDirectory(LogDirectory);

//            var status = passed ? "PASS" : "FAIL";

//            var logEntry = $@"
//--------------------------------------------------
//Test Method : {testName}
//Status      : {status}
//Http Code   : {httpStatusCode}
//Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}
//Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}
//{(errorMessage != null ? $"Error       : {errorMessage}" : "")}
//--------------------------------------------------

//";

//            await File.AppendAllTextAsync(LogFile, logEntry);
//        }

//        // ---------------- CREATE ----------------
//        [Theory]
//        [InlineData("HR")]
//        [InlineData("Finance")]
//        public async Task CreateRoleAsync_ShouldStoreInDevDb(string roleName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                await _repo.AddRoleAsync(roleName, 4, ct);

//                var inserted = await _dbContext.Roles.FirstOrDefaultAsync(r => r.RoleName == roleName, ct);
//                inserted.Should().NotBeNull();
//                inserted!.IsActive.Should().BeTrue();

//                await LogResult(nameof(CreateRoleAsync_ShouldStoreInDevDb), true, new { roleName }, 201);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(CreateRoleAsync_ShouldStoreInDevDb), false, new { roleName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- GET ----------------
//        [Theory]
//        [InlineData("Basic User")]
//        public async Task GetRolesAsync_Positive_ShouldReturn200(string roleName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetRolesAsync(null, roleName, ct);
//                result.Should().NotBeEmpty();
//                result.Should().Contain(r => r.RoleName == roleName);

//                await LogResult(nameof(GetRolesAsync_Positive_ShouldReturn200), true, new { roleName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetRolesAsync_Positive_ShouldReturn200), false, new { roleName }, 500, ex.Message);
//                throw;
//            }
//        }

//        [Theory]
//        [InlineData("NoSuchRole9999")]
//        public async Task GetRolesAsync_Negative_ShouldReturn404(string roleName)
//        {
//            var ct = new CancellationToken();
//            try
//            {
//                var result = await _repo.GetRolesAsync(null, roleName, ct);
//                if (!result.Any())
//                {
//                    await LogResult(nameof(GetRolesAsync_Negative_ShouldReturn404), true, new { roleName }, 404);
//                }
//                else
//                {
//                    await LogResult(nameof(GetRolesAsync_Negative_ShouldReturn404), false, new { roleName }, 200, "Unexpectedly found data");
//                }
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(GetRolesAsync_Negative_ShouldReturn404), false, new { roleName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- UPDATE ----------------
//        [Theory]
//        [InlineData(6, "UpdatedHR")]
//        public async Task UpdateRoleAsync_ShouldReturn200(short roleId, string newRoleName)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.Roles.FindAsync(new object[] { roleId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(UpdateRoleAsync_ShouldReturn200), false, new { roleId, newRoleName }, 404, $"Role ID {roleId} not found");
//                throw new KeyNotFoundException($"Role with ID {roleId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.UpdateRoleAsync(roleId, newRoleName, 4, ct);
//                result.Should().BeTrue();

//                var updated = await _dbContext.Roles.FindAsync(new object[] { roleId }, ct);
//                updated!.RoleName.Should().Be(newRoleName);

//                await LogResult(nameof(UpdateRoleAsync_ShouldReturn200), true, new { roleId, newRoleName }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(UpdateRoleAsync_ShouldReturn200), false, new { roleId, newRoleName }, 500, ex.Message);
//                throw;
//            }
//        }

//        // ---------------- DELETE ----------------
//        [Theory]
//        [InlineData(6)]
//        public async Task DeleteRoleAsync_ShouldReturn200(short roleId)
//        {
//            var ct = new CancellationToken();
//            var existing = await _dbContext.Roles.FindAsync(new object[] { roleId }, ct);
//            if (existing == null)
//            {
//                await LogResult(nameof(DeleteRoleAsync_ShouldReturn200), false, new { roleId }, 404, $"Role ID {roleId} not found");
//                throw new KeyNotFoundException($"Role with ID {roleId} not found in Dev DB");
//            }

//            try
//            {
//                var result = await _repo.DeleteRoleAsync(roleId, 4, ct);
//                result.Should().BeTrue();

//                var deleted = await _dbContext.Roles.FindAsync(new object[] { roleId }, ct);
//                deleted!.IsActive.Should().BeFalse();

//                await LogResult(nameof(DeleteRoleAsync_ShouldReturn200), true, new { roleId }, 200);
//            }
//            catch (Exception ex)
//            {
//                await LogResult(nameof(DeleteRoleAsync_ShouldReturn200), false, new { roleId }, 500, ex.Message);
//                throw;
//            }
//        }
//    }
//}
