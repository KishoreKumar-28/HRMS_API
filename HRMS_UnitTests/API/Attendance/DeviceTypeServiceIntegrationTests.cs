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
    public class DeviceTypeServiceIntegrationTests : IClassFixture<TestDbFixture>
    {
        private readonly DeviceTypeService _svc;

        public DeviceTypeServiceIntegrationTests(TestDbFixture f)
        {
            var db = f.CreateContext();
            var repo = new DeviceTypeRepository(db);
            var audit = new AuditRepository(db);
            _svc = new DeviceTypeService(repo, audit, db);
        }

        [Fact]
        public async Task CreateReadUpdateDelete_ShouldPass()
        {
            var dto = new DeviceTypeCreateDto($"DT_{Guid.NewGuid():N}", "TypeName", true);
            var created = await _svc.CreateAsync(dto, 4, "create", default);

            var got = await _svc.GetAsync(created.DeviceTypeId, default);
            got!.DeviceTypeCode.Should().Be(dto.DeviceTypeCode);

            var upd = new DeviceTypeUpdateDto("UpdatedName", true);
            var updated = await _svc.UpdateAsync(created.DeviceTypeId, upd, 4, "update", default);
            updated.DeviceTypeName.Should().Be("UpdatedName");

            await _svc.DeleteAsync(created.DeviceTypeId, 4, "delete", default);
            var after = await _svc.GetAsync(created.DeviceTypeId, default);
            after!.IsActive.Should().BeFalse();
        }
    }
}
*/