using FluentAssertions;
using HRMS_Application.Services.Permissions;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Infrastructure.Repository.Audit;
using HRMS_Infrastructure.Repository.Auth;
using HRMS_Infrastructure.Repository.Permissions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HRMS_UnitTests.API.RolePermissions
{
    public class PermissionServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly HRMSDbContext _dbContext;
        private readonly PermissionService _service;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "PermissionService");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "PermissionServiceTestResults.txt");

        public PermissionServiceIntegrationTests()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = config.GetConnectionString("DefaultConnection");

            var options = new DbContextOptionsBuilder<HRMSDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            _dbContext = new HRMSDbContext(options);

            var repo = new PermissionRepository(_dbContext);
            var auditRepo = new AuditRepository(_dbContext);

            _service = new PermissionService(repo, auditRepo);
        }

        private Task LogResult(string testName, bool passed, object inputData, int httpStatusCode, string? errorMessage = null)
        {
            Directory.CreateDirectory(LogDirectory);

            var status = passed ? "PASS" : "FAIL";
            var logEntry = new System.Text.StringBuilder();
            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine($"Test Method : {testName}");
            logEntry.AppendLine($"Status      : {status}");
            logEntry.AppendLine($"Http Code   : {httpStatusCode}");
            logEntry.AppendLine($"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            logEntry.AppendLine($"Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}");

            if (!passed && !string.IsNullOrEmpty(errorMessage))
                logEntry.AppendLine($"Error       : {errorMessage}");

            logEntry.AppendLine("--------------------------------------------------");
            logEntry.AppendLine();

            lock (_fileLock)
            {
                File.AppendAllTextAsync(LogFile, logEntry.ToString());
            }

            return Task.CompletedTask;
        }

        // ---------------- CREATE ----------------
        [Fact]
        public async Task CreatePermissionAsync_ShouldPass()
        {
            var dto = new PermissionCreateDto(
                $"Perm_{Guid.NewGuid():N}",
                "Test permission"
            );

            var result = await _service.CreatePermissionAsync(dto, 7, default);

            result.Should().NotBeNull();
            result.PermissionName.Should().Be(dto.PermissionName);

            // ensure stored
            var exists = await _dbContext.Permissions
                .AnyAsync(p => p.PermissionId == result.PermissionId && p.IsActive);
            exists.Should().BeTrue();

            await LogResult(nameof(CreatePermissionAsync_ShouldPass), true, dto, 201);
        }

        // ---------------- LIST ----------------
        [Fact]
        public async Task GetPermissionsAsync_ShouldPass()
        {
            var result = await _service.GetPermissionsAsync(4, default);

            result.Should().NotBeEmpty();
            await LogResult(nameof(GetPermissionsAsync_ShouldPass), true, new { Count = result.Count() }, 200);
        }

        // ---------------- UPDATE ----------------
        [Fact]
        public async Task UpdatePermissionAsync_ShouldPass()
        {
            // create first
            var created = await _service.CreatePermissionAsync(
                new PermissionCreateDto($"Perm_{Guid.NewGuid():N}", "Update Test"), 7, default);

            var updateDto = new PermissionUpdateDto(
                created.PermissionId,
                $"Updated_{Guid.NewGuid():N}",
                "Updated test permission",
                true
            );

            var result = await _service.UpdatePermissionAsync(updateDto, 7, default);

            result.PermissionName.Should().Be(updateDto.PermissionName);

            var reloaded = await _dbContext.Permissions.FindAsync(created.PermissionId);
            reloaded!.PermissionName.Should().Be(updateDto.PermissionName);

            await LogResult(nameof(UpdatePermissionAsync_ShouldPass), true, updateDto, 200);
        }

        // ---------------- DELETE ----------------
        [Fact]
        public async Task DeletePermissionAsync_ShouldPass()
        {
            var created = await _service.CreatePermissionAsync(
                new PermissionCreateDto($"Perm_{Guid.NewGuid():N}", "Delete Test"), 7, default);

            var ok = await _service.DeletePermissionAsync(created.PermissionId, 7, default);

            ok.Should().BeTrue();
            var reloaded = await _dbContext.Permissions.FindAsync(created.PermissionId);
            reloaded!.IsActive.Should().BeFalse();

            await LogResult(nameof(DeletePermissionAsync_ShouldPass), true, new { created.PermissionId }, 200);
        }

        // ---------------- ROLE PERMISSIONS ----------------
        [Fact]
        public async Task AssignAndGetRolePermissions_ShouldPass()
        {
            short roleId = 51;

            var created = await _service.CreatePermissionAsync(
                new PermissionCreateDto($"Perm_{Guid.NewGuid():N}", "Role Assign Test"), 7, default);

            var dto = new RolePermissionAssignDto(
                roleId,
                new List<int> { created.PermissionId }
            );

            await _service.AssignPermissionsToRoleAsync(dto, 7, default);

            var result = await _service.GetRolePermissionsAsync(4, roleId, default);

            result.Should().NotBeEmpty();
            result.Any(r => r.PermissionId == created.PermissionId).Should().BeTrue();

            await LogResult(nameof(AssignAndGetRolePermissions_ShouldPass), true, dto, 200);
        }
    }
}
