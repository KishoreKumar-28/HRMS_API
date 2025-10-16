using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HRMS_Infrastructure.Repository.LeaveManagement
{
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
                var leavePolicy = new LeavePolicy
                {
                    EmpTypeId = leavePolicyDto.EmpTypeId,
                    LeaveTypeId = leavePolicyDto.LeaveTypeId,
                    YearlyLeaveLimit = leavePolicyDto.YearlyLeaveLimit,
                    CompanyId = leavePolicyDto.CompanyId,
                    BranchId = leavePolicyDto.BranchId,
                    Gender = leavePolicyDto.Gender,
                    MaritalStatus = leavePolicyDto.MaritalStatus,
                    IsMonthlyCredit = leavePolicyDto.IsMonthlyCredit,
                    MonthlyCredit = leavePolicyDto.MonthlyCredit,
                    CarryForwardType = leavePolicyDto.CarryForwardType,
                    CarryForwardExpiry = leavePolicyDto.CarryForwardExpiry,
                    ExpiryType = leavePolicyDto.ExpiryType,
                    ExpiryPeriod = leavePolicyDto.ExpiryPeriod,
                    AllowFutureDate = leavePolicyDto.AllowFutureDate,
                    IsSandwichCheck = leavePolicyDto.IsSandwichCheck,
                    CreatedBy = leavePolicyDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = leavePolicyDto.IsActive
                };

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeavePolicy))?.GetTableName(),
                    RecordId = leavePolicy.LeavePolicyId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(leavePolicyDto),
                    AuditInfo = $"Created Leave Policy",
                    EditBy = leavePolicyDto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.LeavePolicies.Add(leavePolicy);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Now that LeavePolicyId is generated, update RecordId
                auditLog.RecordId = leavePolicy.LeavePolicyId.ToString();
                leavePolicy.AuditId = auditLog.AuditId;

                _context.LeavePolicies.Update(leavePolicy);
                _context.AuditLogs.Update(auditLog);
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

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeavePolicy))?.GetTableName(),
                    RecordId = leavePolicyId.ToString(),
                    OldValue = JsonSerializer.Serialize(leavePolicy),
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
                auditLog.NewValue = JsonSerializer.Serialize(leavePolicy);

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
                       .Select(lt => new LeavePolicyDto
                       {
                           LeavePolicyId = lt.LeavePolicyId,
                           EmpTypeId = lt.EmpTypeId,
                           LeaveTypeId = lt.LeaveTypeId,
                           YearlyLeaveLimit = lt.YearlyLeaveLimit,
                           CompanyId = lt.CompanyId,
                           BranchId = lt.BranchId,
                           Gender = lt.Gender,
                           MaritalStatus = lt.MaritalStatus,
                           IsMonthlyCredit = lt.IsMonthlyCredit,
                           MonthlyCredit = lt.MonthlyCredit,
                           CarryForwardType = lt.CarryForwardType,
                           CarryForwardExpiry = lt.CarryForwardExpiry,
                           ExpiryType = lt.ExpiryType,
                           ExpiryPeriod = lt.ExpiryPeriod,
                           AllowFutureDate = lt.AllowFutureDate,
                           IsSandwichCheck = lt.IsSandwichCheck,
                           IsActive = lt.IsActive,
                           CreatedBy = lt.CreatedBy,
                           EditedBy = lt.EditedBy,
                           CreatedAt = lt.CreatedAt,
                           UpdatedAt = lt.UpdatedAt,
                           AuditId = lt.AuditId
                       })
                       .ToListAsync();
        }

        public async Task<IEnumerable<LeavePolicyDto>> GetLeavePolicyAsync(Guid? companyId = null, int? branchId = null, int? empTypeId = null, int? leaveTypeId = null)
        {
            return await _context.LeavePolicies.Where(lp =>
                        (!companyId.HasValue || lp.CompanyId == companyId) &&
                        (!empTypeId.HasValue || lp.EmpTypeId == empTypeId) &&
                        (!leaveTypeId.HasValue || lp.LeaveTypeId == leaveTypeId) &&
                        (!branchId.HasValue || lp.BranchId == branchId || lp.BranchId == null))
                        .Select(lt => new LeavePolicyDto
                        {
                            LeavePolicyId = lt.LeavePolicyId,
                            EmpTypeId = lt.EmpTypeId,
                            LeaveTypeId = lt.LeaveTypeId,
                            YearlyLeaveLimit = lt.YearlyLeaveLimit,
                            CompanyId = lt.CompanyId,
                            BranchId = lt.BranchId,
                            Gender = lt.Gender,
                            MaritalStatus = lt.MaritalStatus,
                            IsMonthlyCredit = lt.IsMonthlyCredit,
                            MonthlyCredit = lt.MonthlyCredit,
                            CarryForwardType = lt.CarryForwardType,
                            CarryForwardExpiry = lt.CarryForwardExpiry,
                            ExpiryType = lt.ExpiryType,
                            ExpiryPeriod = lt.ExpiryPeriod,
                            AllowFutureDate = lt.AllowFutureDate,
                            IsSandwichCheck = lt.IsSandwichCheck,
                            IsActive = lt.IsActive,
                            CreatedBy = lt.CreatedBy,
                            EditedBy = lt.EditedBy,
                            CreatedAt = lt.CreatedAt,
                            UpdatedAt = lt.UpdatedAt,
                            AuditId = lt.AuditId
                        })
                        .ToListAsync();
        }

        public async Task<LeavePolicyDto> GetLeavePolicyByIdAsync(long leavePolicyId)
        {
            return await _context.LeavePolicies
                                   .Where(lp => lp.LeavePolicyId == leavePolicyId)
                                   .Select(lt => new LeavePolicyDto
                                   {
                                       LeavePolicyId = lt.LeavePolicyId,
                                       EmpTypeId = lt.EmpTypeId,
                                       LeaveTypeId = lt.LeaveTypeId,
                                       YearlyLeaveLimit = lt.YearlyLeaveLimit,
                                       CompanyId = lt.CompanyId,
                                       BranchId = lt.BranchId,
                                       Gender = lt.Gender,
                                       MaritalStatus = lt.MaritalStatus,
                                       IsMonthlyCredit = lt.IsMonthlyCredit,
                                       MonthlyCredit = lt.MonthlyCredit,
                                       CarryForwardType = lt.CarryForwardType,
                                       CarryForwardExpiry = lt.CarryForwardExpiry,
                                       ExpiryType = lt.ExpiryType,
                                       ExpiryPeriod = lt.ExpiryPeriod,
                                       AllowFutureDate = lt.AllowFutureDate,
                                       IsSandwichCheck = lt.IsSandwichCheck,
                                       IsActive = lt.IsActive,
                                       CreatedBy = lt.CreatedBy,
                                       EditedBy = lt.EditedBy,
                                       CreatedAt = lt.CreatedAt,
                                       UpdatedAt = lt.UpdatedAt,
                                       AuditId = lt.AuditId
                                   })
                                   .FirstOrDefaultAsync() ?? new();
        }

        public async Task<LeavePolicyDto> UpdateLeavePolicyAsync(LeavePolicyDto leavePolicyDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var leavePolicy = await _context.LeavePolicies.FindAsync(leavePolicyDto.LeavePolicyId);
                if (leavePolicy == null)
                    return new();

                // Prepare audit log with old and new values
                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve
                };
                var oldValue = JsonSerializer.Serialize(leavePolicy, options);
                var newValue = JsonSerializer.Serialize(leavePolicyDto, options);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(LeavePolicy))?.GetTableName(),
                    RecordId = leavePolicy.EmpTypeId.ToString(),
                    AuditInfo = $"Updated Leave Policy",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = leavePolicyDto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Apply updates
                leavePolicy.EmpTypeId = leavePolicyDto.EmpTypeId;
                leavePolicy.LeaveTypeId = leavePolicyDto.LeaveTypeId;
                leavePolicy.YearlyLeaveLimit = leavePolicyDto.YearlyLeaveLimit;
                leavePolicy.CompanyId = leavePolicyDto.CompanyId;
                leavePolicy.BranchId = leavePolicyDto.BranchId;
                leavePolicy.Gender = leavePolicy.Gender;
                leavePolicy.MaritalStatus = leavePolicyDto.MaritalStatus;
                leavePolicy.IsMonthlyCredit = leavePolicyDto.IsMonthlyCredit;
                leavePolicy.MonthlyCredit = leavePolicyDto.MonthlyCredit;
                leavePolicy.CarryForwardType = leavePolicyDto.CarryForwardType;
                leavePolicy.CarryForwardExpiry = leavePolicyDto.CarryForwardExpiry;
                leavePolicy.ExpiryType = leavePolicyDto.ExpiryType;
                leavePolicy.ExpiryPeriod = leavePolicyDto.ExpiryPeriod;
                leavePolicy.AllowFutureDate = leavePolicyDto.AllowFutureDate;
                leavePolicy.IsSandwichCheck = leavePolicyDto.IsSandwichCheck;

                leavePolicy.EditedBy = leavePolicyDto.EditedBy;
                leavePolicy.UpdatedAt = DateTime.UtcNow;
                leavePolicy.IsActive = leavePolicyDto.IsActive;

                _context.LeavePolicies.Update(leavePolicy);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Update with the generated AuditId
                leavePolicy.AuditId = auditLog.AuditId;
                _context.LeavePolicies.Update(leavePolicy);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var updatedRecord = await GetLeavePolicyByIdAsync(leavePolicyDto.LeavePolicyId);

                return updatedRecord ?? new();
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
