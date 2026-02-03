using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    /// <inheritdoc />
    public sealed class OffboardApprovalRepository : EmployeeOffboardingRepositoryBase, IOffboardApprovalRepository
    {
        private readonly HRMSDbContext _context;

        public OffboardApprovalRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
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
                    ApproverId = offboardApprovalDto.ApproverId,
                    ApprovalType = offboardApprovalDto.ApprovalType,
                    ApproverRole = offboardApprovalDto.ApproverRole,
                    Decision = offboardApprovalDto.Decision,
                    Feedback = offboardApprovalDto.Feedback,
                    IsActive = offboardApprovalDto.IsActive,
                    CreatedBy = offboardApprovalDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                };

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(OffboardApproval))?.GetTableName(),
                    RecordId = offboardApproval.ApprovalId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(offboardApproval, AuditSerializerOptions),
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

        public async Task<IEnumerable<OffboardApprovalDto>> GetAllAsync(long? offboardId, int? approvalId = null, int? approverId = null, string? decision = null, string? approvalType = null)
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

            if (!string.IsNullOrWhiteSpace(approvalType))
                query = query.Where(o => o.ApprovalType == approvalType);

            return await query
                .OrderByDescending(o => o.CreatedAt)
                .Select(oa => new OffboardApprovalDto
                {
                    ApprovalId = oa.ApprovalId,
                    OffboardId = oa.OffboardId,
                    ApproverId = oa.ApproverId,
                    ApproverName = oa.ApproverId.HasValue
                        ? _context.Users.Where(u => u.UserId == oa.ApproverId.Value).Select(u => u.UserName).FirstOrDefault()
                        : null,
                    ApprovalType = oa.ApprovalType,
                    ApproverRole = oa.ApproverRole,
                    Decision = oa.Decision,
                    Feedback = oa.Feedback,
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
                                     ApproverName = oa.ApproverId.HasValue
                                         ? _context.Users.Where(u => u.UserId == oa.ApproverId.Value).Select(u => u.UserName).FirstOrDefault()
                                         : null,
                                     ApprovalType = oa.ApprovalType,
                                     ApproverRole = oa.ApproverRole,
                                     Decision = oa.Decision,
                                     Feedback = oa.Feedback,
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
                var offboardApproval = await _context.OffboardApprovals.FindAsync(offboardApprovalDto.ApprovalId);
                if (offboardApproval == null)
                    return new();

                var oldValue = JsonSerializer.Serialize(offboardApproval, AuditSerializerOptions);
                var newValue = JsonSerializer.Serialize(offboardApprovalDto, AuditSerializerOptions);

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
                offboardApproval.ApproverId = offboardApprovalDto.ApproverId;
                offboardApproval.ApprovalType = offboardApprovalDto.ApprovalType;
                offboardApproval.ApproverRole = offboardApprovalDto.ApproverRole;
                offboardApproval.Decision = offboardApprovalDto.Decision;
                offboardApproval.Feedback = offboardApprovalDto.Feedback;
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
            catch (Exception ex) {
                await transaction.RollbackAsync();
                // TODO: log error
                AppLogger.Error($"[UpdateEmployeeApprovalAsync] Error occurred while updating employee approval - OffboardId: {offboardApprovalDto.OffboardId} Error: {ex.Message}");

                throw;
            }
        }

        public async Task<bool> CreateApprovalWorkflowWithOffboardUpdateAsync(long offboardId, int reportingManagerId, int? hrId, int createdBy, EmployeeOffboardDto offboardingDto, string approvalType)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Create Manager approval
                var offboardApprovalL1 = new OffboardApproval
                {
                    OffboardId = offboardId,
                    ApproverId = reportingManagerId,
                    ApprovalType = approvalType,
                    ApproverRole = "Manager",
                    Decision = "Pending",
                    IsActive = true,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow
                };

                // Create HR approval only if hrId is provided
                OffboardApproval? offboardApprovalL2 = null;
                AuditLog? auditLog2 = null;
                if (hrId.HasValue && hrId.Value > 0)
                {
                    offboardApprovalL2 = new OffboardApproval
                    {
                        OffboardId = offboardId,
                        ApproverId = hrId.Value,
                        ApprovalType = approvalType,
                        ApproverRole = "HR",
                        Decision = "Pending",
                        IsActive = true,
                        CreatedBy = createdBy,
                        CreatedAt = DateTime.UtcNow
                    };
                }

                // Create audit logs
                var auditLog1 = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(OffboardApproval))?.GetTableName(),
                    RecordId = offboardApprovalL1.ApprovalId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(offboardApprovalL1, AuditSerializerOptions),
                    AuditInfo = $"Created Manager {approvalType} Approval",
                    EditBy = createdBy,
                    EditedAt = DateTime.UtcNow
                };

                if (offboardApprovalL2 != null)
                {
                    auditLog2 = new AuditLog
                    {
                        TableName = _context.Model.FindEntityType(typeof(OffboardApproval))?.GetTableName(),
                        RecordId = offboardApprovalL2.ApprovalId.ToString(),
                        OldValue = null,
                        NewValue = JsonSerializer.Serialize(offboardApprovalL2, AuditSerializerOptions),
                        AuditInfo = $"Created HR {approvalType} Approval",
                        EditBy = createdBy,
                        EditedAt = DateTime.UtcNow
                    };
                }

                _context.OffboardApprovals.Add(offboardApprovalL1);
                _context.AuditLogs.Add(auditLog1);
                if (offboardApprovalL2 != null && auditLog2 != null)
                {
                    _context.OffboardApprovals.Add(offboardApprovalL2);
                    _context.AuditLogs.Add(auditLog2);
                }

                await _context.SaveChangesAsync();

                // Update with generated IDs
                auditLog1.RecordId = offboardApprovalL1.ApprovalId.ToString();
                offboardApprovalL1.AuditId = auditLog1.AuditId;

                _context.OffboardApprovals.Update(offboardApprovalL1);
                _context.AuditLogs.Update(auditLog1);

                if (offboardApprovalL2 != null && auditLog2 != null)
                {
                    auditLog2.RecordId = offboardApprovalL2.ApprovalId.ToString();
                    offboardApprovalL2.AuditId = auditLog2.AuditId;
                    _context.OffboardApprovals.Update(offboardApprovalL2);
                    _context.AuditLogs.Update(auditLog2);
                }

                // Update offboarding status
                var offboarding = await _context.EmployeeOffboards.FindAsync(offboardId);
                if (offboarding != null)
                {
                    var offboardOldValue = JsonSerializer.Serialize(offboarding, AuditSerializerOptions);
                    offboarding.OffboardingStatus = offboardingDto.OffboardingStatus;
                    offboarding.EditedBy = createdBy;
                    offboarding.UpdatedAt = DateTime.UtcNow;

                    var offboardAuditLog = new AuditLog
                    {
                        TableName = _context.Model.FindEntityType(typeof(EmployeeOffboard))?.GetTableName(),
                        RecordId = offboarding.OffboardId.ToString(),
                        OldValue = offboardOldValue,
                        NewValue = JsonSerializer.Serialize(offboarding, AuditSerializerOptions),
                        AuditInfo = "Updated Offboarding Status to Under Approval",
                        EditBy = createdBy,
                        EditedAt = DateTime.UtcNow
                    };

                    _context.EmployeeOffboards.Update(offboarding);
                    _context.AuditLogs.Add(offboardAuditLog);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> SubmitApprovalWithOffboardUpdateAsync(OffboardApprovalDto approvalDto, EmployeeOffboardDto? offboardingDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Update approval
                var approval = await _context.OffboardApprovals.FindAsync(approvalDto.ApprovalId);
                if (approval == null)
                    return false;

                var approvalOldValue = JsonSerializer.Serialize(approval, AuditSerializerOptions);

                approval.Decision = approvalDto.Decision;
                approval.Feedback = approvalDto.Feedback;
                approval.DecidedAt = approvalDto.DecidedAt;
                approval.EditedBy = approvalDto.EditedBy;
                approval.UpdatedAt = DateTime.UtcNow;

                var approvalAuditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(OffboardApproval))?.GetTableName(),
                    RecordId = approval.ApprovalId.ToString(),
                    OldValue = approvalOldValue,
                    NewValue = JsonSerializer.Serialize(approval, AuditSerializerOptions),
                    AuditInfo = "Updated Approval Decision",
                    EditBy = approvalDto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.OffboardApprovals.Update(approval);
                _context.AuditLogs.Add(approvalAuditLog);

                // Update offboarding if needed
                if (offboardingDto != null)
                {
                    var offboarding = await _context.EmployeeOffboards.FindAsync(offboardingDto.OffboardId);
                    if (offboarding != null)
                    {
                        var offboardOldValue = JsonSerializer.Serialize(offboarding, AuditSerializerOptions);

                        offboarding.EmploymentEndDate = offboardingDto.EmploymentEndDate;
                        offboarding.EmploymentEndDateChangedBy = offboardingDto.EmploymentEndDateChangedBy;
                        offboarding.IsNoticeWaived = offboardingDto.IsNoticeWaived;
                        offboarding.IsNoticeWaivedChangedBy = offboardingDto.IsNoticeWaivedChangedBy;
                        offboarding.OffboardingStatus = offboardingDto.OffboardingStatus;
                        offboarding.EditedBy = offboardingDto.EditedBy;
                        offboarding.UpdatedAt = DateTime.UtcNow;

                        var offboardAuditLog = new AuditLog
                        {
                            TableName = _context.Model.FindEntityType(typeof(EmployeeOffboard))?.GetTableName(),
                            RecordId = offboarding.OffboardId.ToString(),
                            OldValue = offboardOldValue,
                            NewValue = JsonSerializer.Serialize(offboarding, AuditSerializerOptions),
                            AuditInfo = "Updated Offboarding from Approval",
                            EditBy = offboardingDto.EditedBy,
                            EditedAt = DateTime.UtcNow
                        };

                        _context.EmployeeOffboards.Update(offboarding);
                        _context.AuditLogs.Add(offboardAuditLog);
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
