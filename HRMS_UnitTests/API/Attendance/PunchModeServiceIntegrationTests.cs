//using FluentAssertions;
//using HRMS_Application.Services.Attendance;
//using HRMS_Domain.Context;
//using HRMS_Domain.Models.DTOs.Attendance;
//using HRMS_Infrastructure.Repository.Attendance;
//using HRMS_Infrastructure.Repository.Audit;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using System.Text;

//namespace HRMS_UnitTests.API.Attendance
//{
//    public class PunchModeServiceIntegrationTests
//    {
//        private static readonly object _fileLock = new();
//        private readonly HRMSDbContext _dbContext;
//        private readonly PunchModeService _service;

//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory = Path.Combine(SolutionRoot, "TestLogs", "PunchModeService");
//        private static readonly string LogFile = Path.Combine(LogDirectory, "PunchModeServiceTestResults.txt");

//        public PunchModeServiceIntegrationTests()
//        {
//            var config = new ConfigurationBuilder()
//                .SetBasePath(Directory.GetCurrentDirectory())
//                .AddJsonFile("appsettings.json", false, true)
//                .Build();

//            var options = new DbContextOptionsBuilder<HRMSDbContext>()
//                .UseNpgsql(config.GetConnectionString("DefaultConnection"))
//                .Options;

//            _dbContext = new HRMSDbContext(options);
//            var auditRepo = new AuditRepository(_dbContext);
//            var repo = new PunchModeRepository(_dbContext);
//            _service = new PunchModeService(repo, auditRepo, _dbContext);
//        }

//        private async Task Log(string test, bool ok, object data, int code, string? err = null)
//        {
//            Directory.CreateDirectory(LogDirectory);
//            var sb = new StringBuilder();
//            sb.AppendLine($"--- {DateTime.Now} ---");
//            sb.AppendLine($"Test: {test}");
//            sb.AppendLine($"Status: {(ok ? "PASS" : "FAIL")}");
//            sb.AppendLine($"Code: {code}");
//            sb.AppendLine($"Data: {System.Text.Json.JsonSerializer.Serialize(data)}");
//            if (err != null) sb.AppendLine($"Error: {err}");
//            sb.AppendLine("----------------------------\n");
//            lock (_fileLock) File.AppendAllText(LogFile, sb.ToString());
//        }

//        [Fact]
//        public async Task CRUD_ShouldWork()
//        {
//            var dto = new PunchModeCreateDto($"PM_{Guid.NewGuid():N}".Substring(0, 8), "PunchMode", true);
//            var created = await _service.CreateAsync(dto, 4, "create", default);

//            created.PunchModeCode.Should().Be(dto.PunchModeCode);

//            var upd = new PunchModeUpdateDto("UpdatedMode", true);
//            var updated = await _service.UpdateAsync(created.PunchModeId, upd, 4, "update", default);
//            updated.PunchModeName.Should().Be("UpdatedMode");

//            await _service.DeleteAsync(created.PunchModeId, 4, "delete", default);
//            var after = await _service.GetAsync(created.PunchModeId, default);
//            after!.IsActive.Should().BeFalse();

//            await Log(nameof(CRUD_ShouldWork), true, dto, 200);
//        }
//    }
//}
