using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Holidays
{
    public class HolidaysDto
    {
        public short? HolidayId { get; set; }
        public int Year { get; set; }
        public string HolidayType { get; set; } = null!;

        public string HolidayName { get; set; } = null!;
        public DateOnly Date { get; set; }
        public short CompanyId { get; set; }
        public short? BranchId { get; set; }
    }
}
