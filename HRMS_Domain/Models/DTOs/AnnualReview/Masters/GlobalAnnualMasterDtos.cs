using System;

namespace HRMS_Domain.Models.DTOs.AnnualReview.Masters
{
    public class GlobalAnnualMasterDto
    {
        public int GlobalAnnualId { get; set; }
        public Guid CompanyId { get; set; }
        public string TabKey { get; set; } = string.Empty;
        public string TabName { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }

        public List<AnnualAttributeMasterDto>? Attributes { get; set; }
        public List<AnnualReflectionQuestionDto>? ReflectionQuestions { get; set; }
        public List<TrainingProgramMasterDto>? TrainingPrograms { get; set; }
    }

    public class GlobalAnnualMasterCreateDto
    {
        public Guid CompanyId { get; set; }
        public string TabKey { get; set; } = string.Empty;
        public string TabName { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
    }

    public class GlobalAnnualMasterUpdateDto
    {
        public int GlobalAnnualId { get; set; }
        public Guid CompanyId { get; set; }
        public string? TabKey { get; set; }
        public string? TabName { get; set; }
        public int? DisplayOrder { get; set; }
        public bool? IsActive { get; set; }
    }
}
