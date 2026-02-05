using Azure.Storage.Blobs;
using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Application.Interfaces.Template;
using HRMS_Application.Interfaces.TemplateType;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.Email;
using HRMS_Domain.Models.DTOs.FileUpload;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.Helpers;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.UserOnboarding;
using HRMS_Domain.Utilities.WordDocProcessor;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using HRMS_Infrastructure.Repository.WordDocProcessor;
using Microsoft.Extensions.Options;
using System.Data;
using System.Text.Json;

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
        private readonly ICandidateScreeningService _candidateService;
        private readonly ICandidateScreeningRepo _candidateRepo;
        private readonly IMRFRepo _mrfrepo;
        private readonly IFileUploadService _fileUploadService;
        private readonly IEmailSender _emailSender;
        private readonly PasswordResetOptions _resetOpt;
        private readonly SendGridOptions _sendGridOptions;
        private readonly ITemplateTypeService _templateTypeService;
        private readonly ITemplateService _templateService;
        private readonly IServiceProvider _serviceProvider;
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
            , IOptions<SendGridOptions> sendGridOptions
            , ITemplateTypeService templateTypeService
            , ITemplateService templateService
            ,ICandidateScreeningService candidateService
            ,IServiceProvider serviceProvider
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
            _sendGridOptions = sendGridOptions.Value;
            _templateTypeService = templateTypeService;
            _templateService = templateService;
            _candidateService = candidateService;
            _serviceProvider = serviceProvider;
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
            
            var tempUser = await _preofferEmployeeDetail.GetTempUserByIdAsync(dto.TempUserId, ct);
            if(tempUser == null)
                throw new ArgumentException("Temp User not found for this temp user.");
            var candidate = await _candidateRepo.GetByIdAsync(tempUser.CandidateId, ct);
            if (candidate == null)
                throw new ArgumentException("Candidate not found for this temp user.");
            
            var templateType = await _templateTypeService.GetNameAsync(TemplateTypeConstants.Offer, ct);
            if(templateType == null)
                throw new ArgumentException("Offer template type not found.");
            var templateMst = await _templateService.PagedListAsync(templateType.TemplateTypeId, true, null, 1, 10, false, tempUser.CompanyId, (short)tempUser.BranchId, ct);
            var template = templateMst.Items.FirstOrDefault();
            
            if (template == null)
                throw new ArgumentException("No template found for this company/branch.");
            var entity = new PreofferEmployeeDetail
            {
                AnnualCtc = SalaryCryptoHelper.Encrypt(dto.AnnualCtc),            
                BandId = dto.BandId,                
                CandidateName = dto.CandidateName,
                CostCenterId = dto.CostCenterId,
                Doj = DateTime.SpecifyKind(dto.Doj, DateTimeKind.Utc),
                OfferDate = DateTime.SpecifyKind(dto.OfferDate, DateTimeKind.Utc),
                EndDate = DateTime.SpecifyKind(dto.EndDate, DateTimeKind.Utc),
                EmpTypId = dto.EmpTypId,    
                GradeId = dto.GradeId,
                HasEsi = dto.HasEsi,
                OfferValidity = dto.OfferValidity,
                PayFrequency = dto.PayFrequency,
                PerformanceLinkedPay = SalaryCryptoHelper.Encrypt(dto.PerformanceLinkedPay),
                PreofferStatusId = dto.PreofferStatusId,
                ProbationPeriod = dto.ProbationPeriod,
                RetentionPay = SalaryCryptoHelper.Encrypt(dto.RetentionPay),
                SplitMethod = dto.SplitMethod,
                TempUserId = dto.TempUserId,
                TranineePeriod = dto.TranineePeriod,
                PostofferStatusId = dto.PostofferStatusId,                       
                CreatedBy = _currentUser.UserIdInt(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                Basic = SalaryCryptoHelper.Encrypt(dto.Basic),
                Conveyance = SalaryCryptoHelper.Encrypt(dto.Conveyance),
                Gratuity = SalaryCryptoHelper.Encrypt(dto.Gratuity),
                GrossSalary = SalaryCryptoHelper.Encrypt(dto.GrossSalary),
                Esi = SalaryCryptoHelper.Encrypt(dto.Esi),
                Hra = SalaryCryptoHelper.Encrypt(dto.HRA),
                MedicalAllowance = SalaryCryptoHelper.Encrypt(dto.MedicalAllowance),
                ProvidentFund = SalaryCryptoHelper.Encrypt(dto.ProvidentFund),
                SpecialAllowance = SalaryCryptoHelper.Encrypt(dto.SpecialAllowance),
                HealthInsurance= SalaryCryptoHelper.Encrypt(dto.HealthInsurance)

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

          
           
            
            var recruiterName = string.Empty;
            var recruiter = await _preofferEmployeeDetail.GetByIdAsync(tempUser.CreatedBy, ct);
            recruiterName= recruiter != null ? $"{recruiter.Name} {recruiter.ShortName}" : string.Empty;
            
           // var template = await _preOfferRepo.GetActiveTemplateAsync(tempUser.CompanyId, (short)tempUser.BranchId, ct);
          
            
            var mrf = await _mrfrepo.GetByIdAsync(candidate.Mrfid, ct);
            string jobTitle = string.Empty;
            if (mrf != null)
                jobTitle = mrf.PositionName ?? string.Empty;
            var prefix= (candidate.Gender.ToLower()=="male")? "Mr.": (candidate.Gender.ToLower() == "female")? "Ms.":"";
            string addressLine1 = candidate.AddressLine1 ?? "";
            string addressLine2 = candidate.AddressLine2 ?? "";
            string addressLine3 = candidate.AddressLine3 ?? "";
            string fullAddress = addressLine1+"\n"+ addressLine2+"\n"+ addressLine3;
            var placeholders = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
            {
                ["«Name»"] = candidate.CandidateName ?? "",
                ["«Address»"] = fullAddress,
                ["«JobTitle»"] = jobTitle,
                ["«Prefix»"] = prefix,
                ["«LetterDate»"] = dto.OfferDate.ToString("dd-MMM-yyyy"),
                ["«DOJ»"] = (dto.Doj.ToString("dd-MMM-yyyy")),
                ["«LevelName»"] = candidate.Mrf.PositionName
              
            };
          
            //byte[] fileBytes = File.ReadAllBytes(@"C:\Documents\Template\Preoffer.docx");
            //string folderPath = @"C:\Documents\SavedTemplates";
            //string localfileName = $"offer_{tempUser.EmployeeCode}_{DateTime.UtcNow:yyyyMMddHHmmss}.docx";
            //string filePath = Path.Combine(folderPath, localfileName);

           byte[] fileBytes = await GetBlobBytesFromUrlAsync(template.TemplateUrl);

            WordEditResult wordEditResult = new WordEditResult();
            GemBoxWordDocProcessor gemBoxWordDocProcessor = new GemBoxWordDocProcessor();
            wordEditResult.UpdatedPdf = gemBoxWordDocProcessor.ReplaceTextInDocx(fileBytes, placeholders);



            ////// Create folder if not exists
            //Directory.CreateDirectory(folderPath);
            //await File.WriteAllBytesAsync(filePath, wordEditResult.UpdatedPdf);


            var base64Pdf = Convert.ToBase64String(wordEditResult.UpdatedPdf);
            var fileName = $"offer_{tempUser.EmployeeCode}_{DateTime.UtcNow:yyyyMMddHHmmss}.docx";
            string companyName = _currentUser?.CompanyName ?? tempUser.CompanyId.ToString();
            string branchName = tempUser.Branch?.BranchName.ToString()??"";
            string empCode = tempUser.EmployeeCode.ToString();
            string folderName = "offers";
            string url = $"{_resetOpt.BaseUrl}";
            
            string uploadedDocUrl = string.Empty;
            FileUploadResponseDto fileUploadResponseDto = new FileUploadResponseDto();
            fileUploadResponseDto = await _fileUploadService.UploadBase64File(base64Pdf, fileName, companyName, branchName, empCode, folderName);
            
            var oldpreofferEmployeeDetail = await _preofferEmployeeDetail.GetByTempUserIdAsync(dto.TempUserId, ct);
            var oldObject= ToAuditObject(oldpreofferEmployeeDetail);
            oldpreofferEmployeeDetail.PreOfferUrl = fileUploadResponseDto.FileUrl;
            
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
            //if (tempUser != null)
            //{
            //    var emailBody = EmailTemplates.BuildOfferLetterEmail(
            //       candidate.CandidateName, candidate.Mrf.PositionName, StatusConstants.Released, dto.OfferDate.ToString("dd-MM-yyyy"),dto.OfferDate.AddDays(dto.OfferValidity).ToString("dd-MM-yyyy"),recruiterName,tempUser.TempUserId, url,dto.Doj.ToString("dd-MM-yyyy"));
            //    try
            //    {
            //        await _emailSender.SendEmail(primaryToEmail: tempUser.Email, subject: "Your Official Offer Letter from HRMS", bodyHtml: emailBody, attachments: attachments);
            //        AppLogger.Info($"CompanyName:{companyName},Offer letter email sent to {tempUser.Email} successfully.");
            //    }
            //    catch (Exception ex)
            //    {
            //        AppLogger.Error($"CompanyName:{companyName},Error sending offer letter email to {tempUser.Email}: {ex.Message}");
            //    }
            //}

            //string url = $"{_resetOpt.BaseUrl}";
            //if (tempUser != null)
            //{
            //    var emailBody = EmailTemplates.BuildOfferLetterEmail(
            //       candidate.CandidateName, candidate.Mrf.PositionName, StatusConstants.Released, dto.OfferDate.ToString("dd-MM-yyyy"), dto.OfferDate.AddDays(dto.OfferValidity).ToString("dd-MM-yyyy"), recruiterName, tempUser.TempUserId, url,dto.Doj.ToString("dd-MM-yyyy"));
            //    await _emailSender.SendEmail(primaryToEmail: candidate.EmailId, subject: "Your Official Offer Letter from Kryptos HRMS", bodyHtml: emailBody);
            //}
            if (tempUser != null)
            {
                await SendOfferReleasedEmailAsync(tempUser,candidate, StatusConstants.Released, dto,url, companyName,attachments, ct);
            }
            await _candidateService.UpdateCandidateIsOfferReleasedAsync(_currentUser.UserIdInt(),candidate.CandidateId, ct);
            return true;
        }

        private async Task SendOfferReleasedEmailAsync(
   TempUser tempUser,
   CandidateScreening candidate,
   string status,
   PreofferEmployeeDetailCreateDto dto,string url,string companyName, Dictionary<string, KeyValuePair<string, string>> attachments,
   CancellationToken ct)
        {
            string statusColor = status.ToLower() switch
            {
                "released" => "#2e7d32",
                "accepted" => "#1e88e5",
                "withdrawn" or "rejected" => "#d32f2f",
                _ => "#003459"
            };

            var placeholders = new Dictionary<string, string?>
            {
                ["{hrName}"] = tempUser.CreatedByNavigation?.UserName ?? "",
                ["{jobTitle}"] = candidate.Mrf.PositionName ?? "",
                ["{issuedDate}"] = dto.OfferDate.ToString("dd-MM-yyyy") ?? "",
                ["{offerStatus}"] = status?? "",
                ["{statusColor}"] = statusColor,
                ["{validTillDate}"] = dto.OfferDate.AddDays(dto.OfferValidity).ToString("dd-MM-yyyy") ?? "",
                ["{candidateName}"] = candidate.CandidateName ?? "",
                ["{tempUserId}"] = tempUser.TempUserId.ToString(),
                ["{portalUrl}"] =url ?? "",
                ["{doj}"] = dto.Doj.ToString("dd-MM-yyyy") ?? ""
            };

            var template = await _currentUser.GetEmailConfigurationAsync(
                (Guid)tempUser.CompanyId,
                null,
                ModuleConstants.Letters,
                ModuleConstants.OfferLetter,
                ct);

            if (template == null || string.IsNullOrWhiteSpace(tempUser.Email))
                return;

            string Apply(string text) =>
                placeholders.Aggregate(text ?? "", (t, kv) => t.Replace(kv.Key, kv.Value));

            var subject = Apply(template.Subject);
            var body = Apply(template.Body);
            var toAddr = string.IsNullOrWhiteSpace(template.ToAddress) ? tempUser.Email : template.ToAddress;

            try
            {
                await _emailSender.SendEmail(toAddr, subject, body, toAddr,
                    template.CcAddress, template.BccAddress, template.FromAddress, template.FromName, ct, attachments);

                AppLogger.Info($"CompanyName:{companyName},Offer letter email sent to {tempUser.Email} successfully.");
            }
            
            catch (Exception ex)
            {
                AppLogger.Error($"CompanyName:{companyName},Error sending offer letter email to {tempUser.Email}: {ex.Message}");
            }
        }

        private async Task SendAppointmentReleasedEmailAsync(
  TempUser tempUser,
  CandidateScreening candidate,
  string status, string doj,
  string url, string companyName, Dictionary<string, KeyValuePair<string, string>> attachments,
  CancellationToken ct)
        {
            string statusColor = status.ToLower() switch
            {
                "released" => "#2e7d32",
                "accepted" => "#1e88e5",
                "rejected" or "withdrawn" => "#d32f2f",
                _ => "#003459"
            };

            var placeholders = new Dictionary<string, string?>
            {
                ["{hrName}"] = tempUser.CreatedByNavigation?.UserName ?? "",
                ["{jobTitle}"] = candidate.Mrf.PositionName ?? "",
                ["{issuedDate}"] = DateTime.UtcNow.ToString("dd-MM-yyyy") ?? "",
                ["{appointmentStatus}"] = status ?? "",
                ["{statusColor}"] = statusColor,
                ["{joiningDate}"] = doj ?? "",
                ["{candidateName}"] = candidate.CandidateName ?? "",
                ["{tempUserId}"] = tempUser.TempUserId.ToString(),
                ["{portalUrl}"] = url ?? ""
            };

            var template = await _currentUser.GetEmailConfigurationAsync(
                (Guid)tempUser.CompanyId,
                null,
                ModuleConstants.Letters,
                ModuleConstants.AppointmentLetter,
                ct);

            if (template == null || string.IsNullOrWhiteSpace(tempUser.Email))
                return;

            string Apply(string text) =>
                placeholders.Aggregate(text ?? "", (t, kv) => t.Replace(kv.Key, kv.Value));

            var subject = Apply(template.Subject);
            var body = Apply(template.Body);
            var toAddr = string.IsNullOrWhiteSpace(template.ToAddress) ? tempUser.Email : template.ToAddress;

            try
            {
                await _emailSender.SendEmail(toAddr, subject, body, toAddr,
                    template.CcAddress, template.BccAddress, template.FromAddress, template.FromName, ct, attachments);

                AppLogger.Info($"[Appointment Letter]:CompanyName:{companyName}, appointment letter email sent to {tempUser.Email} successfully.");
            }

            catch (Exception ex)
            {
                AppLogger.Error($"[Appointment Letter]:CompanyName:{companyName},Error sending appointment letter email to {tempUser.Email}: {ex.Message}");
            }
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
            exists.AnnualCtc = SalaryCryptoHelper.Encrypt(dto.AnnualCtc);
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
            exists.PerformanceLinkedPay = SalaryCryptoHelper.Encrypt(dto.PerformanceLinkedPay);
            exists.PreofferStatusId = dto.PreofferStatusId;
            exists.ProbationPeriod = dto.ProbationPeriod;
            exists.RetentionPay = SalaryCryptoHelper.Encrypt(dto.RetentionPay);
            exists.SplitMethod = dto.SplitMethod;
            exists.TempUserId = dto.TempUserId;
            exists.TranineePeriod = dto.TranineePeriod;
            exists.PostofferStatusId = dto.PostofferStatusId;
            exists.EditedBy = _currentUser.UserIdInt();
            exists.EditedAt = DateTime.UtcNow;
            exists.IsActive = true;
            exists.Basic = SalaryCryptoHelper.Encrypt(dto.Basic);
            exists.Conveyance = SalaryCryptoHelper.Encrypt(dto.Conveyance);
            exists.Gratuity = SalaryCryptoHelper.Encrypt(dto.Gratuity);
            exists.GrossSalary = SalaryCryptoHelper.Encrypt(dto.GrossSalary);
            exists.Esi = SalaryCryptoHelper.Encrypt(dto.Esi);
            exists.Hra = SalaryCryptoHelper.Encrypt(dto.HRA);
            exists.MedicalAllowance = SalaryCryptoHelper.Encrypt(dto.MedicalAllowance);
            exists.ProvidentFund = SalaryCryptoHelper.Encrypt(dto.ProvidentFund);
            exists.SpecialAllowance = SalaryCryptoHelper.Encrypt(dto.SpecialAllowance);
            exists.HealthInsurance = SalaryCryptoHelper.Encrypt(dto.HealthInsurance);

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
                AnnualCtc = SalaryCryptoHelper.Decrypt(entity.AnnualCtc),
                Basic = SalaryCryptoHelper.Decrypt(entity.Basic),
                HRA = SalaryCryptoHelper.Decrypt(entity.Hra),
                Conveyance = SalaryCryptoHelper.Decrypt(entity.Conveyance),
                MedicalAllowance = SalaryCryptoHelper.Decrypt(entity.MedicalAllowance),
                SpecialAllowance = SalaryCryptoHelper.Decrypt(entity.SpecialAllowance),
                ProvidentFund = SalaryCryptoHelper.Decrypt(entity.ProvidentFund),
                Esi = SalaryCryptoHelper.Decrypt(entity.Esi),
                Gratuity = SalaryCryptoHelper.Decrypt(entity.Gratuity),
                PerformanceLinkedPay = SalaryCryptoHelper.Decrypt(entity.PerformanceLinkedPay),
                RetentionPay = SalaryCryptoHelper.Decrypt(entity.RetentionPay),
                HealthInsurance = SalaryCryptoHelper.Decrypt(entity.HealthInsurance),
                GrossSalary = SalaryCryptoHelper.Decrypt(entity.GrossSalary),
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
            if (oldpreofferEmployeeDetail == null)
                throw new ArgumentException("Temp User not found for this temp user.");
            if (oldpreofferEmployeeDetail.PreofferStatusId.HasValue)
                throw new InvalidOperationException("Offer already responded.");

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
            if (oldpreofferEmployeeDetail == null)
                throw new ArgumentException("Temp User not found for this temp user.");
            
            if (oldpreofferEmployeeDetail.PreofferStatusId.HasValue)
                throw new InvalidOperationException("Offer already responded.");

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

        public async Task<bool> SendAppointmentLetter(int tempUserId, CancellationToken ct)
        {
            //Load employee preoffer details
            var tempUser = await _preofferEmployeeDetail.GetTempUserByIdAsync(tempUserId, ct);
            if (tempUser == null)
                throw new ArgumentException("Temp User not found for this temp user.");
            var preofferEmployeeDetail = await _preofferEmployeeDetail.GetByTempUserIdAsync(tempUserId, ct);
            if (preofferEmployeeDetail == null)
                throw new ArgumentException("Preoffer Employee Detail not found for this temp user.");

            // Check it the PreOffer Accepted or not
            var acceptStatus = await _statusRepository.GetStatusByAction(StatusConstants.Accepted, ct);
            if (acceptStatus == null)
                throw new ArgumentException("Cannot send Appointment letter.PreOffer status cannot be fetched.");
            if (preofferEmployeeDetail.PreofferStatusId != acceptStatus.StatusId)
            {
                throw new InvalidOperationException("Cannot send Appointment letter. PreOffer not accepted by candidate.");
            }
            var recruiterName = string.Empty;
            var recruiter = await _preofferEmployeeDetail.GetByIdAsync(tempUser.CreatedBy, ct);
            recruiterName = recruiter != null ? $"{recruiter.Name} {recruiter.ShortName}" : string.Empty;
           // Load Candidate details
            var candidate = await _candidateRepo.GetByIdAsync(tempUser.CandidateId, ct);
            if (candidate == null)
                throw new ArgumentException("Candidate not found for this temp user.");
            var mrf = await _mrfrepo.GetByIdAsync(candidate.Mrfid, ct);
            string jobTitle = string.Empty;
            if (mrf != null)
                jobTitle = mrf.PositionName ?? string.Empty;
            var prefix = (candidate.Gender.ToLower() == "male") ? "Mr." : (candidate.Gender.ToLower() == "female") ? "Ms." : "";
            string addressLine1 = candidate.AddressLine1 ?? "";
            string addressLine2 = candidate.AddressLine2 ?? "";
            string addressLine3 = candidate.AddressLine3 ?? "";
            string fullAddress = addressLine1 + "\n" + addressLine2 + "\n" + addressLine3;
            var ctcWords= NumberToWordsConverter.ConvertDecimalToWords(SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.AnnualCtc));
            decimal MonthlyBasic=Math.Round((SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.Basic))/ 12);
            decimal MonthlyHRA = Math.Round((SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.Hra)) / 12);
            decimal MonthlyConveyance= Math.Round((SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.Conveyance)) / 12);
            decimal MonthlyMedicalAllowance=Math.Round((SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.MedicalAllowance)) / 12);
            decimal MonthlySpecialAllowance= Math.Round((SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.SpecialAllowance)) / 12);
            decimal MonthlyProvidentFund= Math.Round((SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.ProvidentFund)) / 12);
            decimal MonthlyEsi= Math.Round((SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.Esi)) / 12);
            if(candidate.Mrf == null)
                throw new ArgumentException("MRF not found for this candidate.");
            if(candidate.Mrf.EmploymentType == null)
                throw new ArgumentException("Employee type not found for this candidate.");

            // Get Created Workforce Details with TempUserId
            var createdWorkforce = new User();
            var userManagementService = _serviceProvider.GetService(typeof(IUserManagementService)) as IUserManagementService;
            if (userManagementService != null)
            {
                createdWorkforce = await userManagementService.GetUserByTempIdAsync(tempUserId, ct);
            }
            else
            {
                AppLogger.Info($"IUserManagementService not available.");
            }
            

            if (candidate.Mrf.EmploymentType.EmpTypeName.ToLower() == TemplateTypeConstants.Trainee.ToLower())        
            {
                var placeholdersTrainee = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
                {
                    ["«Name»"] = candidate.CandidateName ?? "",
                    ["«Address»"] = fullAddress,
                    ["«JobTitle»"] = jobTitle,
                    ["«Prefix»"] = prefix,
                    ["«LetterDate»"] = preofferEmployeeDetail.OfferDate.ToString("dd-MMM-yyyy"),
                    ["«DOJ»"] = (preofferEmployeeDetail.Doj.ToString("dd-MMM-yyyy")),
                    ["«LevelName»"] = candidate.Mrf.PositionName,
                    ["«EmpId»"] = createdWorkforce?.EmployeeCode ?? "",
                    ["«GradeName»"] = createdWorkforce?.Grade?.GradeName ?? ""
                };
                var templateType = await _templateTypeService.GetNameAsync(TemplateTypeConstants.Trainee, ct);
                var templateMst = await _templateService.PagedListAsync(templateType.TemplateTypeId, true, null, 1, 10, false, tempUser.CompanyId, (short)tempUser.BranchId, ct);
                var template = templateMst.Items.FirstOrDefault();
                if (template == null)
                    throw new ArgumentException("No template found for this company/branch.");
                
                
                //Local file paths for testing
                //byte[] fileBytes = File.ReadAllBytes(@"C:\Documents\Template\Trainee_Appointment_Letter.docx");
                //string folderPath = @"C:\Documents\SavedTemplates";
                //string localfileName = $"Trainee_{tempUser.EmployeeCode}_{DateTime.UtcNow:yyyyMMddHHmmss}.docx";
                //string filePath = Path.Combine(folderPath, localfileName);

                byte[] fileBytes = GetBlobBytesFromUrlAsync(template.TemplateUrl).Result;

                WordEditResult wordEditResult = new WordEditResult();
                GemBoxWordDocProcessor gemBoxWordDocProcessor = new GemBoxWordDocProcessor();
                wordEditResult.UpdatedPdf = gemBoxWordDocProcessor.ReplaceTextInDocx(fileBytes, placeholdersTrainee);



                //// Create folder if not exists
                //Directory.CreateDirectory(folderPath);
                //await File.WriteAllBytesAsync(filePath, wordEditResult.UpdatedPdf);


                var base64Pdf = Convert.ToBase64String(wordEditResult.UpdatedPdf);
                var fileName = $"Trainee_{tempUser.EmployeeCode}_{DateTime.UtcNow:yyyyMMddHHmmss}.docx";
                string companyName = _currentUser?.CompanyName ?? tempUser.CompanyId.ToString();
                string branchName = tempUser.Branch.BranchName.ToString();
                string empCode = tempUser.EmployeeCode.ToString();
                string folderName = "Trainee";
                string url = $"{_resetOpt.BaseUrl}";
                FileUploadResponseDto traineeAppointmentDto= new FileUploadResponseDto();
                traineeAppointmentDto = await _fileUploadService.UploadBase64File(base64Pdf, fileName, companyName, branchName, empCode, folderName);

                var oldpreofferEmployeeDetail = await _preofferEmployeeDetail.GetByTempUserIdAsync(tempUserId, ct);
                var oldObject = ToAuditObject(oldpreofferEmployeeDetail);
             
                oldpreofferEmployeeDetail.PostOfferUrl = traineeAppointmentDto.FileUrl;

                await _preofferEmployeeDetail.UpdateAsync(oldpreofferEmployeeDetail, ct);

                var auditIdNew = await _auditRepository.AddAsync(
                   nameof(PreofferEmployeeDetail),
                   oldpreofferEmployeeDetail.PreofferEmpDetailId.ToString(),
                   oldObject,
                   JsonSerializer.Serialize(ToAuditObject(oldpreofferEmployeeDetail)),
                   "Updated employee " + tempUser.EmployeeCode + " offer letter in blob.",
                   _currentUser.UserIdInt(),
                   ct);
                oldpreofferEmployeeDetail.ReasonId = auditIdNew;
                await _preofferEmployeeDetail.UpdateAsync(oldpreofferEmployeeDetail, ct);


                Dictionary<string, KeyValuePair<string, string>> attachments = new Dictionary<string, KeyValuePair<string, string>>();
                attachments.Add(fileName, new KeyValuePair<string, string>("application/vnd.openxmlformats-officedocument.wordprocessingml.document", base64Pdf));
                if (tempUser != null)
                {
                    //var emailBody = EmailTemplates.BuildAppointmentLetterEmail(
                    //   candidate.CandidateName, candidate.Mrf.PositionName, preofferEmployeeDetail.OfferDate.ToString("dd-MM-yyyy"), StatusConstants.Released, DateTime.UtcNow.ToString("dd-MM-yyyy"), recruiterName, tempUser.TempUserId, url);
                    //try
                    //{
                    //    await _emailSender.SendEmail(primaryToEmail: createdWorkforce.Email, subject: "Your Official Trainee Appointment Letter from " + companyName + " HRMS", bodyHtml: emailBody, attachments: attachments);
                    //    AppLogger.Info($"CompanyName:{companyName}, Trainee appointment letter email sent to {tempUser.Email} successfully.");
                    //}
                    //catch (Exception ex)
                    //{
                    //    AppLogger.Error($"CompanyName:{companyName},Error sending trainee appointment letter email to {tempUser.Email}: {ex.Message}");
                    //}
                    await SendAppointmentReleasedEmailAsync(tempUser, candidate, StatusConstants.Released, preofferEmployeeDetail.Doj.ToString("dd-MM-yyyy"), url, companyName, attachments, ct);
                }
            }
            else
            {
                // Prepare placeholders
                var placeholders = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
                {
                    ["«Name»"] = candidate.CandidateName ?? "",
                    ["«Address»"] = fullAddress,
                    ["«JobTitle»"] = jobTitle,
                    ["«Prefix»"] = prefix,
                    ["«LetterDate»"] = preofferEmployeeDetail.OfferDate.ToString("dd-MMM-yyyy"),
                    ["«DOJ»"] = (preofferEmployeeDetail.Doj.ToString("dd-MMM-yyyy")),
                    ["«LevelName»"] = candidate.Mrf.PositionName,
                    ["«CTC_Ann»"] = SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.AnnualCtc).ToString(),
                    ["«Annual_CTCWords»"] = ctcWords,
                    ["«BA_Ann»"] = SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.Basic).ToString(),
                    ["«BA»"] = MonthlyBasic.ToString(),
                    ["«HRA_Ann»"] = SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.Hra).ToString(),
                    ["«HRA»"] = MonthlyHRA.ToString(),
                    ["«CON_Ann»"] = SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.Conveyance).ToString(),
                    ["«CON"] = MonthlyConveyance.ToString(),
                    ["«A1007_Ann»"] = SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.MedicalAllowance).ToString(),
                    ["«A1007»"] = MonthlyMedicalAllowance.ToString(),
                    ["«SP_Ann»"] = SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.SpecialAllowance).ToString(),
                    ["«SP»"] = MonthlySpecialAllowance.ToString(),
                    ["«ERPF_Ann»"] = SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.ProvidentFund).ToString(),
                    ["«ERPF»"] = MonthlyProvidentFund.ToString(),
                    ["«CESI_Ann»"] = preofferEmployeeDetail.Esi.ToString(),
                    ["«CESI»"] = MonthlyEsi.ToString(),
                    ["«GRMS_Ann»"] = SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.Gratuity).ToString(),
                    ["«A1028_Ann»"] = SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.PerformanceLinkedPay).ToString(),
                    ["«A1034_Ann»"] = SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.RetentionPay).ToString(),
                    ["«A1018_Ann» "] = SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.HealthInsurance).ToString(),
                    ["«A1032_Ann»"] = SalaryCryptoHelper.Decrypt(preofferEmployeeDetail.GrossSalary).ToString(),
                    ["«EmpId»"] = createdWorkforce?.EmployeeCode ?? "",
                    ["«GradeName»"] = createdWorkforce?.Grade?.GradeName ?? ""
                };

                // Load template for appointment letter
                var templateType = await _templateTypeService.GetNameAsync(TemplateTypeConstants.Appointment, ct);
                var templateMst = await _templateService.PagedListAsync(templateType.TemplateTypeId, true, null, 1, 10, false, tempUser.CompanyId, (short)tempUser.BranchId, ct);
                var template = templateMst.Items.FirstOrDefault();
                if (template == null)
                    throw new ArgumentException("No template found for this company/branch.");
                string uploadedDocUrl = string.Empty;
           
                //Local file paths for testing
                //byte[] fileBytes = File.ReadAllBytes(@"C:\Documents\Template\Appointment_Letter.docx");
                //string folderPath = @"C:\Documents\SavedTemplates";
                //string localfileName = $"Appointment_{tempUser.EmployeeCode}_{DateTime.UtcNow:yyyyMMddHHmmss}.docx";
                //string filePath = Path.Combine(folderPath, localfileName);

                byte[] fileBytes = await GetBlobBytesFromUrlAsync(template.TemplateUrl);

                WordEditResult wordEditResult = new WordEditResult();
                GemBoxWordDocProcessor gemBoxWordDocProcessor = new GemBoxWordDocProcessor();
                wordEditResult.UpdatedPdf = gemBoxWordDocProcessor.ReplaceTextInDocx(fileBytes, placeholders);



                //// Create folder if not exists
                //Directory.CreateDirectory(folderPath);
                //await File.WriteAllBytesAsync(filePath, wordEditResult.UpdatedPdf);


                var base64Pdf = Convert.ToBase64String(wordEditResult.UpdatedPdf);
                var fileName = $"Appointment_{tempUser.EmployeeCode}_{DateTime.UtcNow:yyyyMMddHHmmss}.docx";
                string companyName = _currentUser?.CompanyName ?? tempUser.CompanyId.ToString();
                string branchName = tempUser.Branch.BranchName.ToString();
                string empCode = tempUser.EmployeeCode.ToString();
                string folderName = "Appointments";
                string url = $"{_resetOpt.BaseUrl}";

                FileUploadResponseDto userAppointmentDto = new FileUploadResponseDto();
                userAppointmentDto = await _fileUploadService.UploadBase64File(base64Pdf, fileName, companyName, branchName, empCode, folderName);


                var oldpreofferEmployeeDetail = await _preofferEmployeeDetail.GetByTempUserIdAsync(tempUserId, ct);
                var oldObject = ToAuditObject(oldpreofferEmployeeDetail);
                
                oldpreofferEmployeeDetail.PostOfferUrl = userAppointmentDto.FileUrl;

                await _preofferEmployeeDetail.UpdateAsync(oldpreofferEmployeeDetail, ct);

                var auditIdNew = await _auditRepository.AddAsync(
                   nameof(PreofferEmployeeDetail),
                   oldpreofferEmployeeDetail.PreofferEmpDetailId.ToString(),
                   oldObject,
                   JsonSerializer.Serialize(ToAuditObject(oldpreofferEmployeeDetail)),
                   "Updated employee " + tempUser.EmployeeCode + " offer letter in blob.",
                   _currentUser.UserIdInt(),
                   ct);
                oldpreofferEmployeeDetail.ReasonId = auditIdNew;
                await _preofferEmployeeDetail.UpdateAsync(oldpreofferEmployeeDetail, ct);

                Dictionary<string, KeyValuePair<string, string>> attachments = new Dictionary<string, KeyValuePair<string, string>>();
                attachments.Add(fileName, new KeyValuePair<string, string>("application/vnd.openxmlformats-officedocument.wordprocessingml.document", base64Pdf));
                if (tempUser != null)
                {
                    //var emailBody = EmailTemplates.BuildAppointmentLetterEmail(
                    //   candidate.CandidateName, candidate.Mrf.PositionName, preofferEmployeeDetail.OfferDate.ToString("dd-MM-yyyy"), StatusConstants.Released, DateTime.UtcNow.ToString("dd-MM-yyyy"), recruiterName, tempUser.TempUserId, url);
                    //try
                    //{
                    //    await _emailSender.SendEmail(primaryToEmail: createdWorkforce.Email, subject: "Your Official Appointment Letter from " + companyName + " HRMS", bodyHtml: emailBody, attachments: attachments);
                    //    AppLogger.Info($"CompanyName:{companyName}, Appointment letter email sent to {tempUser.Email} successfully.");
                    //}
                    //catch(Exception ex)
                    //{
                    //    AppLogger.Error($"CompanyName:{companyName},Error sending appointment letter email to {tempUser.Email}: {ex.Message}");
                    //}
                    await SendAppointmentReleasedEmailAsync(tempUser, candidate, StatusConstants.Released, preofferEmployeeDetail.Doj.ToString("dd-MM-yyyy"), url, companyName, attachments, ct);
                }
            }
            return true;
        }
        public async Task<PagedResult<JoiningInfoDto>> GetJoiningTodayAndFutureAsync(
            int loggedUserId,
            string? searchText,
            int? pageNo,
            int? pageSize,
            string? sortOrder,
            CancellationToken ct)
        {
            var acceptedStatus = await _statusRepository
                .GetStatusByAction(StatusConstants.Accepted, ct);

            var pagedResult = await _preofferEmployeeDetail
                .GetJoiningTodayAndFuturePagedAsync(
                    loggedUserId,
                    DateTime.UtcNow.Date,
                    acceptedStatus.StatusId,
                    searchText,
                    pageNo ?? 1,
                    pageSize ?? 10,
                    sortOrder ?? "asc",
                    ct);

            // Map to DTO
            var dtoItems = pagedResult.Items.Select(x => new JoiningInfoDto
            {
                CandidateName = x.CandidateName,
                Gender = x.Gender,
                PositionName = x.PositionName,
                MRFNumber = x.MRFNumber,
                Doj = x.Doj,
                OfferReleaseDate = x.OfferDate
            }).ToList();

            return new PagedResult<JoiningInfoDto>
            {
                Items = dtoItems,
                TotalCount = pagedResult.TotalCount,
                PageNo = pagedResult.PageNo,
                PageSize = pagedResult.PageSize
            };
        }

        public async Task<PagedResult<PreofferLetterListDto>> GetPreofferLettersAsync(
            int? candidateId,
            int? tempUserId,
            int? employeeId,
            Guid? companyId,
            string? searchText,
            int? pageNo,
            int? pageSize,
            string? sortOrder,
            CancellationToken ct)
        {
            // Validate pagination parameters
            int validPageNo = pageNo ?? 1;
            int validPageSize = pageSize ?? 10;
            string validSortOrder = sortOrder ?? "desc";

            if (validPageNo < 1)
                validPageNo = 1;

            if (validPageSize < 1 || validPageSize > 100)
                validPageSize = 10;

            // Call repository method
            var result = await _preofferEmployeeDetail.GetPreofferLettersPagedAsync(
                candidateId,
                tempUserId,
                employeeId,
                companyId,
                searchText,
                validPageNo,
                validPageSize,
                validSortOrder,
                ct);

            return result;
        }
    }
}
