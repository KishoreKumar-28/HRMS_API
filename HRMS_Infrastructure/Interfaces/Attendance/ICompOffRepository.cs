using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface ICompOffRepository
    {
        Task<CompOffMaster> CreateAsync(CompOffMaster entity, string reason, int createdBy, CancellationToken ct = default);
        Task<List<CompOffDetailsDto>> GetByUserAsync(int userId, CancellationToken ct = default);
        Task<List<CompOffDetailsDto>> GetPendingForReviewerAsync(int reviewerId, CancellationToken ct = default);
        Task<CompOffMaster?> GetByUserAndDateAsync(int userId, DateOnly workDate, CancellationToken ct = default);
        Task ApproveAsync(long id, string reason, int approvedBy, CancellationToken ct = default);
        Task RejectAsync(long id, string reason, int rejectedBy, CancellationToken ct = default);
        Task<Shift?> GetShiftForDateAsync(int userId, DateOnly date, CancellationToken ct = default);
        Task<int> GetStatusIdByCodeAsync(string statusCode, CancellationToken ct = default);
    }
}
