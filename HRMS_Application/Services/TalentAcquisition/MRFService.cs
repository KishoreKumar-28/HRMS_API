
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using HRMS_Infrastructure.Repository.TalentAcquistion;
using Microsoft.Extensions.Options;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Engineering;
using System.Buffers.Text;
using System.Text;
using System.Text.Json;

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
        public MRFService(IMRFRepo repo, IAuditRepository auditRepository, IEmailSender emailSender, IOptions<PasswordResetOptions> resetOpt, CurrentUserAccessor user, IMRFPrefixRepo mrfPrefixRepo)
        {
            _repo = repo;
            _auditRepository = auditRepository;
            _emailSender = emailSender;
            _resetOpt = resetOpt.Value;
            _user = user;
            _mrfPrefixRepo = mrfPrefixRepo;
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

            var result = items.Select(m =>
            {
                var hrManagerHistory = m.MrfstatusHistories
                    .Where(h => h.ApprovedByNavigation?.Role?.RoleName == "HR Manager")
                    .OrderByDescending(h => h.CreatedAt)
                    .FirstOrDefault();

                var ceoHistory = m.MrfstatusHistories
                    .Where(h => string.Equals(h.ApprovedByNavigation?.Role?.RoleName, "CEO", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(h => h.CreatedAt)
                    .FirstOrDefault();

                var candidates = m.CandidateScreenings?.Select(c => new CandidateScreeningDto
                {
                    CandidateId = c.CandidateId,
                    Mrfid = c.Mrfid,
                    DepartmentId = c.DepartmentId,
                    DepartmentName = c.Department?.DepartmentName,
                    Experience = c.Experience,
                    JobTitle = c.JobTitle,
                    CandidateName = c.CandidateName,
                    Gender = c.Gender,
                    ResumeName = c.ResumeName,
                    ResumeUrl = c.ResumeUrl,
                    Dob = c.Dob,
                    EmailId = c.EmailId,
                    ContactNumber = c.ContactNumber,
                    HighestQualification = c.HighestQualification,
                    Specialization = c.Specialization,
                    Institution = c.Institution,
                    EducationStartDate = c.EducationStartDate,
                    EducationEndDate = c.EducationEndDate,
                    Percentage = c.Percentage,
                    CurrentCtc = c.CurrentCtc,
                    ExpectedCtc = c.ExpectedCtc,
                    CompanyName = c.CompanyName,
                    NoticePeriod = c.NoticePeriod,
                    Location = c.Location,
                    Hrremark = c.Hrremark,
                    EmployeeSource = c.EmployeeSource,
                    ReferralEmployeeId = c.ReferralEmployeeId,
                    StatusId = c.StatusId,
                    Status = c.Status?.StatusAction ?? "Pending",
                    CreatedAt = c.CreatedAt,
                    CreatedBy = c.CreatedBy,
                    CreatedByName = c.CreatedByNavigation?.UserName,
                    EditedAt = c.EditedAt,
                    EditedBy = c.EditedBy,
                    EditedByName = c.EditedByNavigation?.UserName,
                    IsActive = c.IsActive,
                    IsAddCandidate = c.IsAddCandidate,
                    Interviews = c.Interviews?.Select(i => new InterviewDto
                    {
                        InterviewId = i.InterviewId,
                        CandidateScreeningId = i.CandidateScreeningId,
                        InterviewModeId = i.InterviewModeId,
                        InterviewModeName = i.InterviewMode?.InterviewModeName ?? string.Empty,
                        Feedback = i.Feedback,
                        Status = i.Status?.StatusAction ?? "Pending",
                        ScheduledDate = i.ScheduledDate,
                        FromTime = i.FromTime,
                        ToTime = i.ToTime,
                        InterviewRound = i.InterviewRound,
                        PrimaryInterviewer = i.PrimaryInterviewer,
                        SecondaryInterviewer = i.SecondaryInterviewer,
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
                    MrfNumber = m.Mrfnumber,
                    ReqDate = m.ReqDate,
                    PositionName = m.PositionName,
                    NoOfPositions = m.NoOfPositions,
                    Justification = m.Justification,
                    AnnualCtc = m.AnnualCtc,
                    Function = m.Function,
                    Experience = m.Experience,
                    RequiredBy = m.RequiredBy,
                    IsBudgeted = m.IsBudgeted,
                    CreatedAt = m.CreatedAt,
                    EditedAt = m.EditedAt,
                    IsActive = m.IsActive,
                    RequestedByName = m.RequestedByNavigation?.UserName,
                    CreatedByName = m.CreatedByNavigation?.UserName,
                    EditedByName = m.EditedByNavigation?.UserName,
                    HrManagerStatus = hrManagerHistory?.Status?.StatusAction ?? "Pending",
                    CeoStatus = ceoHistory?.Status?.StatusAction ?? "Pending",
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

            var companyId = _user.CompanyId();

            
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
                CompanyId = companyId,
                BranchId = (short?)_user.BranchId(),
                RequiredBy = dto.RequiredBy?.ToUniversalTime(),
                IsBudgeted = dto.IsBudgeted,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                Experience = dto.Experience,
                Function = dto.Function,
                AnnualCtc = dto.AnnualCtc,
                Mrfnumber = normalizedMrfNumber
            };

            await _repo.SaveAsync(entity, ct);
            await _mrfPrefixRepo.UpdateSequenceAsync(companyId, nextNumber, loggedInUserId, ct);

          
            var auditData = new
            {
                entity.Mrfid,
                entity.Mrfnumber,
                entity.ReqDate,
                entity.RequestedBy,
                entity.PositionName,
                entity.NoOfPositions,
                entity.Experience,
                entity.Function,
                entity.AnnualCtc,
                entity.Justification,
                entity.CompanyId,
                entity.BranchId,
                entity.RequiredBy,
                entity.IsBudgeted,
                entity.CreatedBy,
                entity.CreatedAt,
                entity.IsActive
            };

            var auditId = await _auditRepository.AddAsync(
                nameof(Mrfmaster),
                entity.Mrfid.ToString(),
                oldValue: null,
                newValue: auditData,
                reasonText: "Created new MRF",
                loggedInUserId,
                ct
            );

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

           
            var history = new MrfstatusHistory
            {
                Mrfid = entity.Mrfid,
                StatusId = 3,
                ActionDate = DateTime.UtcNow,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            await _repo.SaveAsync(history, ct);

           
            var ceo = await _repo.GetCeoUserAsync((Guid)entity.CompanyId, ct);
            if (ceo == null || string.IsNullOrWhiteSpace(ceo.Email))
            {
                Console.WriteLine("[MRF] CEO not found or email empty for this company, skipping email.");
                return true;
            }

           
            string frontendUrl = "https://kryptosportal-brgsgphsfng0edga.centralindia-01.azurewebsites.net/en/talent-acquisition/approve-mrf-on-deck";
            string apiUrl = "https://portalapi.kryptosinfosys.com/api/MrfMaster/status/update";

            string Base64UrlEncode(string input) =>
                Convert.ToBase64String(Encoding.UTF8.GetBytes(input))
                    .TrimEnd('=')
                    .Replace('+', '-')
                    .Replace('/', '_');

            string encodedMrfId = Base64UrlEncode(entity.Mrfid.ToString());

           
            string approveUrl = $"{frontendUrl}?action=approve&mrfId={encodedMrfId}";
            string rejectUrl = $"{frontendUrl}?action=reject&mrfId={encodedMrfId}";

           
            string bodyHtml = $@"
        <h3>New MRF Request for Approval</h3>
        <p><b>MRF Number:</b> {entity.Mrfnumber}</p>
        <p><b>Position:</b> {entity.PositionName}</p>
        <p><b>No. of Positions:</b> {entity.NoOfPositions}</p>
        <p><b>Experience:</b> {entity.Experience}</p>
        <p><b>Function:</b> {entity.Function}</p>
        <p><b>Annual CTC:</b> {entity.AnnualCtc}</p>
        <p><b>Justification:</b> {entity.Justification}</p>
        <p><b>Required By:</b> {entity.RequiredBy:dd-MMM-yyyy}</p>
        <p><b>Requested By (UserId):</b> {entity.RequestedBy}</p>
        <br/>
        <a href='{approveUrl}' 
           style='padding:10px 20px;background-color:#28a745;color:white;text-decoration:none;border-radius:5px;'>
            Approve
        </a>
        &nbsp;&nbsp;
        <a href='{rejectUrl}' 
           style='padding:10px 20px;background-color:#dc3545;color:white;text-decoration:none;border-radius:5px;'>
           Reject
        </a>
        <br/><br/>
        <p>You can approve or reject this MRF directly using the above links.</p>
        <p>After clicking, your response will be recorded automatically through the approval API.</p>";

            try
            {
                Console.WriteLine($"[MRF] Sending approval email to CEO: {ceo.Email}");
                await _emailSender.SendEmailAsync(ceo.Email, "MRF Approval Required", bodyHtml, ct);
                Console.WriteLine("[MRF] Email successfully sent to CEO.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MRF] Failed to send email: {ex.Message}");
                throw;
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
            var hasActed = await _repo.HasUserAlreadyActedAsync(dto.MrfId, loggedInUserId, ct);
            if (hasActed)
                throw new InvalidOperationException("You have already taken action on this MRF.");

            // Capture old snapshot for audit
            var oldData = new
            {
                mrf.Mrfid,
                mrf.EditedBy,
                mrf.EditedAt
            };

            // Update metadata
            mrf.EditedBy = loggedInUserId;
            mrf.EditedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(mrf, ct);

            // Create status history record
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

            // Capture new snapshot for audit
            var newData = new
            {
                mrf.Mrfid,
                UpdatedStatusId = dto.StatusId,
                mrf.EditedBy,
                mrf.EditedAt,
                history.ActionDate,
                history.Reason
            };

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(Mrfmaster),
                mrf.Mrfid.ToString(),
                oldData,
                newData,
                $"Updated MRF status to ID {dto.StatusId}" + (dto.Reason != null ? $" (Reason: {dto.Reason})" : ""),
                loggedInUserId,
                ct
            );

            // Link ReasonId to audit
            mrf.ReasonId = auditId;
            await _repo.UpdateAsync(mrf, ct);

            // CEO -> HR mail logic
            var approverRole = await _repo.GetUserRoleNameAsync(loggedInUserId, ct);
            if (approverRole == "CEO" && dto.StatusId == 4)
            {
                var hrManagerEmail = await _repo.GetHrManagerEmailAsync((Guid)mrf.CompanyId, ct);
                if (!string.IsNullOrEmpty(hrManagerEmail))
                    await SendApprovalRequestToHrManagerAsync(mrf, hrManagerEmail, ct);
            }
        }
        private async Task SendApprovalRequestToHrManagerAsync(Mrfmaster mrf, string hrManagerEmail, CancellationToken ct)
        {
            string frontendBaseUrl = "https://yourfrontendapp.com/mrf-approval"; // replace with actual deployed link

            // Build Approve & Reject links
            string approveLink = $"{frontendBaseUrl}?mrfId={mrf.Mrfid}&status=approved&role=HRManager";
            string rejectLink = $"{frontendBaseUrl}?mrfId={mrf.Mrfid}&status=rejected&role=HRManager";

            string subject = $"MRF #{mrf.Mrfnumber} - Pending HR Manager Approval";

            string bodyHtml = $@"
            <p>Dear HR Manager,</p>
            <p>The MRF <strong>#{mrf.Mrfnumber}</strong> has been approved by the CEO and is now awaiting your approval.</p>
            <table style='border-collapse:collapse;margin-top:10px'>
                <tr><td><strong>Position:</strong></td><td>{mrf.PositionName}</td></tr>
                <tr><td><strong>Requested By:</strong></td><td>{mrf.RequestedByNavigation?.UserName}</td></tr>
                <tr><td><strong>Required By:</strong></td><td>{mrf.RequiredBy?.ToString("dd-MMM-yyyy")}</td></tr>
            </table>
            <p>Please take action using the buttons below:</p>
            <p>
                <a href='{approveLink}' style='background-color:#4CAF50;color:white;padding:10px 20px;text-decoration:none;border-radius:5px;'>Approve</a>
                &nbsp;
                <a href='{rejectLink}' style='background-color:#f44336;color:white;padding:10px 20px;text-decoration:none;border-radius:5px;'>Reject</a>
            </p>
            <p>Regards,<br/>HRMS System</p>
            ";

                        Console.WriteLine($"[Email] Sending email to {hrManagerEmail}...");
                        await _emailSender.SendEmailAsync(hrManagerEmail, subject, bodyHtml, ct);
                        Console.WriteLine("[Email] Email sent successfully.");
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

            // Capture old data for audit
            var oldData = new
            {
                entity.Mrfid,
                entity.PositionName,
                entity.NoOfPositions,
                entity.Justification,
                entity.AnnualCtc,
                entity.Experience,
                entity.Function,
                entity.RequiredBy,
                entity.IsBudgeted,
                entity.EditedBy,
                entity.EditedAt
            };

            // Update fields
            entity.PositionName = dto.PositionName;
            entity.NoOfPositions = dto.NoOfPositions;
            entity.Justification = dto.Justification;
            entity.Experience = dto.Experience;
            entity.Function = dto.Function;
            entity.AnnualCtc = dto.AnnualCtc;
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
                entity.AnnualCtc,
                entity.Experience,
                entity.Function,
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

            var dtoList = mrfs.Items.Select(mrf =>
            {
                
                var latestHrManagerStatus = mrf.MrfstatusHistories
                    .Where(h => h.IsActive &&
                                h.ApprovedByNavigation?.Role?.RoleName == "HR Manager")
                    .OrderByDescending(h => h.ActionDate)
                    .FirstOrDefault();

                var currentStatusId = latestHrManagerStatus?.StatusId ?? 3;
                var currentStatusName = latestHrManagerStatus?.Status != null
                    ? latestHrManagerStatus.Status.StatusAction
                    : "Pending";

                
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
                    .Count(c => c.IsActive && c.IsAddCandidate==true && c.StatusId != 5) ?? 0;

                var remainingPositions = mrf.NoOfPositions - addedCandidates;

                return new MrfMasterDto
                {
                    MrfId = mrf.Mrfid,
                    Mrfnumber = mrf.Mrfnumber,
                    ReqDate = mrf.ReqDate,
                    PositionName = mrf.PositionName,
                    NoOfPositions = mrf.NoOfPositions,
                    Justification = mrf.Justification,
                    RequiredBy = mrf.RequiredBy,
                    AnnualCtc=mrf.AnnualCtc,
                    Function=mrf.Function,
                    Experience=mrf.Function,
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
                    Allocation = allocation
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

            var dtoList = items.Items.Select(m =>
            {
                var latestCeoStatus = m.MrfstatusHistories
                    .Where(h => h.IsActive && h.ApprovedByNavigation?.Role?.RoleName == "CEO")
                    .OrderByDescending(h => h.CreatedAt)
                    .FirstOrDefault();

                return new MrfMasterDto
                {
                    MrfId = m.Mrfid,
                    Mrfnumber = m.Mrfnumber,
                    ReqDate = m.ReqDate,
                    PositionName = m.PositionName,
                    NoOfPositions = m.NoOfPositions,
                    Justification = m.Justification,
                    RequiredBy = m.RequiredBy,
                    AnnualCtc = m.AnnualCtc,
                    Function = m.Function,
                    Experience = m.Function,
                    IsBudgeted = m.IsBudgeted,
                    CreatedAt = m.CreatedAt,
                    EditedAt = m.EditedAt,
                    IsActive = m.IsActive,
                    RequestedByName = m.RequestedByNavigation?.UserName,
                    CreatedByName = m.CreatedByNavigation?.UserName,
                    EditedByName = m.EditedByNavigation?.UserName,
                    CurrentStatus = latestCeoStatus?.StatusId ?? 3,
                    CurrentStatusName = latestCeoStatus?.Status?.StatusAction ?? "Pending"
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






    }
}
