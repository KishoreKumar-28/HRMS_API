using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.TalentAcquisition
{
    public class TalentAcquisitionCountService:ITalentAcquisitionCountService
    {
        private readonly ITalentAcquisitionCountRepo _talentAcquisitionCountRepo;
        public TalentAcquisitionCountService(ITalentAcquisitionCountRepo talentAcquisitionCountRepo)
        {
            _talentAcquisitionCountRepo = talentAcquisitionCountRepo;
        }

        public async Task<MRFPendingCountDto> GetMRFPendingCountAsync(int userId, CancellationToken ct)
        {
            return new MRFPendingCountDto() { Count = await _talentAcquisitionCountRepo.GetMRFPendingCountAsync(userId, ct) }; 
        }
        public async Task<InterviewPendingCountDto> GetInterviewPendingCountAsync(int userId, CancellationToken ct)
        {
            return new InterviewPendingCountDto() { Count = await _talentAcquisitionCountRepo.GetInterviewPendingCountAsync(userId, ct) };
        }
        public async Task<CEOPendingMRFCountDto> GetCEOPendingMRFCountAsync(Guid companyId, CancellationToken ct)
        {
            return new CEOPendingMRFCountDto() { Count = await _talentAcquisitionCountRepo.GetCEOPendingMRFCountAsync(companyId, ct) };
        }
        public async Task<HRAssignMRFCountDto> GetHRAssignMRFCountAsync(Guid companyId,int userId,int branchId, CancellationToken ct)
        {
            return new HRAssignMRFCountDto() { Count = await _talentAcquisitionCountRepo.GetHRAssignMRFCountAsync(companyId, userId,branchId, ct) };
        }
        public async Task<HRAssignmentsCountDto> GetHRAssignmentsCountAsync(int userId, CancellationToken ct)
        {
            return new HRAssignmentsCountDto() { Count = await _talentAcquisitionCountRepo.GetHRAssignmentsCountAsync(userId, ct) };
        }
        public async Task<ManagerCandidatePendingCountDto> GetManagerCandidatePendingCountAsync(int userId, CancellationToken ct)
        {
            return new ManagerCandidatePendingCountDto() { Count = await _talentAcquisitionCountRepo.GetManagerCandidatePendingCountAsync(userId, ct) };
        }
    }
}
