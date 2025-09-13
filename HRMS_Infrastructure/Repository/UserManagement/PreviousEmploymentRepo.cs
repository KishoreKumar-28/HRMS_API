using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class PreviousEmploymentRepo : IPreviousEmployment
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public PreviousEmploymentRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<PreviousEmploymentDto>> GetPreviousEmploymentsAsync(
            int? userId = null,
            int? roleId = null, 
            int? designationId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            var query = from p in _hRMSDbContext.PreviousEmployments
                        join createdByUser in _hRMSDbContext.Users on p.CreatedBy equals createdByUser.UserId into createdByGroup
                        from createdByUser in createdByGroup.DefaultIfEmpty()
                        join editedByUser in _hRMSDbContext.Users on p.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()
                        join role in _hRMSDbContext.Roles on p.RoleId equals role.RoleId into roleGroup
                        from role in roleGroup.DefaultIfEmpty()
                        join designation in _hRMSDbContext.Designations on p.DesignationId equals designation.DesignationId into desigGroup
                        from designation in desigGroup.DefaultIfEmpty()
                        where (!userId.HasValue || p.UserId == userId)
                           && (!roleId.HasValue || p.RoleId == roleId)
                           && (!designationId.HasValue || p.DesignationId == designationId)
                           && (!isActive.HasValue || p.IsActive == isActive)
                        select new PreviousEmploymentDto
                        {
                            Id = p.Id,
                            UserId = p.UserId,
                            CompanyName = p.CompanyName,
                            FromDate = p.FromDate,
                            ToDate = p.ToDate,
                            RoleId = p.RoleId,
                            RoleName = role != null ? role.RoleName : null,
                            DesignationId = p.DesignationId,
                            DesignationName = designation != null ? designation.DesignationName : null,
                            Salary = p.Salary,
                            FunctionalArea = p.FunctionalArea,
                            Location = p.Location,
                            Others = p.Others,
                            StatusId=p.StatusId,
                            IsActive = p.IsActive,
                            CreatedBy = p.CreatedBy,
                            CreatedByName = createdByUser.UserName,
                            EditedBy = p.EditedBy,
                            EditedByName = editedByUser.UserName,
                            CreatedAt = p.CreatedAt,
                            EditedAt = p.EditedAt,
                            ReasonId = p.ReasonId
                        };

            return await query.ToListAsync(ct);
        }

        public async Task<bool> CreatePreviousEmploymentAsync(PreviousEmploymentInDto dto, int userId, CancellationToken ct = default)
        {
            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            // ✅ Fetch default status (Pending)
            var status = await _hRMSDbContext.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct);

            if (status == null)
                throw new Exception("Pending status not found in the database.");

            var entity = new PreviousEmployment
            {
                UserId = userId,
                CompanyName = dto.CompanyName,
                FromDate = dto.FromDate,
                ToDate = dto.ToDate,
                RoleId = dto.RoleId,
                DesignationId = dto.DesignationId,
                Salary = dto.Salary,
                FunctionalArea = dto.FunctionalArea,
                Location = dto.Location,
                Others = dto.Others,
                StatusId = status.StatusId,  
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _hRMSDbContext.PreviousEmployments.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = "PreviousEmployment",
                RecordId = entity.Id.ToString(),
                OldValue = null,
                NewValue = JsonSerializer.Serialize(entity),
                AuditInfo = "Created new previous employment",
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


        public async Task<bool> UpdatePreviousEmploymentAsync(PreviousEmploymentUpdateDto dto, int userId, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.PreviousEmployments.FindAsync(dto.Id);
            if (entity == null) throw new KeyNotFoundException($"Previous employment record {dto.Id} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.UserId = dto.UserId;
            entity.CompanyName = dto.CompanyName;
            entity.FromDate = dto.FromDate;
            entity.ToDate = dto.ToDate;
            entity.RoleId = dto.RoleId;
            entity.DesignationId = dto.DesignationId;
            entity.Salary = dto.Salary;
            entity.FunctionalArea = dto.FunctionalArea;
            entity.Location = dto.Location;
            entity.Others = dto.Others;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var newSnapshot = JsonSerializer.Serialize(entity);

            var reason = new AuditLog
            {
                TableName = "PreviousEmployment",
                RecordId = entity.Id.ToString(),
                OldValue = oldSnapshot,
                NewValue = newSnapshot,
                AuditInfo = dto.ReasonToEdit ?? "Updated previous employment",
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



        public async Task<bool> DeletePreviousEmploymentAsync(int id, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.PreviousEmployments.FindAsync(id);
            if (entity == null) throw new KeyNotFoundException($"Previous employment record {id} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = "PreviousEmployment",
                RecordId = entity.Id.ToString(),
                OldValue = oldSnapshot,
                NewValue = JsonSerializer.Serialize(entity),
                AuditInfo = reasonText ?? "Soft deleted previous employment",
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
