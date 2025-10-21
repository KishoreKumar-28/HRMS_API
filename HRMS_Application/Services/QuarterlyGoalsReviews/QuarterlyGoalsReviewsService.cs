using HRMS_Application.Interfaces.QuarterlyGoalsReviews;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.QuarterlyGoalsReview;
using HRMS_Domain.Models.DTOs.QuarterMaster;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.QuarterlyGoalsReviewsRepository;
using HRMS_Infrastructure.Repository.QuarterlyGoalsReviewsRepository;
using Microsoft.Extensions.Configuration;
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
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _config;

        public QuarterlyGoalsReviewsService(IQuarterlyGoalsReviewsRepository repo, IAuditRepository audit, IEmailSender emailSender)
        {
            _repo = repo;
            _audit = audit;
            _emailSender = emailSender;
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
                    var totalWeightage = relatedKras.Sum(k => k.WeightagePercent);

                    if (totalWeightage < 100)
                        status = "Pending with Me";
                    else if (totalWeightage == 100)
                        status = "Pending with Reporting Manager";
                    else
                        status = "Invalid Weightage Configuration";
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

            var totalWeightage = await _repo.GetTotalKraWeightageAsync(dto.GoalId, ct);
            if (totalWeightage + dto.WeightagePercent > 100)
                throw new InvalidOperationException($"Total weightage cannot exceed 100%. Current total: {totalWeightage}%.");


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


            var newTotal = totalWeightage + dto.WeightagePercent;
            if (newTotal == 100)
            {
                var employee = await _repo.GetUserWithManagerAsync(dto.UserId, ct);
                if (employee?.ReportingToNavigation == null) return;

                var manager = employee.ReportingToNavigation;

                string baseUrl = _config["GoalKra:BaseUrl"]
                 ?? throw new InvalidOperationException("GoalKra BaseUrl not configured.");

                string approveUrl = $"{baseUrl}/api/QuarterlyGoalsReviews/{entity.Kraid}/review?action=approve";
                string rejectUrl = $"{baseUrl}/api/QuarterlyGoalsReviews/{entity.Kraid}/review?action=reject";

                var html = EmailTemplates.BuildKraSubmissionEmail(
                    managerName: manager.UserName,
                    employeeName: employee.UserName,
                    designation: employee.Designation?.DesignationName ?? "Employee",
                    kraTitle: entity.KraTitle,
                    description: entity.KpiDescription,
                    weightage: entity.WeightagePercent,
                    approveUrl: approveUrl,
                    rejectUrl: rejectUrl
                );

                await _emailSender.SendEmailAsync(
                    manager.Email,
                    $"KRA Approval Required – {employee.UserName}",
                    html,
                    ct);
            }

        }

        //  approve or reject the goals
        public async Task ReviewGoalKraAsync(int goalId, int userId, int managerUserId, string action, CancellationToken ct = default)
        {
            // Fetch all KRAs for this goal and user
            var userKras = await _repo.GetGoalKrasByGoalAndUserAsync(goalId, userId, ct);
            if (!userKras.Any())
                throw new KeyNotFoundException($"No KRAs found for GoalId={goalId} and UserId={userId}.");

            // Pick one representative KRA (for audit & email reference)
            var sampleKra = userKras.First();

            // Verify manager access
            var employee = await _repo.GetUserWithManagerAsync(userId, ct)
                ?? throw new KeyNotFoundException($"User {userId} not found.");

            if (employee.ReportingTo != managerUserId)
                throw new UnauthorizedAccessException("Only the reporting manager can review KRAs for this user.");

            // Check goal cycle validity

            var (goals, reviews, kras, companyName, quarters, fiscalStart, fiscalEnd)
                = await _repo.GetCurrentYearGoalsAndReviewsAsync(userId, ct);

            if (DateTime.UtcNow > fiscalEnd)
                throw new InvalidOperationException(
                    $"The goal cycle for {companyName} has ended on {fiscalEnd:dd-MMM-yyyy}. " +
                    $"You cannot approve KRAs after the cycle end date."
                );

            // Validate current status
            var pendingStatus = await _repo.GetStatusByActionAsync("Pending with Manager", ct)
                ?? throw new InvalidOperationException("Pending with Manager status not configured.");

            if (!userKras.All(k => k.StatusId == pendingStatus.StatusId))
                throw new InvalidOperationException("Some KRAs are not in 'Pending with Manager' status and cannot be reviewed.");

            // Setup status variables
            Status? newStatus;
            string auditMessage;
            string decisionText;

            if (action.Equals("Approve", StringComparison.OrdinalIgnoreCase))
            {
                // Check total weightage = 100% before approval
                decimal totalWeightage = userKras.Sum(k => k.WeightagePercent);
                if (totalWeightage != 100)
                {
                    throw new InvalidOperationException(
                        $"Cannot approve. Total KRA weightage for this goal is {totalWeightage}%. It must equal 100% before approval."
                    );
                }

                newStatus = await _repo.GetStatusByActionAsync("Completed", ct)
                    ?? throw new InvalidOperationException("Completed status not configured.");
                auditMessage = $"All KRAs for GoalId={goalId} approved (Completed)";
                decisionText = "approved";
            }
            else if (action.Equals("Reject", StringComparison.OrdinalIgnoreCase))
            {
                newStatus = await _repo.GetStatusByActionAsync("Rejected by Manager", ct)
                    ?? throw new InvalidOperationException("Rejected status not configured.");
                auditMessage = $"All KRAs for GoalId={goalId} rejected by Manager";
                decisionText = "rejected";
            }
            else
            {
                throw new ArgumentException("Invalid action. Must be Approve or Reject.");
            }

            // Update all KRAs
            foreach (var kra in userKras)
            {
                kra.StatusId = newStatus.StatusId;
                kra.EditedBy = managerUserId;
                kra.EditedAt = DateTime.UtcNow;
                await _repo.UpdateGoalKraAsync(kra, ct);
            }

            // Audit entry
            await _audit.AddAsync(
                TableConstants.GoalKra,
                $"GoalId={goalId}-UserId={userId}",
                null,
                userKras.Select(k => new
                {
                    k.Kraid,
                    k.GoalId,
                    k.UserId,
                    k.StatusId,
                    k.EditedBy,
                    k.EditedAt
                }),
                auditMessage,
                managerUserId,
                ct
            );

            // Send email notification
            var manager = employee.ReportingToNavigation;
            if (manager == null || string.IsNullOrEmpty(employee.Email))
                return;

            string goalTitle = sampleKra.Goal?.GoalTitle ?? $"Goal {goalId}";
            string subject = $"Your KRAs for {goalTitle} have been {decisionText} by your Manager";

            string body = EmailTemplates.BuildKraDecisionEmail(
                employeeName: employee.UserName,
                managerName: manager.UserName,
                goalTitle: goalTitle,
                decision: decisionText,
                remarks: sampleKra.Remarks ?? string.Empty
            );

            await _emailSender.SendEmailAsync(employee.Email, subject, body, ct);
        }


        // list all the users goals kra list to Reporting Manager

        public async Task<PagedResult<ManagerGoalKraGetDto>> GetManagerGoalAndKrasAsync(
            int managerId,
            int goalId,
            int? userId,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken ct = default)
        {
            var (goals, employees, kras, companyName, companyId) =
                await _repo.GetManagerGoalAndKrasAsync(managerId, goalId, userId, search, pageNumber, pageSize, ct);

            var goal = goals.FirstOrDefault();
            if (goal == null)
            {
                return new PagedResult<ManagerGoalKraGetDto>
                {
                    Items = Enumerable.Empty<ManagerGoalKraGetDto>(),
                    TotalCount = 0,
                    PageNo = pageNumber,
                    PageSize = pageSize
                };
            }

            // If a specific userId is passed — show only that user’s goals
            if (userId.HasValue && userId.Value > 0)
            {
                var emp = employees.FirstOrDefault(e => e.UserId == userId.Value);
                var empKras = kras.Where(k => k.UserId == userId.Value).ToList();

                if (emp == null)
                {
                    return new PagedResult<ManagerGoalKraGetDto>
                    {
                        Items = Enumerable.Empty<ManagerGoalKraGetDto>(),
                        TotalCount = 0
                    };
                }

                string userStatus = empKras.Any() ? "Submitted" : "Pending with User";

                string approveStatus;
                if (!empKras.Any())
                    approveStatus = "Not yet submitted";
                else if (empKras.All(k => k.Status?.StatusAction == "Completed"))
                    approveStatus = "Approved";
                else if (empKras.Any(k => k.Status?.StatusAction == "Rejected by Manager"))
                    approveStatus = "Rejected";
                else if (empKras.Any(k => k.Status?.StatusAction == "Pending with Manager"))
                    approveStatus = "Pending with Manager";
                else
                    approveStatus = "In Progress";

                var dto = new ManagerGoalKraGetDto
                {
                    EmployeeId = emp.UserId,
                    EmployeeName = emp.UserName,
                    Department = emp.Department?.DepartmentName,
                    Designation = emp.Designation?.DesignationName,
                    CompanyId = companyId,
                    CompanyName = companyName,
                    GoalId = goal.GoalId,
                    GoalTitle = goal.GoalTitle,
                    QuarterTitle = goal.QidNavigation?.Title,
                    YearRange = goal.YearRange,
                    UserStatus = userStatus,
                    ApproveStatus = approveStatus,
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

                return new PagedResult<ManagerGoalKraGetDto>
                {
                    Items = new[] { dto },
                    TotalCount = 1,
                    PageNo = 1,
                    PageSize = 1
                };
            }

            // 2️⃣ Otherwise — list all employees under this manager
            var result = employees.Select(emp =>
            {
                var empKras = kras.Where(k => k.UserId == emp.UserId).ToList();

                string userStatus = empKras.Any() ? "Submitted" : "Pending with User";

                string approveStatus;
                if (!empKras.Any())
                    approveStatus = "Not yet submitted";
                else if (empKras.All(k => k.Status?.StatusAction == "Completed"))
                    approveStatus = "Approved";
                else if (empKras.Any(k => k.Status?.StatusAction == "Rejected by Manager"))
                    approveStatus = "Rejected";
                else if (empKras.Any(k => k.Status?.StatusAction == "Pending with Manager"))
                    approveStatus = "Pending with Manager";
                else
                    approveStatus = "In Progress";

                return new ManagerGoalKraGetDto
                {
                    EmployeeId = emp.UserId,
                    EmployeeName = emp.UserName,
                    Department = emp.Department?.DepartmentName,
                    Designation = emp.Designation?.DesignationName,
                    CompanyId = companyId,
                    CompanyName = companyName,
                    GoalId = goal.GoalId,
                    GoalTitle = goal.GoalTitle,
                    QuarterTitle = goal.QidNavigation?.Title,
                    YearRange = goal.YearRange,
                    UserStatus = userStatus,
                    ApproveStatus = approveStatus,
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


        #region  Master for list Rating Definition

        public async Task CreateRatingDefinitionAsync(RatingDefinitionCreateDto dto, int userId, CancellationToken ct = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var entity = new RatingDefinition
            {
                RatingName = dto.RatingName,
                Score = dto.Score,
                Description = dto.Description,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.AddRatingDefinitionAsync(entity, ct);
        }

        public async Task<IEnumerable<RatingDefinitionGetDto>> GetRatingDefinitionsAsync(short? id = null, CancellationToken ct = default)
        {
            if (id.HasValue)
            {
                var rating = await _repo.GetRatingDefinitionByIdAsync(id.Value, ct);
                if (rating == null)
                    return Enumerable.Empty<RatingDefinitionGetDto>();

                return new List<RatingDefinitionGetDto>
                {
                    new RatingDefinitionGetDto
                    {
                        RatingId = rating.RatingId,
                        RatingName = rating.RatingName,
                        Score = rating.Score,
                        Description = rating.Description,
                        IsActive = rating.IsActive,
                        CreatedAt = rating.CreatedAt,
                        EditedAt = rating.EditedAt
                    }
                };
            }

            var all = await _repo.GetAllRatingDefinitionsAsync(ct);
            return all.Select(r => new RatingDefinitionGetDto
            {
                RatingId = r.RatingId,
                RatingName = r.RatingName,
                Score = r.Score,
                Description = r.Description,
                IsActive = r.IsActive,
                CreatedAt = r.CreatedAt,
                EditedAt = r.EditedAt
            });
        }

        #endregion



        #region Goal Kra review methods interface
        public async Task CreateKraReviewAsync(GoalKraReviewCreateDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));

            // Validate if the KRA exists
            var kra = await _repo.GetGoalKraByIdAsync(dto.KraId, userId, ct);
            if (kra == null)
                throw new KeyNotFoundException($"KRA with Id {dto.KraId} not found.");

            // Check if the review already exists for this KRA and user
            bool reviewExists = await _repo.IsKraReviewExistsAsync(dto.KraId, userId, ct);
            if (reviewExists)
                throw new InvalidOperationException("You have already submitted a review for this KRA.");

            // Fetch “Pending with Me” status
            var pendingStatus = await _repo.GetStatusByActionAsync("Pending with Me", ct)
                ?? throw new InvalidOperationException("Pending with Me status not configured.");

            var review = new GoalKrareview
            {
                Kraid = dto.KraId,
                ReviewerId = userId,
                EvaluationType = "Workforce",
                RatingId = dto.RatingId,
                SummaryComment = dto.SummaryComment,
                StatusId = pendingStatus.StatusId,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddKraReviewAsync(review, ct);

            if (!string.IsNullOrWhiteSpace(dto.CommentText))
            {
                var comment = new GoalKrareviewComment
                {
                    ReviewId = review.ReviewId,
                    CommentText = dto.CommentText,
                    UserId = userId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                await _repo.AddGoalKraReviewCommentAsync(comment, ct);
               
            }

            await _audit.AddAsync(
                   TableConstants.GoalKrareview,
                   review.ReviewId.ToString(),
                   null,
                   review,
                   "Employee submitted KRA Review (Pending with Me)",
                   userId,
                   ct
                   );
        }

        #endregion

    }
}
