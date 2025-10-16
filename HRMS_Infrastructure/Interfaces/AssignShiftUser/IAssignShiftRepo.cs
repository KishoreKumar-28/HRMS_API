using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.AssignShiftUser
{
    public interface IAssignShiftRepo
    {
        Task AddAssignShift(AssignShift entity, CancellationToken cancellationToken = default);

        Task UpdateAssignShift(AssignShift entity, CancellationToken cancellationToken = default);

        Task<AssignShift?> GetAssignShiftById(int assignShiftId, CancellationToken cancellationToken = default);
        Task<(IEnumerable<AssignShiftResponseDto> Data, int TotalCount)> GetAssignShiftsAsync(
            int? assignShiftId = null,
            string? searchTerm = null,
            int? employeeId = null,                  
            DateOnly? fromDate = null,
            DateOnly? toDate = null,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);



        Task DeleteAssignShift(AssignShift entity, CancellationToken cancellationToken = default);

        Task AddMultipleAssignShifts(IEnumerable<AssignShift> shifts, CancellationToken cancellationToken = default);

        Task UpdateMultipleAssignShifts(IEnumerable<AssignShift> shifts, CancellationToken cancellationToken = default);

        Task<bool> IsShiftAlreadyAssignedAsync(int userId, DateOnly shiftDate, CancellationToken cancellationToken = default);
    }
}
