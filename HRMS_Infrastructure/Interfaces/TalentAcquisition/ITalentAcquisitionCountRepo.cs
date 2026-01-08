using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.TalentAcquisition
{
    public interface ITalentAcquisitionCountRepo
    {
        Task<int> GetCEOPendingMRFCountAsync(Guid companyId, CancellationToken ct);
        Task<int> GetHRAssignmentsCountAsync(int userId, CancellationToken ct);
        Task<int> GetHRAssignMRFCountAsync(Guid companyId,int userId,int branchId, CancellationToken ct);
        Task<int> GetInterviewPendingCountAsync(int userId, CancellationToken ct);
        Task<int> GetManagerCandidatePendingCountAsync(int userId, CancellationToken ct);
        Task<int> GetMRFPendingCountAsync(int userId, CancellationToken ct);
    }
}
