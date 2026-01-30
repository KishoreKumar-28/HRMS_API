using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    /// <inheritdoc />
    public sealed class OffboardRepository : EmployeeOffboardingRepositoryBase, IOffboardRepository
    {
        private readonly HRMSDbContext _context;

        public OffboardRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<EmployeeOffboardDto> GetByIdAsync(long offboardId)
        {
            return await _context.EmployeeOffboards
                                 .Include(eo => eo.Emp)
                                 //     .Include(ex => ex.Exist)
                                 //     .Include(er => er.ExitReasons)
                                 .Where(eo => eo.OffboardId == offboardId)
                                 .Select(eo => new EmployeeOffboardDto
                                 {
                                     OffboardId = eo.OffboardId,
                                     EmpId = eo.EmpId,
                                     CompanyId = eo.CompanyId,
                                     ResignationDate = eo.ResignationDate,
                                     ExitTypeId = eo.ExitTypeId,
                                     ExitReasonId = eo.ExitReasonId,
                                     EmployeeRemarks = eo.EmployeeRemarks,
                                     PersonalEmail = eo.PersonalEmail,
                                     PersonalNumber = eo.PersonalNumber,
                                     RequestedEndDate = eo.RequestedEndDate,
                                     NoticeDays = eo.NoticeDays,
                                     EmploymentEndDate = eo.EmploymentEndDate,
                                     EmploymentEndDateChangedBy = eo.EmploymentEndDateChangedBy,
                                     IsNoticeWaived = eo.IsNoticeWaived,
                                     IsNoticeWaivedChangedBy = eo.IsNoticeWaivedChangedBy,
                                     OffboardingStatus = eo.OffboardingStatus,
                                     RelievingLetterUrl = eo.RelievingLetterUrl,
                                     RelievingLetterSentAt = eo.RelievingLetterSentAt,
                                     RelievingLetterSentBy = eo.RelievingLetterSentBy,
                                     IsActive = eo.IsActive,
                                     CreatedBy = eo.CreatedBy,
                                     EditedBy = eo.EditedBy,
                                     CreatedAt = eo.CreatedAt,
                                     UpdatedAt = eo.UpdatedAt,
                                     AuditId = eo.AuditId,
                                     // Navigation Properties
                                     EmpName = eo.Emp != null ? eo.Emp.UserName : null,
                                     ExitTypeName = _context.OffboardExitTypes
                                         .Where(et => et.ExitTypeId == eo.ExitTypeId)
                                         .Select(et => et.ExitTypeName)
                                         .FirstOrDefault(),
                                     ExitReasonName = _context.OffboardExitReasons
                                         .Where(er => er.ExitReasonId == eo.ExitReasonId)
                                         .Select(er => er.ExitReasonName)
                                         .FirstOrDefault(),
                                     CompanyName = _context.Companies
                                         .Where(c => c.CompanyId == eo.CompanyId)
                                         .Select(c => c.Name)
                                         .FirstOrDefault()
                                 })
                                 .FirstOrDefaultAsync() ?? new();
        }

        public async Task<IEnumerable<EmployeeOffboardDto>> GetAllAsync(int? empId, string? state)
        {
            var query = _context.EmployeeOffboards
                .Include(eo => eo.Emp)
                .AsQueryable();

            if (empId.HasValue)
                query = query.Where(o => o.EmpId == empId.Value);

            if (!string.IsNullOrWhiteSpace(state))
                query = query.Where(o => o.OffboardingStatus == state);

            return await query
                .OrderByDescending(o => o.CreatedAt)
                .Select(eo => new EmployeeOffboardDto
                {
                    OffboardId = eo.OffboardId,
                    EmpId = eo.EmpId,
                    CompanyId = eo.CompanyId,
                    ResignationDate = eo.ResignationDate,
                    ExitTypeId = eo.ExitTypeId,
                    ExitReasonId = eo.ExitReasonId,
                    EmployeeRemarks = eo.EmployeeRemarks,
                    PersonalEmail = eo.PersonalEmail,
                    PersonalNumber = eo.PersonalNumber,
                    RequestedEndDate = eo.RequestedEndDate,
                    NoticeDays = eo.NoticeDays,
                    EmploymentEndDate = eo.EmploymentEndDate,
                    EmploymentEndDateChangedBy = eo.EmploymentEndDateChangedBy,
                    IsNoticeWaived = eo.IsNoticeWaived,
                    IsNoticeWaivedChangedBy = eo.IsNoticeWaivedChangedBy,
                    OffboardingStatus = eo.OffboardingStatus,
                    RelievingLetterUrl = eo.RelievingLetterUrl,
                    RelievingLetterSentAt = eo.RelievingLetterSentAt,
                    RelievingLetterSentBy = eo.RelievingLetterSentBy,
                    IsActive = eo.IsActive,
                    CreatedBy = eo.CreatedBy,
                    EditedBy = eo.EditedBy,
                    CreatedAt = eo.CreatedAt,
                    UpdatedAt = eo.UpdatedAt,
                    AuditId = eo.AuditId,
                    // Navigation Properties
                    EmpName = eo.Emp != null ? eo.Emp.UserName : null,
                    ExitTypeName = _context.OffboardExitTypes
                        .Where(et => et.ExitTypeId == eo.ExitTypeId)
                        .Select(et => et.ExitTypeName)
                        .FirstOrDefault(),
                    ExitReasonName = _context.OffboardExitReasons
                        .Where(er => er.ExitReasonId == eo.ExitReasonId)
                        .Select(er => er.ExitReasonName)
                        .FirstOrDefault(),
                    CompanyName = _context.Companies
                        .Where(c => c.CompanyId == eo.CompanyId)
                        .Select(c => c.Name)
                        .FirstOrDefault()
                })
                .ToListAsync();
        }

        public async Task<EmployeeOffboardDto> CreateEmployeeOffboardAsync(EmployeeOffboardDto employeeOffboardDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var employeeOffboard = new EmployeeOffboard
                {
                    EmpId = employeeOffboardDto.EmpId,
                    CompanyId = employeeOffboardDto.CompanyId,
                    ResignationDate = employeeOffboardDto.ResignationDate,
                    ExitTypeId = employeeOffboardDto.ExitTypeId,
                    ExitReasonId = employeeOffboardDto.ExitReasonId,
                    EmployeeRemarks = employeeOffboardDto.EmployeeRemarks,
                    PersonalEmail = employeeOffboardDto.PersonalEmail,
                    PersonalNumber = employeeOffboardDto.PersonalNumber,
                    RequestedEndDate = employeeOffboardDto.RequestedEndDate,
                    NoticeDays = employeeOffboardDto.NoticeDays,
                    EmploymentEndDate = employeeOffboardDto.EmploymentEndDate,
                    EmploymentEndDateChangedBy = employeeOffboardDto.EmploymentEndDateChangedBy,
                    IsNoticeWaived = employeeOffboardDto.IsNoticeWaived,
                    IsNoticeWaivedChangedBy = employeeOffboardDto.IsNoticeWaivedChangedBy,
                    OffboardingStatus = employeeOffboardDto.OffboardingStatus,
                    RelievingLetterUrl = employeeOffboardDto.RelievingLetterUrl,
                    RelievingLetterSentAt = employeeOffboardDto.RelievingLetterSentAt,
                    RelievingLetterSentBy = employeeOffboardDto.RelievingLetterSentBy,
                    IsActive = employeeOffboardDto.IsActive,
                    CreatedBy = employeeOffboardDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                };

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeOffboard))?.GetTableName(),
                    RecordId = employeeOffboard.OffboardId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(employeeOffboard, AuditSerializerOptions),
                    AuditInfo = $"Created Employee Offboard",
                    EditBy = employeeOffboard.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.EmployeeOffboards.Add(employeeOffboard);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Now that EmployeeOffboardId is generated, update RecordId
                auditLog.RecordId = employeeOffboard.OffboardId.ToString();
                employeeOffboard.AuditId = auditLog.AuditId;

                _context.EmployeeOffboards.Update(employeeOffboard);
                _context.AuditLogs.Update(auditLog);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var createdDto = await GetByIdAsync(employeeOffboard.OffboardId);

                return createdDto;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<EmployeeOffboardDto> UpdateEmployeeOffboardAsync(EmployeeOffboardDto employeeOffboardDto)
        {

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var employeeOffboard = await _context.EmployeeOffboards.FindAsync(employeeOffboardDto.OffboardId);
                if (employeeOffboard == null)
                    return new();

                var oldValue = JsonSerializer.Serialize(employeeOffboard, AuditSerializerOptions);
                var newValue = JsonSerializer.Serialize(employeeOffboardDto, AuditSerializerOptions);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeOffboard))?.GetTableName(),
                    RecordId = employeeOffboard.OffboardId.ToString(),
                    AuditInfo = $"Updated Employee Offboard",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = employeeOffboardDto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                employeeOffboard.ResignationDate = employeeOffboardDto.ResignationDate;
                employeeOffboard.ExitTypeId = employeeOffboardDto.ExitTypeId;
                employeeOffboard.ExitReasonId = employeeOffboardDto.ExitReasonId;
                employeeOffboard.PersonalEmail = employeeOffboardDto.PersonalEmail;
                employeeOffboard.PersonalNumber = employeeOffboardDto.PersonalNumber;
                employeeOffboard.NoticeDays = employeeOffboardDto.NoticeDays;
                employeeOffboard.EmploymentEndDate = employeeOffboardDto.EmploymentEndDate;
                employeeOffboard.EmploymentEndDateChangedBy = employeeOffboardDto.EmploymentEndDateChangedBy;
                employeeOffboard.IsNoticeWaived = employeeOffboardDto.IsNoticeWaived;
                employeeOffboard.IsNoticeWaivedChangedBy = employeeOffboardDto.IsNoticeWaivedChangedBy;
                employeeOffboard.OffboardingStatus = employeeOffboardDto.OffboardingStatus;
                employeeOffboard.RelievingLetterUrl = employeeOffboardDto.RelievingLetterUrl;
                employeeOffboard.RelievingLetterSentAt = employeeOffboardDto.RelievingLetterSentAt;
                employeeOffboard.RelievingLetterSentBy = employeeOffboardDto.RelievingLetterSentBy;
                employeeOffboard.IsActive = employeeOffboardDto.IsActive;
                employeeOffboard.UpdatedAt = DateTime.UtcNow;
                employeeOffboard.AuditId = auditLog.AuditId;
                employeeOffboard.EditedBy = employeeOffboardDto.EditedBy;
                employeeOffboard.UpdatedAt = DateTime.UtcNow;

                _context.EmployeeOffboards.Update(employeeOffboard);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Update Reason with the generated AuditId
                employeeOffboard.AuditId = auditLog.AuditId;
                _context.EmployeeOffboards.Update(employeeOffboard);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var updatedDto = await GetByIdAsync(employeeOffboard.OffboardId);

                return updatedDto;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<int?> GetEmployeeReportingManagerIdAsync(int empId)
        {
            var employee = await _context.Users
                .Where(u => u.UserId == empId)
                .Select(u => u.ReportingTo)
                .FirstOrDefaultAsync();

            return employee;
        }

        public async Task<int?> GetEmployeeHrIdAsync(int empId)
        {
            var employee = await _context.Users
                .Where(u => u.UserId == empId)
                .Select(u => new { u.CompanyId, u.BranchId })
                .FirstOrDefaultAsync();

            if (employee == null)
                return null;

            var hrAllocation = await _context.Hrallocations
                .Where(h => h.CompanyId == employee.CompanyId
                    && (h.BranchId == employee.BranchId || h.BranchId == null)
                    && h.IsActive)
                .OrderByDescending(h => h.BranchId)
                .Select(h => h.AllocatedTo)
                .FirstOrDefaultAsync();

            return hrAllocation != 0 ? hrAllocation : null;
        }

        public async Task<EmployeeOffboardDto> CreateOffboardWithApprovalsAtomicallyAsync(
            EmployeeOffboardDto employeeOffboardDto,
            int reportingManagerId,
            int hrId,
            int createdBy,
            string approvalType = HRMS_Domain.Constants.OffboardConstants.ApprovalTypeOffboard)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Step 1: Create the offboard record with StateInitiated
                var employeeOffboard = new EmployeeOffboard
                {
                    EmpId = employeeOffboardDto.EmpId,
                    CompanyId = employeeOffboardDto.CompanyId,
                    ResignationDate = employeeOffboardDto.ResignationDate,
                    ExitTypeId = employeeOffboardDto.ExitTypeId,
                    ExitReasonId = employeeOffboardDto.ExitReasonId,
                    EmployeeRemarks = employeeOffboardDto.EmployeeRemarks,
                    PersonalEmail = employeeOffboardDto.PersonalEmail,
                    PersonalNumber = employeeOffboardDto.PersonalNumber,
                    RequestedEndDate = employeeOffboardDto.RequestedEndDate,
                    NoticeDays = employeeOffboardDto.NoticeDays,
                    EmploymentEndDate = employeeOffboardDto.EmploymentEndDate,
                    EmploymentEndDateChangedBy = employeeOffboardDto.EmploymentEndDateChangedBy,
                    IsNoticeWaived = employeeOffboardDto.IsNoticeWaived,
                    IsNoticeWaivedChangedBy = employeeOffboardDto.IsNoticeWaivedChangedBy,
                    OffboardingStatus = HRMS_Domain.Constants.OffboardConstants.StateInitiated,
                    RelievingLetterUrl = employeeOffboardDto.RelievingLetterUrl,
                    RelievingLetterSentAt = employeeOffboardDto.RelievingLetterSentAt,
                    RelievingLetterSentBy = employeeOffboardDto.RelievingLetterSentBy,
                    IsActive = employeeOffboardDto.IsActive,
                    CreatedBy = employeeOffboardDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                };

                var offboardAuditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeOffboard))?.GetTableName(),
                    RecordId = employeeOffboard.OffboardId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(ToAuditSnapshot(employeeOffboard), AuditSerializerOptions),
                    AuditInfo = "Created Employee Offboard",
                    EditBy = employeeOffboard.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.EmployeeOffboards.Add(employeeOffboard);
                _context.AuditLogs.Add(offboardAuditLog);

                await _context.SaveChangesAsync();

                // Update with generated IDs
                offboardAuditLog.RecordId = employeeOffboard.OffboardId.ToString();
                employeeOffboard.AuditId = offboardAuditLog.AuditId;

                _context.EmployeeOffboards.Update(employeeOffboard);
                _context.AuditLogs.Update(offboardAuditLog);

                // Step 2: Create state history for StateInitiated
                var initiatedStateHistory = new EmployeeOffboardStateHistory
                {
                    OffboardId = employeeOffboard.OffboardId,
                    FromStatus = string.Empty,
                    ToStatus = HRMS_Domain.Constants.OffboardConstants.StateInitiated,
                    Title = "Offboard Created",
                    Description = "Offboarding record created",
                    ChangedBy = createdBy.ToString(),
                    ChangedAt = DateTime.UtcNow
                };

                _context.EmployeeOffboardStateHistories.Add(initiatedStateHistory);
                await _context.SaveChangesAsync();

                // Step 3: Create Manager approval
                var managerApproval = new OffboardApproval
                {
                    OffboardId = employeeOffboard.OffboardId,
                    ApproverId = reportingManagerId,
                    ApprovalType = approvalType,
                    ApproverRole = "Manager",
                    Decision = "Pending",
                    IsActive = true,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow
                };

                // Step 4: Create HR approval
                var hrApproval = new OffboardApproval
                {
                    OffboardId = employeeOffboard.OffboardId,
                    ApproverId = hrId,
                    ApprovalType = approvalType,
                    ApproverRole = "HR",
                    Decision = "Pending",
                    IsActive = true,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow
                };

                var managerAuditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(OffboardApproval))?.GetTableName(),
                    RecordId = managerApproval.ApprovalId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(ToAuditSnapshot(managerApproval), AuditSerializerOptions),
                    AuditInfo = $"Created Manager {approvalType} Approval",
                    EditBy = createdBy,
                    EditedAt = DateTime.UtcNow
                };

                var hrAuditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(OffboardApproval))?.GetTableName(),
                    RecordId = hrApproval.ApprovalId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(ToAuditSnapshot(hrApproval), AuditSerializerOptions),
                    AuditInfo = $"Created HR {approvalType} Approval",
                    EditBy = createdBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.OffboardApprovals.Add(managerApproval);
                _context.OffboardApprovals.Add(hrApproval);
                _context.AuditLogs.Add(managerAuditLog);
                _context.AuditLogs.Add(hrAuditLog);

                await _context.SaveChangesAsync();

                // Update with generated IDs
                managerAuditLog.RecordId = managerApproval.ApprovalId.ToString();
                hrAuditLog.RecordId = hrApproval.ApprovalId.ToString();
                managerApproval.AuditId = managerAuditLog.AuditId;
                hrApproval.AuditId = hrAuditLog.AuditId;

                _context.OffboardApprovals.Update(managerApproval);
                _context.OffboardApprovals.Update(hrApproval);
                _context.AuditLogs.Update(managerAuditLog);
                _context.AuditLogs.Update(hrAuditLog);

                // Step 5: Update offboard status to StateApprovalInProgress
                var previousStatus = employeeOffboard.OffboardingStatus;
                employeeOffboard.OffboardingStatus = HRMS_Domain.Constants.OffboardConstants.StateApprovalInProgress;
                employeeOffboard.UpdatedAt = DateTime.UtcNow;
                employeeOffboard.EditedBy = createdBy;

                var statusUpdateAuditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeOffboard))?.GetTableName(),
                    RecordId = employeeOffboard.OffboardId.ToString(),
                    OldValue = JsonSerializer.Serialize(new { OffboardingStatus = previousStatus }, AuditSerializerOptions),
                    NewValue = JsonSerializer.Serialize(new { OffboardingStatus = employeeOffboard.OffboardingStatus }, AuditSerializerOptions),
                    AuditInfo = "Updated Offboarding Status to ApprovalInProgress",
                    EditBy = createdBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.EmployeeOffboards.Update(employeeOffboard);
                _context.AuditLogs.Add(statusUpdateAuditLog);

                // Step 6: Create state history for StateApprovalInProgress
                var approvalInProgressStateHistory = new EmployeeOffboardStateHistory
                {
                    OffboardId = employeeOffboard.OffboardId,
                    FromStatus = HRMS_Domain.Constants.OffboardConstants.StateInitiated,
                    ToStatus = HRMS_Domain.Constants.OffboardConstants.StateApprovalInProgress,
                    Title = "Approval Workflow Created",
                    Description = $"{approvalType} approval workflow started",
                    ChangedBy = createdBy.ToString(),
                    ChangedAt = DateTime.UtcNow
                };

                _context.EmployeeOffboardStateHistories.Add(approvalInProgressStateHistory);

                await _context.SaveChangesAsync();

                // Commit the entire transaction
                await transaction.CommitAsync();

                // Return the created offboard record
                var createdDto = await GetByIdAsync(employeeOffboard.OffboardId);
                return createdDto;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private static object ToAuditSnapshot(EmployeeOffboard entity) => new
        {
            entity.OffboardId,
            entity.EmpId,
            entity.CompanyId,
            entity.ResignationDate,
            entity.ExitTypeId,
            entity.ExitReasonId,
            entity.EmployeeRemarks,
            entity.PersonalEmail,
            entity.PersonalNumber,
            entity.RequestedEndDate,
            entity.NoticeDays,
            entity.EmploymentEndDate,
            entity.EmploymentEndDateChangedBy,
            entity.IsNoticeWaived,
            entity.IsNoticeWaivedChangedBy,
            entity.OffboardingStatus,
            entity.RelievingLetterUrl,
            entity.RelievingLetterSentAt,
            entity.RelievingLetterSentBy,
            entity.IsActive,
            entity.CreatedBy,
            entity.EditedBy,
            entity.CreatedAt,
            entity.UpdatedAt,
            entity.AuditId
        };

        private static object ToAuditSnapshot(OffboardApproval entity) => new
        {
            entity.ApprovalId,
            entity.OffboardId,
            entity.ApproverId,
            entity.ApprovalType,
            entity.ApproverRole,
            entity.Decision,
            entity.Feedback,
            entity.DecidedAt,
            entity.IsActive,
            entity.CreatedBy,
            entity.EditedBy,
            entity.CreatedAt,
            entity.UpdatedAt,
            entity.AuditId
        };

    }
}
