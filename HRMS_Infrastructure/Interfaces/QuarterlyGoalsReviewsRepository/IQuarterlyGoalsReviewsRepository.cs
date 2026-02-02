using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.QuarterlyGoalsReviewsRepository
{
    public interface IQuarterlyGoalsReviewsRepository
    {
        Task<bool> GoalsExists(int qId, Guid companyId, string yearRange, CancellationToken cancellationToken = default);
        Task AddGoal(QuarterlyGoal goal, CancellationToken cancellationToken = default);

        Task<bool> CanCreateGoalsForQuarterAsync(
            int goalId,
            int userId,
            CancellationToken ct);

        Task<QuarterlyGoal?> GetGoalByQuarterAndYearAsync(int qId, string yearRange, CancellationToken ct = default);
        Task<QuarterlyReview?> GetReviewByQuarterAndYearAsync(int qId, string yearRange, CancellationToken ct = default);

        Task UpdateGoal(QuarterlyGoal entity, CancellationToken ct = default);
        Task UpdateReviews(QuarterlyReview entity, CancellationToken ct = default);

        // Reviews 
        Task<bool> ReviewsExists(int qId, Guid companyId, string yearRange, CancellationToken cancellationToken = default);
        Task AddReviews(QuarterlyReview review, CancellationToken cancellationToken = default);

        Task<(IEnumerable<QuarterlyGoal> Goals,
                   IEnumerable<QuarterlyReview> Reviews,
                   IEnumerable<GoalKra> Kras,
                   string CompanyName,
                   List<QuarterMaster> Quarters,
                   DateTime FiscalYearStart,
                   DateTime FiscalYearEnd,
                   List<HRMS_Domain.Models.Entity.AnnualReview> AnnualReviews,
                   DateOnly? JoiningDate)>
    GetCurrentYearGoalsAndReviewsAsync(int userId, CancellationToken cancellationToken = default);

        Task<(List<GoalKrareview> Reviews,
                   WorkforceSignOffComment? SignOff)>
GetReviewStatusForListAsync(
    int quarterlyReviewId,
    int userId,
    CancellationToken ct = default);

        Task AddGoalKraAsync(GoalKra entity, CancellationToken ct = default);
        Task<Status?> GetStatusByActionAsync(string action, CancellationToken ct = default);
        Task<GoalKra?> GetGoalKraByIdAsync(int kraId, int userId, CancellationToken ct = default);
        Task<User?> GetUserWithManagerAsync(int userId, CancellationToken ct = default);
        Task UpdateGoalKrasBulkAsync(IEnumerable<GoalKra> kras, CancellationToken ct = default);

        // goals employee list for manager
        Task<(QuarterlyGoal Goal,
                   List<User> Employees,
                   List<GoalKra> Kras,
                   string CompanyName,
                   Guid CompanyId,
                   int TotalCount)>
GetManagerEmployeesForGoalAsync(
    int managerId,
    int goalId,
    int? userId,
    string? search,
    int pageNumber,
    int pageSize,
    CancellationToken ct = default);

        Task<(QuarterlyGoal Goal,
                   User Employee,
                   List<GoalKra> Kras,
                   string CompanyName,
                   Guid CompanyId)>
GetManagerEmployeeGoalDetailAsync(
    int managerId,
    int goalId,
    int userId,
    CancellationToken ct);

        Task<(List<AppraisalCycleMaster> Cycles,
                                   List<QuarterMaster> Quarters,
                                   IEnumerable<QuarterlyGoal> Goals,
                                   IEnumerable<QuarterlyReview> Reviews,
                                   string CompanyName,
                                   Guid CompanyId)>
                GetManagerQuarterGoalsAndReviewsAsync(
                    int managerId,
                    CancellationToken cancellationToken = default);

        Task<List<GoalKra>> GetGoalKrasByGoalAndUserAsync(int goalId, int userId, CancellationToken ct = default);
        Task<AppraisalCycleMaster?> GetCycleByGoalIdAsync(
            int goalId,
            CancellationToken ct);

        Task<(QuarterlyGoal? Goal, List<GoalKra> Kras, string CompanyName)>
GetGoalWithKrasByUserAsync(int goalId, int userId, CancellationToken ct = default);

        Task<decimal> GetTotalKraWeightageAsync(int goalId, int userId, CancellationToken ct = default);

        Task AddRatingDefinitionAsync(RatingDefinition entity, CancellationToken ct = default);
        Task<List<RatingDefinition>> GetAllRatingDefinitionsAsync(CancellationToken ct = default);
        Task<RatingDefinition?> GetRatingDefinitionByIdAsync(short ratingId, CancellationToken ct = default);

        Task AddSignOffAsync(WorkforceSignOffComment entity, CancellationToken ct);
        Task<bool> IsSignOffExistsAsync(int quarterlyReviewId, int userId, CancellationToken ct);
        Task<bool> IsQuarterlyReviewCompletedByManagerAsync(int quarterlyReviewId, int userId, CancellationToken ct);
        Task<bool> IsManagerFinalReviewCompletedAsync(int quarterlyReviewId, int employeeId, CancellationToken ct);


        #region Goal Kra review methods interface
        Task AddKraReviewAsync(GoalKrareview entity, CancellationToken ct = default);
        Task<GoalKrareview?> GetLatestKraReviewAsync(
            int kraId,
            int reviewerId,
            CancellationToken ct = default);
        Task AddGoalKraReviewCommentAsync(GoalKrareviewComment entity, CancellationToken ct = default);

        Task<QuarterlyGoal?> GetGoalWithCycleAsync(int goalId, int userId, CancellationToken ct);
        Task<QuarterlyGoal?> GetGoalByIdAsync(int goalId, CancellationToken ct = default);
        Task<bool> IsAllKraReviewedAsync(int goalId, int userId, string evaluationType, CancellationToken ct);
        Task AddGoalKraOverallCommentAsync(GoalKraoverallComment entity, CancellationToken ct);

        Task<(QuarterlyReview? Review, int GoalId, List<GoalKrareview> Reviews, WorkforceSignOffComment? SignOff, List<GoalKraoverallComment> OverallComments, QuarterlyReviewOutcome? outCome)>
            GetGoalReviewSummaryAsync(int quarterlyReviewId, int userId, long? reviewId = null, CancellationToken ct = default);

        Task<(QuarterlyReview Review,
                   List<User> Employees,
                   List<GoalKrareview> Reviews,
                   List<QuarterlyReviewOutcome> Outcomes,
                   string CompanyName,
                   Guid CompanyId,
                   int TotalCount)>
GetManagerEmployeesForReviewAsync(
    int managerId,
    int quarterlyReviewId,
    int? userId,
    string? search,
    int pageNumber,
    int pageSize,
    CancellationToken ct = default);

        Task<(QuarterlyReview Review,
                   User Employee,
                   List<GoalKrareview> Reviews,
                   List<GoalKraoverallComment> OverallComments,
                   WorkforceSignOffComment? SignOff,
                   QuarterlyReviewOutcome? Outcome,
                   string CompanyName,
                   Guid CompanyId)>
GetEmployeeReviewDetailAsync(
    int managerId,
    int quarterlyReviewId,
    int userId,
    CancellationToken ct);

        Task<GoalKrareview?> GetEmployeeKraReviewAsync(int kraId, int quarterlyReviewId, int employeeId, CancellationToken ct = default);

        Task<GoalKraoverallComment?> GetEmployeeOverallCommentAsync(int quarterlyReviewId, int employeeId, CancellationToken ct = default);

        Task<List<GoalKrareview>> GetGoalKraReviewsByQuarterAndUserAsync(int quarterlyReviewId, int employeeUserId, int managerUserId, CancellationToken ct);
        Task<List<GoalKrareview>> GetManagerReviewsAsync(int quarterlyReviewId, int employeeUserId, CancellationToken ct);
        Task UpdateGoalKraReviewsBulkAsync(List<GoalKrareview> reviews, CancellationToken ct);
        Task<List<GoalKrareview>> GetAllReviewsForQuarterAndEmployeeAsync(int quarterlyReviewId, int employeeUserId, CancellationToken ct);
        Task<bool> HasPendingOverallCommentForQuarterlyReviewAsync(int quarterlyReviewId, int userId, CancellationToken ct);
        Task<bool> HasEmployeeSubmittedSignOffCommentForQuarterlyReview(int quarterlyReviewId, int userId, CancellationToken ct);

        Task AddManagerKraAndOverallReplyAsync(
            List<GoalKrareview> managerKraReviews,
            List<GoalKrareviewComment> managerKraComments,
            GoalKraoverallComment? managerOverallReply,
            QuarterlyReviewPotentialInput? potentialInput,
            QuarterlyReviewOutcome? outcome,
            CancellationToken ct = default);

        #endregion

        #region nineboxGet
        Task<NineBoxMatrixMaster?> GetNineBoxCategoryAsync(short performanceLevel, short potentialLevel, CancellationToken ct = default);
        #endregion

        Task<QuarterlyReviewOutcome?> GetActiveOutcomeAsync(int quarterlyReviewId, int userId, CancellationToken ct);
        Task<QuarterlyReviewPotentialInput?> GetActivePotentialAsync(int quarterlyReviewId, int userId, CancellationToken ct);

        Task<List<GoalKrareview>> GetLatestManagerReviewsAsync(
    int quarterlyReviewId,
    int managerId,
    int employeeId,
    CancellationToken ct);

        Task<decimal?> GetScoreAsync(
        int quarterlyReviewId,
        int employeeId,
        string evaluationType,
        CancellationToken ct);

        Task<decimal> GetTotalWeightageAsync(
            int quarterlyReviewId,
            int employeeId,
            CancellationToken ct);

        Task<RatingDefinition?> GetRatingDefinitionByScoreAsync(
        decimal score,
        CancellationToken ct);

        Task<List<GoalKraoverallComment>> GetManagerOverallCommentsAsync(
            int quarterlyReviewId,
            int employeeId,
            CancellationToken ct);

        Task<List<GoalKraoverallComment>> GetOverallCommentsByQuarterAndUserAsync(
            int quarterlyReviewId,
            int employeeId,
            CancellationToken ct);

        Task UpdateGoalKraOverallCommentsBulkAsync(
            List<GoalKraoverallComment> comments,
            CancellationToken ct);

        // Quarterly Structure Creation Methods
        Task<AppraisalCycleMaster?> GetCycleWithQuartersAsync(int cycleId, CancellationToken ct);
        Task<bool> HasAnyQuarterlyDataAsync(List<int> qids, CancellationToken ct);
        Task AddQuarterlyGoalsBulkAsync(List<QuarterlyGoal> goals, CancellationToken ct);
        Task AddQuarterlyReviewsBulkAsync(List<QuarterlyReview> reviews, CancellationToken ct);

        // HR View - Get Cycles with Quarter Data
        Task<(List<AppraisalCycleMaster> Cycles, int TotalCount)> GetCyclesWithQuarterDataAsync(
            Guid companyId,
            int? cycleId,
            string? search,
            int pageNo,
            int pageSize,
            CancellationToken ct);

        #region HR dashboard to view all company Appraisal cycles
        Task<(List<AppraisalCycleMaster> Cycles,
                           List<QuarterMaster> Quarters,
                           IEnumerable<QuarterlyGoal> Goals,
                           IEnumerable<QuarterlyReview> Reviews,
                           string CompanyName,
                           int TotalCount)>
            GetHrDashboardAsync(
                Guid companyId,
                string? fy,
                int page,
                int pageSize,
                CancellationToken ct = default);
        #endregion

        Task<(QuarterlyGoal Goal,
                   List<User> Employees,
                   List<GoalKra> Kras,
                   string CompanyName,
                   Guid CompanyId,
                   int TotalCount)>
GetHrEmployeesForGoalAsync(
    Guid companyId,
    int goalId,
    int? departmentId,
    int? userId,
    string? search,
    int pageNumber,
    int pageSize,
    CancellationToken ct = default);

        Task<(QuarterlyReview Review,
                   List<User> Employees,
                   List<GoalKrareview> Reviews,
                   List<QuarterlyReviewOutcome> Outcomes,
                   List<HRMS_Domain.Models.Entity.AnnualReview> AnnualReviews,
                   string CompanyName,
                   int TotalCount)>
            GetHrEmployeesForReviewAsync(
            Guid companyId,
            int quarterlyReviewId,
            int? departmentId,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken ct = default);

        Task<(QuarterlyGoal Goal,
                   User Employee,
                   List<GoalKra> Kras,
                   string CompanyName,
                   Guid CompanyId)>
GetHrEmployeeGoalDetailAsync(
    Guid companyId,
    int goalId,
    int userId,
    CancellationToken ct);


        Task<(QuarterlyReview Review,
                   User Employee,
                   List<GoalKrareview> Reviews,
                   List<GoalKraoverallComment> OverallComments,
                   WorkforceSignOffComment? SignOff,
                   QuarterlyReviewOutcome? Outcome,
                   string CompanyName,
                   Guid CompanyId)>
GetHrEmployeeQuarterlyReviewDetailAsync(
    Guid companyId,
    int quarterlyReviewId,
    int userId,
    CancellationToken ct);

        Task<HRMS_Domain.Models.Entity.AnnualReview?>
            GetAnnualReviewForHrAsync(
            int annualReviewId,
            int userId,
            Guid companyId,
            CancellationToken ct);

        Task UpdateAnnualReviewAsync(HRMS_Domain.Models.Entity.AnnualReview review, CancellationToken ct);

    }
}