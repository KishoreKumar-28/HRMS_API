using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Infrastructure.Interfaces.OnboardingMangement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.OnboardingManagement
{
    public class OnboardingManagerRepository : IOnboardingManagerRepository
    {
        private readonly HRMSDbContext _context;

        public OnboardingManagerRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<CandidateMrfDto>> GetAllCandidatesForOnboardingAsync()
        {
            var candidateMrfList = new List<CandidateMrfDto>();

            var approvedPreofferApprovals = await _context.PreofferApprovals
                .Include(pa => pa.Status)
                .Include(pa => pa.PreofferEmpDoc)
                    .ThenInclude(doc => doc.User)
                .Where(pa => pa.Status.StatusAction == "Approved")
                .ToListAsync();

            foreach (var approval in approvedPreofferApprovals)
            {
                var tempUser = approval.PreofferEmpDoc.User;
                if (tempUser == null) continue;

                var candidateId = tempUser.CandidateId;
                var candidateScreening = await _context.CandidateScreenings
                    .Include(cs => cs.Mrf)
                    .FirstOrDefaultAsync(cs => cs.CandidateId == candidateId);

                if (candidateScreening == null) continue;

                var mrf = candidateScreening.Mrf;
                if (mrf == null) continue;

                candidateMrfList.Add(new CandidateMrfDto
                {
                    MrfId = mrf.Mrfid.ToString(),
                    Position = mrf.PositionName,
                    HubLocation = mrf.Location,
                    CandidateId = candidateScreening.CandidateId.ToString(),
                    CandidateName = candidateScreening.CandidateName
                });
            }

            return candidateMrfList;
        }
    }
}
