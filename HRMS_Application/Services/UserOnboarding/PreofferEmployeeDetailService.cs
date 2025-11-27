using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.UserOnboarding;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserOnboarding
{
    public class PreofferEmployeeDetailService:IPreofferEmployeeDetailService
    {
        private readonly IPreofferEmployeeDetail _preofferEmployeeDetail;
        private readonly IStatusRepository _statusRepository;
        private readonly IAuditRepository _auditRepository;
        private readonly CurrentUserAccessor _currentUser;
        public PreofferEmployeeDetailService(IPreofferEmployeeDetail preofferEmployeeDetail
            ,IStatusRepository statusRepository
            ,IAuditRepository auditRepository
            ,CurrentUserAccessor currentUserAccessor)
        {
            _preofferEmployeeDetail = preofferEmployeeDetail;
            _statusRepository = statusRepository;
            _auditRepository = auditRepository;
            _currentUser = currentUserAccessor;
        }

        #region Salary Breakup Operations
        public SalaryBreakupResult CalculateSalaryBreakup(
    decimal annualCTC,
    decimal pfMonthly,
    decimal performancePay,
    decimal retentionPay,
    decimal medicalInsurance)
        {
            SalaryCalculation salaryCalculation = new SalaryCalculation();
            return salaryCalculation.CalculateSalaryBreakup(annualCTC, pfMonthly, performancePay, retentionPay, medicalInsurance);
        }

        public ESISalaryBreakupResult CalculateESISalaryBreakup(
      decimal annualCTC,
      decimal pfMonthly,
      decimal performancePay,
      decimal retentionPay,
      decimal medicalInsurance)
        {
            SalaryCalculation salaryCalculation = new SalaryCalculation();
            return salaryCalculation.CalculateESISalaryMonthlyBreakup(annualCTC, pfMonthly, performancePay, retentionPay, medicalInsurance);
        }
        #endregion


        #region Create

        public async Task<bool> CreatePreofferEmployeeDetailAsync(PreofferEmployeeDetailCreateDto dto, CancellationToken ct)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "PreofferEmployeeDetail DTO cannot be null.");
            if(dto.TempUserId <= 0)
                throw new ArgumentException("Invalid TempUserId.", nameof(dto.TempUserId));
            bool exists = await _preofferEmployeeDetail.ExistsByTempUserIdAsync(dto.TempUserId, ct);
            if (exists)
                throw new InvalidOperationException("A preoffer document already exists for this user.");
            var entity = new PreofferEmployeeDetail
            {
                AnnualCtc = dto.AnnualCtc,
                BandId = dto.BandId,
                CandidateName = dto.CandidateName,
                CostCenterId = dto.CostCenterId,
                Doj = dto.Doj,
                EmpTypId = dto.EmpTypId,    
                EndDate = dto.EndDate,
                GradeId = dto.GradeId,
                HasEsi = dto.HasEsi,
                OfferDate = dto.OfferDate,
                OfferValidity = dto.OfferValidity,
                PayFrequency = dto.PayFrequency,
                PerformanceLinkedPay = dto.PerformanceLinkedPay,
                PreofferStatusId = dto.PreofferStatusId,
                ProbationPeriod = dto.ProbationPeriod,
                RetentionPay = dto.RetentionPay,
                SplitMethod = dto.SplitMethod,
                TempUserId = dto.TempUserId,
                TranineePeriod = dto.TranineePeriod,
                PostofferStatusId = dto.PostofferStatusId,                       
                CreatedBy = _currentUser.UserIdInt(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var id = await _preofferEmployeeDetail.AddAsync(entity, ct);

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferEmployeeDetail),
                id.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                "Created new Preoffer Employee Detail",
                _currentUser.UserIdInt(),
                ct);

            entity.ReasonId = auditId;
            await _preofferEmployeeDetail.UpdateAsync(entity, ct);
            return true;
        }

        public PreofferEmployeeDetailAuditDto ToAuditObject(PreofferEmployeeDetail entity)
        {
            if (entity == null) return null;

            return new PreofferEmployeeDetailAuditDto
            {
                PreofferEmpDetailId = entity.PreofferEmpDetailId,
                TempUserId = entity.TempUserId,

                // Business Fields
                Doj = entity.Doj,
                OfferDate = entity.OfferDate,
                OfferValidity = entity.OfferValidity,
                BandId = entity.BandId,
                GradeId = entity.GradeId,
                CostCenterId = entity.CostCenterId,
                EmpTypId = entity.EmpTypId,
                ProbationPeriod = entity.ProbationPeriod,
                TranineePeriod = entity.TranineePeriod,
                EndDate = entity.EndDate,

                // Salary Components
                AnnualCtc = entity.AnnualCtc,
                Basic = entity.Basic,
                Hra = entity.Hra,
                Conveyance = entity.Conveyance,
                MedicalAllowance = entity.MedicalAllowance,
                SpecialAllowance = entity.SpecialAllowance,
                ProvidentFund = entity.ProvidentFund,
                Esi = entity.Esi,
                Gratuity = entity.Gratuity,
                PerformanceLinkedPay = entity.PerformanceLinkedPay,
                RetentionPay = entity.RetentionPay,
                HealthInsurance = entity.HealthInsurance,
                GrossSalary = entity.GrossSalary,

                // Candidate Info
                CandidateName = entity.CandidateName,
                HasEsi = entity.HasEsi,
                PayFrequency = entity.PayFrequency,
                SplitMethod = entity.SplitMethod,

                // Status Fields
                PreofferStatusId = entity.PreofferStatusId,
                PostofferStatusId = entity.PostofferStatusId,
                IsActive = entity.IsActive,

                // Audit Metadata
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                EditedBy = entity.EditedBy,
                EditedAt = entity.EditedAt,
                ReasonId = entity.ReasonId
            };
        }

        public async Task<bool> UpdatePreofferEmployeeDetailAsync(PreofferEmployeeDetailUpdateDto dto, CancellationToken ct)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "PreofferEmployeeDetail DTO cannot be null.");
            if (dto.TempUserId <= 0)
                throw new ArgumentException("Invalid TempUserId.", nameof(dto.TempUserId));
            var exists = await _preofferEmployeeDetail.GetByTempUserIdAsync(dto.TempUserId, ct);
            if (exists==null)
                throw new InvalidOperationException("A preoffer document not exists for this user.");
            var oldObject = ToAuditObject(exists);
            exists.AnnualCtc = dto.AnnualCtc;
            exists.BandId = dto.BandId;
            exists.CandidateName = dto.CandidateName;
            exists.CostCenterId = dto.CostCenterId;
            exists.Doj = dto.Doj;
            exists.EmpTypId = dto.EmpTypId;
            exists.EndDate = dto.EndDate;
            exists.GradeId = dto.GradeId;
            exists.HasEsi = dto.HasEsi;
            exists.OfferDate = dto.OfferDate;
            exists.OfferValidity = dto.OfferValidity;
            exists.PayFrequency = dto.PayFrequency;
            exists.PerformanceLinkedPay = dto.PerformanceLinkedPay;
            exists.PreofferStatusId = dto.PreofferStatusId;
            exists.ProbationPeriod = dto.ProbationPeriod;
            exists.RetentionPay = dto.RetentionPay;
            exists.SplitMethod = dto.SplitMethod;
            exists.TempUserId = dto.TempUserId;
            exists.TranineePeriod = dto.TranineePeriod;
            exists.PostofferStatusId = dto.PostofferStatusId;
            exists.EditedBy = _currentUser.UserIdInt();
            exists.EditedAt = DateTime.UtcNow;
            exists.IsActive = true;
           

           await _preofferEmployeeDetail.UpdateAsync(exists, ct);

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferEmployeeDetail),
                exists.PreofferEmpDetailId.ToString(),
                oldObject,
                JsonSerializer.Serialize(ToAuditObject(exists)),
                dto.Reason??"Update new Preoffer Employee Detail",
                _currentUser.UserIdInt(),
                ct);

            exists.ReasonId = auditId;
            await _preofferEmployeeDetail.UpdateAsync(exists, ct);
            return true;
        }

        #endregion

        public async Task<PreofferEmployeeDetailDto?> GetPreofferEmployeeDetailByTempUserIdAsync(int tempUserId, CancellationToken ct)
        {
            var entity = await _preofferEmployeeDetail.GetByTempUserIdAsync(tempUserId, ct);
            if (entity == null)
                return null;
            return new PreofferEmployeeDetailDto
            {
                PreofferEmpDetailId = entity.PreofferEmpDetailId,
                TempUserId = entity.TempUserId,
                Doj = entity.Doj,
                OfferDate = entity.OfferDate,
                OfferValidity = entity.OfferValidity,
                BandId = entity.BandId,
                GradeId = entity.GradeId,
                CostCenterId = entity.CostCenterId,
                EmpTypId = entity.EmpTypId,
                ProbationPeriod = (short)entity.ProbationPeriod,
                TranineePeriod = (short)entity.TranineePeriod,
                EndDate = (DateTime)entity.EndDate,
                AnnualCtc = (decimal)entity.AnnualCtc,
                Basic = (decimal)entity.Basic,
                HRA = (decimal)entity.Hra,
                Conveyance = (decimal)entity.Conveyance,
                MedicalAllowance = (decimal)entity.MedicalAllowance,
                SpecialAllowance = (decimal)entity.SpecialAllowance,
                ProvidentFund = (decimal)entity.ProvidentFund,
                Esi = (decimal)entity.Esi,
                Gratuity = (decimal)entity.Gratuity,
                PerformanceLinkedPay = (decimal)entity.PerformanceLinkedPay,
                RetentionPay = (decimal)entity.RetentionPay,
                HealthInsurance = (decimal)entity.HealthInsurance,
                GrossSalary = (decimal)entity.GrossSalary,
                CandidateName = entity.CandidateName,
                HasEsi = (bool)entity.HasEsi,
                PayFrequency = entity.PayFrequency,
                SplitMethod = entity.SplitMethod,
                PreofferStatusId =  entity.PreofferStatusId,
                PostofferStatusId = entity.PostofferStatusId
            };
        }
    }
}
