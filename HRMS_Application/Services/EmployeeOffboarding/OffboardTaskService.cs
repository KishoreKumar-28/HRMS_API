using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    public class OffboardTaskService : IOffboardTaskService
    {
        private readonly IOffboardTaskRepository _offboardTaskRepository;

        public OffboardTaskService(IOffboardTaskRepository offboardTaskRepository)
        {
            _offboardTaskRepository = offboardTaskRepository;
        }

        public async Task<OffboardTaskDto> CreateOffboardTaskAsync(OffboardTaskDto task)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteOffboardTaskAsync(int taskId)
        {
            throw new NotImplementedException();
        }

        public async Task<OffboardTaskDto> GetOffboardTaskByIdAsync(int taskId)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<OffboardTaskDto>> GetTasksAsync(int? employeeId = null, long? offboardId = null, string? status = null)
        {
            throw new NotImplementedException();
        }

        public async Task<OffboardTaskDto> UpdateOffboardTaskAsync(OffboardTaskDto task)
        {
            throw new NotImplementedException();
        }
    }
}
