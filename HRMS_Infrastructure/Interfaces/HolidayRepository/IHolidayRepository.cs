using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.HolidayRepository
{
    public interface IHolidayRepository
    {
        Task<Holiday?> GetByIdAsync(short holidayId, CancellationToken ct = default);
        Task<IEnumerable<Holiday>> GetByCompanyAsync(Guid companyId, int? branchId = null, DateOnly? date = null, CancellationToken ct = default);
        Task<IEnumerable<Holiday>> GetAllAsync(string? holidayTypeFilter = null, int? year = null, CancellationToken ct = default);
        Task AddAsync(Holiday entity, CancellationToken ct = default);
        Task UpdateAsync(Holiday entity, CancellationToken ct = default);
        Task<IEnumerable<Holiday>> GetAllByCompanyAndBranchAsync(
    Guid companyId,
    short branchId,
    string? holidayTypeFilter = null,
    int? year = null,
    string? fromDate = null,
    string? toDate = null,
    CancellationToken ct = default);
        Task<Status?> GetStatusByActionAsync(string action, CancellationToken ct = default);
        Task<bool> ExistsByDateAsync(Guid companyId, short branchId, DateOnly date, short? excludeHolidayId = null, CancellationToken ct = default);
        Task<bool> ExistsByNameYearAsync(Guid companyId, short branchId, string name, int year, short? excludeHolidayId = null, CancellationToken ct = default);
    }
}
