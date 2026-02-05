namespace HRMS_Domain.Models.DTOs.AppraisalCycle
{
    public class AppraisalCycleUpdateDto
    {
        public int CycleId { get; set; }

        public Guid CompanyId { get; set; }

        // Optional – update only if provided
        public string? CycleName { get; set; }

        // Optional – update only if provided
        public DateOnly? CycleStartDate { get; set; }

        // Optional – update only if provided
        public DateOnly? CycleEndDate { get; set; }
    }
}
