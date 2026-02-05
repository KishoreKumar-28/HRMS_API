
using FirebaseAdmin.Messaging;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Application.Services.Notifications;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using HRMS_Infrastructure.Repository.TalentAcquistion;
using Microsoft.Extensions.Options;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Engineering;
using System.Buffers.Text;
using System.Linq;
using System.Text;
using System.Text.Json;
using static iTextSharp.text.pdf.events.IndexEvents;

namespace HRMS_Application.Services.MRF
{
    public class MRFService : IMRFService
    {
        private readonly IMRFRepo _repo;
        private readonly IAuditRepository _auditRepository;
        private readonly IEmailSender _emailSender;
        private readonly PasswordResetOptions _resetOpt;
        private readonly CurrentUserAccessor _user;
        private readonly IMRFPrefixRepo _mrfPrefixRepo;
        private readonly INotificationService _notification;
        private readonly INotificationConfigurationService _notificationConfigurationService;
        private readonly IStatusRepository _statusRepository;
        public MRFService(IMRFRepo repo, IAuditRepository auditRepository, IEmailSender emailSender, IOptions<PasswordResetOptions> resetOpt, CurrentUserAccessor user, IMRFPrefixRepo mrfPrefixRepo, INotificationService notification, INotificationConfigurationService notificationConfigurationService,IStatusRepository statusRepository)
        {
            _repo = repo;
            _auditRepository = auditRepository;
            _emailSender = emailSender;
            _resetOpt = resetOpt.Value;
            _user = user;
            _mrfPrefixRepo = mrfPrefixRepo;
            _notification = notification;
            _notificationConfigurationService = notificationConfigurationService;
            _statusRepository=statusRepository;
        }

