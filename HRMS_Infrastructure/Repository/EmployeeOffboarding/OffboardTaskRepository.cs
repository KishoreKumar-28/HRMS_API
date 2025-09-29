using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    public class OffboardTaskRepository : IOffboardTaskRepository
    {
        private readonly HRMSDbContext _context;

        public OffboardTaskRepository(HRMSDbContext context)
        {
            _context = context;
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
