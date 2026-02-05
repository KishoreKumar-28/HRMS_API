using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Presentation;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Payroll;
using HRMS_Domain.Models.DTOs.Payslip;
using HRMS_Domain.Models.DTOs.StatutoryReport;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Payroll;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Payroll;
using HRMS_Infrastructure.Interfaces.StatutoryReport;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Interfaces.UserManagement.EmployeeBankInfoRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static HRMS_Domain.Constants.PermissionConstants;
using OfficeOpenXml;
namespace HRMS_Infrastructure.Repository.Payroll
{
    public class PayrollProcessRepo : IPayrollProcessRepo
    {
        private readonly HRMSDbContext _context;

        private readonly ISalaryBreakUpRepo _salaryRepo;
        private readonly IStatutoryReportRepo _statutoryReportRepo;
        private readonly IPersonalData _personalData;
        private readonly IEmployeeBankInfoRepository _employeeBankInfoRepository;
        private readonly IAuditRepository _auditRepository;
   
        public PayrollProcessRepo(HRMSDbContext context, ISalaryBreakUpRepo salaryRepo, IStatutoryReportRepo statutoryReportRepo, IPersonalData personalData, IEmployeeBankInfoRepository employeeBankInfoRepository, IAuditRepository auditRepository)
        {
            _context = context;
            _salaryRepo = salaryRepo;
            _statutoryReportRepo = statutoryReportRepo;
            _personalData = personalData;
            _employeeBankInfoRepository = employeeBankInfoRepository;
            _auditRepository = auditRepository;
        }

