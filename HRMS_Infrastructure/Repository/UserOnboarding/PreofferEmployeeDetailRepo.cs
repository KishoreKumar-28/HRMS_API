using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.X509.SigI;
using SendGrid.Helpers.Errors.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserOnboarding
{
    public class PreofferEmployeeDetailRepo:IPreofferEmployeeDetail
    {
        private readonly HRMSDbContext _hRMSDbContext;
        private readonly IAuditRepository _auditRepository;
        public PreofferEmployeeDetailRepo(HRMSDbContext hRMSDbContext,IAuditRepository auditRepository) 
        { 
            _hRMSDbContext = hRMSDbContext;
            _auditRepository = auditRepository;
        }
        public async Task<long> AddAsync(PreofferEmployeeDetail entity, CancellationToken ct = default)
        {
            await _hRMSDbContext.PreofferEmployeeDetails.AddAsync(entity, ct);
            await _hRMSDbContext.SaveChangesAsync(ct);
            return entity.PreofferEmpDetailId;
        }

        public async Task UpdateAsync(PreofferEmployeeDetail entity, CancellationToken ct = default)
        {
            _hRMSDbContext.PreofferEmployeeDetails.Update(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }

        public async Task<PreofferEmployeeDetail?> GetByTempUserIdAsync(int tempUserId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.PreofferEmployeeDetails             
                .FirstOrDefaultAsync(p => p.TempUserId == tempUserId && p.IsActive==true, ct);
        }

        public async Task<bool> ExistsByTempUserIdAsync(int tempUserId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.PreofferEmployeeDetails
                .AsNoTracking()
                .AnyAsync(p => p.TempUserId == tempUserId && p.IsActive==true, ct);
        }

        public async Task<TempUser?> GetTempUserByIdAsync(int userId, CancellationToken ct)
        {
            var user = await _hRMSDbContext.TempUsers
                 .Include(u => u.Department)
                 .Include(u=> u.Branch) 
                 .Include(u => u.Role)
                 .Include(u => u.Company)
                 .Include(u => u.EmpType)
                             .Include(u => u.Candidate)
                            
                 //.AsNoTracking()
                 .FirstOrDefaultAsync(u => u.TempUserId == userId && u.IsActive==true, ct);
            if (user == null)
                throw new NotFoundException($"User with ID {userId} not found.");

            return user;
        }

        public async Task<PersonalDatum?> GetByIdAsync(int userId, CancellationToken ct)
        {
            var user = await _hRMSDbContext.PersonalData
                 .Include(u => u.User)
                 .FirstOrDefaultAsync(u => u.UserId == userId && u.IsActive==true, ct);
            if (user == null)
                throw new NotFoundException($"User with ID {userId} not found.");

            return user;
        }
        public async Task<PagedResult<JoiningQueryResult>> GetJoiningTodayAndFuturePagedAsync(
            int loggedUserId,
            DateTime today,
            int acceptedStatusId,
            string? searchText,
            int pageNo,
            int pageSize,
            string sortOrder,
            CancellationToken ct)
        {
            // Base query
            var query =
                from mrf in _hRMSDbContext.Mrfmasters
                    .Where(x => x.CreatedBy == loggedUserId && x.IsActive)
                join cand in _hRMSDbContext.CandidateScreenings
                    .Where(x => x.IsActive)
                    on mrf.Mrfid equals cand.Mrfid
                join temp in _hRMSDbContext.TempUsers
                    .Where(x => x.IsActive)
                    on cand.CandidateId equals temp.CandidateId
                join pre in _hRMSDbContext.PreofferEmployeeDetails
                    .Where(x =>
                        x.IsActive == true &&
                        x.Doj >= today &&
                        x.PreofferStatusId == acceptedStatusId &&
                        x.PostofferStatusId == acceptedStatusId)
                    on temp.TempUserId equals pre.TempUserId
                select new JoiningQueryResult
                {
                    CandidateName = cand.CandidateName,
                    Gender = cand.Gender,
                    PositionName = mrf.PositionName,
                    MRFNumber = mrf.MrfNumber ?? "",
                    Doj = pre.Doj,
                    OfferDate = pre.OfferDate
                };

            // Search (SQL-translatable)
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string st = searchText.Trim().ToLower();

                query = query.Where(x =>
                    x.CandidateName.ToLower().Contains(st) ||
                    x.PositionName.ToLower().Contains(st) ||
                    x.MRFNumber.ToLower().Contains(st)
                );
            }

            // Sorting
            bool desc = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);

            query = desc
                ? query.OrderByDescending(x => x.Doj)
                : query.OrderBy(x => x.Doj);

            // Total
            int totalCount = await query.CountAsync(ct);

            // Pagination (SQL side)
            var items = await query
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<JoiningQueryResult>
            {
                Items = items,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

    }
}
