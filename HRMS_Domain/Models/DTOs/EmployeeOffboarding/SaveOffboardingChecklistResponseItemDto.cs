namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class SaveOffboardingChecklistResponseItemDto
    {
        public long ChecklistId { get; set; }
        public bool? IsChecked { get; set; }
        public bool? IsActive { get; set; }
    }
}
