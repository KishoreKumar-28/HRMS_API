using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces
{
    public interface IShiftChangeRequestRepo
    {
        Task AddAsync(ShiftChangeRequest entity, CancellationToken cancellationToken = default);
        Task<ShiftChangeRequest?> GetByIdAsync(int requestId, CancellationToken cancellationToken = default);
        Task UpdateAsync(ShiftChangeRequest entity, CancellationToken cancellationToken = default);
        Task<IEnumerable<ShiftChangeRequest>> GetRequestsByUserIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<ShiftChangeRequest>> GetRequestsByManagerIdAsync(int managerId, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(int assignShiftId, DateOnly shiftDate, CancellationToken cancellationToken = default);

        Task UpdateAssignShiftAsync(int requestId, int currentUserId, CancellationToken cancellationToken = default);
    }
}
