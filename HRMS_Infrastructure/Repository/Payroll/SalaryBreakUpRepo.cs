using HRMS_Domain.Context;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Models.DTOs.Payslip;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.UserOnboarding;
using HRMS_Infrastructure.Interfaces.Payroll;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Payroll
{
    public class SalaryBreakUpRepo:ISalaryBreakUpRepo
    {
        private readonly HRMSDbContext _context;
        public SalaryBreakUpRepo(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<long> AddAsync(SalaryBreakUp entity, CancellationToken ct = default)
        {
            await _context.SalaryBreakUps.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);
            return entity.SalaryBreakUpId;
        }

        public async Task UpdateAsync(SalaryBreakUp entity, CancellationToken ct = default)
        {
            _context.SalaryBreakUps.Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<PagedResult<SalaryBreakupDto>> GetSalaryBreakupListAsync(
    Guid companyId,
    int branchId,
    short? departmentId = null,
    List<int>? userIds = null, int? pageNo = 1, int? pageSize = 20,
    CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;

            var data = await (
                from sb in _context.SalaryBreakUps
                join u in _context.Users on sb.UserId equals u.UserId
                join c in _context.Companies on u.CompanyId equals c.CompanyId
                join b in _context.Branches on u.BranchId equals b.BranchId
                join d in _context.Departments on u.DepartmentId equals d.DepartmentId
                where u.CompanyId == companyId
                      && u.BranchId == branchId
                      && sb.IsActive == true
                      && ((sb.EffectiveFromYear == now.Year && sb.EffectiveFromMonth <= now.Month)
                          || sb.EffectiveFromYear < now.Year)
                      && (departmentId == null || u.DepartmentId == departmentId)
                      && (userIds == null || userIds.Contains(u.UserId))
                select new
                {
                    sb.SalaryBreakUpId,
                    u.UserId,
                    u.UserName,
                    u.EmployeeCode,
                    CompanyName = c.Name,
                    BranchName = b.BranchName,
                    b.BranchId,
                    DepartmentName = d.DepartmentName,
                    d.DepartmentId,

                    sb.AnnualCtc,
                    sb.Basic,
                    sb.Hra,
                    sb.Conveyance,
                    sb.MedicalAllowance,
                    sb.SpecialAllowance,
                    sb.ProvidentFund,
                    sb.Esi,
                    sb.Gratuity,
                    sb.GrossSalary,

                    sb.EffectiveFromYear,
                    sb.EffectiveFromMonth,
                    sb.CreatedAt
                })
                .AsNoTracking()
                .ToListAsync(ct);

            var grouped = data
                .GroupBy(x => x.UserId)
                .Select(g => g
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.EffectiveFromYear)
                    .ThenByDescending(x => x.EffectiveFromMonth)
                    .First());

            var totalRecords = grouped.Count();

            var page = pageNo <= 0 ? 1 : pageNo;
            var size = pageSize <= 0 ? 20 : pageSize;

            var latestByUser = grouped
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.EffectiveFromYear)
                .ThenByDescending(x => x.EffectiveFromMonth)
                .Skip((int)((page - 1) * size))
                .Take((int)size)
                .ToList();

            return new PagedResult<SalaryBreakupDto>()
            { Items = latestByUser.Select(x => new SalaryBreakupDto
            {
                SalaryBreakUpId = x.SalaryBreakUpId,
                UserId = x.UserId,
                UserName = x.UserName,
                EmployeeCode = x.EmployeeCode,

                CompanyName = x.CompanyName,
                BranchName = x.BranchName,
                BranchId = x.BranchId,
                DepartmentName = x.DepartmentName,
                DepartmentId = x.DepartmentId,

                AnnualCtc = DecryptSafe(x.AnnualCtc),
                Basic = DecryptSafe(x.Basic),
                Hra = DecryptSafe(x.Hra),
                Conveyance = DecryptSafe(x.Conveyance),
                MedicalAllowance = DecryptSafe(x.MedicalAllowance),
                SpecialAllowance = DecryptSafe(x.SpecialAllowance),
                ProvidentFund = DecryptSafe(x.ProvidentFund),
                Esi = DecryptSafe(x.Esi),
                Gratuity = DecryptSafe(x.Gratuity),
                GrossSalary = DecryptSafe(x.GrossSalary),

                EffectiveFromMonth = x.EffectiveFromMonth,
                EffectiveFromYear = x.EffectiveFromYear
            }).ToList(),
                TotalCount = totalRecords,
                PageNo = page,
                PageSize = size
            };
        }
        private static string DecryptSafe(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "0";

            try
            {
                return SalaryCryptoHelper.Decrypt(value).ToString();
            }
            catch
            {
                return "0";   // prevents payroll crash
            }
        }

        public async Task<bool> IsDuplicateSalaryBreakUpAsync(
    int userId,
    int effectiveFromMonth,
    int effectiveFromYear,
    CancellationToken ct = default)
        {
            return await _context.SalaryBreakUps
                .AsNoTracking()
                .AnyAsync(sb =>
                    sb.UserId == userId &&
                    sb.IsActive==true &&
                    sb.EffectiveFromMonth == effectiveFromMonth &&
                    sb.EffectiveFromYear == effectiveFromYear,
                    ct);
        }

    }
}
