using HRMS_Application.Interfaces.AssignShift;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.AssignShift;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Text.Json;

namespace HRMS_Application.Services.AssignShift
{
    public class AssignShiftService : IAssignShiftService
    {
        private readonly IAssignShiftRepo _repo;
        private readonly HRMSDbContext _context;

        public AssignShiftService(IAssignShiftRepo repository, HRMSDbContext context)
        {
            _repo = repository;
            _context = context;
        }

        public async Task AddAssignShift(AssignShiftDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.EffectiveTo < dto.EffectiveFrom)
                throw new ArgumentException("Effective To cannot be earlier than Effective From.");

            var isInMemory = _context.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory";
            IDbContextTransaction? transaction = null;
            if (!isInMemory)
            {
                transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            }

            var shifts = new List<HRMS_Domain.Models.Entity.AssignShift>();

            for (var date = dto.EffectiveFrom.Date; date <= dto.EffectiveTo.Date; date = date.AddDays(1))
            {
                var shift = new HRMS_Domain.Models.Entity.AssignShift
                {
                    UserId = dto.UserId,
                    ShiftId = dto.ShiftId,
                    IsActive = true,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow,
                    ShiftDate = date
                };

                await _repo.AddAssignShift(shift, cancellationToken);
                shifts.Add(shift);

                AppLogger.Info($"[Service] ADD AssignShiftId={shift.AssignShiftId}, User={dto.UserId}, ShiftId={dto.ShiftId}, CreatedBy={userId}, Date={date:yyyy-MM-dd}");
            }

            foreach (var shift in shifts)
            {
                var newValue = JsonSerializer.Serialize(shift);
                var log = new AuditLog
                {
                    TableName = "AssignShift",
                    RecordId = shift.AssignShiftId.ToString(),
                    OldValue = null,
                    NewValue = newValue,
                    AuditInfo = "New Shift Assigned",
                    EditBy = userId,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync(cancellationToken);

                shift.ReasonId = log.AuditId;
                await _repo.UpdateAssignShift(shift, cancellationToken);

                AppLogger.Info($"[Service] AUDIT LogId={log.AuditId}, AssignShiftId={shift.AssignShiftId}, Action=CREATE");
            }

            if (transaction != null)
            {
                await transaction.CommitAsync(cancellationToken);
            }
        }

        public async Task UpdateAssignShift(UpdateAssignShiftDto dto, int userId, CancellationToken cancellationToken = default)
        {
            var existingShifts = await _repo.GetAssignShifts(cancellationToken);

            // Filter by UserId and ShiftDate range
            var shiftsToUpdate = existingShifts
                .Where(s => s.UserId == dto.UserId &&
                            s.ShiftDate.Date >= dto.EffectiveFrom.Date &&
                            s.ShiftDate.Date <= dto.EffectiveTo.Date)
                .ToList();

            if (!shiftsToUpdate.Any())
                throw new KeyNotFoundException("No active shifts found in this range.");

            foreach (var shift in shiftsToUpdate)
            {
                var oldValue = JsonSerializer.Serialize(shift);

                // Update only ShiftId, EditedBy, EditedAt
                shift.ShiftId = dto.ShiftId;
                shift.EditedBy = userId;
                shift.EditedAt = DateTime.UtcNow;

                var newValue = JsonSerializer.Serialize(shift);

                var log = new AuditLog
                {
                    TableName = "AssignShift",
                    RecordId = shift.AssignShiftId.ToString(),
                    OldValue = oldValue,
                    NewValue = newValue,
                    AuditInfo = "Shift updated",
                    EditBy = userId,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync(cancellationToken);

                shift.ReasonId = log.AuditId;
                await _repo.UpdateAssignShift(shift, cancellationToken);

                AppLogger.Info($"[Service] UPDATE AssignShiftId={shift.AssignShiftId}, User={dto.UserId}, NewShiftId={dto.ShiftId}, EditedBy={userId}, LogId={log.AuditId}");
            }
        }

        public async Task<IEnumerable<AssignShiftDto>> GetAssignShifts(int? assignShiftId = null, CancellationToken cancellationToken = default)
        {
            var entities = await _repo.GetAssignShifts(cancellationToken);

            if (assignShiftId.HasValue)
                entities = entities.Where(x => x.AssignShiftId == assignShiftId.Value);

            var result = entities.Select(a => new AssignShiftDto
            {
                AssignShiftId = a.AssignShiftId,
                UserId = a.UserId,
                ShiftId = a.ShiftId,
                IsActive = a.IsActive,
                CreatedBy = a.CreatedBy,
                EditedBy = a.EditedBy,
                CreatedAt = a.CreatedAt,
                EditedAt = a.EditedAt,
                ReasonId = a.ReasonId,
                EffectiveFrom = a.ShiftDate,  // Only ShiftDate is relevant here
                EffectiveTo = a.ShiftDate     // Setting EffectiveTo same as ShiftDate for consistency
            });

            AppLogger.Info($"[Service] GET AssignShifts Count={result.Count()}, FilterId={assignShiftId}");

            return result;
        }

        public async Task DeleteAssignShift(int assignShiftId, int userId, CancellationToken cancellationToken = default)
        {
            var entity = await _repo.GetAssignShiftById(assignShiftId, cancellationToken);
            if (entity == null) throw new KeyNotFoundException("Assigned shift not found.");

            var oldValue = JsonSerializer.Serialize(entity);
            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(entity);

            var log = new AuditLog
            {
                TableName = "AssignShift",
                RecordId = entity.AssignShiftId.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = "Assigned Shift Deleted (Soft Delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync(cancellationToken);

            entity.ReasonId = log.AuditId;
            await _repo.UpdateAssignShift(entity, cancellationToken);

            AppLogger.Info($"[Service] DELETE AssignShiftId={assignShiftId}, User={entity.UserId}, DeletedBy={userId}, LogId={log.AuditId}");
        }
    }
}
