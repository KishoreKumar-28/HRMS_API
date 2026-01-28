using System;

namespace HRMS_Domain.Models.DTOs.AnnualReview.Masters
{
    public class TrainingProgramMasterDto
    {
        public int TrainingProgramId { get; set; }
        public Guid CompanyId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public string? ProgramType { get; set; }
        public bool IsActive { get; set; }
    }

    public class TrainingProgramMasterCreateDto
    {
        public Guid CompanyId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
        public string? ProgramType { get; set; }
    }

    public class TrainingProgramMasterUpdateDto
    {
        public int TrainingProgramId { get; set; }
        public Guid CompanyId { get; set; }
        public string? ProgramName { get; set; }
        public string? ProgramType { get; set; }
        public bool? IsActive { get; set; }
    }
}
