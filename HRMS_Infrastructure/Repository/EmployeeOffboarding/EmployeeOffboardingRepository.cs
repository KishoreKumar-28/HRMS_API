using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    public class EmployeeOffboardingRepository : IEmployeeOffboardingRepository
    {
        private readonly HRMSDbContext _context;

        public EmployeeOffboardingRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<EmployeeOffboardDto?> GetByIdAsync(long offboardId)
        {
            return await _context.EmployeeOffboards
                                 .Where(eo => eo.OffboardId == offboardId)
                                 .Select(eo => new EmployeeOffboardDto
                                 {
                                     EmpNoticeId = eo.EmpNoticeId,
                                     EmpTypeId = eo.EmpTypeId,
                                     NoticeDays = eo.NoticeDays,

                                     IsActive = eo.IsActive,
                                     CreatedBy = eo.CreatedBy,
                                     EditedBy = eo.EditedBy,
                                     CreatedAt = eo.CreatedAt,
                                     UpdatedAt = eo.UpdatedAt,
                                     AuditId = eo.AuditId
                                 })
                                 .FirstOrDefaultAsync() ?? new();
        }         

        public async Task<IEnumerable<EmployeeOffboardDto>> GetAllAsync(int? empId, string? state)
        {
            var query = _context.EmployeeOffboards.AsQueryable();

            if (empId.HasValue)
                query = query.Where(o => o.EmpId == empId.Value);

            if (!string.IsNullOrWhiteSpace(state))
                query = query.Where(o => o.OffboardingStatus == state);

            return await query
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new EmployeeOffboardDto { /* map properties here */ })
                .ToListAsync();
        }

        public async Task AddAsync(EmployeeOffboardDto entity)
        {
            await _context.EmployeeOffboards.AddAsync(new EmployeeOffboard
            {
                EmpId = entity.EmpId,
                OffboardingStatus = entity.OffboardingStatus,
                CreatedAt = DateTime.Now
            });
        }

        public async Task<EmployeeOffboardDto> CreateEmployeeOffboardAsync(EmployeeOffboardDto employeeOffboardDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var employeeNoticePeriod = new EmployeeNoticePeriod
                {
                    EmpTypeId = employeeNoticePeriodDto.EmpTypeId,
                    NoticeDays = employeeNoticePeriodDto.NoticeDays,
                    IsActive = employeeNoticePeriodDto.IsActive,
                    CreatedBy = employeeNoticePeriodDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                };

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(EmployeeNoticePeriod))?.GetTableName(),
                    RecordId = employeeNoticePeriod.EmpNoticeId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(employeeNoticePeriodDto),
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

                var createdDto = await GetEmployeeNoticePeriodAsync(employeeNoticePeriodDto.EmpNoticeId);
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

                var oldValue = JsonSerializer.Serialize(employeeOffboard);
                var newValue = JsonSerializer.Serialize(employeeOffboardDto);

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

                employeeOffboard.EmpId = employeeOffboardDto.EmpId;
                employeeOffboard.ResignationDate = employeeOffboardDto.ResignationDate;
                employeeOffboard.RequestedEndDate = employeeOffboardDto.RequestedEndDate;
                employeeOffboard.NoticeDays = employeeOffboardDto.NoticeDays;
                employeeOffboard.EmploymentEndDate = employeeOffboardDto.EmploymentEndDate;
                employeeOffboard.IsNoticeWaived = employeeOffboardDto.IsNoticeWaived;
                employeeOffboard.Remarks = employeeOffboardDto.Remarks;
                employeeOffboard.ExitInterviewRemarks = employeeOffboardDto.ExitInterviewRemarks;
                employeeOffboard.OffboardingStatus = employeeOffboardDto.OffboardingStatus;
                employeeOffboard.RelievingLetterSentAt = employeeOffboardDto.RelievingLetterSentAt;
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

                var updatedDto = await GetByIdAsync(employeeOffboardDto.OffboardId);
                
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
