using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    public class OffboardApprovalRepository : IOffboardApprovalRepository
    {
        private readonly HRMSDbContext _context;

        public OffboardApprovalRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<OffboardApprovalDto> CreateOffboardApprovalAsync(OffboardApprovalDto offboardApprovalDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var offboardApproval = new OffboardApproval
                {
                    ApprovalId = offboardApprovalDto.ApprovalId,
                    OffboardId = offboardApprovalDto.OffboardId,
                    ApproverId = (int)offboardApprovalDto.ApproverId,
                    ApproverRole = offboardApprovalDto.ApproverRole,
                    Decision = offboardApprovalDto.Decision,
                    Remarks = offboardApprovalDto.Remarks,
                    LastWorkingDay = offboardApprovalDto.LastWorkingDay,
                    WaiverOfNotice = offboardApprovalDto.WaiverOfNotice,
                    IsActive = offboardApprovalDto.IsActive,
                    CreatedBy = offboardApprovalDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                };

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(OffboardApproval))?.GetTableName(),
                    RecordId = offboardApproval.ApprovalId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(offboardApproval),
                    AuditInfo = $"Created Offboard Approval",
                    EditBy = offboardApproval.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.OffboardApprovals.Add(offboardApproval);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Now that OffboardApprovalId is generated, update RecordId
                auditLog.RecordId = offboardApproval.ApprovalId.ToString();
                offboardApproval.AuditId = auditLog.AuditId;

                _context.OffboardApprovals.Update(offboardApproval);
                _context.AuditLogs.Update(auditLog);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var createdDto = await GetByIdAsync(offboardApproval.ApprovalId);
                return createdDto;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<IEnumerable<OffboardApprovalDto>> GetAllAsync(long? offboardId, int? approvalId = null, int? approverId = null, string? decision = null)
        {
            var query = _context.OffboardApprovals.AsQueryable();

            if (offboardId.HasValue)
                query = query.Where(o => o.OffboardId == offboardId.Value);

            if (approvalId.HasValue)
                query = query.Where(o => o.ApprovalId == approvalId.Value);

            if (approverId.HasValue)
                query = query.Where(o => o.ApproverId == approverId.Value);

            if (!string.IsNullOrWhiteSpace(decision))
                query = query.Where(o => o.Decision == decision);

            return await query
                .OrderByDescending(o => o.CreatedAt)
                .Select(oa => new OffboardApprovalDto
                {
                    ApprovalId = oa.ApprovalId,
                    OffboardId = oa.OffboardId,
                    ApproverId = oa.ApproverId,
                    ApproverRole = oa.ApproverRole,
                    Decision = oa.Decision,
                    Remarks = oa.Remarks,
                    LastWorkingDay = oa.LastWorkingDay,
                    WaiverOfNotice = oa.WaiverOfNotice,
                    DecidedAt = oa.DecidedAt,
                    IsActive = oa.IsActive,
                    CreatedBy = oa.CreatedBy,
                    EditedBy = oa.EditedBy,
                    CreatedAt = oa.CreatedAt,
                    UpdatedAt = oa.UpdatedAt,
                    AuditId = oa.AuditId
                })
                .ToListAsync();
        }

        public async Task<OffboardApprovalDto> GetByIdAsync(long approvalId)
        {
            return await _context.OffboardApprovals
                                 .Where(oa => oa.ApprovalId == approvalId)
                                 .Select(oa => new OffboardApprovalDto
                                 {
                                     ApprovalId = oa.ApprovalId,
                                     OffboardId = oa.OffboardId,
                                     ApproverId = oa.ApproverId,
                                     ApproverRole = oa.ApproverRole,
                                     Decision = oa.Decision,
                                     Remarks = oa.Remarks,
                                     LastWorkingDay = oa.LastWorkingDay,
                                     WaiverOfNotice = oa.WaiverOfNotice,
                                     DecidedAt = oa.DecidedAt,
                                     IsActive = oa.IsActive,
                                     CreatedBy = oa.CreatedBy,
                                     EditedBy = oa.EditedBy,
                                     CreatedAt = oa.CreatedAt,
                                     UpdatedAt = oa.UpdatedAt,
                                     AuditId = oa.AuditId
                                 })
                                 .FirstOrDefaultAsync() ?? new();
        }

        public async Task<OffboardApprovalDto> UpdateEmployeeApprovalAsync(OffboardApprovalDto offboardApprovalDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var offboardApproval = await _context.OffboardApprovals.FindAsync(offboardApprovalDto.OffboardId);
                if (offboardApproval == null)
                    return new();

                var oldValue = JsonSerializer.Serialize(offboardApproval);
                var newValue = JsonSerializer.Serialize(offboardApprovalDto);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(OffboardApproval))?.GetTableName(),
                    RecordId = offboardApproval.ApprovalId.ToString(),
                    AuditInfo = $"Updated Offboard Approval",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = offboardApprovalDto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                offboardApproval.OffboardId = offboardApprovalDto.OffboardId;
                offboardApproval.ApproverId = (int)offboardApprovalDto.ApproverId;
                offboardApproval.ApproverRole = offboardApprovalDto.ApproverRole;
                offboardApproval.Decision = offboardApprovalDto.Decision;
                offboardApproval.Remarks = offboardApprovalDto.Remarks;
                offboardApproval.LastWorkingDay = offboardApprovalDto.LastWorkingDay;
                offboardApproval.WaiverOfNotice = offboardApprovalDto.WaiverOfNotice;
                offboardApproval.DecidedAt = offboardApprovalDto.DecidedAt;
                offboardApproval.IsActive = offboardApprovalDto.IsActive;
                offboardApproval.UpdatedAt = DateTime.UtcNow;
                offboardApproval.AuditId = auditLog.AuditId;
                offboardApproval.EditedBy = offboardApprovalDto.EditedBy;
                offboardApproval.UpdatedAt = DateTime.UtcNow;

                _context.OffboardApprovals.Update(offboardApproval);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Update Reason with the generated AuditId
                offboardApproval.AuditId = auditLog.AuditId;
                _context.OffboardApprovals.Update(offboardApproval);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var updatedDto = await GetByIdAsync(offboardApproval.ApprovalId);

                return updatedDto;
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
