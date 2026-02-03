using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OpenXmlPowerTools;
using SendGrid.Helpers.Mail;
using System.Threading;

namespace HRMS_Infrastructure.Repository.TalentAcquistion
{
    public class CandidateScreeningRepo : ICandidateScreeningRepo
    {
        private readonly HRMSDbContext _dbContext;
        private readonly PermissionSettings _permissions;
        public CandidateScreeningRepo(HRMSDbContext dbContext, IOptions<PermissionSettings> permissionSettings)
        {
            _dbContext = dbContext;
            _permissions = permissionSettings?.Value ?? throw new ArgumentNullException(nameof(permissionSettings));
        }

        public async Task<(IEnumerable<CandidateScreening> Candidates, int TotalCount)> GetCandidateListAsync(
    int? candidateId = null,
    int? mrfId = null,
    bool isActive = true,
    int pageNo = 1,
    int pageSize = 10,
    CancellationToken ct = default)
        {
            var query = _dbContext.CandidateScreenings
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)
                .Include(c => c.Mrf).ThenInclude(m=>m.EmploymentType)
                .Include(c => c.Status)
                .Include(c => c.OverallStatus)
                .Include(c => c.ApprovedByNavigation)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.Status)
                .Include(c => c.Interviews)
                    .ThenInclude(c => c.PrimaryInterviewerNavigation)
                .Include(c => c.Interviews)
                    .ThenInclude(c => c.SecondaryInterviewerNavigation)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.InterviewMode)
                .Include(c => c.Department)
                // <-- include candidate experiences
                .Include(c => c.CandidateExperiences)
                .Include(c=>c.City)
                .Include(c=>c.State)
                .Include(c=>c.Country)
               
                .AsQueryable();

            query = query.Where(c => c.IsActive == isActive);

            if (candidateId.HasValue)
                query = query.Where(c => c.CandidateId == candidateId.Value);

            if (mrfId.HasValue)
                query = query.Where(c => c.Mrfid == mrfId.Value);

            var totalCount = await query.CountAsync(ct);

            var data = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (data, totalCount);
        }



        public async Task<CandidateScreening?> GetByIdAsync(int candidateId, CancellationToken ct = default)
        {
            return await _dbContext.CandidateScreenings
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)         
                .Include(c => c.Department)
                .Include(c => c.Status)
                .Include(c => c.OverallStatus)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.Status)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.CreatedByNavigation)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.EditedByNavigation)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.InterviewMode)
                // <-- add experiences include
                .Include(c => c.CandidateExperiences)
                .Include(c => c.City)
                .Include(c => c.State)
                .Include(c => c.Country)
                .Include(c=>c.Mrf).ThenInclude(m=>m.EmploymentType)
                .FirstOrDefaultAsync(c => c.CandidateId == candidateId, ct);
        }

        public async Task SaveAsync(CandidateScreening entity, CancellationToken ct = default)
        {
           
            var status = await _dbContext.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == StatusConstants.Pending, ct);

            if (status == null)
                throw new Exception("Pending status not found in the database.");

            entity.StatusId = status.StatusId;

            await _dbContext.CandidateScreenings.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
        }
        public async Task UpdateAsync(CandidateScreening entity, CancellationToken ct = default)
        {
            _dbContext.CandidateScreenings.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }
        public async Task<int> GetNextTempUserIdAsync()
        {
            int lastId = await _dbContext.TempUsers
                .OrderByDescending(x => x.TempUserId)
                .Select(x => x.TempUserId)
                .FirstOrDefaultAsync();

            return lastId + 1;
        }


        public async Task AddCandidate(TempUser entity, CancellationToken ct)
        {
            await _dbContext.TempUsers.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
        }
        public async Task<bool> UpdateTempUserPasswordAsync(
    int tempUserId,
    string newPasswordHash,
    CancellationToken ct = default)
        {
            var user = await _dbContext.TempUsers
                .FirstOrDefaultAsync(x => x.TempUserId == tempUserId, ct);

            if (user == null)
                return false;

            user.PasswordHash = newPasswordHash;   // Always store hashed password
            user.EditedAt = DateTime.UtcNow;      // Optional audit field

            await _dbContext.SaveChangesAsync(ct);
            return true;
        }

        public async Task<TempUser?> GetTempUserByCandidateIdAsync(
     int candidateId,
     CancellationToken ct = default)
        {
            return await _dbContext.TempUsers
                .Where(x => x.CandidateId == candidateId && x.IsActive==true)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(ct);
        }


        //public async Task<bool> IsApprovedByHrManagerAsync(int candidateId, CancellationToken ct = default)
        //{
        //    var candidate= await _dbContext.CandidateScreenings.Where(x=>x.CandidateId== candidateId && x.IsActive==true).FirstOrDefaultAsync();
        //    if(candidate==null) return false;
        //   var hrIds= await _dbContext.RolePermissions
        //          .AsNoTracking()
        //          .Include(rp => rp.Role)
        //          .Include(rp => rp.Permission)
        //          .Where(rp =>
        //              rp.Role.CompanyId == candidate.CompanyId &&
        //              rp.Permission.PermissionName == _permissions.UserManagement.ManageHr &&
        //              rp.Role.IsActive &&
        //              rp.Permission.IsActive)
        //          .Select(rp => rp.RoleId)
        //          .Distinct()
        //          .ToListAsync(ct);
        //    return await _dbContext.CandidateScreenings
        //        .Include(a => a.ApprovedByNavigation)
        //            .ThenInclude(u => u.Role)
        //        .Include(a => a.Status)
        //        .AnyAsync(a =>
        //            a.CandidateId == candidateId &&
        //            a.ApprovedByNavigation != null &&
        //            a.ApprovedByNavigation.Role != null &&
        //            hrIds.Contains((short)(a.ApprovedByNavigation?.Role?.RoleId)) &&
        //            a.Status.StatusAction == "Approved" &&
        //            a.IsActive,
        //            ct);
        //}
        public async Task<bool> IsApprovedByHrManagerAsync(int candidateId, CancellationToken ct = default)
        {
            // 1. Get candidate and ensure it's active
            var candidate = await _dbContext.CandidateScreenings
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.CandidateId == candidateId && x.IsActive, ct);

            if (candidate == null)
                return false;

            // 2. Get all HR role IDs for this candidate's company
            var hrRoleIds = await _dbContext.RolePermissions
                .AsNoTracking()
                .Include(rp => rp.Role)
                .Include(rp => rp.Permission)
                .Where(rp =>
                    rp.Role.CompanyId == candidate.CompanyId &&
                    rp.Permission.PermissionName == PermissionConstants.UserManagement.UserCreate &&
                    rp.Role.IsActive &&
                    rp.Permission.IsActive)
                .Select(rp => rp.RoleId)
                .Distinct()
                .ToListAsync(ct);

            if (!hrRoleIds.Any())
                return false;

            // 3. Check if there exists an active screening for this candidate
            //    approved by a user whose role is one of the HR roles and status is Approved
            return await _dbContext.CandidateScreenings
                .AsNoTracking()
                .Include(a => a.ApprovedByNavigation)
                    .ThenInclude(u => u.Role)
                .Include(a => a.Status)
                .AnyAsync(a =>
                    a.CandidateId == candidateId &&
                    a.IsActive &&
                    a.ApprovedByNavigation != null &&
                    a.ApprovedByNavigation.Role != null &&
                    hrRoleIds.Contains(a.ApprovedByNavigation.Role.RoleId) &&
                    a.Status.StatusAction == StatusConstants.Approved,   // or StatusConstants.Approved
                    ct);
        }


        public async Task DeleteAsync(CandidateScreening entity, CancellationToken ct = default)
        {
            entity.IsActive = false; 
            _dbContext.CandidateScreenings.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }
        public async Task<(IEnumerable<CandidateScreening> Candidates, int TotalCount)> GetCandidateListAsyncs(int userId,
     Guid companyId,
     short branchId,
     int? candidateId = null,
     int? mrfId = null,
     bool? isActive = true,
     int? statusId = null,
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10,
     CancellationToken ct = default)
        {
            var query = _dbContext.CandidateScreenings
                .AsSplitQuery()
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)
                .Include(c => c.Mrf)
                .Include(c => c.Department)
                .Include(c => c.Status)
                .Include(c => c.OverallStatus)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.Status)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.CreatedByNavigation)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.EditedByNavigation)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.InterviewMode)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.PrimaryInterviewerNavigation)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.SecondaryInterviewerNavigation)
                // <-- add experiences include
                .Include(c => c.CandidateExperiences)
                .Include(c => c.City)
                .Include(c => c.State)
                .Include(c => c.Country)
                .Where(c => c.CompanyId == companyId && c.BranchId == branchId && c.Mrf.CreatedBy==userId);

            if (isActive.HasValue)
                query = query.Where(c => c.IsActive == isActive.Value);

            if (candidateId.HasValue)
                query = query.Where(c => c.CandidateId == candidateId.Value);

            if (mrfId.HasValue)
                query = query.Where(c => c.Mrfid == mrfId.Value);

            if (statusId.HasValue)
                query = query.Where(c => c.StatusId == statusId.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string lowerSearch = searchText.Trim().ToLower();
                query = query.Where(c =>
                    c.CandidateName.ToLower().Contains(lowerSearch) ||
                    c.EmailId.ToLower().Contains(lowerSearch) ||
                    c.ContactNumber.ToLower().Contains(lowerSearch) ||
                    c.HighestQualification.ToLower().Contains(lowerSearch) ||
                    c.Location.ToLower().Contains(lowerSearch) ||
                    c.EmployeeSource.ToLower().Contains(lowerSearch)
                );
            }

            var totalCount = await query.CountAsync(ct);

            var data = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (data, totalCount);
        }





        public async Task SaveAsync(CancellationToken ct = default)
        {
            await _dbContext.SaveChangesAsync(ct);
        }
        public async Task<bool> ApproveWholeCandidateAsync(
        CandidateScreening candidate,
        TempUser? userToCreate = null,
        CancellationToken ct = default)
            {
            if (candidate == null)
                return false;

           
            _dbContext.CandidateScreenings.Update(candidate);

            
            if (userToCreate != null)
                await _dbContext.TempUsers.AddAsync(userToCreate, ct);

        
            await _dbContext.SaveChangesAsync(ct);

            return true;
        }
        public async Task<int?> GetNoOfPositionsAsync(int mrfId, CancellationToken ct = default)
        {
            return await _dbContext.Mrfmasters
                .Where(x => x.Mrfid == mrfId && x.IsActive)
                .Select(x => (int?)x.NoOfPositions)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<int> GetActiveCandidateCountByMrfIdAsync(int mrfId, CancellationToken ct = default)
        {
            var rejectStatus= await _dbContext.Statuses.FirstOrDefaultAsync(s => s.StatusAction == StatusConstants.Rejected && s.IsActive == true, ct);
            int rejectedStatusId = rejectStatus?.StatusId ?? throw new Exception("Rejected status not found in the system.");

            return await _dbContext.CandidateScreenings
                .AsNoTracking() // Avoid EF tracking issues
                .Where(c => c.Mrfid == mrfId
                            && c.IsActive
                            && c.StatusId != rejectedStatusId)
                .CountAsync(ct);
        }
        public async Task<bool> UpdateOverallStatusAsync(CancellationToken ct = default)
        {
            await _dbContext.SaveChangesAsync(ct);
            return true;
        }


        public async Task<CandidateExperience?> GetByExperienceIdAsync(int experienceId, CancellationToken ct = default)
        {
            return await _dbContext.CandidateExperiences
                .FirstOrDefaultAsync(e => e.ExperienceId == experienceId && e.IsActive, ct);
        }

        public async Task<IEnumerable<CandidateExperience>> GetByCandidateIdAsync(int candidateId,
                                                                                 CancellationToken ct = default)
        {
            return await _dbContext.CandidateExperiences
                .AsNoTracking()
                .Where(e => e.CandidateId == candidateId && e.IsActive)
                .OrderBy(e => e.StartDate)
                .ToListAsync(ct);
        }


        public async Task AddRangeAsync(IEnumerable<CandidateExperience> entities, CancellationToken ct = default)
        {
            await _dbContext.CandidateExperiences.AddRangeAsync(entities, ct);
        }

        public async Task UpdateAsync(CandidateExperience entity, CancellationToken ct = default)
        {
            _dbContext.CandidateExperiences.Update(entity);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            await _dbContext.SaveChangesAsync(ct);

        }
        public async Task<CandidateOfferStatus> AddAsync(CandidateOfferStatus entity, CancellationToken ct = default)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            await _dbContext.CandidateOfferStatuses.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
            return entity;
        }

        //public async Task<TempUser?> getTempUser(int candidateId)
        //{
        //    var user = _dbContext.TempUsers.Where(x => x.CandidateId == candidateId).FirstOrDefault();
        //    return user;
        //}
        public async Task<TempUser?> getTempUser(int candidateId)
        {
            return await _dbContext.TempUsers
                .Where(x => x.CandidateId == candidateId && x.IsActive==true)
                .OrderByDescending(x=>x.CreatedAt).FirstOrDefaultAsync();
        }
       
        public async Task<string> IsPreofferReleased(int userId, CancellationToken ct = default)
        {
           var resultVal= await _dbContext.PreofferEmployeeDetails
                .AnyAsync(cos => cos.TempUserId == userId && cos.IsActive==true, ct);
            if (resultVal)
                return StatusConstants.Released;
            else
                return StatusConstants.Pending;
        }
        public async Task<string> IsPreofferUpdateStatus(int tempUserId, CancellationToken ct = default)
        {
            var temp = await _dbContext.PreofferEmployeeDetails
                .FirstOrDefaultAsync(p => p.TempUserId == tempUserId && p.IsActive == true, ct);
            if(temp==null)
            {
                return StatusConstants.Pending;
            }
            var status = temp.PreofferStatusId;
            if(status>0)
            {
                var statusAction = await _dbContext.Statuses
                    .Where(s => s.StatusId == status)
                    .Select(s => s.StatusAction)
                    .FirstOrDefaultAsync(ct);
                return statusAction ?? StatusConstants.Pending;
            }
            else
            {
                return StatusConstants.Pending;
            }

        }     
    }
}
