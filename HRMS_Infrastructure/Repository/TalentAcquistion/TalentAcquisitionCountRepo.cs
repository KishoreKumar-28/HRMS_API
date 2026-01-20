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

        //public async Task<int> GetCEOPendingMRFCountAsync(Guid companyId, CancellationToken ct)
        //{
        //    // Get statusId first
        //    var status = await _statusRepository.GetStatusByAction(StatusConstants.Pending, ct);
        //    int statusId = status?.StatusId ?? throw new Exception("Pending status not found in the system.");

        //    // Count only pending MRFs for this company
        //    var count = await _context.MrfstatusHistories
        //        .Where(m => m.ApprovedBy== null &&
        //            m.IsActive &&
        //            m.StatusId == statusId &&
        //            m.Mrf.CompanyId == companyId)
        //        .Select(m => m.Mrfid)       // avoid duplicate history rows
        //        .Distinct()                 // ensure one MRF counted only once
        //        .CountAsync(ct);

        //    return count;
        //}

        public async Task<int> GetCEOPendingMRFCountAsync(
    Guid companyId,
    CancellationToken ct)
        {
            var pendingStatus = await _statusRepository
                .GetStatusByAction(StatusConstants.Pending, ct)
                ?? throw new Exception("Pending status not found.");

            var query = _context.Mrfmasters
                .Include(m => m.RequestedByNavigation)
                .Include(m => m.CreatedByNavigation)
                .Include(m => m.EditedByNavigation)
                .Include(m => m.Branch)
                .Include(m => m.Team)
                .Include(m => m.Designation)
                .Include(m => m.Role)
                .Include(m => m.EmploymentType)
                .Include(m => m.ReportingManager)
                .Include(m => m.ExistingEmployee)
                .Include(m => m.Hrallocations)
                    .ThenInclude(a => a.AllocatedToNavigation)
                .Include(m => m.Hrallocations)
                    .ThenInclude(a => a.CreatedByNavigation)
                .Include(m => m.Hrallocations)
                    .ThenInclude(a => a.EditedByNavigation)
                .Include(m => m.CandidateScreenings)
                .Include(m => m.MrfstatusHistories)
                    .ThenInclude(h => h.Status)
                .Include(m => m.MrfstatusHistories)
                    .ThenInclude(h => h.ApprovedByNavigation)
                        .ThenInclude(u => u.Role)
                .Where(m => m.CompanyId == companyId && m.IsActive);
            query = query.Where(m =>
                       m.MrfstatusHistories.Any(h =>
                           h.IsActive &&
                           h.StatusId == pendingStatus.StatusId &&
                           h.ApprovedBy == null &&
                           !_context.MrfstatusHistories.Any(h2 =>
                               h2.Mrfid == h.Mrfid &&
                               h2.CreatedAt > h.CreatedAt)
                       ));
            var count = await query.CountAsync(ct);
            return count;
        }



        //    public async Task<int> GetHRAssignMRFCountAsync(
        //Guid companyId,
        //int userId, int branchId,
        //CancellationToken ct)
        //    {
        //        var status = await _statusRepository
        //            .GetStatusByAction(StatusConstants.Approved, ct)
        //            ?? throw new Exception("Approved status not found.");

        //        var ceoRoleIds = await GetCEORoleIdsAsync(companyId, ct);
        //        var hrRoleIds = await GetHRRoleIdsAsync(companyId, ct);
        //        // STEP 1: get latest status per MRF (scalar projection only)
        //        var latestStatusIds = _context.MrfstatusHistories
        //            .Where(m =>
        //                m.Mrf.CompanyId == companyId && m.Mrf.CreatedByNavigation.BranchId == branchId)
        //            .GroupBy(m => m.Mrfid)
        //            .Select(g => g
        //                .OrderByDescending(x => x.CreatedAt)
        //                .Select(x => x.HistoryId)
        //                .First());

        //        // STEP 2: filter latest records only
        //        var count = await _context.MrfstatusHistories
        //            .Where(m => latestStatusIds.Contains(m.HistoryId))
        //            .Where(m => m.Mrf.CompanyId == companyId && m.Mrf.CreatedByNavigation.BranchId == branchId &&
        //                m.StatusId == status.StatusId &&
        //                m.ApprovedBy != null &&
        //                ceoRoleIds.Contains(
        //                    m.ApprovedByNavigation.Role.RoleId
        //                ) &&
        //                    !hrRoleIds.Contains(m.ApprovedByNavigation.Role.RoleId))
        //            .CountAsync(ct);

        //        return count;
        //    }

        //    public async Task<int> GetHRAssignMRFCountAsync(
        //Guid companyId,
        //int userId,
        //int branchId,
        //CancellationToken ct)
        //    {
        //        var approvedStatus = await _statusRepository
        //            .GetStatusByAction(StatusConstants.Approved, ct)
        //            ?? throw new Exception("Approved status not found.");

        //        var ceoRoleIds = await GetCEORoleIdsAsync(companyId, ct);

        //        var count = await _context.MrfstatusHistories
        //            .Where(h =>
        //                h.IsActive &&
        //                h.Mrf.CompanyId == companyId &&
        //                h.Mrf.CreatedByNavigation.BranchId == branchId &&
        //                h.StatusId == approvedStatus.StatusId &&
        //                h.ApprovedBy != null &&
        //                h.ApprovedByNavigation != null &&
        //                h.ApprovedByNavigation.Role != null &&
        //                ceoRoleIds.Contains(h.ApprovedByNavigation.Role.RoleId) &&
        //                !_context.MrfstatusHistories.Any(h2 =>
        //                    h2.Mrfid == h.Mrfid &&
        //                    h2.CreatedAt > h.CreatedAt))
        //            .Select(h => h.Mrfid)
        //            .Distinct()
        //            .CountAsync(ct);

        //        return count;
        //    }

        public async Task<int> GetHRAssignMRFCountAsync(
    Guid companyId, int userId,
    int branchId,
    CancellationToken ct)
        {
            var approvedStatus = await _statusRepository
                .GetStatusByAction(StatusConstants.Approved, ct)
                ?? throw new Exception("Approved status not found.");

            var ceoRoleIds = await GetCEORoleIdsAsync(companyId, ct);

            var count = await _context.MrfstatusHistories
                .Where(h =>
                    h.IsActive &&
                    h.Mrf.IsActive &&
                    h.Mrf.CompanyId == companyId &&
                    h.Mrf.BranchId == branchId &&
                    h.StatusId == approvedStatus.StatusId &&
                    h.ApprovedBy != null &&
                    h.ApprovedByNavigation != null &&
                    h.ApprovedByNavigation.Role != null &&
                    ceoRoleIds.Contains(h.ApprovedByNavigation.Role.RoleId) &&

                    // CRITICAL CONDITION
                    !_context.MrfstatusHistories.Any(h2 =>
                        h2.Mrfid == h.Mrfid &&
                        h2.CreatedAt > h.CreatedAt)
                )
                .Select(h => h.Mrfid)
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
            var status = await _statusRepository.GetStatusByAction(StatusConstants.Rejected, ct);
            int statusId = status?.StatusId ?? throw new Exception("Rejected status not found in the system.");
            var count = await _context.Hrallocations
                .Where(h => h.AllocatedTo == userId && h.IsActive)
                .Where(h => !_context.CandidateScreenings
                    .Any(cs => cs.Mrfid == h.Mrfid && cs.IsActive && cs.IsAddCandidate == true && cs.StatusId != statusId))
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
        public async Task<List<short>> GetHRRoleIdsAsync(Guid companyId, CancellationToken ct = default)
        {
            return await _context.RolePermissions
                .AsNoTracking()
                .Include(rp => rp.Role)
                .Include(rp => rp.Permission)
                .Where(rp =>
                    rp.Role.CompanyId == companyId &&
                    rp.Permission.PermissionName == PermissionConstants.UserManagement.UserCreate &&
                    rp.Role.IsActive &&
                    rp.Permission.IsActive)
                .Select(rp => rp.RoleId)
                .Distinct()
                .ToListAsync(ct);
        }
    }
}
