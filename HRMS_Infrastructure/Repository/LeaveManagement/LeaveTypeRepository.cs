using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.LeaveManagement
{
    public class LeaveTypeRepository : ILeaveTypeRepository
    {
        private readonly HRMSDbContext _context;

        public LeaveTypeRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<LeaveType> CreateLeaveTypeAsync(LeaveTypeDto leaveTypeDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var leaveType = new LeaveType
                {
                    LeaveTypeName = leaveTypeDto.LeaveTypeName?.Trim()
                          ?? throw new ArgumentException("Leave type name is required"),
                   // LeaveLimit = leaveTypeDto.LeaveLimit,
                    IsActive = leaveTypeDto.IsActive,
                    CreatedBy = leaveTypeDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                };

                var reason = new AuditLog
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
                _context.AuditLogs.Add(reason);

                await _context.SaveChangesAsync();

                // Now that LeaveTypeId is generated, update RecordId
                reason.RecordId = leaveType.LeaveTypeId.ToString();
                leaveType.ReasonId = reason.AuditId;

                _context.LeaveTypes.Update(leaveType);
                _context.AuditLogs.Update(reason);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return leaveType;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<bool> DeleteLeaveTypeAsync(int leaveTypeId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var leaveType = await _context.LeaveTypes.FindAsync((short)leaveTypeId);
                if (leaveType == null)
                    return false;

                var reason = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeaveType))?.GetTableName(),
                    RecordId = leaveTypeId.ToString(),
                    OldValue = JsonSerializer.Serialize(leaveType),
                    NewValue = null,
                    AuditInfo = $"Deleted Leave Type: {leaveType.LeaveTypeName}",
                    EditBy = 0, // This should ideally be the user ID performing the deletion
                    EditedAt = DateTime.UtcNow
                };

                // Soft delete
                leaveType.IsActive = false;
                leaveType.UpdatedAt = DateTime.UtcNow;
                leaveType.EditedBy = 0; // This should ideally be the user ID performing the deletion
                leaveType.ReasonId = reason.AuditId;

                // Update Reason with new value
                reason.NewValue = JsonSerializer.Serialize(leaveType);

                _context.AuditLogs.Add(reason);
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
                        //    LeaveTypeId = lt.LeaveTypeId,
                            LeaveTypeName = lt.LeaveTypeName,
                       //     LeaveLimit = lt.LeaveLimit,
                            IsActive = lt.IsActive,
                            CreatedBy = lt.CreatedBy,
                            EditedBy = lt.EditedBy,
                            CreatedAt = lt.CreatedAt,
                            UpdatedAt = lt.UpdatedAt,
                            ReasonId = lt.ReasonId
                        })
                        .ToListAsync();
        }

        public async Task<LeaveTypeDto> GetLeaveTypeAsync(int? leaveTypeId = null)
        {
            return await _context.LeaveTypes
                                   .Where(lt => !leaveTypeId.HasValue || lt.LeaveTypeId == leaveTypeId.Value)
                                   .Select(lt => new LeaveTypeDto
                                   {
                         //              LeaveTypeId = lt.LeaveTypeId,
                                       LeaveTypeName = lt.LeaveTypeName,
                            //           LeaveLimit = lt.LeaveLimit,
                                       IsActive = lt.IsActive,
                                       CreatedBy = lt.CreatedBy,
                                       EditedBy = lt.EditedBy,
                                       CreatedAt = lt.CreatedAt,
                                       UpdatedAt = lt.UpdatedAt,
                                       ReasonId = lt.ReasonId
                                   })
                                   .FirstOrDefaultAsync();
        }

        public async Task<LeaveType> UpdateLeaveTypeAsync(LeaveTypeDto leaveTypeDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var leaveType = await _context.LeaveTypes.FindAsync(leaveTypeDto.LeaveTypeId);
                if (leaveType == null)
                    return new();

                var oldValue = JsonSerializer.Serialize(leaveType);
                var newValue = JsonSerializer.Serialize(leaveTypeDto);

                var reason = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeaveType))?.GetTableName(),
                    RecordId = leaveType.LeaveTypeId.ToString(),
                    AuditInfo = $"Updated Leave Type: {leaveType.LeaveTypeName}",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = leaveTypeDto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Apply updates
                leaveType.LeaveTypeName = leaveTypeDto.LeaveTypeName.Trim();
         //       leaveType.LeaveLimit = leaveTypeDto.LeaveLimit;
                leaveType.IsActive = leaveTypeDto.IsActive;
                leaveType.ReasonId = reason.AuditId;
                leaveType.EditedBy = leaveTypeDto.EditedBy;
                leaveType.UpdatedAt = DateTime.UtcNow;

                _context.LeaveTypes.Update(leaveType);
                _context.AuditLogs.Add(reason);
                
                await _context.SaveChangesAsync();

                // Update Reason with the generated ReasonId
                leaveType.ReasonId = reason.AuditId;
                _context.LeaveTypes.Update(leaveType);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return leaveType;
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
