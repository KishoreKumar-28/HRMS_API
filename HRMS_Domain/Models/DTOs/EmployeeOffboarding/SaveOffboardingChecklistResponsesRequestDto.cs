namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class SaveOffboardingChecklistResponsesRequestDto
    {
        public long? OffboardId { get; set; }
        public long? EmployeeClearanceId { get; set; }
        public List<SaveOffboardingChecklistResponseItemDto> Items { get; set; } = new();
    }
}
