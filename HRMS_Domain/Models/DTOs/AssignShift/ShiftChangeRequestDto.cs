using System;

namespace HRMS_Domain.Models.DTOs.AssignShift
{
    public class ShiftChangeRequestDto
    {
        public int UserId { get; set; }                  
        public int AssignShiftId { get; set; }            
        public short CurrentShiftId { get; set; }        
        public short RequestedShiftId { get; set; }      
        public DateOnly ShiftDate { get; set; }           
        public string? Reason { get; set; }               
        public int? ManagerId { get; set; }             
        public Guid CompanyId { get; set; }             
        public short BranchId { get; set; }              
    }
    public class ShiftChangeApprovalDto
    {
        public int RequestId { get; set; }              
        public string Status { get; set; } = null!;      
        public string? Remarks { get; set; }       
    }
    public class ShiftChangeResponseDto
    {
        public int RequestId { get; set; }
        public int UserId { get; set; }
        public string EmployeeName { get; set; } = null!;
        public string EmployeeCode { get; set; } = null!;
        public DateOnly ShiftDate { get; set; }
        public string CurrentShiftName { get; set; } = null!;
        public string RequestedShiftName { get; set; } = null!;
        public string? Reason { get; set; }
        public string Status { get; set; } = null!;
        public string? ResponseRemarks { get; set; }
        public string ManagerName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
    public class ShiftChangeActionDto
    {
        public string Remarks { get; set; } = string.Empty;
    }
    public class AssignShiftAuditDto
    {
        public int AssignShiftId { get; set; }
        public int UserId { get; set; }
        public string? ShiftName { get; set; }
        public DateOnly ShiftDate { get; set; }
        public bool IsActive { get; set; }
        public string? EmployeeCode { get; set; }
    }

}
