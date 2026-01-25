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
