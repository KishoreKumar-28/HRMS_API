using HRMS_Domain.Models.DTOs.Holidays;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.HolidayRepository
{
    public interface IHolidayRepository
    {
        // HR use
        Task AddHoliday(HolidaysDto dto, int userId, CancellationToken cancellationToken = default);
        // HR use
        Task UpdateHoliday(HolidaysDto dto, int userId, CancellationToken cancellationToken = default);
        // list by all employees
        Task<IEnumerable<HolidaysGetDto>> GetHolidays(string? holidayTypeFilter = null, int? year = null, CancellationToken cancellationToken = default);
        Task DeleteHolidays(int holidayId, int userId, CancellationToken cancellationToken = default);
    }
}
