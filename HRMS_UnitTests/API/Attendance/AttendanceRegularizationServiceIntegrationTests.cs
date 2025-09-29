/*using FluentAssertions;
using HRMS_Application.Services.Attendance;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_Infrastructure.Repository.Audit;
using HRMS_UnitTests.TestHelpers;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;

namespace HRMS_UnitTests.API.Attendance
{
    public class AttendanceRegularizationServiceIntegrationTests : IClassFixture<TestDbFixture>
    {
        private readonly AttendanceRegularizationService _svc;

        public AttendanceRegularizationServiceIntegrationTests(TestDbFixture f)
        {
            var db = f.CreateContext();
            var repo = new AttendanceRegularizationRepository(db);
            var audit = new AuditRepository(db);

            var permissions = Options.Create(new PermissionSettings
            {
                Attendance = new AttendancePermissions
                {
                    RegularizationView = "attendance.regularization.view",
                    RegularizationViewOwn = "attendance.regularization.view.own",
                    RegularizationViewTeam = "attendance.regularization.view.team",
                    RegularizationApply = "attendance.regularization.apply",
                    RegularizationReview = "attendance.regularization.review",
                    RegularizationReviewTeam = "attendance.regularization.review.team"
                }
            });

            _svc = new AttendanceRegularizationService(repo, audit, permissions);
        }

        [Fact]
        public async Task ApplyAndReview_ShouldPass()
        {
            var dto = new AttendanceRegularizationCreateDto(1,DateTime.UtcNow(), 1, "Test reg");

            var applied = await _svc.ApplyAsync(dto, 4, default);
            applied.RegularizationId.Should().BeGreaterThan(0);

            var review = new AttendanceRegularizationReviewDto(applied.RegularizationId, true, "Approved");
            var reviewed = await _svc.ReviewAsync(review, 6, default, restrictToTeam: false);

            reviewed.StatusId.Should().BeGreaterThan(0);
        }
    }
}
*/