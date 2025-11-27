using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Masters;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HRMS_Infrastructure.Repository.Masters
{
    /// <inheritdoc />
    public class EmployeeGradeRepository : IEmployeeGradeRepository
    {
        private readonly HRMSDbContext _context;

        public EmployeeGradeRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<EmployeeGradeDto> CreateEmployeeGradeAsync(EmployeeGradeDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = new EmployeeGrade
                {
                    GradeCode = dto.GradeCode.Trim(),
                    GradeName = dto.GradeName.Trim(),
                    Description = dto.Description,
                    CompanyId = dto.CompanyId,
                    BandId = dto.BandId,
                    IsActive = dto.IsActive,
                    CreatedBy = dto.CreatedBy,
                    CreatedAt = DateTime.UtcNow
                };

                _context.EmployeeGrades.Add(entity);
                await _context.SaveChangesAsync();

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeGrade))?.GetTableName(),
                    RecordId = entity.GradeId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(dto),
                    AuditInfo = $"Created Employee Grade: {dto.GradeName}",
                    EditBy = dto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };
                
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                entity.AuditId = auditLog.AuditId;
                _context.EmployeeGrades.Update(entity);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                
                return await GetEmployeeGradeAsync(entity.GradeId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteEmployeeGradeAsync(int gradeId, int deletedBy)
        {
            if (gradeId <= 0) throw new ArgumentException("Valid grade ID must be provided", nameof(gradeId));
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = await _context.EmployeeGrades.FindAsync((long)gradeId);
                if (entity == null) return false;
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.IgnoreCycles };
                var oldValue = JsonSerializer.Serialize(entity, options);
                entity.IsActive = false;
                entity.UpdatedAt = DateTime.UtcNow;
                entity.EditedBy = deletedBy;
                var newValue = JsonSerializer.Serialize(entity, options);
                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeGrade))?.GetTableName(),
                    RecordId = entity.GradeId.ToString(),
                    OldValue = oldValue,
                    NewValue = newValue,
                    AuditInfo = $"Deleted Employee Grade: {entity.GradeName}",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };
                
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();
                entity.AuditId = auditLog.AuditId;
                _context.EmployeeGrades.Update(entity);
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

        public async Task<IEnumerable<EmployeeGradeDto>> GetAllEmployeeGradesAsync()
        {
            return await _context.EmployeeGrades
                .Include(global => global.Band)
                .Select(g => new EmployeeGradeDto
                {
                    GradeId = g.GradeId,
                    GradeCode = g.GradeCode,
                    GradeName = g.GradeName,
                    Description = g.Description,
                    CompanyId = g.CompanyId,
                    BandId = g.BandId,
                    BandCode = g.Band != null ? g.Band.BandCode : null,
                    IsActive = g.IsActive,
                    CreatedBy = g.CreatedBy,
                    EditedBy = g.EditedBy,
                    CreatedAt = g.CreatedAt,
                    UpdatedAt = g.UpdatedAt,
                    AuditId = g.AuditId
                })
                .ToListAsync();
        }

        public async Task<EmployeeGradeDto> GetEmployeeGradeAsync(long? gradeId = null)
        {
            if (!gradeId.HasValue || gradeId <= 0)
                throw new ArgumentException("Valid grade ID must be provided.", nameof(gradeId));
            var g = await _context.EmployeeGrades
                .Include(x => x.Band)
                .Where(x => x.GradeId == gradeId.Value)
                .Select(x => new EmployeeGradeDto
                {
                    GradeId = x.GradeId,
                    GradeCode = x.GradeCode,
                    GradeName = x.GradeName,
                    Description = x.Description,
                    CompanyId = x.CompanyId,
                    BandId = x.BandId,
                    BandCode = x.Band != null ? x.Band.BandCode : null,
                    IsActive = x.IsActive,
                    CreatedBy = x.CreatedBy,
                    EditedBy = x.EditedBy,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,
                    AuditId = x.AuditId
                })
                .FirstOrDefaultAsync();
            if (g == null) throw new KeyNotFoundException($"Employee grade with ID {gradeId} not found.");
            
            return g;
        }

        public async Task<EmployeeGradeDto> UpdateEmployeeGradeAsync(EmployeeGradeDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.GradeId <= 0) throw new ArgumentException("Valid grade ID must be provided", nameof(dto.GradeId));
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = await _context.EmployeeGrades.FindAsync(dto.GradeId);
                if (entity == null) throw new KeyNotFoundException($"Employee grade with ID {dto.GradeId} not found.");
                var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve };
                var oldValue = JsonSerializer.Serialize(entity, options);
                entity.GradeCode = dto.GradeCode.Trim();
                entity.GradeName = dto.GradeName.Trim();
                entity.Description = dto.Description;
                entity.BandId = dto.BandId;
                entity.IsActive = dto.IsActive;
                entity.EditedBy = dto.EditedBy;
                entity.UpdatedAt = DateTime.UtcNow;
                var newValue = JsonSerializer.Serialize(entity, options);
                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeGrade))?.GetTableName(),
                    RecordId = entity.GradeId.ToString(),
                    AuditInfo = $"Updated Employee Grade: {entity.GradeName}",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = dto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };
                
                _context.EmployeeGrades.Update(entity);
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();
                entity.AuditId = auditLog.AuditId;
                _context.EmployeeGrades.Update(entity);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                
                return await GetEmployeeGradeAsync(entity.GradeId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> IsEmployeeGradeInUseAsync(int gradeId, CancellationToken ct = default)
        {
            // Checks if any active LeavePolicy or WfhPolicy uses this grade
            var leavePolicyInUse = await _context.LeavePolicies.AnyAsync(
                lp => lp.GradeId == gradeId && lp.IsActive, ct);
            if (leavePolicyInUse)
                return true;

            var wfhPolicyInUse = await _context.WfhPolicies.AnyAsync(
                wp => wp.GradeId == gradeId && wp.IsActive, ct);
            return wfhPolicyInUse;
        }
    }
}
