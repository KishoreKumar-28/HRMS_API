using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.AssignShiftUser
{
    public interface IAssignShiftRepo
    {
        Task AddAssignShift(AssignShift entity, CancellationToken cancellationToken = default);

        Task UpdateAssignShift(AssignShift entity, CancellationToken cancellationToken = default);

        Task<AssignShift?> GetAssignShiftById(int assignShiftId, CancellationToken cancellationToken = default);

        Task<IEnumerable<AssignShift>> GetAssignShifts(CancellationToken cancellationToken = default);

        Task DeleteAssignShift(AssignShift entity, CancellationToken cancellationToken = default);

        Task AddMultipleAssignShifts(IEnumerable<AssignShift> shifts, CancellationToken cancellationToken = default);

         //✅ Add this to update ReasonId after audit logs
        Task UpdateMultipleAssignShifts(IEnumerable<AssignShift> shifts, CancellationToken cancellationToken = default);
    }
}
