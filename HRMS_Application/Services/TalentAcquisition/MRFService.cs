
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.Extensions.Options;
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
        public MRFService(IMRFRepo repo, IAuditRepository auditRepository, IEmailSender emailSender, IOptions<PasswordResetOptions> resetOpt, CurrentUserAccessor user)
        {
            _repo = repo;
            _auditRepository = auditRepository;
            _emailSender = emailSender;
            _resetOpt = resetOpt.Value;
            _user = user;
        }

        public async Task<PagedResult<MrfMasterDto>> GetMrfMastersAsync(
     int? mrfId, bool? isActive, int pageNo, int pageSize, CancellationToken ct)
        {
            var (items, totalCount) = await _repo.GetMrfMastersAsync(mrfId, isActive, pageNo, pageSize, ct);

            var result = items.Select(m => new MrfMasterDto
            {
                MrfId = m.Mrfid,
                Mrfnumber = m.Mrfnumber,
                ReqDate = m.ReqDate,
                PositionName = m.PositionName,
                NoOfPositions = m.NoOfPositions,
                Justification = m.Justification,
                RequiredBy = m.RequiredBy,
                IsBudgeted = m.IsBudgeted,
                CreatedAt = m.CreatedAt,
                EditedAt = m.EditedAt,
                IsActive = m.IsActive,
                RequestedByName = m.RequestedByNavigation?.UserName,
                CreatedByName = m.CreatedByNavigation?.UserName,
                EditedByName = m.EditedByNavigation?.UserName,
                CurrentStatusName = m.MrfstatusHistories
                    .OrderByDescending(h => h.CreatedAt)
                    .FirstOrDefault()?.Status?.StatusAction
            });

            return new PagedResult<MrfMasterDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }


        public async Task<bool> CreateMrfMasterAsync(MrfMasterInDto dto, int loggedInUserId, CancellationToken ct)
        {
            var entity = new Mrfmaster
            {
                ReqDate = dto.ReqDate.ToUniversalTime(),
                RequestedBy = loggedInUserId,
                PositionName = dto.PositionName,
                NoOfPositions = dto.NoOfPositions,
                Justification = dto.Justification,
                CompanyId = _user.CompanyId(),
                BranchId = (short?)_user.BranchId(),
                RequiredBy = dto.RequiredBy?.ToUniversalTime(),
                IsBudgeted = dto.IsBudgeted,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.SaveAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Mrfmaster), entity.Mrfid.ToString(),
                null, JsonSerializer.Serialize(entity),
                "Created new MRF", loggedInUserId, ct);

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


            string frontendUrl = _resetOpt.BaseUrl;

            string Base64UrlEncode(string input) =>
                Convert.ToBase64String(Encoding.UTF8.GetBytes(input))
                    .TrimEnd('=')
                    .Replace('+', '-')
                    .Replace('/', '_');

            string encodedMrfId = Base64UrlEncode(entity.Mrfid.ToString());
            string approveUrl = $"{frontendUrl}/url?data={encodedMrfId}";
            string rejectUrl = $"{frontendUrl}/url?data={encodedMrfId}";

            string bodyHtml = $@"
        <h3>New MRF Request</h3>
        <p><b>Position:</b> {entity.PositionName}</p>
        <p><b>No. of Positions:</b> {entity.NoOfPositions}</p>
        <p><b>Requested By (UserId):</b> {entity.RequestedBy}</p>
        <p><b>Justification:</b> {entity.Justification}</p>
        <p><b>Required By:</b> {entity.RequiredBy:dd-MMM-yyyy}</p>
        <br/>
        <a href='{approveUrl}' style='padding:10px 20px;background:green;color:white;text-decoration:none;border-radius:5px;'>Approve</a>
        &nbsp;
        <a href='{rejectUrl}' style='padding:10px 20px;background:red;color:white;text-decoration:none;border-radius:5px;'>Reject</a>
    ";

            try
            {
                Console.WriteLine($"[MRF] Sending email to CEO: {ceo.Email}");
                await _emailSender.SendEmailAsync(ceo.Email, "New MRF Approval Required", bodyHtml, ct);
                Console.WriteLine("[MRF] Email successfully sent to CEO.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MRF] Failed to send email: {ex.Message}");
                throw;
            }

            return true;
        }



        public async Task UpdateMrfStatusAsync(int mrfId, int statusId, int loggedInUserId, CancellationToken ct)
        {
            Console.WriteLine($"[MRF] Updating status. MRFId: {mrfId}, StatusId: {statusId}, UserId: {loggedInUserId}");

            // Fetch MRF
            var mrf = await _repo.GetByIdAsync(mrfId, ct);
            if (mrf == null)
            {
                Console.WriteLine("[MRF] MRF not found.");
                throw new Exception("MRF not found.");
            }

            // Check if user already acted
            var hasActed = await _repo.HasUserAlreadyActedAsync(mrfId, loggedInUserId, ct);
            if (hasActed)
            {
                Console.WriteLine("[MRF] User has already acted on this MRF.");
                throw new InvalidOperationException("You have already taken action on this MRF.");
            }

            // Update MRF metadata
            mrf.EditedBy = loggedInUserId;
            mrf.EditedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(mrf, ct);
            Console.WriteLine("[MRF] MRF metadata updated.");

            // Create new status history
            var history = new MrfstatusHistory
            {
                Mrfid = mrfId,
                StatusId = statusId,
                ApprovedBy = loggedInUserId,
                ActionDate = DateTime.UtcNow,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            await _repo.SaveAsync(history, ct);
            Console.WriteLine("[MRF] Status history saved.");

            // Check approver role
            var approverRole = await _repo.GetUserRoleNameAsync(loggedInUserId, ct);
            Console.WriteLine($"[MRF] Approver Role: {approverRole}");

           
            if (approverRole == "CEO" && statusId == 4) 
            {
                Console.WriteLine("[MRF] CEO approved, fetching HR Manager email...");
                var hrManagerEmail = await _repo.GetHrManagerEmailAsync((Guid)mrf.CompanyId, ct);
                Console.WriteLine($"[MRF] HR Manager Email: {hrManagerEmail}");

                if (!string.IsNullOrEmpty(hrManagerEmail))
                {
                    Console.WriteLine("[MRF] Sending email to HR Manager...");
                    await SendApprovalRequestToHrManagerAsync(mrf, hrManagerEmail, ct);
                    Console.WriteLine("[MRF] Email sent to HR Manager successfully.");
                }
                else
                {
                    Console.WriteLine("[MRF] HR Manager email not found for this company.");
                }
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
            var entity = await _repo.GetByIdAsync(dto.MrfId, ct)
                ?? throw new KeyNotFoundException($"MRF {dto.MrfId} not found");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.PositionName = dto.PositionName;
            entity.NoOfPositions = dto.NoOfPositions;
            entity.Justification = dto.Justification;
            entity.RequiredBy = dto.RequiredBy;
            entity.IsBudgeted = dto.IsBudgeted;
            entity.EditedBy = loggedInUserId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var newSnapshot = JsonSerializer.Serialize(entity);
            var auditId = await _auditRepository.AddAsync(
                nameof(Mrfmaster), entity.Mrfid.ToString(),
                oldSnapshot, newSnapshot,
                "Updated MRF",
                loggedInUserId, ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }

        public async Task<bool> DeleteMrfMasterAsync(int mrfId, int loggedInUserId, CancellationToken ct)
        {
            var entity = await _repo.GetByIdAsync(mrfId, ct)
                ?? throw new KeyNotFoundException($"MRF {mrfId} not found");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = loggedInUserId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var newSnapshot = JsonSerializer.Serialize(entity);
            var auditId = await _auditRepository.AddAsync(
                nameof(Mrfmaster), entity.Mrfid.ToString(),
                oldSnapshot, newSnapshot,
                "Soft deleted MRF",
                loggedInUserId, ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }
        public async Task<PagedResult<MrfMasterDto>> GetAllMrfsWithHrvpAndCeoStatusAsync(
     Guid companyId,
     short? branchId,
     int? mrfId,
     int? statusId,
     int pageNo,
     int pageSize,
     CancellationToken ct = default)
        {
            var mrfs = await _repo.GetApprovedMrfByHrvpAndCeoAsync(
                companyId,
                branchId,
                mrfId,
                statusId,
                pageNo,
                pageSize,
                ct
            );

            var dtoList = mrfs.Items.Select(mrf =>
            {
                var latestHrManagerStatus = mrf.MrfstatusHistories
                    .Where(h => h.IsActive && h.ApprovedByNavigation?.Role?.RoleName == "HR Manager")
                    .OrderByDescending(h => h.ActionDate)
                    .FirstOrDefault();

                var currentStatusId = latestHrManagerStatus?.StatusId ?? 3;
                var currentStatusName = latestHrManagerStatus?.Status?.StatusAction ?? "Pending";

                return new MrfMasterDto
                {
                    MrfId = mrf.Mrfid,
                    Mrfnumber = mrf.Mrfnumber,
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
                    CurrentStatus = currentStatusId,
                    CurrentStatusName = currentStatusName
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
    int pageNo,
    int pageSize,
    CancellationToken ct = default)
        {
            var items = await _repo.GetApprovedMrfByCeoAsync(companyId, branchId, mrfId, statusId, pageNo, pageSize, ct);

            var dtoList = items.Items.Select(m =>
            {
                MrfstatusHistory latestCeoStatus = null;
                if (m.MrfstatusHistories != null && m.MrfstatusHistories.Any())
                {
                    latestCeoStatus = m.MrfstatusHistories
                        .Where(h => h.IsActive == true && h.ApprovedByNavigation != null
                                    && h.ApprovedByNavigation.Role != null
                                    && h.ApprovedByNavigation.Role.RoleName == "CEO")
                        .OrderByDescending(h => h.CreatedAt)
                        .FirstOrDefault();
                }

                return new MrfMasterDto
                {
                    MrfId = m.Mrfid,
                    Mrfnumber = m.Mrfnumber,
                    ReqDate = m.ReqDate,
                    PositionName = m.PositionName,
                    NoOfPositions = m.NoOfPositions,
                    Justification = m.Justification,
                    RequiredBy = m.RequiredBy,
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
