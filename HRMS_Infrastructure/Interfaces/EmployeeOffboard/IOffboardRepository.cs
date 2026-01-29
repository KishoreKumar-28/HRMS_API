using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboarding
{
    public interface IOffboardRepository
    {
        Task<EmployeeOffboardDto> GetByIdAsync(long offboardId);
        Task<IEnumerable<EmployeeOffboardDto>> GetAllAsync(int? empId, string? state);
        Task<EmployeeOffboardDto> CreateEmployeeOffboardAsync(EmployeeOffboardDto employeeOffboardDto);
        Task<EmployeeOffboardDto> UpdateEmployeeOffboardAsync(EmployeeOffboardDto employeeOffboardDto);
        Task<int?> GetEmployeeReportingManagerIdAsync(int empId);
        Task<int?> GetEmployeeHrIdAsync(int empId);
        Task<EmployeeOffboardDto> CreateOffboardWithApprovalsAtomicallyAsync(EmployeeOffboardDto employeeOffboardDto, int reportingManagerId, int hrId, int createdBy, string approvalType = HRMS_Domain.Constants.OffboardConstants.ApprovalTypeOffboard);
    }
}

