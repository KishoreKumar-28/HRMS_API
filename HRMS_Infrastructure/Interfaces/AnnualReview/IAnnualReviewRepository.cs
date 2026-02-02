using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.AnnualReview
{
    public interface IAnnualReviewRepository
    {
        Task<HRMS_Domain.Models.Entity.AnnualReview?> GetReviewByQuarterlyIdAsync(int quarterlyReviewId, int userId, CancellationToken ct);
        Task<HRMS_Domain.Models.Entity.AnnualReview?> GetReviewByIdAsync(int annualReviewId, int userId, CancellationToken ct);
        Task<HRMS_Domain.Models.Entity.AnnualReview?> GetReviewForManagerAsync(int annualReviewId, CancellationToken ct);
        Task AddReviewAsync(HRMS_Domain.Models.Entity.AnnualReview review, CancellationToken ct);
        Task UpdateReviewAsync(HRMS_Domain.Models.Entity.AnnualReview review, CancellationToken ct);

        Task<List<AnnualAttributeResponse>> GetAttributeResponsesAsync(int annualReviewId, CancellationToken ct);
        Task<List<AnnualReflectionAnswer>> GetReflectionAnswersAsync(int annualReviewId, CancellationToken ct);
        Task<List<AnnualTrainingNeed>> GetTrainingNeedsAsync(int annualReviewId, CancellationToken ct);

        Task SaveAttributeResponsesBulkAsync(List<AnnualAttributeResponse> responses, CancellationToken ct);
        Task SaveReflectionAnswersBulkAsync(List<AnnualReflectionAnswer> answers, CancellationToken ct);
        Task SaveTrainingNeedsBulkAsync(List<AnnualTrainingNeed> needs, CancellationToken ct);
        Task SaveManagerAttributeResponsesBulkAsync(List<AnnualAttributeResponse> responses, CancellationToken ct);

        // Manager Workflow
        Task<(List<User> Employees, int TotalCount)>
            GetManagerEmployeesForAnnualReviewAsync(
            int managerId,
            int quarterlyReviewId,
            int? userId,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken ct);

        Task SaveManualNineBoxOutcomeAsync(AnnualReviewNineBoxOutcome outcome, CancellationToken ct);
        Task<AnnualReviewNineBoxOutcome?> GetAnnualNineBoxOutcomeAsync(int annualReviewId, CancellationToken ct);

        // Validation methods
        Task<bool> IsAllAttributesRatedAsync(int annualReviewId, int userId, CancellationToken ct);
        Task<bool> IsAllReflectionsAnsweredAsync(int annualReviewId, int userId, CancellationToken ct);

        Task<HRMS_Domain.Models.Entity.AnnualReview?>
GetAnnualReviewForHrAsync(
    int annualReviewId,
    int userId,
    Guid companyId,
    CancellationToken ct);
    }
}
