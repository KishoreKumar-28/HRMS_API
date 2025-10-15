using HRMS_Application.Interfaces.QuarterlyGoalsReviews;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.QuarterlyGoalsReview;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.QuarterlyGoalsReviewsRepository;
using HRMS_Infrastructure.Repository.QuarterlyGoalsReviewsRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.QuarterlyGoalsReview
{
    public class QuarterlyGoalsReviewsService : IQuarterlyGoalsReviewsService
    {
        private readonly IQuarterlyGoalsReviewsRepository _repo;
        private readonly IAuditRepository _audit;

        public QuarterlyGoalsReviewsService(IQuarterlyGoalsReviewsRepository repo, IAuditRepository audit)
        {
            _repo = repo;
            _audit = audit;
        }

        // add the Goal and Review for the company
        public async Task CreateGoalAndReviewAsync(QuarterlyGoalReviewDto dto, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            
            var existingGoal = await _repo.GetGoalByQuarterAndYearAsync(dto.Qid, dto.YearRange, ct);
            
            if (existingGoal != null)
            {
                existingGoal.EditedBy = dto.CreatedBy;
                existingGoal.EditedAt = DateTime.UtcNow;
                existingGoal.IsActive = true;
                await _repo.UpdateGoal(existingGoal, ct);
            }
            
            else
            {
                var goal = new QuarterlyGoal
                {
                    Qid = dto.Qid,
                    GoalTitle = dto.GoalTitle,
                    YearRange = dto.YearRange,
                    IsActive = true,
                    CreatedBy = dto.CreatedBy,
                    CreatedAt = DateTime.UtcNow
                };
                
                await _repo.AddGoal(goal, ct);
            }
            
            var existingReview = await _repo.GetReviewByQuarterAndYearAsync(dto.Qid, dto.YearRange, ct);
            
            if (existingReview != null)
            {
                existingReview.EditedBy = dto.CreatedBy;
                existingReview.EditedAt = DateTime.UtcNow;
                existingReview.IsActive = true;
                
                await _repo.UpdateReviews(existingReview, ct);
            }
            
            else
            {
                var review = new QuarterlyReview
                {
                    Qid = dto.Qid,
                    ReviewTitle = dto.ReviewTitle,
                    YearRange = dto.YearRange,
                    IsActive = true,
                    CreatedBy = dto.CreatedBy,
                    CreatedAt = DateTime.UtcNow
                };
                await _repo.AddReviews(review, ct);
            }                                  
        }


        public async Task<(IEnumerable<QuarterlyGoalGetDto> Goals,
                    IEnumerable<QuarterlyReviewGetDto> Reviews)>
     GetCurrentYearGoalsAndReviewsAsync(int userId, CancellationToken cancellationToken = default)
        {
            var (goals, reviews, kras, companyName, quarters, fiscalStart, fiscalEnd)
                = await _repo.GetCurrentYearGoalsAndReviewsAsync(userId, cancellationToken);

            if (!quarters.Any())
                return (Enumerable.Empty<QuarterlyGoalGetDto>(), Enumerable.Empty<QuarterlyReviewGetDto>());

            var today = DateTime.UtcNow;
            int currentMonth = today.Month;

            // Find active quarter dynamically
            QuarterMaster? activeQuarter = null;
            foreach (var q in quarters)
            {
                int from = DateTime.ParseExact(q.FromMonth, "MMM", null).Month;
                int to = DateTime.ParseExact(q.EndMonth, "MMM", null).Month;
                bool crosses = from > to;

                bool inQuarter = !crosses
                    ? (currentMonth >= from && currentMonth <= to)
                    : (currentMonth >= from || currentMonth <= to);

                if (inQuarter)
                {
                    activeQuarter = q;
                    break;
                }
            }

            if (activeQuarter == null)
                return (Enumerable.Empty<QuarterlyGoalGetDto>(), Enumerable.Empty<QuarterlyReviewGetDto>());

            var activeQid = activeQuarter.Qid;
            var q4 = quarters.Last();

            // Include all previous quarters up to the current one
            var cumulativeQuarterIds = quarters
                .Where(q => q.Qid <= activeQid)
                .Select(q => q.Qid)
                .ToList();

            // Strict fiscal year filter (exclude next year's early-created Q1)
            var fiscalGoals = goals
                .Where(g =>
                    g.CreatedAt >= fiscalStart &&
                    g.CreatedAt <= fiscalEnd &&
                    g.QidNavigation != null &&
                    cumulativeQuarterIds.Contains(g.QidNavigation.Qid))
                .OrderBy(g => g.QidNavigation!.Qid)
                .ToList();

            var fiscalReviews = reviews
                .Where(r =>
                    r.CreatedAt >= fiscalStart &&
                    r.CreatedAt <= fiscalEnd &&
                    r.QidNavigation != null &&
                    cumulativeQuarterIds.Contains(r.QidNavigation.Qid))
                .OrderBy(r => r.QidNavigation!.Qid)
                .ToList();

            // Add Annual Review only when Q4 starts
            if (activeQuarter.Qid == q4.Qid)
            {
                var annual = reviews
                    .Where(r =>
                        (r.ReviewTitle ?? "").Contains("Annual Review", StringComparison.OrdinalIgnoreCase) &&
                        r.CreatedAt >= fiscalStart && r.CreatedAt <= fiscalEnd)
                    .ToList();

                fiscalReviews.AddRange(annual);
            }

            // Map Goals → DTO
            var goalDtos = fiscalGoals.Select(g =>
            {
                var relatedKras = kras.Where(k => k.GoalId == g.GoalId).ToList();
                string status = "Pending with me";

                if (relatedKras.Any())
                {
                    status = relatedKras.All(k => k.Status?.StatusAction.ToLower() == "completed")
                        ? "Completed"
                        : "Pending with Reporting Manager";
                }

                return new QuarterlyGoalGetDto
                {
                    GoalId = g.GoalId,
                    GoalTitle = g.GoalTitle,
                    YearRange = g.YearRange,
                    CreatedAt = g.CreatedAt,
                    IsActive = g.IsActive,
                    QuarterTitle = g.QidNavigation?.Title,
                    CompanyId = g.QidNavigation?.CompanyId.ToString(),
                    CompanyName = companyName,
                    StatusText = status,
                    Kras = relatedKras.Select(k => new GoalKraGetDto
                    {
                        Kraid = k.Kraid,
                        GoalId = k.GoalId,
                        UserId = k.UserId,
                        StatusId = k.StatusId,
                        StatusName = k.Status?.StatusAction,
                        KraTitle = k.KraTitle,
                        WeightagePercent = k.WeightagePercent,
                        KpiDescription = k.KpiDescription,
                        MeasurementCriteria = k.MeasurementCriteria,
                        Remarks = k.Remarks,
                        StartDate = k.StartDate,
                        EndDate = k.EndDate,
                        IsActive = k.IsActive,
                        CreatedAt = k.CreatedAt,
                        EditedAt = k.EditedAt,
                        CreatedByUserName = k.CreatedByNavigation?.UserName,
                        EditedByUserName = k.EditedByNavigation?.UserName
                    }).ToList()
                };
            }).ToList();

            // Map Reviews → DTO
            var reviewDtos = fiscalReviews.Select(r => new QuarterlyReviewGetDto
            {
                ReviewId = r.ReviewId,
                ReviewTitle = r.ReviewTitle,
                YearRange = r.YearRange,
                CreatedAt = r.CreatedAt,
                IsActive = r.IsActive,
                QuarterTitle = r.QidNavigation?.Title,
                CompanyId = r.QidNavigation?.CompanyId.ToString(),
                CompanyName = companyName,
                StatusText = "Pending with me"
            }).ToList();

            return (goalDtos, reviewDtos);
        }




        #region master which is list all the quarters q1 to q4 master's of that cycle of that year

        // master which is list all the quarters q1 to q4 master's of that cycle of that year

        public async Task<(IEnumerable<QuarterlyGoalGetDto> Goals,
                    IEnumerable<QuarterlyReviewGetDto> Reviews)>
     GetManagerQuarterGoalsAndReviewsAsync(int managerId, CancellationToken cancellationToken = default)
        {
            var (goals, reviews, quarters, companyName, companyId, fiscalStart, fiscalEnd)
                = await _repo.GetManagerQuarterGoalsAndReviewsAsync(managerId, cancellationToken);

            if (!quarters.Any())
                return (Enumerable.Empty<QuarterlyGoalGetDto>(), Enumerable.Empty<QuarterlyReviewGetDto>());

            var today = DateTime.UtcNow;
            int currentMonth = today.Month;

            // Identify the active quarter
            QuarterMaster? activeQuarter = null;
            foreach (var q in quarters)
            {
                int from = DateTime.ParseExact(q.FromMonth, "MMM", null).Month;
                int to = DateTime.ParseExact(q.EndMonth, "MMM", null).Month;
                bool crosses = from > to;

                bool inQuarter = !crosses
                    ? (currentMonth >= from && currentMonth <= to)
                    : (currentMonth >= from || currentMonth <= to);

                if (inQuarter)
                {
                    activeQuarter = q;
                    break;
                }
            }

            if (activeQuarter == null)
                return (Enumerable.Empty<QuarterlyGoalGetDto>(), Enumerable.Empty<QuarterlyReviewGetDto>());

            var activeQid = activeQuarter.Qid;
            var q4 = quarters.Last();

            // Include all quarters up to active
            var cumulativeQuarterIds = quarters
                .Where(q => q.Qid <= activeQid)
                .Select(q => q.Qid)
                .ToList();

            // Filter goals/reviews for these quarters
            var fiscalGoals = goals
                .Where(g => g.QidNavigation != null && cumulativeQuarterIds.Contains(g.QidNavigation.Qid))
                .OrderBy(g => g.QidNavigation!.Qid)
                .ToList();

            var fiscalReviews = reviews
                .Where(r => r.QidNavigation != null && cumulativeQuarterIds.Contains(r.QidNavigation.Qid))
                .OrderBy(r => r.QidNavigation!.Qid)
                .ToList();

            // Add annual review when Q4 starts
            if (activeQuarter.Qid == q4.Qid)
            {
                var annual = reviews
                    .Where(r =>
                        (r.ReviewTitle ?? "").Contains("Annual Review", StringComparison.OrdinalIgnoreCase) &&
                        r.CreatedAt >= fiscalStart && r.CreatedAt <= fiscalEnd)
                    .ToList();

                fiscalReviews.AddRange(annual);
            }

            // Map Goals → DTO
            var goalDtos = fiscalGoals.Select(g => new QuarterlyGoalGetDto
            {
                GoalId = g.GoalId,
                GoalTitle = g.GoalTitle,
                YearRange = g.YearRange,
                CreatedAt = g.CreatedAt,
                IsActive = g.IsActive,
                QuarterTitle = g.QidNavigation?.Title,
                CompanyId = companyId.ToString(),
                CompanyName = companyName
            }).ToList();

            // Map Reviews → DTO
            var reviewDtos = fiscalReviews.Select(r => new QuarterlyReviewGetDto
            {
                ReviewId = r.ReviewId,
                ReviewTitle = r.ReviewTitle,
                YearRange = r.YearRange,
                CreatedAt = r.CreatedAt,
                IsActive = r.IsActive,
                QuarterTitle = r.QidNavigation?.Title,
                CompanyId = companyId.ToString(),
                CompanyName = companyName
            }).ToList();

            return (goalDtos, reviewDtos);
        }


        #endregion

        public async Task AddGoalKraAsync(GoalKraDto dto, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(dto.KraTitle))
                throw new ArgumentException("KRA Title cannot be empty.");
            if (dto.WeightagePercent <= 0)
                throw new ArgumentException("Weightage must be positive.");

            var pendingStatus = await _repo.GetStatusByActionAsync("Pending with Manager", ct)
                ?? throw new InvalidOperationException("Pending with Manager status not configured.");

            var entity = new GoalKra
            {
                GoalId = dto.GoalId,
                UserId = dto.UserId,
                KraTitle = dto.KraTitle,
                WeightagePercent = dto.WeightagePercent,
                KpiDescription = dto.KpiDescription,
                MeasurementCriteria = dto.MeasurementCriteria,
                Remarks = dto.Remarks,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                StatusId = pendingStatus.StatusId,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.AddGoalKraAsync(entity, ct);

            await _audit.AddAsync(
                TableConstants.GoalKra,
                entity.Kraid.ToString(),
                null,
                entity,
                "Goal KRA created (Pending with Manager)",
                userId,
                ct);

        }

        // hr approve or reject the goals
        public async Task ReviewGoalKraAsync(int kraId, int managerUserId, string action, CancellationToken ct = default)
        {
            var goalKra = await _repo.GetGoalKraByIdAsync(kraId, ct)
                ?? throw new KeyNotFoundException($"GoalKra {kraId} not found.");


            var pendingStatus = await _repo.GetStatusByActionAsync("Pending with Manager", ct)
                ?? throw new InvalidOperationException("Pending with Manager status not configured.");


            if (goalKra.StatusId != pendingStatus.StatusId)
                throw new InvalidOperationException("GoalKra is not in Pending with Manager status.");

            var user = await _repo.GetUserWithManagerAsync(goalKra.UserId, ct)
                ?? throw new KeyNotFoundException($"User {goalKra.UserId} not found.");

            if (user.ReportingTo != managerUserId)
                throw new UnauthorizedAccessException("Only the reporting manager can review this KRA.");

            Status? newStatus;
            string auditMessage;

            if (action.Equals("Approve", StringComparison.OrdinalIgnoreCase))
            {
                newStatus = await _repo.GetStatusByActionAsync("Completed", ct)
                    ?? throw new InvalidOperationException("Completed status not configured.");
                auditMessage = "Goal KRA approved (Completed)";
            }

            else if (action.Equals("Reject", StringComparison.OrdinalIgnoreCase))
            {
                newStatus = await _repo.GetStatusByActionAsync("Rejected by Manager", ct)
                    ?? throw new InvalidOperationException("Rejected status not configured.");
                auditMessage = "Goal KRA rejected by Manager";
            }

            else
            {
                throw new ArgumentException("Invalid action. Must be Approve or Reject.");
            }

            goalKra.StatusId = newStatus.StatusId;  
            goalKra.EditedBy = managerUserId;
            goalKra.EditedAt = DateTime.UtcNow;

            await _repo.UpdateGoalKraAsync(goalKra, ct);

            await _audit.AddAsync(
                TableConstants.GoalKra,
                goalKra.Kraid.ToString(),
                null,
                goalKra,
                auditMessage,
                managerUserId,
                ct);

        }

        // list all the users goals kra list to Reporting Manager

        public async Task<PagedResult<ManagerGoalKraGetDto>> GetManagerGoalAndKrasAsync(
    int managerId,
    int goalId,
    string? search,
    int pageNumber,
    int pageSize,
    CancellationToken ct = default)
        {
            var (goals, employees, kras, companyName, companyId) = await _repo.GetManagerGoalAndKrasAsync(managerId, goalId, search, pageNumber, pageSize, ct);

            var goal = goals.FirstOrDefault();
            if (goal == null)
                return new PagedResult<ManagerGoalKraGetDto>
                {
                    Items = Enumerable.Empty<ManagerGoalKraGetDto>(),
                    TotalCount = 0,
                    PageNo = pageNumber,
                    PageSize = pageSize
                };

            // Only employees who actually submitted KRAs
            var submittedUserIds = kras.Select(k => k.UserId).Distinct().ToList();
            var filteredEmployees = employees.Where(e => submittedUserIds.Contains(e.UserId)).ToList();

            var result = filteredEmployees.Select(emp =>
            {
                var empKras = kras.Where(k => k.UserId == emp.UserId).ToList();

                string status;
                if (empKras.All(k => k.Status.StatusAction == "Completed"))
                    status = "Completed";
                else if (empKras.Any(k => k.Status.StatusAction == "Rejected by Manager"))
                    status = "Rejected";
                else
                    status = "Pending";

                return new ManagerGoalKraGetDto
                {
                    EmployeeId = emp.UserId,
                    EmployeeName = emp.UserName,
                    Department = emp.Department?.DepartmentName,
                    Designation = emp.Designation?.DesignationName,
                    CompanyId = companyId,
                    GoalId = goal.GoalId,
                    GoalTitle = goal.GoalTitle,
                    QuarterTitle = goal.QidNavigation?.Title,
                    YearRange = goal.YearRange,
                    CompanyName = companyName,
                    StatusText = status,
                    Kras = empKras.Select(k => new GoalKraGetDto
                    {
                        Kraid = k.Kraid,
                        GoalId = k.GoalId,
                        UserId = k.UserId,
                        KraTitle = k.KraTitle,
                        WeightagePercent = k.WeightagePercent,
                        KpiDescription = k.KpiDescription,
                        MeasurementCriteria = k.MeasurementCriteria,
                        Remarks = k.Remarks,
                        StatusId = k.StatusId,
                        StatusName = k.Status?.StatusAction,
                        StartDate = k.StartDate,
                        EndDate = k.EndDate,
                        CreatedAt = k.CreatedAt,
                        EditedAt = k.EditedAt,
                        CreatedByUserName = k.CreatedByNavigation?.UserName,
                        EditedByUserName = k.EditedByNavigation?.UserName
                    }).ToList()
                };
            }).ToList();

            return new PagedResult<ManagerGoalKraGetDto>
            {
                Items = result,
                TotalCount = employees.Count(),
                PageNo = pageNumber,
                PageSize = pageSize
            };
        }



    }
}
