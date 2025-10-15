using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.AssignShiftUser;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.AssignShiftRepository
{
    public class AssignShiftRepository : IAssignShiftRepo
    {
        private readonly HRMSDbContext _context;
        private readonly CurrentUserAccessor _userAccessor;

        public AssignShiftRepository(HRMSDbContext context, CurrentUserAccessor userAccessor)
        {
            _context = context;
            _userAccessor = userAccessor ?? throw new ArgumentNullException(nameof(userAccessor));
        }

        public async Task<bool> IsShiftAlreadyAssignedAsync(int userId, DateOnly shiftDate, CancellationToken cancellationToken = default)
        {
            return await _context.AssignShifts
                .AnyAsync(s => s.UserId == userId && s.IsActive && s.ShiftDate == shiftDate, cancellationToken);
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

        public async Task<(IEnumerable<AssignShiftResponseDto> Data, int TotalCount)> GetAssignShiftsAsync(
         int? assignShiftId = null,
         string? searchTerm = null,
         int? employeeId = null,
         DateTime? fromDate = null,
         DateTime? toDate = null,
         int pageNumber = 1,
         int pageSize = 10,
         CancellationToken cancellationToken = default)
        {
            var query = _context.AssignShifts
                .Include(x => x.User)
                .Include(x => x.Shift)
                .Where(x => x.IsActive &&
                            x.CompanyId == _userAccessor.CompanyId() &&
                            x.BranchId == _userAccessor.BranchId());

            if (assignShiftId.HasValue)
                query = query.Where(x => x.AssignShiftId == assignShiftId.Value);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var loweredTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.User.UserName.ToLower().Contains(loweredTerm) ||
                    x.User.EmployeeCode.ToLower().Contains(loweredTerm) ||
                    x.Shift.ShiftName.ToLower().Contains(loweredTerm));
            }

            if (employeeId.HasValue)
                query = query.Where(x => x.User.UserId == employeeId.Value);

            if (fromDate.HasValue)
                query = query.Where(x => x.ShiftDate >= DateOnly.FromDateTime(fromDate.Value));

            if (toDate.HasValue)
                query = query.Where(x => x.ShiftDate <= DateOnly.FromDateTime(toDate.Value));


            var totalCount = await query.CountAsync(cancellationToken);

            var entities = await query
                .OrderBy(x => x.AssignShiftId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var data = entities.Select(a => new AssignShiftResponseDto
            {
                AssignShiftId = a.AssignShiftId,
                UserId = a.UserId,
                ShiftId = a.ShiftId,
                FromDate = a.ShiftDate,
                ToDate = a.ShiftDate,
                ShiftName = a.Shift?.ShiftName,
                EmployeeCode = a.User.EmployeeCode,
                EmployeeName = a.User.UserName
            }).ToList();

            return (data, totalCount);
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
