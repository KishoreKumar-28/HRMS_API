using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    /// <inheritdoc />
    public sealed class OffboardTaskRepository : EmployeeOffboardingRepositoryBase, IOffboardTaskRepository
    {
        private readonly HRMSDbContext _context;

        public OffboardTaskRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<OffboardTaskDto> CreateOffboardTaskAsync(OffboardTaskDto taskDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var offboardTask = new OffboardTask
                {
                    OffboardId = taskDto.OffboardId,
                    TaskType = taskDto.TaskType,
                    Description = taskDto.Description,
                    AssignedBy = taskDto.AssignedBy,
                    AssignedTo = taskDto.AssignedTo,
                    DueDate = taskDto.DueDate,
                    IsCompleted = false,
                    IsActive = true,
                    CreatedBy = taskDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow
                };

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(OffboardTask))?.GetTableName(),
                    RecordId = offboardTask.TaskId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(offboardTask, AuditSerializerOptions),
                    AuditInfo = $"Created Offboard Task",
                    EditBy = offboardTask.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.OffboardTasks.Add(offboardTask);
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                // Update AuditLog RecordId with generated TaskId
                auditLog.RecordId = offboardTask.TaskId.ToString();
                offboardTask.AuditId = auditLog.AuditId;

                _context.OffboardTasks.Update(offboardTask);
                _context.AuditLogs.Update(auditLog);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return await GetOffboardTaskByIdAsync((int)offboardTask.TaskId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteOffboardTaskAsync(int taskId)
        {
            var task = await _context.OffboardTasks.FindAsync(taskId);
            if (task == null)
                return false;

            // Soft delete by marking IsActive as false
            task.IsActive = false;
            task.UpdatedAt = DateTime.UtcNow;

            var auditLog = new AuditLog
            {
                TableName = _context.Model.FindEntityType(typeof(OffboardTask))?.GetTableName(),
                RecordId = task.TaskId.ToString(),
                OldValue = JsonSerializer.Serialize(task, AuditSerializerOptions),
                NewValue = null,
                AuditInfo = $"Deleted Offboard Task",
                EditBy = task.EditedBy ?? 0,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<OffboardTaskDto> GetOffboardTaskByIdAsync(int taskId)
        {
            var task = await _context.OffboardTasks
                .Where(t => t.TaskId == taskId && t.IsActive)
                .Select(t => new OffboardTaskDto
                {
                    TaskId = t.TaskId,
                    OffboardId = t.OffboardId,
                    TaskType = t.TaskType,
                    Description = t.Description,
                    AssignedBy = t.AssignedBy,
                    AssignedTo = t.AssignedTo,
                    DueDate = t.DueDate,
                    IsCompleted = t.IsCompleted,
                    CompletedAt = t.CompletedAt,
                    Remarks = t.Remarks,
                    IsActive = t.IsActive,
                    CreatedBy = t.CreatedBy,
                    CreatedAt = t.CreatedAt,
                    EditedBy = t.EditedBy,
                    UpdatedAt = t.UpdatedAt,
                    AuditId = t.AuditId
                })
                .FirstOrDefaultAsync();

            return task;
        }

        public async Task<IEnumerable<OffboardTaskDto>> GetTasksAsync(int? employeeId = null, long? offboardId = null, bool? status = null)
        {
            var query = _context.OffboardTasks
                .Where(t => t.IsActive);

            if (employeeId.HasValue)
            {
                query = query.Where(t => t.AssignedTo == employeeId);
            }

            if (offboardId.HasValue)
            {
                query = query.Where(t => t.OffboardId == offboardId);
            }

            if (status.HasValue)
            {
                query = query.Where(t => t.IsCompleted == status);
            }

            var tasks = await query
                .Select(t => new OffboardTaskDto
                {
                    TaskId = t.TaskId,
                    OffboardId = t.OffboardId,
                    TaskType = t.TaskType,
                    Description = t.Description,
                    AssignedBy = t.AssignedBy,
                    AssignedTo = t.AssignedTo,
                    DueDate = t.DueDate,
                    IsCompleted = t.IsCompleted,
                    CompletedAt = t.CompletedAt,
                    Remarks = t.Remarks,
                    IsActive = t.IsActive,
                    CreatedBy = t.CreatedBy,
                    CreatedAt = t.CreatedAt,
                    EditedBy = t.EditedBy,
                    UpdatedAt = t.UpdatedAt,
                    AuditId = t.AuditId
                })
                .ToListAsync();

            return tasks;
        }

        public async Task<OffboardTaskDto> UpdateOffboardTaskAsync(OffboardTaskDto taskDto)
        {
            var existingTask = await _context.OffboardTasks.FindAsync(taskDto.TaskId);
            if (existingTask == null)
                return new();

            var oldValue = JsonSerializer.Serialize(existingTask);

            existingTask.OffboardId = taskDto.OffboardId;
            existingTask.TaskType = taskDto.TaskType;
            existingTask.Description = taskDto.Description;
            existingTask.AssignedBy = taskDto.AssignedBy;
            existingTask.AssignedTo = taskDto.AssignedTo;
            existingTask.DueDate = taskDto.DueDate;
            existingTask.IsCompleted = taskDto.IsCompleted;
            existingTask.CompletedAt = taskDto.CompletedAt;
            existingTask.Remarks = taskDto.Remarks;
            existingTask.EditedBy = taskDto.EditedBy;
            existingTask.UpdatedAt = DateTime.UtcNow;

            var auditLog = new AuditLog
            {
                TableName = _context.Model.FindEntityType(typeof(OffboardTask))?.GetTableName(),
                RecordId = existingTask.TaskId.ToString(),
                OldValue = oldValue,
                NewValue = JsonSerializer.Serialize(taskDto, AuditSerializerOptions),
                AuditInfo = $"Updated Offboard Task",
                EditBy = taskDto.EditedBy ?? 0,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            existingTask.AuditId = auditLog.AuditId;
            await _context.SaveChangesAsync();

            return await GetOffboardTaskByIdAsync((int)existingTask.TaskId);
        }
    }
}
