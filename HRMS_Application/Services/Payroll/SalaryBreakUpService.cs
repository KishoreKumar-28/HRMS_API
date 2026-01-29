using HRMS_Application.Interfaces.Payroll;
using HRMS_Domain.Models.DTOs.KnowledgeBase;
using HRMS_Domain.Models.DTOs.Payslip;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.UserOnboarding;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Payroll;
using HRMS_Infrastructure.Interfaces.StatutoryReport;
using Microsoft.AspNetCore.Http;
using Microsoft.Office.Interop.Word;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Payroll
{
    public class SalaryBreakUpService: ISalaryBreakUpService
    {
        private readonly ISalaryBreakUpRepo _repo;
        private readonly IAuditRepository _auditRepository;
        public SalaryBreakUpService(ISalaryBreakUpRepo repo,IAuditRepository auditRepository)
        {
           _repo = repo;
            _auditRepository = auditRepository;
        }

        //        public async Task<bool> SalaryBreakupBulkExcelUploadAsync(CreateSalaryBreakBulkInDto dto, int loggedUserId,Guid companyId,short branchId, CancellationToken ct = default)
        //        {

        //            if(dto.file != null && dto.file.Length > 0)
        //            {
        //                var excelData = await ParseExcelFileAsync(dto.file, ct);

        //                var users = await _repo.GetUserListAsync(
        //                    companyId,
        //                    branchId,null,null,
        //                    ct);
        //                List<CreateSalaryBreakUpIn> salaryBreakupList = new List<CreateSalaryBreakUpIn>();
        //                foreach (var row in excelData)
        //                {
        //                    var user = users.FirstOrDefault(u => (!string.IsNullOrWhiteSpace(row.EmployeeCode) && u.EmployeeCode == row.EmployeeCode)
        //                                                        || (!string.IsNullOrWhiteSpace(row.Email) && u.Email == row.Email));
        //                    if (user == null)
        //                    {
        //                        throw new InvalidOperationException($"No matching user found for Employee Code: {row.EmployeeCode} or Email: {row.Email}.");
        //                    }
        //                    var salaryBreakUpDto = new CreateSalaryBreakUpIn
        //                    {
        //                        UserId = user.UserId,
        //                        EmployeeCode = user.EmployeeCode,
        //                        AnnualCtc = Convert.ToDecimal(row.AnnualCTC),
        //                        pfMonthly = Convert.ToDecimal(row.PFMonthly),
        //                        esiMonthly = Convert.ToDecimal(row.ESIMonthly),
        //                        pfEmployeeMonthly = Convert.ToDecimal(row.EmployeePFMonthly),
        //                        esiEmployeeMonthly = Convert.ToDecimal(row.EmployeeESIMonthly),
        //                        RetentionPay = Convert.ToDecimal(row.RetentionPay),
        //                        PerformanceLinkedPay = Convert.ToDecimal(row.PerformanceLinkedPay),
        //                        HealthInsurance = Convert.ToDecimal(row.HealthInsurance),
        //                        IsEsiApplicable = row.IsEsiApplicable,
        //                        FinancialYearStartMonth = dto.FinancialYearStartMonth,
        //                        EffectiveFromMonth = dto.EffectiveFromMonth,
        //                        EffectiveFromYear = dto.EffectiveFromYear
        //};
        //                    salaryBreakupList.Add(salaryBreakUpDto);
        //                }
        //                foreach (var salaryBreakUp in salaryBreakupList)
        //                {
        //                    await AddSalaryBreakUpAsync(salaryBreakUp, loggedUserId, ct);
        //                }
        //                return true;
        //            }
        //            else if(dto.file == null || dto.file.Length==0)
        //            {
        //                throw new ArgumentNullException("File is required for bulk upload.");
        //            }
        //            return false;
        //        }

        //      private async Task<List<SalaryBreakUpBulkExcelUploadDto>> ParseExcelFileAsync(
        //IFormFile file,
        //CancellationToken cancellationToken)
        //      {
        //          var excelRows = new List<SalaryBreakUpBulkExcelUploadDto>();

        //          ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        //          using var stream = new MemoryStream();
        //          await file.CopyToAsync(stream, cancellationToken);
        //          stream.Position = 0;

        //          using var package = new ExcelPackage(stream);
        //          var worksheet = package.Workbook.Worksheets.FirstOrDefault()
        //                          ?? throw new InvalidOperationException("No worksheet found.");

        //          int totalRows = worksheet.Dimension.Rows;

        //          for (int r = 2; r <= totalRows; r++)
        //          {
        //              var empCode = worksheet.Cells[r, 1].Text?.Trim();
        //              var empName = worksheet.Cells[r, 2].Text?.Trim();
        //              var email = worksheet.Cells[r, 3].Text?.Trim();
        //              var annualCTC = worksheet.Cells[r, 4].Text?.Trim();
        //              var pfMonthly = worksheet.Cells[r, 5].Text?.Trim();
        //              var empPFMonthly = worksheet.Cells[r, 6].Text?.Trim();
        //              var isESI = worksheet.Cells[r, 7].Text?.Trim();
        //              var esiMonthly = worksheet.Cells[r, 8].Text?.Trim();
        //              var empESIMonthly = worksheet.Cells[r, 9].Text?.Trim();
        //              var retentionPay = worksheet.Cells[r, 10].Text?.Trim();
        //              var performancePay = worksheet.Cells[r, 11].Text?.Trim();
        //              var healthInsurance = worksheet.Cells[r, 12].Text?.Trim();

        //              if (string.IsNullOrWhiteSpace(empCode) && string.IsNullOrWhiteSpace(email))
        //                  continue;
        //              if(string.IsNullOrWhiteSpace(annualCTC))
        //                  throw new InvalidOperationException($"Annual CTC is required for employee code: {empCode}.");
        //              if(string.IsNullOrWhiteSpace(pfMonthly))
        //                  throw new InvalidOperationException($"PF Monthly is required for employee code: {empCode}.");
        //              if(string.IsNullOrWhiteSpace(isESI))
        //                  isESI= "false";
        //              if (isESI.ToLower() != "true" && isESI.ToLower() != "false")
        //                  throw new InvalidOperationException($"Is ESI Applicable must be 'true' or 'false' for employee code: {empCode}.");
        //              if(isESI.ToLower() == "true" && string.IsNullOrWhiteSpace(esiMonthly))
        //                  throw new InvalidOperationException($"ESI Monthly is required for employee code: {empCode} as ESI is applicable.");
        //              if(isESI.ToLower() == "false")
        //                  esiMonthly = "0";
        //              if (string.IsNullOrWhiteSpace(empESIMonthly))
        //                  empESIMonthly = "0";
        //              if (string.IsNullOrWhiteSpace(retentionPay))
        //                  retentionPay = "0";
        //              if (string.IsNullOrWhiteSpace(performancePay))
        //                  performancePay = "0";
        //              if (string.IsNullOrWhiteSpace(healthInsurance))
        //                  healthInsurance = "0";

        //              excelRows.Add(new SalaryBreakUpBulkExcelUploadDto
        //              {
        //                  EmployeeCode = empCode,
        //                  EmployeeName = empName,
        //                  Email = email,
        //                  AnnualCTC = annualCTC,
        //                  PFMonthly = pfMonthly,
        //                  ESIMonthly = esiMonthly,
        //                  EmployeePFMonthly = empPFMonthly,
        //                  EmployeeESIMonthly = empESIMonthly,
        //                  RetentionPay = retentionPay,
        //                  PerformanceLinkedPay = performancePay,
        //                  HealthInsurance = healthInsurance,
        //                  IsEsiApplicable = isESI.ToLower() == "true"
        //              });
        //          }

        //          return excelRows;
        //      }


        public async Task<BulkUploadResultDto> SalaryBreakupBulkExcelUploadAsync(CreateSalaryBreakBulkInDto dto, int loggedUserId, Guid companyId, short branchId, CancellationToken ct = default)
        {
            return await _repo.SalaryBreakupBulkExcelUploadAsync(dto, loggedUserId, companyId, branchId, ct);
        }

        public async Task<bool> AddSalaryBreakUpAsync(CreateSalaryBreakUpIn salaryBreakUp, int loggedUserId, CancellationToken ct = default)
        {
            AppLogger.Info($"Creating salary breakup details of user.User Id: {salaryBreakUp.UserId}, IsEsiApplicable: {salaryBreakUp.IsEsiApplicable}");
            ValidateSalaryBreakUpDto(salaryBreakUp);
            AppLogger.Info("Validation of salary breakup input data successful.");
            var recordExists = await _repo.IsDuplicateSalaryBreakUpAsync(salaryBreakUp.UserId, salaryBreakUp.EffectiveFromMonth, salaryBreakUp.EffectiveFromYear, ct);
            if (recordExists)
            {
                AppLogger.Warn($"Salary breakup for the given user and effective date already exists.UserId : {salaryBreakUp.UserId}, EffectiveFromMonth:{salaryBreakUp.EffectiveFromMonth},EffectiveFromYear :{salaryBreakUp.EffectiveFromYear}");
                throw new InvalidOperationException("Salary breakup for the given user and effective date already exists.");
            }


            //Salary Breakup calculation logic can be added here before creating the entity
            CreateSalaryBreakUpDto dto = new CreateSalaryBreakUpDto();
            SalaryCalculation salaryCalculation = new SalaryCalculation();
            if (salaryBreakUp.IsEsiApplicable)
            {
                ESISalaryBreakupResult eSISalaryBreakupResult=new ESISalaryBreakupResult();     
                eSISalaryBreakupResult = salaryCalculation.CalculateESISalaryMonthlyBreakup(salaryBreakUp.AnnualCtc,salaryBreakUp.pfMonthly,salaryBreakUp.PerformanceLinkedPay,salaryBreakUp.RetentionPay,salaryBreakUp.HealthInsurance);
                dto.AnnualCtc = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.AnnualCTC);
                dto.Basic = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.Basic);
                dto.Hra = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.HRA);
                dto.Conveyance = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.Conveyance);
                dto.MedicalAllowance = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.MedicalAllowance);
                dto.SpecialAllowance = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.SpecialAllowance);
                dto.ProvidentFund = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.PFEmployerAnnual);
                dto.Esi = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.EmployerESI*12);
                dto.ProvidentFundEmployee = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.PFEmployerAnnual);
                dto.EsiEmployee = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.EmployerESI * 12);
                dto.Gratuity = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.Gratuity);
                dto.PerformanceLinkedPay = SalaryCryptoHelper.Encrypt(salaryBreakUp.PerformanceLinkedPay);
                dto.RetentionPay = SalaryCryptoHelper.Encrypt(salaryBreakUp.RetentionPay);
                dto.HealthInsurance = SalaryCryptoHelper.Encrypt(salaryBreakUp.HealthInsurance);
                dto.GrossSalary = SalaryCryptoHelper.Encrypt(eSISalaryBreakupResult.CTCForSalary);
                dto.FinancialYearStartMonth = salaryBreakUp.FinancialYearStartMonth;
                dto.EffectiveFromMonth = salaryBreakUp.EffectiveFromMonth;
                dto.EffectiveFromYear = salaryBreakUp.EffectiveFromYear;
                
            }
            else
            {
                SalaryBreakupResult salaryBreakupResult = new SalaryBreakupResult();
                salaryBreakupResult = salaryCalculation.CalculateSalaryBreakup(salaryBreakUp.AnnualCtc, salaryBreakUp.pfMonthly, salaryBreakUp.PerformanceLinkedPay, salaryBreakUp.RetentionPay, salaryBreakUp.HealthInsurance);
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
                dto.PerformanceLinkedPay = SalaryCryptoHelper.Encrypt(salaryBreakUp.PerformanceLinkedPay);
                dto.RetentionPay = SalaryCryptoHelper.Encrypt(salaryBreakUp.RetentionPay);
                dto.HealthInsurance = SalaryCryptoHelper.Encrypt(salaryBreakUp.HealthInsurance);
                dto.GrossSalary = SalaryCryptoHelper.Encrypt(salaryBreakupResult.CTCForSalary);
                dto.FinancialYearStartMonth = salaryBreakUp.FinancialYearStartMonth;
                dto.EffectiveFromMonth = salaryBreakUp.EffectiveFromMonth;
                dto.EffectiveFromYear = salaryBreakUp.EffectiveFromYear;
            }

            AppLogger.Info("Salary breakup calculation completed successfully.");
            var entity = new SalaryBreakUp
            {
                UserId = salaryBreakUp.UserId,
                EmployeeCode = salaryBreakUp.EmployeeCode,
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
                FinancialYearStartMonth = salaryBreakUp.FinancialYearStartMonth,
                EffectiveFromMonth = salaryBreakUp.EffectiveFromMonth,
                EffectiveFromYear = salaryBreakUp.EffectiveFromYear,
                IsActive = true,
                CreatedBy = loggedUserId,
                CreatedAt = DateTime.UtcNow
            };
          
            var id = await _repo.AddAsync(entity, ct);
            if (id <= 0)
            {
                AppLogger.Info("Failed to create salary breakup details of user.");
                throw new InvalidOperationException("Failed to create salary breakup details of user.");
            }
               
            AppLogger.Info($"Successfully created salary breakup details of user. SalaryBreakUpId: {id}");
            var auditId = await _auditRepository.AddAsync(
                nameof(DocumentTypeMaster),
                id.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                "Created new knowledge base master",
                loggedUserId,
                ct);

            entity.ReasonId = (int?)auditId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }

        private static void ValidateSalaryBreakUpDto(CreateSalaryBreakUpIn dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid data.");

            if(dto.UserId <= 0)
                throw new ArgumentException("UserId must be a positive integer.", nameof(dto.UserId));
            if(dto.AnnualCtc <= 0)
                throw new ArgumentException("AnnualCtc must be a positive decimal.", nameof(dto.AnnualCtc));
            if(dto.pfMonthly < 0)
                throw new ArgumentException("pfMonthly cannot be negative.", nameof(dto.pfMonthly));
            if(dto.esiMonthly < 0)  
                throw new ArgumentException("esiMonthly cannot be negative.", nameof(dto.esiMonthly));
            if(dto.pfEmployeeMonthly < 0)
                throw new ArgumentException("pfEmployeeMonthly cannot be negative.", nameof(dto.pfEmployeeMonthly));
            if(dto.RetentionPay < 0)
                throw new ArgumentException("RetentionPay cannot be negative.", nameof(dto.RetentionPay));
            if(dto.PerformanceLinkedPay < 0)
                throw new ArgumentException("PerformanceLinkedPay cannot be negative.", nameof(dto.PerformanceLinkedPay));
            if(dto.HealthInsurance < 0)
                throw new ArgumentException("HealthInsurance cannot be negative.", nameof(dto.HealthInsurance));
            if(dto.IsEsiApplicable != true && dto.IsEsiApplicable != false)
                throw new ArgumentException("IsEsiApplicable must be a boolean value.", nameof(dto.IsEsiApplicable));
            if(dto.TempUserId.HasValue && dto.TempUserId <= 0)
                throw new ArgumentException("TempUserId must be a positive integer if provided.", nameof(dto.TempUserId));
            if(dto.EmployeeCode == null)
                throw new ArgumentException("EmployeeCode cannot be null.", nameof(dto.EmployeeCode));
            if(dto.HealthInsurance> dto.AnnualCtc)
                throw new ArgumentException("HealthInsurance cannot be greater than AnnualCtc.", nameof(dto.HealthInsurance));
            if(dto.PerformanceLinkedPay > dto.AnnualCtc)
                throw new ArgumentException("PerformanceLinkedPay cannot be greater than AnnualCtc.", nameof(dto.PerformanceLinkedPay));
            if(dto.RetentionPay > dto.AnnualCtc)
                throw new ArgumentException("RetentionPay cannot be greater than AnnualCtc.", nameof(dto.RetentionPay));
            if(dto.pfMonthly * 12 > dto.AnnualCtc)
                throw new ArgumentException("Annual PF contribution cannot be greater than AnnualCtc.", nameof(dto.pfMonthly));
            if(dto.esiMonthly * 12 > dto.AnnualCtc)
                throw new ArgumentException("Annual ESI contribution cannot be greater than AnnualCtc.", nameof(dto.esiMonthly));
            if(dto.pfEmployeeMonthly * 12 > dto.AnnualCtc)
                throw new ArgumentException("Annual Employee PF contribution cannot be greater than AnnualCtc.", nameof(dto.pfEmployeeMonthly));
            if(dto.esiEmployeeMonthly * 12 > dto.AnnualCtc)
                throw new ArgumentException("Annual Employee ESI contribution cannot be greater than AnnualCtc.", nameof(dto.esiEmployeeMonthly));
            if(dto.IsEsiApplicable== false && dto.esiMonthly > 0)
                throw new ArgumentException("ESI Monthly contribution must be zero if ESI is not applicable.", nameof(dto.esiMonthly));
            if(dto.IsEsiApplicable== false && dto.esiEmployeeMonthly > 0)
                throw new ArgumentException("Employee ESI Monthly contribution must be zero if ESI is not applicable.", nameof(dto.esiEmployeeMonthly));

            if (string.IsNullOrWhiteSpace(dto.EmployeeCode))
                throw new ArgumentException("EmployeeCode is required.", nameof(dto.EmployeeCode));
            if(dto.FinancialYearStartMonth < 1 || dto.FinancialYearStartMonth > 12)
                throw new ArgumentException("FinancialYearStartMonth must be between 1 and 12.", nameof(dto.FinancialYearStartMonth));
            if(dto.EffectiveFromMonth < 1 || dto.EffectiveFromMonth > 12)
                throw new ArgumentException("EffectiveFromMonth must be between 1 and 12.", nameof(dto.EffectiveFromMonth));
            if(dto.EffectiveFromYear < 1900 || dto.EffectiveFromYear > DateTime.UtcNow.Year + 5)
                throw new ArgumentException("EffectiveFromYear is out of valid range.", nameof(dto.EffectiveFromYear));

        }

        public static object ToAuditObject(SalaryBreakUp s)
        {
            return new
            {
                s.SalaryBreakUpId,
                s.UserId,
                s.EmployeeCode,

                s.AnnualCtc,
                s.Basic,
                s.Hra,
                s.Conveyance,
                s.MedicalAllowance,
                s.SpecialAllowance,
                s.ProvidentFund,
                s.Esi,
                s.ProvidentFundEmployee,
                s.Esiemployee,
                s.Gratuity,
                s.PerformanceLinkedPay,
                s.RetentionPay,
                s.HealthInsurance,
                s.GrossSalary,

                s.FinancialYearStartMonth,
                s.EffectiveFromMonth,
                s.EffectiveFromYear,

                s.IsActive
            };
        }

        public async Task<PagedResult<SalaryBreakupDto>> GetSalaryBreakupListAsync(
    Guid companyId,
    int branchId,
    short? departmentId = null,
    List<int>? userIds = null, int? pageNo = 1, int? pageSize = 20,
    CancellationToken ct = default)
        {
            return await _repo.GetSalaryBreakupListAsync(companyId, branchId, departmentId, userIds, pageNo,pageSize, ct);
        }
    }
}
