using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Masters
{
    public class ShiftDto
    {
        public int ShiftId { get; set; }
        public int ShiftTypeId { get; set; }
        public string ShiftTypeName { get; set; } = null!;
        public string ShiftCode { get; set; } = null!;
        public string ShiftName { get; set; } = null!;
        public decimal StartTime { get; set; }
        public decimal EndTime { get; set; }
        public bool CrossMidnight { get; set; }
        public short BreakMinutes { get; set; }
        public short GraceInMinutes { get; set; }
        public short GraceOutMinutes { get; set; }
        public decimal MinHours { get; set; }
        public decimal MaxHours { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
    }

    public class ShiftInDto
    {
        public string ShiftCode { get; set; } = null!;
        public int ShiftTypeId { get; set; }
        public string ShiftName { get; set; } = null!;
        public decimal StartTime { get; set; }
        public decimal EndTime { get; set; }
        public bool CrossMidnight { get; set; }
        public short BreakMinutes { get; set; }
        public short GraceInMinutes { get; set; }
        public short GraceOutMinutes { get; set; }
        public decimal MinHours { get; set; }
        public decimal MaxHours { get; set; }
    }

    public class ShiftUpdateDto : ShiftInDto
    {
        public short ShiftId { get; set; }
        public string? ReasonToEdit { get; set; }
    }
}
