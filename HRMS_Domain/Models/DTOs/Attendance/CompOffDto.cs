using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public record CompOffDto(
       long CompOffId,
       int UserId,
       DateOnly WorkDate,
       decimal WorkedHours,
       decimal RequiredHours,
       int StatusId,
       string? Remarks,
       int? ApprovedBy,
       DateTime? ApprovedAt,
       DateOnly? ExpiryDate,
       bool IsActive
   );
    public record CompOffReviewDto(
       long CompOffId,
       bool Approve,
       string? Remarks
   );
}
