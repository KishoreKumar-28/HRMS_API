using HRMS_Domain.Models.DTOs.AnnualReview;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.AnnualReview
{
    public interface IAnnualReviewService
    {
        Task<AnnualReviewInitiateResponseDto> InitiateReviewAsync(AnnualReviewInitiateDto dto, int userId, CancellationToken ct);
        Task SaveAttributeResponsesAsync(AttributeResponseSaveDto dto, int userId, CancellationToken ct);
        Task SaveReflectionAnswersAsync(ReflectionAnswerSaveDto dto, int userId, CancellationToken ct);
        Task SaveTrainingNeedsAsync(TrainingNeedSaveDto dto, int userId, CancellationToken ct);
        Task<AnnualReviewDetailsDto> GetReviewDetailsAsync(int annualReviewId, int userId, CancellationToken ct);
        Task SubmitReviewAsync(AnnualReviewSubmitDto dto, int userId, CancellationToken ct);
    }
}