        public async Task RunPayroll(Guid companyId, short branchId, int currentUserId, PayrollRunInDto dto, CancellationToken ct = default)
        {
            if (dto.Month < 1 || dto.Month > 12)
                throw new ArgumentException("Invalid payroll month.");

            if (dto.Year < 2000)
                throw new ArgumentException("Invalid payroll year.");

            List<IncomeTaxDeductionMonthDto> incomeTaxDeductionMonthDtos = new List<IncomeTaxDeductionMonthDto>();

            if (dto.File != null && dto.File.Length > 0)
                incomeTaxDeductionMonthDtos = await ParseExcelFileAsync(dto.File, ct);

            bool alreadyFinalized = await _context.PayrollRuns.AnyAsync(x =>
        x.CompanyId == companyId &&
        x.BranchId == branchId &&
        x.Month == dto.Month &&
        x.Year == dto.Year &&
        x.Status == PayrollStatus.Finalized,
        ct);

            if (alreadyFinalized)
                throw new InvalidOperationException("Payroll already finalized for this period.");

            await using var tx = await _context.Database.BeginTransactionAsync(ct);

            try
            {
                AppLogger.Info($"Starting payroll process for CompanyId: {companyId}, BranchId: {branchId}, Month: {dto.Month}, Year: {dto.Year} by UserId: {currentUserId}");
                List<int> userIds = new List<int>();
                var users = await GetUserListAsync(companyId, branchId, null, null, ct);
                userIds = users.Select(u => u.UserId).ToList();
                if (!userIds.Any())
                {
                    AppLogger.Info($"No active employees found for the specified company {companyId}, branch {branchId}, and department.");
                    throw new InvalidOperationException("No employees found for payroll run.");
                }

                var payrollRun = new PayrollRun
                {
                    CompanyId = companyId,
                    BranchId = branchId,
                    Month = dto.Month,
                    Year = dto.Year,
                    Status = PayrollStatus.Draft,
                    CreatedBy = currentUserId
                };
                _context.PayrollRuns.Add(payrollRun);
                await _context.SaveChangesAsync();

                var auditLogId = await _auditRepository.AddAsync(
                    nameof(PayrollRun),
                    payrollRun.PayrollRunId.ToString(),
                    null,
                    JsonSerializer.Serialize(ToAuditObject(payrollRun)),
                    $"Payroll process run by {currentUserId}",
                    currentUserId,
                    ct
                );

                payrollRun.ReasonId = auditLogId;
                await _context.SaveChangesAsync(ct);

                AppLogger.Info($"Payroll run record created with ID: {payrollRun.PayrollRunId}");
                var salaryList = await _salaryRepo.GetSalaryBreakupListAsync(companyId, branchId, dto.Month, dto.Year, null, userIds, 1, 6000, ct);

                StatutoryRequestDto req = new StatutoryRequestDto
                {
                    EmployeeIds = userIds,
                    FromDate = new DateOnly(dto.Year, dto.Month, 1),
                    ToDate = new DateOnly(dto.Year, dto.Month, DateTime.DaysInMonth(dto.Year, dto.Month)),
                    Page = 1,
                    PageSize = 6000,
                    DepartmentId = null
                };
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                var from = req.FromDate ?? new DateOnly(today.Year, today.Month, 1);
                var to = req.ToDate ?? new DateOnly(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month));
                if (to >= today) to = today.AddDays(-1);

                int Totaldays = to.DayNumber - from.DayNumber + 1;
                List<int>? employeeIds = null;
                employeeIds = req.EmployeeIds?.ToList();
                var captureData = await _statutoryReportRepo.GetCaptureAttendanceAsync(
                    companyId, branchId, from, to,
                    req.DepartmentId, req.DivisionId, req.DesignationId,
                    employeeIds, null, null,
                    null, req.SearchText, ct);
                AppLogger.Info($"Fetched {captureData.Count} attendance records for payroll processing.");
                var statusMasters = await _statutoryReportRepo.GetAttendanceStatusMastersAsync(ct);
                var statusById = statusMasters.ToDictionary(x => x.StatusId);

                var captureByUserDate = captureData
                   .GroupBy(x => (x.UserId, x.AttendanceDate))
                   .ToDictionary(g => g.Key, g => g.First());

                var userIdsCap = captureData.Select(x => x.UserId).Distinct().ToList();
                if (!userIdsCap.Any())
                    throw new InvalidOperationException("No user attendance data found for payroll run.");
                var userDetailsMap = await GetUserDetailsByIdsAsync(userIdsCap, ct);
                var Records = new List<EmployeeStatutoryDetail>();
                foreach (var userId in userIdsCap.OrderBy(x => x))
                {
                    var userRows = captureData.Where(x => x.UserId == userId).ToList();
                    if (!userRows.Any()) continue;


                    var u = userRows.First();

                    var joiningDate = u.JoiningDate ?? DateOnly.MinValue;
                    var effectiveFrom = from < joiningDate ? joiningDate : from;

                    decimal present = 0, leave = 0, lop = 0, holiday = 0, weekoff = 0, absent = 0, daysToPaid = 0;
                    decimal casualLeave = 0, sickLeave = 0, maternityLeave = 0, paternityLeave = 0, marriageLeave = 0, compensatoryLeave = 0;


                    if (!userId.HasValue || !userDetailsMap.TryGetValue((int)userId, out var userDetails))
                        continue;
                    var items = new List<DaywiseAttendance>();

                    for (var day = effectiveFrom; day <= to; day = day.AddDays(1))
                    {
                        captureByUserDate.TryGetValue((userId, day), out var att);

                        /* ---------------- HALF-DAY COUNTING ---------------- */

                        void CountHalf(int? statusId)
                        {
                            if (!statusId.HasValue) return;
                            if (!statusById.TryGetValue(statusId.Value, out var s)) return;

                            if (s.IsHoliday) holiday += 0.5m;
                            else if (s.IsWeekOff) weekoff += 0.5m;
                            else if (s.IsPresent || s.IsWfh) present += 0.5m;
                            //else if (s.IsLeave) leave += 0.5m;
                            else if (s.IsLossOfPay) lop += 0.5m;
                            else if (s.IsAbsent) absent += 0.5m;
                            else if (s.StatusCode == AttendanceConstants.CasualLeave) casualLeave += 0.5m;
                            else if (s.StatusCode == AttendanceConstants.SickLeave) sickLeave += 0.5m;
                            else if (s.StatusCode == AttendanceConstants.MarriageLeave) marriageLeave += 0.5m;
                            else if (s.StatusCode == AttendanceConstants.MaternityLeave) maternityLeave += 0.5m;
                            else if (s.StatusCode == AttendanceConstants.PaternityLeave) paternityLeave += 0.5m;
                            else if (s.StatusCode == AttendanceConstants.CompOff) compensatoryLeave += 0.5m;
                        }

                        if (att != null)
                        {
                            if (!att.FirstHalfStatusId.HasValue && !att.SecondHalfStatusId.HasValue)
                                absent += 1m;
                            else
                            {
                                CountHalf(att.FirstHalfStatusId);
                                CountHalf(att.SecondHalfStatusId);
                            }
                        }
                        else
                        {
                            absent += 1m;
                        }


                        items.Add(new DaywiseAttendance
                        {
                            Key = day.ToString(),
                            Value = att?.AttendanceStatusCode ?? "AA"
                        });

                    }
                    leave = casualLeave + sickLeave + marriageLeave + maternityLeave + paternityLeave + compensatoryLeave;
                    daysToPaid = present + leave + holiday + weekoff;
                    Records.Add(new EmployeeStatutoryDetail()
                    {
                        UserId = userDetails.UserId,
                        Name = userDetails.UserName,
                        EmployeeCode = userDetails.EmployeeCode ?? "",
                        DepartmentId = userDetails.DepartmentId ?? 0, // Fix: Use null-coalescing operator to provide default value
                        DepartmentName = userDetails.Department?.DepartmentName ?? "",
                        DesignationId = userDetails.DesignationId ?? 0, // Fix: Use null-coalescing operator to provide default value
                        DesignationName = userDetails.Designation?.DesignationName ?? "",
                        TotalDays = Totaldays,
                        TotalAbsent = absent,
                        TotalPresent = present,
                        TotalCL = casualLeave,
                        TotalCOMP = compensatoryLeave,
                        TotalLOP = lop,
                        TotalMAL = marriageLeave,
                        TotalML = maternityLeave,
                        TotalPL = paternityLeave,
                        TotalSL = sickLeave,
                        TotalLeave = leave,
                        TotalHoliday = holiday,
                        TotalWeekOff = weekoff,
                        NightShiftPresent = 0,
                        NumberOfDaysToPaid = daysToPaid,
                        OvertimeBonus = 0,
                        Attendances = items

                    });
                }

                var calc = new PayrollCalculator();
                var payrollEmployees = new List<PayrollEmployee>();
                var payrollEarnings = new List<PayrollEarning>();
                var payrollDeductions = new List<PayrollDeduction>();
                if (!Records.Any() || !salaryList.Items.Any())
                {
                    await tx.RollbackAsync(ct);
                    AppLogger.Info($"No employee statutory records or salary data found for payroll processing.");
                    throw new InvalidOperationException("No employee statutory records found for payroll run.");

                }


                foreach (var emp in salaryList.Items)
                {

                    var stat = Records.FirstOrDefault(x => x.UserId == emp.UserId);
                    if (stat == null) continue;
                    var incomeTaxRecord = incomeTaxDeductionMonthDtos.FirstOrDefault(x => x.EmployeeCode == emp.EmployeeCode);

                    var result = calc.Calculate(emp, stat, dto.ProfessionalTax, incomeTaxRecord?.TaxDeductionAmount ?? 0);

                    var pe = new PayrollEmployee
                    {
                        PayrollRunId = payrollRun.PayrollRunId,
                        UserId = emp.UserId,
                        Gross = result.Gross,
                        TotalEarnings = result.TotalEarnings,
                        TotalDeductions = result.TotalDeductions,
                        NetPay = result.NetPay,
                        PayDays = result.PayDays,
                        Lopdays = result.LOPDays,
                        TotalDays = result.TotalDays


                    };
                    payrollEmployees.Add(pe);


                    foreach (var e in result.Earnings)
                        payrollEarnings.Add(new PayrollEarning
                        {
                            PayrollEmployee = pe,
                            ComponentCode = e.Code,
                            ComponentName = e.Name,
                            Amount = e.Amount
                        });

                    foreach (var d in result.Deductions)
                        payrollDeductions.Add(new PayrollDeduction
                        {
                            PayrollEmployee = pe,
                            ComponentCode = d.Code,
                            ComponentName = d.Name,
                            Amount = d.Amount
                        });
                }
                _context.PayrollEmployees.AddRange(payrollEmployees);
                _context.PayrollEarnings.AddRange(payrollEarnings);
                _context.PayrollDeductions.AddRange(payrollDeductions);
                payrollRun.Status = PayrollStatus.Finalized;
                await _context.SaveChangesAsync();
                await tx.CommitAsync(ct);
                AppLogger.Info($"Payroll process finalized for PayrollRunId: {payrollRun.PayrollRunId}");
                var auditFinalLogId = await _auditRepository.AddAsync(
                 nameof(PayrollRun),
                 payrollRun.PayrollRunId.ToString(),
                 null,
                 JsonSerializer.Serialize(ToAuditObject(payrollRun)),
                 $"Payroll process finalized by {currentUserId}",
                 currentUserId,
                 ct
             );
                payrollRun.ReasonId = auditFinalLogId;
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(ct);
                AppLogger.Error("Error occurred during payroll processing.", ex);
                throw;
            }
        }

