using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.AnnualReview
{
    public interface IAnnualAttributeMasterRepository
    {
        // Attribute Master
        Task<List<AnnualAttributeMaster>> GetAttributesAsync(Guid companyId, int? id, CancellationToken ct);
        Task AddAttributeAsync(AnnualAttributeMaster attribute, CancellationToken ct);
        Task UpdateAttributeAsync(AnnualAttributeMaster attribute, Guid companyId, CancellationToken ct);
        Task DeleteAttributeAsync(int id, Guid companyId, int userId, CancellationToken ct);

        // Attribute Questions
        Task<List<AnnualAttributeQuestion>> GetQuestionsAsync(int? attributeId, int? questionId, CancellationToken ct);
        Task AddQuestionAsync(AnnualAttributeQuestion question, CancellationToken ct);
        Task UpdateQuestionAsync(AnnualAttributeQuestion question, int userId, CancellationToken ct);
        Task DeleteQuestionAsync(int id, int userId, CancellationToken ct);
    }
}
