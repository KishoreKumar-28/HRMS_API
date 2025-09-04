using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Infrastructure.Interfaces.LeaveManagement;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeaveTypeService : ILeaveTypeService
    {
        private readonly ILeaveTypeRepository _repository;

        public LeaveTypeService(ILeaveTypeRepository repository)
        {
            _repository = repository;
        }

        public Task<bool> CreateLeaveTypeAsync(LeaveTypesDto leaveTypeDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteLeaveTypeAsync(int leaveTypeId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<LeaveTypesDto>> GetAllLeaveTypesAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<LeaveTypesDto>> GetLeaveTypesAsync(int? leaveTypeId = null)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateLeaveTypeAsync(LeaveTypesDto leaveTypeDto)
        {
            throw new NotImplementedException();
        }
    }
}
