using HRMS_Application.Interfaces.QuarterlyGoalsReviews;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.QuarterlyGoalsReview;
using HRMS_Domain.Models.DTOs.QuarterlyGoalsReviews;
using HRMS_Domain.Models.DTOs.QuarterMaster;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.QuarterlyGoalsReviewsRepository;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.Extensions.Configuration;
using SkiaSharp;
using System.Globalization;

namespace HRMS_Application.Services.QuarterlyGoalsReview
{
    public class QuarterlyGoalsReviewsService : IQuarterlyGoalsReviewsService
    {
        private readonly IQuarterlyGoalsReviewsRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _config;
        private readonly IUserManagement _userRepo;
        private readonly CurrentUserAccessor _user;

        public QuarterlyGoalsReviewsService(IQuarterlyGoalsReviewsRepository repo, IAuditRepository audit, IEmailSender emailSender, IUserManagement userRepo, CurrentUserAccessor currentUserAccessor)
        {
            _repo = repo;
            _audit = audit;
            _emailSender = emailSender;
            _userRepo = userRepo;
            _user = currentUserAccessor;
        }

        #region addGoalAndReview
        public async Task CreateGoalAndReviewAsync(QuarterlyGoalReviewDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));

            var existingGoal = await _repo.GetGoalByQuarterAndYearAsync(dto.Qid, dto.YearRange, ct);

            if (existingGoal != null)
            {
                existingGoal.EditedBy = userId;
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
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };

