using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.WFHManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HRMS_Infrastructure.Repository.WFHManagement
{
    public class WfhPolicyRepository : IWfhPolicyRepository
    {
        private readonly HRMSDbContext _context;

        public WfhPolicyRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<WfhPolicyDto> CreateWfhPolicyAsync(WfhPolicyDto wfhPolicyDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var wfhPolicy = new WfhPolicy
                {
                    WfhPolicyName = wfhPolicyDto.WfhPolicyName,
                    MaxWfhPerMonth = wfhPolicyDto.MaxWfhPerMonth,
                    MaxWfhPerYear = wfhPolicyDto.MaxWfhPerYear,
                    GradeId = wfhPolicyDto.GradeId,
                    CompanyId = wfhPolicyDto.CompanyId,
                    RequiresManagerApproval = wfhPolicyDto.RequiresManagerApproval,
                    EffectiveFrom = wfhPolicyDto.EffectiveFrom,
                    EffectiveTo = wfhPolicyDto.EffectiveTo,
                    IsActive = wfhPolicyDto.IsActive,
                    CreatedBy = wfhPolicyDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow
                };

                _context.WfhPolicies.Add(wfhPolicy);
                await _context.SaveChangesAsync();

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(WfhPolicy))?.GetTableName(),
                    RecordId = wfhPolicy.WfhPolicyId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(wfhPolicyDto),
                    AuditInfo = "Created WFH Policy",
                    EditBy = wfhPolicyDto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                wfhPolicy.AuditId = auditLog.AuditId;
                _context.WfhPolicies.Update(wfhPolicy);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var createdRecord = await GetWfhPolicyByIdAsync(wfhPolicy.WfhPolicyId);
                return createdRecord ?? new();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteWfhPolicyAsync(long wfhPolicyId, int deletedBy)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var wfhPolicy = await _context.WfhPolicies.FindAsync(wfhPolicyId);
                if (wfhPolicy == null)
                    return false;

                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve
                };
                
                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(WfhPolicy))?.GetTableName(),
                    RecordId = wfhPolicyId.ToString(),
                    OldValue = JsonSerializer.Serialize(wfhPolicy, options),
                    NewValue = null,
                    AuditInfo = $"Deleted WFH Policy: {wfhPolicy.WfhPolicyId}",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Soft delete
                wfhPolicy.IsActive = false;
                wfhPolicy.UpdatedAt = DateTime.UtcNow;
                wfhPolicy.EditedBy = deletedBy;

                auditLog.NewValue = JsonSerializer.Serialize(wfhPolicy, options);

                _context.AuditLogs.Add(auditLog);
                _context.WfhPolicies.Update(wfhPolicy);
                await _context.SaveChangesAsync();

                wfhPolicy.AuditId = auditLog.AuditId;
                _context.WfhPolicies.Update(wfhPolicy);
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

        public async Task<IEnumerable<WfhPolicyDto>> GetAllWfhPolicyAsync()
        {
            return await _context.WfhPolicies
                .Include(g => g.Grade)
                .Where(wp => wp.IsActive)
                .Select(wp => new WfhPolicyDto
                {
                    WfhPolicyId = wp.WfhPolicyId,
                    WfhPolicyName = wp.WfhPolicyName,
                    MaxWfhPerMonth = wp.MaxWfhPerMonth,
                    MaxWfhPerYear = wp.MaxWfhPerYear,
                    GradeId = wp.GradeId,
                    GradeName = wp.Grade.GradeName,
                    GradeCode = wp.Grade.GradeCode,
                    CompanyId = wp.CompanyId,
                    RequiresManagerApproval = wp.RequiresManagerApproval,
                    EffectiveFrom = wp.EffectiveFrom,
                    EffectiveTo = wp.EffectiveTo,
                    IsActive = wp.IsActive,
                    CreatedBy = wp.CreatedBy,
                    EditedBy = wp.EditedBy,
                    CreatedAt = wp.CreatedAt,
                    UpdatedAt = wp.UpdatedAt,
                    AuditId = wp.AuditId
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<WfhPolicyDto>> GetWfhPolicyAsync(Guid? companyId = null, long? employeeGradeId = null)
        {
            return await _context.WfhPolicies
                .Include(g => g.Grade)
                .Where(wp => wp.IsActive &&
                    (!companyId.HasValue || wp.CompanyId == companyId) &&
                    (!employeeGradeId.HasValue || wp.GradeId == employeeGradeId))
                .Select(wp => new WfhPolicyDto
                {
                    WfhPolicyId = wp.WfhPolicyId,
                    WfhPolicyName = wp.WfhPolicyName,
                    MaxWfhPerMonth = wp.MaxWfhPerMonth,
                    MaxWfhPerYear = wp.MaxWfhPerYear,
                    GradeId = wp.GradeId,
                    GradeName = wp.Grade.GradeName,
                    GradeCode = wp.Grade.GradeCode,
                    CompanyId = wp.CompanyId,
                    RequiresManagerApproval = wp.RequiresManagerApproval,
                    EffectiveFrom = wp.EffectiveFrom,
                    EffectiveTo = wp.EffectiveTo,
                    IsActive = wp.IsActive,
                    CreatedBy = wp.CreatedBy,
                    EditedBy = wp.EditedBy,
                    CreatedAt = wp.CreatedAt,
                    UpdatedAt = wp.UpdatedAt,
                    AuditId = wp.AuditId
                })
                .ToListAsync();
        }

        public async Task<WfhPolicyDto> GetWfhPolicyByIdAsync(long wfhPolicyId)
        {
            return await _context.WfhPolicies
                .Include(g => g.Grade)
                .Where(wp => wp.WfhPolicyId == wfhPolicyId && wp.IsActive)
                .Select(wp => new WfhPolicyDto
                {
                    WfhPolicyId = wp.WfhPolicyId,
                    WfhPolicyName = wp.WfhPolicyName,
                    MaxWfhPerMonth = wp.MaxWfhPerMonth,
                    MaxWfhPerYear = wp.MaxWfhPerYear,
                    GradeId = wp.GradeId,
                    GradeName = wp.Grade.GradeName,
                    GradeCode = wp.Grade.GradeCode,
                    CompanyId = wp.CompanyId,
                    RequiresManagerApproval = wp.RequiresManagerApproval,
                    EffectiveFrom = wp.EffectiveFrom,
                    EffectiveTo = wp.EffectiveTo,
                    IsActive = wp.IsActive,
                    CreatedBy = wp.CreatedBy,
                    EditedBy = wp.EditedBy,
                    CreatedAt = wp.CreatedAt,
                    UpdatedAt = wp.UpdatedAt,
                    AuditId = wp.AuditId
                })
                .FirstOrDefaultAsync() ?? new();
        }

        public async Task<WfhPolicyDto> UpdateWfhPolicyAsync(WfhPolicyDto wfhPolicyDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existingPolicy = await _context.WfhPolicies.FirstOrDefaultAsync(wp => wp.WfhPolicyId == wfhPolicyDto.WfhPolicyId);
                if (existingPolicy == null)
                    return new();

                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve
                };
                var oldValue = JsonSerializer.Serialize(existingPolicy, options);
                var newValue = JsonSerializer.Serialize(wfhPolicyDto, options);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(WfhPolicy))?.GetTableName(),
                    RecordId = existingPolicy.WfhPolicyId.ToString(),
                    AuditInfo = "Updated WFH Policy",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = wfhPolicyDto.EditedBy ?? 0,
                    EditedAt = DateTime.UtcNow
                };

                existingPolicy.WfhPolicyName = wfhPolicyDto.WfhPolicyName;
                existingPolicy.MaxWfhPerMonth = wfhPolicyDto.MaxWfhPerMonth;
                existingPolicy.MaxWfhPerYear = wfhPolicyDto.MaxWfhPerYear;
                existingPolicy.RequiresManagerApproval = wfhPolicyDto.RequiresManagerApproval;
                existingPolicy.EffectiveFrom = wfhPolicyDto.EffectiveFrom;
                existingPolicy.EffectiveTo = wfhPolicyDto.EffectiveTo;
                existingPolicy.EditedBy = wfhPolicyDto.EditedBy;
                existingPolicy.UpdatedAt = DateTime.UtcNow;
                existingPolicy.IsActive = wfhPolicyDto.IsActive;

                _context.WfhPolicies.Update(existingPolicy);
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                existingPolicy.AuditId = auditLog.AuditId;
                _context.WfhPolicies.Update(existingPolicy);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var updatedRecord = await GetWfhPolicyByIdAsync(existingPolicy.WfhPolicyId);
                return updatedRecord ?? new();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> IsWfhPolicyInUseAsync(long wfhPolicyId)
        {
            // Get policy irrespective of IsActive flag since we want to know if any transactions reference it
            var policy = await _context.WfhPolicies.FirstOrDefaultAsync(p => p.WfhPolicyId == wfhPolicyId);
            if (policy == null)
                return false;

            var policyFrom = policy.EffectiveFrom;
            var policyTo = policy.EffectiveTo ?? DateOnly.MaxValue;

            // Check if any active WFH transactions exist for employees that belong to the same company and grade
            // and whose date ranges overlap with the policy's effective period
            var inUse = await _context.WfhTransactions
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
