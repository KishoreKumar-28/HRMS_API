using System;

namespace HRMS_Domain.Models.DTOs.AnnualReview.Masters
{
    public class AnnualAttributeMasterDto
    {
        public int AttributeId { get; set; }
        public Guid CompanyId { get; set; }
        public string AttributeName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public List<AnnualAttributeQuestionDto> Questions { get; set; } = new List<AnnualAttributeQuestionDto>();
    }

    public class AnnualAttributeMasterCreateDto
    {
        public Guid CompanyId { get; set; }
        public string AttributeName { get; set; } = string.Empty;
    }

    public class AnnualAttributeMasterUpdateDto
    {
        public int AttributeId { get; set; }
        public Guid CompanyId { get; set; }
        public string? AttributeName { get; set; }
        public bool? IsActive { get; set; }
    }
}
