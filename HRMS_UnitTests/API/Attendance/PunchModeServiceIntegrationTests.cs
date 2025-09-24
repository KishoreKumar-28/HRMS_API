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
    public class PunchModeServiceIntegrationTests : IClassFixture<TestDbFixture>
    {
        private readonly PunchModeService _svc;

        public PunchModeServiceIntegrationTests(TestDbFixture f)
        {
            var db = f.CreateContext();
            var repo = new PunchModeRepository(db);
            var audit = new AuditRepository(db);
            _svc = new PunchModeService(repo, audit, db);
        }

        [Fact]
        public async Task CreateReadUpdateDelete_ShouldPass()
        {
            var dto = new PunchModeCreateDto($"PM_{Guid.NewGuid():N}", "PunchMode", true);
            var created = await _svc.CreateAsync(dto, 4, "create", default);

            var got = await _svc.GetAsync(created.PunchModeId, default);
            got!.PunchModeCode.Should().Be(dto.PunchModeCode);

            var upd = new PunchModeUpdateDto("UpdatedMode", true);
            var updated = await _svc.UpdateAsync(created.PunchModeId, upd, 4, "update", default);
            updated.PunchModeName.Should().Be("UpdatedMode");

            await _svc.DeleteAsync(created.PunchModeId, 4, "delete", default);
            var after = await _svc.GetAsync(created.PunchModeId, default);
            after!.IsActive.Should().BeFalse();
        }
    }
}
