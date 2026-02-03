using HRMS_Domain.Models.DTOs.QuarterlyGoalsReview;
using HRMS_Domain.Models.DTOs.QuarterMaster;
using HRMS_Domain.Models.DTOs.QuarterlyGoalsReviews;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.QuarterlyGoalsReviews
{
    public interface IQuarterlyGoalsReviewsService
    {

        Task CreateGoalAndReviewAsync(QuarterlyGoalReviewDto dto, int userId, CancellationToken ct = default);

        Task<(IEnumerable<QuarterlyGoalGetDto> Goals, IEnumerable<QuarterlyReviewGetDto> Reviews)>
            GetCurrentYearGoalsAndReviewsAsync(int userId, CancellationToken cancellationToken = default);

        Task AddGoalKrasBulkAsync(GoalKraBulkCreateDto dto, int userId, CancellationToken ct = default);

        Task<QuarterlyGoalGetDto?> GetGoalDetailsByIdAsync(int goalId, int userId, CancellationToken ct = default);

        Task ReviewGoalKraAsync(int goalId, int userId, int managerUserId, string action, CancellationToken ct = default);


        // goals employee list for manager

        Task<PagedResult<ManagerGoalKraGetDto>>
GetManagerEmployeesForGoalAsync(
    int managerId,
    int goalId,
    int? userId,
    string? search,
    int pageNumber,
    int pageSize,
    CancellationToken ct = default);

        // goal's of the employee listing to manager

        Task<ManagerGoalKraGetDto>
GetManagerEmployeeGoalDetailAsync(
    int managerId,
    int goalId,
    int userId,
    CancellationToken ct);

        Task<List<ManagerCycleGoalsReviewsDto>>
        GetManagerQuarterGoalsAndReviewsAsync(
            int managerId,
            CancellationToken cancellationToken = default);

        Task CreateRatingDefinitionAsync(RatingDefinitionCreateDto dto, int userId, CancellationToken ct = default);
        Task<IEnumerable<RatingDefinitionGetDto>> GetRatingDefinitionsAsync(short? id = null, CancellationToken ct = default);

        Task SubmitSignOffAsync(WorkforceSignOffCreateDto dto, int employeeUserId, CancellationToken ct);

        #region Goal Kra review methods interface
        Task CreateKraReviewsBulkAsync(GoalKraReviewBulkCreateDto dto, int userId, CancellationToken ct = default);

        Task CreateKraOverallCommentAsync(GoalKraOverallCommentCreateDto dto, int userId, CancellationToken ct = default);

        Task<GoalKraReviewSummaryDto?> GetGoalReviewSummaryAsync(int goalId, int userId, long? reviewId = null, CancellationToken ct = default);

        Task ReviewQuarterlyReviewAsync(
            int quarterlyReviewId,
            int userId,
            int managerUserId,
            string action,
            CancellationToken ct = default);
       
        Task<PagedResult<ManagerGoalKraReviewGetDto>>
        GetManagerEmployeesForReviewAsync(
            int managerId,
            int quarterlyReviewId,
            int? userId,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken ct);


        Task<ManagerGoalKraReviewGetDto>
            GetEmployeeReviewDetailAsync(
            int managerId,
            int quarterlyReviewId,
            int userId,
            CancellationToken ct);
        Task AddManagerKraAndOverallReplyAsync(ManagerKraReviewBulkDto dto, int managerId, CancellationToken ct = default);
        Task DisputeManagerReviewAsync(int quarterlyReviewId, int employeeId, CancellationToken ct = default);
        #endregion

        Task<RatingScoreSummaryDto> GetMyScoreSummaryAsync(
            int quarterlyReviewId,
            int employeeId,
            CancellationToken ct);

        Task<RatingScoreSummaryDto> GetMyTeamEmployeeScoreSummaryAsync(
            int quarterlyReviewId,
            int employeeId,
            int managerId,
            CancellationToken ct);

        // Quarterly Structure Creation (HR Admin Flow)
        Task<QuarterlyStructureResultDto> CreateQuarterlyStructureAsync(
            QuarterlyStructureCreateDto dto,
            int hrUserId,
            CancellationToken ct = default);

        // HR View - Get Quarterly Structure
        Task<HrQuarterlyStructurePagedDto> GetQuarterlyStructureForHrAsync(
            Guid companyId,
            int? cycleId,
            string? search,
            int pageNo,
            int pageSize,
            CancellationToken ct = default);

        Task<PagedResult<ManagerCycleGoalsReviewsDto>>
    GetHrDashboardAsync(
        Guid companyId,
        string? fy,
        int page,
        int pageSize,
        CancellationToken ct = default);

        Task<PagedResult< HrGoalEmployeeGetDto>>
GetHrEmployeesForGoalAsync(
    Guid companyId,
    int goalId,
    int? departmentId,
    int? userId,
    string? search,
    int pageNumber,
    int pageSize,
    CancellationToken ct);

        Task<PagedResult<HrEmployeeReviewListDto>>
            GetHrEmployeesForReviewAsync(
            Guid companyId,
            int quarterlyReviewId,
            int? departmentId,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken ct);

        Task<HrGoalEmployeeDetailDto>
            GetHrEmployeeGoalDetailAsync(
            Guid companyId,
            int goalId,
            int userId,
            CancellationToken ct);

        Task<HrQuarterlyReviewDetailDto>
GetHrEmployeeQuarterlyReviewDetailAsync(
    Guid companyId,
    int quarterlyReviewId,
    int userId,
    CancellationToken ct);

        Task ReviewAnnualReviewByHrAsync(
                    HrAnnualReviewActionDto dto,
                    int hrUserId,
                    Guid companyId,
                    CancellationToken ct);

    }
}
