using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.LeaveManagement
{
    public class LeaveEntitlementRepository : ILeaveEntitlementRepository
    {
        private readonly HRMSDbContext _context;

        public LeaveEntitlementRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<LeaveEntitlement> CreateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var leaveEntitlement = new LeaveEntitlement
                {
                    EmpId = leaveEntitlementDto.EmpId,
                    LeaveTypeId = leaveEntitlementDto.LeaveTypeId,
                    EmpTypeId = leaveEntitlementDto.EmpTypeId,
                    Year = leaveEntitlementDto.Year,
                    TotalAllocated = leaveEntitlementDto.TotalAllocated,
                    TotalUsed = leaveEntitlementDto.TotalUsed,
                    CreatedBy = leaveEntitlementDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                };

                var reason = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeaveEntitlement))?.GetTableName(),
                    RecordId = leaveEntitlement.LeaveEntitlementId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(leaveEntitlementDto),
                    AuditInfo = $"Created Leave Entitlement",
                    EditBy = leaveEntitlementDto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.LeaveEntitlements.Add(leaveEntitlement);
                _context.AuditLogs.Add(reason);

                await _context.SaveChangesAsync();

                // Now that LeaveTypeId is generated, update RecordId
                reason.RecordId = leaveEntitlement.LeaveEntitlementId.ToString();
                leaveEntitlement.AuditId = reason.AuditId;

                _context.LeaveEntitlements.Update(leaveEntitlement);
                _context.AuditLogs.Update(reason);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return leaveEntitlement;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<bool> DeleteLeaveEntitlementAsync(long leaveEntitlementId, int deletedBy)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var leaveEntitlement = await _context.LeaveEntitlements.FindAsync(leaveEntitlementId);
                if (leaveEntitlement == null)
                    return false;

                var reason = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeaveEntitlement))?.GetTableName(),
                    RecordId = leaveEntitlementId.ToString(),
                    OldValue = JsonSerializer.Serialize(leaveEntitlement),
                    NewValue = null,
                    AuditInfo = $"Deleted Leave Entitlement",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Soft delete
                leaveEntitlement.IsActive = false;
                leaveEntitlement.UpdatedAt = DateTime.UtcNow;
                leaveEntitlement.EditedBy = deletedBy;
                leaveEntitlement.AuditId = reason.AuditId;

                // Update Reason with new value
                reason.NewValue = JsonSerializer.Serialize(leaveEntitlement);

                _context.AuditLogs.Add(reason);
                _context.LeaveEntitlements.Update(leaveEntitlement);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<IEnumerable<LeaveEntitlementDto>> GetLeaveEntitlementAsync(int empId, int? empTypeId = null, int? leaveTypeId = null)
        {
            var query = _context.LeaveEntitlements
            .AsQueryable();

            // Required filter
            query = query.Where(le => le.EmpId == empId);

            // Optional filters
            if (empTypeId.HasValue)
                query = query.Where(le => le.EmpTypeId == empTypeId.Value);

            if (leaveTypeId.HasValue)
                query = query.Where(le => le.LeaveTypeId == leaveTypeId.Value);

            return await query.Select(le => new LeaveEntitlementDto
            {
                LeaveEntitlementId = le.LeaveEntitlementId,
                EmpId = le.EmpId,
                LeaveTypeId = le.LeaveTypeId,
                EmpTypeId = le.EmpTypeId,
                Year = le.Year,
                TotalAllocated = le.TotalAllocated,
                TotalUsed = le.TotalUsed,
                IsActive = le.IsActive,
                CreatedBy = le.CreatedBy,
                EditedBy = le.EditedBy,
                CreatedAt = le.CreatedAt,
                UpdatedAt = le.UpdatedAt,
                AuditId = le.AuditId
            }).ToListAsync();
        }

        public async Task<LeaveEntitlementDto> GetLeaveEntitlementByIdAsync(long id)
        {
            var leaveEntitlement = await _context.LeaveEntitlements.FindAsync(id);
            if (leaveEntitlement == null)
                return new();

            return new LeaveEntitlementDto
            {
                LeaveEntitlementId = leaveEntitlement.LeaveEntitlementId,
                EmpId = leaveEntitlement.EmpId,
                LeaveTypeId = leaveEntitlement.LeaveTypeId,
                EmpTypeId = leaveEntitlement.EmpTypeId,
                Year = leaveEntitlement.Year,
                TotalAllocated = leaveEntitlement.TotalAllocated,
                TotalUsed = leaveEntitlement.TotalUsed,
                IsActive = leaveEntitlement.IsActive,
                CreatedBy = leaveEntitlement.CreatedBy,
                EditedBy = leaveEntitlement.EditedBy,
                CreatedAt = leaveEntitlement.CreatedAt,
                UpdatedAt = leaveEntitlement.UpdatedAt,
                AuditId = leaveEntitlement.AuditId
            };
        }

        public async Task<LeaveEntitlement> UpdateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var leaveEntitlement = await _context.LeaveEntitlements.FindAsync(leaveEntitlementDto.LeaveEntitlementId);
                if (leaveEntitlement == null)
                    return new();

                var oldValue = JsonSerializer.Serialize(leaveEntitlement);
                var newValue = JsonSerializer.Serialize(leaveEntitlementDto);

                var reason = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeaveEntitlement))?.GetTableName(),
                    RecordId = leaveEntitlement.LeaveEntitlementId.ToString(),
                    AuditInfo = $"Updated Leave Entitlement",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = leaveEntitlementDto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Apply updates
                leaveEntitlement.EmpId = leaveEntitlementDto.EmpId;
                leaveEntitlement.LeaveTypeId = leaveEntitlementDto.LeaveTypeId;
                leaveEntitlement.EmpTypeId = leaveEntitlementDto.EmpTypeId;
                leaveEntitlement.Year = leaveEntitlementDto.Year;
                leaveEntitlement.TotalAllocated = leaveEntitlementDto.TotalAllocated;
                leaveEntitlement.TotalUsed = leaveEntitlementDto.TotalUsed;

                leaveEntitlement.AuditId = reason.AuditId;
                leaveEntitlement.EditedBy = leaveEntitlementDto.EditedBy;
                leaveEntitlement.UpdatedAt = DateTime.UtcNow;
                leaveEntitlement.IsActive = leaveEntitlementDto.IsActive;

                _context.LeaveEntitlements.Update(leaveEntitlement);
                _context.AuditLogs.Add(reason);

                await _context.SaveChangesAsync();

                // Update Reason with the generated AuditId
                leaveEntitlement.AuditId = reason.AuditId;
                _context.LeaveEntitlements.Update(leaveEntitlement);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return leaveEntitlement;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }
    }
}
