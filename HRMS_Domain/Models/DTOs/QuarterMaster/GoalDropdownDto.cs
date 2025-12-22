using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterMaster
{
    public class GoalDropdownDto
    {
        public int Qid { get; set; }
        public string GoalTitle { get; set; } = string.Empty;       
        public string YearRange { get; set; } = string.Empty;
    }

    public class ReviewDropdownDto
    {
        public int Qid { get; set; }
        public string ReviewTitle { get; set; } = string.Empty;
        public string YearRange { get; set; } = string.Empty;
    }
}
