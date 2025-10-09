/*using FluentAssertions;
using HRMS_Application.Services.Attendance;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_Infrastructure.Repository.Audit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HRMS_UnitTests.API.Attendance
{
    public class RegTypeServiceIntegrationTests
    {
        private static readonly object _fileLock = new();
        private readonly HRMSDbContext _dbContext;
        private readonly RegTypeService _service;

        private static readonly string SolutionRoot =
            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

        private static readonly string LogDirectory =
            Path.Combine(SolutionRoot, "TestLogs", "RegTypeService");

        private static readonly string LogFile =
            Path.Combine(LogDirectory, "RegTypeServiceTestResults.txt");

        public RegTypeServiceIntegrationTests()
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

            var auditRepo = new AuditRepository(_dbContext);
            var repo = new RegTypeRepository(_dbContext, auditRepo);
            _service = new RegTypeService(repo);
        }

        private async Task LogResult(string testName, bool passed, object inputData, int httpStatusCode, string? errorMessage = null)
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
        }

        // ---------------- CREATE ----------------
        [Fact]
        public async Task CreateRegTypeAsync_ShouldPass()
        {
            var dto = new RegTypeCreateDto(
                $"REGTYPE_{Guid.NewGuid():N}".Substring(0, 12),
                "Regularization Type Test",
                true,
                true
            );

            var result = await _service.CreateAsync(dto, 4, "create test", default);

            result.Should().NotBeNull();
            result.RegularizationTypeCode.Should().Be(dto.RegularizationTypeCode);

            var exists = await _dbContext.RegularizationTypeMasters
                .AnyAsync(p => p.RegularizationTypeId == result.RegularizationTypeId && p.IsActive);

            exists.Should().BeTrue();

            await LogResult(nameof(CreateRegTypeAsync_ShouldPass), true, dto, 201);
        }

        // ---------------- LIST ----------------
        [Fact]
        public async Task ListRegTypesAsync_ShouldPass()
        {
            var result = await _service.ListAsync(true, null, default);
            result.Should().NotBeEmpty();

            await LogResult(nameof(ListRegTypesAsync_ShouldPass), true, new { Count = result.Count }, 200);
        }

        // ---------------- UPDATE ----------------
        [Fact]
        public async Task UpdateRegTypeAsync_ShouldPass()
        {
            var created = await _service.CreateAsync(
                new RegTypeCreateDto($"REGTYPE_{Guid.NewGuid():N}".Substring(0, 12), "To Update", true, true),
                4, "create before update", default);

            var updateDto = new RegTypeUpdateDto("Updated RegType", true, true);

            var updated = await _service.UpdateAsync(created.RegularizationTypeId, updateDto, 4, "update", default);

            updated.RegularizationTypeName.Should().Be(updateDto.RegularizationTypeName);

            var reloaded = await _dbContext.RegularizationTypeMasters.FindAsync(created.RegularizationTypeId);
            reloaded!.RegularizationTypeName.Should().Be(updateDto.RegularizationTypeName);

            await LogResult(nameof(UpdateRegTypeAsync_ShouldPass), true, updateDto, 200);
        }

        // ---------------- DELETE ----------------
        [Fact]
        public async Task DeleteRegTypeAsync_ShouldPass()
        {
            var created = await _service.CreateAsync(
                new RegTypeCreateDto($"REGTYPE_{Guid.NewGuid():N}".Substring(0, 12), "Delete Test", true, true),
                4, "create before delete", default);

            await _service.DeleteAsync(created.RegularizationTypeId, 4, "delete", default);

            var reloaded = await _dbContext.RegularizationTypeMasters.FindAsync(created.RegularizationTypeId);
            reloaded!.IsActive.Should().BeFalse();

            await LogResult(nameof(DeleteRegTypeAsync_ShouldPass), true, new { created.RegularizationTypeId }, 200);
        }
    }
}
*/