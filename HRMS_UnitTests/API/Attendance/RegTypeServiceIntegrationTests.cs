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
    public class RegTypeServiceIntegrationTests : IClassFixture<TestDbFixture>
    {
        private readonly RegTypeService _svc;

        public RegTypeServiceIntegrationTests(TestDbFixture f)
        {
            var db = f.CreateContext();
            var repo = new RegTypeRepository(db);
            var audit = new AuditRepository(db);
            _svc = new RegTypeService(repo, audit, db);
        }

        [Fact]
        public async Task CreateReadUpdateDelete_ShouldPass()
        {
            var dto = new RegTypeCreateDto("REG_TYPE_" + Guid.NewGuid().ToString("N").Substring(0, 8), "Test Type", true, true);
            var created = await _svc.CreateAsync(dto, 4, "create", default);

            var got = await _svc.GetAsync(created.RegularizationTypeId, default);
            got!.RegularizationTypeCode.Should().Be(dto.RegularizationTypeCode);

            var upd = new RegTypeUpdateDto("UpdatedRegType", true, true);
            var updated = await _svc.UpdateAsync(created.RegularizationTypeId, upd, 4, "update", default);
            updated.RegularizationTypeName.Should().Be("UpdatedRegType");

            await _svc.DeleteAsync(created.RegularizationTypeId, 4, "delete", default);
            var after = await _svc.GetAsync(created.RegularizationTypeId, default);
            after!.IsActive.Should().BeFalse();
        }
    }
}
