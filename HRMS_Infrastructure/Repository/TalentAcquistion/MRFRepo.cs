using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OpenXmlPowerTools;
using System.Linq;

namespace HRMS_Infrastructure.Repository.MRF
{
    public class MrfMasterRepository : IMRFRepo
    {
        private readonly HRMSDbContext _context;
        private readonly PermissionSettings _permissions;
        private readonly IStatusRepository _statusRepository;
        public MrfMasterRepository(HRMSDbContext context, IOptions<PermissionSettings> permissionSettings,IStatusRepository statusRepository)
        {
            _context = context;
            _permissions = permissionSettings?.Value ?? throw new ArgumentNullException(nameof(permissionSettings));
            _statusRepository= statusRepository;
        }
        public async Task<User?> GetCeoUserAsync(Guid companyId, CancellationToken ct = default)
        {
            return await _context.Users
                .Include(u => u.Role)
                .Where(u => u.IsActive==true
                            && u.Role.RoleName.ToLower() == ManagementRoleConstants.CEORole.ToLower()
                            && u.CompanyId == companyId) 
                .FirstOrDefaultAsync(ct);
        }
        public async Task<string> GetUserNameByIdAsync(int userId, CancellationToken ct)
        {
            return await _context.Users
                .Where(u => u.UserId == userId)
                .Select(u => u.UserName)
                .FirstOrDefaultAsync(ct) ?? string.Empty;
        }

