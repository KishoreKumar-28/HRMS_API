using HRMS_Application.Interfaces.HolidayService;
using HRMS_Domain.Models.DTOs.Holidays;
using HRMS_Infrastructure.Interfaces.HolidayRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.HolidayService
{
    public class HolidayService : IHolidayService
    {
        private readonly IHolidayRepository _repository;

        public HolidayService(IHolidayRepository repository)
        {
            _repository = repository;
        }

        public async Task AddHoliday(HolidaysDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if(dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "Holiday data cannot be null.");
            }
            await _repository.AddHoliday(dto, userId, cancellationToken);
        }

        public async Task UpdateHoliday(HolidaysDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if(dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "Holiday data cannot be null.");
            }
            await _repository.UpdateHoliday(dto, userId, cancellationToken);
        }

        public async Task<IEnumerable<HolidaysGetDto>> GetHolidays(string? holidayTypeFilter = null, int? year = null, CancellationToken cancellationToken = default)
        {
            return await _repository.GetHolidays(holidayTypeFilter, year, cancellationToken);
        }

        public async Task DeleteHolidays(int holidayId, int userId, CancellationToken cancellationToken = default)
        {
            if (holidayId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(holidayId), "Holiday ID must be a positive integer.");
            }
            await _repository.DeleteHolidays(holidayId, userId, cancellationToken);
        }
    }
}
