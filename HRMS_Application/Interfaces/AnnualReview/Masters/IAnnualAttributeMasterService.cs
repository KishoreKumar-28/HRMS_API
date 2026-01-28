using HRMS_Domain.Models.DTOs.AnnualReview.Masters;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.AnnualReview.Masters
{
    public interface IAnnualAttributeMasterService
    {
        // Attribute Master
        Task<List<AnnualAttributeMasterDto>> GetAttributesAsync(Guid companyId, int? id, CancellationToken ct);
        Task<int> CreateAttributeAsync(AnnualAttributeMasterCreateDto dto, int userId, CancellationToken ct);
        Task UpdateAttributeAsync(AnnualAttributeMasterUpdateDto dto, int userId, CancellationToken ct);
        Task DeleteAttributeAsync(int id, Guid companyId, int userId, CancellationToken ct);

        // Attribute Questions
        Task<List<AnnualAttributeQuestionDto>> GetQuestionsAsync(int? attributeId, int? questionId, CancellationToken ct);
        Task<int> CreateQuestionAsync(AnnualAttributeQuestionCreateDto dto, int userId, CancellationToken ct);
        Task UpdateQuestionAsync(AnnualAttributeQuestionUpdateDto dto, int userId, CancellationToken ct);
        Task DeleteQuestionAsync(int id, int userId, CancellationToken ct);
    }
}
