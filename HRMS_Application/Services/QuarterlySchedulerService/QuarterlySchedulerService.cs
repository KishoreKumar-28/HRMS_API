using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.QuarterlyGoalsReviewsRepository;
using HRMS_Infrastructure.Interfaces.QuarterMasterRepository;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace HRMS_Application.Services.QuarterlySchedulerService
{
    public class QuarterlySchedulerService : Microsoft.Extensions.Hosting.BackgroundService
    {
        private readonly ILogger<QuarterlySchedulerService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public QuarterlySchedulerService(
            ILogger<QuarterlySchedulerService> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("QuarterlySchedulerService started at {Time}", DateTime.UtcNow);

            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var quarterRepo = scope.ServiceProvider.GetRequiredService<IQuarterMasterRepository>();
                    var goalReviewRepo = scope.ServiceProvider.GetRequiredService<IQuarterlyGoalsReviewsRepository>();

                    await ProcessQuarters(quarterRepo, goalReviewRepo, stoppingToken);
                }

                await Task.Delay(TimeSpan.FromDays(1), stoppingToken); // run daily
            }
        }

        private async Task ProcessQuarters(
            IQuarterMasterRepository quarterRepo,
            IQuarterlyGoalsReviewsRepository goalReviewRepo,
            CancellationToken ct)
        {
            var today = DateTime.UtcNow.Date;

            _logger.LogInformation("ProcessQuarters started for {Date}", today);

            var (quarters, _) = await quarterRepo.GetQuarters(null, null, 1, int.MaxValue, ct);

            _logger.LogInformation("Found {Count} quarters to process", quarters.Count());

            foreach (var q in quarters.OrderBy(x => x.Qid))
            {
                var startDate = DateTime.ParseExact($"{q.FromMonth} {today.Year}", "MMM yyyy", CultureInfo.InvariantCulture);
                var endDate = DateTime.ParseExact($"{q.EndMonth} {today.Year}", "MMM yyyy", CultureInfo.InvariantCulture)
                               .AddMonths(1).AddDays(-1);

                if (startDate > endDate) // cross-year handling
                    endDate = DateTime.ParseExact($"{q.EndMonth} {today.Year + 1}", "MMM yyyy", CultureInfo.InvariantCulture)
                               .AddMonths(1).AddDays(-1);

                _logger.LogInformation("Quarter {Title} runs {StartDate} - {EndDate}", q.Title, startDate, endDate);

                //  If today is the END of this quarter → prepare NEXT quarter
                if (today == endDate)
                {
                    var nextQuarter = quarters
                        .Where(x => x.CompanyId == q.CompanyId)
                        .OrderBy(x => x.Qid)
                        .SkipWhile(x => x.Qid != q.Qid)
                        .Skip(1) // take the next quarter
                        .FirstOrDefault();

                    if (nextQuarter == null)
                    {
                        // if Q4 → roll back to Q1 for next year
                        nextQuarter = quarters
                            .Where(x => x.CompanyId == q.CompanyId)
                            .OrderBy(x => x.Qid)
                            .FirstOrDefault();

                        _logger.LogInformation("Looping back to Q1 for next year for Company {CompanyId}", q.CompanyId);
                    }

                    if (nextQuarter != null)
                    {
                        // Fix: detect year rollover (Q4 → Q1)
                        var baseYear = today.Year;
                        if (nextQuarter.Qid < q.Qid)
                        {
                            baseYear = today.Year + 1; // shift to next year
                        }

                        var nextStartDate = DateTime.ParseExact($"{nextQuarter.FromMonth} {baseYear}", "MMM yyyy", CultureInfo.InvariantCulture);
                        var nextEndDate = DateTime.ParseExact($"{nextQuarter.EndMonth} {baseYear}", "MMM yyyy", CultureInfo.InvariantCulture)
                                             .AddMonths(1).AddDays(-1);

                        if (nextStartDate > nextEndDate)
                            nextEndDate = DateTime.ParseExact($"{nextQuarter.EndMonth} {baseYear + 1}", "MMM yyyy", CultureInfo.InvariantCulture)
                                             .AddMonths(1).AddDays(-1);

                        var yearRange = $"{nextStartDate.Year}-{nextEndDate.Year}";
                        var goalTitle = $"{nextQuarter.Title} Goal ({nextQuarter.FromMonth}{nextStartDate.Year} - {nextQuarter.EndMonth}{nextEndDate.Year})";
                        var reviewTitle = $"{nextQuarter.Title} Review ({nextQuarter.FromMonth}{nextStartDate.Year} - {nextQuarter.EndMonth}{nextEndDate.Year})";

                        // Insert Goal
                        if (!await goalReviewRepo.GoalsExists(nextQuarter.Qid, nextQuarter.CompanyId, yearRange, ct))
                        {
                            await goalReviewRepo.AddGoal(new QuarterlyGoal
                            {
                                Qid = nextQuarter.Qid,
                                GoalTitle = goalTitle,
                                YearRange = yearRange,
                                IsActive = true,
                                CreatedBy = nextQuarter.CreatedBy,
                                CreatedAt = DateTime.UtcNow
                            }, ct);
                            _logger.LogInformation("Created NEXT Quarter Goal: {Goal}", goalTitle);
                        }
                        else
                        {
                            _logger.LogInformation("Goal already exists for {GoalTitle}", goalTitle);
                        }

                        // Insert Review
                        if (!await goalReviewRepo.ReviewsExists(nextQuarter.Qid, nextQuarter.CompanyId, yearRange, ct))
                        {
                            await goalReviewRepo.AddReviews(new QuarterlyReview
                            {
                                Qid = nextQuarter.Qid,
                                ReviewTitle = reviewTitle,
                                YearRange = yearRange,
                                IsActive = true,
                                CreatedBy = nextQuarter.CreatedBy,
                                CreatedAt = DateTime.UtcNow
                            }, ct);
                            _logger.LogInformation("Created NEXT Quarter Review: {Review}", reviewTitle);
                        }
                        else
                        {
                            _logger.LogInformation("Review already exists for {ReviewTitle}", reviewTitle);
                        }
                    }
                }
            }
        }


    }
}
