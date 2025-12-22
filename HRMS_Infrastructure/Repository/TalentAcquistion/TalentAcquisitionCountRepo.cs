using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.TalentAcquistion
{
    public class TalentAcquisitionCountRepo:ITalentAcquisitionCountRepo
    {
        private readonly HRMSDbContext _context;
        private readonly IStatusRepository _statusRepository;
        public TalentAcquisitionCountRepo(HRMSDbContext context, IStatusRepository statusRepository)
        {
            _context = context;
            _statusRepository = statusRepository;
        }

        public async Task<int> GetMRFPendingCountAsync(int userId, CancellationToken ct)
        {
            var status =await _statusRepository.GetStatusByAction(StatusConstants.Pending, ct);
            int statusId = status?.StatusId ?? throw new Exception("Pending status not found in the system.");
            var count = await _context.CandidateScreenings
                .Include(s => s.Mrf)
                .Where(m => m.Mrf.CreatedBy == userId && m.StatusId == statusId)
                .CountAsync(ct);
            return count;
        }

        public async Task<int> GetInterviewPendingCountAsync(int userId, CancellationToken ct)
        {
            var status = await _statusRepository.GetStatusByAction(StatusConstants.Initiate, ct);
            int statusId = status?.StatusId ?? throw new Exception("Initiate status not found in the system.");
            var count = await _context.Interviews
                .Include(s => s.CandidateScreening)
                .ThenInclude(cs => cs.Mrf)
                .Where(i => i.PrimaryInterviewer == userId && i.StatusId == statusId)
                .CountAsync(ct);
            return count;
        }
    }
}
