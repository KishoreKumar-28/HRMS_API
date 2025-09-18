using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens.Experimental;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.LeaveManagement
{
    public class LeaveTransactionRepository : ILeaveTransactionRepository
    {
        private readonly HRMSDbContext _context;

        public LeaveTransactionRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<LeaveTransaction> CreateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var leaveTransaction = new LeaveTransaction
                {
                    UserId = leaveTransactionDto.EmpId,
                    LeaveTypeId = leaveTransactionDto.LeaveTypeId,
                    FromDate = leaveTransactionDto.FromDate,
                    ToDate = leaveTransactionDto.ToDate,
                    NumberOfDays = leaveTransactionDto.NumberOfDays,
                    LeaveReason = leaveTransactionDto.LeaveReason,
                    LeaveDetail = leaveTransactionDto.LeaveDetail,
                    IsApproved = leaveTransactionDto.IsApproved,
                    ApprovedBy = leaveTransactionDto.ApprovedBy,
                    IsActive = leaveTransactionDto.IsActive,
                    CreatedBy = leaveTransactionDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow
                };

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeaveTransaction))?.GetTableName(),
                    RecordId = leaveTransaction.LeaveTransactionId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(leaveTransactionDto),
                    AuditInfo = $"Created Leave Transaction",
                    EditBy = leaveTransactionDto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.LeaveTransactions.Add(leaveTransaction);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Now that LeaveTransactionId is generated, update RecordId
                auditLog.RecordId = leaveTransaction.LeaveTransactionId.ToString();
                leaveTransaction.ReasonId = auditLog.AuditId;

                _context.LeaveTransactions.Update(leaveTransaction);
                _context.AuditLogs.Update(auditLog);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return leaveTransaction;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<bool> DeleteLeaveTransactionAsync(long leaveTransactionId, int deletedBy)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var leaveTransaction = await _context.LeaveTransactions.FindAsync(leaveTransactionId);
                if (leaveTransaction == null)
                    return false;

                var reason = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeaveTransaction))?.GetTableName(),
                    RecordId = leaveTransaction.ToString(),
                    OldValue = JsonSerializer.Serialize(leaveTransaction),
                    NewValue = null,
                    AuditInfo = $"Deleted Leave Transaction: {leaveTransaction.LeaveTransactionId}",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Soft delete
                leaveTransaction.UpdatedAt = DateTime.UtcNow;
                leaveTransaction.EditedBy = deletedBy;
                leaveTransaction.ReasonId = reason.AuditId;

                // Update Reason with new value
                reason.NewValue = JsonSerializer.Serialize(leaveTransaction);

                _context.AuditLogs.Add(reason);
                _context.LeaveTransactions.Update(leaveTransaction);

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

        public async Task<IEnumerable<LeaveTransactionDto>> GetAllLeaveTransactionAsync(int empId)
        {
            return await _context.LeaveTransactions
                .Where(t => t.UserId == empId)
                .Select(t => new LeaveTransactionDto
                {
                    LeaveTransactionId = t.LeaveTransactionId,
                    EmpId = t.UserId,
                    LeaveTypeId = t.LeaveTypeId,
                    FromDate = t.FromDate,
                    ToDate = t.ToDate,
                    NumberOfDays = t.NumberOfDays,
                    LeaveReason = t.LeaveReason,
                    LeaveDetail = t.LeaveDetail,
                    IsApproved = t.IsApproved,
                    ApprovedBy = t.ApprovedBy,
                    IsActive = t.IsActive,
                    CreatedBy = t.CreatedBy,
                    EditedBy = t.EditedBy,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    ReasonId = t.ReasonId
                })
                .ToListAsync();
        }

        public Task<IEnumerable<LeaveTransactionDto>> GetAllLeaveTransactionAsync(long empId)
        {
            throw new NotImplementedException();
        }

        public async Task<LeaveTransactionDto> GetLeaveTransactionByIdAsync(long id)
        {
            return await _context.LeaveTransactions
                .Where(t => t.LeaveTransactionId == id)
                .Select(t => new LeaveTransactionDto
                {
                    LeaveTransactionId = t.LeaveTransactionId,
                    EmpId = t.UserId,
                    LeaveTypeId = t.LeaveTypeId,
                    FromDate = t.FromDate,
                    ToDate = t.ToDate,
                    NumberOfDays = t.NumberOfDays,
                    LeaveReason = t.LeaveReason,
                    LeaveDetail = t.LeaveDetail,
                    IsApproved = t.IsApproved,
                    ApprovedBy = t.ApprovedBy,
                    IsActive = t.IsActive,
                    CreatedBy = t.CreatedBy,
                    EditedBy = t.EditedBy,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    ReasonId = t.ReasonId
                })
                .FirstOrDefaultAsync() ?? new();
        }

        public async Task<LeaveTransactionDto> GetLeaveTransactionByStatusAsync(bool isApproved, long? empId = null, long? leaveTypeId = null)
        {
            var query = _context.LeaveTransactions.Where(t => t.IsApproved == isApproved);

            if (empId.HasValue)
                query = query.Where(t => t.UserId == empId.Value);

            if (leaveTypeId.HasValue)
                query = query.Where(t => t.LeaveTypeId == leaveTypeId.Value);

            return await query
                .Select(t => new LeaveTransactionDto
                {
                    LeaveTransactionId = t.LeaveTransactionId,
                    LeaveTypeId = t.LeaveTypeId,
                    LeaveReason = t.LeaveReason,
                    LeaveDetail = t.LeaveDetail,
                    // Map other fields as needed
                })
                .FirstOrDefaultAsync();
        }

        public async Task<LeaveTransaction> UpdateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var leaveTransaction = await _context.LeaveTransactions.FindAsync(leaveTransactionDto.LeaveTransactionId);
                if (leaveTransaction == null)
                    return new();

                var oldValue = JsonSerializer.Serialize(leaveTransaction);
                var newValue = JsonSerializer.Serialize(leaveTransactionDto);

                var reason = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeaveTransaction))?.GetTableName(),
                    RecordId = leaveTransaction.LeaveTransactionId.ToString(),
                    AuditInfo = $"Updated Leave Transaction",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = leaveTransactionDto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Apply updates
                leaveTransaction.LeaveTypeId = leaveTransactionDto.LeaveTypeId;
                leaveTransaction.FromDate = leaveTransactionDto.FromDate;
                leaveTransaction.ToDate = leaveTransactionDto.ToDate;
                leaveTransaction.NumberOfDays = leaveTransactionDto.NumberOfDays;
                leaveTransaction.LeaveReason = leaveTransactionDto.LeaveReason;
                leaveTransaction.LeaveDetail = leaveTransactionDto.LeaveDetail;
                leaveTransaction.IsApproved = leaveTransactionDto.IsApproved;
                leaveTransaction.ApprovedBy = leaveTransactionDto.ApprovedBy;
                leaveTransaction.IsActive = leaveTransactionDto.IsActive;
                leaveTransaction.EditedBy = leaveTransactionDto.EditedBy;
                leaveTransaction.ReasonId = reason.AuditId;
                leaveTransaction.UpdatedAt = DateTime.UtcNow;

                _context.LeaveTransactions.Update(leaveTransaction);
                _context.AuditLogs.Add(reason);

                await _context.SaveChangesAsync();

                // Update Reason with the generated ReasonId
                leaveTransaction.ReasonId = reason.AuditId;
                _context.LeaveTransactions.Update(leaveTransaction);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return leaveTransaction;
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
