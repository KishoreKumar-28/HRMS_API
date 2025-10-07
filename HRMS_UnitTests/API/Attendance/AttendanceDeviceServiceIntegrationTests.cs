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
    public class AttendanceDeviceServiceIntegrationTests : IClassFixture<TestDbFixture>
    {
        private readonly AttendanceDeviceService _svc;

        public AttendanceDeviceServiceIntegrationTests(TestDbFixture f)
        {
            var db = f.CreateContext();
            var repo = new AttendanceDeviceRepository(db);
            var audit = new AuditRepository(db);
            _svc = new AttendanceDeviceService(repo, audit, db);
        }

        [Fact]
        public async Task CreateReadUpdateDelete_ShouldPass()
        {
            var dto = new AttendanceDeviceCreateDto($"Dev_{Guid.NewGuid():N}", 1, true);
            var created = await _svc.CreateAsync(dto, 4, "create", default);
            created.Should().NotBeNull();

            var got = await _svc.GetAsync(created.DeviceId, default);
            got!.DeviceName.Should().Be(created.DeviceName);

            var upd = new AttendanceDeviceUpdateDto("UpdatedDevice", 1, true);
            var updated = await _svc.UpdateAsync(created.DeviceId, upd, 4, "update", default);
            updated.DeviceName.Should().Be("UpdatedDevice");

            await _svc.DeleteAsync(created.DeviceId, 4, "delete", default);
            var after = await _svc.GetAsync(created.DeviceId, default);
            after!.IsActive.Should().BeFalse();
        }
    }
}
*/