using HRMS_Domain.Models.DTOs.AnnualReview;
using HRMS_Domain.Utilities.Pagination;
using System.Threading;
using System.Threading.Tasks;
using static HRMS_Domain.Models.DTOs.AnnualReview.TrainingNeedDto;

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

        // Manager Targeted Workflow
        Task<PagedResult<ManagerAnnualReviewEmployeeGetDto>>
   GetManagerEmployeesForReviewAsync(
       int managerId,
       int quarterlyReviewId,
       int? userId,
       string? search,
       int pageNumber,
       int pageSize,
       CancellationToken ct);


        Task<AnnualReviewDetailsDto> GetEmployeeReviewDetailForManagerAsync(int annualReviewId, int managerId, int userId, CancellationToken ct);
        
        Task SaveManagerAttributeReviewAsync(ManagerAttributeSaveDto dto, int managerId, CancellationToken ct);
        Task SubmitManagerReviewFinalAsync(ManagerFinalSubmitDto dto, int managerId, CancellationToken ct);

        Task<AnnualReviewDetailsDto>
GetEmployeeAnnualReviewDetailForHrAsync(
    int annualReviewId,
    int userId,
    int hrUserId,
    Guid companyId,
    CancellationToken ct);
    }
}
