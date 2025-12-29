using HRMS_Domain.Models.DTOs.TalentAcquisition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.TalentAcquisition
{
    public interface ITalentAcquisitionCountService
    {
        
        Task<MRFPendingCountDto> GetMRFPendingCountAsync(int userId, CancellationToken ct);
        Task<InterviewPendingCountDto> GetInterviewPendingCountAsync(int userId, CancellationToken ct);
        Task<CEOPendingMRFCountDto> GetCEOPendingMRFCountAsync(Guid companyId, CancellationToken ct);
        Task<HRAssignMRFCountDto> GetHRAssignMRFCountAsync(Guid companyId, int userId,int branchId, CancellationToken ct);
        Task<HRAssignmentsCountDto> GetHRAssignmentsCountAsync(int userId, CancellationToken ct);
        Task<ManagerCandidatePendingCountDto> GetManagerCandidatePendingCountAsync(int userId, CancellationToken ct);
    }
}