                await _repo.AddGoal(goal, ct);
            }

            var existingReview = await _repo.GetReviewByQuarterAndYearAsync(dto.Qid, dto.YearRange, ct);

            if (existingReview != null)
            {
                existingReview.EditedBy = userId;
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
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };
                await _repo.AddReviews(review, ct);
            }
        }

        #endregion

        public async Task<(IEnumerable<QuarterlyGoalGetDto> Goals,
                           IEnumerable<QuarterlyReviewGetDto> Reviews)>
        GetCurrentYearGoalsAndReviewsAsync(
            int userId,
            CancellationToken cancellationToken = default)
        {
            var (goals, reviews, kras, companyName, quarters,
                 fiscalStart, fiscalEnd, annualReviews, joiningDate)
                = await _repo.GetCurrentYearGoalsAndReviewsAsync(userId, cancellationToken);

            if (!quarters.Any())
                return (Enumerable.Empty<QuarterlyGoalGetDto>(),
                        Enumerable.Empty<QuarterlyReviewGetDto>());

            var effectiveJoinDate = joiningDate.HasValue
                ? joiningDate.Value.ToDateTime(TimeOnly.MinValue)
                : fiscalStart;

            var eligibleQuarters = quarters
                .Where(q =>
                {
                    var (_, end) = GetQuarterDateRange(q, fiscalStart);
                    return effectiveJoinDate <= end;
                })
                .OrderBy(q => q.Qid)
                .ToList();

            if (!eligibleQuarters.Any())
                return (Enumerable.Empty<QuarterlyGoalGetDto>(),
                        Enumerable.Empty<QuarterlyReviewGetDto>());

            var firstEligibleQuarter = eligibleQuarters.First();

            var today = DateTime.UtcNow;
            var activeQuarter = eligibleQuarters.FirstOrDefault(q =>
            {
                var (start, end) = GetQuarterDateRange(q, fiscalStart);
                return today >= start && today <= end;
            });

            if (activeQuarter == null)
                return (Enumerable.Empty<QuarterlyGoalGetDto>(),
                        Enumerable.Empty<QuarterlyReviewGetDto>());

            var validQuarterIds = eligibleQuarters
                .Where(q => q.Qid <= activeQuarter.Qid)
                .Select(q => q.Qid)
                .ToList();

            var goalDtos = new List<QuarterlyGoalGetDto>();

            foreach (var g in goals
                .Where(g => validQuarterIds.Contains(g.Qid))
                .OrderBy(g => g.Qid))
            {
                var relatedKras = kras.Where(k => k.GoalId == g.GoalId).ToList();

                string status = TableConstants.PendingWithMe;
                if (relatedKras.Any())
                {
                    var statuses = relatedKras
                        .Select(k => k.Status?.StatusAction?.ToLowerInvariant())
                        .ToList();

                    if (statuses.All(s => s == TableConstants.Completed.ToLowerInvariant()))
                        status = TableConstants.Completed;
                    else if (statuses.Any(s => s == TableConstants.PendingWithManager.ToLowerInvariant()))
                        status = TableConstants.PendingWithManager;
                }

                bool showField;

                if (g.Qid == firstEligibleQuarter.Qid)
                {
                    showField = true;
                }
                else
                {
                    var previousQuarter = eligibleQuarters
                        .Where(q => q.Qid < g.Qid)
                        .OrderByDescending(q => q.Qid)
                        .FirstOrDefault();

                    showField = false;

                    if (previousQuarter != null)
                    {
                        var previousReview = reviews
                            .FirstOrDefault(r => r.Qid == previousQuarter.Qid);

                        if (previousReview != null)
                        {
                            var (reviewItems, _) =
                                await _repo.GetReviewStatusForListAsync(
                                    previousReview.ReviewId,
                                    userId,
                                    cancellationToken);

                            showField = reviewItems.Any(x =>
                                x.Status?.StatusAction == TableConstants.PendingHrManager ||
                                x.Status?.StatusAction == TableConstants.Completed);
                        }
                    }
                }

                goalDtos.Add(new QuarterlyGoalGetDto
                {
                    GoalId = g.GoalId,
                    GoalTitle = g.GoalTitle,
                    YearRange = g.YearRange,
                    CreatedAt = g.CreatedAt,
                    IsActive = g.IsActive,
                    QuarterTitle = g.QidNavigation.Title,
                    CompanyId = g.QidNavigation.CompanyId.ToString(),
                    CompanyName = companyName,
                    StatusText = status,
                    ShowField = showField
                });
            }

            var lastEligibleQuarter = eligibleQuarters.Last();

            var q4Review = reviews.FirstOrDefault(r =>
                r.Qid == lastEligibleQuarter.Qid);

            bool isQ4ReviewApprovedOrPendingHr = false;

            if (q4Review != null)
            {
                var (q4ReviewItems, _) =
                    await _repo.GetReviewStatusForListAsync(
                        q4Review.ReviewId,
                        userId,
                        cancellationToken);

                isQ4ReviewApprovedOrPendingHr =
                    q4ReviewItems.Any(x =>
                        x.Status?.StatusAction == TableConstants.PendingHrManager ||
                        x.Status?.StatusAction == TableConstants.Completed);
            }

            var reviewDtos = new List<QuarterlyReviewGetDto>();

            foreach (var r in reviews
                .Where(r => validQuarterIds.Contains(r.Qid))
                .OrderBy(r => r.Qid))
            {
                var (reviewItems, signOff) =
                    await _repo.GetReviewStatusForListAsync(
                        r.ReviewId,
                        userId,
                        cancellationToken);

                string statusText;
                string methodChange = "POST";

                var annualReview =
                    annualReviews.FirstOrDefault(a => a.QuarterlyReviewId == r.ReviewId);

                bool isAnnualReview =
                    annualReview != null ||
                    r.ReviewTitle.StartsWith("Annual", StringComparison.OrdinalIgnoreCase) ||
                    r.AnnualReviews.Any(ar => ar.IsActive == true);

                if (annualReview != null)
                {
                    statusText = annualReview.Status?.StatusAction ?? "Draft";
                    methodChange = statusText.Equals("Draft", StringComparison.OrdinalIgnoreCase)
                        ? "POST"
                        : "GET";
                }
                else if (!reviewItems.Any())
                    statusText = TableConstants.PendingWithMe;
                else if (reviewItems.Any(x => x.Status?.StatusAction == TableConstants.PendingHrManager))
                    statusText = TableConstants.PendingHrManager;
                else if (reviewItems.Any(x => x.Status?.StatusAction == TableConstants.PendingWithManager))
                    statusText = TableConstants.PendingWithManager;
                else if (signOff == null)
                    statusText = "In Progress";
                else
                    statusText = TableConstants.Completed;

                bool showField;

                if (isAnnualReview)
                {
                    showField = isQ4ReviewApprovedOrPendingHr;
                }
                else
                {
                    showField = goalDtos.Any(g =>
                        g.QuarterTitle == r.QidNavigation.Title &&
                        g.StatusText == TableConstants.Completed);
                }

                reviewDtos.Add(new QuarterlyReviewGetDto
                {
                    ReviewId = r.ReviewId,
                    ReviewTitle = r.ReviewTitle,
                    YearRange = r.YearRange,
                    CreatedAt = r.CreatedAt,
                    IsActive = r.IsActive,
                    ShowField = showField,
                    QuarterTitle = annualReview != null ? "Annual" : r.QidNavigation.Title,
                    CompanyId = r.QidNavigation.CompanyId.ToString(),
                    CompanyName = companyName,
                    StatusText = statusText,
                    MethodChange = methodChange,
                    AnnualReviewId =
                        annualReview?.AnnualReviewId ??
                        r.AnnualReviews.FirstOrDefault(ar => ar.IsActive == true)?.AnnualReviewId,
                    IsAnnualReview = isAnnualReview
                });
            }

            return (goalDtos, reviewDtos);
        }



        private static (DateTime Start, DateTime End) GetQuarterDateRange(
    QuarterMaster q,
    DateTime fiscalStart)
        {
            int fromMonth = DateTime.ParseExact(q.FromMonth, "MMM", CultureInfo.InvariantCulture).Month;
            int toMonth = DateTime.ParseExact(q.EndMonth, "MMM", CultureInfo.InvariantCulture).Month;

            int year = fiscalStart.Year;
            if (fromMonth < fiscalStart.Month)
                year++;

            var start = new DateTime(year, fromMonth, 1);

            int endYear = toMonth < fromMonth ? year + 1 : year;
            var end = new DateTime(endYear, toMonth, DateTime.DaysInMonth(endYear, toMonth));

            return (start, end);
        }



        public async Task<QuarterlyGoalGetDto?> GetGoalDetailsByIdAsync(int goalId, int userId, CancellationToken ct = default)
        {
            var (goal, kras, companyName) = await _repo.GetGoalWithKrasByUserAsync(goalId, userId, ct);

            if (goal == null)
                return null;

            string status = TableConstants.PendingWithMe;   

            if (kras.Any())
            {
                var kraStatuses = kras
                    .Select(k => (k.Status?.StatusAction ?? "").Trim().ToLowerInvariant())
                    .ToList();

                if (kraStatuses.All(s => s == TableConstants.Completed.ToLowerInvariant()))
                {
                    status = TableConstants.Completed;
                }
                else if (kraStatuses.Any(s => s.Contains(TableConstants.Manager.ToLowerInvariant())))
                {
                    status = TableConstants.PendingWithManager;
                }
                else
                {
                    status = TableConstants.PendingWithMe;
                }
            }

            var goalDto = new QuarterlyGoalGetDto
            {
                GoalId = goal.GoalId,
                GoalTitle = goal.GoalTitle,
                YearRange = goal.YearRange,
                CreatedAt = goal.CreatedAt,
                IsActive = goal.IsActive,
                QuarterTitle = goal.QidNavigation?.Title,
                CompanyId = goal.QidNavigation?.CompanyId.ToString(),
                CompanyName = companyName,
                StatusText = status,
                Kras = kras.Select(k => new GoalKraGetDto
                {
                    Kraid = k.Kraid,
                    GoalId = k.GoalId,
                    UserId = k.UserId,
                    StatusId = k.StatusId,
                    StatusName = k.Status?.StatusAction ?? string.Empty,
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

            return goalDto;
        }


        #region quarters1to4


        public async Task<List<ManagerCycleGoalsReviewsDto>>
        GetManagerQuarterGoalsAndReviewsAsync(
            int managerId,
            CancellationToken cancellationToken = default)
        {
            var (cycles, quarters, goals, reviews, companyName, companyId)
                = await _repo.GetManagerQuarterGoalsAndReviewsAsync(managerId, cancellationToken);

            var result = new List<ManagerCycleGoalsReviewsDto>();

            foreach (var cycle in cycles)
            {
                var cycleQuarterIds = quarters
                    .Where(q => q.CycleId == cycle.CycleId)
                    .Select(q => q.Qid)
                    .ToList();

                var cycleGoals = goals
                    .Where(g => cycleQuarterIds.Contains(g.Qid))
                    .OrderBy(g => g.Qid)
                    .Select(g => new QuarterlyGoalGetDto
                    {
                        GoalId = g.GoalId,
                        GoalTitle = g.GoalTitle,
                        YearRange = g.YearRange,
                        CreatedAt = g.CreatedAt,
                        IsActive = g.IsActive,
                        QuarterTitle = g.QidNavigation.Title,
                        CompanyId = companyId.ToString(),
                        CompanyName = companyName
                    })
                    .ToList();

                var cycleReviews = reviews
                    .Where(r => cycleQuarterIds.Contains(r.Qid))
                    .OrderBy(r => r.ReviewTitle.Contains("Annual") ? 99 : r.Qid)
                    .Select(r => new QuarterlyReviewGetDto
                    {
                        ReviewId = r.ReviewId,
                        ReviewTitle = r.ReviewTitle,
                        YearRange = r.YearRange,
                        CreatedAt = r.CreatedAt,
                        IsActive = r.IsActive,
                        QuarterTitle = r.QidNavigation.Title,
                        CompanyId = companyId.ToString(),
                        CompanyName = companyName,
                        AnnualReviewId = r.AnnualReviews.FirstOrDefault(ar => ar.IsActive == true) ?.AnnualReviewId
                    })
                    .ToList();

                result.Add(new ManagerCycleGoalsReviewsDto
                {
                    CycleId = cycle.CycleId,
                    CycleName = cycle.CycleName,
                    Goals = cycleGoals,
                    Reviews = cycleReviews
                });
            }

            return result;
        }



        #endregion

        public async Task AddGoalKrasBulkAsync(GoalKraBulkCreateDto dto, int userId, CancellationToken ct = default)
        {

            bool canCreateGoals =
                await _repo.CanCreateGoalsForQuarterAsync(dto.GoalId, dto.UserId, ct);

            if (!canCreateGoals)
                throw new InvalidOperationException(
                    "Complete the previous review before creating new one."
                );

            // Validate inputs
            if (dto.Kras == null || dto.Kras.Count == 0)
                throw new ArgumentException("At least one KRA must be provided.");

            // Validate individual KRAs
            foreach (var k in dto.Kras)
            {
                if (string.IsNullOrWhiteSpace(k.KraTitle))
                    throw new ArgumentException("KRA Title cannot be empty.");
                if (k.WeightagePercent <= 0)
                    throw new ArgumentException($"Weightage for '{k.KraTitle}' must be positive.");
                if (k.StartDate > k.EndDate)
                    throw new ArgumentException($"Invalid date range for '{k.KraTitle}'.");
            }

            // Get current total weightage from DB
            var totalWeightage = await _repo.GetTotalKraWeightageAsync(dto.GoalId, userId, ct);
            var newWeightage = dto.Kras.Sum(x => x.WeightagePercent);
            var finalTotal = totalWeightage + newWeightage;

            if (finalTotal != 100)
            {
                throw new InvalidOperationException(
                    $"Total KRA weightage must be exactly 100%. " +
                    $"Current: {totalWeightage}%, Adding: {newWeightage}%, Final: {finalTotal}%."
                );
            }

            // Get status “Pending with Manager”
            var pendingStatus = await _repo.GetStatusByActionAsync("Pending with Manager", ct)
                ?? throw new InvalidOperationException("Pending with Manager status not configured.");

            // Loop & Save each KRA through repository
            foreach (var k in dto.Kras)
            {
                var entity = new GoalKra
                {
                    GoalId = dto.GoalId,
                    UserId = dto.UserId,
                    KraTitle = k.KraTitle,
                    WeightagePercent = k.WeightagePercent,
                    KpiDescription = k.KpiDescription,
                    MeasurementCriteria = k.MeasurementCriteria,
                    Remarks = k.Remarks,
                    StartDate = k.StartDate,
                    EndDate = k.EndDate,
                    StatusId = pendingStatus.StatusId,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                await _repo.AddGoalKraAsync(entity, ct);

                // audit for each KRA
                await _audit.AddAsync(
                    TableConstants.GoalKra,
                    entity.Kraid.ToString(),
                    null,
                    entity,
                    "Goal KRA created (Pending with Manager)",
                    userId,
                    ct
                );
            }

            // After all KRAs inserted — if total weightage reached 100%, send notification
            //if (finalTotal == 100)
            //{
            //    var employee = await _repo.GetUserWithManagerAsync(dto.UserId, ct);
            //    if (employee?.ReportingToNavigation == null) return;

            //    var manager = employee.ReportingToNavigation;

            //    // need to change the base url

            //    string baseUrl = _config["GoalKra:BaseUrl"]
            //        ?? throw new InvalidOperationException("GoalKra BaseUrl not configured.");

            //    string approveUrl = $"{baseUrl}/api/QuarterlyGoalsReviews/{dto.GoalId}/review?action=approve";
            //    string rejectUrl = $"{baseUrl}/api/QuarterlyGoalsReviews/{dto.GoalId}/review?action=reject";

            //    var html = EmailTemplates.BuildKraSubmissionEmail(
            //        managerName: manager.UserName,
            //        employeeName: employee.UserName,
            //        designation: employee.Designation?.DesignationName ?? "Employee",
            //        kraTitle: "All KRAs Submitted",
            //        description: "Employee has submitted all KRAs for this goal.",
            //        weightage: finalTotal,
            //        approveUrl: approveUrl,
            //        rejectUrl: rejectUrl
            //    );

            //    await _emailSender.SendEmailAsync(
            //        manager.Email,
            //        $"KRA Approval Required – {employee.UserName}",
            //        html,
            //        ct);
            //}
        }

        public async Task SubmitSignOffAsync(
        WorkforceSignOffCreateDto dto,
        int employeeUserId,
        CancellationToken ct)
        {
            Guard.NotNull(dto, nameof(dto));

            bool exists = await _repo.IsSignOffExistsAsync(dto.QuarterlyReviewId, employeeUserId, ct);
            if (exists)
                throw new InvalidOperationException(
                    "You have already submitted your sign-off for this quarterly review.");

            // Employee can sign-off ONLY AFTER MANAGER COMPLETES PERFORMANCE POTENTIAL REVIEW
            bool isManagerCompleted = await _repo.IsManagerFinalReviewCompletedAsync(dto.QuarterlyReviewId, employeeUserId, ct);
            if (!isManagerCompleted)
                throw new InvalidOperationException(
                    "You can submit sign-off only after the manager completes the quarterly review.");

            var employee = await _userRepo.GetByIdAsync(employeeUserId, ct)
                ?? throw new KeyNotFoundException($"Employee with ID {employeeUserId} not found.");

            if(!employee.ReportingTo.HasValue)
                throw new InvalidOperationException("Employee does not have a reporting manager assigned.");

            var reviews = await _repo.GetGoalKraReviewsByQuarterAndUserAsync(
                dto.QuarterlyReviewId,
                employeeUserId,
                employee.ReportingTo.Value,
                ct);

            var latestManagerReview = reviews
                .Where(r => r.EvaluationType == TableConstants.ReportingManager)
                .OrderByDescending(r => r.CreatedAt)
                .FirstOrDefault();

            if (latestManagerReview == null)
                throw new InvalidOperationException(
                    "Manager review not found.");

            if (latestManagerReview.Status?.StatusAction == TableConstants.DisputedByEmployee)
                throw new InvalidOperationException(
                    "You cannot submit sign-off while the manager review is disputed.");

            if (latestManagerReview.Status?.StatusAction == TableConstants.PendingHrManager)
                throw new InvalidOperationException(
                    "Sign-off is not allowed after the review has been submitted to HR.");

            if (latestManagerReview.Status?.StatusAction != TableConstants.PendingWithManager)
                throw new InvalidOperationException(
                    "Sign-off is allowed only when the review is pending with the manager.");

            var signoff = new WorkforceSignOffComment
            {
                QuarterlyReviewId = dto.QuarterlyReviewId,
                UserId = employeeUserId,
                CommentText = dto.CommentText,
                IsActive = true,
                CreatedBy = employeeUserId,
                CreatedAt = DateTime.UtcNow
            };
            await _repo.AddSignOffAsync(signoff, ct);
                    

            await _audit.AddAsync(
                TableConstants.WorkforceSignOffComment,
                signoff.SignOffId.ToString(),
                null,
                new
                {
                    signoff.SignOffId,
                    signoff.QuarterlyReviewId,
                    signoff.UserId,
                    signoff.CommentText
                },
                "Employee submitted sign-off acknowledgment.",
                employeeUserId,
                ct
            );
        }

        #region approveRemoveGoals
        public async Task ReviewGoalKraAsync(int goalId, int userId, int managerUserId, string action, CancellationToken ct = default)
        {
            // Fetch all KRAs for this goal and user
            var userKras = await _repo.GetGoalKrasByGoalAndUserAsync(goalId, userId, ct);
            if (!userKras.Any())
                throw new KeyNotFoundException($"No KRAs found for this user");

            // Pick one representative KRA (for audit & email reference)
            var sampleKra = userKras.First();

            // Verify manager access
            var employee = await _repo.GetUserWithManagerAsync(userId, ct)
                ?? throw new KeyNotFoundException($"User {userId} not found.");

            if (employee.ReportingTo != managerUserId)
                throw new UnauthorizedAccessException("Only the reporting manager can review KRAs for this user.");

            // Validate cycle based on GOAL
            var cycle = await _repo.GetCycleByGoalIdAsync(goalId, ct)
                ?? throw new InvalidOperationException("Appraisal cycle not found for this goal.");

            var fiscalStart = cycle.CycleStartDate
                .ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

            var fiscalEnd = cycle.CycleEndDate
                .ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

            if (DateTime.UtcNow > fiscalEnd)
            {
                throw new InvalidOperationException(
                    $"The appraisal cycle '{cycle.CycleName}' ended on {fiscalEnd:dd-MMM-yyyy}. " +
                    $"You cannot approve KRAs after the cycle end."
                );
            }


            // Validate current status
            var pendingStatus = await _repo.GetStatusByActionAsync("Pending with Manager", ct)
                ?? throw new InvalidOperationException("Pending with Manager status not configured.");

            if (!userKras.All(k => k.StatusId == pendingStatus.StatusId))
                throw new InvalidOperationException("Manager has already approved.");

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
            }

            await _repo.UpdateGoalKrasBulkAsync(userKras, ct);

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
            try
            {
                var manager = employee.ReportingToNavigation;

                if (manager != null && !string.IsNullOrWhiteSpace(employee.Email))
                {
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
            }
            catch (Exception ex)
            {            
                await _audit.AddAsync(
                    TableConstants.Email,
                    $"GoalId={goalId}-UserId={userId}",
                    null,
                    new
                    {
                        Error = ex.Message
                    },
                    "Failed to send KRA approval email.",
                    managerUserId,
                    ct
                );
            }
        }

        #endregion

        #region goal's list to manager

        // new goals employee list for manager
        public async Task<PagedResult<ManagerGoalKraGetDto>>
GetManagerEmployeesForGoalAsync(
    int managerId,
    int goalId,
    int? userId,
    string? search,
    int pageNumber,
    int pageSize,
    CancellationToken ct = default)
        {
            var (goal, employees, kras, companyName, companyId, totalCount) =
                await _repo.GetManagerEmployeesForGoalAsync(
                    managerId, goalId, userId, search, pageNumber, pageSize, ct);

            if (goal == null)
                return new PagedResult<ManagerGoalKraGetDto>
                {
                    Items = Enumerable.Empty<ManagerGoalKraGetDto>(),
                    TotalCount = 0,
                    PageNo = pageNumber,
                    PageSize = pageSize
                };

            var items = employees.Select(emp =>
            {
                var empKras = kras.Where(k => k.UserId == emp.UserId).ToList();

                string userStatus =
                    empKras.Any() ? "Submitted" : "Pending with User";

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
                    Kras = new() 
                };
            }).ToList();

            return new PagedResult<ManagerGoalKraGetDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNo = pageNumber,
                PageSize = pageSize
            };
        }

        // goal's of the employee listing to manager

        public async Task<ManagerGoalKraGetDto>
GetManagerEmployeeGoalDetailAsync(
    int managerId,
    int goalId,
    int userId,
    CancellationToken ct)
        {
            var (goal, emp, kras, companyName, companyId) =
                await _repo.GetManagerEmployeeGoalDetailAsync(
                    managerId, goalId, userId, ct);

            string approveStatus;
            if (!kras.Any())
                approveStatus = "Not yet submitted";
            else if (kras.All(k => k.Status?.StatusAction == "Completed"))
                approveStatus = "Approved";
            else if (kras.Any(k => k.Status?.StatusAction == "Rejected by Manager"))
                approveStatus = "Rejected";
            else if (kras.Any(k => k.Status?.StatusAction == "Pending with Manager"))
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
                UserStatus = "Submitted",
                ApproveStatus = approveStatus,
                Kras = kras.Select(k => new GoalKraGetDto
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
                    StatusName = k.Status?.StatusAction ?? "",
                    StartDate = k.StartDate,
                    EndDate = k.EndDate,
                    CreatedAt = k.CreatedAt,
                    EditedAt = k.EditedAt,
                    CreatedByUserName = k.CreatedByNavigation?.UserName,
                    EditedByUserName = k.EditedByNavigation?.UserName
                }).ToList()
            };
        }

        #endregion

        #region RatingDefinition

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



        #region GoalKraReview

        public async Task CreateKraReviewsBulkAsync(GoalKraReviewBulkCreateDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            if (dto.Reviews == null || dto.Reviews.Count == 0)
                throw new ArgumentException("At least one review must be provided.");

            // Validate if Goal exists and all KRAs are complete
            var totalWeightage = await _repo.GetTotalKraWeightageAsync(dto.GoalId, userId, ct);
            if (totalWeightage < 100)
                throw new InvalidOperationException(
                    $"You can only start reviews once all KRAs under this goal reach 100% weightage. Current total: {totalWeightage}%.");

            // Fetch "Pending with Manager" status
            var pendingStatus = await _repo.GetStatusByActionAsync("Pending with Manager", ct)
                ?? throw new InvalidOperationException("Pending with Manager status not configured.");

            // Loop through each review
            foreach (var reviewDto in dto.Reviews)
            {
                // Validate each KRA
                var kra = await _repo.GetGoalKraByIdAsync(reviewDto.KraId, userId, ct);
                if (kra == null)
                    throw new KeyNotFoundException($"KRA with Id {reviewDto.KraId} not found for Goal {dto.QuarterlyReviewId}.");

                var lastReview = await _repo.GetLatestKraReviewAsync(reviewDto.KraId, userId, ct);

                if (lastReview != null)
                {
                    var lastStatus = lastReview.Status?.StatusAction;

                    if (!string.Equals(
                            lastStatus,
                            TableConstants.RejectedByManager,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            $"You cannot re-submit review for KRA {reviewDto.KraId} " +
                            $"because current status is '{lastStatus}'.");
                    }
                }
                var review = new GoalKrareview
                {
                    Kraid = reviewDto.KraId,
                    ReviewerId = userId,
                    EvaluationType = TableConstants.Workforce,
                    RatingId = reviewDto.RatingId,
                    SummaryComment = reviewDto.SummaryComment,
                    QuarterlyReviewId = dto.QuarterlyReviewId,
                    StatusId = pendingStatus.StatusId,
                    IsActive = true,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };

                await _repo.AddKraReviewAsync(review, ct);

                // Optional comment
                if (!string.IsNullOrWhiteSpace(reviewDto.CommentText))
                {
                    var comment = new GoalKrareviewComment
                    {
                        ReviewId = review.ReviewId,
                        CommentText = reviewDto.CommentText,
                        UserId = userId,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = userId
                    };

                    await _repo.AddGoalKraReviewCommentAsync(comment, ct);
                }

                // Audit entry per review
                await _audit.AddAsync(
                    TableConstants.GoalKrareview,
                    review.ReviewId.ToString(),
                    null,
                    new
                    {
                        review.ReviewId,
                        review.Kraid,
                        review.ReviewerId,
                        review.RatingId,
                        review.StatusId
                    },
                    "Employee submitted KRA Review (Pending with Manager)",
                    userId,
                    ct
                );
            }

        }

        // Overall comments api which is only commented when all the kra review is completed by the employee
        public async Task CreateKraOverallCommentAsync(GoalKraOverallCommentCreateDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));

            var goal = await _repo.GetGoalWithCycleAsync(dto.GoalId, userId, ct);
            if (goal == null)
                throw new UnauthorizedAccessException(
                    "Goal not found or does not belong to your appraisal cycle.");

            // Ensure all KRAs are reviewed and total weightage is 100
            var totalWeightage = await _repo.GetTotalKraWeightageAsync(dto.GoalId, userId, ct);
            if (totalWeightage < 100)
                throw new InvalidOperationException("All KRAs must be created with 100% total weightage before adding overall comments.");

            string evaluationType = dto.RevieweeId == userId ? TableConstants.Workforce : TableConstants.ReportingManager;


            bool allReviewed = await _repo.IsAllKraReviewedAsync(dto.GoalId, userId, evaluationType, ct);
            if (!allReviewed)
                throw new InvalidOperationException("You can only add an overall comment once all KRAs under this goal are reviewed.");

            var pendingWithManagerStatus =
                await _repo.GetStatusByActionAsync(TableConstants.PendingWithManager, ct)
                ?? throw new InvalidOperationException("Pending with Manager status not configured.");

            var comment = new GoalKraoverallComment
            {
                QuarterlyReviewId = dto.QuarterlyReviewId,
                CommentText = dto.CommentText,
                UserId = userId,
                RevieweeId = dto.RevieweeId,
                StatusId = pendingWithManagerStatus.StatusId,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddGoalKraOverallCommentAsync(comment, ct);

            await _audit.AddAsync(
                TableConstants.GoalKraoverallComment,
                comment.OverallCommentId.ToString(),
                null,
                new { comment.OverallCommentId, comment.QuarterlyReviewId, comment.UserId, comment.StatusId },
                "Employee submitted overall comment after completing all KRA reviews.",
                userId,
                ct
                );

        }

        // get the quarterlyReviews for the login user
        public async Task<GoalKraReviewSummaryDto?>
        GetGoalReviewSummaryAsync(
            int quarterlyReviewId,
            int userId,
            long? reviewId = null,
            CancellationToken ct = default)
        {
            var (review, goalId, reviews, signOff, overallComments, outcome)
                = await _repo.GetGoalReviewSummaryAsync(
                    quarterlyReviewId, userId, reviewId, ct);

            if (review == null)
                return null;

            string statusText;
            bool disputeStatus = false;
            bool canDispute = true;

            bool employeeSignOff = signOff != null;

            var employeeReview = reviews
                .FirstOrDefault(r => r.EvaluationType == TableConstants.Workforce);

            var managerReviews = reviews
                .Where(r => r.EvaluationType == TableConstants.ReportingManager)
                .ToList();

            bool hasEverDisputed =
                managerReviews.Any(r =>
                r.Status?.StatusAction == TableConstants.DisputedByEmployee);

            bool managerReReviewedAfterDispute =
                managerReviews.Any(r =>
                r.Status?.StatusAction == TableConstants.PendingHrManager ||
                r.Status?.StatusAction == TableConstants.PendingWithManager);

            bool isManagerReview = managerReviews.Any(r =>
            r.Status?.StatusAction == TableConstants.PendingWithManager);

            disputeStatus = hasEverDisputed && !managerReReviewedAfterDispute;

            canDispute = !hasEverDisputed;

            if (employeeReview == null || employeeReview.ReviewId == 0)
            {
                statusText = "Pending with Me";
            }
            else if (employeeReview != null &&
                employeeReview.Status?.StatusAction == TableConstants.PendingWithManager)
                statusText = "Pending with Manager";
            else if (managerReviews.Any(r => r.Status?.StatusAction == TableConstants.PendingHrManager))
                statusText = "Pending HR Manager";
            else if (managerReviews.Any(r => r.Status?.StatusAction == TableConstants.DisputedByEmployee))
                statusText = "Disputed – Pending with Manager";
            else if (employeeSignOff)
                statusText = "Completed";
            else
                statusText = "In Progress";

            var kraWiseReviews = reviews
                .GroupBy(r => r.Kraid)
                .Select(group =>
                {
                    var kra = group.First().Kra!;

                    var empReview = group
                        .FirstOrDefault(r => r.EvaluationType == TableConstants.Workforce);

                    var mgrReviews = group
                        .Where(r => r.EvaluationType == TableConstants.ReportingManager)
                        .OrderBy(r => r.CreatedAt)
                        .Select(r => new GoalKraReviewDetailDto
                        {
                            ReviewId = r.ReviewId,
                            StartDate = r.Kra.StartDate,
                            EndDate = r.Kra.EndDate,
                            RatingName = r.Rating?.RatingName ?? "",
                            StatusName = r.Status?.StatusAction ?? "N/A",
                            ReviewerType = "Manager",
                            MeasurementCriteria = r.Kra.MeasurementCriteria,
                            Remarks = r.Kra.Remarks,
                            Comments = r.GoalKrareviewComments
                                .OrderBy(c => c.CreatedAt)
                                .Select(c => new GoalKraReviewCommentGetDto
                                {
                                    CommentId = c.CommentId,
                                    CommentText = c.CommentText,
                                    CommentedBy = c.User?.UserName ?? "N/A",
                                    CreatedAt = c.CreatedAt
                                }).ToList()
                        }).ToList();

                    return new KraWiseReviewGetDto
                    {
                        KraId = kra.Kraid,
                        KraTitle = kra.KraTitle,
                        WeightagePercent = kra.WeightagePercent,
                        KpiDescription = kra.KpiDescription,

                        EmployeeReview = empReview == null ? null : new GoalKraReviewDetailDto
                        {
                            ReviewId = empReview.ReviewId,
                            StartDate = empReview.Kra.StartDate,
                            EndDate = empReview.Kra.EndDate,
                            RatingName = empReview.Rating?.RatingName ?? "",
                            StatusName = empReview.Status?.StatusAction ?? "N/A",
                            ReviewerType = "Employee",
                            MeasurementCriteria = empReview.Kra.MeasurementCriteria,
                            Remarks = empReview.Kra.Remarks,
                            Comments = empReview.GoalKrareviewComments
                                .OrderBy(c => c.CreatedAt)
                                .Select(c => new GoalKraReviewCommentGetDto
                                {
                                    CommentId = c.CommentId,
                                    CommentText = c.CommentText,
                                    CommentedBy = c.User?.UserName ?? "N/A",
                                    CreatedAt = c.CreatedAt
                                }).ToList()
                        },

                        ManagerReviews = mgrReviews
                    };
                })
                .OrderBy(k => k.KraId)
                .ToList();

            var employeeOverallComment = overallComments
        .Where(c => c.UserId == userId)
        .OrderBy(c => c.CreatedAt)
        .Select(c => new GoalKraOverallCommentGetDto
        {
            OverallCommentId = c.OverallCommentId,
            CommentText = c.CommentText,
            CommentedBy = c.User?.UserName ?? "N/A",
            StatusName = c.Status?.StatusAction ?? "N/A",
            CreatedAt = c.CreatedAt
        })
        .FirstOrDefault();

            var managerOverallComments = overallComments
                .Where(c => c.UserId != userId)
                .OrderBy(c => c.CreatedAt)
                .Select(c => new GoalKraOverallCommentGetDto
                {
                    OverallCommentId = c.OverallCommentId,
                    CommentText = c.CommentText,
                    CommentedBy = c.User?.UserName ?? "N/A",
                    StatusName = c.Status?.StatusAction ?? "N/A",
                    CreatedAt = c.CreatedAt
                })
                .ToList();

            return new GoalKraReviewSummaryDto
            {
                QuarterlyReviewId = review.ReviewId,
                ReviewTitle = review.ReviewTitle,
                YearRange = review.YearRange,
                DisputeStatus = disputeStatus,
                CanDispute = canDispute,
                EmployeeSignOff = employeeSignOff,
                IsManagerReview = isManagerReview,
                StatusText = statusText,
                GoalId = goalId,
                Reviews = kraWiseReviews,
                SignOffComment = signOff == null ? null : new WorkforceSignOffGetDto
                {
                    SignOffId = signOff.SignOffId,
                    CommentText = signOff.CommentText,
                    CreatedBy = signOff.CreatedBy,
                    CreatedAt = signOff.CreatedAt
                },
                EmployeeOverallComment = employeeOverallComment,
                ManagerOverallComments = managerOverallComments,
                QuarterlyReviewOutcome = outcome == null ? null : new QuarterlyReviewOutcomeGetDto
                {
                    PerformanceScore = outcome.PerformanceScore,
                    PerformanceLevel = outcome.PerformanceLevel,
                    PotentialLevel = outcome.PotentialLevel,
                    NineBoxId = outcome.NineBoxId,
                    CategoryName = outcome.CategoryName
                }
            };
        }



        // employee list for reviews 

        public async Task<PagedResult<ManagerGoalKraReviewGetDto>>
        GetManagerEmployeesForReviewAsync(
            int managerId,
            int quarterlyReviewId,
            int? userId,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
        {
            var (review, employees, reviews, outcomes, companyName, companyId, totalCount)
                = await _repo.GetManagerEmployeesForReviewAsync(
                    managerId, quarterlyReviewId, userId, search, pageNumber, pageSize, ct);

            if (review == null)
            {
                return new PagedResult<ManagerGoalKraReviewGetDto>
                {
                    Items = Enumerable.Empty<ManagerGoalKraReviewGetDto>(),
                    TotalCount = 0,
                    PageNo = pageNumber,
                    PageSize = pageSize
                };
            }

            var items = employees.Select(emp =>
            {
                var empReviews = reviews
                    .Where(r => r.Kra.UserId == emp.UserId)
                    .ToList();

                string approveStatus;

                if (!empReviews.Any())
                    approveStatus = "Not yet submitted";
                else if (
                    empReviews
                        .Where(r => r.Status?.StatusAction != TableConstants.DisputedByEmployee)
                        .All(r => r.Status?.StatusAction == TableConstants.PendingHrManager))
                    approveStatus = TableConstants.PendingHrManager;
                else if (empReviews.All(r => r.Status?.StatusAction == "Completed"))
                    approveStatus = "Approved";
                else if (empReviews.Any(r => r.Status?.StatusAction == "Rejected by Manager"))
                    approveStatus = "Rejected";
                else if (empReviews.Any(r => r.Status?.StatusAction == "Pending with Manager"))
                    approveStatus = "Pending with Manager";
                else
                    approveStatus = "In Progress";

                return new ManagerGoalKraReviewGetDto
                {
                    EmployeeId = emp.UserId,
                    EmployeeName = emp.UserName,
                    Department = emp.Department?.DepartmentName,
                    Designation = emp.Designation?.DesignationName,
                    CompanyId = companyId,
                    CompanyName = companyName,
                    QuarterlyReviewId = review.ReviewId,
                    ReviewTitle = review.ReviewTitle,
                    YearRange = review.YearRange,
                    ApproveStatus = approveStatus,
                    Reviews = new(),
                    SignOffComment = null,
                    EmployeeOverallComment = new(),
                    ManagerOverallComments = new(),
                    NineBoxOutcome = null,
                };
            }).ToList();

            return new PagedResult<ManagerGoalKraReviewGetDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNo = pageNumber,
                PageSize = pageSize
            };
        }


        // Employee reviews in detail

        public async Task<ManagerGoalKraReviewGetDto>
            GetEmployeeReviewDetailAsync(
            int managerId,
            int quarterlyReviewId,
            int userId,
            CancellationToken ct)
        {
            var (review, emp, reviews, overallComments, signOff, outcome, companyName, companyId)
                = await _repo.GetEmployeeReviewDetailAsync(
                    managerId, quarterlyReviewId, userId, ct);

            var managerReviewsOnly = reviews
                .Where(r => r.EvaluationType == TableConstants.ReportingManager)
                .ToList();

            bool hasEverDisputed =
                managerReviewsOnly.Any(r =>
                    r.Status?.StatusAction == TableConstants.DisputedByEmployee);

            bool managerReReviewedAfterDispute =
                managerReviewsOnly.Any(r =>
                r.Status?.StatusAction == TableConstants.PendingWithManager ||
                r.Status?.StatusAction == TableConstants.PendingHrManager);

            bool disputeStatus = hasEverDisputed && !managerReReviewedAfterDispute;
            bool canDispute = !hasEverDisputed;

            string approveStatus;

            bool employeeSignOff = signOff != null;

            if (!reviews.Any())
                approveStatus = "Not yet submitted";
            else if (
                reviews
                    .Where(r => r.Status?.StatusAction != TableConstants.DisputedByEmployee)
                    .All(r => r.Status?.StatusAction == TableConstants.PendingHrManager))
                approveStatus = TableConstants.PendingHrManager;
            else if (reviews.All(r => r.Status?.StatusAction == "Completed"))
                approveStatus = "Approved";
            else if (reviews.Any(r => r.Status?.StatusAction == "Rejected by Manager"))
                approveStatus = "Rejected";
            else if (reviews.Any(r => r.Status?.StatusAction == "Pending with Manager"))
                approveStatus = "Pending with Manager";
            else
                approveStatus = "In Progress";

            var kraWiseReviews = reviews
                .GroupBy(r => r.Kraid)
                .Select(group =>
                {
                    var kra = group.First().Kra!;

                    var employeeReview = group
                        .FirstOrDefault(r => r.EvaluationType == TableConstants.Workforce);                   

                    var managerReviews = group
                    .Where(r => r.EvaluationType == TableConstants.ReportingManager)
                    .OrderBy(r => r.CreatedAt)
                    .Select(r => new GoalKraReviewDetailDto
                    {
                        ReviewId = r.ReviewId,     
                        StartDate = r.Kra.StartDate,
                        EndDate = r.Kra.EndDate,
                        RatingName = r.Rating?.RatingName ?? "",
                        StatusName = r.Status?.StatusAction ?? "N/A",
                        ReviewerType = "Manager",
                        MeasurementCriteria = r.Kra.MeasurementCriteria,
                        Remarks = r.Kra.Remarks,
                        Comments = r.GoalKrareviewComments
                        .OrderBy(c => c.CreatedAt)
                        .Select(c => new GoalKraReviewCommentGetDto
                        {
                            CommentId = c.CommentId,
                            CommentText = c.CommentText,
                            CommentedBy = c.User?.UserName ?? "N/A",
                            CreatedAt = c.CreatedAt
                        }).ToList()
                    }).ToList();

                    return new KraWiseReviewGetDto
                    {
                        KraId = kra.Kraid,
                        KraTitle = kra.KraTitle,
                        WeightagePercent = kra.WeightagePercent,
                        KpiDescription = kra.KpiDescription,

                        EmployeeReview = employeeReview == null ? null : new GoalKraReviewDetailDto
                        {
                            ReviewId = employeeReview.ReviewId,
                            StartDate = employeeReview.Kra.StartDate,
                            EndDate = employeeReview.Kra.EndDate,
                            RatingName = employeeReview.Rating?.RatingName ?? "",
                            StatusName = employeeReview.Status?.StatusAction ?? "N/A",
                            ReviewerType = "Employee",
                            MeasurementCriteria = employeeReview.Kra.MeasurementCriteria,
                            Remarks = employeeReview.Kra.Remarks,
                            Comments = employeeReview.GoalKrareviewComments
                                .Select(c => new GoalKraReviewCommentGetDto
                                {
                                    CommentId = c.CommentId,
                                    CommentText = c.CommentText,
                                    CommentedBy = c.User?.UserName ?? "N/A",
                                    CreatedAt = c.CreatedAt
                                }).ToList()
                        },

                        ManagerReviews = managerReviews
                    };
                })
                .OrderBy(k => k.KraId)
                .ToList();

            var employeeOverallComment = overallComments
        .Where(c => c.UserId == userId)
        .OrderBy(c => c.CreatedAt)
        .Select(c => new GoalKraOverallCommentGetDto
        {
            OverallCommentId = c.OverallCommentId,
            CommentText = c.CommentText,
            CommentedBy = c.User?.UserName ?? "N/A",
            StatusName = c.Status?.StatusAction ?? "N/A",
            CreatedAt = c.CreatedAt
        })
        .FirstOrDefault();

            var managerOverallComments = overallComments
                .Where(c => c.UserId != userId)
                .OrderBy(c => c.CreatedAt)
                .Select(c => new GoalKraOverallCommentGetDto
                {
                    OverallCommentId = c.OverallCommentId,
                    CommentText = c.CommentText,
                    CommentedBy = c.User?.UserName ?? "N/A",
                    StatusName = c.Status?.StatusAction ?? "N/A",
                    CreatedAt = c.CreatedAt
                })
                .ToList();

            return new ManagerGoalKraReviewGetDto
            {
                EmployeeId = emp.UserId,
                EmployeeName = emp.UserName,
                Department = emp.Department?.DepartmentName,
                Designation = emp.Designation?.DesignationName,
                CompanyId = companyId,
                CompanyName = companyName,
                QuarterlyReviewId = review.ReviewId,
                ReviewTitle = review.ReviewTitle,
                YearRange = review.YearRange,
                DisputeStatus = disputeStatus,
                CanDispute = canDispute,
                EmployeeSignOff = employeeSignOff,
                ApproveStatus = approveStatus,
                Reviews = kraWiseReviews,

                SignOffComment = signOff == null ? null : new WorkforceSignOffGetDto
                {
                    SignOffId = signOff.SignOffId,
                    CommentText = signOff.CommentText,    
                    CreatedBy = signOff.CreatedBy,
                    CreatedAt = signOff.CreatedAt
                },

                EmployeeOverallComment = employeeOverallComment,
                ManagerOverallComments = managerOverallComments,

                NineBoxOutcome = outcome == null ? null : new QuarterlyReviewOutcomeGetDto
                {
                    PerformanceScore = outcome.PerformanceScore,
                    PerformanceLevel = outcome.PerformanceLevel,
                    PotentialLevel = outcome.PotentialLevel,
                    NineBoxId = outcome.NineBoxId,
                    CategoryName = outcome.CategoryName
                }
            };
        }

        #region Manager review kra and comment


        public async Task ReviewQuarterlyReviewAsync(
            int quarterlyReviewId,
            int userId,
            int managerUserId,
            string action,
            CancellationToken ct = default)
        {

            bool hasPendingOverallComment = await _repo.HasPendingOverallCommentForQuarterlyReviewAsync(
                quarterlyReviewId, userId, ct);

            if (!hasPendingOverallComment)
                throw new InvalidOperationException(
                    "Employee must submit an overall comment.");

            var reviews = await _repo.GetGoalKraReviewsByQuarterAndUserAsync(
                quarterlyReviewId, userId, managerUserId, ct);

            if (!reviews.Any())
                throw new KeyNotFoundException(
                    $"No KRA reviews found for QuarterlyReviewId={quarterlyReviewId}.");

            var employee = await _repo.GetUserWithManagerAsync(userId, ct)
                ?? throw new KeyNotFoundException($"User {userId} not found.");

            if (employee.ReportingTo != managerUserId)
                throw new UnauthorizedAccessException(
                    "Only the reporting manager can review this quarterly review.");

            var pendingWithManagerStatus = await _repo.GetStatusByActionAsync("Pending with Manager", ct)
                ?? throw new InvalidOperationException("Pending with Manager status missing.");

            var pendingHrStatus =
                await _repo.GetStatusByActionAsync("Pending HR Manager", ct)
                ?? throw new InvalidOperationException("Pending HR Manager status missing.");

            var rejectedStatus =
                await _repo.GetStatusByActionAsync("Rejected by Manager", ct)
                ?? throw new InvalidOperationException("Rejected by Manager status missing.");

            var disputedStatus =
                await _repo.GetStatusByActionAsync("Disputed by Employee", ct)
                ?? throw new InvalidOperationException("Disputed by Employee status missing.");

            var reviewsToUpdate = reviews
                .Where(r => r.StatusId != disputedStatus.StatusId)
                .ToList();

            if (!reviewsToUpdate.Any())
                throw new InvalidOperationException(
                    "No reviews are eligible to move forward (all are disputed).");

            Status newStatus;
            string auditMessage;
            string decisionText;

            if (action.Equals("Approve", StringComparison.OrdinalIgnoreCase))
            {
                //newStatus = await _repo.GetStatusByActionAsync("Completed", ct)
                newStatus = pendingHrStatus;
                
                auditMessage = $"Quarterly Review {quarterlyReviewId} approved.";
                decisionText = "approved";
            }
            else if (action.Equals("Reject", StringComparison.OrdinalIgnoreCase))
            {
                newStatus = rejectedStatus;

                auditMessage = $"Quarterly Review {quarterlyReviewId} rejected.";
                decisionText = "rejected";
            }
            else
                throw new ArgumentException("Action must be Approve or Reject.");

            foreach (var review in reviewsToUpdate)
            {
                review.StatusId = newStatus.StatusId;
                review.EditedBy = managerUserId;
                review.EditedAt = DateTime.UtcNow;
            }

            await _repo.UpdateGoalKraReviewsBulkAsync(reviewsToUpdate, ct);

            var overallComments =
                await _repo.GetOverallCommentsByQuarterAndUserAsync(
                    quarterlyReviewId, userId, ct);

            foreach (var comment in overallComments.Where(c =>
            c.IsActive == true &&
            c.StatusId != disputedStatus.StatusId))
            {
                comment.StatusId = newStatus.StatusId;
                comment.EditedBy = managerUserId;
                comment.EditedAt = DateTime.UtcNow;
            }

            await _repo.UpdateGoalKraOverallCommentsBulkAsync(overallComments, ct);

            await _audit.AddAsync(
                TableConstants.GoalKrareview,
                $"QuarterlyReviewId={quarterlyReviewId}-UserId={userId}",
                null,
                 new
                 {
                     QuarterlyReviewId = quarterlyReviewId,
                     Status = newStatus.StatusAction
                 },
                auditMessage,
                managerUserId,
                ct
            );
            try
            {
                var employeeUser = await _userRepo.GetByIdAsync(userId, ct);
                var managerUser = await _userRepo.GetByIdAsync(managerUserId, ct);

                if (employeeUser == null || managerUser == null || string.IsNullOrWhiteSpace(employeeUser.Email))
                    return;

                var emailConfig = await _user.GetEmailConfigurationAsync(
                    employeeUser.CompanyId,
                    null,
                    ModuleConstants.QuarterlyReview,
                    ModuleConstants.ManagerApproval,
                    ct);

                if (emailConfig == null)
                    return; 

                string body = emailConfig.Body
                    .Replace("{{EmployeeName}}", employeeUser.UserName ?? "")
                    .Replace("{{ManagerName}}", managerUser.UserName ?? "")
                    .Replace("{{Action}}", decisionText.ToUpper())
                    .Replace("{{ActionFormatted}}",
                        CultureInfo.CurrentCulture.TextInfo.ToTitleCase(decisionText))
                    .Replace("{{ActionDate}}",
                        DateTime.UtcNow.ToString("dd-MMM-yyyy hh:mm tt"));

                string subject = emailConfig.Subject
                    .Replace("{{EmployeeName}}", employeeUser.UserName ?? "")
                    .Replace("{{Action}}", decisionText.ToUpper());

                await _emailSender.SendEmail(
                    employeeUser.Email,
                    subject,
                    body,
                    emailConfig.ToAddress,
                    emailConfig.CcAddress,
                    emailConfig.BccAddress,
                    emailConfig.FromAddress,
                    emailConfig.FromName,
                    ct);

                await _audit.AddAsync(
                    "QuarterlyReviewEmail",
                    quarterlyReviewId.ToString(),
                    null,
                    new { employeeUser.UserId, decisionText },
                    $"[EMAIL] Quarterly review {decisionText} email sent",
                    managerUserId,
                    ct);

                AppLogger.Info($"[ReviewQuarterlyReviewAsync] Email sent to {employeeUser.Email}");
            }
            catch (Exception ex)
            {
                await _audit.AddAsync(
                    "QuarterlyReviewEmail",
                    quarterlyReviewId.ToString(),
                    null,
                    new { Error = ex.Message },
                    "[EMAIL FAILED] Quarterly review email failed (non-blocking).",
                    managerUserId,
                    ct);

                AppLogger.Error(
                    $"[ReviewQuarterlyReviewAsync] Email failed for QuarterlyReviewId={quarterlyReviewId}. Error: {ex}");
            }

        }



        public async Task AddManagerKraAndOverallReplyAsync(ManagerKraReviewBulkDto dto, int managerId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));

            if (dto.Reviews == null || dto.Reviews.Count == 0)
                throw new ArgumentException("At least one KRA review must be included.");

            if(dto.PotentialLevel < 1 || dto.PotentialLevel > 3)
                throw new ArgumentException("Potential level must be between 1 and 3.");

            var managerKraReviews = new List<GoalKrareview>();
            var managerKraComments = new List<GoalKrareviewComment>();

            var pendingWithManagerStatus =
                await _repo.GetStatusByActionAsync(TableConstants.PendingWithManager, ct)
                ?? throw new InvalidOperationException("Pending with Manager status not configured.");

            // Employee must have submitted overall comment
            var employeeOverall =
                await _repo.GetEmployeeOverallCommentAsync(dto.QuarterlyReviewId, dto.EmployeeId, ct)
                ?? throw new InvalidOperationException("Employee overall comment not found for this review.");

            var latestManagerReviews = await _repo.GetLatestManagerReviewsAsync(
                dto.QuarterlyReviewId,
                dto.EmployeeId,
                managerId,
                ct);

            bool canReReview = latestManagerReviews.Any(r =>
            r.Status?.StatusAction == TableConstants.DisputedByEmployee);

            if (!canReReview && latestManagerReviews.Any())
            {   
                throw new InvalidOperationException(
                    "Manager cannot re-review. Re-review is allowed only when the employee has disputed the review.");
            }

            bool sentToHr = latestManagerReviews.Any(r =>
                r.Status?.StatusAction != null &&
                r.Status.StatusAction.Contains(
                    "HR Manager",
                    StringComparison.OrdinalIgnoreCase));

            if (sentToHr)
            {
                throw new InvalidOperationException(
                    "Manager cannot re-review. Review already submitted to HR Manager.");
            }

            foreach (var item in dto.Reviews)
            {
                var employeeReview = await _repo.GetEmployeeKraReviewAsync(item.KraId, dto.QuarterlyReviewId, dto.EmployeeId, ct)
                    ?? throw new KeyNotFoundException($"Employee review not found for KRA {item.KraId}");

                var managerReview = new GoalKrareview
                {
                    Kraid = employeeReview.Kraid,
                    ReviewerId = managerId,
                    EvaluationType = TableConstants.ReportingManager,
                    RatingId = item.RatingId,
                    SummaryComment = item.SummaryComment,
                    QuarterlyReviewId = dto.QuarterlyReviewId,
                    StatusId = pendingWithManagerStatus.StatusId,
                    IsActive = true,
                    CreatedBy = managerId,
                    CreatedAt = DateTime.UtcNow,
                };

                managerKraReviews.Add(managerReview);
            }

            // Save manager reviews first (so we get ReviewIds)
            await _repo.AddManagerKraAndOverallReplyAsync(managerKraReviews, new List<GoalKrareviewComment>(), null, null, null, ct);

            foreach (var item in dto.Reviews)
            {
                if (string.IsNullOrWhiteSpace(item.CommentText))
                    continue;

                var createdReview = managerKraReviews
                    .FirstOrDefault(r => r.Kraid == item.KraId);

                if (createdReview == null)
                    continue;

                managerKraComments.Add(new GoalKrareviewComment
                {
                    ReviewId = createdReview.ReviewId,
                    CommentText = item.CommentText,
                    UserId = managerId,
                    IsActive = true,
                    CreatedBy = managerId,
                    CreatedAt = DateTime.UtcNow
                });
            }

            // Fetch actual scores for the provided ratings to ensure mathematical accuracy
            var ratings = await _repo.GetAllRatingDefinitionsAsync(ct);
            var scores = dto.Reviews.Select(r => (decimal)ratings.FirstOrDefault(rd => rd.RatingId == r.RatingId)?.Score).Where(s => s > 0).ToList();
            
            var averageRating = scores.Any() ? scores.Average() : 0;
 
            // Determine performance level (1-3) based on the score
            short performanceLevel;
 
            if (averageRating >= 4.5m)
                performanceLevel = 3; // High performance
            else if (averageRating >= 3.0m)
                performanceLevel = 2; // Medium performance
            else
                performanceLevel = 1; // low performance
 
            // Nine-box category 
            var nineBoxCategory = await _repo.GetNineBoxCategoryAsync(performanceLevel, dto.PotentialLevel, ct)
                ?? throw new InvalidOperationException($"Nine-box category not found for Performance Level {performanceLevel} and Potential Level {dto.PotentialLevel}.");

            var existingOutcome = await _repo.GetActiveOutcomeAsync(
                dto.QuarterlyReviewId,
                dto.EmployeeId,
                ct);

            if (existingOutcome != null)
            {
                existingOutcome.IsActive = false;
                existingOutcome.UpdatedBy = managerId;
                existingOutcome.UpdatedAt = DateTime.UtcNow;
            }

            var existingPotential = await _repo.GetActivePotentialAsync(
                dto.QuarterlyReviewId,
                dto.EmployeeId,
                ct);

            if (existingPotential != null)
            {
                existingPotential.IsActive = false;
                existingPotential.UpdatedBy = managerId;
                existingPotential.UpdatedAt = DateTime.UtcNow;
            }



            // Create the potential input record
            var potentialInput = new QuarterlyReviewPotentialInput
            {
                QuarterlyReviewId = dto.QuarterlyReviewId,
                UserId = dto.EmployeeId,
                ManagerId = managerId,
                PotentialLevel = dto.PotentialLevel,
                IsActive = true,
                CreatedBy = managerId,
                CreatedAt = DateTime.UtcNow
            };

            // create the outcome record
            var outCome = new QuarterlyReviewOutcome
            {
                QuarterlyReviewId = dto.QuarterlyReviewId,
                UserId = dto.EmployeeId,
                PerformanceScore = averageRating,
                PerformanceLevel = performanceLevel,
                PotentialLevel = dto.PotentialLevel,
                NineBoxId = nineBoxCategory.NineBoxId,
                CategoryName = nineBoxCategory.CategoryName,
                IsActive = true,
                CreatedBy = managerId,
                CreatedAt = DateTime.UtcNow
            };

            // Add manager’s overall comment if provided
            GoalKraoverallComment? managerOverallReply = null;

            if (!string.IsNullOrWhiteSpace(dto.OverallReplyComment))
            {
                managerOverallReply = new GoalKraoverallComment
                {
                    QuarterlyReviewId = dto.QuarterlyReviewId,
                    CommentText = dto.OverallReplyComment,
                    UserId = managerId,
                    RevieweeId = dto.EmployeeId,
                    StatusId = pendingWithManagerStatus.StatusId,
                    IsActive = true,
                    CreatedBy = managerId,
                    CreatedAt = DateTime.UtcNow
                };
            }

            await _repo.AddManagerKraAndOverallReplyAsync(new List<GoalKrareview>(), managerKraComments, managerOverallReply, potentialInput, outCome, ct);

        }


        #region Disagree with manager comment/rating
        public async Task DisputeManagerReviewAsync(int quarterlyReviewId, int employeeId, CancellationToken ct = default)
        {
            var disputeStatus = await _repo.GetStatusByActionAsync("Disputed by Employee", ct)
                ?? throw new InvalidOperationException("Status missing.");

            var managerReviews = await _repo.GetManagerReviewsAsync(quarterlyReviewId, employeeId, ct);

            if (!managerReviews.Any())
                throw new InvalidOperationException("No manager reviews found to dispute.");

            bool hasAlreadyDisputed = managerReviews.Any(r =>
            r.Status?.StatusAction == TableConstants.DisputedByEmployee);

            if (hasAlreadyDisputed)
                throw new InvalidOperationException(
                    "You have already disputed the manager review. Multiple disputes are not allowed.");

            foreach (var review in managerReviews)
            {
                review.StatusId = disputeStatus.StatusId;
                review.EditedBy = employeeId;
                review.EditedAt = DateTime.UtcNow;
            }

            await _repo.UpdateGoalKraReviewsBulkAsync(managerReviews, ct);

            var managerOverallComments =
                await _repo.GetManagerOverallCommentsAsync(
                    quarterlyReviewId,
                    employeeId,
                    ct);

            foreach (var comment in managerOverallComments)
            {
                comment.StatusId = disputeStatus.StatusId;
                comment.EditedBy = employeeId;
                comment.EditedAt = DateTime.UtcNow;
            }

            if (managerOverallComments.Any())
            {
                await _repo.UpdateGoalKraOverallCommentsBulkAsync(
                    managerOverallComments,
                    ct);
            }

            await _audit.AddAsync(
                "GoalKRAReview",
                $"Dispute-Q{quarterlyReviewId}-E{employeeId}",
                null,
                new
                {
                    QuarterlyReviewId = quarterlyReviewId,
                    EmployeeId = employeeId,
                    ManagerReviewCount = managerReviews.Count,
                    ManagerOverallCommentCount = managerOverallComments.Count
                },
                "Employee disputed manager review and manager overall comment",
                employeeId,
                ct
                );
        }
        #endregion


        #endregion

        #endregion


        public async Task<RatingScoreSummaryDto> GetMyScoreSummaryAsync(
            int quarterlyReviewId,
            int employeeId,
            CancellationToken ct)
        {
            var totalWeightage =
                await _repo.GetTotalWeightageAsync(
                    quarterlyReviewId,
                    employeeId,
                    ct);

            if (totalWeightage != 100)
                throw new InvalidOperationException(
                    $"Invalid KRA weightage. Expected 100%, but found {totalWeightage}%.");

            // Employee self score
            var employeeScore = await _repo.GetScoreAsync(
                quarterlyReviewId,
                employeeId,
                TableConstants.Workforce,
                ct);

            // Manager score given to this employee
            var managerScore = await _repo.GetScoreAsync(
                quarterlyReviewId,
                employeeId,
                TableConstants.ReportingManager,
                ct);

            employeeScore = employeeScore.HasValue
                ? Math.Round(employeeScore.Value, 2, MidpointRounding.AwayFromZero)
                : null;

            managerScore = managerScore.HasValue
                ? Math.Round(managerScore.Value, 2, MidpointRounding.AwayFromZero)
                : null;

            var employeeRating = employeeScore.HasValue
                ? await _repo.GetRatingDefinitionByScoreAsync(employeeScore.Value, ct)
                : null;

            var managerRating = managerScore.HasValue
                ? await _repo.GetRatingDefinitionByScoreAsync(managerScore.Value, ct)
                : null;

            return new RatingScoreSummaryDto
            {
                EmployeeScore = employeeScore,
                EmployeeRating = employeeRating?.RatingName ?? "N/A",
                ManagerScore = managerScore,
                ManagerRating = managerRating?.RatingName ?? "N/A"
            };
        }


        public async Task<RatingScoreSummaryDto> GetMyTeamEmployeeScoreSummaryAsync(
            int quarterlyReviewId,
            int employeeId,       
            int managerId,        
            CancellationToken ct)
        {            
            var totalWeightage =
                await _repo.GetTotalWeightageAsync(
                    quarterlyReviewId,
                    employeeId,
                    ct);

            if (totalWeightage != 100)
                throw new InvalidOperationException(
                    $"Invalid KRA weightage. Expected 100%, but found {totalWeightage}%.");

            // Employee self score
            var employeeScore = await _repo.GetScoreAsync(
                quarterlyReviewId,
                employeeId,
                TableConstants.Workforce,
                ct);

            // Manager score (managerId already filtered by EvaluationType)
            var managerScore = await _repo.GetScoreAsync(
                quarterlyReviewId,
                employeeId,
                TableConstants.ReportingManager,
                ct);

            employeeScore = employeeScore.HasValue
                ? Math.Round(employeeScore.Value, 2, MidpointRounding.ToZero)
                : null;

            managerScore = managerScore.HasValue
                ? Math.Round(managerScore.Value, 2, MidpointRounding.ToZero)
                : null;

            var employeeRating = employeeScore.HasValue
                ? await _repo.GetRatingDefinitionByScoreAsync(employeeScore.Value, ct)
                : null;

            var managerRating = managerScore.HasValue
                ? await _repo.GetRatingDefinitionByScoreAsync(managerScore.Value, ct)
                : null;

            return new RatingScoreSummaryDto
            {
                EmployeeScore = employeeScore,
                EmployeeRating = employeeRating?.RatingName ?? "N/A",
                ManagerScore = managerScore,
                ManagerRating = managerRating?.RatingName ?? "N/A"
            };
        }

        #region Quarterly Structure Creation

        public async Task<QuarterlyStructureResultDto> CreateQuarterlyStructureAsync(
            QuarterlyStructureCreateDto dto,
            int hrUserId,
            CancellationToken ct = default)
        {
            // 1. Get cycle with quarters
            var cycle = await _repo.GetCycleWithQuartersAsync(dto.CycleId, ct)
                ?? throw new KeyNotFoundException($"Appraisal cycle with ID {dto.CycleId} not found.");

            var totalMonths =
                ((cycle.CycleEndDate.Year - cycle.CycleStartDate.Year) * 12)
                + cycle.CycleEndDate.Month
                - cycle.CycleStartDate.Month
                + 1;

            if (totalMonths != 12)
                throw new InvalidOperationException(
                    "Invalid appraisal cycle. Only full financial year cycles (12 months) are supported.");


            var quarters = cycle.QuarterMasters
                .Where(q => q.IsActive == true)
                .OrderBy(q => q.Qid)
                .ToList();

            if (quarters.Count != 4)
                throw new InvalidOperationException(
                    $"Cycle must have exactly 4 quarters. Found {quarters.Count} quarters.");

            // 2. Duplicate check
            var qids = quarters.Select(q => q.Qid).ToList();
            if (await _repo.HasAnyQuarterlyDataAsync(qids, ct))
                throw new InvalidOperationException(
                    "Quarterly Goals or Reviews already exist for this cycle.");

            // 3. Calculate years for date ranges
            int startYear = cycle.CycleStartDate.Year;
            int endYear = cycle.CycleEndDate.Year;
            int cycleStartMonth = cycle.CycleStartDate.Month;

            var goals = new List<QuarterlyGoal>();
            var reviews = new List<QuarterlyReview>();

            // 4. Generate Goals & Reviews for Q1-Q4
            foreach (var quarter in quarters)
            {
                int fromMonth = DateTime.ParseExact(
                    quarter.FromMonth, "MMM", CultureInfo.InvariantCulture).Month;

                int toMonth = DateTime.ParseExact(
                    quarter.EndMonth, "MMM", CultureInfo.InvariantCulture).Month;

                int fromYear = fromMonth < cycleStartMonth ? endYear : startYear;
                int toYear = toMonth < fromMonth ? fromYear + 1 : fromYear;

                string yearRange = $"{fromYear}-{toYear}";

                string displayRange =
                    $"{quarter.FromMonth} {fromYear} - {quarter.EndMonth} {toYear}";

                // Add Goal
                goals.Add(new QuarterlyGoal
                {
                    Qid = quarter.Qid,  
                    GoalTitle = $"{quarter.Title} Goal [{displayRange}]",
                    YearRange = yearRange,
                    IsActive = true,
                    CreatedBy = hrUserId,
                    CreatedAt = DateTime.UtcNow
                });

                // Add Review
                reviews.Add(new QuarterlyReview
                {
                    Qid = quarter.Qid,
                    ReviewTitle = $"{quarter.Title} Review [{displayRange}]",
                    YearRange = yearRange,
                    IsActive = true,
                    CreatedBy = hrUserId,
                    CreatedAt = DateTime.UtcNow
                });
            }

            // 5. Add Annual Review (linked to Q4)
            string annualYearRange =
                $"{cycle.CycleStartDate.Year}-{cycle.CycleEndDate.Year}";

            string annualDisplayRange =
                $"{cycle.CycleStartDate:MMM yyyy} - {cycle.CycleEndDate:MMM yyyy}";

            reviews.Add(new QuarterlyReview
            {
                Qid = quarters.Last().Qid,  // Q4's Qid
                ReviewTitle = $"Annual Review [{annualDisplayRange}]",
                YearRange = annualYearRange,
                IsActive = true,
                CreatedBy = hrUserId,
                CreatedAt = DateTime.UtcNow
            });

            // 6. Save with transaction
            await _repo.AddQuarterlyGoalsBulkAsync(goals, ct);
            await _repo.AddQuarterlyReviewsBulkAsync(reviews, ct);

            // 7. Return result
            return new QuarterlyStructureResultDto
            {
                CycleId = cycle.CycleId,
                CycleName = cycle.CycleName,
                Goals = goals.Select(g => new QuarterlyGoalResultDto
                {
                    GoalId = g.GoalId,
                    Qid = g.Qid,
                    Title = g.GoalTitle,
                    YearRange = g.YearRange
                }).ToList(),
                Reviews = reviews.Select(r => new QuarterlyReviewResultDto
                {
                    ReviewId = r.ReviewId,
                    Qid = r.Qid,
                    Title = r.ReviewTitle,
                    YearRange = r.YearRange,
                    IsAnnual = r.ReviewTitle.StartsWith("Annual")
                }).ToList()
            };
        }

        public async Task<HrQuarterlyStructurePagedDto> GetQuarterlyStructureForHrAsync(
            Guid companyId,
            int? cycleId,
            string? search,
            int pageNo,
            int pageSize,
            CancellationToken ct = default)
        {
            var (cycles, totalCount) = await _repo.GetCyclesWithQuarterDataAsync(
                companyId, cycleId, search, pageNo, pageSize, ct);

            var items = cycles.Select(cycle => new HrCycleWithQuarterDataDto
            {
                CycleId = cycle.CycleId,
                CycleName = cycle.CycleName,
                CycleStartDate = cycle.CycleStartDate,
                CycleEndDate = cycle.CycleEndDate,

                Quarters = cycle.QuarterMasters
                    .OrderBy(q => q.Qid)
                    .Select(q => new HrQuarterDataDto
                    {
                        Qid = q.Qid,
                        QuarterTitle = q.Title,

                        Goals = q.QuarterlyGoals
                            .Where(g => g.IsActive == true)
                            .Select(g => new HrQuarterlyGoalDto
                            {
                                GoalId = g.GoalId,
                                GoalTitle = g.GoalTitle,
                                YearRange = g.YearRange,
                                IsActive = g.IsActive ?? false
                            }).ToList(),

                        Reviews = q.QuarterlyReviews
                            .Where(r => r.IsActive == true)
                            .Select(r => new HrQuarterlyReviewDto
                            {
                                ReviewId = r.ReviewId,
                                ReviewTitle = r.ReviewTitle,
                                YearRange = r.YearRange,
                                IsAnnual = r.ReviewTitle.StartsWith("Annual"),
                                IsActive = r.IsActive ?? false
                            }).ToList()
                    }).ToList()
            }).ToList();

            return new HrQuarterlyStructurePagedDto
            {
                Items = items,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        #endregion

        #region HR dashboard to view all company Appraisal cycles
        public async Task<PagedResult<ManagerCycleGoalsReviewsDto>>
    GetHrDashboardAsync(
        Guid companyId,
        string? fy,
        int page,
        int pageSize,
        CancellationToken ct = default)
        {
            var (cycles, quarters, goals, reviews, companyName, totalCount)
                = await _repo.GetHrDashboardAsync(companyId, fy, page, pageSize, ct);

            var items = new List<ManagerCycleGoalsReviewsDto>();

            foreach (var cycle in cycles)
            {
                var quarterIds = quarters
                    .Where(q => q.CycleId == cycle.CycleId)
                    .Select(q => q.Qid)
                    .ToList();

                items.Add(new ManagerCycleGoalsReviewsDto
                {
                    CycleId = cycle.CycleId,
                    CycleName = cycle.CycleName,
                    Goals = goals
                        .Where(g => quarterIds.Contains(g.Qid))
                        .Select(g => new QuarterlyGoalGetDto
                        {
                            GoalId = g.GoalId,
                            GoalTitle = g.GoalTitle,
                            QuarterTitle = g.QidNavigation.Title,
                            CompanyName = companyName,
                            YearRange = g.YearRange,
                            CreatedAt = g.CreatedAt,
                            CompanyId = companyId.ToString(),
                        }).ToList(),

                    Reviews = reviews
                        .Where(r => quarterIds.Contains(r.Qid))
                        .Select(r => new QuarterlyReviewGetDto
                        {
                            ReviewId = r.ReviewId,
                            ReviewTitle = r.ReviewTitle,
                            QuarterTitle = r.ReviewTitle.Contains("Annual")
                                ? "Annual"
                                : r.QidNavigation.Title,
                            YearRange = r.YearRange,
                            CreatedAt = r.CreatedAt,
                            CompanyName = companyName,
                            CompanyId = companyId.ToString(),
                        }).ToList()
                });
            }

            return new PagedResult<ManagerCycleGoalsReviewsDto>
            {
                PageNo = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Items = items
            };
        }

        #endregion

        public async Task<PagedResult<HrGoalEmployeeGetDto>>
GetHrEmployeesForGoalAsync(
    Guid companyId,
    int goalId,
    int? departmentId,
    int? userId,
    string? search,
    int pageNumber,
    int pageSize,
    CancellationToken ct)
        {
            var (goal, employees, kras, companyName, companyIdResult, totalCount)
                = await _repo.GetHrEmployeesForGoalAsync(
                    companyId,
                    goalId,
                    departmentId,
                    userId,
                    search,
                    pageNumber,
                    pageSize,
                    ct);

            if (goal == null)
            {
                return new PagedResult<HrGoalEmployeeGetDto>
                {
                    Items = Enumerable.Empty<HrGoalEmployeeGetDto>(),
                    TotalCount = 0,
                    PageNo = pageNumber,
                    PageSize = pageSize
                };
            }

            var items = employees.Select(emp =>
            {
                var empKras = kras.Where(k => k.UserId == emp.UserId).ToList();

                string userStatus =
                    empKras.Any() ? "Submitted" : "Pending with User";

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

                return new HrGoalEmployeeGetDto
                {
                    EmployeeId = emp.UserId,
                    EmployeeName = emp.UserName,
                    Department = emp.Department?.DepartmentName,
                    Designation = emp.Designation?.DesignationName,

                    CompanyId = companyIdResult,
                    CompanyName = companyName,

                    GoalId = goal.GoalId,
                    GoalTitle = goal.GoalTitle,
                    QuarterTitle = goal.QidNavigation?.Title,
                    YearRange = goal.YearRange,

                    UserStatus = userStatus,
                    ApproveStatus = approveStatus,
                    Kras = new()
                };
            }).ToList();

            return new PagedResult<HrGoalEmployeeGetDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNo = pageNumber,
                PageSize = pageSize
            };
        }


        public async Task<PagedResult<HrEmployeeReviewListDto>>
        GetHrEmployeesForReviewAsync(
            Guid companyId,
            int quarterlyReviewId,
            int? departmentId,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
        {
            var (review, employees, reviews, outcomes, annualReviews, companyName, totalCount)
                = await _repo.GetHrEmployeesForReviewAsync(
                    companyId,
                    quarterlyReviewId,
                    departmentId,
                    search,
                    pageNumber,
                    pageSize,
                    ct);

            if (review == null)
            {
                return new PagedResult<HrEmployeeReviewListDto>
                {
                    Items = Enumerable.Empty<HrEmployeeReviewListDto>(),
                    TotalCount = 0,
                    PageNo = pageNumber,
                    PageSize = pageSize
                };
            }

            var items = employees.Select(emp =>
            {
                var empAnnualReview = annualReviews
                    .FirstOrDefault(ar => ar.EmployeeId == emp.UserId);

                var empQuarterlyReviews = reviews
                    .Where(r => r.Kra.UserId == emp.UserId)
                    .ToList();

                string status;

                // Annual Review takes priority
                if (empAnnualReview != null)
                {
                    status = empAnnualReview.Status?.StatusAction switch
                    {
                        TableConstants.Draft => TableConstants.PendingWithUser,
                        TableConstants.PendingWithManager => TableConstants.PendingWithManager,
                        TableConstants.PendingHrManager => TableConstants.PendingHrManager,
                        TableConstants.RejectedByManager => TableConstants.RejectedByManager,
                        TableConstants.RejectedByHR => TableConstants.RejectedByHR,
                        TableConstants.Completed => TableConstants.Completed,
                        _ => "In Progress"
                    };
                }
                else if (!empQuarterlyReviews.Any())
                {
                    status = TableConstants.PendingWithUser;
                }
                else if (empQuarterlyReviews.Any(r => r.Status?.StatusAction == TableConstants.PendingHrManager))
                {
                    status = TableConstants.PendingHrManager;
                }
                else if (empQuarterlyReviews.Any(r => r.Status?.StatusAction == TableConstants.PendingWithManager))
                {
                    status = TableConstants.PendingWithManager;
                }
                else if (empQuarterlyReviews.Any(r => r.Status?.StatusAction == TableConstants.RejectedByManager))
                {
                    status = TableConstants.RejectedByManager;
                }
                else if (empQuarterlyReviews.All(r => r.Status?.StatusAction == TableConstants.Completed))
                {
                    status = TableConstants.Completed;
                }
                else
                {
                    status = "In Progress";
                }

                return new HrEmployeeReviewListDto
                {
                    EmployeeId = emp.UserId,
                    EmployeeName = emp.UserName,
                    Department = emp.Department?.DepartmentName,
                    Designation = emp.Designation?.DesignationName,
                    Email = emp.Email,
                    EmployeeCode = emp.EmployeeCode,

                    CompanyId = companyId,
                    CompanyName = companyName,

                    QuarterlyReviewId = review.ReviewId,
                    AnnualReviewId = empAnnualReview?.AnnualReviewId,

                    ReviewTitle = review.ReviewTitle,
                    YearRange = review.YearRange,
                    Status = status
                };
            }).ToList();


            return new PagedResult<HrEmployeeReviewListDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNo = pageNumber,
                PageSize = pageSize
            };
        }



        public async Task<HrGoalEmployeeDetailDto>
            GetHrEmployeeGoalDetailAsync(
            Guid companyId,
            int goalId,
            int userId,
            CancellationToken ct)
        {
            var (goal, emp, kras, companyName, companyIdResult) =
                await _repo.GetHrEmployeeGoalDetailAsync(
                    companyId, goalId, userId, ct);

            string approveStatus;
            if (!kras.Any())
                approveStatus = "Not yet submitted";
            else if (kras.All(k => k.Status?.StatusAction == "Completed"))
                approveStatus = "Approved";
            else if (kras.Any(k => k.Status?.StatusAction == "Rejected by Manager"))
                approveStatus = "Rejected";
            else if (kras.Any(k => k.Status?.StatusAction == "Pending with Manager"))
                approveStatus = "Pending with Manager";
            else
                approveStatus = "In Progress";

            return new HrGoalEmployeeDetailDto
            {
                EmployeeId = emp.UserId,
                EmployeeName = emp.UserName,
                Department = emp.Department?.DepartmentName,
                Designation = emp.Designation?.DesignationName,

                CompanyId = companyIdResult,
                CompanyName = companyName,

                GoalId = goal.GoalId,
                GoalTitle = goal.GoalTitle,
                QuarterTitle = goal.QidNavigation?.Title,
                YearRange = goal.YearRange,

                UserStatus = kras.Any() ? "Submitted" : "Pending with User",
                ApproveStatus = approveStatus,

                Kras = kras.Select(k => new GoalKraGetDto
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
                    StatusName = k.Status?.StatusAction ?? "",
                    StartDate = k.StartDate,
                    EndDate = k.EndDate,
                    CreatedAt = k.CreatedAt,
                    EditedAt = k.EditedAt,
                    CreatedByUserName = k.CreatedByNavigation?.UserName,
                    EditedByUserName = k.EditedByNavigation?.UserName
                }).ToList()
            };
        }

        public async Task<HrQuarterlyReviewDetailDto>
