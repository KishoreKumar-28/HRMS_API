namespace HRMS_Domain.Models.DTOs.AppraisalCycle
{
    public class AppraisalCycleGetDto
    {
        public int CycleId { get; set; }
        public string CycleName { get; set; } = string.Empty;

        public DateOnly CycleStartDate { get; set; }
        public DateOnly CycleEndDate { get; set; }

        public List<QuarterGetDto> Quarters { get; set; } = new();
    }

    public class QuarterGetDto
    {
        public int Qid { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FromMonth { get; set; } = string.Empty;
        public string EndMonth { get; set; } = string.Empty;
    }
}
