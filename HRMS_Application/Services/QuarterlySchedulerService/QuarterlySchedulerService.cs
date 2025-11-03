//using HRMS_Domain.Models.Entity;
//using HRMS_Infrastructure.Interfaces.QuarterlyGoalsReviewsRepository;
//using HRMS_Infrastructure.Interfaces.QuarterMasterRepository;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using System.Globalization;

//namespace HRMS_Application.Services.QuarterlySchedulerService
//{
//    public class QuarterlySchedulerService : Microsoft.Extensions.Hosting.BackgroundService
//    {
//        private readonly ILogger<QuarterlySchedulerService> _logger;
//        private readonly IServiceProvider _serviceProvider;

//        public QuarterlySchedulerService(
//            ILogger<QuarterlySchedulerService> logger,
//            IServiceProvider serviceProvider)
//        {
//            _logger = logger;
//            _serviceProvider = serviceProvider;
//        }

//        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//        {
//            _logger.LogInformation("QuarterlySchedulerService started at {Time}", DateTime.UtcNow);

//            while (!stoppingToken.IsCancellationRequested)
//            {
//                using (var scope = _serviceProvider.CreateScope())
//                {
//                    var quarterRepo = scope.ServiceProvider.GetRequiredService<IQuarterMasterRepository>();
//                    var goalReviewRepo = scope.ServiceProvider.GetRequiredService<IQuarterlyGoalsReviewsRepository>();

//                    // Set forceRun = true for testing, false for production
//                    await ProcessQuarters(quarterRepo, goalReviewRepo, stoppingToken, false);
//                }

//                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
//            }
//        }

//        private async Task ProcessQuarters(
//            IQuarterMasterRepository quarterRepo,
//            IQuarterlyGoalsReviewsRepository goalReviewRepo,
//            CancellationToken ct,
//            bool forceRun = false)
//        {
//            var today = DateTime.UtcNow.Date;
//            _logger.LogInformation("ProcessQuarters started for {Date}", today);

//            var (quarters, _) = await quarterRepo.GetQuarters(null, null, 1, int.MaxValue, ct);

//            if (!quarters.Any())
//            {
//                _logger.LogWarning("No quarters found in database");
//                return;
//            }

//            // Group by company
//            var quartersByCompany = quarters.GroupBy(q => q.CompanyId);

//            foreach (var companyGroup in quartersByCompany)
//            {
//                var companyId = companyGroup.Key;
//                var companyQuarters = companyGroup.OrderBy(q => q.Qid).ToList();

//                _logger.LogInformation("Processing Company: {CompanyId} with {Count} quarters",
//                    companyId, companyQuarters.Count);

//                // Find current quarter for this company
//                var currentQuarter = FindCurrentQuarter(companyQuarters, today);

//                if (currentQuarter == null)
//                {
//                    _logger.LogWarning("Could not determine current quarter for company {CompanyId} on {Date}",
//                        companyId, today);
//                    continue;
//                }

//                var (currentStart, currentEnd) = CalculateQuarterDates(currentQuarter, today.Year);
//                _logger.LogInformation("Current Quarter: {Title} ({Start} to {End})",
//                    currentQuarter.Title, currentStart.ToString("MMM dd, yyyy"), currentEnd.ToString("MMM dd, yyyy"));

//                // Check if we should process (end of quarter OR force run)
//                bool shouldProcess = forceRun || today == currentEnd;

//                if (!shouldProcess)
//                {
//                    _logger.LogInformation("Not end of quarter yet. Quarter ends on {EndDate}", currentEnd);
//                    continue;
//                }

//                // Get next quarter
//                var nextQuarter = FindNextQuarter(companyQuarters, currentQuarter);
//                if (nextQuarter == null)
//                {
//                    _logger.LogWarning("No next quarter found for company {CompanyId}", companyId);
//                    continue;
//                }

//                // Create next quarter entries
//                await CreateQuarterEntries(goalReviewRepo, nextQuarter, currentEnd, ct);

//                _logger.LogInformation("Completed processing for company {CompanyId}", companyId);
//            }

//            _logger.LogInformation("ProcessQuarters completed");
//        }

//        private QuarterMaster FindCurrentQuarter(List<QuarterMaster> quarters, DateTime today)
//        {
//            foreach (var quarter in quarters)
//            {
//                // Try current year first
//                var (start, end) = CalculateQuarterDates(quarter, today.Year);
//                if (today >= start && today <= end)
//                {
//                    _logger.LogInformation("Found current quarter: {Title} in {Year}", quarter.Title, today.Year);
//                    return quarter;
//                }

//                // Try previous year (for cross-year quarters)
//                var (startPrev, endPrev) = CalculateQuarterDates(quarter, today.Year - 1);
//                if (today >= startPrev && today <= endPrev)
//                {
//                    _logger.LogInformation("Found current quarter: {Title} spanning {PrevYear}-{CurrentYear}",
//                        quarter.Title, today.Year - 1, today.Year);
//                    return quarter;
//                }
//            }

//            return null;
//        }

//        private (DateTime start, DateTime end) CalculateQuarterDates(QuarterMaster quarter, int baseYear)
//        {
//            var startDate = DateTime.ParseExact($"01 {quarter.FromMonth} {baseYear}", "dd MMM yyyy", CultureInfo.InvariantCulture);
//            var endMonthStart = DateTime.ParseExact($"01 {quarter.EndMonth} {baseYear}", "dd MMM yyyy", CultureInfo.InvariantCulture);
//            var endDate = endMonthStart.AddMonths(1).AddDays(-1); // Last day of end month

