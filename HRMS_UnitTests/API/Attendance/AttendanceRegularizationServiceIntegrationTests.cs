using FluentAssertions;
using HRMS_Application.Services.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Infrastructure.Repository.Attendance;
using HRMS_Infrastructure.Repository.Audit;
using HRMS_UnitTests.TestHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
            _svc = new AttendanceRegularizationService(repo, audit);
        }

        [Fact]
        public async Task ApplyAndReview_ShouldPass()
        {
            var dto = new AttendanceRegularizationCreateDto(1, 1, "Test reg");
            var applied = await _svc.ApplyAsync(dto, 4, default);

            var review = new AttendanceRegularizationReviewDto(applied.RegularizationId, true, "Approved");
            var reviewed = await _svc.ReviewAsync(review, 6, default);

            reviewed.StatusId.Should().BeGreaterThan(0);
        }
    }
}
