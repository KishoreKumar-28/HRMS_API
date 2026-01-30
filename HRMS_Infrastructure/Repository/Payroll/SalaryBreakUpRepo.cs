using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Payslip;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.UserOnboarding;
using HRMS_Infrastructure.Interfaces.Payroll;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;
using OfficeOpenXml;

using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFCore.BulkExtensions;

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
            var baseSalaryQuery =
    from sb in _context.SalaryBreakUps
    join u in _context.Users on sb.UserId equals u.UserId
    where u.CompanyId == companyId
          && u.BranchId == branchId
          && sb.IsActive==true
          && ((sb.EffectiveFromYear < salaryYear) ||
             (sb.EffectiveFromYear == salaryYear && sb.EffectiveFromMonth <= salaryMonth))
          && (departmentId == null || u.DepartmentId == departmentId)
          && (userIds == null || userIds.Contains(u.UserId))
    select sb;

            // STEP 1: Get latest effective period per user
            var latestYearQuery =
     from sb in baseSalaryQuery
     group sb by sb.UserId into g
     select new
     {
         UserId = g.Key,
         EffectiveFromYear = g.Max(x => x.EffectiveFromYear)
     };

            var latestMonthQuery =
    from sb in baseSalaryQuery
    join ly in latestYearQuery
        on new { sb.UserId, sb.EffectiveFromYear }
        equals new { ly.UserId, ly.EffectiveFromYear }
    group sb by sb.UserId into g
    select new
    {
        UserId = g.Key,
        EffectiveFromMonth = g.Max(x => x.EffectiveFromMonth)
    };

            // STEP 2: Join back to get full salary record
            var finalQuery =
    from sb in _context.SalaryBreakUps
    join ly in latestYearQuery
        on new { sb.UserId, sb.EffectiveFromYear }
        equals new { ly.UserId, ly.EffectiveFromYear }
    join lm in latestMonthQuery
        on new { sb.UserId, sb.EffectiveFromMonth }
        equals new { lm.UserId, lm.EffectiveFromMonth }
    join u in _context.Users on sb.UserId equals u.UserId
    join c in _context.Companies on u.CompanyId equals c.CompanyId
    join b in _context.Branches on u.BranchId equals b.BranchId
    join d in _context.Departments on u.DepartmentId equals d.DepartmentId
    where sb.IsActive==true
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
                string rowRef = $"Row {r}";
                var empCode = worksheet.Cells[r, 1].Text?.Trim();
                var empName = worksheet.Cells[r, 2].Text?.Trim();
                var email = worksheet.Cells[r, 3].Text?.Trim();
                var annualCTCText = worksheet.Cells[r, 4].Text?.Trim();
                var pfMonthlyText = worksheet.Cells[r, 5].Text?.Trim();
                var empPFMonthlyText = worksheet.Cells[r, 6].Text?.Trim();
                var isESIText = worksheet.Cells[r, 7].Text?.Trim();
                var esiMonthlyText = worksheet.Cells[r, 8].Text?.Trim();
                var empESIMonthlyText = worksheet.Cells[r, 9].Text?.Trim();
                var retentionPayText = worksheet.Cells[r, 10].Text?.Trim();
                var performancePayText = worksheet.Cells[r, 11].Text?.Trim();
                var healthInsuranceText = worksheet.Cells[r, 12].Text?.Trim();

                // Skip empty rows
                if (string.IsNullOrWhiteSpace(empCode) && string.IsNullOrWhiteSpace(email))
                    continue;

                if (string.IsNullOrWhiteSpace(empCode) && string.IsNullOrWhiteSpace(email))
                    throw new InvalidOperationException($"{rowRef}: Employee Code or Email is required.");

                // Annual CTC
                if (!decimal.TryParse(annualCTCText, out var annualCTC) || annualCTC <= 0)
                    throw new InvalidOperationException($"{rowRef}: Annual CTC must be a positive number.");

                // PF Employer
                if (!decimal.TryParse(pfMonthlyText, out var pfMonthly) || pfMonthly < 0)
                    throw new InvalidOperationException($"{rowRef}: PF Monthly must be zero or positive.");

                // PF Employee
                if (!decimal.TryParse(empPFMonthlyText, out var empPFMonthly) || empPFMonthly < 0)
                    empPFMonthly = 0;

                // ESI Applicable
                bool isESI = false;
                if (!string.IsNullOrWhiteSpace(isESIText))
                {
                    if (!bool.TryParse(isESIText, out isESI))
                        throw new InvalidOperationException($"{rowRef}: IsESI must be TRUE or FALSE.");
                }

                // ESI Employer
                decimal esiMonthly = 0;
                if (isESI)
                {
                    if (!decimal.TryParse(esiMonthlyText, out esiMonthly) || esiMonthly < 0)
                        throw new InvalidOperationException($"{rowRef}: ESI Monthly must be zero or positive when ESI is applicable.");
                }

                // ESI Employee
                if (!decimal.TryParse(empESIMonthlyText, out var empESIMonthly) || empESIMonthly < 0)
                    empESIMonthly = 0;

                // Optional Components
                decimal retentionPay = decimal.TryParse(retentionPayText, out var rp) && rp >= 0 ? rp : 0;
                decimal performancePay = decimal.TryParse(performancePayText, out var pp) && pp >= 0 ? pp : 0;
                decimal healthInsurance = decimal.TryParse(healthInsuranceText, out var hi) && hi >= 0 ? hi : 0;

                // Logical validation
                if (pfMonthly + esiMonthly > annualCTC)
                    throw new InvalidOperationException($"{rowRef}: PF + ESI cannot exceed Annual CTC.");

                excelRows.Add(new SalaryBreakUpBulkExcelUploadDto
                {
                    EmployeeCode = empCode??"",
                    EmployeeName = empName??"",
                    Email = email??"",
                    AnnualCTC = annualCTC.ToString(),
                    PFMonthly = pfMonthly.ToString(),
                    EmployeePFMonthly = empPFMonthly.ToString(),
                    ESIMonthly = esiMonthly.ToString(),
                    EmployeeESIMonthly = empESIMonthly.ToString(),
                    RetentionPay = retentionPay.ToString(),
                    PerformanceLinkedPay = performancePay.ToString(),
                    HealthInsurance = healthInsurance.ToString(),
                    IsEsiApplicable = isESI
                });
            }

            return excelRows;
        }


        //    public async Task<BulkUploadResultDto> SalaryBreakupBulkExcelUploadAsync(
        //CreateSalaryBreakBulkInDto dtos,
        //int loggedUserId,
        //Guid companyId,
        //short branchId,
        //CancellationToken ct = default)
        //    {
        //        if (dtos.file == null || dtos.file.Length == 0)
        //            throw new ArgumentException("File is required for bulk upload.");

        //        var result = new BulkUploadResultDto();

        //        var excelData = await ParseExcelFileAsync(dtos.file, ct);
        //        result.TotalRows = excelData.Count;

        //        var users = await GetUserListAsync(companyId, branchId, null, null, ct);

        //        var userByCode = users
        //            .Where(u => !string.IsNullOrWhiteSpace(u.EmployeeCode))
        //            .ToDictionary(u => u.EmployeeCode!, u => u);

        //        var userByEmail = users
        //            .Where(u => !string.IsNullOrWhiteSpace(u.Email))
        //            .ToDictionary(u => u.Email!, u => u);

        //        var entitiesToInsert = new List<SalaryBreakUp>();

        //        await using var tx = await _context.Database.BeginTransactionAsync(ct);

        //        try
        //        {
        //            int rowNumber = 1;

        //            foreach (var row in excelData)
        //            {
        //                rowNumber++;

        //                try
        //                {
        //                    User? user = null;

        //                    if (!string.IsNullOrWhiteSpace(row.EmployeeCode) && userByCode.TryGetValue(row.EmployeeCode, out var u1))
        //                        user = u1;
        //                    else if (!string.IsNullOrWhiteSpace(row.Email) && userByEmail.TryGetValue(row.Email, out var u2))
        //                        user = u2;

        //                    if (user == null)
        //                        throw new Exception("Employee not found");

        //                    decimal TryParse(string? val) =>
        //                        decimal.TryParse(val, out var d) ? d : 0m;

        //                    var annualCtc = TryParse(row.AnnualCTC);
        //                    if (annualCtc <= 0)
        //                        throw new Exception("Annual CTC must be greater than zero");

        //                    bool exists = await _context.SalaryBreakUps.AnyAsync(x =>
        //                        x.UserId == user.UserId &&
        //                        x.EffectiveFromMonth == dtos.EffectiveFromMonth &&
        //                        x.EffectiveFromYear == dtos.EffectiveFromYear &&
        //                        x.IsActive==true, ct);

        //                    if (exists)
        //                        throw new Exception("Salary structure already exists for this period");
        //                    CreateSalaryBreakUpDto dto = new CreateSalaryBreakUpDto();
        //                    SalaryCalculation salaryCalculation = new SalaryCalculation();
        //                    if (row.IsEsiApplicable)
        //                    {
        //                        ESISalaryBreakupResult eSISalaryBreakupResult = new ESISalaryBreakupResult();
        //                        eSISalaryBreakupResult = salaryCalculation.CalculateESISalaryMonthlyBreakup(Convert.ToDecimal(row.AnnualCTC), Convert.ToDecimal(row.PFMonthly), Convert.ToDecimal(row.PerformanceLinkedPay), Convert.ToDecimal(row.RetentionPay), Convert.ToDecimal(row.HealthInsurance));
        //                        dto.AnnualCtc = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.AnnualCTC);
        //                        dto.Basic = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.Basic);
        //                        dto.Hra = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.HRA);
        //                        dto.Conveyance = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.Conveyance);
        //                        dto.MedicalAllowance = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.MedicalAllowance);
        //                        dto.SpecialAllowance = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.SpecialAllowance);
        //                        dto.ProvidentFund = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.PFEmployerAnnual);
        //                        dto.Esi = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.EmployerESI * 12);
        //                        dto.ProvidentFundEmployee = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.PFEmployerAnnual);
        //                        dto.EsiEmployee = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.EmployerESI * 12);
        //                        dto.Gratuity = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.Gratuity);
        //                        dto.PerformanceLinkedPay = SalaryCryptoHelper.Encrypt(Convert.ToDecimal(row.PerformanceLinkedPay));
        //                        dto.RetentionPay = SalaryCryptoHelper.Encrypt(Convert.ToDecimal(row.RetentionPay));
        //                        dto.HealthInsurance = SalaryCryptoHelper.Encrypt(Convert.ToDecimal(row.HealthInsurance));
        //                        dto.GrossSalary = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.CTCForSalary);
        //                        dto.FinancialYearStartMonth = dtos.FinancialYearStartMonth;
        //                        dto.EffectiveFromMonth = dtos.EffectiveFromMonth;
        //                        dto.EffectiveFromYear = dtos.EffectiveFromYear;

        //                    }
        //                    else
        //                    {
        //                        SalaryBreakupResult salaryBreakupResult = new SalaryBreakupResult();
        //                        salaryBreakupResult = salaryCalculation.CalculateSalaryBreakup(Convert.ToDecimal(row.AnnualCTC), Convert.ToDecimal(row.PFMonthly), Convert.ToDecimal(row.PerformanceLinkedPay), Convert.ToDecimal(row.RetentionPay), Convert.ToDecimal(row.HealthInsurance));
        //                        dto.AnnualCtc = SalaryCryptoHelper.Encrypt(salaryBreakupResult.AnnualCTC);
        //                        dto.Basic = SalaryCryptoHelper.Encrypt(salaryBreakupResult.Basic);
        //                        dto.Hra = SalaryCryptoHelper.Encrypt(salaryBreakupResult.HRA);
        //                        dto.Conveyance = SalaryCryptoHelper.Encrypt(salaryBreakupResult.Conveyance);
        //                        dto.MedicalAllowance = SalaryCryptoHelper.Encrypt(salaryBreakupResult.MedicalAllowance);
        //                        dto.SpecialAllowance = SalaryCryptoHelper.Encrypt(salaryBreakupResult.SpecialAllowance);
        //                        dto.ProvidentFund = SalaryCryptoHelper.Encrypt(salaryBreakupResult.PFEmployerAnnual);
        //                        dto.Esi = SalaryCryptoHelper.Encrypt(0);
        //                        dto.ProvidentFundEmployee = SalaryCryptoHelper.Encrypt(salaryBreakupResult.PFEmployerAnnual);
        //                        dto.EsiEmployee = SalaryCryptoHelper.Encrypt(0);
        //                        dto.Gratuity = SalaryCryptoHelper.Encrypt(salaryBreakupResult.Gratuity);
        //                        dto.PerformanceLinkedPay = SalaryCryptoHelper.Encrypt(Convert.ToDecimal(row.PerformanceLinkedPay));
        //                        dto.RetentionPay = SalaryCryptoHelper.Encrypt(Convert.ToDecimal(row.RetentionPay));
        //                        dto.HealthInsurance = SalaryCryptoHelper.Encrypt(Convert.ToDecimal(row.HealthInsurance));
        //                        dto.GrossSalary = SalaryCryptoHelper.Encrypt(salaryBreakupResult.CTCForSalary);
        //                        dto.FinancialYearStartMonth = dtos.FinancialYearStartMonth;
        //                        dto.EffectiveFromMonth = dtos.EffectiveFromMonth;
        //                        dto.EffectiveFromYear = dtos.EffectiveFromYear;
        //                    }


        //                    var entity = new SalaryBreakUp
        //                    {
        //                        UserId = user.UserId,
        //                        EmployeeCode = user.EmployeeCode,
        //                        AnnualCtc = dto.AnnualCtc,
        //                        Basic = dto.Basic,
        //                        Hra = dto.Hra,
        //                        Conveyance = dto.Conveyance,
        //                        MedicalAllowance = dto.MedicalAllowance,
        //                        SpecialAllowance = dto.SpecialAllowance,
        //                        ProvidentFund = dto.ProvidentFund,
        //                        Esi = dto.Esi,
        //                        ProvidentFundEmployee = dto.ProvidentFundEmployee,
        //                        Esiemployee = dto.EsiEmployee,
        //                        Gratuity = dto.Gratuity,
        //                        PerformanceLinkedPay = dto.PerformanceLinkedPay,
        //                        RetentionPay = dto.RetentionPay,
        //                        HealthInsurance = dto.HealthInsurance,
        //                        GrossSalary = dto.GrossSalary,
        //                        FinancialYearStartMonth = dtos.FinancialYearStartMonth,
        //                        EffectiveFromMonth = dtos.EffectiveFromMonth,
        //                        EffectiveFromYear = dtos.EffectiveFromYear,
        //                        IsActive = true,
        //                        CreatedBy = loggedUserId,
        //                        CreatedAt = DateTime.UtcNow
        //                    };

        //                    entitiesToInsert.Add(entity);
        //                    result.SuccessCount++;
        //                }
        //                catch (Exception ex)
        //                {
        //                    result.FailedCount++;
        //                    result.Errors.Add($"Row {rowNumber}: {ex.Message}");
        //                }
        //            }

        //            if (entitiesToInsert.Any())
        //            {
        //                _context.SalaryBreakUps.AddRange(entitiesToInsert);
        //                await _context.SaveChangesAsync(ct);
        //            }

        //            await tx.CommitAsync(ct);
        //        }
        //        catch
        //        {
        //            await tx.RollbackAsync(ct);
        //            throw;
        //        }

        //        return result;
        //    }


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

            // Step 1 — Collect userIds from file
            var fileUserIds = new HashSet<int>();
            foreach (var row in excelData)
            {
                if (!string.IsNullOrWhiteSpace(row.EmployeeCode) && userByCode.TryGetValue(row.EmployeeCode, out var u1))
                    fileUserIds.Add(u1.UserId);
                else if (!string.IsNullOrWhiteSpace(row.Email) && userByEmail.TryGetValue(row.Email, out var u2))
                    fileUserIds.Add(u2.UserId);
            }

            // Step 2 — Fetch existing salary structures ONCE
            var existingSalaryUserSet = (await _context.SalaryBreakUps
                .Where(x => fileUserIds.Contains(x.UserId)
                         && x.EffectiveFromMonth == dtos.EffectiveFromMonth
                         && x.EffectiveFromYear == dtos.EffectiveFromYear
                         && x.IsActive==true)
                .Select(x => x.UserId)
                .ToListAsync(ct)).ToHashSet();

            var salaryCalculation = new SalaryCalculation();
            var now = DateTime.UtcNow;

            var entitiesBag = new ConcurrentBag<SalaryBreakUp>();
            var errorBag = new ConcurrentBag<string>();
            var duplicateFileUsers = new HashSet<int>();

            await using var tx = await _context.Database.BeginTransactionAsync(ct);

            try
            {
                Parallel.ForEach(excelData.Select((row, index) => new { row, index }), item =>
                {
                    int rowNumber = item.index + 2;
                    var row = item.row;

                    try
                    {
                        User? user = null;

                        if (!string.IsNullOrWhiteSpace(row.EmployeeCode) && userByCode.TryGetValue(row.EmployeeCode, out var u1))
                            user = u1;
                        else if (!string.IsNullOrWhiteSpace(row.Email) && userByEmail.TryGetValue(row.Email, out var u2))
                            user = u2;

                        if (user == null)
                            throw new Exception("Employee not found");

                        lock (duplicateFileUsers)
                        {
                            if (!duplicateFileUsers.Add(user.UserId))
                                throw new Exception("Duplicate employee in uploaded file");
                        }

                        if (existingSalaryUserSet.Contains(user.UserId))
                            throw new Exception("Salary structure already exists for this period");

                        decimal TryParse(string? val) => decimal.TryParse(val, out var d) ? d : 0m;

                        var annualCtc = TryParse(row.AnnualCTC);
                        var pf = TryParse(row.PFMonthly);
                        var performance = TryParse(row.PerformanceLinkedPay);
                        var retention = TryParse(row.RetentionPay);
                        var insurance = TryParse(row.HealthInsurance);

                        var dto = new CreateSalaryBreakUpDto();

                        if (row.IsEsiApplicable)
                        {
                            var esiResult = salaryCalculation.CalculateESISalaryMonthlyBreakup(annualCtc, pf, performance, retention, insurance);

                            dto.AnnualCtc = SalaryCryptoHelper.Encrypt(esiResult.AnnualCTC);
                            dto.Basic = SalaryCryptoHelper.Encrypt(esiResult.Basic);
                            dto.Hra = SalaryCryptoHelper.Encrypt(esiResult.HRA);
                            dto.Conveyance = SalaryCryptoHelper.Encrypt(esiResult.Conveyance);
                            dto.MedicalAllowance = SalaryCryptoHelper.Encrypt(esiResult.MedicalAllowance);
                            dto.SpecialAllowance = SalaryCryptoHelper.Encrypt(esiResult.SpecialAllowance);
                            dto.ProvidentFund = SalaryCryptoHelper.Encrypt(esiResult.PFEmployerAnnual);
                            dto.Esi = SalaryCryptoHelper.Encrypt(esiResult.EmployerESI * 12);
                            dto.ProvidentFundEmployee = SalaryCryptoHelper.Encrypt(esiResult.PFEmployerAnnual);
                            dto.EsiEmployee = SalaryCryptoHelper.Encrypt(esiResult.EmployerESI * 12);
                            dto.Gratuity = SalaryCryptoHelper.Encrypt(esiResult.Gratuity);
                            dto.GrossSalary = SalaryCryptoHelper.Encrypt(esiResult.CTCForSalary);
                        }
                        else
                        {
                            var resultCalc = salaryCalculation.CalculateSalaryBreakup(annualCtc, pf, performance, retention, insurance);

                            dto.AnnualCtc = SalaryCryptoHelper.Encrypt(resultCalc.AnnualCTC);
                            dto.Basic = SalaryCryptoHelper.Encrypt(resultCalc.Basic);
                            dto.Hra = SalaryCryptoHelper.Encrypt(resultCalc.HRA);
                            dto.Conveyance = SalaryCryptoHelper.Encrypt(resultCalc.Conveyance);
                            dto.MedicalAllowance = SalaryCryptoHelper.Encrypt(resultCalc.MedicalAllowance);
                            dto.SpecialAllowance = SalaryCryptoHelper.Encrypt(resultCalc.SpecialAllowance);
                            dto.ProvidentFund = SalaryCryptoHelper.Encrypt(resultCalc.PFEmployerAnnual);
                            dto.Esi = SalaryCryptoHelper.Encrypt(0);
                            dto.ProvidentFundEmployee = SalaryCryptoHelper.Encrypt(resultCalc.PFEmployerAnnual);
                            dto.EsiEmployee = SalaryCryptoHelper.Encrypt(0);
                            dto.Gratuity = SalaryCryptoHelper.Encrypt(resultCalc.Gratuity);
                            dto.GrossSalary = SalaryCryptoHelper.Encrypt(resultCalc.CTCForSalary);
                        }

                        dto.PerformanceLinkedPay = SalaryCryptoHelper.Encrypt(performance);
                        dto.RetentionPay = SalaryCryptoHelper.Encrypt(retention);
                        dto.HealthInsurance = SalaryCryptoHelper.Encrypt(insurance);

                        entitiesBag.Add(new SalaryBreakUp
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
                            CreatedAt = now
                        });
                    }
                    catch (Exception ex)
                    {
                        errorBag.Add($"Row {rowNumber}: {ex.Message}");
                    }
                });

                result.SuccessCount = entitiesBag.Count;
                result.FailedCount = errorBag.Count;
                result.Errors = errorBag.ToList();

                if (entitiesBag.Any())
                {
                    var bulkConfig = new BulkConfig
                    {
                        PreserveInsertOrder = true,
                        SetOutputIdentity = true,
                        BatchSize = 2000,
                        BulkCopyTimeout = 0 // no timeout
                    };

                    await _context.BulkInsertAsync(entitiesBag.ToList(), bulkConfig, cancellationToken: ct);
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
