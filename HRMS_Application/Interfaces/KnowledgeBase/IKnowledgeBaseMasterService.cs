using HRMS_Domain.Models.DTOs.KnowledgeBase;
using HRMS_Domain.Models.Entity;
using Microsoft.Office.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.KnowledgeBase
{
    public interface IKnowledgeBaseMasterService
    {
        Task<List<KnowledgeBaseMasterGridDto>> GetAllKnowledgeBaseMastersAsync(string? searchText = null, int? parentId = null, bool? isActive = true, string? sortOrder = "asc", CancellationToken ct = default);
        Task<KnowledgeBaseMasterDto> GetKnowledgeBaseMasterByIdAsync(int kbId, CancellationToken ct);
        Task<bool> CreateKnowledgeBaseMasterAsync(KnowledgeBaseMasterCreateDto dto, CancellationToken ct);
        Task<bool> UpdateKnowledgeBaseMasterAsync(KnowledgeBaseMasterUpdateDto dto, CancellationToken ct);
    }
}
