using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    public class EmployeeOffboardingRepository : IEmployeeOffboardingRepository
    {
        private readonly HRMSDbContext _context;

        public EmployeeOffboardingRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<EmployeeOffboardDto?> GetByIdAsync(long offboardId) =>
            await _context.EmployeeOffboards
                .Where(o => o.OffboardId == offboardId)
                .Select(o => new EmployeeOffboardDto { /* map properties here */ })
                .FirstOrDefaultAsync();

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

        public async Task UpdateAsync(EmployeeOffboardDto entity)
        {
            var offboard = await _context.EmployeeOffboards.FindAsync(entity.OffboardId);
            if (offboard != null)
            {

                offboard.EmpId = entity.EmpId;
                offboard.OffboardingStatus = entity.OffboardingStatus;
                offboard.UpdatedAt = DateTime.Now;
            }

            _context.EmployeeOffboards.Update(offboard!);
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
