namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class InitiateResignationRequestDto
    {
        public int EmpId { get; set; }
        public DateTime ResignationDate { get; set; }
        public DateTime? RequestedEndDate { get; set; }
        public int NoticeDays { get; set; }
        public string? Remarks { get; set; }
        public int CreatedBy { get; set; }
    }
}
