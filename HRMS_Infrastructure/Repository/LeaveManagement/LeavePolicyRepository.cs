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
    public class LeavePolicyRepository : ILeavePolicyRepository
    {
        private readonly HRMSDbContext _context;

        public LeavePolicyRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<LeavePolicyDto> CreateLeavePolicyAsync(LeavePolicyDto leavePolicyDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var maritalStatuses = new List<MaritalStatusMaster>();
                if (leavePolicyDto.MaritalStatusIds != null && leavePolicyDto.MaritalStatusIds.Count > 0)
                {
                    maritalStatuses = await _context.MaritalStatusMasters
                        .Where(ms => leavePolicyDto.MaritalStatusIds.Contains(ms.MaritalStatusId))
                        .ToListAsync();
                }

                var leavePolicy = new LeavePolicy
                {
                    EmpTypeId = leavePolicyDto.EmpTypeId,
                    LeaveTypeId = leavePolicyDto.LeaveTypeId,
                    YearlyLeaveLimit = leavePolicyDto.YearlyLeaveLimit,
                    CompanyId = leavePolicyDto.CompanyId,
                    BranchId = leavePolicyDto.BranchId,
                    Gender = leavePolicyDto.Gender,
                    MaritalStatuses = maritalStatuses,
                    IsMonthlyCredit = leavePolicyDto.IsMonthlyCredit,
                    MonthlyCredit = leavePolicyDto.MonthlyCredit,
                    CarryForwardType = leavePolicyDto.CarryForwardType,
                    CarryForwardExpiry = leavePolicyDto.CarryForwardExpiry,
                    ExpiryType = leavePolicyDto.ExpiryType,
                    ExpiryPeriod = leavePolicyDto.ExpiryPeriod,
                    AllowFutureDate = leavePolicyDto.AllowFutureDate,
                    IsSandwichCheck = leavePolicyDto.IsSandwichCheck,
                    RequiresManagerApproval = leavePolicyDto.RequiresManagerApproval,
                    CreatedBy = leavePolicyDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = leavePolicyDto.IsActive,
                    GradeId = leavePolicyDto.GradeId ?? 0,
                    EffectiveFrom = leavePolicyDto.EffectiveFrom,
                    EffectiveTo = leavePolicyDto.EffectiveTo
                };

                _context.LeavePolicies.Add(leavePolicy);
                await _context.SaveChangesAsync();

                // Now that LeavePolicyId is generated, create AuditLog with correct RecordId
                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeavePolicy))?.GetTableName(),
                    RecordId = leavePolicy.LeavePolicyId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(leavePolicyDto),
                    AuditInfo = "Created Leave Policy",
                    EditBy = leavePolicyDto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                // Set AuditId only once
                leavePolicy.AuditId = auditLog.AuditId;
                _context.LeavePolicies.Update(leavePolicy);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var createdRecord = await GetLeavePolicyByIdAsync(leavePolicy.LeavePolicyId);
                return createdRecord ?? new();
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<bool> DeleteLeavePolicyAsync(long leavePolicyId, int deletedBy)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var leavePolicy = await _context.LeavePolicies.FindAsync(leavePolicyId);
                if (leavePolicy == null)
                    return false;
                
                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve
                };
                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeavePolicy))?.GetTableName(),
                    RecordId = leavePolicyId.ToString(),
                    OldValue = JsonSerializer.Serialize(leavePolicy, options),
                    NewValue = null,
                    AuditInfo = $"Deleted Leave Policy Type: {leavePolicy.LeavePolicyId}",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Soft delete
                leavePolicy.IsActive = false;
                leavePolicy.UpdatedAt = DateTime.UtcNow;
                leavePolicy.EditedBy = deletedBy;

                // Update Reason with new value
                auditLog.NewValue = JsonSerializer.Serialize(leavePolicy, options);

                _context.AuditLogs.Add(auditLog);
                _context.LeavePolicies.Update(leavePolicy);

                await _context.SaveChangesAsync();

                // Update Audit Id with the generated AuditId
                leavePolicy.AuditId = auditLog.AuditId;
                _context.LeavePolicies.Update(leavePolicy);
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

        public async Task<IEnumerable<LeavePolicyDto>> GetAllLeavePolicyAsync()
        {
            return await _context.LeavePolicies
                       .Include(lp => lp.EmpType)
                       .Include(lp => lp.LeaveType)
                       .Include(lp => lp.MaritalStatuses)
                       .Include(lp => lp.Grade)
                       .Select(lt => new LeavePolicyDto
                       {
                           LeavePolicyId = lt.LeavePolicyId,
                           EmpTypeId = lt.EmpTypeId,
                           EmpTypeName = lt.EmpType.EmpTypeName,
                           LeaveTypeId = lt.LeaveTypeId,
                           LeaveTypeName = lt.LeaveType.LeaveTypeName,
                           LeaveShortCode = lt.LeaveType.ShortCode,
                           YearlyLeaveLimit = lt.YearlyLeaveLimit,
                           CompanyId = lt.CompanyId,
                           BranchId = lt.BranchId,
                           Gender = lt.Gender,
                           MaritalStatusIds = lt.MaritalStatuses.Select(ms => ms.MaritalStatusId).ToList(),
                           IsMonthlyCredit = lt.IsMonthlyCredit,
                           MonthlyCredit = lt.MonthlyCredit,
                           CarryForwardType = lt.CarryForwardType,
                           CarryForwardExpiry = lt.CarryForwardExpiry,
                           ExpiryType = lt.ExpiryType,
                           ExpiryPeriod = lt.ExpiryPeriod,
                           AllowFutureDate = lt.AllowFutureDate,
                           IsSandwichCheck = lt.IsSandwichCheck,
                           RequiresManagerApproval = lt.RequiresManagerApproval,
                           IsActive = lt.IsActive,
                           CreatedBy = lt.CreatedBy,
                           EditedBy = lt.EditedBy,
                           CreatedAt = lt.CreatedAt,
                           UpdatedAt = lt.UpdatedAt,
                           AuditId = lt.AuditId,
                           GradeId = lt.GradeId,
                           GradeName = lt.Grade != null ? lt.Grade.GradeName : null,
                           GradeCode = lt.Grade != null ? lt.Grade.GradeCode : null,
                           EffectiveFrom = lt.EffectiveFrom,
                           EffectiveTo = lt.EffectiveTo
                       })
                       .ToListAsync();
        }

        public async Task<IEnumerable<LeavePolicyDto>> GetLeavePolicyAsync(Guid? companyId = null, int? branchId = null, int? empTypeId = null, int? leaveTypeId = null, long? employeeGradeId = null)
        {
            return await _context.LeavePolicies
                        .Include(lp => lp.EmpType)
                        .Include(lp => lp.LeaveType)
                        .Include(lp => lp.MaritalStatuses)
                        .Include(lp => lp.Grade)
                        .Where(lp =>
                            (!companyId.HasValue || lp.CompanyId == companyId) &&
                            (!empTypeId.HasValue || lp.EmpTypeId == empTypeId) &&
                            (!leaveTypeId.HasValue || lp.LeaveTypeId == leaveTypeId) &&
                            (!branchId.HasValue || lp.BranchId == branchId || lp.BranchId == null) &&
                            (!employeeGradeId.HasValue || lp.GradeId == employeeGradeId))
                        .Select(lt => new LeavePolicyDto
                        {
                            LeavePolicyId = lt.LeavePolicyId,
                            EmpTypeId = lt.EmpTypeId,
                            EmpTypeName = lt.EmpType.EmpTypeName,
                            LeaveTypeId = lt.LeaveTypeId,
                            LeaveTypeName = lt.LeaveType.LeaveTypeName,
                            LeaveShortCode = lt.LeaveType.ShortCode,
                            YearlyLeaveLimit = lt.YearlyLeaveLimit,
                            CompanyId = lt.CompanyId,
                            BranchId = lt.BranchId,
                            Gender = lt.Gender,
                            MaritalStatusIds = lt.MaritalStatuses.Select(ms => ms.MaritalStatusId).ToList(),
                            IsMonthlyCredit = lt.IsMonthlyCredit,
                            MonthlyCredit = lt.MonthlyCredit,
                            CarryForwardType = lt.CarryForwardType,
                            CarryForwardExpiry = lt.CarryForwardExpiry,
                            ExpiryType = lt.ExpiryType,
                            ExpiryPeriod = lt.ExpiryPeriod,
                            AllowFutureDate = lt.AllowFutureDate,
                            IsSandwichCheck = lt.IsSandwichCheck,
                            RequiresManagerApproval = lt.RequiresManagerApproval,
                            IsActive = lt.IsActive,
                            CreatedBy = lt.CreatedBy,
                            EditedBy = lt.EditedBy,
                            CreatedAt = lt.CreatedAt,
                            UpdatedAt = lt.UpdatedAt,
                            AuditId = lt.AuditId,
                            GradeId = lt.GradeId,
                            GradeName = lt.Grade != null ? lt.Grade.GradeName : null,
                            GradeCode = lt.Grade != null ? lt.Grade.GradeCode : null,
                            EffectiveFrom = lt.EffectiveFrom,
                            EffectiveTo = lt.EffectiveTo
                        })
                        .ToListAsync();
        }

        public async Task<LeavePolicyDto> GetLeavePolicyByIdAsync(long leavePolicyId)
        {
            return await _context.LeavePolicies
                                   .Include(lp => lp.EmpType)
                                   .Include(lp => lp.LeaveType)
                                   .Include(lp => lp.MaritalStatuses)
                                   .Include(lp => lp.Grade)
                                   .Where(lp => lp.LeavePolicyId == leavePolicyId)
                                   .Select(lt => new LeavePolicyDto
                                   {
                                       LeavePolicyId = lt.LeavePolicyId,
                                       EmpTypeId = lt.EmpTypeId,
                                       EmpTypeName = lt.EmpType.EmpTypeName,
                                       LeaveTypeId = lt.LeaveTypeId,
                                       LeaveTypeName = lt.LeaveType.LeaveTypeName,
                                       LeaveShortCode = lt.LeaveType.ShortCode,
                                       YearlyLeaveLimit = lt.YearlyLeaveLimit,
                                       CompanyId = lt.CompanyId,
                                       BranchId = lt.BranchId,
                                       Gender = lt.Gender,
                                       MaritalStatusIds = lt.MaritalStatuses.Select(ms => ms.MaritalStatusId).ToList(),
                                       IsMonthlyCredit = lt.IsMonthlyCredit,
                                       MonthlyCredit = lt.MonthlyCredit,
                                       CarryForwardType = lt.CarryForwardType,
                                       CarryForwardExpiry = lt.CarryForwardExpiry,
                                       ExpiryType = lt.ExpiryType,
                                       ExpiryPeriod = lt.ExpiryPeriod,
                                       AllowFutureDate = lt.AllowFutureDate,
                                       IsSandwichCheck = lt.IsSandwichCheck,
                                       RequiresManagerApproval = lt.RequiresManagerApproval,
                                       IsActive = lt.IsActive,
                                       CreatedBy = lt.CreatedBy,
                                       EditedBy = lt.EditedBy,
                                       CreatedAt = lt.CreatedAt,
                                       UpdatedAt = lt.UpdatedAt,
                                       AuditId = lt.AuditId,
                                       GradeId = lt.GradeId,
                                       GradeName = lt.Grade != null ? lt.Grade.GradeName : null,
                                       GradeCode = lt.Grade != null ? lt.Grade.GradeCode : null,
                                       EffectiveFrom = lt.EffectiveFrom,
                                       EffectiveTo = lt.EffectiveTo
                                   })
                                   .FirstOrDefaultAsync() ?? new();
        }

        public async Task<LeavePolicyDto> UpdateLeavePolicyAsync(LeavePolicyDto leavePolicyDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existingLeavePolicy = await _context.LeavePolicies
                    .Include(lp => lp.MaritalStatuses)
                    .FirstOrDefaultAsync(lp => lp.LeavePolicyId == leavePolicyDto.LeavePolicyId);

                if (existingLeavePolicy == null)
                {
                    return new();
                }

                // Prepare audit log with old and new values
                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.IgnoreCycles // Use IgnoreCycles to avoid serialization issues
                };
                var oldValue = JsonSerializer.Serialize(existingLeavePolicy, options);
                var newValue = JsonSerializer.Serialize(leavePolicyDto, options);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeavePolicy))?.GetTableName(),
                    RecordId = existingLeavePolicy.LeavePolicyId.ToString(),
                    AuditInfo = "Updated Leave Policy",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = leavePolicyDto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Apply updates
                existingLeavePolicy.YearlyLeaveLimit = leavePolicyDto.YearlyLeaveLimit;
                existingLeavePolicy.CompanyId = leavePolicyDto.CompanyId;
                existingLeavePolicy.BranchId = leavePolicyDto.BranchId;
                existingLeavePolicy.Gender = leavePolicyDto.Gender;

                // Update MaritalStatuses navigation property based on MaritalStatusIds
                // Instead to clear and re-add, we could also optimize by calculating differences
                var existingMaritalStatusIds = existingLeavePolicy.MaritalStatuses.Select(ms => ms.MaritalStatusId).ToList();
                var newMaritalStatusIds = leavePolicyDto.MaritalStatusIds ?? new List<int>();

                // Find IDs to remove
                var idsToRemove = existingMaritalStatusIds.Except(newMaritalStatusIds).ToList();
                // Find IDs to add
                var idsToAdd = newMaritalStatusIds.Except(existingMaritalStatusIds).ToList();

                // Remove old marital statuses
                foreach (var id in idsToRemove)
                {
                    var maritalStatus = existingLeavePolicy.MaritalStatuses.FirstOrDefault(ms => ms.MaritalStatusId == id);
                    if (maritalStatus != null)
                    {
                        existingLeavePolicy.MaritalStatuses.Remove(maritalStatus);
                    }
                }

                // Add new marital statuses
                if (idsToAdd.Count > 0 && leavePolicyDto.MaritalStatusIds != null)
                {
                    var maritalInfos = await _context.MaritalStatusMasters
                        .Where(md => leavePolicyDto.MaritalStatusIds.Contains(md.MaritalStatusId))
                        .ToListAsync();
                    foreach (var mi in maritalInfos)
                    {
                        existingLeavePolicy.MaritalStatuses.Add(mi);
                    }
                }

                existingLeavePolicy.IsMonthlyCredit = leavePolicyDto.IsMonthlyCredit;
                existingLeavePolicy.MonthlyCredit = leavePolicyDto.MonthlyCredit;
                existingLeavePolicy.CarryForwardType = leavePolicyDto.CarryForwardType;
                existingLeavePolicy.CarryForwardExpiry = leavePolicyDto.CarryForwardExpiry;
                existingLeavePolicy.ExpiryType = leavePolicyDto.ExpiryType;
                existingLeavePolicy.ExpiryPeriod = leavePolicyDto.ExpiryPeriod;
                existingLeavePolicy.AllowFutureDate = leavePolicyDto.AllowFutureDate;
                existingLeavePolicy.IsSandwichCheck = leavePolicyDto.IsSandwichCheck;
                existingLeavePolicy.RequiresManagerApproval = leavePolicyDto.RequiresManagerApproval;
                existingLeavePolicy.EditedBy = leavePolicyDto.EditedBy;
                existingLeavePolicy.UpdatedAt = DateTime.UtcNow;
                existingLeavePolicy.GradeId = leavePolicyDto.GradeId ?? existingLeavePolicy.GradeId;
                existingLeavePolicy.EffectiveFrom = leavePolicyDto.EffectiveFrom;
                existingLeavePolicy.EffectiveTo = leavePolicyDto.EffectiveTo;

                _context.LeavePolicies.Update(existingLeavePolicy);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Update with the generated AuditId
                existingLeavePolicy.AuditId = auditLog.AuditId;
                _context.LeavePolicies.Update(existingLeavePolicy);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var updatedRecord = await GetLeavePolicyByIdAsync(existingLeavePolicy.LeavePolicyId);

                return updatedRecord ?? new();
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<bool> IsLeavePolicyInUseAsync(long leavePolicyId)
        {
            var policy = await _context.LeavePolicies.FirstOrDefaultAsync(p => p.LeavePolicyId == leavePolicyId);
            if (policy == null)
                return false;

            var policyFrom = policy.EffectiveFrom;
            var policyTo = policy.EffectiveTo;

            var inUse = await _context.LeaveTransactions
                .AsNoTracking()
                .Include(t => t.Emp)
                .Where(t => t.IsActive &&
                            t.Emp != null &&
                            t.Emp.CompanyId == policy.CompanyId &&
                            t.Emp.GradeId.HasValue &&
                            t.Emp.GradeId.Value == policy.GradeId &&
                            t.FromDate <= policyTo &&
                            t.ToDate >= policyFrom)
                .AnyAsync();

            return inUse;
        }
    }
}
