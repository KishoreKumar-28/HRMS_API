using HRMS_Domain.Models.DTOs.AnnualReview.Masters;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.AnnualReview.Masters
{
    public interface IAnnualReflectionQuestionService
    {
        Task<List<AnnualReflectionQuestionDto>> GetQuestionsAsync(Guid companyId, int? id, CancellationToken ct);
        Task<int> CreateQuestionAsync(AnnualReflectionQuestionCreateDto dto, int userId, CancellationToken ct);
        Task UpdateQuestionAsync(AnnualReflectionQuestionUpdateDto dto, int userId, CancellationToken ct);
        Task DeleteQuestionAsync(int id, Guid companyId, int userId, CancellationToken ct);
    }
}
