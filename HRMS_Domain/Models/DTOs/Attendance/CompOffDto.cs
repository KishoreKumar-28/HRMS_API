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
    public sealed record CompOffDetailsDto(
        long CompOffId,
        int UserId,
        string EmployeeCode,
        string EmployeeName,
        DateOnly WorkDate,
        string Shift,
        decimal WorkedHours,
        decimal RequiredHours,
        int StatusId,
        string StatusName,
        string? Remarks,
        int? ApprovedBy,
        DateTime? ApprovedAt,
        DateOnly? ExpiryDate,
        bool IsActive,
        bool? IsRead
    );
    public sealed class CompOffFilterDto
    {
        public string? Search { get; set; }       
        public string? Status { get; set; }
        public DateTime? FromDate { get; set; }   
        public DateTime? ToDate { get; set; }    
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
    public sealed class CompOffBulkReviewDto
    {
        public List<long> Ids { get; set; } = new();
        public bool Approve { get; set; }
        public string? Remarks { get; set; }
    }
}