        public async Task<SalarySlipDto> GetSalarySlipAsync(int userId, int month, int year)
        {

            var userDetails = await _statutoryReportRepo.GetUserDetailsAsync((int)userId, default);
            if (userDetails == null)
                throw new InvalidOperationException("User not found.");
            var userPersonals = await _personalData.GetByUserIdAsync(userId, default);
            var userIdentificationDetails = await _context.IdentificationDetails
                .Where(x => x.UserId == userId && x.IsActive)
                .FirstOrDefaultAsync();

            var userPersonal = userPersonals.FirstOrDefault();
            var userBankInfos = await _employeeBankInfoRepository.GetEmployeeBankByUserAsync(userId, default);
            var bankInfo = userBankInfos.Items.FirstOrDefault();
            List<int> userIds = new List<int> { userId };
            var salaryList = await _salaryRepo.GetSalaryBreakupListAsync(
                userDetails.CompanyId,
                userDetails.BranchId ?? 0, month, year,
                null,
                userIds,
                1,
                20
            );

            decimal annualBasic =
     decimal.TryParse(salaryList.Items.FirstOrDefault()?.Basic, out var parsed)
         ? parsed
         : 0m;
            decimal annualHra =
     decimal.TryParse(salaryList.Items.FirstOrDefault()?.Hra, out var parsedhra)
         ? parsedhra
         : 0m;
            decimal annualConveyance =
   decimal.TryParse(salaryList.Items.FirstOrDefault()?.Conveyance, out var parsedConv)
       ? parsedConv
       : 0m;
            decimal annualMedical =
   decimal.TryParse(salaryList.Items.FirstOrDefault()?.MedicalAllowance, out var parsedMed)
       ? parsedMed
       : 0m;
            decimal annualSpecialAllowance =
                  decimal.TryParse(salaryList.Items.FirstOrDefault()?.SpecialAllowance, out var parsedSpec)
       ? parsedSpec
       : 0m;
            var run = await _context.PayrollRuns
                .FirstOrDefaultAsync(x => x.Month == month && x.Year == year && x.Status == PayrollStatus.Finalized);

            if (run == null)
                throw new InvalidOperationException("Payroll run not found.");
            // return null; // or throw new Exception("Payroll run not found");

            var emp = await _context.PayrollEmployees
                .FirstOrDefaultAsync(x =>
                    x.PayrollRunId == run.PayrollRunId &&
                    x.UserId == userId);

            if (emp == null)
                throw new InvalidOperationException("Employee payroll data not found");

            var earnings = await _context.PayrollEarnings
                .Where(x => x.PayrollEmployeeId == emp.PayrollEmployeeId)
                .ToListAsync();

            var deductions = await _context.PayrollDeductions
                .Where(x => x.PayrollEmployeeId == emp.PayrollEmployeeId)
                .ToListAsync();

            return new SalarySlipDto
            {
                EmployeeName = userDetails.UserName,
                EmployeeCode = userDetails.EmployeeCode ?? "",
                MonthYear = $"{month:D2}-{year}",
                Designation = userDetails.Designation?.DesignationName ?? "",
                Grade = userDetails.Grade?.GradeName ?? "",
                DOJ = userPersonal != null && userPersonal.Dob.HasValue ? userPersonal.Dob.Value.ToString("dd-MM-yyyy") : string.Empty,
                Gross = emp.Gross,
                NetPay = emp.NetPay,
                TotalDays = emp.TotalDays ?? 0,
                PayDays = emp.PayDays,
                LOPDays = emp.Lopdays,
                MonthlyBasic = Math.Round(annualBasic / 12, 2, MidpointRounding.AwayFromZero),
                MonthlyHRA = Math.Round(annualHra / 12, 2, MidpointRounding.AwayFromZero),
                MonthlyConveyance = Math.Round(annualConveyance / 12, 2, MidpointRounding.AwayFromZero),
                MonthlyMedicalAllowance = Math.Round(annualMedical / 12, 2, MidpointRounding.AwayFromZero),
                MonthlySpecialAllowance = Math.Round(annualSpecialAllowance / 12, 2, MidpointRounding.AwayFromZero),
                BankAccountNo = bankInfo?.BankAccountNo ?? "",
                IFSCCode = bankInfo?.Ifsccode ?? "",
                BankName = bankInfo?.AccountName ?? "",
                PFNo = userIdentificationDetails?.Pfno ?? "",
                ESINo = userIdentificationDetails?.Esino ?? "",
                UAN = userIdentificationDetails?.Uan ?? "",
                Earnings = earnings.Select(x => new PayrollComponent
                {
                    Code = x.ComponentCode,
                    Name = x.ComponentName ?? "",
                    Amount = x.Amount
                }).ToList(),

                Deductions = deductions.Select(x => new PayrollComponent
                {
                    Code = x.ComponentCode ?? "",
                    Name = x.ComponentName ?? "",
                    Amount = x.Amount
                }).ToList()
            };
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
        public async Task<Dictionary<int, User>> GetUserDetailsByIdsAsync(
    List<int?> userIds,
    CancellationToken ct = default)
        {
            if (userIds == null || userIds.Count == 0)
                return new Dictionary<int, User>();

            var users = await (
                from u in _context.Users
                join d in _context.Departments on u.DepartmentId equals d.DepartmentId into dept
                from d in dept.DefaultIfEmpty()
                join des in _context.Designations on u.DesignationId equals des.DesignationId into desg
                from des in desg.DefaultIfEmpty()
                where userIds.Contains(u.UserId)
                      && u.IsActive == true
                select new User
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    EmployeeCode = u.EmployeeCode,

                    DepartmentId = u.DepartmentId,
                    Department = d,

                    DesignationId = u.DesignationId,
                    Designation = des
                }
            ).ToListAsync(ct);

            return users.ToDictionary(x => x.UserId);
        }

