using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HRMS_Infrastructure.Repository.LeaveManagement
{
    /// <inheritdoc />  
    public class LeaveEntitlementRepository : ILeaveEntitlementRepository
    {
        private readonly HRMSDbContext _context;

		private static readonly JsonSerializerOptions AuditSerializerOptions = new()
		{
			ReferenceHandler = ReferenceHandler.IgnoreCycles,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
		};

        public LeaveEntitlementRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<LeaveEntitlementDto> CreateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var leaveEntitlement = new LeaveEntitlement
                {
                    EmpId = leaveEntitlementDto.EmpId,
                    LeaveTypeId = leaveEntitlementDto.LeaveTypeId,
                    EmpTypeId = leaveEntitlementDto.EmpTypeId,
                    TotalAllocated = leaveEntitlementDto.TotalAllocated,
                    MonthAllocation = leaveEntitlementDto.MonthAllocation,
                    Year = leaveEntitlementDto.Year,
                    LastCreditedMonth = (short)DateTime.UtcNow.Month,
                    TotalUsed = leaveEntitlementDto.TotalUsed,
                    Balance = leaveEntitlementDto.Balance,
                    IsExpired = leaveEntitlementDto.IsExpired,
                    ExpiresOn = leaveEntitlementDto.ExpiresOn,
                    IsCarryForwardExpired = leaveEntitlementDto.IsCarryForwardExpired,
                    CarryForward = leaveEntitlementDto.CarryForward,
                    CarryForwardExpiry = leaveEntitlementDto.CarryForwardExpiry,
                    CreatedBy = leaveEntitlementDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = leaveEntitlementDto.IsActive,
                };

                _context.LeaveEntitlements.Add(leaveEntitlement);
                await _context.SaveChangesAsync();

                // Now that LeaveEntitlementId is generated, create AuditLog with correct RecordId
                var reason = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeaveEntitlement))?.GetTableName(),
                    RecordId = leaveEntitlement.LeaveEntitlementId.ToString(),
                    OldValue = null,
					NewValue = JsonSerializer.Serialize(ToAuditSnapshot(leaveEntitlementDto), AuditSerializerOptions),
                    AuditInfo = $"Created Leave Entitlement",
                    EditBy = leaveEntitlementDto.CreatedBy,
                    EditedAt = DateTime.UtcNow,
                };
                _context.AuditLogs.Add(reason);
                await _context.SaveChangesAsync();

                // Set AuditId only once
                leaveEntitlement.AuditId = reason.AuditId;
                _context.LeaveEntitlements.Update(leaveEntitlement);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var createdRecord = await GetLeaveEntitlementByIdAsync(leaveEntitlement.LeaveEntitlementId);

                return createdRecord ?? new();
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
                
                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeaveEntitlement))?.GetTableName(),
                    RecordId = leaveEntitlementId.ToString(),
					OldValue = JsonSerializer.Serialize(ToAuditSnapshot(leaveEntitlement), AuditSerializerOptions),
                    NewValue = null,
                    AuditInfo = $"Deleted Leave Entitlement",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Soft delete
                leaveEntitlement.IsActive = false;
                leaveEntitlement.UpdatedAt = DateTime.UtcNow;
                leaveEntitlement.EditedBy = deletedBy;

                // Update Reason with new value
				auditLog.NewValue = JsonSerializer.Serialize(ToAuditSnapshot(leaveEntitlement), AuditSerializerOptions);

                _context.AuditLogs.Add(auditLog);
                _context.LeaveEntitlements.Update(leaveEntitlement);

                await _context.SaveChangesAsync();

                // Update Audit Id with the generated AuditId
                leaveEntitlement.AuditId = auditLog.AuditId;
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

        public async Task<IEnumerable<LeaveEntitlementDto>> GetLeaveEntitlementAsync(int empId, int? empTypeId = null, int? leaveTypeId = null, short? year = null)
        {
            var query = from le in _context.LeaveEntitlements
                        join lt in _context.LeaveTypes on le.LeaveTypeId equals lt.LeaveTypeId into ltJoin
                        from lt in ltJoin.DefaultIfEmpty()
                        join et in _context.EmployeeTypes on le.EmpTypeId equals et.EmpTypeId into etJoin
                        from et in etJoin.DefaultIfEmpty()
                        where le.EmpId == empId
                        select new { le, lt, et };

			query = query.AsNoTracking();

            if (empTypeId.HasValue)
                query = query.Where(x => x.le.EmpTypeId == empTypeId.Value);

            if (leaveTypeId.HasValue)
                query = query.Where(x => x.le.LeaveTypeId == leaveTypeId.Value);

            if (year.HasValue)
                query = query.Where(x => x.le.Year == year.Value);


            var result = await query.Select(x => new LeaveEntitlementDto
            {
                LeaveEntitlementId = x.le.LeaveEntitlementId,
                EmpId = x.le.EmpId,
                LeaveTypeId = x.le.LeaveTypeId,
                LeaveTypeName = x.lt != null ? x.lt.LeaveTypeName : string.Empty,
                EmpTypeId = x.le.EmpTypeId,
                EmpTypeName = x.et != null ? x.et.EmpTypeName : string.Empty,
                TotalAllocated = x.le.TotalAllocated,
                MonthAllocation = x.le.MonthAllocation,
                Year = x.le.Year,
                LastCreditedMonth = x.le.LastCreditedMonth,
                TotalUsed = x.le.TotalUsed,
                Balance = x.le.Balance,
                IsExpired = x.le.IsExpired,
                ExpiresOn = x.le.ExpiresOn,
                IsCarryForwardExpired = x.le.IsCarryForwardExpired,
                CarryForward = x.le.CarryForward,
                CarryForwardExpiry = x.le.CarryForwardExpiry,
                IsActive = x.le.IsActive,
                CreatedBy = x.le.CreatedBy,
                EditedBy = x.le.EditedBy,
                CreatedAt = x.le.CreatedAt,
                UpdatedAt = x.le.UpdatedAt,
                AuditId = x.le.AuditId
            }).ToListAsync();

            return result;
        }

        public async Task<LeaveEntitlementDto> GetLeaveEntitlementByIdAsync(long id)
        {
            var result = await (from le in _context.LeaveEntitlements
                                where le.LeaveEntitlementId == id
                                join lt in _context.LeaveTypes on le.LeaveTypeId equals lt.LeaveTypeId into ltJoin
                                from lt in ltJoin.DefaultIfEmpty()
                                join et in _context.EmployeeTypes on le.EmpTypeId equals et.EmpTypeId into etJoin
                                from et in etJoin.DefaultIfEmpty()
                                select new LeaveEntitlementDto
                                {
                                    LeaveEntitlementId = le.LeaveEntitlementId,
                                    EmpId = le.EmpId,
                                    LeaveTypeId = le.LeaveTypeId,
                                    LeaveTypeName = lt != null ? lt.LeaveTypeName : string.Empty,
                                    EmpTypeId = le.EmpTypeId,
                                    EmpTypeName = et != null ? et.EmpTypeName : string.Empty,
                                    TotalAllocated = le.TotalAllocated,
                                    MonthAllocation = le.MonthAllocation,
                                    Year = le.Year,
                                    LastCreditedMonth = le.LastCreditedMonth,
                                    TotalUsed = le.TotalUsed,
                                    Balance = le.Balance,
                                    IsExpired = le.IsExpired,
                                    ExpiresOn = le.ExpiresOn,
                                    IsCarryForwardExpired = le.IsCarryForwardExpired,
                                    CarryForward = le.CarryForward,
                                    CarryForwardExpiry = le.CarryForwardExpiry,
                                    IsActive = le.IsActive,
                                    CreatedBy = le.CreatedBy,
                                    EditedBy = le.EditedBy,
                                    CreatedAt = le.CreatedAt,
                                    UpdatedAt = le.UpdatedAt,
                                    AuditId = le.AuditId
                                }).FirstOrDefaultAsync();

            return result ?? new LeaveEntitlementDto();
        }

        public async Task<LeaveEntitlementDto> UpdateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var leaveEntitlement = await _context.LeaveEntitlements.FindAsync(leaveEntitlementDto.LeaveEntitlementId);
                if (leaveEntitlement == null)
                    return new();

				var oldValue = JsonSerializer.Serialize(ToAuditSnapshot(leaveEntitlement), AuditSerializerOptions);
				var newValue = JsonSerializer.Serialize(ToAuditSnapshot(leaveEntitlementDto), AuditSerializerOptions);

                var auditLog = new AuditLog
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
                leaveEntitlement.MonthAllocation = leaveEntitlementDto.MonthAllocation;
                leaveEntitlement.LastCreditedMonth = leaveEntitlementDto.LastCreditedMonth;
                leaveEntitlement.Balance = leaveEntitlementDto.Balance;
                leaveEntitlement.IsExpired = leaveEntitlementDto.IsExpired;
                leaveEntitlement.ExpiresOn = leaveEntitlementDto.ExpiresOn;
                leaveEntitlement.IsCarryForwardExpired = leaveEntitlementDto.IsCarryForwardExpired;
                leaveEntitlement.CarryForward = leaveEntitlementDto.CarryForward;
                leaveEntitlement.CarryForwardExpiry = leaveEntitlementDto.CarryForwardExpiry;


                leaveEntitlement.EditedBy = leaveEntitlementDto.EditedBy;
                leaveEntitlement.UpdatedAt = DateTime.UtcNow;
                leaveEntitlement.IsActive = leaveEntitlementDto.IsActive;

                _context.LeaveEntitlements.Update(leaveEntitlement);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Update Audit Id with the generated AuditId
                leaveEntitlement.AuditId = auditLog.AuditId;
                _context.LeaveEntitlements.Update(leaveEntitlement);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var updatedRecord = await GetLeaveEntitlementByIdAsync(leaveEntitlement.LeaveEntitlementId);

                return updatedRecord ?? new();
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

		private static object ToAuditSnapshot(LeaveEntitlementDto dto) => new
		{
			dto.LeaveEntitlementId,
			dto.EmpId,
			dto.LeaveTypeId,
			dto.EmpTypeId,
			dto.Year,
			dto.LastCreditedMonth,
			dto.TotalAllocated,
			dto.MonthAllocation,
			dto.TotalUsed,
			dto.Balance,
			dto.IsExpired,
			dto.ExpiresOn,
			dto.IsCarryForwardExpired,
			dto.CarryForward,
			dto.CarryForwardExpiry,
			dto.IsActive,
			dto.CreatedBy,
			dto.EditedBy,
			dto.CreatedAt,
			dto.UpdatedAt,
			dto.AuditId
		};

		private static object ToAuditSnapshot(LeaveEntitlement entity) => new
		{
			entity.LeaveEntitlementId,
			entity.EmpId,
			entity.LeaveTypeId,
			entity.EmpTypeId,
			entity.Year,
			entity.LastCreditedMonth,
			entity.TotalAllocated,
			entity.MonthAllocation,
			entity.TotalUsed,
			entity.Balance,
			entity.IsExpired,
			entity.ExpiresOn,
			entity.IsCarryForwardExpired,
			entity.CarryForward,
			entity.CarryForwardExpiry,
			entity.IsActive,
			entity.CreatedBy,
			entity.EditedBy,
			entity.CreatedAt,
			entity.UpdatedAt,
			entity.AuditId
		};
    }
}