        public async Task<PagedResult<MrfStatusSummaryDto>> GetMrfStatusSummaryAsync(
         int? mrfId,
         bool? isActive,
         int pageNo,
         int pageSize,
         int loggedInUserId,
         string? searchText,
     CancellationToken ct)
        {
            var (items, totalCount) = await _repo.GetMrfStatusSummaryAsync(
                mrfId, isActive, pageNo, pageSize, loggedInUserId, searchText, ct);
            var hrRoleIds = await _repo.GetHRRoleIdsAsync(_user.CompanyId(), ct);
            var ceoRoleId=await _repo.GetCEORoleIdsAsync(_user.CompanyId(), ct);
            var result = items.Select(m =>
            {
                //var hrManagerHistory = m.MrfstatusHistories
                //    .Where(h => h.ApprovedByNavigation?.Role?.RoleName.ToLower() == RoleConstants.HRManager.ToLower())
                //    .OrderByDescending(h => h.CreatedAt)
                //    .FirstOrDefault();
              
                var hrManagerHistory = m.MrfstatusHistories
    .Where(h => h.ApprovedByNavigation != null &&
                hrRoleIds.Contains((short)(h.ApprovedByNavigation?.Role?.RoleId)))
    .OrderByDescending(h => h.CreatedAt)
    .FirstOrDefault();

                //var ceoHistory = m.MrfstatusHistories
                //    .Where(h => string.Equals(h.ApprovedByNavigation?.Role?.RoleName.ToLower(), ManagementRoleConstants.CEORole.ToLower(), StringComparison.OrdinalIgnoreCase))
                //    .OrderByDescending(h => h.CreatedAt)
                //    .FirstOrDefault();
                var ceoHistory = m.MrfstatusHistories
                    .Where(h => h.ApprovedByNavigation != null &&
                ceoRoleId.Contains((short)(h.ApprovedByNavigation?.Role?.RoleId)))
                    .OrderByDescending(h => h.CreatedAt)
                    .FirstOrDefault();

                var candidates = m.CandidateScreenings?.Select(c => new CandidateScreeningDto
                {
                    CandidateId = c.CandidateId,
                    Mrfid = c.Mrfid,
                    DepartmentId = c.DepartmentId,
                    DepartmentName = c.Department?.DepartmentName??"",
                  
                    CandidateName = c.CandidateName,
                    Gender = c.Gender,
                    ResumeName = c.ResumeName??"",
                    ResumeUrl = c.ResumeUrl ?? "",
                    //Dob = c.Dob,
                    EmailId = c.EmailId,
                    ContactNumber = c.ContactNumber,
                    HighestQualification = c.HighestQualification,
                    Specialization = c.Specialization,
                    Institution = c.Institution,
                    //EducationStartDate = c.EducationStartDate,
                    //EducationEndDate = c.EducationEndDate,
                    Percentage = c.Percentage,
                    CurrentCtc = c.CurrentCtc,
                    ExpectedCtc = c.ExpectedCtc,
                  
                    NoticePeriod = c.NoticePeriod ?? "",
                    Location = c.Location,
                    Hrremark = c.Hrremark,
                    EmployeeSource = c.EmployeeSource,
                    ReferralEmployeeId = c.ReferralEmployeeId,
                    StatusId = c.StatusId,
                    Status = c.Status?.StatusAction ?? StatusConstants.Pending,
                    CreatedAt = c.CreatedAt,
                    CreatedBy = c.CreatedBy,
                    CreatedByName = c.CreatedByNavigation?.UserName,
                    EditedAt = c.EditedAt,
                    EditedBy = c.EditedBy,
                    EditedByName = c.EditedByNavigation?.UserName,
                    IsActive = c.IsActive,
                    IsAddCandidate = c.IsAddCandidate,
                    AddressLine1 = c.AddressLine1 ?? "",
                    AddressLine2 = c.AddressLine2??"",
                    AddressLine3 = c.AddressLine3 ?? "",
                    CityId = c.CityId,
                    StateId = c.StateId,
                    CountryId = c.CountryId,
                    City = c.City?.CityName ?? "",
                    State = c.State?.StateName ?? "",
                    Country = c.Country?.CountryName ?? "",
                    AlternateContactNumber = c.AlternateContactNumber ?? "",
                    EmergencyContactPersonName = c.EmergencyContactPersonName ?? "",
                    EmergencyContactNumber = c.EmergencyContactNumber ?? "",
                    Domicile = c.Domicile ?? "",
                    PlaceOfBirth = c.PlaceOfBirth ?? "",
                    Religion = c.Religion ?? "",
                    Nationality = c.Nationality ?? "",
                    IsOfferReleased = c.IsOfferReleased,
                    Interviews = c.Interviews?.Select(i => new InterviewDto
                    {
                        InterviewId = i.InterviewId,
                        CandidateScreeningId = i.CandidateScreeningId,
                        InterviewModeId = i.InterviewModeId,
                        InterviewModeName = i.InterviewMode?.InterviewModeName ?? string.Empty,
                        Feedback = i.Feedback ?? "",
                        Status = i.Status?.StatusAction ?? StatusConstants.Pending,
                        ScheduledDate = i.ScheduledDate,
                        FromTime = i.FromTime ?? "",
                        ToTime = i.ToTime ?? "",
                        InterviewRound = i.InterviewRound,
                        PrimaryInterviewerId = i.PrimaryInterviewer,
                        PrimaryInterviewerName = i.PrimaryInterviewerNavigation.UserName,
                        SecondaryInterviewerId = i.SecondaryInterviewer,
                        SecondaryIterviewerName = i.SecondaryInterviewerNavigation?.UserName ?? string.Empty,
                        StatusId = i.StatusId,
                        MeetingLink = i.MeetingLink,
                        IsActive = i.IsActive,
                        CreatedBy = i.CreatedBy,
                        CreatedByName = i.CreatedByNavigation?.UserName,
                        CreatedAt = i.CreatedAt,
                        EditedBy = i.EditedBy,
                        EditedByName = i.EditedByNavigation?.UserName,
                        UpdatedAt = i.UpdatedAt
                    }).ToList() ?? new List<InterviewDto>()
                }).ToList() ?? new List<CandidateScreeningDto>();

               
                var hrAllocations = m.Hrallocations?.Select(h => new HrallocationDto
                {
                    AllocationId = h.AllocationId,
                    Mrfid = h.Mrfid,
                    AllocatedTo = h.AllocatedTo,
                    AllocatedToName = h.AllocatedToNavigation?.UserName ?? string.Empty,
                    IsAssigned = h.IsAssigned,
                    CreatedBy = h.CreatedBy,
                    CreatedByName = h.CreatedByNavigation?.UserName ?? string.Empty,
                    EditedBy = h.EditedBy,
                    EditedByName = h.EditedByNavigation?.UserName,
                    CreatedAt = h.CreatedAt,
                    EditedAt = h.EditedAt,
                    IsActive = h.IsActive
                }).ToList() ?? new List<HrallocationDto>();

                return new MrfStatusSummaryDto
                {
                    MrfId = m.Mrfid,
                    MrfNumber = m.MrfNumber ?? "",
                    ReqDate = m.ReqDate,
                    PositionName = m.PositionName,
                    NoOfPositions = m.NoOfPositions,
                    Justification = m.Justification ?? "",

                    RequiredBy = m.RequiredBy,
                    IsBudgeted = m.IsBudgeted,
                    CreatedAt = m.CreatedAt,
                    EditedAt = m.EditedAt,
                    IsActive = m.IsActive,
                    RequestedByName = m.RequestedByNavigation?.UserName ?? "",
                    CreatedByName = m.CreatedByNavigation?.UserName ?? "",
                    EditedByName = m.EditedByNavigation?.UserName ?? "",
                    HrManagerStatus = hrManagerHistory?.Status?.StatusAction ?? StatusConstants.Pending,
                    CeoStatus = ceoHistory?.Status?.StatusAction ?? StatusConstants.Pending,
                    HrManagerReason = hrManagerHistory?.Reason,
                    CeoReason = ceoHistory?.Reason,
                    BranchId = m.BranchId,
                    BranchName = m.Branch?.BranchName ?? string.Empty,

                    CompanyId = m.CompanyId,
                    CompanyName = m.Company?.Name?? string.Empty,

                    TeamId = m.TeamId,
                    TeamName = m.Team?.TeamName ?? string.Empty,

                    DesignationId = m.DesignationId,
                    DesignationName = m.Designation?.DesignationName ?? string.Empty,

                    RoleId = m.RoleId,
                    RoleName = m.Role?.RoleName ?? string.Empty,

                    EmploymentTypeId = m.EmploymentTypeId,
                    EmploymentTypeName = m.EmploymentType?.EmpTypeName ?? string.Empty,

                    ReportingManagerId = m.ReportingManagerId,
                    ReportingManagerName = m.ReportingManager?.UserName ?? string.Empty,

                    ExistingEmployeeId = m.ExistingEmployeeId,
                    ExistingEmployeeName = m.ExistingEmployee?.UserName ?? string.Empty,

                    Location = m.Location ?? "",
                    Currency = m.Currency??"",
                    AnnualCtcFrom = m.AnnualCtcfrom,
                    AnnualCtcTo = m.AnnualCtcto,
                    PayrollType = m.PayrollType,
                    Qualification = m.Qualification,
                    KeyRequirements = m.KeyRequirements,
                    ExperienceFrom = m.ExperienceFrom,
                    ExperienceTo = m.ExperienceTo,
                    JobDescription = m.JobDescription,
                    IsOpenForEmployeeReferral = m.IsOpenForEmployeeReferral,
                    IsOpenForInternalJobPost = m.IsOpenForInternalJobPost,
                    Priority = m.Priority,
                    HiringType = m.HiringType,

                    HrAllocations = hrAllocations,
                    Candidates = candidates
                   
                };
            }).ToList();

            return new PagedResult<MrfStatusSummaryDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }
        public async Task<bool> CreateMrfMasterAsync(MrfMasterInDto dto, int loggedInUserId, CancellationToken ct)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var companyId = dto.CompanyId;

          
            var prefixList = await _mrfPrefixRepo.GetPrefixesAsync(companyId, true, "asc", ct);
            if (!prefixList.Any())
                throw new ArgumentException("No active prefix configured for this company.");

