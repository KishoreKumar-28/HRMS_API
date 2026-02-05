using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.AnnualReview
{
    public interface IAnnualReflectionQuestionRepository
    {
        Task<List<AnnualReflectionQuestion>> GetQuestionsAsync(Guid companyId, int? id, CancellationToken ct);
        Task AddQuestionAsync(AnnualReflectionQuestion question, CancellationToken ct);
        Task UpdateQuestionAsync(AnnualReflectionQuestion question, Guid companyId, CancellationToken ct);
        Task DeleteQuestionAsync(int id, Guid companyId, int userId, CancellationToken ct);
    }
}
