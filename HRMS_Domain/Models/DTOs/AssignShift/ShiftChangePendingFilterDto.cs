using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.AssignShift
{
    public sealed class ShiftChangePendingFilterDto
    {
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 10;

        public string? Search { get; init; }

        public DateOnly? FromDate { get; init; }
        public DateOnly? ToDate { get; init; }

        public int? UserId { get; init; }
        public int? CurrentShiftId { get; init; }
        public int? RequestedShiftId { get; init; }
    }

}