            var prefix = prefixList.First();
            int nextNumber = (int)(prefix.Sequence + 1);
            string mrfNumber = $"{prefix.Prefix}{nextNumber:D3}";
            var normalizedMrfNumber = Guard.Normalize(mrfNumber);

           
            var entity = new Mrfmaster
            {
                ReqDate = dto.ReqDate.ToUniversalTime(),
                RequestedBy = loggedInUserId,
                PositionName = dto.PositionName,
                NoOfPositions = dto.NoOfPositions,
                Justification = dto.Justification,
                CompanyId = dto.CompanyId,
                BranchId = dto.branchId,
                RequiredBy = dto.RequiredBy?.ToUniversalTime(),
                IsBudgeted = dto.IsBudgeted,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                MrfNumber = normalizedMrfNumber,
                TeamId = dto.TeamId,
                DesignationId = dto.DesignationId,
                RoleId = dto.RoleId,
                Location = dto.Location,
                ReportingManagerId = dto.ReportingManagerId,
                EmploymentTypeId = dto.EmploymentTypeId,
                Currency = dto.Currency,
                AnnualCtcfrom = dto.AnnualCtcFrom,
                AnnualCtcto = dto.AnnualCtcTo,
                PayrollType = dto.PayrollType,
                Qualification = dto.Qualification,
                KeyRequirements = dto.KeyRequirements,
                ExperienceFrom = dto.ExperienceFrom,
                ExperienceTo = dto.ExperienceTo,
                JobDescription = dto.JobDescription,
                IsOpenForEmployeeReferral = dto.IsOpenForEmployeeReferral,
                IsOpenForInternalJobPost = dto.IsOpenForInternalJobPost,
                Priority = string.IsNullOrEmpty(dto.Priority) ? "High" : dto.Priority,
                HiringType = dto.HiringType,
                ExistingEmployeeId = dto.ExistingEmployeeId
            };

            await _repo.SaveAsync(entity, ct);
            await _mrfPrefixRepo.UpdateSequenceAsync((Guid)companyId, nextNumber, loggedInUserId, ct);
            var auditData = new
            {
                entity.Mrfid,
                entity.MrfNumber,
                entity.ReqDate,
                entity.RequestedBy,
                entity.PositionName,
                entity.NoOfPositions,
                entity.Justification,
                entity.CompanyId,
                entity.BranchId,
                entity.RequiredBy,
                entity.IsBudgeted,
                entity.CreatedBy,
                entity.CreatedAt,
                entity.IsActive,
                entity.TeamId,
                entity.DesignationId,
                entity.RoleId,
                entity.Location,
                entity.ReportingManagerId,
                entity.EmploymentTypeId,
                entity.Currency,
                entity.AnnualCtcfrom,
                entity.AnnualCtcto,
                entity.PayrollType,
                entity.Qualification,
                entity.KeyRequirements,
                entity.ExperienceFrom,
                entity.ExperienceTo,
                entity.JobDescription,
                entity.IsOpenForEmployeeReferral,
                entity.IsOpenForInternalJobPost,
                entity.Priority,
                entity.HiringType,
                entity.ExistingEmployeeId
            };

            var auditId = await _auditRepository.AddAsync(
                nameof(Mrfmaster),
                entity.Mrfid.ToString(),
                null,
                auditData,
                "Created new MRF",
                loggedInUserId,
                ct
            );

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            var status = await _statusRepository.GetStatusByAction(StatusConstants.Pending, ct);
            int statusId = status?.StatusId ?? throw new Exception("Pending status not found in the system.");
        
