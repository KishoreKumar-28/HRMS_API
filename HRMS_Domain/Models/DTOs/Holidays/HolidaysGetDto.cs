using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Holidays
{
    public class HolidaysGetDto
    {
        public short HolidayId { get; set; }
        public int Year { get; set; }
        public string HolidayType { get; set; }
        public string HolidayName { get; set; }
        public DateOnly Date { get; set; }
        public short CompanyId { get; set; }
        public short? BranchId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public string CreatedByName { get; set; }
        public string? EditedByName { get; set; }
    }
}
