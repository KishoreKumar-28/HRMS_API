using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    public class OffboardApprovalRepository : IOffboardApprovalRepository
    {
        private readonly HRMSDbContext _context;

        public OffboardApprovalRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public Task<OffboardApprovalDto> CreateOffboardApprovalAsync(OffboardApprovalDto employeeOffboardDto)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<OffboardApprovalDto>> GetAllAsync(long? offboardId, string? decision)
        {
            throw new NotImplementedException();
        }

        public Task<OffboardApprovalDto> GetByIdAsync(long approvalId)
        {
            throw new NotImplementedException();
        }

        public Task<OffboardApprovalDto> UpdateEmployeeApprovalAsync(OffboardApprovalDto employeeOffboardDto)
        {
            throw new NotImplementedException();
        }
    }
}
