using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Template
{
    public record TemplateCreateDto(
     int TemplateTypeId,
     string Name,
     string TemplateUrl,
     Guid? CompanyId,
     short? BranchId,
     bool IsActive
 );

    public record TemplateUpdateDto(
        int TemplateId,
        string Reason,
        int TemplateTypeId,
        string Name,
        string TemplateUrl,
        Guid? CompanyId,
        short? BranchId,
        bool IsActive
    );

    public record TemplateOutDto(
        int TemplateId,
        string Name,
        int TemplateTypeId,
        string TemplateTypename,
        string TemplateUrl,
        Guid CompanyId,
        short? BranchId,
        bool IsActive,
        string CreatedBy,
        DateTime CreatedAt,
        string? UpdatedBy,
        DateTime? UpdatedAt
    );
}
