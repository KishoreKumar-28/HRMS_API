using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class MembershipRepo : IMembership
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public MembershipRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<MembershipDto>> GetMembershipListAsync(
            int? userId = null,
            int? membershipId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            var query = from m in _hRMSDbContext.Memberships
                        join createdByUser in _hRMSDbContext.Users on m.CreatedBy equals createdByUser.UserId into createdByGroup
                        from createdByUser in createdByGroup.DefaultIfEmpty()
                        join editedByUser in _hRMSDbContext.Users on m.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()
                        join reason in _hRMSDbContext.AuditLogs on m.ReasonId equals reason.AuditId into reasonGroup
                        from reason in reasonGroup.DefaultIfEmpty()
                        where (!userId.HasValue || m.UserId == userId)
                           && (!membershipId.HasValue || m.MembershipId == membershipId)
                           && (!isActive.HasValue || m.IsActive == isActive)
                        select new MembershipDto
                        {
                            MembershipId = m.MembershipId,
                            UserId = m.UserId,
                            Name = m.Name,
                            MembershipNo = m.MembershipNo,
                            Category = m.Category,
                            SubCategory = m.SubCategory,
                            Status = m.Status,
                            MembershipFrom = m.MembershipFrom,
                            MembershipTenureYears = m.MembershipTenureYears,
                            MembershipTenureMonths = m.MembershipTenureMonths,
                            Notes = m.Notes,
                            IsActive = m.IsActive,
                            CreatedBy = m.CreatedBy,
                            CreatedByName = createdByUser.UserName,
                            EditedBy = m.EditedBy,
                            EditedByName = editedByUser.UserName,
                            CreatedAt = m.CreatedAt,
                            EditedAt = m.EditedAt,
                            ReasonId = m.ReasonId,
                            ReasonName = reason.AuditInfo
                        };

            return await query.ToListAsync(ct);
        }

        public async Task<bool> CreateMembershipAsync(MembershipInDto dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                throw new ArgumentException("CreatedBy is required.", nameof(dto.CreatedBy));

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

                var entity = new Membership
                {
                    UserId = dto.UserId,
                    Name = dto.Name,
                    MembershipNo = dto.MembershipNo,
                    Category = dto.Category,
                    SubCategory = dto.SubCategory,
                    Status = dto.Status,
                    MembershipFrom = dto.MembershipFrom,
                    MembershipTenureYears = dto.MembershipTenureYears,
                    MembershipTenureMonths = dto.MembershipTenureMonths,
                    Notes = dto.Notes,
                    CreatedBy = dto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = dto.IsActive
                };

                _hRMSDbContext.Memberships.Add(entity);
                await _hRMSDbContext.SaveChangesAsync(ct);

                var reason = new AuditLog
                {
                    TableName = nameof(Membership),
                    RecordId = entity.MembershipId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(entity),
                    AuditInfo = "Created new membership",
                    EditBy = dto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _hRMSDbContext.AuditLogs.Add(reason);
                await _hRMSDbContext.SaveChangesAsync(ct);

                entity.ReasonId = reason.AuditId;
                await _hRMSDbContext.SaveChangesAsync(ct);

                await transaction.CommitAsync(ct);
                return true;
            
        }

        public async Task<bool> UpdateMembershipAsync(MembershipInDto dto, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.MembershipId <= 0) throw new ArgumentException("MembershipId is required.", nameof(dto.MembershipId));
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                throw new ArgumentException("EditedBy is required.", nameof(dto.EditedBy));

            var entity = await _hRMSDbContext.Memberships.FindAsync(new object[] { dto.MembershipId }, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Membership record {dto.MembershipId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.Name = dto.Name;
            entity.MembershipNo = dto.MembershipNo;
            entity.Category = dto.Category;
            entity.SubCategory = dto.SubCategory;
            entity.Status = dto.Status;
            entity.MembershipFrom = dto.MembershipFrom;
            entity.MembershipTenureYears = dto.MembershipTenureYears;
            entity.MembershipTenureMonths = dto.MembershipTenureMonths;
            entity.Notes = dto.Notes;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = dto.EditedBy;
            entity.EditedAt = DateTime.UtcNow;

            var newSnapshot = JsonSerializer.Serialize(entity);

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

           
                var reason = new AuditLog
                {
                    TableName = nameof(Membership),
                    RecordId = entity.MembershipId.ToString(),
                    OldValue = oldSnapshot,
                    NewValue = newSnapshot,
                    AuditInfo = dto.ReasonToEdit ?? "Updated membership",
                    EditBy = dto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                _hRMSDbContext.AuditLogs.Add(reason);
                await _hRMSDbContext.SaveChangesAsync(ct);

                entity.ReasonId = reason.AuditId;
                await _hRMSDbContext.SaveChangesAsync(ct);

                await transaction.CommitAsync(ct);
                return true;
            
        }

        public async Task<bool> DeleteMembershipAsync(int membershipId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _hRMSDbContext.Memberships.FindAsync(membershipId);
            if (entity == null) throw new KeyNotFoundException($"Membership record {membershipId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = nameof(Membership),
                RecordId = entity.MembershipId.ToString(),
                OldValue = oldSnapshot,
                NewValue = JsonSerializer.Serialize(entity),
                AuditInfo = reasonText ?? "Soft deleted membership",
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
