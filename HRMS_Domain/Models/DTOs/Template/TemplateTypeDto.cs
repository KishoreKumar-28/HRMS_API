using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Template
{
    public record TemplateTypeCreateDto(string Name, bool IsActive);
    public record TemplateTypeUpdateDto(string Name, bool IsActive);
    public record TemplateTypeOutDto(int TemplateTypeId, string Name, bool IsActive);

}
