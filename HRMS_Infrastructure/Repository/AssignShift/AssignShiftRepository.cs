using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.AssignShift;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.AssignShiftRepository
{
    public class AssignShiftRepository : IAssignShiftRepo
    {
        private readonly HRMSDbContext _context;

        public AssignShiftRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddAssignShift(AssignShiftDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var shifts = new List<AssignShift>();

            for (var date = dto.EffectiveFrom.Date; date <= dto.EffectiveTo.Date; date = date.AddDays(1))
            {
                var assignShift = new AssignShift
                {
                    UserId = dto.UserId,
                    ShiftId = dto.ShiftId,
                    IsActive = true,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow,
                    EffectiveFrom = date,
                    EffectiveTo = date
                };

                shifts.Add(assignShift);
            }

            await _context.AssignShifts.AddRangeAsync(shifts, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            foreach (var shift in shifts)
            {
                var newValueJson = JsonSerializer.Serialize(shift);

                var reason = new Reason
                {
                    TableName = "AssignShift",
                    RecordId = shift.AssignShiftId,
                    OldValue = null,
                    NewValue = newValueJson,
                    ReasonText = "New Shift Assigned",
                    EditBy = userId,
                    EditedAt = DateTime.UtcNow
                };

                _context.Reasons.Add(reason);
                await _context.SaveChangesAsync(cancellationToken);

                shift.ReasonId = reason.ReasonId;
                _context.AssignShifts.Update(shift);
                await _context.SaveChangesAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task UpdateAssignShift(UpdateAssignShiftDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            // Get all records for each day inside the range
            var existingShifts = await _context.AssignShifts
                .Where(s => s.UserId == dto.UserId
                         && s.IsActive
                         && s.EffectiveFrom >= dto.EffectiveFrom
                         && s.EffectiveFrom <= dto.EffectiveTo) // ✅ FIXED
                .ToListAsync(cancellationToken);

            if (!existingShifts.Any())
                throw new KeyNotFoundException(
                    $"No active shifts found for UserId {dto.UserId} between {dto.EffectiveFrom:dd-MM-yyyy} and {dto.EffectiveTo:dd-MM-yyyy}.");

            foreach (var shift in existingShifts)
            {
                var oldValue = JsonSerializer.Serialize(shift);

                shift.ShiftId = dto.ShiftId;
                shift.EditedBy = userId;
                shift.EditedAt = DateTime.UtcNow;

                var newValue = JsonSerializer.Serialize(shift);

                var reason = new Reason
                {
                    TableName = "AssignShift",
                    RecordId = shift.AssignShiftId,
                    OldValue = oldValue,
                    NewValue = newValue,
                    ReasonText = $"Shift updated to {dto.ShiftId} for User {dto.UserId}",
                    EditBy = userId,
                    EditedAt = DateTime.UtcNow
                };

                _context.Reasons.Add(reason);
                await _context.SaveChangesAsync(cancellationToken); // get ReasonId

                shift.ReasonId = reason.ReasonId;

                _context.AssignShifts.Update(shift);
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<AssignShiftDto>> GetAssignShifts(
        int? assignShiftId = null,
        CancellationToken cancellationToken = default)
        {
            IQueryable<AssignShift> query = _context.AssignShifts
                .Where(a => a.IsActive == true);

            if (assignShiftId.HasValue)
                query = query.Where(a => a.AssignShiftId == assignShiftId.Value);

            return await query
                .Select(a => new AssignShiftDto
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
                    EffectiveFrom = a.EffectiveFrom,
                    EffectiveTo = a.EffectiveTo
                })
                .ToListAsync(cancellationToken);
        }


        public async Task DeleteAssignShift(int assignShiftId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var assignShift = await _context.AssignShifts
                .FirstOrDefaultAsync(a => a.AssignShiftId == assignShiftId && a.IsActive == true, cancellationToken);

            if (assignShift == null)
                throw new KeyNotFoundException("Assigned shift not found.");

            var oldValue = JsonSerializer.Serialize(assignShift);

            assignShift.IsActive = false;
            assignShift.EditedBy = userId;
            assignShift.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var newValue = JsonSerializer.Serialize(assignShift);

            var reason = new Reason
            {
                TableName = "AssignShift",
                RecordId = assignShift.AssignShiftId,
                OldValue = oldValue,
                NewValue = newValue,
                ReasonText = "Assigned Shift Deleted (Soft Delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);

            assignShift.ReasonId = reason.ReasonId;
            _context.AssignShifts.Update(assignShift);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
    }
}
