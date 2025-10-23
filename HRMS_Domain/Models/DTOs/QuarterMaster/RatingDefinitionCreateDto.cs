using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterMaster
{
    public class RatingDefinitionCreateDto
    {
        public string RatingName { get; set; } = string.Empty;
        public short Score { get; set; }
        public string? Description { get; set; }
    }
}
