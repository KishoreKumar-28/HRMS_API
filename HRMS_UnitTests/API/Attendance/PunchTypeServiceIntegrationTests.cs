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
    public class PunchTypeServiceIntegrationTests : IClassFixture<TestDbFixture>
    {
        private readonly PunchTypeService _svc;

        public PunchTypeServiceIntegrationTests(TestDbFixture f)
        {
            var db = f.CreateContext();
            var repo = new PunchTypeRepository(db);
            var audit = new AuditRepository(db);
            _svc = new PunchTypeService(repo, audit, db);
        }

        [Fact]
        public async Task CreateReadUpdateDelete_ShouldPass()
        {
            var dto = new PunchTypeCreateDto($"PT_{Guid.NewGuid():N}", "PunchType", true, true);
            var created = await _svc.CreateAsync(dto, 4, "create", default);

            var got = await _svc.GetAsync(created.PunchTypeId, default);
            got!.PunchTypeCode.Should().Be(dto.PunchTypeCode);

            var upd = new PunchTypeUpdateDto("UpdatedPunchType", true, true);
            var updated = await _svc.UpdateAsync(created.PunchTypeId, upd, 4, "update", default);
            updated.PunchTypeName.Should().Be("UpdatedPunchType");

            await _svc.DeleteAsync(created.PunchTypeId, 4, "delete", default);
            var after = await _svc.GetAsync(created.PunchTypeId, default);
            after!.IsActive.Should().BeFalse();
        }
    }
}
*/