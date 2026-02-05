using HRMS_Domain.Models.DTOs.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.StatutoryReport
{
    public class StatutoryReportDto
    {
        public DateOnly FromDate {  get; set; }
        public DateOnly ToDate { get; set; }
        public DateTime ReportDate { get; set; }
        public int UserId { get; set; }
        public string EmployeeCode { get; set; }
        public string Name { get; set; }
        public PagedResult<EmployeeStatutoryDetail> Records { get; set; }

    }

    public class EmployeeStatutoryDetail
    {
        public int UserId { get; set; }
        public string EmployeeCode { get; set; }
        public string Name { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int DesignationId { get; set; }
        public string DesignationName { get;set; }
        public decimal TotalDays { get; set; }
        public decimal TotalPresent { get; set; }
        public decimal TotalWeekOff { get; set; }
        public decimal TotalHoliday { get; set; }
        public decimal TotalAbsent { get; set; }
        public decimal TotalLOP { get; set; }
        public decimal TotalLeave { get; set; }
        public decimal TotalCL { get; set; }
        public decimal TotalSL { get; set; }
        public decimal TotalML { get; set; }
        public decimal TotalMAL { get; set; }
        public decimal TotalPL  { get; set; }
        public decimal TotalCOMP { get; set; }
        public decimal NumberOfDaysToPaid { get; set; }
        public decimal OvertimeBonus{ get; set; }
        public decimal NightShiftPresent { get; set; }
        public List<DaywiseAttendance> Attendances { get; set; }
     }
    public class DaywiseAttendance
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
    public record StatutoryRequestDto(
           int Page = 1,
           int PageSize = 25,
           int? DepartmentId = null,
           int? DivisionId = null,
           int? DesignationId = null,
           List<int>? EmployeeIds = null,
           string? EmployeeCode = null,
           string? SearchText = null,
           DateOnly? FromDate = null,
           DateOnly? ToDate = null
       );


}
