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
        Task<List<CompOffMaster>> GetByUserAsync(int userId, CancellationToken ct = default);
        Task<List<CompOffMaster>> GetPendingForReviewerAsync(int reviewerId, CancellationToken ct = default);
        Task<CompOffMaster?> GetByIdAsync(long id, CancellationToken ct = default);
        Task ApproveAsync(long id, string reason, int approvedBy, CancellationToken ct = default);
        Task RejectAsync(long id, string reason, int rejectedBy, CancellationToken ct = default);
        Task<CompOffMaster?> GetByUserAndDateAsync(int userId, DateOnly workDate, CancellationToken ct = default);
    }
}
