
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class EmployeeQualificationRepo : IEmployeeQualificationData
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public EmployeeQualificationRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<EmployeeQualificationDto>> GetEmployeeQualificationsAsync(
            int? userId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            var query = from q in _hRMSDbContext.EmployeeQualifications
                        join createdByUser in _hRMSDbContext.Users on q.CreatedBy equals createdByUser.UserId into createdByGroup
                        from createdByUser in createdByGroup.DefaultIfEmpty()
                        join editedByUser in _hRMSDbContext.Users on q.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()
                        where (!userId.HasValue || q.UserId == userId)
                           && (!isActive.HasValue || q.IsActive == isActive)
                        select new EmployeeQualificationDto
                        {
                            QualificationId = q.QualificationId,
                            UserId = q.UserId,
                            Qualification = q.Qualification,
                            Specialization = q.Specialization,
                            University = q.University,
                            Institute = q.Institute,
                            MediumOfInstruction = q.MediumOfInstruction,
                            YearOfPassing = q.YearOfPassing,
                            CourseType = q.CourseType,
                            StatusId=q.StatusId,
                            CourseAppraisal = q.CourseAppraisal,
                            IsActive = q.IsActive,
                            CreatedBy = q.CreatedBy,
                            CreatedByName = createdByUser.UserName,
                            EditedBy = q.EditedBy,
                            EditedByName = editedByUser.UserName,
                            CreatedAt = q.CreatedAt,
                            EditedAt = q.EditedAt,
                            ReasonId = q.ReasonId
                        };

            return await query.ToListAsync(ct);
        }

        public async Task<bool> CreateEmployeeQualificationAsync(EmployeeQualificationInDto dto, int userId, CancellationToken ct = default)
        {
            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            // ✅ Fetch default status (Pending)
            var status = await _hRMSDbContext.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct);

            if (status == null)
                throw new Exception("Pending status not found in the database.");

            var entity = new EmployeeQualification
            {
                UserId = userId,
                Qualification = dto.Qualification,
                Specialization = dto.Specialization,
                University = dto.University,
                Institute = dto.Institute,
                MediumOfInstruction = dto.MediumOfInstruction,
                YearOfPassing = dto.YearOfPassing,
                CourseType = dto.CourseType,
                CourseAppraisal = dto.CourseAppraisal,
                StatusId = status.StatusId,   
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _hRMSDbContext.EmployeeQualifications.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = "EmployeeQualification",
                RecordId = entity.QualificationId.ToString(),
                OldValue = null,
                NewValue = JsonSerializer.Serialize(entity),
                AuditInfo = "Created new employee qualification",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.AuditLogs.Add(reason);
            await _hRMSDbContext.SaveChangesAsync(ct);

            entity.ReasonId = reason.AuditId;
            await _hRMSDbContext.SaveChangesAsync(ct);

            await transaction.CommitAsync(ct);

            return true;
        }


        public async Task<bool> UpdateEmployeeQualificationAsync(EmployeeQualificationUpdateDto dto, int userId, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.EmployeeQualifications.FindAsync(dto.QualificationId);
            if (entity == null) throw new KeyNotFoundException($"Qualification {dto.QualificationId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.Qualification = dto.Qualification;
            entity.Specialization = dto.Specialization;
            entity.University = dto.University;
            entity.Institute = dto.Institute;
            entity.MediumOfInstruction = dto.MediumOfInstruction;
            entity.YearOfPassing = dto.YearOfPassing;
            entity.CourseType = dto.CourseType;
            entity.CourseAppraisal = dto.CourseAppraisal;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var newSnapshot = JsonSerializer.Serialize(entity);

            var reason = new AuditLog
            {
                TableName = "EmployeeQualification",
                RecordId = entity.QualificationId.ToString(),
                OldValue = oldSnapshot,
                NewValue = newSnapshot,
                AuditInfo = dto.ReasonToEdit ?? "Updated employee qualification",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.AuditLogs.Add(reason);
            await _hRMSDbContext.SaveChangesAsync(ct);

            entity.ReasonId = reason.AuditId;
            await _hRMSDbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return true;
        }

        public async Task<bool> DeleteEmployeeQualificationAsync(int qualificationId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.EmployeeQualifications.FindAsync(qualificationId);
            if (entity == null) throw new KeyNotFoundException($"Qualification {qualificationId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = "EmployeeQualification",
                RecordId = entity.QualificationId.ToString(),
                OldValue = oldSnapshot,
                NewValue = JsonSerializer.Serialize(entity),
                AuditInfo = reasonText ?? "Soft deleted employee qualification",
                EditBy = deletedBy,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.AuditLogs.Add(reason);
            await _hRMSDbContext.SaveChangesAsync(ct);

            entity.ReasonId = reason.AuditId;
            await _hRMSDbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return true;
        }
    }
}
