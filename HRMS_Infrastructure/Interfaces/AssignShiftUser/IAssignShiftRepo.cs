using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.AssignShiftUser
{
    public interface IAssignShiftRepo
    {
        Task AddAssignShift(HRMS_Domain.Models.Entity.AssignShift entity, CancellationToken cancellationToken = default);
        Task UpdateAssignShift(HRMS_Domain.Models.Entity.AssignShift entity, CancellationToken cancellationToken = default);
        Task<HRMS_Domain.Models.Entity.AssignShift?> GetAssignShiftById(int assignShiftId, CancellationToken cancellationToken = default);
        Task<IEnumerable<HRMS_Domain.Models.Entity.AssignShift>> GetAssignShifts(CancellationToken cancellationToken = default);
        Task DeleteAssignShift(HRMS_Domain.Models.Entity.AssignShift entity, CancellationToken cancellationToken = default);
    }
}
