using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Intervals
{
    public class IntervalsProjectUserDto
    {
        public string ProjectName { get; set; } = string.Empty;
        public int UserCount { get; set; }
    }
}
