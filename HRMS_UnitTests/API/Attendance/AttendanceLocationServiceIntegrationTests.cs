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
    public class AttendanceLocationServiceIntegrationTests : IClassFixture<TestDbFixture>
    {
        private readonly AttendanceLocationService _svc;

        public AttendanceLocationServiceIntegrationTests(TestDbFixture f)
        {
            var db = f.CreateContext();
            var repo = new AttendanceLocationRepository(db);
            var audit = new AuditRepository(db);
            _svc = new AttendanceLocationService(repo, audit, db);
        }

        [Fact]
        public async Task CreateReadUpdateDelete_ShouldPass()
        {
            var dto = new LocationCreateDto($"Loc_{Guid.NewGuid():N}", 12.9m, 77.6m, 100, false, true);
            var created = await _svc.CreateAsync(dto, 4, "create loc", default);

            var got = await _svc.GetAsync(created.LocationId, default);
            got!.LocationName.Should().Be(created.LocationName);

            var upd = new LocationUpdateDto("UpdatedLoc", 11.1m, 76.1m, 150, true, true);
            var updated = await _svc.UpdateAsync(created.LocationId, upd, 4, "update loc", default);
            updated.LocationName.Should().Be("UpdatedLoc");

            await _svc.DeleteAsync(created.LocationId, 4, "delete loc", default);
            var after = await _svc.GetAsync(created.LocationId, default);
            after!.IsActive.Should().BeFalse();
        }
    }
}
*/