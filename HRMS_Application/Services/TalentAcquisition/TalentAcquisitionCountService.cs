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
            return new MRFPendingCountDto() { MRFPendingCount = await _talentAcquisitionCountRepo.GetMRFPendingCountAsync(userId, ct) }; 
        }
        public async Task<InterviewPendingCountDto> GetInterviewPendingCountAsync(int userId, CancellationToken ct)
        {
            return new InterviewPendingCountDto() { InterviewPendingCount = await _talentAcquisitionCountRepo.GetInterviewPendingCountAsync(userId, ct) };
        }
    }
}
