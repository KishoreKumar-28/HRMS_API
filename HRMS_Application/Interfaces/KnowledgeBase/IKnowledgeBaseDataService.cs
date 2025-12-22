using HRMS_Domain.Models.DTOs.KnowledgeBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.KnowledgeBase
{
    public interface IKnowledgeBaseDataService
    {
        Task<bool> CreateAsync(List<KnowledgeBaseDataCreateDto> dto, CancellationToken ct);
        Task<List<KnowledgeBaseDataGridDto>> GetAllKnowledgeBaseDataAsync(Guid? companyId, bool? isActive, string? sortOrder, CancellationToken ct);
        Task<bool> UpdateAsync(List<KnowledgeBaseDataUpdateDto> dto, CancellationToken ct);
    }
}