GetHrEmployeeQuarterlyReviewDetailAsync(
    Guid companyId,
    int quarterlyReviewId,
    int userId,
    CancellationToken ct)
        {
            var (review, emp, reviews, overallComments, signOff, outcome, companyName, companyIdResult)
                = await _repo.GetHrEmployeeQuarterlyReviewDetailAsync(
                    companyId, quarterlyReviewId, userId, ct);

            string approveStatus;

            if (!reviews.Any())
                approveStatus = "Not yet submitted";
            else if (
                reviews
                    .Where(r => r.Status?.StatusAction != TableConstants.DisputedByEmployee)
                    .All(r => r.Status?.StatusAction == TableConstants.PendingHrManager))
                approveStatus = TableConstants.PendingHrManager;
            else if (reviews.All(r => r.Status?.StatusAction == TableConstants.Completed))
                approveStatus = "Approved";
            else if (reviews.Any(r => r.Status?.StatusAction == TableConstants.RejectedByManager))
                approveStatus = TableConstants.RejectedByManager;
            else if (reviews.Any(r => r.Status?.StatusAction == TableConstants.PendingWithManager))
                approveStatus = TableConstants.PendingWithManager;
            else
                approveStatus = "In Progress";

            var kraWiseReviews = reviews
                .GroupBy(r => r.Kraid)
                .Select(group =>
                {
                    var kra = group.First().Kra!;

                    var employeeReview = group
                        .FirstOrDefault(r => r.EvaluationType == TableConstants.Workforce);

                    var managerReviews = group
                        .Where(r => r.EvaluationType == TableConstants.ReportingManager)
                        .OrderBy(r => r.CreatedAt)
                        .Select(r => new GoalKraReviewDetailDto
                        {
                            ReviewId = r.ReviewId,
                            StartDate = r.Kra.StartDate,
                            EndDate = r.Kra.EndDate,
                            RatingName = r.Rating?.RatingName ?? "",
                            StatusName = r.Status?.StatusAction ?? "N/A",
                            ReviewerType = "Manager",
                            MeasurementCriteria = r.Kra.MeasurementCriteria,
                            Remarks = r.Kra.Remarks,
                            Comments = r.GoalKrareviewComments
                                .OrderBy(c => c.CreatedAt)
                                .Select(c => new GoalKraReviewCommentGetDto
                                {
                                    CommentId = c.CommentId,
                                    CommentText = c.CommentText,
                                    CommentedBy = c.User?.UserName ?? "N/A",
                                    CreatedAt = c.CreatedAt
                                }).ToList()
                        }).ToList();

                    return new KraWiseReviewGetDto
                    {
                        KraId = kra.Kraid,
                        KraTitle = kra.KraTitle,
                        WeightagePercent = kra.WeightagePercent,
                        KpiDescription = kra.KpiDescription,

                        EmployeeReview = employeeReview == null ? null : new GoalKraReviewDetailDto
                        {
                            ReviewId = employeeReview.ReviewId,
                            StartDate = employeeReview.Kra.StartDate,
                            EndDate = employeeReview.Kra.EndDate,
                            RatingName = employeeReview.Rating?.RatingName ?? "",
                            StatusName = employeeReview.Status?.StatusAction ?? "N/A",
                            ReviewerType = "Employee",
                            MeasurementCriteria = employeeReview.Kra.MeasurementCriteria,
                            Remarks = employeeReview.Kra.Remarks,
                            Comments = employeeReview.GoalKrareviewComments
                                .OrderBy(c => c.CreatedAt)
                                .Select(c => new GoalKraReviewCommentGetDto
                                {
                                    CommentId = c.CommentId,
                                    CommentText = c.CommentText,
                                    CommentedBy = c.User?.UserName ?? "N/A",
                                    CreatedAt = c.CreatedAt
                                }).ToList()
                        },

                        ManagerReviews = managerReviews
                    };
                })
                .OrderBy(k => k.KraId)
                .ToList();

            var employeeOverallComment = overallComments
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.CreatedAt)
                .Select(c => new GoalKraOverallCommentGetDto
                {
                    OverallCommentId = c.OverallCommentId,
                    CommentText = c.CommentText,
                    CommentedBy = c.User?.UserName ?? "N/A",
                    StatusName = c.Status?.StatusAction ?? "N/A",
                    CreatedAt = c.CreatedAt
                })
                .FirstOrDefault();

            var managerOverallComments = overallComments
                .Where(c => c.UserId != userId)
                .OrderBy(c => c.CreatedAt)
                .Select(c => new GoalKraOverallCommentGetDto
                {
                    OverallCommentId = c.OverallCommentId,
                    CommentText = c.CommentText,
                    CommentedBy = c.User?.UserName ?? "N/A",
                    StatusName = c.Status?.StatusAction ?? "N/A",
                    CreatedAt = c.CreatedAt
                })
                .ToList();
            return new HrQuarterlyReviewDetailDto
            {
                EmployeeId = emp.UserId,
                EmployeeName = emp.UserName,
                Department = emp.Department?.DepartmentName,
                Designation = emp.Designation?.DesignationName,

                CompanyId = companyIdResult,
                CompanyName = companyName,

                QuarterlyReviewId = review.ReviewId,
                ReviewTitle = review.ReviewTitle,
                YearRange = review.YearRange,

                ApproveStatus = approveStatus,
                EmployeeSignOff = signOff != null,

                Reviews = kraWiseReviews,

                SignOffComment = signOff == null ? null : new WorkforceSignOffGetDto
                {
                    SignOffId = signOff.SignOffId,
                    CommentText = signOff.CommentText,
                    CreatedBy = signOff.CreatedBy,
                    CreatedAt = signOff.CreatedAt
                },

                EmployeeOverallComment = employeeOverallComment,
                ManagerOverallComments = managerOverallComments,

                NineBoxOutcome = outcome == null ? null : new QuarterlyReviewOutcomeGetDto
                {
                    PerformanceScore = outcome.PerformanceScore,
                    PerformanceLevel = outcome.PerformanceLevel,
                    PotentialLevel = outcome.PotentialLevel,
                    NineBoxId = outcome.NineBoxId,
                    CategoryName = outcome.CategoryName
                }
            };
        }


        public async Task ReviewAnnualReviewByHrAsync(
            HrAnnualReviewActionDto dto,
            int hrUserId,
            Guid companyId,
            CancellationToken ct)
        {
            // Fetch review
            var review = await _repo.GetAnnualReviewForHrAsync(
                dto.AnnualReviewId,
                dto.EmployeeUserId,
                companyId,
                ct)
                ?? throw new KeyNotFoundException("Annual Review not found.");

            // Validate status 
            if (!string.Equals(
                    review.Status?.StatusAction?.Trim(),
                    TableConstants.PendingHrManager.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"HR action not allowed. Current status is '{review.Status?.StatusAction}'.");
            }

            // Validate HR comment
            if (string.IsNullOrWhiteSpace(dto.HrComment))
                throw new InvalidOperationException("HR comment is mandatory.");

            // Load statuses
            var completedStatus =
                await _repo.GetStatusByActionAsync("Completed", ct)
                ?? throw new InvalidOperationException("Completed status missing.");

            var rejectedStatus =
                await _repo.GetStatusByActionAsync("Rejected by HR", ct)
                ?? throw new InvalidOperationException("Rejected by HR status missing.");

            Status newStatus;
            string decisionText;

            if (dto.Action.Equals("approve", StringComparison.OrdinalIgnoreCase))
            {
                newStatus = completedStatus;
                decisionText = "approved";
            }
            else if (dto.Action.Equals("reject", StringComparison.OrdinalIgnoreCase))
            {
                newStatus = rejectedStatus;
                decisionText = "rejected";
            }
            else
            {
                throw new ArgumentException("Action must be approve or reject.");
            }

            // Update review
            review.StatusId = newStatus.StatusId;
            review.HrOverallComment = dto.HrComment;
            review.HrActionBy = hrUserId;
            review.HrActionAt = DateTime.UtcNow;
            review.EditedBy = hrUserId;
            review.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAnnualReviewAsync(review, ct);

            // 6️⃣ Audit
            await _audit.AddAsync(
                TableConstants.AnnualReview,
                $"AnnualReviewId={dto.AnnualReviewId}-UserId={dto.EmployeeUserId}",
                null,
                new
                {
                    AnnualReviewId = dto.AnnualReviewId,
                    Status = newStatus.StatusAction,
                    HrComment = dto.HrComment
                },
                $"Annual Review {decisionText} by HR",
                hrUserId,
                ct
            );

            try
            {
                if (!string.IsNullOrWhiteSpace(review.Employee?.Email))
                {
                    var emailConfig = await _user.GetEmailConfigurationAsync(
                        companyId,
                        null,
                        ModuleConstants.AnnualReview,
                        ModuleConstants.AnnualReviewHrApproval,
                        ct);

                    if (emailConfig != null)
                    {
                        string body = emailConfig.Body
                            .Replace("{{EmployeeName}}", review.Employee.UserName ?? "")
                            .Replace("{{Action}}", decisionText.ToUpper())
                            .Replace("{{HrComment}}", dto.HrComment)
                            .Replace("{{ActionDate}}",
                                DateTime.UtcNow.ToString("dd-MMM-yyyy hh:mm tt"));

                        string subject = emailConfig.Subject
                            .Replace("{{Action}}", decisionText.ToUpper());

                        await _emailSender.SendEmail(
                            review.Employee.Email,
                            subject,
                            body,
                            emailConfig.ToAddress,
                            emailConfig.CcAddress,
                            emailConfig.BccAddress,
                            emailConfig.FromAddress,
                            emailConfig.FromName,
                            ct);
                    }
                }
            }
            catch
            {
                // Do nothing – email failure must not break HR approval
            }
        }





    }
}