        public async Task<(IEnumerable<Mrfmaster>, int)> GetMrfStatusSummaryAsync(
            int? mrfId,
            bool? isActive,
            int pageNo,
            int pageSize,
            int loggedInUserId,
            string? searchText,
            CancellationToken ct)
        {
            var query = _context.Mrfmasters
                .Include(m => m.CreatedByNavigation)
                .Include(m => m.EditedByNavigation)
                .Include(m => m.RequestedByNavigation)
                .Include(m => m.MrfstatusHistories)
                    .ThenInclude(h => h.ApprovedByNavigation)
                        .ThenInclude(u => u.Role).ThenInclude(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
                .Include(m => m.MrfstatusHistories)
                    .ThenInclude(h => h.Status)
                .Include(m => m.CandidateScreenings)
                    .ThenInclude(c => c.Interviews)
                        .ThenInclude(i => i.Status)
                .Include(m => m.CandidateScreenings)
                    .ThenInclude(c => c.Interviews)
                        .ThenInclude(i => i.InterviewMode)
                .Include(m => m.CandidateScreenings)
                    .ThenInclude(c => c.Interviews)
                        .ThenInclude(i => i.PrimaryInterviewerNavigation)
                .Include(m => m.CandidateScreenings)
                    .ThenInclude(c => c.Interviews)
                        .ThenInclude(i => i.SecondaryInterviewerNavigation)
                .Include(m => m.Hrallocations)
                    .ThenInclude(h => h.AllocatedToNavigation)
                // Newly added relationships
                .Include(m => m.Team)
                .Include(m => m.Branch)
                .Include(m => m.Company)
                .Include(m => m.Designation)
                .Include(m => m.Role)
                .Include(m => m.EmploymentType)
                .Include(m => m.ReportingManager)
                .Include(m => m.ExistingEmployee)
                .AsQueryable();

            query = query.Where(m => m.CreatedBy == loggedInUserId);

            if (isActive.HasValue)
                query = query.Where(m => m.IsActive == isActive.Value);

            if (mrfId.HasValue && mrfId > 0)
                query = query.Where(m => m.Mrfid == mrfId);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.Trim().ToLower();
                query = query.Where(m =>
                    m.PositionName.ToLower().Contains(searchText) ||
                    m.MrfNumber.ToLower().Contains(searchText) ||
                    m.Justification.ToLower().Contains(searchText)
                );
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(m => m.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }





        public async Task<string?> GetUserRoleNameAsync(int userId, CancellationToken ct)
        {
            return await _context.Users
                .Include(u => u.Role)
                .Where(u => u.UserId == userId)
                .Select(u => u.Role.RoleName)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<int?> GetUserRoleIdAsync(int userId, CancellationToken ct)
        {
            return await _context.Users
                .Include(u => u.Role)
                .Where(u => u.UserId == userId)
                .Select(u => u.Role.RoleId)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<string?> GetHrManagerEmailAsync(Guid companyId, CancellationToken ct)
        {
            var email = await _context.Users
                .Where(u => u.CompanyId == companyId
                            && u.IsActive==true
                            && u.Role.RoleName == "HR Manager")
                .Select(u => u.Email)
                .FirstOrDefaultAsync(ct);

            Console.WriteLine($"[Repo] HR Manager Email Fetched: {email}");
            return email;
        }
        public async Task<int?> GetUserIdByEmailAsync(string email, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            return await _context.Users
                .Where(u => u.Email == email && u.IsActive==true)
                .Select(u => (int?)u.UserId)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<string> GetUserEmailByIdAsync(int userId, CancellationToken ct)
        {
            if (userId<=0)
                return "";

            return await _context.Users
                .Where(u => u.UserId == userId && u.IsActive == true)
                .Select(u => u.Email)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<Mrfmaster?> GetByIdAsync(int mrfId, CancellationToken ct)
        {
            return await _context.Mrfmasters
                .Include(m => m.CreatedByNavigation)
                .Include(m => m.EditedByNavigation)
                .FirstOrDefaultAsync(m => m.Mrfid == mrfId, ct);
        }
        public async Task SaveAsync(MrfstatusHistory entity, CancellationToken ct)
        {
            _context.MrfstatusHistories.Add(entity);
            await _context.SaveChangesAsync(ct);
        }
        public async Task<bool> HasUserAlreadyActedAsync(int mrfId, int approvedBy, CancellationToken ct = default)
        {
            return await _context.MrfstatusHistories
                .AnyAsync(h => h.Mrfid == mrfId && h.ApprovedBy == approvedBy && h.IsActive, ct);
        }

        public async Task<bool> HasUserAlreadyApproveRejectAsync(int mrfId, int approvedBy, CancellationToken ct = default)
        {
            var approveStatus = await _context.Statuses.Where(x => x.StatusAction == StatusConstants.Approved && x.IsActive == true).FirstOrDefaultAsync();
            var rejectStatus = await _context.Statuses.Where(x => x.StatusAction == StatusConstants.Rejected && x.IsActive == true).FirstOrDefaultAsync();
            return await _context.MrfstatusHistories
                .AnyAsync(h => h.Mrfid == mrfId && (h.StatusId == approveStatus.StatusId || h.StatusId== rejectStatus.StatusId) &&
                h.ApprovedBy == approvedBy && h.IsActive, ct);
        }

        public async Task SaveAsync(Mrfmaster entity, CancellationToken ct)
        {
            _context.Mrfmasters.Add(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Mrfmaster entity, CancellationToken ct)
        {
            _context.Mrfmasters.Update(entity);
            await _context.SaveChangesAsync(ct);
        }
        public async Task<bool> IsCeoApprovedAsync(int mrfId, CancellationToken ct)
        {
            var userMrf=await  _context.Mrfmasters.Where(x=>x.Mrfid==mrfId).FirstOrDefaultAsync();
            if (userMrf == null)
                return false;
            var ceoRoleId = await GetCEORoleIdsAsync((Guid)userMrf.CompanyId, ct);
            if (ceoRoleId == null || !ceoRoleId.Any())
                return false;
            return await _context.MrfstatusHistories
                .Include(h => h.ApprovedByNavigation)
                    .ThenInclude(u => u.Role)
                .AnyAsync(h =>
                    h.Mrfid == mrfId &&
                    h.IsActive &&  // check if the history record is active
                    h.ApprovedByNavigation != null &&
            h.ApprovedByNavigation.Role != null &&
            ceoRoleId.Contains(h.ApprovedByNavigation.Role.RoleId) &&     
                    h.Status.StatusAction == "Approved",
                    ct);
        }


        public async Task<PagedResult<Mrfmaster>> GetApprovedMrfByHrvpAndCeoAsync(
     Guid companyId,
     short? branchId,
     int? mrfId,
     int? statusId,
     string? searchText,
     int pageNo,
     int pageSize,
     CancellationToken ct = default)
        {
         
            var ceoRoleId = await GetCEORoleIdsAsync(companyId, ct);
            var hrRoleId = await GetHRRoleIdsAsync(companyId, ct);
                
            var query = _context.Mrfmasters
                .Include(m => m.RequestedByNavigation)
                .Include(m => m.CreatedByNavigation)
                .Include(m => m.EditedByNavigation)
                .Include(m => m.MrfstatusHistories)
                    .ThenInclude(h => h.Status)
                .Include(m => m.MrfstatusHistories)
                    .ThenInclude(h => h.ApprovedByNavigation)
                        .ThenInclude(u => u.Role)
                .Include(m => m.CandidateScreenings)
                    .ThenInclude(h => h.Status)
                .Include(m => m.Hrallocations)
                    .ThenInclude(a => a.AllocatedToNavigation)
                .Include(m => m.Hrallocations)
                    .ThenInclude(a => a.CreatedByNavigation)
                .Include(m => m.Hrallocations)
                    .ThenInclude(a => a.EditedByNavigation)

                // 🧩 New Includes for foreign keys
                .Include(m => m.Branch)                   // FK → BranchId
                .Include(m => m.Team)                     // FK → TeamId
                .Include(m => m.Designation)              // FK → DesignationId
                .Include(m => m.Role)                     // FK → RoleId (from Role table)
                .Include(m => m.ReportingManager) // FK → ReportingManagerId → User
                .Include(m => m.EmploymentType)           // FK → EmploymentId (EmploymentTypeId)
                .Include(m => m.ExistingEmployee) // FK → ExistingEmployeeId → User
                .Where(m =>
                    m.CompanyId == companyId &&
                    m.IsActive &&
                    m.MrfstatusHistories.Any(h =>
                        h.Status.StatusAction == "Approved" &&
                        h.ApprovedByNavigation != null &&
                       h.ApprovedByNavigation.Role != null &&
ceoRoleId.Contains(h.ApprovedByNavigation.Role.RoleId) &&
                        h.IsActive)
                );

            // 🔍 Filters
            if (branchId.HasValue)
                query = query.Where(m => m.BranchId == branchId.Value);

            if (mrfId.HasValue)
                query = query.Where(m => m.Mrfid == mrfId.Value);

            if (statusId.HasValue)
            {
                query = query.Where(m =>
                        m.MrfstatusHistories
                            .Where(h =>
                                h.ApprovedByNavigation != null &&
                                h.ApprovedByNavigation.Role != null &&
                                hrRoleId.Contains(h.ApprovedByNavigation.Role.RoleId) &&
                                h.IsActive)
                            .OrderByDescending(h => h.CreatedAt)
                            .Select(h => h.StatusId)
                            .FirstOrDefault() == statusId.Value);
            }

            // 🔍 Search by position, MRF number, or justification
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.Trim().ToLower();
                query = query.Where(m =>
                    m.PositionName.ToLower().Contains(searchText) ||
                    m.MrfNumber.ToLower().Contains(searchText) ||
                    m.Justification.ToLower().Contains(searchText));
            }

            var totalCount = await query.CountAsync(ct);

            var pagedData = await query
                .OrderByDescending(m => m.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<Mrfmaster>
            {
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize,
                Items = pagedData
            };
        }




        public async Task<PagedResult<Mrfmaster>> GetApprovedMrfByCeoAsync(
     Guid companyId,
     short? branchId,
     int? mrfId,
     int? statusId,
     string? searchText,
     int pageNo,
     int pageSize,
     CancellationToken ct = default)
        {
            var approvedStatus = await _statusRepository.GetStatusByAction(StatusConstants.Approved, ct);
            var rejectedStatus = await _statusRepository.GetStatusByAction(StatusConstants.Rejected, ct);
            var pendingStatus = await _statusRepository.GetStatusByAction(StatusConstants.Pending, ct);

            int? approvedStatusId = approvedStatus?.StatusId;
            int? rejectedStatusId = rejectedStatus?.StatusId;
            int? pendingStatusId = pendingStatus?.StatusId;
            var ceoRoleId = await GetCEORoleIdsAsync(companyId, ct);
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

          
            //if (branchId.HasValue)
            //    query = query.Where(m => m.BranchId == branchId.Value);

            if (mrfId.HasValue)
                query = query.Where(m => m.Mrfid == mrfId.Value);

            if (statusId.HasValue)
            {
                query = query
      .Include(m => m.MrfstatusHistories.Where(h => h.IsActive && h.StatusId == statusId.Value))
          .ThenInclude(h => h.Status);

               


                if (statusId == approvedStatusId || statusId == rejectedStatusId)
                {
                    query = query.Where(m =>
                        m.MrfstatusHistories
                            .Where(h =>
                                h.ApprovedByNavigation != null &&
                                h.ApprovedByNavigation.Role != null &&
                                ceoRoleId.Contains(h.ApprovedByNavigation.Role.RoleId) &&
                                h.IsActive)
                            .OrderByDescending(h => h.CreatedAt)
                            .Select(h => h.StatusId)
                            .FirstOrDefault() == statusId.Value);
                }
                else
                {
                    query = query.Where(m =>
     //// Latest CEO-approved status is NOT equal to the requested status
     //m.MrfstatusHistories
     //    .Where(h =>
     //        h.IsActive &&
     //        h.ApprovedByNavigation != null &&
     //        h.ApprovedByNavigation.Role != null &&
     //        ceoRoleId.Contains(h.ApprovedByNavigation.Role.RoleId))
     //    .OrderByDescending(h => h.CreatedAt)
     //    .Select(h => h.StatusId)
     //    .FirstOrDefault() != statusId.Value

     //||

     // OR there is no CEO-approved history at all
     !m.MrfstatusHistories.Any(h =>
         h.IsActive &&
         h.ApprovedByNavigation != null &&
         h.ApprovedByNavigation.Role != null &&
         ceoRoleId.Contains(h.ApprovedByNavigation.Role.RoleId))
 );
                }
            }


            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.Trim().ToLower();
                query = query.Where(m =>
                    m.PositionName.ToLower().Contains(searchText) ||
                    m.MrfNumber.ToLower().Contains(searchText) ||
                    m.Justification.ToLower().Contains(searchText));
            }

          
            var totalCount = await query.CountAsync(ct);

            var pagedData = await query
                .OrderByDescending(m => m.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<Mrfmaster>
            {
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize,
                Items = pagedData
            };
        }

        public async Task<IEnumerable<Mrfmaster>> GetAllMrfsWithStatusHistoriesAsync(CancellationToken ct = default)
        {
            return await _context.Mrfmasters
                .Include(m => m.RequestedByNavigation)
                .Include(m => m.CreatedByNavigation)
                .Include(m => m.EditedByNavigation)
                .Include(m => m.MrfstatusHistories)
                    .ThenInclude(h => h.ApprovedByNavigation)
                        .ThenInclude(u => u.Role)
                .Include(m => m.MrfstatusHistories)
                    .ThenInclude(h => h.Status)
                .ToListAsync(ct);
        }

        public async Task<IList<User>> GetHRUsersAsync(Guid companyId, CancellationToken ct = default)
        {
            //        var roles = await _context.Roles
            //.Include(r => r.RolePermissions)
            //    .ThenInclude(rp => rp.Permission)
            //.Where(r => r.RolePermissions
            //    .Any(rp => rp.Permission.PermissionName == _permissions.UserManagement.ManageHr) && r.CompanyId== companyId)
            //.ToListAsync(ct);


            return await _context.Users
        .AsNoTracking() // optional: remove if you need tracked entities
        .Include(u => u.Role)
            .ThenInclude(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
        .Where(u => u.CompanyId == companyId
                    && u.IsActive==true
                    && u.Role != null
                    && u.Role.RolePermissions.Any(rp => rp.Permission.PermissionName == _permissions.UserManagement.ManageHr))
        .ToListAsync(ct);
        }

        public async Task<List<short>> GetHRRoleIdsAsync(Guid companyId, CancellationToken ct = default)
        {
            return await _context.RolePermissions
                .AsNoTracking()
                .Include(rp => rp.Role)
                .Include(rp => rp.Permission)
                .Where(rp =>
                    rp.Role.CompanyId == companyId &&
                    rp.Permission.PermissionName == _permissions.UserManagement.ManageHr &&
                    rp.Role.IsActive &&
                    rp.Permission.IsActive)
                .Select(rp => rp.RoleId)
                .Distinct()
                .ToListAsync(ct);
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
    }
}
