using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Payslip;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.UserOnboarding;
using HRMS_Infrastructure.Interfaces.Payroll;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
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

        public async Task<PagedResult<SalaryBreakupDto>> GetSalaryBreakupListAsync(
    Guid companyId,
    int branchId,
    int salaryMonth,
    int salaryYear,
    short? departmentId = null,
    List<int>? userIds = null,
    int pageNo = 1,
    int pageSize = 20,
    CancellationToken ct = default)
        {
            var baseQuery =
                from sb in _context.SalaryBreakUps
                join u in _context.Users on sb.UserId equals u.UserId
                where u.CompanyId == companyId
                      && u.BranchId == branchId
                      && sb.IsActive==true
                      && ((sb.EffectiveFromYear < salaryYear) ||
                         (sb.EffectiveFromYear == salaryYear && sb.EffectiveFromMonth <= salaryMonth))
                      && (departmentId == null || u.DepartmentId == departmentId)
                      && (userIds == null || userIds.Contains(u.UserId))
                select new
                {
                    sb,
                    u
                };

            // STEP 1: Get latest effective period per user
            var latestEffectiveQuery =
                from x in baseQuery
                group x by x.u.UserId into g
                select new
                {
                    UserId = g.Key,
                    EffectiveFromYear = g.Max(x => x.sb.EffectiveFromYear),
                    EffectiveFromMonth = g
                        .Where(x => x.sb.EffectiveFromYear == g.Max(y => y.sb.EffectiveFromYear))
                        .Max(x => x.sb.EffectiveFromMonth)
                };

            // STEP 2: Join back to get full salary record
            var finalQuery =
                from sb in _context.SalaryBreakUps
                join le in latestEffectiveQuery
                    on new { sb.UserId, sb.EffectiveFromYear, sb.EffectiveFromMonth }
                    equals new { le.UserId, le.EffectiveFromYear, le.EffectiveFromMonth }
                join u in _context.Users on sb.UserId equals u.UserId
                join c in _context.Companies on u.CompanyId equals c.CompanyId
                join b in _context.Branches on u.BranchId equals b.BranchId
                join d in _context.Departments on u.DepartmentId equals d.DepartmentId
                where sb.IsActive == true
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

                    sb.EffectiveFromMonth,
                    sb.EffectiveFromYear,
                    sb.CreatedAt
                };

            var totalRecords = await finalQuery.CountAsync(ct);

            var page = pageNo <= 0 ? 1 : pageNo;
            var size = pageSize <= 0 ? 20 : pageSize;

            var items = await finalQuery
                .OrderByDescending(x => x.EffectiveFromYear)
                .ThenByDescending(x => x.EffectiveFromMonth)
                .ThenByDescending(x => x.CreatedAt)
                .Skip((page - 1) * size)
                .Take(size)
                .AsNoTracking()
                .ToListAsync(ct);

            return new PagedResult<SalaryBreakupDto>
            {
                Items = items.Select(x => new SalaryBreakupDto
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

        public async Task<List<User>> GetUserListAsync(
    Guid companyId,
    short branchId,
    short? departmentId = null,
    int? userId = null,
    CancellationToken ct = default)
        {
            var users = await (
                from u in _context.Users
                where u.CompanyId == companyId
                      && u.BranchId == branchId
                      && (departmentId == null || u.DepartmentId == departmentId)
                      && (userId == null || u.UserId == userId.Value)
                      && u.IsActive == true
                select u
            ).ToListAsync(ct);

            return users;
        }

        private async Task<List<SalaryBreakUpBulkExcelUploadDto>> ParseExcelFileAsync(
IFormFile file,
CancellationToken cancellationToken)
        {
            var excelRows = new List<SalaryBreakUpBulkExcelUploadDto>();

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream, cancellationToken);
            stream.Position = 0;

            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets.FirstOrDefault()
                            ?? throw new InvalidOperationException("No worksheet found.");

            int totalRows = worksheet.Dimension.Rows;

            for (int r = 2; r <= totalRows; r++)
            {
                var empCode = worksheet.Cells[r, 1].Text?.Trim();
                var empName = worksheet.Cells[r, 2].Text?.Trim();
                var email = worksheet.Cells[r, 3].Text?.Trim();
                var annualCTC = worksheet.Cells[r, 4].Text?.Trim();
                var pfMonthly = worksheet.Cells[r, 5].Text?.Trim();
                var empPFMonthly = worksheet.Cells[r, 6].Text?.Trim();
                var isESI = worksheet.Cells[r, 7].Text?.Trim();
                var esiMonthly = worksheet.Cells[r, 8].Text?.Trim();
                var empESIMonthly = worksheet.Cells[r, 9].Text?.Trim();
                var retentionPay = worksheet.Cells[r, 10].Text?.Trim();
                var performancePay = worksheet.Cells[r, 11].Text?.Trim();
                var healthInsurance = worksheet.Cells[r, 12].Text?.Trim();

                if (string.IsNullOrWhiteSpace(empCode) && string.IsNullOrWhiteSpace(email))
                    continue;
                if (string.IsNullOrWhiteSpace(annualCTC))
                    throw new InvalidOperationException($"Annual CTC is required for employee code: {empCode}.");
                if (string.IsNullOrWhiteSpace(pfMonthly))
                    throw new InvalidOperationException($"PF Monthly is required for employee code: {empCode}.");
                if (string.IsNullOrWhiteSpace(isESI))
                    isESI = "false";
                if (isESI.ToLower() != "true" && isESI.ToLower() != "false")
                    throw new InvalidOperationException($"Is ESI Applicable must be 'true' or 'false' for employee code: {empCode}.");
                if (isESI.ToLower() == "true" && string.IsNullOrWhiteSpace(esiMonthly))
                    throw new InvalidOperationException($"ESI Monthly is required for employee code: {empCode} as ESI is applicable.");
                if (isESI.ToLower() == "false")
                    esiMonthly = "0";
                if (string.IsNullOrWhiteSpace(empESIMonthly))
                    empESIMonthly = "0";
                if (string.IsNullOrWhiteSpace(retentionPay))
                    retentionPay = "0";
                if (string.IsNullOrWhiteSpace(performancePay))
                    performancePay = "0";
                if (string.IsNullOrWhiteSpace(healthInsurance))
                    healthInsurance = "0";

                excelRows.Add(new SalaryBreakUpBulkExcelUploadDto
                {
                    EmployeeCode = empCode,
                    EmployeeName = empName,
                    Email = email,
                    AnnualCTC = annualCTC,
                    PFMonthly = pfMonthly,
                    ESIMonthly = esiMonthly,
                    EmployeePFMonthly = empPFMonthly,
                    EmployeeESIMonthly = empESIMonthly,
                    RetentionPay = retentionPay,
                    PerformanceLinkedPay = performancePay,
                    HealthInsurance = healthInsurance,
                    IsEsiApplicable = isESI.ToLower() == "true"
                });
            }

            return excelRows;
        }

        public async Task<BulkUploadResultDto> SalaryBreakupBulkExcelUploadAsync(
    CreateSalaryBreakBulkInDto dtos,
    int loggedUserId,
    Guid companyId,
    short branchId,
    CancellationToken ct = default)
        {
            if (dtos.file == null || dtos.file.Length == 0)
                throw new ArgumentException("File is required for bulk upload.");

            var result = new BulkUploadResultDto();

            var excelData = await ParseExcelFileAsync(dtos.file, ct);
            result.TotalRows = excelData.Count;

            var users = await GetUserListAsync(companyId, branchId, null, null, ct);

            var userByCode = users
                .Where(u => !string.IsNullOrWhiteSpace(u.EmployeeCode))
                .ToDictionary(u => u.EmployeeCode!, u => u);

            var userByEmail = users
                .Where(u => !string.IsNullOrWhiteSpace(u.Email))
                .ToDictionary(u => u.Email!, u => u);

            var entitiesToInsert = new List<SalaryBreakUp>();

            await using var tx = await _context.Database.BeginTransactionAsync(ct);

            try
            {
                int rowNumber = 1;

                foreach (var row in excelData)
                {
                    rowNumber++;

                    try
                    {
                        User? user = null;

                        if (!string.IsNullOrWhiteSpace(row.EmployeeCode) && userByCode.TryGetValue(row.EmployeeCode, out var u1))
                            user = u1;
                        else if (!string.IsNullOrWhiteSpace(row.Email) && userByEmail.TryGetValue(row.Email, out var u2))
                            user = u2;

                        if (user == null)
                            throw new Exception("Employee not found");

                        decimal TryParse(string? val) =>
                            decimal.TryParse(val, out var d) ? d : 0m;

                        var annualCtc = TryParse(row.AnnualCTC);
                        if (annualCtc <= 0)
                            throw new Exception("Annual CTC must be greater than zero");

                        bool exists = await _context.SalaryBreakUps.AnyAsync(x =>
                            x.UserId == user.UserId &&
                            x.EffectiveFromMonth == dtos.EffectiveFromMonth &&
                            x.EffectiveFromYear == dtos.EffectiveFromYear &&
                            x.IsActive==true, ct);

                        if (exists)
                            throw new Exception("Salary structure already exists for this period");
                        CreateSalaryBreakUpDto dto = new CreateSalaryBreakUpDto();
                        SalaryCalculation salaryCalculation = new SalaryCalculation();
                        if (row.IsEsiApplicable)
                        {
                            ESISalaryBreakupResult eSISalaryBreakupResult = new ESISalaryBreakupResult();
                            eSISalaryBreakupResult = salaryCalculation.CalculateESISalaryMonthlyBreakup(Convert.ToDecimal(row.AnnualCTC), Convert.ToDecimal(row.PFMonthly), Convert.ToDecimal(row.PerformanceLinkedPay), Convert.ToDecimal(row.RetentionPay), Convert.ToDecimal(row.HealthInsurance));
                            dto.AnnualCtc = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.AnnualCTC);
                            dto.Basic = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.Basic);
                            dto.Hra = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.HRA);
                            dto.Conveyance = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.Conveyance);
                            dto.MedicalAllowance = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.MedicalAllowance);
                            dto.SpecialAllowance = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.SpecialAllowance);
                            dto.ProvidentFund = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.PFEmployerAnnual);
                            dto.Esi = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.EmployerESI * 12);
                            dto.ProvidentFundEmployee = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.PFEmployerAnnual);
                            dto.EsiEmployee = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.EmployerESI * 12);
                            dto.Gratuity = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.Gratuity);
                            dto.PerformanceLinkedPay = SalaryCryptoHelper.Encrypt(Convert.ToDecimal(row.PerformanceLinkedPay));
                            dto.RetentionPay = SalaryCryptoHelper.Encrypt(Convert.ToDecimal(row.RetentionPay));
                            dto.HealthInsurance = SalaryCryptoHelper.Encrypt(Convert.ToDecimal(row.HealthInsurance));
                            dto.GrossSalary = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.CTCForSalary);
                            dto.FinancialYearStartMonth = dtos.FinancialYearStartMonth;
                            dto.EffectiveFromMonth = dtos.EffectiveFromMonth;
                            dto.EffectiveFromYear = dtos.EffectiveFromYear;

                        }
                        else
                        {
                            SalaryBreakupResult salaryBreakupResult = new SalaryBreakupResult();
                            salaryBreakupResult = salaryCalculation.CalculateSalaryBreakup(Convert.ToDecimal(row.AnnualCTC), Convert.ToDecimal(row.PFMonthly), Convert.ToDecimal(row.PerformanceLinkedPay), Convert.ToDecimal(row.RetentionPay), Convert.ToDecimal(row.HealthInsurance));
                            dto.AnnualCtc = SalaryCryptoHelper.Encrypt(salaryBreakupResult.AnnualCTC);
                            dto.Basic = SalaryCryptoHelper.Encrypt(salaryBreakupResult.Basic);
                            dto.Hra = SalaryCryptoHelper.Encrypt(salaryBreakupResult.HRA);
                            dto.Conveyance = SalaryCryptoHelper.Encrypt(salaryBreakupResult.Conveyance);
                            dto.MedicalAllowance = SalaryCryptoHelper.Encrypt(salaryBreakupResult.MedicalAllowance);
                            dto.SpecialAllowance = SalaryCryptoHelper.Encrypt(salaryBreakupResult.SpecialAllowance);
                            dto.ProvidentFund = SalaryCryptoHelper.Encrypt(salaryBreakupResult.PFEmployerAnnual);
                            dto.Esi = SalaryCryptoHelper.Encrypt(0);
                            dto.ProvidentFundEmployee = SalaryCryptoHelper.Encrypt(salaryBreakupResult.PFEmployerAnnual);
                            dto.EsiEmployee = SalaryCryptoHelper.Encrypt(0);
                            dto.Gratuity = SalaryCryptoHelper.Encrypt(salaryBreakupResult.Gratuity);
                            dto.PerformanceLinkedPay = SalaryCryptoHelper.Encrypt(Convert.ToDecimal(row.PerformanceLinkedPay));
                            dto.RetentionPay = SalaryCryptoHelper.Encrypt(Convert.ToDecimal(row.RetentionPay));
                            dto.HealthInsurance = SalaryCryptoHelper.Encrypt(Convert.ToDecimal(row.HealthInsurance));
                            dto.GrossSalary = SalaryCryptoHelper.Encrypt(salaryBreakupResult.CTCForSalary);
                            dto.FinancialYearStartMonth = dtos.FinancialYearStartMonth;
                            dto.EffectiveFromMonth = dtos.EffectiveFromMonth;
                            dto.EffectiveFromYear = dtos.EffectiveFromYear;
                        }


                        var entity = new SalaryBreakUp
                        {
                            UserId = user.UserId,
                            EmployeeCode = user.EmployeeCode,
                            AnnualCtc = dto.AnnualCtc,
                            Basic = dto.Basic,
                            Hra = dto.Hra,
                            Conveyance = dto.Conveyance,
                            MedicalAllowance = dto.MedicalAllowance,
                            SpecialAllowance = dto.SpecialAllowance,
                            ProvidentFund = dto.ProvidentFund,
                            Esi = dto.Esi,
                            ProvidentFundEmployee = dto.ProvidentFundEmployee,
                            Esiemployee = dto.EsiEmployee,
                            Gratuity = dto.Gratuity,
                            PerformanceLinkedPay = dto.PerformanceLinkedPay,
                            RetentionPay = dto.RetentionPay,
                            HealthInsurance = dto.HealthInsurance,
                            GrossSalary = dto.GrossSalary,
                            FinancialYearStartMonth = dtos.FinancialYearStartMonth,
                            EffectiveFromMonth = dtos.EffectiveFromMonth,
                            EffectiveFromYear = dtos.EffectiveFromYear,
                            IsActive = true,
                            CreatedBy = loggedUserId,
                            CreatedAt = DateTime.UtcNow
                        };

                        entitiesToInsert.Add(entity);
                        result.SuccessCount++;
                    }
                    catch (Exception ex)
                    {
                        result.FailedCount++;
                        result.Errors.Add($"Row {rowNumber}: {ex.Message}");
                    }
                }

                if (entitiesToInsert.Any())
                {
                    _context.SalaryBreakUps.AddRange(entitiesToInsert);
                    await _context.SaveChangesAsync(ct);
                }

                await tx.CommitAsync(ct);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }

            return result;
        }


    }
}
