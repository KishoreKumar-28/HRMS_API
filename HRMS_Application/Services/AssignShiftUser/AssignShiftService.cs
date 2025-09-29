using HRMS_Application.Interfaces.AssignShiftUser;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.AssignShiftUser;
using Microsoft.EntityFrameworkCore.Storage;
using System.Text.Json;

namespace HRMS_Application.Services.AssignShiftUser
{
    public class AssignShiftService : IAssignShiftService
    {
        private readonly IAssignShiftRepo _repo;
        private readonly HRMSDbContext _context;

        public AssignShiftService(IAssignShiftRepo repository, HRMSDbContext context)
        {
            _repo = repository ?? throw new ArgumentNullException(nameof(repository));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task AddAssignShift(AssignShiftDto dto, int createdByUserId, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var fromDate = dto.FromDate.Date.ToUniversalTime();
            var toDate = dto.ToDate.Date.ToUniversalTime();

            if (fromDate > toDate)
                throw new ArgumentException("FromDate must be earlier than or equal to ToDate.");

            var existingShifts = await _repo.GetAssignShifts(cancellationToken);

            var datesToAssign = Enumerable.Range(0, (toDate - fromDate).Days + 1)
                                          .Select(offset => fromDate.AddDays(offset));

            foreach (var shiftDate in datesToAssign)
            {
                if (existingShifts.Any(s => s.UserId == dto.UserId && s.ShiftDate.Date == shiftDate.Date && s.IsActive))
                    throw new InvalidOperationException($"Shift already assigned for user on {shiftDate:yyyy-MM-dd}.");

                var shift = new AssignShift
                {
                    UserId = dto.UserId,
                    ShiftId = dto.ShiftId,
                    IsActive = true,
                    CreatedBy = createdByUserId,
                    CreatedAt = DateTime.UtcNow,
                    ShiftDate = shiftDate
                };

                await _repo.AddAssignShift(shift, cancellationToken);

                var log = new AuditLog
                {
                    TableName = "AssignShift",
                    RecordId = shift.AssignShiftId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(shift),
                    AuditInfo = "New Shift Assigned",
                    EditBy = createdByUserId,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync(cancellationToken);

                shift.ReasonId = log.AuditId;
                await _repo.UpdateAssignShift(shift, cancellationToken);
            }
        }

        public async Task BulkUploadAssignShiftsFromExcel(List<AssignShiftDto> dtos, int createdByUserId, CancellationToken cancellationToken = default)
        {
            if (dtos == null || dtos.Count == 0)
                throw new ArgumentException("No data provided for upload.");

            var allShifts = await _repo.GetAssignShifts(cancellationToken);
            var shiftsToAdd = new List<AssignShift>();
            var auditLogs = new List<AuditLog>();

            foreach (var dto in dtos)
            {
                if (dto.UserId <= 0 || dto.ShiftId <= 0 || dto.FromDate == default || dto.ToDate == default)
                    continue;

                var fromDate = dto.FromDate.Date.ToUniversalTime();
                var toDate = dto.ToDate.Date.ToUniversalTime();

                if (fromDate > toDate)
                    continue;

                var dateRange = Enumerable.Range(0, (toDate - fromDate).Days + 1)
                                          .Select(offset => fromDate.AddDays(offset));

                foreach (var date in dateRange)
                {
                    var alreadyAssigned = allShifts.Any(s =>
                        s.UserId == dto.UserId &&
                        s.ShiftDate.Date == date.Date &&
                        s.IsActive);

                    if (alreadyAssigned)
                        continue;

                    var shift = new AssignShift
                    {
                        UserId = dto.UserId,
                        ShiftId = dto.ShiftId,
                        IsActive = true,
                        CreatedBy = createdByUserId,
                        CreatedAt = DateTime.UtcNow,
                        ShiftDate = date
                    };

                    shiftsToAdd.Add(shift);
                }
            }

            if (shiftsToAdd.Count == 0)
                throw new InvalidOperationException("No new valid shifts to assign.");

            await _repo.AddMultipleAssignShifts(shiftsToAdd, cancellationToken);

            foreach (var shift in shiftsToAdd)
            {
                var log = new AuditLog
                {
                    TableName = "AssignShift",
                    RecordId = shift.AssignShiftId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(shift),
                    AuditInfo = "Shift Assigned via Excel Upload",
                    EditBy = createdByUserId,
                    EditedAt = DateTime.UtcNow
                };

                auditLogs.Add(log);
            }

            _context.AuditLogs.AddRange(auditLogs);
            await _context.SaveChangesAsync(cancellationToken);

            for (int i = 0; i < shiftsToAdd.Count; i++)
            {
                shiftsToAdd[i].ReasonId = auditLogs[i].AuditId;
            }

            await _repo.UpdateMultipleAssignShifts(shiftsToAdd, cancellationToken);
        }

        public async Task UpdateAssignShift(UpdateAssignShiftDto dto, int userId, CancellationToken cancellationToken = default)
        {
            var shiftDateUtc = dto.ShiftDate.ToUniversalTime().Date;
            var existingShifts = await _repo.GetAssignShifts(cancellationToken);

            var shift = existingShifts.FirstOrDefault(s =>
                s.UserId == dto.UserId &&
                s.ShiftDate.Date == shiftDateUtc &&
                s.IsActive);

            if (shift == null)
                throw new KeyNotFoundException("No active shift found on this date for the user.");

            var oldValue = JsonSerializer.Serialize(shift);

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
            });

            return result.ToList();
        }

        public async Task DeleteAssignShift(int assignShiftId, int userId, CancellationToken cancellationToken = default)
        {
            var entity = await _repo.GetAssignShiftById(assignShiftId, cancellationToken);
            if (entity == null)
                throw new KeyNotFoundException("Assigned shift not found.");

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
        }
    }
}
