using HRMS_Domain.Constants;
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
    public class LeaveTransactionRepository : ILeaveTransactionRepository
    {
        private readonly HRMSDbContext _context;

        public LeaveTransactionRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<LeaveTransactionDto> CreateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var leaveTransaction = new LeaveTransaction
                {
                    EmpId = leaveTransactionDto.EmpId,
                    LeaveTypeId = leaveTransactionDto.LeaveTypeId,
                    FromDate = leaveTransactionDto.FromDate,
                    FromLeaveDayPart = leaveTransactionDto.FromLeaveDayPart,
                    ToDate = leaveTransactionDto.ToDate,
                    ToLeaveDayPart = leaveTransactionDto.ToLeaveDayPart,
                    NumberOfDays = leaveTransactionDto.NumberOfDays,
                    LeaveReason = leaveTransactionDto.LeaveReason,
                    Remarks = leaveTransactionDto.Remarks,
                    LeaveStatus = leaveTransactionDto.LeaveStatus,
                    StatusChangedBy = leaveTransactionDto.StatusChangedBy,
                    IsMedicalLeave = leaveTransactionDto.IsMedicalLeave,
                    LeaveDocument = leaveTransactionDto.LeaveDocument,
                    EmergencyContact = leaveTransactionDto.EmergencyContact,
                    EmployeeContactNumber = leaveTransactionDto.EmployeeContactNumber,
                    IsRead = leaveTransactionDto.IsRead,
                    IsActive = leaveTransactionDto.IsActive,
                    CreatedBy = leaveTransactionDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow
                };

                _context.LeaveTransactions.Add(leaveTransaction);
                await _context.SaveChangesAsync();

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

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                leaveTransaction.AuditId = auditLog.AuditId;
                _context.LeaveTransactions.Update(leaveTransaction);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var createdEntity = await GetLeaveTransactionByIdAsync(leaveTransaction.LeaveTransactionId);

                return createdEntity;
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

                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve
                };
                var oldValue = JsonSerializer.Serialize(leaveTransaction, options);
                // Soft delete
                leaveTransaction.IsActive = false;
                leaveTransaction.UpdatedAt = DateTime.UtcNow;
                leaveTransaction.EditedBy = deletedBy;

                var newValue = JsonSerializer.Serialize(leaveTransaction, options);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeaveTransaction))?.GetTableName(),
                    RecordId = leaveTransaction.LeaveTransactionId.ToString(),
                    OldValue = oldValue,
                    NewValue = newValue,
                    AuditInfo = $"Deleted Leave Transaction: {leaveTransaction.LeaveTransactionId}",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                leaveTransaction.AuditId = auditLog.AuditId;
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

        public Task<IQueryable<LeaveTransactionDto>> QueryLeaveTransactions()
        {
            return Task.FromResult(
                _context.LeaveTransactions
                    .AsNoTracking()
                    .Include(t => t.Emp)
                    .Include(t => t.LeaveType)
                    .Select(t => new LeaveTransactionDto
                    {
                        LeaveTransactionId = t.LeaveTransactionId,
                        EmpId = t.EmpId,
                        EmployeeName = t.Emp.UserName,
                        EmpCode = t.Emp.EmployeeCode,
                        LeaveTypeId = t.LeaveTypeId,
                        LeaveTypeName = t.LeaveType.LeaveTypeName,
                        FromDate = t.FromDate,
                        FromLeaveDayPart = t.FromLeaveDayPart,
                        FromLeaveDayPartName = LeaveDayPartConstants.ToDisplayText(t.FromLeaveDayPart),
                        ToDate = t.ToDate,
                        ToLeaveDayPart = t.ToLeaveDayPart,
                        ToLeaveDayPartName = LeaveDayPartConstants.ToDisplayText(t.ToLeaveDayPart),
                        NumberOfDays = t.NumberOfDays,
                        LeaveReason = t.LeaveReason,
                        Remarks = t.Remarks,
                        LeaveStatus = t.LeaveStatus,
                        LeaveStatusName = LeaveStatusConstants.ToDisplayText(t.LeaveStatus),
                        StatusChangedBy = t.StatusChangedBy,
                        IsMedicalLeave = t.IsMedicalLeave,
                        LeaveDocument = t.LeaveDocument,
                        EmergencyContact = t.EmergencyContact,
                        EmployeeContactNumber = t.EmployeeContactNumber,
                        IsActive = t.IsActive,
                        CreatedBy = t.CreatedBy,
                        EditedBy = t.EditedBy,
                        CreatedAt = t.CreatedAt,
                        UpdatedAt = t.UpdatedAt,
                        AuditId = t.AuditId
                    })
            );
        }

        public async Task<LeaveTransactionDto> GetLeaveTransactionByIdAsync(long id)
        {
            return await _context.LeaveTransactions
                .AsNoTracking()
                .Include(t => t.Emp)
                .Include(t => t.LeaveType)
                .Where(t => t.LeaveTransactionId == id)
                .Select(t => new LeaveTransactionDto
                {
                    LeaveTransactionId = t.LeaveTransactionId,
                    EmpId = t.EmpId,
                    EmployeeName = t.Emp.UserName,
                    EmpCode = t.Emp.EmployeeCode,
                    LeaveTypeId = t.LeaveTypeId,
                    LeaveTypeName = t.LeaveType.LeaveTypeName,
                    FromDate = t.FromDate,
                    FromLeaveDayPart = t.FromLeaveDayPart,
                    FromLeaveDayPartName = LeaveDayPartConstants.ToDisplayText(t.FromLeaveDayPart),
                    ToDate = t.ToDate,
                    ToLeaveDayPart = t.ToLeaveDayPart,
                    ToLeaveDayPartName = LeaveDayPartConstants.ToDisplayText(t.ToLeaveDayPart),
                    NumberOfDays = t.NumberOfDays,
                    LeaveReason = t.LeaveReason,
                    Remarks = t.Remarks,
                    LeaveStatus = t.LeaveStatus,
                    LeaveStatusName = LeaveStatusConstants.ToDisplayText(t.LeaveStatus),
                    StatusChangedBy = t.StatusChangedBy,
                    IsMedicalLeave = t.IsMedicalLeave,
                    LeaveDocument = t.LeaveDocument,
                    EmergencyContact = t.EmergencyContact,
                    EmployeeContactNumber = t.EmployeeContactNumber,
                    IsActive = t.IsActive,
                    CreatedBy = t.CreatedBy,
                    EditedBy = t.EditedBy,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    AuditId = t.AuditId
                })
                .FirstOrDefaultAsync() ?? new();
        }

        public async Task<LeaveTransactionDto> UpdateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var leaveTransaction = await _context.LeaveTransactions.FindAsync(leaveTransactionDto.LeaveTransactionId);
                if (leaveTransaction == null)
                    return new();

                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve
                };
                var oldValue = JsonSerializer.Serialize(leaveTransaction, options);
                var newValue = JsonSerializer.Serialize(leaveTransactionDto, options);

                var auditLog = new AuditLog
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
                leaveTransaction.FromLeaveDayPart = leaveTransactionDto.FromLeaveDayPart;
                leaveTransaction.ToDate = leaveTransactionDto.ToDate;
                leaveTransaction.ToLeaveDayPart = leaveTransactionDto.ToLeaveDayPart;
                leaveTransaction.NumberOfDays = leaveTransactionDto.NumberOfDays;
                leaveTransaction.LeaveReason = leaveTransactionDto.LeaveReason;
                leaveTransaction.Remarks = leaveTransactionDto.Remarks;
                leaveTransaction.LeaveStatus = leaveTransactionDto.LeaveStatus;
                leaveTransaction.StatusChangedBy = leaveTransactionDto.StatusChangedBy;
                leaveTransaction.IsMedicalLeave = leaveTransactionDto.IsMedicalLeave;
                leaveTransaction.LeaveDocument = leaveTransactionDto.LeaveDocument;
                leaveTransaction.EmergencyContact = leaveTransactionDto.EmergencyContact;
                leaveTransaction.EmployeeContactNumber = leaveTransactionDto.EmployeeContactNumber;
                leaveTransaction.IsRead = leaveTransactionDto.IsRead;
                leaveTransaction.IsActive = leaveTransactionDto.IsActive;
                leaveTransaction.EditedBy = leaveTransactionDto.EditedBy;
                leaveTransaction.UpdatedAt = DateTime.UtcNow;

                _context.LeaveTransactions.Update(leaveTransaction);
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                leaveTransaction.AuditId = auditLog.AuditId;
                _context.LeaveTransactions.Update(leaveTransaction);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var updatedEntity = await GetLeaveTransactionByIdAsync(leaveTransaction.LeaveTransactionId);

                return updatedEntity;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<IEnumerable<LeaveTransactionDto>> GetLeaveTransactionsByEmployeeIdAsync(long empId)
        {
            return await _context.LeaveTransactions
                .AsNoTracking()
                .Include(t => t.Emp)
                .Include(t => t.LeaveType)
                .Where(t => t.EmpId == empId)
                .Select(t => new LeaveTransactionDto
                {
                    LeaveTransactionId = t.LeaveTransactionId,
                    EmpId = t.EmpId,
                    EmployeeName = t.Emp.UserName,
                    EmpCode = t.Emp.EmployeeCode,
                    LeaveTypeId = t.LeaveTypeId,
                    LeaveTypeName = t.LeaveType.LeaveTypeName,
                    FromDate = t.FromDate,
                    FromLeaveDayPart = t.FromLeaveDayPart,
                    FromLeaveDayPartName = LeaveDayPartConstants.ToDisplayText(t.FromLeaveDayPart),
                    ToDate = t.ToDate,
                    ToLeaveDayPart = t.ToLeaveDayPart,
                    ToLeaveDayPartName = LeaveDayPartConstants.ToDisplayText(t.ToLeaveDayPart),
                    NumberOfDays = t.NumberOfDays,
                    LeaveReason = t.LeaveReason,
                    Remarks = t.Remarks,
                    LeaveStatus = t.LeaveStatus,
                    LeaveStatusName = LeaveStatusConstants.ToDisplayText(t.LeaveStatus),
                    StatusChangedBy = t.StatusChangedBy,
                    IsMedicalLeave = t.IsMedicalLeave,
                    LeaveDocument = t.LeaveDocument,
                    EmergencyContact = t.EmergencyContact,
                    EmployeeContactNumber = t.EmployeeContactNumber,
                    IsActive = t.IsActive,
                    CreatedBy = t.CreatedBy,
                    EditedBy = t.EditedBy,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    AuditId = t.AuditId
                })
                .ToListAsync();
        }
    }
}
