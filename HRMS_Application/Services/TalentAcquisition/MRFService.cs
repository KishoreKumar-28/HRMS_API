
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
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
        public MRFService(IMRFRepo repo, IAuditRepository auditRepository, IEmailSender emailSender, IOptions<PasswordResetOptions> resetOpt)
        {
            _repo = repo;
            _auditRepository = auditRepository;
            _emailSender = emailSender;
            _resetOpt = resetOpt.Value;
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
            
                CurrentStatus = m.MrfstatusHistories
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
                ReqDate = dto.ReqDate,
                RequestedBy = loggedInUserId,
                PositionName = dto.PositionName,
                NoOfPositions = dto.NoOfPositions,
                Justification = dto.Justification,
                RequiredBy = dto.RequiredBy,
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
            var ceo = await _repo.GetCeoUserAsync(ct);
            if (ceo == null)
            {
                Console.WriteLine("[MRF] No CEO found, skipping email.");
                return true;
            }

            if (string.IsNullOrWhiteSpace(ceo.Email))
            {
                Console.WriteLine("[MRF] CEO email is empty, skipping email.");
                return true;
            }
            string frontendUrl = _resetOpt.BaseUrl;
            string Base64UrlEncode(string input)
            {
                return Convert.ToBase64String(Encoding.UTF8.GetBytes(input))
                    .TrimEnd('=')       
                    .Replace('+', '-')  
                    .Replace('/', '_'); 
            }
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
        public async Task UpdateMrfStatusAsync(int mrfId, bool isApproved, int loggedInUserId, CancellationToken ct)
        {
            var mrf = await _repo.GetByIdAsync(mrfId, ct);
            if (mrf == null)
                throw new Exception("MRF not found.");
          
            mrf.EditedBy = loggedInUserId;
            mrf.EditedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(mrf, ct);
            var history = new MrfstatusHistory
            {
                Mrfid = mrfId,
                StatusId = isApproved ? 4: 5, 
                ApprovedBy = loggedInUserId,
                ActionDate = DateTime.UtcNow,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.SaveAsync(history, ct); 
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
        public async Task<IEnumerable<MrfMasterDto>> GetApprovedMrfByHrvpAndCeoAsync(CancellationToken ct = default)
        {
            var items = await _repo.GetApprovedMrfByHrvpAndCeoAsync(ct);

            return items.Select(m => new MrfMasterDto
            {
                MrfId = m.Mrfid,
                Mrfnumber= m.Mrfnumber,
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
                EditedByName = m.EditedByNavigation?.UserName
            }).ToList();
        }
        public async Task<IEnumerable<MrfMasterDto>> GetApprovedMrfByCeoAsync(CancellationToken ct = default)
        {
            var items = await _repo.GetApprovedMrfByCeoAsync(ct);

            return items.Select(m => new MrfMasterDto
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
                EditedByName = m.EditedByNavigation?.UserName
            }).ToList();
        }

    }
}
