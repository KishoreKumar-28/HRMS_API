using System;

namespace HRMS_Domain.Models.DTOs.AnnualReview.Masters
{
    public class AnnualReflectionQuestionDto
    {
        public int QuestionId { get; set; }
        public Guid CompanyId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class AnnualReflectionQuestionCreateDto
    {
        public Guid CompanyId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
    }

    public class AnnualReflectionQuestionUpdateDto
    {
        public int QuestionId { get; set; }
        public Guid CompanyId { get; set; }
        public string? QuestionText { get; set; }
        public bool? IsActive { get; set; }
    }
}
