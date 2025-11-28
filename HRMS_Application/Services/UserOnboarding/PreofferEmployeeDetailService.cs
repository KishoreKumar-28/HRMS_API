using Azure.Storage.Blobs;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.UserOnboarding;
using HRMS_Domain.Utilities.WordDocProcessor;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using HRMS_Infrastructure.Repository.WordDocProcessor;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static HRMS_Infrastructure.Repository.WordDocProcessor.GemBoxWordDocProcessor;

namespace HRMS_Application.Services.UserOnboarding
{
    public class PreofferEmployeeDetailService:IPreofferEmployeeDetailService
    {
        private readonly IPreofferEmployeeDetail _preofferEmployeeDetail;
        private readonly IStatusRepository _statusRepository;
        private readonly IAuditRepository _auditRepository;
        private readonly CurrentUserAccessor _currentUser;
        private readonly IPreOfferMasterService _service;
        private readonly IPreOfferMasterRepo _preOfferRepo;
        private readonly ICandidateScreeningRepo _candidateRepo;
        private readonly IMRFRepo _mrfrepo;
        private readonly IFileUploadService _fileUploadService;
        private readonly IEmailSender _emailSender;
        private readonly PasswordResetOptions _resetOpt;
        public PreofferEmployeeDetailService(IPreofferEmployeeDetail preofferEmployeeDetail
            ,IStatusRepository statusRepository
            ,IAuditRepository auditRepository
            ,CurrentUserAccessor currentUserAccessor
            ,IPreOfferMasterService service
            ,IPreOfferMasterRepo preOfferRepo
            ,ICandidateScreeningRepo candidateRepo
            ,IMRFRepo mrfrepo
            , IFileUploadService fileUploadService
            , IEmailSender emailSender
            , IOptions<PasswordResetOptions> resetOpt
            )
        {
            _preofferEmployeeDetail = preofferEmployeeDetail;
            _statusRepository = statusRepository;
            _auditRepository = auditRepository;
            _currentUser = currentUserAccessor;
            _service = service;
            _preOfferRepo = preOfferRepo;
            _candidateRepo = candidateRepo;
            _mrfrepo = mrfrepo;
            _fileUploadService = fileUploadService;
            _emailSender = emailSender;
            _resetOpt = resetOpt.Value;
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

            var tempUser = await _preofferEmployeeDetail.GetTempUserByIdAsync(dto.TempUserId, ct);
            var recruiterName = string.Empty;
            var recruiter = await _preofferEmployeeDetail.GetByIdAsync(tempUser.CreatedBy, ct);
            recruiterName= recruiter != null ? $"{recruiter.Name} {recruiter.ShortName}" : string.Empty;
            var template = await _preOfferRepo.GetActiveTemplateAsync(tempUser.CompanyId, (short)tempUser.BranchId, ct);
            if (template == null)
                throw new ArgumentException("No template found for this company/branch.");
            var candidate = await _candidateRepo.GetByIdAsync(tempUser.CandidateId, ct);
            if (candidate == null)
                throw new ArgumentException("Candidate not found for this temp user.");
            var mrf = await _mrfrepo.GetByIdAsync(candidate.Mrfid, ct);
            string jobTitle = string.Empty;
            if (mrf != null)
                jobTitle = mrf.PositionName ?? string.Empty;
            var prefix= (candidate.Gender.ToLower()=="male")? "Mr.": (candidate.Gender.ToLower() == "female")? "Ms.":"";
            var placeholders = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
            {
                ["«Name»"] = candidate.CandidateName ?? "",
                ["«Prefix»"] = prefix,
                ["«LetterDate»"] = dto.OfferDate.ToString("dd-MMM-yyyy"),
                ["«DOJ»"] = (dto.Doj.ToString("dd-MMM-yyyy")),
                ["«LevelName»"] = candidate.Mrf.PositionName
              
            };
            //byte[] fileBytes = File.ReadAllBytes(@"C:\Documents\Template\Preoffer.docx");
            //string folderPath = @"C:\Documents\SavedTemplates";
            //string localfileName = $"offer_{tempUser.EmployeeCode}_{DateTime.UtcNow:yyyyMMddHHmmss}.docx";
            //string filePath = Path.Combine(folderPath, localfileName);

            byte[] fileBytes = GetBlobBytesFromUrlAsync(template.TemplateUrl).Result;

            WordEditResult wordEditResult = new WordEditResult();
            GemBoxWordDocProcessor gemBoxWordDocProcessor = new GemBoxWordDocProcessor();
            wordEditResult.UpdatedPdf = gemBoxWordDocProcessor.ReplaceTextInDocx(fileBytes, placeholders);



            ////// Create folder if not exists
            //Directory.CreateDirectory(folderPath);
            //await File.WriteAllBytesAsync(filePath, wordEditResult.UpdatedPdf);


            var base64Pdf = Convert.ToBase64String(wordEditResult.UpdatedPdf);
            var fileName = $"offer_{tempUser.EmployeeCode}_{DateTime.UtcNow:yyyyMMddHHmmss}.docx";
            string companyName = _currentUser?.CompanyName ?? tempUser.CompanyId.ToString();
            string branchName = tempUser.Branch.BranchName.ToString();
            string empCode = tempUser.EmployeeCode.ToString();
            string folderName = "offers";
            string url = $"{_resetOpt.BaseUrl}";
            
            string uploadedDocUrl = string.Empty;
            
           uploadedDocUrl = await _fileUploadService.UploadBase64FileAsync(base64Pdf, fileName, companyName, branchName, empCode, folderName);
            
            var oldpreofferEmployeeDetail = await _preofferEmployeeDetail.GetByTempUserIdAsync(dto.TempUserId, ct);
            var oldObject= ToAuditObject(oldpreofferEmployeeDetail);
            oldpreofferEmployeeDetail.OfferUrl = uploadedDocUrl;
            
            await _preofferEmployeeDetail.UpdateAsync(oldpreofferEmployeeDetail, ct);

            var auditIdNew = await _auditRepository.AddAsync(
               nameof(PreofferEmployeeDetail),
               id.ToString(),
               oldObject,
               JsonSerializer.Serialize(ToAuditObject(oldpreofferEmployeeDetail)),
               "Updated employee "+ tempUser.EmployeeCode + " offer letter in blob.",
               _currentUser.UserIdInt(),
               ct);
            oldpreofferEmployeeDetail.ReasonId = auditIdNew;
            await _preofferEmployeeDetail.UpdateAsync(oldpreofferEmployeeDetail, ct);

            Dictionary<string,KeyValuePair<string,string>> attachments = new Dictionary<string, KeyValuePair<string, string>>();
            attachments.Add(fileName,new KeyValuePair<string, string>("application/vnd.openxmlformats-officedocument.wordprocessingml.document", base64Pdf));
            if (tempUser != null)
            {
                var emailBody = EmailTemplates.BuildOfferLetterEmail(
                   candidate.CandidateName, candidate.Mrf.PositionName, StatusConstants.Released, dto.OfferDate.ToString("dd-MM-yyyy"),dto.OfferDate.AddDays(dto.OfferValidity).ToString("dd-MM-yyyy"),recruiterName,tempUser.TempUserId, url);
                await _emailSender.SendEmail(primaryToEmail: "muralitharan.s@kryptosinfosys.com", subject: "Your Official Offer Letter from Kryptos HRMS", bodyHtml: emailBody, attachments: attachments);
            }
            return true;
        }
        public async Task<byte[]> GetBlobBytesFromUrlAsync(string blobUrl)
        {
            var blobClient = new BlobClient(new Uri(blobUrl));

            using var ms = new MemoryStream();
            await blobClient.DownloadToAsync(ms);
            return ms.ToArray();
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

        public async Task<bool> UpdateAcceptOffer(int tempUserId, CancellationToken ct)
        {
            var oldpreofferEmployeeDetail = await _preofferEmployeeDetail.GetByTempUserIdAsync(tempUserId, ct);
            if (oldpreofferEmployeeDetail.PreofferStatusId.HasValue)
                return false;

            var acceptStatus = await _statusRepository.GetStatusByAction(StatusConstants.Accepted,ct);
            var oldObject = ToAuditObject(oldpreofferEmployeeDetail);
            oldpreofferEmployeeDetail.PreofferStatusId = acceptStatus.StatusId;

            await _preofferEmployeeDetail.UpdateAsync(oldpreofferEmployeeDetail, ct);

            var auditIdNew = await _auditRepository.AddAsync(
               nameof(PreofferEmployeeDetail),
               oldpreofferEmployeeDetail.PreofferEmpDetailId.ToString(),
               oldObject,
               JsonSerializer.Serialize(ToAuditObject(oldpreofferEmployeeDetail)),
               "The candidate " + oldpreofferEmployeeDetail.CandidateName + "  "+ StatusConstants.Accepted.ToString() + " the offer.",
               _currentUser.UserIdInt(),
               ct);
            oldpreofferEmployeeDetail.ReasonId = auditIdNew;
            await _preofferEmployeeDetail.UpdateAsync(oldpreofferEmployeeDetail, ct);
            return true;
        }
        public async Task<bool> UpdateRejectOffer(int tempUserId, CancellationToken ct)
        {
            var oldpreofferEmployeeDetail = await _preofferEmployeeDetail.GetByTempUserIdAsync(tempUserId, ct);
            if (oldpreofferEmployeeDetail.PreofferStatusId.HasValue)
                return false;

            var acceptStatus = await _statusRepository.GetStatusByAction(StatusConstants.Rejected, ct);
            var oldObject = ToAuditObject(oldpreofferEmployeeDetail);
            oldpreofferEmployeeDetail.PreofferStatusId = acceptStatus.StatusId;

            await _preofferEmployeeDetail.UpdateAsync(oldpreofferEmployeeDetail, ct);

            var auditIdNew = await _auditRepository.AddAsync(
               nameof(PreofferEmployeeDetail),
               oldpreofferEmployeeDetail.PreofferEmpDetailId.ToString(),
               oldObject,
               JsonSerializer.Serialize(ToAuditObject(oldpreofferEmployeeDetail)),
               "The candidate " + oldpreofferEmployeeDetail.CandidateName + "  " + StatusConstants.Rejected.ToString() + " the offer.",
               _currentUser.UserIdInt(),
               ct);
            oldpreofferEmployeeDetail.ReasonId = auditIdNew;
            await _preofferEmployeeDetail.UpdateAsync(oldpreofferEmployeeDetail, ct);
            return true;
        }
    }
}
