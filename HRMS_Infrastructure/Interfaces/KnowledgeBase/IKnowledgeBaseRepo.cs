using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.KnowledgeBase
{
    public interface IKnowledgeBaseRepo
    {
        Task<List<HRMS_Domain.Models.DTOs.KnowledgeBase.KnowledgeBaseMasterGridDto>> GetAllKnowledgeBaseMastersAsync();
        Task<HRMS_Domain.Models.DTOs.KnowledgeBase.KnowledgeBaseMasterDto> GetKnowledgeBaseMasterByIdAsync(int kbId);
        Task<int> CreateKnowledgeBaseMasterAsync(HRMS_Domain.Models.DTOs.KnowledgeBase.KnowledgeBaseMasterCreateDto kbMasterCreateDto, int createdBy);
        Task<bool> UpdateKnowledgeBaseMasterAsync(HRMS_Domain.Models.DTOs.KnowledgeBase.KnowledgeBaseMasterUpdateDto kbMasterUpdateDto, int editedBy);
        Task<bool> DeleteKnowledgeBaseMasterAsync(int kbId, int editedBy, long reasonId);
    }
}
