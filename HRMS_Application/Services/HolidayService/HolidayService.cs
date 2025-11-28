using HRMS_Application.Interfaces.HolidayService;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Holidays;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.HolidayRepository;
using HRMS_Infrastructure.Interfaces.Audit;
using System.Text.Json;

namespace HRMS_Application.Services.HolidayService
{
    public sealed class HolidayService : IHolidayService
    {
        private readonly IHolidayRepository _repo;
        private readonly IAuditRepository _audit;

        public HolidayService(IHolidayRepository repo, IAuditRepository audit)
        {
            _repo = repo;
            _audit = audit;
        }

        public async Task AddHoliday(HolidaysDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(userId, nameof(userId));

            if (await _repo.ExistsByDateAsync(dto.CompanyId, dto.BranchId, dto.Date, null, ct))
                throw new InvalidOperationException($"Holiday already exists on {dto.Date:dd-MMM-yyyy}");

            if (await _repo.ExistsByNameYearAsync(
                dto.CompanyId,
                dto.BranchId,
                dto.HolidayName.Trim().ToLower(),
                dto.Year,
                null,
                ct))
            {
                throw new InvalidOperationException(
                    $"Holiday name '{dto.HolidayName}' already exists for year {dto.Year}.");
            }

            var holiday = new Holiday
            {
                Year = dto.Year,
                HolidayType = dto.HolidayType,
                HolidayName = dto.HolidayName,
                Date = dto.Date,
                CompanyId = dto.CompanyId,
                BranchId = dto.BranchId,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.AddAsync(holiday, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.Holiday,
                holiday.HolidayId.ToString(),
                null,
                holiday,
                "New Holiday Added",
                userId,
                ct);

            holiday.ReasonId = auditId;
            await _repo.UpdateAsync(holiday, ct);

            AppLogger.Info($"HolidayService.AddHoliday | User={userId} Date={dto.Date}");
        }

        public async Task UpdateHoliday(HolidaysDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive((int)dto.HolidayId, nameof(dto.HolidayId));

            var holiday = await _repo.GetByIdAsync((short)dto.HolidayId, ct)
                          ?? throw new KeyNotFoundException($"Holiday with ID {dto.HolidayId} not found.");

            if (await _repo.ExistsByDateAsync(
                dto.CompanyId,
                dto.BranchId,
                dto.Date,
                dto.HolidayId,
                ct))
            {
                throw new InvalidOperationException($"Holiday already exists on {dto.Date:dd-MMM-yyyy}");
            }

            if (await _repo.ExistsByNameYearAsync(
                dto.CompanyId,
                dto.BranchId,
                dto.HolidayName.Trim().ToLower(),
                dto.Year,
                dto.HolidayId,
                ct))
            {
                throw new InvalidOperationException(
                    $"Holiday name '{dto.HolidayName}' already exists for year {dto.Year}.");
            }

            var oldValue = holiday;

            holiday.Year = dto.Year;
            holiday.HolidayType = dto.HolidayType;
            holiday.HolidayName = dto.HolidayName;
            holiday.Date = dto.Date;
            holiday.CompanyId = dto.CompanyId;
            holiday.BranchId = dto.BranchId;
            holiday.EditedBy = userId;
            holiday.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(holiday, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.Holiday,
                holiday.HolidayId.ToString(),
                oldValue,
                holiday,
                "Holiday Updated",
                userId,
                ct);

            holiday.ReasonId = auditId;
            await _repo.UpdateAsync(holiday, ct);

            AppLogger.Info($"HolidayService.UpdateHoliday | Id={dto.HolidayId} User={userId}");
        }

        public async Task<IEnumerable<HolidaysGetDto>> GetHolidays(Guid companyId, short branchId, string? holidayTypeFilter = null, int? year = null, string? fromDate = null, string? toDate = null, CancellationToken ct = default)
        {

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid companyId.");

            if (branchId <= 0)
                throw new ArgumentException("Invalid branchId.");

            var entities = await _repo.GetAllByCompanyAndBranchAsync(companyId, branchId, holidayTypeFilter, year, fromDate, toDate, ct);


            var holidayDtos =  entities.Select(h => new HolidaysGetDto
            {
                HolidayId = h.HolidayId,
                Year = h.Year,
                HolidayType = h.HolidayType,
                HolidayName = h.HolidayName,
                Date = h.Date,
                CompanyId = h.CompanyId,
                BranchId = h.BranchId,
                CreatedAt = h.CreatedAt,
                EditedAt = h.EditedAt,                               
            });

            var orderedHolidays = holidayDtos
                .OrderBy(h => h.Date.Month)  
                .ThenBy(h => h.Date.Day)    
                .ToList();

            return orderedHolidays;
        }

        public async Task DeleteHolidays(short holidayId, int userId, Guid companyId, short branchId, CancellationToken ct = default)
        {
            Guard.Positive(holidayId, nameof(holidayId));

            var holiday = await _repo.GetByIdAsync(holidayId, ct)
                          ?? throw new KeyNotFoundException($"Holiday with ID {holidayId} not found.");

            var oldValue = holiday;

            holiday.IsActive = false;
            holiday.EditedBy = userId;
            holiday.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(holiday, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.Holiday,
                holiday.HolidayId.ToString(),
                oldValue,
                holiday,
                "Holiday Deleted",
                userId,
                ct);

            holiday.ReasonId = auditId;
            await _repo.UpdateAsync(holiday, ct);

            AppLogger.Warn($"HolidayService.DeleteHolidays | Id={holidayId} User={userId}");
        }

        public async Task<IEnumerable<HolidaysGetDto>> GetUpcomingHolidaysAsync(
            Guid companyId,
            short branchId,
            int? year = null,
            CancellationToken ct = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid companyId.");

            if (branchId <= 0)
                throw new ArgumentException("Invalid branchId.");

            var today = DateTime.UtcNow.Date;
            var selectedYear = year ?? today.Year; // Default to current year if not passed

            // Fetch holidays for the selected year from repository
            var entities = await _repo.GetAllByCompanyAndBranchAsync(
                companyId,
                branchId,
                holidayTypeFilter: null,
                year: selectedYear, null, null,
                ct);

            if (entities == null || !entities.Any())
                return Enumerable.Empty<HolidaysGetDto>();

            // Filter only upcoming holidays
            var upcoming = entities
                .Where(h =>
                    // If it's current year → only future holidays from today
                    (selectedYear == today.Year && h.Date >= DateOnly.FromDateTime(today))
                    // If it's a future year → list all holidays for that year
                    || (selectedYear > today.Year))
                .OrderBy(h => h.Date)
                .ToList();

            // Map to DTOs
            var holidayDtos = upcoming.Select(h => new HolidaysGetDto
            {
                HolidayId = h.HolidayId,
                Year = h.Year,
                HolidayType = h.HolidayType,
                HolidayName = h.HolidayName,
                Date = h.Date,
                CompanyId = h.CompanyId,
                BranchId = h.BranchId,
                CreatedAt = h.CreatedAt,
                EditedAt = h.EditedAt
            });

            return holidayDtos;
        }
        
    }
}
