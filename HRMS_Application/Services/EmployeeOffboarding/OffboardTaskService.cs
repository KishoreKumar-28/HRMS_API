using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    /// <inheritdoc />
    public sealed class OffboardTaskService : IOffboardTaskService
    {
        private readonly IOffboardTaskRepository _offboardTaskRepository;

        public OffboardTaskService(IOffboardTaskRepository offboardTaskRepository)
        {
            _offboardTaskRepository = offboardTaskRepository ?? throw new ArgumentNullException(nameof(offboardTaskRepository));
        }

        public async Task<OffboardTaskDto> CreateOffboardTaskAsync(OffboardTaskDto task)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));
            if (task.OffboardId <= 0) throw new ArgumentException("OffboardId must be valid.");
            if (string.IsNullOrWhiteSpace(task.TaskType)) throw new ArgumentException("TaskType is required.");
            if (task.AssignedBy <= 0) throw new ArgumentException("AssignedBy must be valid.");
            if (task.AssignedTo <= 0) throw new ArgumentException("AssignedTo must be valid.");
            if (task.DueDate == default) throw new ArgumentException("DueDate is required.");
            if (task.CreatedBy <= 0) throw new ArgumentException("CreatedBy must be valid.");
            return await _offboardTaskRepository.CreateOffboardTaskAsync(task);
        }

        public async Task<bool> DeleteOffboardTaskAsync(int taskId)
        {
            if (taskId <= 0) throw new ArgumentException("TaskId must be valid.");
            return await _offboardTaskRepository.DeleteOffboardTaskAsync(taskId);
        }

        public async Task<OffboardTaskDto> GetOffboardTaskByIdAsync(int taskId)
        {
            if (taskId <= 0) throw new ArgumentException("TaskId must be valid.");
            return await _offboardTaskRepository.GetOffboardTaskByIdAsync(taskId);
        }

        public async Task<IEnumerable<OffboardTaskDto>> GetTasksAsync(int? employeeId = null, long? offboardId = null, bool? status = null)
        {
            if (employeeId.HasValue && employeeId.Value <= 0) throw new ArgumentException("EmployeeId must be valid.");
            if (offboardId.HasValue && offboardId.Value <= 0) throw new ArgumentException("OffboardId must be valid.");
            return await _offboardTaskRepository.GetTasksAsync(employeeId, offboardId, status);
        }

        public async Task<OffboardTaskDto> UpdateOffboardTaskAsync(OffboardTaskDto task)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));
            if (task.TaskId <= 0) throw new ArgumentException("TaskId must be valid.");
            if (task.OffboardId <= 0) throw new ArgumentException("OffboardId must be valid.");
            if (string.IsNullOrWhiteSpace(task.TaskType)) throw new ArgumentException("TaskType is required.");
            if (task.AssignedBy <= 0) throw new ArgumentException("AssignedBy must be valid.");
            if (task.AssignedTo <= 0) throw new ArgumentException("AssignedTo must be valid.");
            if (task.DueDate == default) throw new ArgumentException("DueDate is required.");
            if (task.EditedBy == null || task.EditedBy <= 0) throw new ArgumentException("EditedBy must be valid.");
            return await _offboardTaskRepository.UpdateOffboardTaskAsync(task);
        }
    }
}
