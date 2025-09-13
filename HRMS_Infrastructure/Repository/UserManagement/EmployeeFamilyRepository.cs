using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class EmployeeFamilyRepo : IEmployeeFamilyData
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public EmployeeFamilyRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<EmployeeFamilyDto>> GetEmployeeFamiliesAsync(
            int? userId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            var query = from f in _hRMSDbContext.EmployeeFamilies
                        join createdByUser in _hRMSDbContext.Users on f.CreatedBy equals createdByUser.UserId into createdByGroup
                        from createdByUser in createdByGroup.DefaultIfEmpty()
                        join editedByUser in _hRMSDbContext.Users on f.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()
                        where (!userId.HasValue || f.UserId == userId)
                           && (!isActive.HasValue || f.IsActive == isActive)
                        select new EmployeeFamilyDto
                        {
                            FamilyId = f.FamilyId,
                            UserId = f.UserId,
                            MemberName = f.MemberName,
                            Relationship = f.Relationship,
                            DateOfBirth = f.DateOfBirth,
                            Occupation = f.Occupation,
                            IncomePerAnnum = f.IncomePerAnnum,
                            NomineeForPf = f.NomineeForPf,
                            PfsharePercentage = f.PfsharePercentage,
                            NomineeForGratuity = f.NomineeForGratuity,
                            GratuitySharePercentage = f.GratuitySharePercentage,
                            StatusId=f.StatusId,
                            IsActive = f.IsActive,
                            CreatedBy = f.CreatedBy,
                            CreatedByName = createdByUser.UserName,
                            EditedBy = f.EditedBy,
                            EditedByName = editedByUser.UserName,
                            CreatedAt = f.CreatedAt,
                            
                            EditedAt = f.EditedAt,
                            ReasonId = f.ReasonId
                        };

            return await query.ToListAsync(ct);
        }

        public async Task<bool> CreateEmployeeFamilyAsync(EmployeeFamilyInDto dto, int userId, CancellationToken ct = default)
        {
            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

            
            var status = await _hRMSDbContext.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct);

            if (status == null)
                throw new Exception("Pending status not found in the database.");

            var entity = new EmployeeFamily
            {
                UserId = userId,
                MemberName = dto.MemberName,
                Relationship = dto.Relationship,
                DateOfBirth = dto.DateOfBirth,
                Occupation = dto.Occupation,
                IncomePerAnnum = dto.IncomePerAnnum,
                NomineeForPf = dto.NomineeForPf,
                PfsharePercentage = dto.PfsharePercentage,
                NomineeForGratuity = dto.NomineeForGratuity,
                GratuitySharePercentage = dto.GratuitySharePercentage,
                StatusId = status.StatusId,   
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _hRMSDbContext.EmployeeFamilies.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = "EmployeeFamily",
                RecordId = entity.FamilyId.ToString(),
                OldValue = null,
                NewValue = JsonSerializer.Serialize(entity),
                AuditInfo = "Created new employee family record",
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


        public async Task<bool> UpdateEmployeeFamilyAsync(EmployeeFamilyUpdateDto dto, int userId, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.EmployeeFamilies.FindAsync(dto.FamilyId);
            if (entity == null) throw new KeyNotFoundException($"Family record {dto.FamilyId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.MemberName = dto.MemberName;
            entity.Relationship = dto.Relationship;
            entity.DateOfBirth = dto.DateOfBirth;
            entity.Occupation = dto.Occupation;
            entity.IncomePerAnnum = dto.IncomePerAnnum;
            entity.NomineeForPf = dto.NomineeForPf;
            entity.PfsharePercentage = dto.PfsharePercentage;
            entity.NomineeForGratuity = dto.NomineeForGratuity;
            entity.GratuitySharePercentage = dto.GratuitySharePercentage;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var newSnapshot = JsonSerializer.Serialize(entity);

            var reason = new AuditLog
            {
                TableName = "EmployeeFamily",
                RecordId = entity.FamilyId.ToString(),
                OldValue = oldSnapshot,
                NewValue = newSnapshot,
                AuditInfo = dto.ReasonToEdit ?? "Updated employee family record",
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

        public async Task<bool> DeleteEmployeeFamilyAsync(int familyId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.EmployeeFamilies.FindAsync(familyId);
            if (entity == null) throw new KeyNotFoundException($"Family record {familyId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = "EmployeeFamily",
                RecordId = entity.FamilyId.ToString(),
                OldValue = oldSnapshot,
                NewValue = JsonSerializer.Serialize(entity),
                AuditInfo = reasonText ?? "Soft deleted employee family record",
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
