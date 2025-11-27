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
    public class LeaveTypeRepository : ILeaveTypeRepository
    {
        private readonly HRMSDbContext _context;

        public LeaveTypeRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<LeaveTypeDto> CreateLeaveTypeAsync(LeaveTypeDto leaveTypeDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var leaveType = new LeaveType
                {
                    LeaveTypeName = leaveTypeDto.LeaveTypeName,
                    ShortCode = leaveTypeDto.ShortCode,
                    IsPaidLeave = leaveTypeDto.IsPaidLeave,
                    CompanyId = leaveTypeDto.CompanyId,
                    IsActive = leaveTypeDto.IsActive,
                    CreatedBy = leaveTypeDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                };

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeaveType))?.GetTableName(),
                    RecordId = leaveType.LeaveTypeId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(leaveTypeDto),
                    AuditInfo = $"Created Leave Type: {leaveTypeDto.LeaveTypeName}",
                    EditBy = leaveTypeDto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.LeaveTypes.Add(leaveType);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Now that LeaveTypeId is generated, update RecordId
                auditLog.RecordId = leaveType.LeaveTypeId.ToString();
                leaveType.AuditId = auditLog.AuditId;

                _context.LeaveTypes.Update(leaveType);
                _context.AuditLogs.Update(auditLog);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var createdEntity = await GetLeaveTypeAsync(leaveType.LeaveTypeId);
                return createdEntity;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<bool> DeleteLeaveTypeAsync(int leaveTypeId, int deletedBy)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var leaveType = await _context.LeaveTypes.FindAsync(leaveTypeId);
                if (leaveType == null)
                    return false;

                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve
                };
                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeaveType))?.GetTableName(),
                    RecordId = leaveTypeId.ToString(),
                    OldValue = JsonSerializer.Serialize(leaveType, options),
                    NewValue = null,
                    AuditInfo = $"Deleted Leave Type: {leaveType.LeaveTypeName}",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Soft delete
                leaveType.IsActive = false;
                leaveType.UpdatedAt = DateTime.UtcNow;
                leaveType.EditedBy = deletedBy;

                // Update Audit Log with new value
                auditLog.NewValue = JsonSerializer.Serialize(leaveType, options);

                _context.AuditLogs.Add(auditLog);
                _context.LeaveTypes.Update(leaveType);

                await _context.SaveChangesAsync();

                // Update Audit Id with the generated AuditId
                leaveType.AuditId = auditLog.AuditId;
                _context.LeaveTypes.Update(leaveType);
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

        public async Task<IEnumerable<LeaveTypeDto>> GetAllLeaveTypesAsync()
        {
            return await _context.LeaveTypes
                        .Select(lt => new LeaveTypeDto
                        {
                            LeaveTypeId = lt.LeaveTypeId,
                            LeaveTypeName = lt.LeaveTypeName,
                            ShortCode = lt.ShortCode,
                            IsPaidLeave = lt.IsPaidLeave,
                            CompanyId = lt.CompanyId,
                            IsActive = lt.IsActive,
                            CreatedBy = lt.CreatedBy,
                            EditedBy = lt.EditedBy,
                            CreatedAt = lt.CreatedAt,
                            UpdatedAt = lt.UpdatedAt,
                            AuditId = lt.AuditId
                        })
                        .ToListAsync();
        }

        public async Task<LeaveTypeDto> GetLeaveTypeAsync(int? leaveTypeId = null)
        {
            return await _context.LeaveTypes
                                   .Where(lt => !leaveTypeId.HasValue || lt.LeaveTypeId == leaveTypeId.Value)
                                   .Select(lt => new LeaveTypeDto
                                   {
                                       LeaveTypeId = lt.LeaveTypeId,
                                       LeaveTypeName = lt.LeaveTypeName,
                                       ShortCode = lt.ShortCode,
                                       IsPaidLeave = lt.IsPaidLeave,
                                       CompanyId = lt.CompanyId,
                                       IsActive = lt.IsActive,
                                       CreatedBy = lt.CreatedBy,
                                       EditedBy = lt.EditedBy,
                                       CreatedAt = lt.CreatedAt,
                                       UpdatedAt = lt.UpdatedAt,
                                       AuditId = lt.AuditId
                                   })
                                   .FirstOrDefaultAsync() ?? new();
        }

        public async Task<LeaveTypeDto> UpdateLeaveTypeAsync(LeaveTypeDto leaveTypeDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var leaveType = await _context.LeaveTypes.FindAsync(leaveTypeDto.LeaveTypeId);
                if (leaveType == null)
                    return new();

                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve
                };
                var oldValue = JsonSerializer.Serialize(leaveType, options);
                var newValue = JsonSerializer.Serialize(leaveTypeDto, options);

                var reason = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeaveType))?.GetTableName(),
                    RecordId = leaveType.LeaveTypeId.ToString(),
                    AuditInfo = $"Updated Leave Type",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = leaveTypeDto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Apply updates
                leaveType.LeaveTypeName = leaveTypeDto.LeaveTypeName;
                leaveType.ShortCode = leaveTypeDto.ShortCode;
                leaveType.IsPaidLeave = leaveTypeDto.IsPaidLeave;
                leaveType.CompanyId = leaveTypeDto.CompanyId;
                leaveType.IsActive = leaveTypeDto.IsActive;
                leaveType.EditedBy = leaveTypeDto.EditedBy;
                leaveType.UpdatedAt = DateTime.UtcNow;

                _context.LeaveTypes.Update(leaveType);
                _context.AuditLogs.Add(reason);

                await _context.SaveChangesAsync();

                // Update Reason with the generated AuditId
                leaveType.AuditId = reason.AuditId;
                _context.LeaveTypes.Update(leaveType);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var updatedEntity = await GetLeaveTypeAsync(leaveType.LeaveTypeId);
                return updatedEntity;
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
