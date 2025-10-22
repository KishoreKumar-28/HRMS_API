using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterMaster
{
    public class RatingDefinitionGetDto
    {
        public short RatingId { get; set; }
        public string RatingName { get; set; } = string.Empty;
        public short Score { get; set; }
        public string? Description { get; set; }
        public bool? IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
    }
}
