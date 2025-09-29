using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.AssignShiftUser;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.AssignShiftRepository
{
    public class AssignShiftRepository : IAssignShiftRepo
    {
        private readonly HRMSDbContext _context;

        public AssignShiftRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddAssignShift(AssignShift entity, CancellationToken cancellationToken = default)
        {
            await _context.AssignShifts.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAssignShift(AssignShift entity, CancellationToken cancellationToken = default)
        {
            _context.AssignShifts.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<AssignShift?> GetAssignShiftById(int assignShiftId, CancellationToken cancellationToken = default)
        {
            return await _context.AssignShifts.FirstOrDefaultAsync(a => a.AssignShiftId == assignShiftId, cancellationToken);
        }

        public async Task<IEnumerable<AssignShift>> GetAssignShifts(CancellationToken cancellationToken = default)
        {
            return await _context.AssignShifts
                .Where(a => a.IsActive)
                .ToListAsync(cancellationToken);
        }

        public async Task DeleteAssignShift(AssignShift entity, CancellationToken cancellationToken = default)
        {
            entity.IsActive = false;
            _context.AssignShifts.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task AddMultipleAssignShifts(IEnumerable<AssignShift> shifts, CancellationToken cancellationToken = default)
        {
            await _context.AssignShifts.AddRangeAsync(shifts, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateMultipleAssignShifts(IEnumerable<AssignShift> shifts, CancellationToken cancellationToken = default)
        {
            _context.AssignShifts.UpdateRange(shifts);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
