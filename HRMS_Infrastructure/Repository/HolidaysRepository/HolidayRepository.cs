using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.HolidayRepository;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;

namespace HRMS_Infrastructure.Repository.HolidaysRepository
{
    public sealed class HolidayRepository : IHolidayRepository
    {
        private readonly HRMSDbContext _db;
        public HolidayRepository(HRMSDbContext db) => _db = db;

        public async Task<Holiday?> GetByIdAsync(short holidayId, CancellationToken ct = default)
            => await _db.Holidays.FirstOrDefaultAsync(h => h.HolidayId == holidayId && h.IsActive == true, ct);

        public async Task<IEnumerable<Holiday>> GetByCompanyAsync(Guid companyId, int? branchId = null, DateOnly? date = null, CancellationToken ct = default)
        {
            var query = _db.Holidays.Where(h => h.CompanyId == companyId && h.IsActive == true);
            if (branchId.HasValue) query = query.Where(h => h.BranchId == branchId.Value);
            if (date.HasValue) query = query.Where(h => h.Date == date.Value);
            return await query.ToListAsync(ct);
        }

        public async Task<IEnumerable<Holiday>> GetAllAsync(string? holidayTypeFilter = null, int? year = null, CancellationToken ct = default)
        {
            //var query = _db.Holidays.Where(h => h.IsActive == true);

            var query = _db.Holidays.Include(h => h.CreatedByNavigation).Include(h => h.EditedByNavigation).Where(h => h.IsActive == true);
            if (!string.IsNullOrEmpty(holidayTypeFilter)) query = query.Where(h => h.HolidayType == holidayTypeFilter);
            if (year.HasValue) query = query.Where(h => h.Year == year.Value);
            return await query.ToListAsync(ct);
        }

        public async Task AddAsync(Holiday entity, CancellationToken ct = default)
        {
            _db.Holidays.Add(entity);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<Holiday>> GetAllByCompanyAndBranchAsync(
    Guid companyId,
    short branchId,
    string? holidayTypeFilter = null,
    int? year = null,
    string? fromDate = null,
    string? toDate = null,
    CancellationToken ct = default)
        {
            var query = _db.Holidays
                .Include(h => h.CreatedByNavigation)
                .Include(h => h.EditedByNavigation)
                .Where(h => h.IsActive == true &&
                            h.CompanyId == companyId &&
                            h.BranchId == branchId);

            if (!string.IsNullOrEmpty(holidayTypeFilter))
                query = query.Where(h => h.HolidayType.ToLower() == holidayTypeFilter.ToLower());

            if (year.HasValue)
                query = query.Where(h => h.Year == year.Value);

            if (!string.IsNullOrWhiteSpace(fromDate) && DateTime.TryParse(fromDate, out var from))
            {
                var fromDateOnly = DateOnly.FromDateTime(from);
                query = query.Where(h => h.Date >= fromDateOnly);
            }

            if (!string.IsNullOrWhiteSpace(toDate) && DateTime.TryParse(toDate, out var to))
            {
                var toDateOnly = DateOnly.FromDateTime(to);
                query = query.Where(h => h.Date <= toDateOnly);
            }

            return await query
                .OrderBy(h => h.Date)
                .ToListAsync(ct);
        }

        public async Task UpdateAsync(Holiday entity, CancellationToken ct = default)
        {
            _db.Holidays.Update(entity);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<Status?> GetStatusByActionAsync(string action, CancellationToken ct = default)
        {
            return await _db.Statuses
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StatusAction == action && s.IsActive, ct);
        }

        public async Task<bool> ExistsByDateAsync(Guid companyId, short branchId, DateOnly date, short? excludeHolidayId = null, CancellationToken ct = default)
        {
            return await _db.Holidays
                .AnyAsync(h =>
                h.CompanyId == companyId &&
                h.BranchId == branchId &&
                h.Date == date &&
                h.IsActive == true &&
                (!excludeHolidayId.HasValue || h.HolidayId != excludeHolidayId.Value),
                ct);
        }

        public async Task<bool> ExistsByNameYearAsync(Guid companyId, short branchId, string name, int year, short? excludeHolidayId = null, CancellationToken ct = default)
        {
            return await _db.Holidays
                .AnyAsync(h =>
                h.CompanyId == companyId &&
                h.BranchId == branchId &&
                h.Year == year &&
                h.HolidayName.ToLower() == name &&
                h.IsActive == true &&
                (!excludeHolidayId.HasValue || h.HolidayId != excludeHolidayId.Value),
                ct);
        }
    }
}