            var history = new MrfstatusHistory
            {
                Mrfid = entity.Mrfid,
                StatusId = statusId, // Pending CEO approval
                ActionDate = DateTime.UtcNow,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            await _repo.SaveAsync(history, ct);
            var ceo = await _repo.GetCeoUserAsync((Guid)entity.CompanyId, ct);
            if (ceo == null || string.IsNullOrWhiteSpace(ceo.Email))
            {
                AppLogger.Warn("[MRF] CEO not found or email empty for this company, skipping email and notification.");
                return true;
            }
            var emailConfig = await _user.GetEmailConfigurationAsync(
                (Guid)entity.CompanyId,
                null,
                ModuleConstants.MRF,
                ModuleConstants.MRFApproval,
                ct);

            if (emailConfig == null)
            {
                AppLogger.Warn("[MRF] Email configuration for MRF Approval not found.");
                return true;
            }
            string requestedByName = await _repo.GetUserNameByIdAsync(loggedInUserId, ct);
            string htmlBody = emailConfig.Body
                .Replace("{{MrfNumber}}", entity.MrfNumber ?? string.Empty)
                .Replace("{{PositionName}}", entity.PositionName ?? string.Empty)
                .Replace("{{NoOfPositions}}", entity.NoOfPositions.ToString())
                .Replace("{{RequestedBy}}", requestedByName.ToString())
                .Replace("{{RequestedOn}}", entity.CreatedAt.ToString("dd-MM-yyyy"));

            // Send Email
            try
            {
                await _emailSender.SendEmail(
                    ceo.Email,
                    emailConfig.Subject,
                    htmlBody,
                    emailConfig.ToAddress,
                    emailConfig.CcAddress,
                    emailConfig.BccAddress,
                    emailConfig.FromAddress,
                    emailConfig.FromName,
                    ct);

                AppLogger.Info("[MRF] Approval email sent using updated placeholder mapping.");
            }
            catch(Exception ex)
            {
                AppLogger.Error($"[MRF] Failed to send approval email to CEO: {ex}");
            }
            // Send Notification
            var configs = await _notificationConfigurationService.GetByCompanyModuleAsync(
                (Guid)companyId,
                null,
                ModuleConstants.MRF,
                ModuleConstants.MRFApproval,
                ct
            );

            var config = configs.FirstOrDefault();

            string notifTitle = config?.Title;
            string notifMessage = config?.Description;
            string notifAction = config?.Action ?? NotificationActions.MRF_APPROVAL;

            
            notifMessage = notifMessage
                .Replace("{RequestedBy}", requestedByName)
                .Replace("{PositionName}", entity.PositionName ?? string.Empty)
                .Replace("{MrfNumber}", entity.MrfNumber ?? string.Empty);

            try
            {
                if (ceo.UserId > 0)
                {
                    await _notification.SendNotificationAsync(
                        ceo.UserId,
                        notifTitle,
                        notifMessage,
                        notifAction,
                        entity.Mrfid.ToString(),
                        ct
                    );

                    AppLogger.Info($"[MRF] Notification sent successfully to CEO (UserId: {ceo.UserId}) for MRF {entity.Mrfid}.");
                }
                else
                {
                    AppLogger.Warn("[MRF] Invalid CEO UserId, skipping notification send.");
                }
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[MRF] Failed to send notification to CEO: {ex}");
            }

            return true;
        }


