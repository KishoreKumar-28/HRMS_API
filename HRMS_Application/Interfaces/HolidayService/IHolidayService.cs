using HRMS_Domain.Models.DTOs.Holidays;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.HolidayService
{
    public interface IHolidayService
    {
        // HR use
        Task AddHoliday(HolidaysDto dto, int userId, CancellationToken ct = default);
        Task UpdateHoliday(HolidaysDto dto, int userId, CancellationToken ct = default);
        Task<IEnumerable<HolidaysGetDto>> GetHolidays(Guid companyId, short branchId, string? holidayTypeFilter = null, int? year = null, string? fromDate = null, string? toDate = null, CancellationToken ct = default);
        Task DeleteHolidays(short holidayId, int userId, Guid companyId, short branchId, CancellationToken ct = default);
        Task<IEnumerable<HolidaysGetDto>> GetUpcomingHolidaysAsync(
            Guid companyId,
            short branchId,
            int? year = null,
            CancellationToken ct = default);
    }
}
