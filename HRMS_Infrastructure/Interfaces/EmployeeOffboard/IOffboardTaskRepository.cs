using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboard
{
    public interface IOffboardTaskRepository
    {
        Task<OffboardTaskDto> CreateOffboardTaskAsync(OffboardTaskDto task);
        Task<OffboardTaskDto> GetOffboardTaskByIdAsync(int taskId);
        Task<OffboardTaskDto> UpdateOffboardTaskAsync(OffboardTaskDto task);
        Task<bool> DeleteOffboardTaskAsync(int taskId);
        Task<IEnumerable<OffboardTaskDto>> GetTasksAsync(int? employeeId = null, long? offboardId = null, string? status = null);
    }
}
