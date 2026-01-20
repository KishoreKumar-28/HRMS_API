using HRMS_Application.Interfaces.Payroll;
using HRMS_Domain.Models.DTOs.KnowledgeBase;
using HRMS_Domain.Models.DTOs.Payslip;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Payroll;
using HRMS_Infrastructure.Interfaces.StatutoryReport;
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

        public async Task<bool> AddSalaryBreakUpAsync(CreateSalaryBreakUpDto salaryBreakUp, int loggedUserId, CancellationToken ct = default)
        {
            ValidateSalaryBreakUpDto(salaryBreakUp);
            var recordExists = await _repo.IsDuplicateSalaryBreakUpAsync(salaryBreakUp.UserId, salaryBreakUp.EffectiveFromMonth, salaryBreakUp.EffectiveFromYear, ct);
            if (recordExists)
                throw new InvalidOperationException("Salary breakup for the given user and effective date already exists.");
            var entity = new SalaryBreakUp
            {
                UserId = salaryBreakUp.UserId,
                EmployeeCode = salaryBreakUp.EmployeeCode,
                AnnualCtc = salaryBreakUp.AnnualCtc,
                Basic = salaryBreakUp.Basic,
                Hra = salaryBreakUp.Hra,
                Conveyance = salaryBreakUp.Conveyance,
                MedicalAllowance = salaryBreakUp.MedicalAllowance,
                SpecialAllowance = salaryBreakUp.SpecialAllowance,
                ProvidentFund = salaryBreakUp.ProvidentFund,
                Esi = salaryBreakUp.Esi,
                ProvidentFundEmployee = salaryBreakUp.ProvidentFundEmployee,
                Esiemployee = salaryBreakUp.EsiEmployee,
                Gratuity = salaryBreakUp.Gratuity,
                PerformanceLinkedPay = salaryBreakUp.PerformanceLinkedPay,
                RetentionPay = salaryBreakUp.RetentionPay,
                HealthInsurance = salaryBreakUp.HealthInsurance,
                GrossSalary = salaryBreakUp.GrossSalary,
                FinancialYearStartMonth = salaryBreakUp.FinancialYearStartMonth,
                EffectiveFromMonth = salaryBreakUp.EffectiveFromMonth,
                EffectiveFromYear = salaryBreakUp.EffectiveFromYear,
                IsActive = true,
                CreatedBy = loggedUserId,
                CreatedAt = DateTime.UtcNow
            };
          


            var id = await _repo.AddAsync(entity, ct);
            if (id <= 0)
                throw new InvalidOperationException("Failed to create knowledge base master.");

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

        private static void ValidateSalaryBreakUpDto(CreateSalaryBreakUpDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid data.");

            if(dto.UserId <= 0)
                throw new ArgumentException("UserId must be a positive integer.", nameof(dto.UserId));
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
