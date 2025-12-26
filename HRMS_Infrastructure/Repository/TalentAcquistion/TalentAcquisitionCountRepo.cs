using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OpenXmlPowerTools;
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
        private readonly PermissionSettings _permissions;
        public TalentAcquisitionCountRepo(HRMSDbContext context, IStatusRepository statusRepository, IOptions<PermissionSettings> permissionSettings)
        {
            _context = context;
            _statusRepository = statusRepository;
            _permissions = permissionSettings?.Value ?? throw new ArgumentNullException(nameof(permissionSettings));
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
                .Where(i => (i.PrimaryInterviewer == userId || i.SecondaryInterviewer==userId) && i.StatusId == statusId)
                .CountAsync(ct);
            return count;
        }

        public async Task<int> GetCEOPendingMRFCountAsync(Guid companyId, CancellationToken ct)
        {
            // Get statusId first
            var status = await _statusRepository.GetStatusByAction(StatusConstants.Pending, ct);
            int statusId = status?.StatusId ?? throw new Exception("Pending status not found in the system.");

            // Count only pending MRFs for this company
            var count = await _context.MrfstatusHistories
                .Where(m => m.ApprovedBy== null &&
                    m.IsActive &&
                    m.StatusId == statusId &&
                    m.Mrf.CompanyId == companyId)
                .Select(m => m.Mrfid)       // avoid duplicate history rows
                .Distinct()                 // ensure one MRF counted only once
                .CountAsync(ct);

            return count;
        }

        public async Task<int> GetHRAssignMRFCountAsync(
    Guid companyId,
    int userId,
    CancellationToken ct)
        {
            var status = await _statusRepository.GetStatusByAction(StatusConstants.Approved, ct);
            int statusId = status?.StatusId
                ?? throw new Exception("Approved status not found.");

            var ceoRoleIds = await GetCEORoleIdsAsync(companyId, ct);

            // STEP 1: Get latest status per MRF (SQL-safe)
            var latestStatuses = await _context.MrfstatusHistories
                .Where(m => m.Mrf.CompanyId == companyId
                            && m.Mrf.CreatedBy == userId)
                .GroupBy(m => m.Mrfid)
                .Select(g => g.Max(x => x.CreatedAt))
                .ToListAsync(ct);

            // STEP 2: Count matching latest records
            var count = await _context.MrfstatusHistories
                .Where(m => latestStatuses.Contains(m.CreatedAt))
                .Where(m => m.StatusId == statusId)
                .Where(m => m.ApprovedByNavigation != null
                            && m.ApprovedByNavigation.Role != null
                            && ceoRoleIds.Contains(m.ApprovedByNavigation.Role.RoleId))
                .Select(m => m.Mrfid)
                .Distinct()
                .CountAsync(ct);

            return count;
        }


        public async Task<List<short>> GetCEORoleIdsAsync(Guid companyId, CancellationToken ct = default)
        {
            return await _context.RolePermissions
                .AsNoTracking()
                .Include(rp => rp.Role)
                .Include(rp => rp.Permission)
                .Where(rp =>
                    rp.Role.CompanyId == companyId &&
                    rp.Permission.PermissionName == _permissions.MRFPermissions.MRFApprove &&
                    rp.Role.IsActive &&
                    rp.Permission.IsActive)
                .Select(rp => rp.RoleId)
                .Distinct()
                .ToListAsync(ct);
        }

        public async Task<int> GetHRAssignmentsCountAsync(int userId, CancellationToken ct)
        {
            var count = await _context.Hrallocations
                .Where(h => h.AllocatedTo == userId && h.IsActive)
                .Where(h => !_context.CandidateScreenings
                    .Any(cs => cs.Mrfid == h.Mrfid))
                .Select(h => h.Mrfid)
                .Distinct()
                .CountAsync(ct);

            return count;
        }

        public async Task<int> GetManagerCandidatePendingCountAsync(int userId, CancellationToken ct)
        {
            var status = await _statusRepository.GetStatusByAction(StatusConstants.Pending, ct);
            int statusId = status?.StatusId ?? throw new Exception("Pending status not found in the system.");
            var count = await _context.CandidateScreenings
                .Include(s => s.Mrf)
                .Where(m => m.Mrf.CreatedBy == userId && m.StatusId == statusId)
                .CountAsync(ct);
            return count;
        }
    }
}