//            // Handle cross-year quarters
//            if (startDate > endDate)
//            {
//                endMonthStart = DateTime.ParseExact($"01 {quarter.EndMonth} {baseYear + 1}", "dd MMM yyyy", CultureInfo.InvariantCulture);
//                endDate = endMonthStart.AddMonths(1).AddDays(-1);
//            }

//            return (startDate, endDate);
//        }

//        private QuarterMaster FindNextQuarter(List<QuarterMaster> quarters, QuarterMaster currentQuarter)
//        {
//            // Get next quarter by Qid
//            var nextQuarter = quarters
//                .Where(q => q.Qid > currentQuarter.Qid)
//                .OrderBy(q => q.Qid)
//                .FirstOrDefault();

//            // If no next quarter, wrap around to first quarter
//            if (nextQuarter == null)
//            {
//                nextQuarter = quarters.OrderBy(q => q.Qid).FirstOrDefault();
//            }

//            _logger.LogInformation("Next quarter after {CurrentTitle} is {NextTitle}",
//                currentQuarter.Title, nextQuarter?.Title ?? "None");

//            return nextQuarter;
//        }

//        private async Task CreateQuarterEntries(
//            IQuarterlyGoalsReviewsRepository goalReviewRepo,
//            QuarterMaster nextQuarter,
//            DateTime currentQuarterEndDate,
//            CancellationToken ct)
//        {
//            // Calculate next quarter dates
//            var nextStartYear = currentQuarterEndDate.Year;
//            var nextStartMonth = GetMonthNumber(nextQuarter.FromMonth);
//            var currentEndMonth = currentQuarterEndDate.Month;

//            // If next quarter starts in a month <= current end month, it's next year
//            if (nextStartMonth <= currentEndMonth)
//            {
//                nextStartYear++;
//            }

//            var nextStart = DateTime.ParseExact($"01 {nextQuarter.FromMonth} {nextStartYear}", "dd MMM yyyy", CultureInfo.InvariantCulture);
//            var nextEndMonthStart = DateTime.ParseExact($"01 {nextQuarter.EndMonth} {nextStartYear}", "dd MMM yyyy", CultureInfo.InvariantCulture);
//            var nextEnd = nextEndMonthStart.AddMonths(1).AddDays(-1);

//            // Handle cross-year quarters
//            if (nextStart > nextEnd)
//            {
//                nextEndMonthStart = DateTime.ParseExact($"01 {nextQuarter.EndMonth} {nextStartYear + 1}", "dd MMM yyyy", CultureInfo.InvariantCulture);
//                nextEnd = nextEndMonthStart.AddMonths(1).AddDays(-1);
//            }

//            var yearRange = nextStart.Year == nextEnd.Year
//                ? nextStart.Year.ToString()
//                : $"{nextStart.Year}-{nextEnd.Year}";

//            var goalTitle = $"{nextQuarter.Title} Goal [{nextStart:MMM yyyy} - {nextEnd:MMM yyyy}]";
//            var reviewTitle = $"{nextQuarter.Title} Review [{nextStart:MMM yyyy} - {nextEnd:MMM yyyy}]";

//            _logger.LogInformation("Creating entries for {Title}: {Start} - {End} (YearRange: {YearRange})",
//                nextQuarter.Title, nextStart.ToString("MMM yyyy"), nextEnd.ToString("MMM yyyy"), yearRange);

//            // Create Goal
//            var goalExists = await goalReviewRepo.GoalsExists(nextQuarter.Qid, nextQuarter.CompanyId, yearRange, ct);
//            if (!goalExists)
//            {
//                var goal = new QuarterlyGoal
//                {
//                    Qid = nextQuarter.Qid,
//                    GoalTitle = goalTitle,
//                    YearRange = yearRange,
//                    IsActive = true,
//                    CreatedBy = nextQuarter.CreatedBy,
//                    CreatedAt = DateTime.UtcNow
//                };

//                await goalReviewRepo.AddGoal(goal, ct);
//                _logger.LogInformation("Created Goal: {Title}", goalTitle);
//            }
//            else
//            {
//                _logger.LogInformation("Goal already exists: {Title}", goalTitle);
//            }

//            // Create Review
//            var reviewExists = await goalReviewRepo.ReviewsExists(nextQuarter.Qid, nextQuarter.CompanyId, yearRange, ct);
//            if (!reviewExists)
//            {
//                var review = new QuarterlyReview
//                {
//                    Qid = nextQuarter.Qid,
//                    ReviewTitle = reviewTitle,
//                    YearRange = yearRange,
//                    IsActive = true,
//                    CreatedBy = nextQuarter.CreatedBy,
//                    CreatedAt = DateTime.UtcNow
//                };

//                await goalReviewRepo.AddReviews(review, ct);
//                _logger.LogInformation("Created Review: {Title}", reviewTitle);
//            }
//            else
//            {
//                _logger.LogInformation("Review already exists: {Title}", reviewTitle);
//            }
//        }

//        private int GetMonthNumber(string monthName)
//        {
//            return monthName switch
//            {
//                "Jan" => 1,
//                "Feb" => 2,
//                "Mar" => 3,
//                "Apr" => 4,
//                "May" => 5,
//                "Jun" => 6,
//                "Jul" => 7,
//                "Aug" => 8,
//                "Sep" => 9,
//                "Oct" => 10,
//                "Nov" => 11,
//                "Dec" => 12,
//                _ => 1
//            };
//        }
//    }
//}