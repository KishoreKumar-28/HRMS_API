using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.WFHManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HRMS_Infrastructure.Repository.WFHManagement
{
    public class WfhTransactionRepository : IWfhTransactionRepository
    {
        private readonly HRMSDbContext _context;

        public WfhTransactionRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<WfhTransactionDto> CreateWfhTransactionAsync(WfhTransactionDto wfhTransactionDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var wfhTransaction = new WfhTransaction
                {
                    EmpId = wfhTransactionDto.EmpId,
                    FromDate = wfhTransactionDto.FromDate,
                    ToDate = wfhTransactionDto.ToDate,
                    NumberOfDays = wfhTransactionDto.NumberOfDays,
                    WfhReason = wfhTransactionDto.WfhReason,
                    Remarks = wfhTransactionDto.Remarks,
                    Status = wfhTransactionDto.Status,
                    StatusChangedBy = wfhTransactionDto.StatusChangedBy,
                    IsMedical = wfhTransactionDto.IsMedical,
                    WfhReasonDocument = wfhTransactionDto.WfhReasonDocument,
                    EmergencyContact = wfhTransactionDto.EmergencyContact,
                    IsActive = wfhTransactionDto.IsActive,
                    CreatedBy = wfhTransactionDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                    // Map IsRead from DTO to entity
                    IsRead = wfhTransactionDto.IsRead
                };

                _context.WfhTransactions.Add(wfhTransaction);
                await _context.SaveChangesAsync();

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(WfhTransaction))?.GetTableName(),
                    RecordId = wfhTransaction.WfhTransactionId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(wfhTransactionDto),
                    AuditInfo = $"Created WFH Transaction",
                    EditBy = wfhTransactionDto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                wfhTransaction.AuditId = auditLog.AuditId;
                _context.WfhTransactions.Update(wfhTransaction);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var createdEntity = await GetWfhTransactionByIdAsync(wfhTransaction.WfhTransactionId);

                return createdEntity;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<bool> DeleteWfhTransactionAsync(long wfhTransactionId, int deletedBy)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var wfhTransaction = await _context.WfhTransactions.FindAsync(wfhTransactionId);
                if (wfhTransaction == null)
                    return false;
                
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.IgnoreCycles };

                var oldValue = JsonSerializer.Serialize(wfhTransaction, options);

                // Soft delete
                wfhTransaction.IsActive = false;
                wfhTransaction.UpdatedAt = DateTime.UtcNow;
                wfhTransaction.EditedBy = deletedBy;

                var newValue = JsonSerializer.Serialize(wfhTransaction, options);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(WfhTransaction))?.GetTableName(),
                    RecordId = wfhTransaction.WfhTransactionId.ToString(),
                    OldValue = oldValue,
                    NewValue = newValue,
                    AuditInfo = $"Deleted WFH Transaction: {wfhTransaction.WfhTransactionId}",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                wfhTransaction.AuditId = auditLog.AuditId;
                _context.WfhTransactions.Update(wfhTransaction);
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

        public async Task<WfhTransactionDto> GetWfhTransactionByIdAsync(long id)
        {
            return await _context.WfhTransactions
                 .AsNoTracking()
                 .Include(t => t.Emp)
                 .Where(t => t.WfhTransactionId == id)
                 .Select(t => new WfhTransactionDto
                 {
                     WfhTransactionId = t.WfhTransactionId,
                     EmpId = t.EmpId,
                     EmployeeName = t.Emp.UserName,
                     EmployeeCode = t.Emp.EmployeeCode,
                     FromDate = t.FromDate,
                     ToDate = t.ToDate,
                     NumberOfDays = t.NumberOfDays,
                     WfhReason = t.WfhReason,
                     Remarks = t.Remarks,
                     Status = t.Status,
                     StatusName = LeaveStatusConstants.ToDisplayText(t.Status),
                     StatusChangedBy = t.StatusChangedBy,
                     IsMedical = t.IsMedical,
                     WfhReasonDocument = t.WfhReasonDocument,
                     EmergencyContact = t.EmergencyContact,
                     IsActive = t.IsActive,
                     CreatedBy = t.CreatedBy,
                     EditedBy = t.EditedBy,
                     CreatedAt = t.CreatedAt,
                     UpdatedAt = t.UpdatedAt,
                     AuditId = t.AuditId
                 })
                 .FirstOrDefaultAsync() ?? new();
        }

        public async Task<IQueryable<WfhTransactionDto>> QueryWfhTransactions()
        {
            return await Task.FromResult(
             _context.WfhTransactions
                     .AsNoTracking()
                     .Include(t => t.Emp)
                     .Select(t => new WfhTransactionDto
                     {
                         WfhTransactionId = t.WfhTransactionId,
                         EmpId = t.EmpId,
                         EmployeeName = t.Emp.UserName,
                         EmployeeCode = t.Emp.EmployeeCode,
                         FromDate = t.FromDate,
                         ToDate = t.ToDate,
                         NumberOfDays = t.NumberOfDays,
                         WfhReason = t.WfhReason,
                         Remarks = t.Remarks,
                         Status = t.Status,
                         StatusName = LeaveStatusConstants.ToDisplayText(t.Status),
                         StatusChangedBy = t.StatusChangedBy,
                         IsMedical = t.IsMedical,
                         WfhReasonDocument = t.WfhReasonDocument,
                         EmergencyContact = t.EmergencyContact,
                         IsActive = t.IsActive,
                         CreatedBy = t.CreatedBy,
                         EditedBy = t.EditedBy,
                         CreatedAt = t.CreatedAt,
                         UpdatedAt = t.UpdatedAt,
                         AuditId = t.AuditId,
                         // Map IsRead
                         IsRead = t.IsRead ?? false
                     })
            );
        }

        public async Task<WfhTransactionDto> UpdateWfhTransactionAsync(WfhTransactionDto wfhTransactionDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var wfhTransaction = await _context.WfhTransactions.FindAsync(wfhTransactionDto.WfhTransactionId);
                if (wfhTransaction == null)
                    return new();

                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve
                };
                var oldValue = JsonSerializer.Serialize(wfhTransaction, options);
                var newValue = JsonSerializer.Serialize(wfhTransactionDto, options);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(WfhTransaction))?.GetTableName(),
                    RecordId = wfhTransaction.WfhTransactionId.ToString(),
                    AuditInfo = $"Updated WFH Transaction",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = wfhTransactionDto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Apply updates
                wfhTransaction.WfhReason = wfhTransactionDto.WfhReason;
                wfhTransaction.FromDate = wfhTransactionDto.FromDate;
                wfhTransaction.ToDate = wfhTransactionDto.ToDate;
                wfhTransaction.NumberOfDays = wfhTransactionDto.NumberOfDays;
                wfhTransaction.WfhReason = wfhTransactionDto.WfhReason;
                wfhTransaction.Remarks = wfhTransactionDto.Remarks;
                wfhTransaction.Status = wfhTransactionDto.Status;
                wfhTransaction.StatusChangedBy = wfhTransactionDto.StatusChangedBy;
                wfhTransaction.IsMedical = wfhTransactionDto.IsMedical;
                wfhTransaction.WfhReasonDocument = wfhTransactionDto.WfhReasonDocument;
                wfhTransaction.EmergencyContact = wfhTransactionDto.EmergencyContact;

                wfhTransaction.IsRead = wfhTransactionDto.IsRead;
                wfhTransaction.IsActive = wfhTransactionDto.IsActive;
                wfhTransaction.EditedBy = wfhTransactionDto.EditedBy;
                wfhTransaction.UpdatedAt = DateTime.UtcNow;

                _context.WfhTransactions.Update(wfhTransaction);
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                wfhTransaction.AuditId = auditLog.AuditId;
                _context.WfhTransactions.Update(wfhTransaction);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var updatedEntity = await GetWfhTransactionByIdAsync(wfhTransaction.WfhTransactionId);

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
