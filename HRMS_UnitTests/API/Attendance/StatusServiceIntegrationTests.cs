/*using FluentAssertions;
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
    public class StatusServiceIntegrationTests : IClassFixture<TestDbFixture>
    {
        private readonly AttendanceStatusService _svc;

        public StatusServiceIntegrationTests(TestDbFixture f)
        {
            var db = f.CreateContext();
            var repo = new AttendanceStatusRepository(db);
            var audit = new AuditRepository(db);
            _svc = new AttendanceStatusService(repo, audit, db);
        }

        [Fact]
        public async Task CreateReadUpdateDelete_ShouldPass()
        {
            var dto = new StatusCreateDto($"ST_{Guid.NewGuid():N}", "StatusName", true, false, true);
            var created = await _svc.CreateAsync(dto, 4, "create", default);

            var got = await _svc.GetAsync(created.StatusId, default);
            got!.StatusCode.Should().Be(dto.StatusCode);

            var upd = new StatusUpdateDto("UpdatedStatus", true, true, true);
            var updated = await _svc.UpdateAsync(created.StatusId, upd, 4, "update", default);
            updated.StatusName.Should().Be("UpdatedStatus");

            await _svc.DeleteAsync(created.StatusId, 4, "delete", default);
            var after = await _svc.GetAsync(created.StatusId, default);
            after!.IsActive.Should().BeFalse();
        }
    }
}
*/