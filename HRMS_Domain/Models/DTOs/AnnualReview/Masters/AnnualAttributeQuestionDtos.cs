using System;

namespace HRMS_Domain.Models.DTOs.AnnualReview.Masters
{
    public class AnnualAttributeQuestionDto
    {
        public int QuestionId { get; set; }
        public int AttributeId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class AnnualAttributeQuestionCreateDto
    {
        public int AttributeId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
    }

    public class AnnualAttributeQuestionUpdateDto
    {
        public int QuestionId { get; set; }
        public int AttributeId { get; set; }
        public string? QuestionText { get; set; }
        public bool? IsActive { get; set; }
    }
}