        public async Task UpdateMrfStatusAsync(UpdateMrfStatusDto dto, int loggedInUserId, CancellationToken ct)
        {
            Console.WriteLine($"[MRF] Updating status. MRFId: {dto.MrfId}, StatusId: {dto.StatusId}, UserId: {loggedInUserId}");

            // Fetch MRF
            var mrf = await _repo.GetByIdAsync(dto.MrfId, ct);
            if (mrf == null)
                throw new Exception($"MRF {dto.MrfId} not found.");

            // Check if user already acted
            var hasActed = await _repo.HasUserAlreadyApproveRejectAsync(dto.MrfId, loggedInUserId, ct);
            if (hasActed)
                throw new InvalidOperationException("You have already taken action on this MRF.");

            // OLD snapshot
            var oldData = new
            {
                mrf.Mrfid,
                mrf.EditedBy,
                mrf.EditedAt
            };
            
            mrf.EditedBy = loggedInUserId;
            mrf.EditedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(mrf, ct);

            // Status history
            var history = new MrfstatusHistory
            {
                Mrfid = dto.MrfId,
                StatusId = dto.StatusId,
                Reason = dto.Reason,
                ApprovedBy = loggedInUserId,
                ActionDate = DateTime.UtcNow,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            await _repo.SaveAsync(history, ct);

            // NEW snapshot
            var newData = new
            {
                mrf.Mrfid,
                UpdatedStatusId = dto.StatusId,
                mrf.EditedBy,
                mrf.EditedAt,
                history.ActionDate,
                history.Reason
            };

            // Audit
            var auditId = await _auditRepository.AddAsync(
                nameof(Mrfmaster),
                mrf.Mrfid.ToString(),
                oldData,
                newData,
                $"Updated MRF status to ID {dto.StatusId}" + (dto.Reason != null ? $" (Reason: {dto.Reason})" : ""),
                loggedInUserId,
                ct
            );

            mrf.ReasonId = auditId;
            await _repo.UpdateAsync(mrf, ct);

            var ceoRoleId = await _repo.GetCEORoleIdsAsync(_user.CompanyId(), ct);
            // Approver role
            var approverRole = await _repo.GetUserRoleIdAsync(loggedInUserId, ct);
            Console.WriteLine($"[MRF] Approver Role: {approverRole}");
            var status = await _statusRepository.GetStatusByAction(StatusConstants.Approved, ct);
            int statusId = status?.StatusId ?? throw new Exception("Approved status not found in the system.");
            var rejectstatus = await _statusRepository.GetStatusByAction(StatusConstants.Rejected, ct);
            int rejectstatusId = rejectstatus?.StatusId ?? throw new Exception("Rejected status not found in the system.");

            var hrManagerEmail = await _repo.GetHrManagerEmailAsync((Guid)mrf.CompanyId, ct);
            var hrManagerId = await _repo.GetUserIdByEmailAsync(hrManagerEmail, ct);
            var users = await _repo.GetHRUsersAsync((Guid)mrf.CompanyId,(short)mrf.BranchId, ct);
            List<int> hrManagerIds = new List<int>();
            foreach (var user in users)
                hrManagerIds.Add(user.UserId);
            string manager = await _repo.GetUserNameByIdAsync(mrf.CreatedBy, ct);
            string managerEmail = await _repo.GetUserEmailByIdAsync(mrf.CreatedBy, ct);
            if (ceoRoleId.Contains((short)approverRole) && dto.StatusId == statusId)
            {
                if (!string.IsNullOrEmpty(manager))
                {
                    Console.WriteLine($"[MRF] Manager Email: {manager}");
                    var emailConfig = await _user.GetEmailConfigurationAsync(
                        (Guid)mrf.CompanyId,
                        null,
                        ModuleConstants.MRF,
                        ModuleConstants.MRFApproved,
                        ct
                    );

                    if (emailConfig == null)
                    {
                        AppLogger.Warn("[MRF] Manager Approved Email Configuration not found.");
                    }
                    else
                    {
                        string htmlBody = emailConfig.Body
                 .Replace("{{ManagerName}}", manager ?? string.Empty)
                 .Replace("{{MrfNumber}}", mrf.MrfNumber ?? string.Empty)
                 .Replace("{{PositionName}}", mrf.PositionName ?? string.Empty)
                 .Replace("{{NoOfPositions}}", mrf.NoOfPositions.ToString())
                 .Replace("{{RequestedBy}}", manager.ToString())
                 .Replace("{{ApprovedOn}}", history.CreatedAt.ToString("dd-MM-yyyy"));
                        try
                        {
                            await _emailSender.SendEmail(
                                    managerEmail,
                                    emailConfig.Subject,
                                    htmlBody,
                                    emailConfig.ToAddress,
                                    emailConfig.CcAddress,
                                    emailConfig.BccAddress,
                                    emailConfig.FromAddress,
                                    emailConfig.FromName,
                                    ct
                                );

                            AppLogger.Info("[MRF] Manager Approved Email sent using template.");
                        }
                        catch (Exception ex)
                        {
                            AppLogger.Error($"[MRF] Failed to send approval email to Manager: {ex}");
                        }
                    }


                }

                Console.WriteLine("[MRF] CEO approval detected. Fetching HR Manager email...");
                if (!string.IsNullOrEmpty(hrManagerEmail))
                {
                    Console.WriteLine($"[MRF] HR Manager Email: {hrManagerEmail}");
                    var emailConfig = await _user.GetEmailConfigurationAsync(
                        (Guid)mrf.CompanyId,
                        null,
                        ModuleConstants.MRF,
                        ModuleConstants.MRFInitiateInterview,
                        ct
                    );

                    if (emailConfig == null)
                    {
                        AppLogger.Warn("[MRF] HR Approval Email Configuration not found.");
                    }
                    else
                    {
                        string htmlBody = emailConfig.Body
                 .Replace("{{MrfNumber}}", mrf.MrfNumber ?? string.Empty)
                 .Replace("{{PositionName}}", mrf.PositionName ?? string.Empty)
                 .Replace("{{NoOfPositions}}", mrf.NoOfPositions.ToString())
                 .Replace("{{RequestedBy}}", manager.ToString())
                 .Replace("{{ApprovedOn}}", history.CreatedAt.ToString("dd-MM-yyyy"));

                        try
                        {
                            await _emailSender.SendEmail(
                                hrManagerEmail,
                                emailConfig.Subject,
                                htmlBody,
                                emailConfig.ToAddress,
                                emailConfig.CcAddress,
                                emailConfig.BccAddress,
                                emailConfig.FromAddress,
                                emailConfig.FromName,
                                ct
                            );

                            AppLogger.Info("[MRF] HR Manager Approval Email sent using template.");
                        }
                        catch (Exception ex)
                        {
                            AppLogger.Error($"[MRF] Failed to send approval email to HR Manager: {ex}");
                        }
                    }

                   
                    try
                    {
                      
                        if (hrManagerIds.Count()>0)
                        {
                            var configs = await _notificationConfigurationService.GetByCompanyModuleAsync(
                                (Guid)mrf.CompanyId,
                                null,
                                ModuleConstants.MRF,
                                ModuleConstants.MRFHRApproval,
                                ct
                            );

                            var config = configs.FirstOrDefault();

                            string notifTitle = config?.Title;
                            string notifMessage = config?.Description;
                            string notifAction = config?.Action ?? NotificationActions.MRF_APPROVAL;

                            await _notification.SendNotificationsAsync(
                                hrManagerIds,
                                notifTitle,
                                notifMessage,
                                notifAction,
                                mrf.Mrfid.ToString(),
                                ct
                            );

                            AppLogger.Info($"[MRF] Notification sent to HR Managers (UserId={hrManagerIds.ToArray()}) for MRF {mrf.Mrfid}.");
                        }
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"[Notification] Failed to send notification to HR Manager: {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine("[MRF] No HR Manager email found for company.");
                }
            }
            else if(ceoRoleId.Contains((short)approverRole) && dto.StatusId == rejectstatusId)
            {
                if (!string.IsNullOrEmpty(manager))
                {
                    Console.WriteLine($"[MRF] Manager Email: {manager}");
                    var emailConfig = await _user.GetEmailConfigurationAsync(
                        (Guid)mrf.CompanyId,
                        null,
                        ModuleConstants.MRF,
                        ModuleConstants.MRFRejected,
                        ct
                    );

                    if (emailConfig == null)
                    {
                        AppLogger.Warn("[MRF] Manager Approved Email Configuration not found.");
                    }
                    else
                    {
                        string htmlBody = emailConfig.Body
                 .Replace("{{ManagerName}}", manager ?? string.Empty)
                 .Replace("{{MrfNumber}}", mrf.MrfNumber ?? string.Empty)
                 .Replace("{{PositionName}}", mrf.PositionName ?? string.Empty)
                 .Replace("{{NoOfPositions}}", mrf.NoOfPositions.ToString())
                 .Replace("{{RequestedBy}}", manager.ToString())
                 .Replace("{{RejectedOn}}", history.CreatedAt.ToString("dd-MM-yyyy"))
                 .Replace("{{RejectionReason}}", dto.Reason.ToString()??string.Empty);
                        try
                        {
                            await _emailSender.SendEmail(
                                    managerEmail,
                                    emailConfig.Subject,
                                    htmlBody,
                                    emailConfig.ToAddress,
                                    emailConfig.CcAddress,
                                    emailConfig.BccAddress,
                                    emailConfig.FromAddress,
                                    emailConfig.FromName,
                                    ct
                                );

                            AppLogger.Info("[MRF] Manager Approved Email sent using template.");
                        }
                        catch (Exception ex)
                        {
                            AppLogger.Error($"[MRF] Failed to send rejection email to Manager: {ex}");
                        }
                    }


                }

            }
        }
        public async Task<bool> UpdateMrfMasterAsync(UpdateMrfMasterInDto dto, int loggedInUserId, CancellationToken ct)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            // Fetch existing record
            var entity = await _repo.GetByIdAsync(dto.MrfId, ct)
                ?? throw new KeyNotFoundException($"MRF {dto.MrfId} not found");

          
            var ceoApproved = await _repo.IsCeoApprovedAsync(dto.MrfId, ct);
            if (ceoApproved)
                throw new InvalidOperationException("This MRF has already been approved by the CEO and cannot be edited.");

            
            var oldData = new
            {
                entity.Mrfid,
                entity.PositionName,
                entity.NoOfPositions,
                entity.Justification,
                entity.RequiredBy,
                entity.IsBudgeted,
                entity.EditedBy,
                entity.EditedAt
            };

         
            entity.PositionName = dto.PositionName;
            entity.NoOfPositions = dto.NoOfPositions;
            entity.Justification = dto.Justification; 
            entity.RequiredBy = dto.RequiredBy?.ToUniversalTime();
            entity.IsBudgeted = dto.IsBudgeted;
            entity.EditedBy = loggedInUserId;
            entity.EditedAt = DateTime.UtcNow;

            // Save updated record
            await _repo.UpdateAsync(entity, ct);

            // Capture new data for audit
            var newData = new
            {
                entity.Mrfid,
                entity.PositionName,
                entity.NoOfPositions,
                entity.Justification,  
                entity.RequiredBy,
                entity.IsBudgeted,
                entity.EditedBy,
                entity.EditedAt
            };

            // Add audit log entry
            var auditId = await _auditRepository.AddAsync(
                nameof(Mrfmaster),
                entity.Mrfid.ToString(),
                oldValue: oldData,
                newValue: newData,
                dto.ReasonToEdit ?? "MRF Updated",
                loggedInUserId,
                ct
            );

            // Link ReasonId
            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }

        public async Task<bool> DeleteMrfMasterAsync(int mrfId, int loggedInUserId, CancellationToken ct)
        {
            // Fetch entity
            var entity = await _repo.GetByIdAsync(mrfId, ct)
                ?? throw new KeyNotFoundException($"MRF {mrfId} not found");

            
            var ceoApproved = await _repo.IsCeoApprovedAsync(mrfId, ct);
            if (ceoApproved)
                throw new InvalidOperationException("This MRF has already been approved by the CEO and cannot be deleted.");

            // Capture old data for audit
            var oldData = new
            {
                entity.Mrfid,
                entity.PositionName,
                entity.NoOfPositions,
                entity.Justification,
                entity.RequiredBy,
                entity.IsBudgeted,
                entity.IsActive,
                entity.EditedBy,
                entity.EditedAt
            };

            // Soft delete (set inactive)
            entity.IsActive = false;
            entity.EditedBy = loggedInUserId;
            entity.EditedAt = DateTime.UtcNow;

            // Save changes
            await _repo.UpdateAsync(entity, ct);

            // Capture new data for audit
            var newData = new
            {
                entity.Mrfid,
                entity.PositionName,
                entity.NoOfPositions,
                entity.Justification,
                entity.RequiredBy,
                entity.IsBudgeted,
                entity.IsActive,
                entity.EditedBy,
                entity.EditedAt
            };

            // Add audit log entry
            var auditId = await _auditRepository.AddAsync(
                nameof(Mrfmaster),
                entity.Mrfid.ToString(),
                oldValue: oldData,
                newValue: newData,
                reasonText: "Soft deleted MRF",
                loggedInUserId,
                ct
            );

            // Link ReasonId to the MRF record
            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }


        public async Task<PagedResult<MrfMasterDto>> GetAllMrfsWithHrvpAndCeoStatusAsync(
     Guid companyId,
     short? branchId,
     int? mrfId,
     int? statusId,
     string? searchText,
     int pageNo,
     int pageSize,
     CancellationToken ct = default)
        {
            var mrfs = await _repo.GetApprovedMrfByHrvpAndCeoAsync(
                companyId, branchId, mrfId, statusId, searchText, pageNo, pageSize, ct);
            var status = await _statusRepository.GetStatusByAction(StatusConstants.Pending, ct);
            int pendingstatusId = status?.StatusId ?? throw new Exception("Pending status not found in the system.");
            var hrRoleIds = await _repo.GetHRRoleIdsAsync(_user.CompanyId(), ct);
            var ceoRoleId = await _repo.GetCEORoleIdsAsync(_user.CompanyId(), ct);

            var rejectstatus = await _statusRepository.GetStatusByAction(StatusConstants.Rejected, ct);
            int rejectstatusId = rejectstatus?.StatusId ?? throw new Exception("Rejected status not found in the system.");

            var dtoList = mrfs.Items.Select(mrf =>
            {
                // 🔹 Get Latest HR Manager Status
                var latestHrManagerStatus = mrf.MrfstatusHistories
.Where(h => h.ApprovedByNavigation != null &&
            hrRoleIds.Contains((short)(h.ApprovedByNavigation?.Role?.RoleId)))
.OrderByDescending(h => h.CreatedAt)
.FirstOrDefault();

                var currentStatusId = latestHrManagerStatus?.StatusId ?? pendingstatusId;
                var currentStatusName = latestHrManagerStatus?.Status != null
                    ? latestHrManagerStatus.Status.StatusAction
                    : StatusConstants.Pending;

                // 🔹 Latest Allocation Info
                var allocation = mrf.Hrallocations?
                    .Where(a => a.IsActive)
                    .OrderByDescending(a => a.AllocationId)
                    .Select(a => new HrallocationDto
                    {
                        AllocationId = a.AllocationId,
                        Mrfid = a.Mrfid,
                        AllocatedTo = a.AllocatedTo,
                        IsAssigned = a.IsAssigned,
                        AllocatedToName = a.AllocatedToNavigation?.UserName ?? string.Empty,
                        CreatedBy = a.CreatedBy,
                        CreatedByName = a.CreatedByNavigation?.UserName ?? string.Empty,
                        EditedBy = a.EditedBy,
                        EditedByName = a.EditedByNavigation?.UserName ?? string.Empty,
                        CreatedAt = a.CreatedAt,
                        EditedAt = a.EditedAt,
                        IsActive = a.IsActive
                    })
                    .FirstOrDefault();

               
                var addedCandidates = mrf.CandidateScreenings?
                    .Count(c => c.IsActive && c.IsAddCandidate == true && c.StatusId != rejectstatusId) ?? 0;

                var remainingPositions = mrf.NoOfPositions - addedCandidates;

             
                return new MrfMasterDto
                {
                    MrfId = mrf.Mrfid,
                    MrfNumber = mrf.MrfNumber,
                    ReqDate = mrf.ReqDate,
                    PositionName = mrf.PositionName,
                    NoOfPositions = mrf.NoOfPositions,
                    Justification = mrf.Justification,
                    RequiredBy = mrf.RequiredBy,
       
                   
                    IsBudgeted = mrf.IsBudgeted,
                    CreatedAt = mrf.CreatedAt,
                    EditedAt = mrf.EditedAt,
                    IsActive = mrf.IsActive,
                    RequestedByName = mrf.RequestedByNavigation?.UserName,
                    CreatedByName = mrf.CreatedByNavigation?.UserName,
                    EditedByName = mrf.EditedByNavigation?.UserName,
                    AddedCandidates = addedCandidates,
                    RemainingPositions = remainingPositions,
                    CurrentStatus = currentStatusId,
                    CurrentStatusName = currentStatusName,
                    Allocation = allocation,
                    BranchId = mrf.BranchId,
                    BranchName = mrf.Branch?.BranchName,
                    TeamId = mrf.TeamId,
                    TeamName = mrf.Team?.TeamName,
                    DesignationId = mrf.DesignationId,
                    DesignationName = mrf.Designation?.DesignationName,
                    RoleId = mrf.RoleId,
                    RoleName = mrf.Role?.RoleName,
                    Location = mrf.Location,
                    ReportingManagerId = mrf.ReportingManagerId,
                    ReportingManagerName = mrf.ReportingManager?.UserName,
                    EmploymentId = mrf.EmploymentTypeId,
                    EmploymentTypeName = mrf.EmploymentType?.EmpTypeName,
                    Currency = mrf.Currency,
                    AnnualCtcFrom = mrf.AnnualCtcfrom,
                    AnnualCtcTo = mrf.AnnualCtcto,
                    PayrollType = mrf.PayrollType,
                    Qualification = mrf.Qualification,
                    KeyRequirements = mrf.KeyRequirements,
                    ExperienceFrom = mrf.ExperienceFrom,
                    ExperienceTo = mrf.ExperienceTo,
                    JobDescription = mrf.JobDescription,
                    IsOpenForEmployeeReferral = mrf.IsOpenForEmployeeReferral,
                    IsOpenForInternalJobPost = mrf.IsOpenForInternalJobPost,
                    Priority = mrf.Priority,
                    HiringType = mrf.HiringType,
                    ExistingEmployeeId = mrf.ExistingEmployeeId,
                    ExistingEmployeeName = mrf.ExistingEmployee?.UserName
                };
            }).ToList();

            return new PagedResult<MrfMasterDto>
            {
                TotalCount = mrfs.TotalCount,
                PageNo = pageNo,
                PageSize = pageSize,
                Items = dtoList
            };
        }


        public async Task<PagedResult<MrfMasterDto>> GetApprovedMrfByCeoAsync(
      Guid companyId,
      short? branchId,
      int? mrfId,
      int? statusId,
      string? searchText, // <-- new
      int pageNo,
      int pageSize,
      CancellationToken ct = default)
        {
            var items = await _repo.GetApprovedMrfByCeoAsync(
                companyId, branchId, mrfId, statusId, searchText, pageNo, pageSize, ct);
            var status = await _statusRepository.GetStatusByAction(StatusConstants.Pending, ct);
            int pendingstatusId = status?.StatusId ?? throw new Exception("Pending status not found in the system.");

            var ceoRoleId = await _repo.GetCEORoleIdsAsync(_user.CompanyId(), ct);
            var dtoList = items.Items.Select(m =>
            {
                var latestCeoStatus = m.MrfstatusHistories
                        .Where(h => h.ApprovedByNavigation != null &&
ceoRoleId.Contains((short)(h.ApprovedByNavigation?.Role?.RoleId)))
                    .OrderByDescending(h => h.CreatedAt)
                    .FirstOrDefault();

                return new MrfMasterDto
                {
                    MrfId = m.Mrfid,
                    MrfNumber = m.MrfNumber,
                    ReqDate = m.ReqDate,
                    PositionName = m.PositionName,
                    NoOfPositions = m.NoOfPositions,
                    Justification = m.Justification,
                    RequiredBy = m.RequiredBy,
                    BranchId = m.BranchId,
                    BranchName = m.Branch?.BranchName,
                    TeamId = m.TeamId,
                    TeamName = m.Team?.TeamName,
                    DesignationId = m.DesignationId,
                    DesignationName = m.Designation?.DesignationName,
                    RoleId = m.RoleId,
                    RoleName = m.Role?.RoleName,
                    Location = m.Location,
                    ReportingManagerId = m.ReportingManagerId,
                    ReportingManagerName = m.ReportingManager?.UserName,
                    EmploymentId = m.EmploymentTypeId,
                    EmploymentTypeName = m.EmploymentType?.EmpTypeName,
                    Currency = m.Currency,
                    AnnualCtcFrom = m.AnnualCtcfrom,
                    AnnualCtcTo = m.AnnualCtcto,
                    PayrollType = m.PayrollType,
                    Qualification = m.Qualification,
                    KeyRequirements = m.KeyRequirements,
                    ExperienceFrom = m.ExperienceFrom,
                    ExperienceTo = m.ExperienceTo,
                    JobDescription = m.JobDescription,
                    IsOpenForEmployeeReferral = m.IsOpenForEmployeeReferral,
                    IsOpenForInternalJobPost = m.IsOpenForInternalJobPost,
                    Priority = m.Priority,
                    HiringType = m.HiringType,
                    ExistingEmployeeId = m.ExistingEmployeeId,
                    ExistingEmployeeName = m.ExistingEmployee?.UserName,
                    IsBudgeted = m.IsBudgeted,
                    CreatedAt = m.CreatedAt,
                    EditedAt = m.EditedAt,
                    IsActive = m.IsActive,
                    RequestedByName = m.RequestedByNavigation?.UserName,
                    CreatedByName = m.CreatedByNavigation?.UserName,
                    EditedByName = m.EditedByNavigation?.UserName,
                    CurrentStatus = latestCeoStatus?.StatusId ?? pendingstatusId,
                    CurrentStatusName = latestCeoStatus?.Status?.StatusAction ?? StatusConstants.Pending
                };
            }).ToList();

            return new PagedResult<MrfMasterDto>
            {
                TotalCount = items.TotalCount,
                PageNo = pageNo,
                PageSize = pageSize,
                Items = dtoList
            };
        }



        public async Task<List<MrfUserDto>> GetHRUsersAsync(Guid companyId,short branchId, CancellationToken ct = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.", nameof(companyId));

            var users = await _repo.GetHRUsersAsync(companyId, branchId, ct);

            if (users == null || users.Count == 0)
                return new List<MrfUserDto>();

            var result = users.Select(u => new MrfUserDto
            {
                UserId = u.UserId,
                UserName = u.UserName ?? string.Empty,
                EmployeeCode = u.EmployeeCode ?? string.Empty
            })
            .ToList();

            return result;
        }





    }
}
