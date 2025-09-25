using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Configuration;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendanceRegularizationService : IAttendanceRegularizationService
    {
        private readonly IAttendanceRegularizationRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly PermissionSettings _permissions;

        public AttendanceRegularizationService(IAttendanceRegularizationRepository repo, IAuditRepository audit, IOptions<PermissionSettings> permissions)
        {
            _repo = repo;
            _audit = audit;
            _permissions = permissions.Value;
        }

        public async Task<PagedResult<RegularizationListItemDto>> ListAsync(
            RegularizationListRequestDto req,
            CurrentUserAccessor me,
            CancellationToken ct)
        {
            var permissions = me.Permissions.ToList();
            var uid = me.UserIdInt();
            IQueryable<AttendanceRegularization> qry = await _repo.QueryAsync(ct);

            if (permissions.Contains(_permissions.Attendance.RegularizationView))
            {
                // HR/Admin – full data
                if (req.DepartmentId.HasValue)
                    qry = qry.Where(r => r.User.DepartmentId == req.DepartmentId);

                if (req.DesignationId.HasValue)
                    qry = qry.Where(r => r.User.DesignationId == req.DesignationId);
            }
            else if (permissions.Contains(_permissions.Attendance.RegularizationViewTeam))
            {
                // Manager – only direct reports
                qry = qry.Where(r => r.User.ReportingTo == uid);
            }
            else if (permissions.Contains(_permissions.Attendance.RegularizationViewOwn))
            {
                // Employee – only own
                qry = qry.Where(r => r.UserId == uid);
            }
            else
            {
                throw new UnauthorizedAccessException("You do not have permission to view regularizations.");
            }

            return await ApplyFiltersAsync(qry, req, ct);
        }
        public async Task<IReadOnlyList<PendingRegularizationDto>> ListPendingAttendancesAsync(
                   CurrentUserAccessor me, CancellationToken ct)
        {
            Guard.Positive(me.UserIdInt(), nameof(me.UserId));
            AppLogger.Info($"[Service] Fetching pending attendances | User={me.UserIdInt()}");

            var list = await _repo.GetPendingAttendancesForUserAsync(me.UserIdInt(), ct);

            await _audit.AddAsync("DailyAttendance", "PENDING_REG_LIST", null,
                new { me.UserId }, "[LIST_PENDING_REGULARIZATION]", me.UserIdInt(), ct);

            return list;
        }

        public async Task<AttendanceRegularizationDto> ApplyAsync(
                   AttendanceRegularizationCreateDto dto, int createdBy, CancellationToken ct)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(dto.AttendanceId, nameof(dto.AttendanceId));

            var pendingId = await _repo.GetStatusIdAsync("PENDING", ct);
            var reviewerId = await _repo.GetReviewerForUserAsync(createdBy, ct);

            var entity = new AttendanceRegularization
            {
                AttendanceId = dto.AttendanceId,
                UserId = createdBy,
                RegularizationTypeId = dto.RegularizationTypeId,
                Remarks = dto.Remarks,
                StatusId = pendingId,
                ReviewerUserId = reviewerId,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            entity = await _repo.CreateAsync(entity, ct);
            await _audit.AddAsync("AttendanceRegularization", entity.RegularizationId.ToString(), null,
                MapToAuditDto(entity), "[APPLY] Attendance Regularization", createdBy, ct);

            return Map(entity);
        }

        public async Task<AttendanceRegularizationDto> ReviewAsync(
           AttendanceRegularizationReviewDto dto,
           int reviewerUserId,
           CancellationToken ct,
           bool restrictToTeam = false)
        {
            var entity = await _repo.GetAsync(dto.RegularizationId, ct)
                ?? throw new InvalidOperationException("Regularization not found");

            if (restrictToTeam && entity.User.ReportingTo != reviewerUserId)
                throw new UnauthorizedAccessException("You can only review your team’s regularization requests.");

            var newStatus = dto.Approve ? "APPROVED" : "REJECTED";
            entity.StatusId = await _repo.GetStatusIdAsync(newStatus, ct);
            entity.ReviewerUserId = reviewerUserId;
            entity.ReviewerComments = dto.ReviewerComments;
            entity.ReviewedAt = DateTime.UtcNow;
            entity.EditedBy = reviewerUserId;
            entity.EditedAt = DateTime.UtcNow;

            if (dto.Approve)
                await _repo.MarkAttendanceAsPresentAsync(entity.AttendanceId, reviewerUserId, ct);

            entity = await _repo.UpdateAsync(entity, ct);
            await _audit.AddAsync("AttendanceRegularization", entity.RegularizationId.ToString(), null,
                MapToAuditDto(entity), "[REVIEW] Attendance Regularization", reviewerUserId, ct);

            return Map(entity);
        }


        public async Task<int> ReviewBulkAsync(
                  AttendanceRegularizationBulkReviewDto dto,
                  int reviewerUserId,
                  CancellationToken ct,
                  bool restrictToTeam = false)
        {
            var items = await _repo.GetManyAsync(dto.RegularizationIds, ct);
            if (!items.Any()) return 0;

            if (restrictToTeam && items.Any(r => r.User.ReportingTo != reviewerUserId))
                throw new UnauthorizedAccessException("Some records are not in your team. Bulk review denied.");

            var newStatus = dto.Approve ? "APPROVED" : "REJECTED";
            var newStatusId = await _repo.GetStatusIdAsync(newStatus, ct);

            foreach (var e in items)
            {
                e.StatusId = newStatusId;
                e.ReviewerUserId = reviewerUserId;
                e.ReviewerComments = dto.ReviewerComments;
                e.ReviewedAt = DateTime.UtcNow;
                e.EditedBy = reviewerUserId;
                e.EditedAt = DateTime.UtcNow;

                if (dto.Approve)
                    await _repo.MarkAttendanceAsPresentAsync(e.AttendanceId, reviewerUserId, ct);
            }

            await _repo.UpdateManyAsync(items, ct);
            await _audit.AddAsync("AttendanceRegularization", "BULK", null,
                new { dto.RegularizationIds, dto.Approve }, "[BULK REVIEW]", reviewerUserId, ct);

            return items.Count;
        }
        // shared filters
        private static async Task<PagedResult<RegularizationListItemDto>> ApplyFiltersAsync(IQueryable<AttendanceRegularization> qry, RegularizationListRequestDto req, CancellationToken ct)
        {
            if (req.Month.HasValue && req.Year.HasValue)
                qry = qry.Where(r => r.Attendance.AttendanceDate.Month == req.Month && r.Attendance.AttendanceDate.Year == req.Year);

            if (!string.IsNullOrWhiteSpace(req.Status))
                qry = qry.Where(r => r.Status.StatusCode == req.Status.ToUpper());

            if (!string.IsNullOrWhiteSpace(req.Search))
            {
                var s = req.Search.ToLower();
                qry = qry.Where(r => r.User.UserName.ToLower().Contains(s) || r.Remarks.ToLower().Contains(s));
            }

            var total = await qry.CountAsync(ct);

            qry = req.SortBy?.ToLower() switch
            {
                "status" => req.SortDir == "desc" ? qry.OrderByDescending(r => r.Status.StatusCode) : qry.OrderBy(r => r.Status.StatusCode),
                "date" => req.SortDir == "desc" ? qry.OrderByDescending(r => r.Attendance.AttendanceDate) : qry.OrderBy(r => r.Attendance.AttendanceDate),
                _ => qry.OrderBy(r => r.Attendance.AttendanceDate)
            };

            var items = await qry.Skip((req.Page - 1) * req.PageSize).Take(req.PageSize)
                .Select(r => new RegularizationListItemDto(
                    r.RegularizationId,
                    r.Attendance.AttendanceDate,
                    r.User.UserName,
                    r.User.Department != null ? r.User.Department.DepartmentName : "",
                    r.User.Designation != null ? r.User.Designation.DesignationName : "",
                    r.RegularizationType.RegularizationTypeName,
                    r.Status.StatusCode,
                    r.Remarks,
                    r.ReviewerComments,
                    r.CreatedAt,
                    r.ReviewedAt
                )).ToListAsync(ct);

            return new PagedResult<RegularizationListItemDto>(req.Page, req.PageSize, total, items);
        }

        private static AttendanceRegularizationDto Map(AttendanceRegularization e) =>
            new AttendanceRegularizationDto(e.RegularizationId, e.AttendanceId, e.UserId, e.RegularizationTypeId,
                e.StatusId, e.Remarks, e.ReviewerUserId, e.ReviewerComments, e.ReviewedAt,
                e.IsActive, e.CreatedBy, e.EditedBy, e.CreatedAt, e.EditedAt);

        private static object MapToAuditDto(object entity)
        {
            return entity switch
            {
                AttendanceRegularization ar => new
                {
                    ar.RegularizationId,
                    ar.AttendanceId,
                    ar.UserId,
                    ar.RegularizationTypeId,
                    ar.StatusId,
                    ar.Remarks,
                    ar.ReviewerUserId,
                    ar.ReviewerComments,
                    ar.ReviewedAt,
                    ar.CreatedBy,
                    ar.EditedBy,
                    ar.CreatedAt,
                    ar.EditedAt
                },
                _ => entity
            };
        }
    }
}
