using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using HRMS_Infrastructure.Repository.TalentAcquistion;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace HRMS_Application.Services.TalentAcquisition
{
    public class InterviewModeService : InterviewModeData
    {
        private readonly InterviewModeRepo _interviewModeRepo;
        private readonly IAuditRepository _auditRepo; 
        private readonly ILogger<InterviewModeService> _logger;

        public InterviewModeService(
            InterviewModeRepo interviewModeRepo,
            IAuditRepository auditRepo,
            ILogger<InterviewModeService> logger)
        {
            _interviewModeRepo = interviewModeRepo;
            _auditRepo = auditRepo;
            _logger = logger;
        }

        public async Task<PagedResult<InterviewModeDto>> GetInterviewModesAsync(
            int? id,
            string? name,
            bool? isActive,
            int? pageNo,
            int? pageSize,
            string sortOrder = "asc",
            CancellationToken ct = default)
        {
            var modes = await _interviewModeRepo
                .GetInterviewModesAsync(id, name, isActive, sortOrder, ct);

            var totalCount = modes.Count();

            var data = modes.Select(i => new InterviewModeDto
            {
                InterviewModeId = i.Interviewmodeid,
                InterviewModeName = i.Interviewmodename,
                IsActive = i.Isactive,
                CreatedBy = i.Createdby,
                CreatedAt = i.Createdat,
                EditedBy = i.Editedby,
                EditedAt = i.Editedat,
                ReasonId = i.Reasonid
            }).ToList();

            if (pageNo.HasValue && pageSize.HasValue)
            {
                data = data
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToList();
            }

            return new PagedResult<InterviewModeDto>
            {
                Items = data,
                TotalCount = totalCount,
                PageNo = pageNo ?? 1,
                PageSize = pageSize ?? totalCount
            };
        }

        public async Task<int> AddInterviewModeAsync(
            string name,
            int createdByUserId,
            CancellationToken ct = default)
        {
            ValidateInterviewModeName(name);

            var existing = await _interviewModeRepo
                .GetInterviewModesAsync(null, name, true, "asc", ct);

            if (existing.Any())
                throw new InvalidOperationException($"Interview mode '{name}' already exists.");

            var entity = new Interviewmode
            {
                Interviewmodename = name.Trim(),
                Createdby = createdByUserId,
                Createdat = DateTime.UtcNow,
                Isactive = true
            };

            await _interviewModeRepo.AddInterviewModeAsync(entity, ct);

            // Audit Handled if exists
            await _auditRepo.AddAsync(nameof(Interviewmode),
                entity.Interviewmodeid.ToString(),
                null,
                name,
                "Created Interview Mode",
                createdByUserId,
                ct);

            return entity.Interviewmodeid;
        }

        public async Task<bool> UpdateInterviewModeAsync(
            int id,
            string name,
            int editedByUserId,
            CancellationToken ct = default)
        {
            ValidateInterviewModeName(name);

            var entity = await _interviewModeRepo.GetInterviewModeByIdAsync(id, ct);
            if (entity == null)
                return false;

            entity.Interviewmodename = name.Trim();
            entity.Editedby = editedByUserId;
            entity.Editedat = DateTime.UtcNow;

            await _interviewModeRepo.UpdateInterviewModeAsync(entity, ct);

            await _auditRepo.AddAsync(nameof(Interviewmode),
                id.ToString(),
                null,
                name,
                "Updated Interview Mode",
                editedByUserId,
                ct);

            return true;
        }

        public async Task<bool> DeleteInterviewModeAsync(
            int id,
            int editedByUserId,
            string? reason = null,
            CancellationToken ct = default)
        {
            var entity = await _interviewModeRepo.GetInterviewModeByIdAsync(id, ct);
            if (entity == null)
                return false;

            //if (await _interviewModeRepo.IsInterviewModeUsedAsync(id, ct))
            //    throw new InvalidOperationException("Interview Mode is already used in Interview table.");

            entity.Isactive = false;
            entity.Editedby = editedByUserId;
            entity.Editedat = DateTime.UtcNow;

            await _interviewModeRepo.UpdateInterviewModeAsync(entity, ct);

            await _auditRepo.AddAsync(nameof(Interviewmode),
                id.ToString(),
                null,
                null,
                reason ?? "Interview mode deactivated",
                editedByUserId,
                ct);

            return true;
        }

        private void ValidateInterviewModeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ValidationException("Interview Mode name cannot be empty.");

            if (!Regex.IsMatch(name.Trim(), @"^[A-Za-z\s]+$"))
                throw new ValidationException("Only letters and spaces allowed in mode name.");
        }
    }
}
