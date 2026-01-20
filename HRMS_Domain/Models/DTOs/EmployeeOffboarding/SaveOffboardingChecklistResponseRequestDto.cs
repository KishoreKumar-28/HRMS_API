namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class SaveOffboardingChecklistResponseRequestDto
    {
        public long? OffboardId { get; set; }
        public long? EmployeeClearanceId { get; set; }
        public long ChecklistId { get; set; }
        public bool? IsChecked { get; set; }
        public bool? IsActive { get; set; }
    }
}
