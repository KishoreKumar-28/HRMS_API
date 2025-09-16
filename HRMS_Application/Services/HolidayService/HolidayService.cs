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

        public async Task AddHoliday(HolidaysDto dto, int userId, Guid companyId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(userId, nameof(userId));

            var existing = await _repo.GetByCompanyAsync(companyId, dto.BranchId, dto.Date, ct);
            if (existing.Any())
                throw new InvalidOperationException($"Holiday already exists on {dto.Date:dd-MMM-yyyy}");

            var holiday = new Holiday
            {
                Year = dto.Year,
                HolidayType = dto.HolidayType,
                HolidayName = dto.HolidayName,
                Date = dto.Date,
                CompanyId = companyId,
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
                JsonSerializer.Serialize(holiday, new JsonSerializerOptions { WriteIndented = true }),
                "New Holiday Added",
                userId,
                ct);

            holiday.ReasonId = auditId;
            await _repo.UpdateAsync(holiday, ct);

            AppLogger.Info($"HolidayService.AddHoliday | User={userId} Date={dto.Date}");
        }

        public async Task UpdateHoliday(HolidaysDto dto, int userId, Guid companyId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive((int)dto.HolidayId, nameof(dto.HolidayId));

            var holiday = await _repo.GetByIdAsync((short)dto.HolidayId, ct)
                          ?? throw new KeyNotFoundException($"Holiday with ID {dto.HolidayId} not found.");

            var oldValue = JsonSerializer.Serialize(holiday, new JsonSerializerOptions { WriteIndented = true });

            holiday.Year = dto.Year;
            holiday.HolidayType = dto.HolidayType;
            holiday.HolidayName = dto.HolidayName;
            holiday.Date = dto.Date;
            holiday.CompanyId = companyId;
            holiday.BranchId = dto.BranchId;
            holiday.EditedBy = userId;
            holiday.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(holiday, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.Holiday,
                holiday.HolidayId.ToString(),
                oldValue,
                JsonSerializer.Serialize(holiday, new JsonSerializerOptions { WriteIndented = true }),
                "Holiday Updated",
                userId,
                ct);

            holiday.ReasonId = auditId;
            await _repo.UpdateAsync(holiday, ct);

            AppLogger.Info($"HolidayService.UpdateHoliday | Id={dto.HolidayId} User={userId}");
        }

        public async Task<IEnumerable<HolidaysGetDto>> GetHolidays(string? holidayTypeFilter = null, int? year = null, CancellationToken ct = default)
        {
            var entities = await _repo.GetAllAsync(holidayTypeFilter, year, ct);

           
            return entities.Select(h => new HolidaysGetDto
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
                CreatedByName = h.CreatedByNavigation.UserName,
                EditedByName = h.EditedByNavigation.UserName,
            });
        }

        public async Task DeleteHolidays(short holidayId, int userId, Guid companyId, CancellationToken ct = default)
        {
            Guard.Positive(holidayId, nameof(holidayId));

            var holiday = await _repo.GetByIdAsync(holidayId, ct)
                          ?? throw new KeyNotFoundException($"Holiday with ID {holidayId} not found.");

            var oldValue = JsonSerializer.Serialize(holiday, new JsonSerializerOptions { WriteIndented = true });

            holiday.IsActive = false;
            holiday.EditedBy = userId;
            holiday.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(holiday, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.Holiday,
                holiday.HolidayId.ToString(),
                oldValue,
                JsonSerializer.Serialize(holiday, new JsonSerializerOptions { WriteIndented = true }),
                "Holiday Deleted",
                userId,
                ct);

            holiday.ReasonId = auditId;
            await _repo.UpdateAsync(holiday, ct);

            AppLogger.Warn($"HolidayService.DeleteHolidays | Id={holidayId} User={userId}");
        }
    }
}
