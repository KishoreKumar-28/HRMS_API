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
        Task AddHoliday(HolidaysDto dto, int userId, CancellationToken cancellationToken = default);
        Task UpdateHoliday(HolidaysDto dto, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<HolidaysGetDto>> GetHolidays(string? holidayTypeFilter = null, int? year = null, CancellationToken cancellationToken = default);
        Task DeleteHolidays(short holidayId, int userId, CancellationToken cancellationToken = default);
    }
}
