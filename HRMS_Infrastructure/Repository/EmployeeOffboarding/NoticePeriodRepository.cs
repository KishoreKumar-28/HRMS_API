using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    /// <inheritdoc />
    public sealed class NoticePeriodRepository : EmployeeOffboardingRepositoryBase, INoticePeriodRepository
    {
        private readonly HRMSDbContext _context;

        public NoticePeriodRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<EmployeeNoticePeriodDto> CreateEmployeeNoticePeriodAsync(EmployeeNoticePeriodDto employeeNoticePeriodDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var employeeNoticePeriod = new EmployeeNoticePeriod
                {
                    EmpTypeId = employeeNoticePeriodDto.EmpTypeId,
                    NoticeDays = employeeNoticePeriodDto.NoticeDays,
                    CompanyId = employeeNoticePeriodDto.CompanyId,
                    IsActive = employeeNoticePeriodDto.IsActive,
                    CreatedBy = employeeNoticePeriodDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                };

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeNoticePeriod))?.GetTableName(),
                    RecordId = employeeNoticePeriod.EmpNoticeId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(employeeNoticePeriodDto, AuditSerializerOptions),
                    AuditInfo = $"Created Employee Notice Period",
                    EditBy = employeeNoticePeriodDto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.EmployeeNoticePeriods.Add(employeeNoticePeriod);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Now that EmployeeNoticePeriodId is generated, update RecordId
                auditLog.RecordId = employeeNoticePeriod.EmpNoticeId.ToString();
                employeeNoticePeriod.AuditId = auditLog.AuditId;

                _context.EmployeeNoticePeriods.Update(employeeNoticePeriod);
                _context.AuditLogs.Update(auditLog);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var createdDto = await GetEmployeeNoticePeriodAsync(employeeNoticePeriod.EmpNoticeId);
                return createdDto;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<bool> DeleteEmployeeNoticePeriodAsync(int empNoticeId, int deletedBy)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var employeeNoticePeriod = await _context.EmployeeNoticePeriods.FindAsync(empNoticeId);
                if (employeeNoticePeriod == null)
                    return false;

                var reason = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeNoticePeriod))?.GetTableName(),
                    RecordId = empNoticeId.ToString(),
                    OldValue = JsonSerializer.Serialize(employeeNoticePeriod, AuditSerializerOptions),
                    NewValue = null,
                    AuditInfo = $"Deleted Employee Notice Period: {employeeNoticePeriod.NoticeDays}",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Soft delete
                employeeNoticePeriod.IsActive = false;
                employeeNoticePeriod.UpdatedAt = DateTime.UtcNow;
                employeeNoticePeriod.EditedBy = deletedBy;
                employeeNoticePeriod.AuditId = reason.AuditId;

                // Update Reason with new value
                reason.NewValue = JsonSerializer.Serialize(employeeNoticePeriod, AuditSerializerOptions);

                _context.AuditLogs.Add(reason);
                _context.EmployeeNoticePeriods.Update(employeeNoticePeriod);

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

        public async Task<IEnumerable<EmployeeNoticePeriodDto>> GetAllEmployeeNoticePeriodsAsync()
        {
            return await _context.EmployeeNoticePeriods
                      .Select(lt => new EmployeeNoticePeriodDto
                      {
                          EmpNoticeId = lt.EmpNoticeId,
                          EmpTypeId = lt.EmpTypeId,
                          NoticeDays = lt.NoticeDays,
                          CompanyId = lt.CompanyId,
                          IsActive = lt.IsActive,
                          CreatedBy = lt.CreatedBy,
                          EditedBy = lt.EditedBy,
                          CreatedAt = lt.CreatedAt,
                          UpdatedAt = lt.UpdatedAt,
                          AuditId = lt.AuditId
                      })
                      .ToListAsync();
        }

        public async Task<EmployeeNoticePeriodDto> GetEmployeeNoticePeriodAsync(int empTypeId, int? empNoticeId = null)
        {
            return await _context.EmployeeNoticePeriods
                                  .Where(lt => lt.EmpTypeId == empTypeId || lt.EmpNoticeId == empNoticeId)
                                  .Select(lt => new EmployeeNoticePeriodDto
                                  {
                                      EmpNoticeId = lt.EmpNoticeId,
                                      EmpTypeId = lt.EmpTypeId,
                                      NoticeDays = lt.NoticeDays,
                                      CompanyId = lt.CompanyId,
                                      IsActive = lt.IsActive,
                                      CreatedBy = lt.CreatedBy,
                                      EditedBy = lt.EditedBy,
                                      CreatedAt = lt.CreatedAt,
                                      UpdatedAt = lt.UpdatedAt,
                                      AuditId = lt.AuditId
                                  })
                                  .FirstOrDefaultAsync() ?? new();
        }

        public async Task<EmployeeNoticePeriodDto> UpdateEmployeeNoticePeriodAsync(EmployeeNoticePeriodDto employeeNoticePeriodDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var employeeNoticePeriod = await _context.EmployeeNoticePeriods.FindAsync(employeeNoticePeriodDto.EmpNoticeId);
                if (employeeNoticePeriod == null)
                    return new();

                var oldValue = JsonSerializer.Serialize(employeeNoticePeriod, AuditSerializerOptions);
                var newValue = JsonSerializer.Serialize(employeeNoticePeriodDto, AuditSerializerOptions);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeNoticePeriod))?.GetTableName(),
                    RecordId = employeeNoticePeriod.EmpNoticeId.ToString(),
                    AuditInfo = $"Updated Employee Notice Period",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = employeeNoticePeriodDto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Apply updates
                employeeNoticePeriod.NoticeDays = employeeNoticePeriodDto.NoticeDays;
                employeeNoticePeriod.CompanyId = employeeNoticePeriodDto.CompanyId;
                employeeNoticePeriod.IsActive = employeeNoticePeriodDto.IsActive;
                employeeNoticePeriod.AuditId = auditLog.AuditId;
                employeeNoticePeriod.EditedBy = employeeNoticePeriodDto.EditedBy;
                employeeNoticePeriod.UpdatedAt = DateTime.UtcNow;

                _context.EmployeeNoticePeriods.Update(employeeNoticePeriod);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Update Reason with the generated AuditId
                employeeNoticePeriod.AuditId = auditLog.AuditId;
                _context.EmployeeNoticePeriods.Update(employeeNoticePeriod);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var updatedDto = await GetEmployeeNoticePeriodAsync(employeeNoticePeriodDto.EmpNoticeId);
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
