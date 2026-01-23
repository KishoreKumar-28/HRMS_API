namespace HRMS_Domain.Models.DTOs.AppraisalCycle
{
    public class AppraisalCycleCreateDto
    {
        public Guid CompanyId { get; set; }
        public string CycleName { get; set; } = string.Empty;
        public DateOnly CycleStartDate { get; set; }
        public DateOnly CycleEndDate { get; set; }
    }
}
