//using FluentAssertions;
//using HRMS_Application.Interfaces.Notifications;
//using HRMS_Application.Services.Attendance;
//using HRMS_Domain.Configuration;
//using HRMS_Domain.Constants;
//using HRMS_Domain.Context;
//using HRMS_Domain.Models.DTOs.Attendance;
//using HRMS_Domain.Utilities.JWT;
//using HRMS_Infrastructure.Repository.Attendance;
//using HRMS_Infrastructure.Repository.Audit;
//using HRMS_UnitTests.TestHelpers;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.Options;
//using System.Text;

//namespace HRMS_UnitTests.API.Attendance
//{
//    public class AttendanceRegularizationServiceIntegrationTests
//    {
//        private static readonly object _fileLock = new();
//        private readonly HRMSDbContext _dbContext;
//        private readonly AttendanceRegularizationService _svc;
//        private readonly INotificationService _notification;

//        private static readonly string SolutionRoot =
//            Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;

//        private static readonly string LogDirectory =
//            Path.Combine(SolutionRoot, "TestLogs", "Attendance");

//        private static readonly string LogFile =
//            Path.Combine(LogDirectory, "RegularizationServiceTestResults.txt");

//        public AttendanceRegularizationServiceIntegrationTests()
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

//            var repo = new AttendanceRegularizationRepository(_dbContext);
//            var audit = new AuditRepository(_dbContext);

//            var permissions = Options.Create(new PermissionSettings
//            {
//                Attendance = new AttendancePermissions
//                {
//                    RegularizationView = "attendance.regularization.view",
//                    RegularizationViewOwn = "attendance.regularization.view.own",
//                    RegularizationViewTeam = "attendance.regularization.view.team",
//                    RegularizationApply = "attendance.regularization.apply",
//                    RegularizationReview = "attendance.regularization.review",
//                    RegularizationReviewTeam = "attendance.regularization.review.team"
//                }
//            });

//            _svc = new AttendanceRegularizationService(repo, audit, permissions, _notification);
//        }

//        private Task LogResult(string testName, bool passed, object inputData, int httpStatusCode, string? errorMessage = null)
//        {
//            Directory.CreateDirectory(LogDirectory);

//            var status = passed ? "PASS" : "FAIL";
//            var logEntry = new StringBuilder();
//            logEntry.AppendLine("--------------------------------------------------");
//            logEntry.AppendLine($"Test Method : {testName}");
//            logEntry.AppendLine($"Status      : {status}");
//            logEntry.AppendLine($"Http Code   : {httpStatusCode}");
//            logEntry.AppendLine($"Timestamp   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
//            logEntry.AppendLine($"Input Data  : {System.Text.Json.JsonSerializer.Serialize(inputData)}");

//            if (!passed && !string.IsNullOrEmpty(errorMessage))
//                logEntry.AppendLine($"Error       : {errorMessage}");

//            logEntry.AppendLine("--------------------------------------------------");
//            logEntry.AppendLine();

//            lock (_fileLock)
//            {
//                File.AppendAllTextAsync(LogFile, logEntry.ToString());
//            }

//            return Task.CompletedTask;
//        }

//        // ---------------- APPLY ----------------
//        [Fact]
//        public async Task ApplyRegularization_ShouldPass()
//        {
//            var dto = new AttendanceRegularizationCreateDto(
//                AttendanceId: 1,
//                AttendanceDate: DateOnly.FromDateTime(DateTime.Today),
//                RegularizationTypeId: 1,
//                Remarks: "Integration test regularization"
//            );

//            var result = await _svc.ApplyAsync(dto, createdBy: 7, default);

//            result.Should().NotBeNull();
//            result.RegularizationId.Should().BeGreaterThan(0);
//            result.Remarks.Should().Be("Integration test regularization");

//            await LogResult(nameof(ApplyRegularization_ShouldPass), true, dto, 201);
//        }

//        // ---------------- GET BY ID ----------------
//        [Fact]
//        public async Task GetByIdAsync_ShouldPass()
//        {
//            var existing = _dbContext.AttendanceRegularizations.FirstOrDefault();

//            if (existing == null)
//            {
//                throw new InvalidOperationException("No AttendanceRegularizations found in the database.");
//            }

//            var result = await _svc.GetByIdAsync(existing.RegularizationId, existing.UserId,
//                canViewAll: true, canViewTeam: false, canViewOwn: false, default);

//            result.Should().NotBeNull();
//            result!.RegularizationId.Should().Be(existing.RegularizationId);

//            await LogResult(nameof(GetByIdAsync_ShouldPass), true, new { existing.RegularizationId }, 200);
//        }

//        // ---------------- LIST ----------------
//        [Fact]
//        public async Task ListRegularizations_ShouldPass()
//        {
//            var req = new RegularizationListRequestDto
//            {
//                Page = 1,
//                PageSize = 10,
//                Search = null
//            };

//            var result = await _svc.ListAsync(req, new CurrentUserAccessor(new FakeHttpContextAccessor(7, "Muralitharan", "HR Manager"), _dbContext), default);

//            result.Should().NotBeNull();
//            result.Items.Should().NotBeEmpty();

//            await LogResult(nameof(ListRegularizations_ShouldPass), true, req, 200);
//        }

//        // ---------------- REVIEW ----------------
//        [Fact]
//        public async Task ReviewRegularization_ShouldPass()
//        {
//            var existing = _dbContext.AttendanceRegularizations.First();

//            var dto = new AttendanceRegularizationReviewDto(
//                existing.RegularizationId,
//                Approve: true,
//                ReviewerComments: "Approved in integration test"
//            );

//            var result = await _svc.ReviewAsync(dto, reviewerUserId: 7, default);

//            result.StatusId.Should().BeGreaterThan(0);
//            result.ReviewerComments.Should().Be("Approved in integration test");

//            await LogResult(nameof(ReviewRegularization_ShouldPass), true, dto, 200);
//        }

//        // ---------------- BULK REVIEW ----------------
//        [Fact]
//        public async Task ReviewBulk_ShouldPass()
//        {
//            var ids = _dbContext.AttendanceRegularizations
//                .Take(2)
//                .Select(r => r.RegularizationId)
//                .ToList();

//            var dto = new AttendanceRegularizationBulkReviewDto(ids, Approve: false, ReviewerComments: "Bulk reject test");

//            var count = await _svc.ReviewBulkAsync(dto, reviewerUserId: 7, default);

//            await LogResult(nameof(ReviewBulk_ShouldPass), true, dto, 200);
//        }
//    }
//}