        public object ToAuditObject(PayrollRun p)
        {
            return new
            {
                p.PayrollRunId,
                p.CompanyId,
                p.BranchId,
                p.Month,
                p.Year,
                p.Status,
                p.CreatedBy,
                p.CreatedAt
            };
        }

        public async Task<List<PayrollRun>> GetPayrollFinalizedMonthList(
    int userId, int year,
    CancellationToken ct = default)
        {
            var payrollRuns = await (
                from pr in _context.PayrollRuns.AsNoTracking()
                join u in _context.Users.AsNoTracking()
                    on pr.CompanyId equals u.CompanyId
                where u.UserId == userId && pr.Year == year
                      && pr.BranchId == u.BranchId
                      && pr.Status == PayrollStatus.Finalized
                orderby pr.Year descending, pr.Month descending
                select pr
            ).ToListAsync(ct);

            //if (!payrollRuns.Any())
            //    throw new InvalidOperationException("User not found or no payroll data available.");

            return payrollRuns;
        }
        public async Task<List<PayrollRun>> GetPayrollMonthList(
    int userId, int year,
    CancellationToken ct = default)
        {
            var payrollRuns = await (
                from pr in _context.PayrollRuns.AsNoTracking()
                join u in _context.Users.AsNoTracking()
                    on pr.CompanyId equals u.CompanyId
                where u.UserId == userId && pr.Year == year && pr.Status == PayrollStatus.Finalized
                      && pr.BranchId == u.BranchId
                orderby pr.Year descending, pr.Month descending
                select pr
            ).ToListAsync(ct);

            //if (!payrollRuns.Any())
            //    throw new InvalidOperationException("User not found or no payroll data available.");

            return payrollRuns;
        }

        private async Task<List<IncomeTaxDeductionMonthDto>> ParseExcelFileAsync(
          IFormFile file,
          CancellationToken cancellationToken)
        {
            var excelRows = new List<IncomeTaxDeductionMonthDto>();

            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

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
                var taxAmount = worksheet.Cells[r, 4].Text?.Trim();
                decimal parsedTaxAmount = 0;

                if (string.IsNullOrWhiteSpace(empCode) && string.IsNullOrWhiteSpace(email))
                    continue;
                if (string.IsNullOrWhiteSpace(taxAmount))
                    continue;
                parsedTaxAmount = decimal.TryParse(taxAmount, out var tempTax) ? tempTax : 0;

                excelRows.Add(new IncomeTaxDeductionMonthDto
                {
                    EmployeeCode = empCode,
                    EmployeeName = empName,
                    Email = email,
                    TaxDeductionAmount = parsedTaxAmount
                });
            }

            return excelRows;
        }

       

        }
    }
