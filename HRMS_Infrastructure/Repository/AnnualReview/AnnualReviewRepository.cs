using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.AnnualReview;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.AnnualReview
{
    public class AnnualReviewRepository : IAnnualReviewRepository
    {
        private readonly HRMSDbContext _context;

        public AnnualReviewRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<HRMS_Domain.Models.Entity.AnnualReview?> GetReviewByQuarterlyIdAsync(int quarterlyReviewId, int userId, CancellationToken ct)
        {
            return await _context.AnnualReviews
                .Include(a => a.Status)
                .FirstOrDefaultAsync(a => a.QuarterlyReviewId == quarterlyReviewId && a.EmployeeId == userId && a.IsActive == true, ct);
        }

        public async Task<HRMS_Domain.Models.Entity.AnnualReview?> GetReviewByIdAsync(int annualReviewId, int userId, CancellationToken ct)
        {
            return await _context.AnnualReviews
                .Include(a => a.Status)
                .Include(a => a.Employee)
                .Include(a => a.Manager)
                .Include(a => a.AnnualReviewNineBoxOutcomes)
                .FirstOrDefaultAsync(
                a => a.AnnualReviewId == annualReviewId
                && a.EmployeeId == userId
                && a.IsActive == true,
                ct);
        }

        public async Task<HRMS_Domain.Models.Entity.AnnualReview?> GetReviewForManagerAsync(int annualReviewId, CancellationToken ct)
        {
            return await _context.AnnualReviews
                .Include(a => a.Status)
                .Include(a => a.Employee)
                .Include(a => a.AnnualReviewNineBoxOutcomes)
                .FirstOrDefaultAsync(a =>
                    a.AnnualReviewId == annualReviewId &&
                    a.IsActive == true,
                    ct);
        }


        public async Task AddReviewAsync(HRMS_Domain.Models.Entity.AnnualReview review, CancellationToken ct)
        {
            _context.AnnualReviews.Add(review);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateReviewAsync(HRMS_Domain.Models.Entity.AnnualReview review, CancellationToken ct)
        {
            _context.AnnualReviews.Update(review);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<List<AnnualAttributeResponse>> GetAttributeResponsesAsync(int annualReviewId, CancellationToken ct)
        {
            return await _context.AnnualAttributeResponses
                .Include(r => r.Question)                
                .ThenInclude(q => q.Attribute)
                .Include(r => r.EmployeeRating)
                .Include(r => r.ManagerRating)
                .Include(r => r.CreatedByNavigation)
                .Include(r => r.EditedByNavigation)
                .Where(r => r.AnnualReviewId == annualReviewId && r.IsActive == true)
                .ToListAsync(ct);
        }

        public async Task<List<AnnualReflectionAnswer>> GetReflectionAnswersAsync(int annualReviewId, CancellationToken ct)
        {
            return await _context.AnnualReflectionAnswers
                .Include(r => r.Question)
                .Include(r => r.CreatedByNavigation)
                .Where(r => r.AnnualReviewId == annualReviewId && r.IsActive == true)
                .ToListAsync(ct);
        }

        public async Task<List<AnnualTrainingNeed>> GetTrainingNeedsAsync(int annualReviewId, CancellationToken ct)
        {
            return await _context.AnnualTrainingNeeds
                .Include(n => n.TrainingProgram)
                .Include(n => n.CreatedByNavigation)
                .Where(r => r.AnnualReviewId == annualReviewId && r.IsActive == true).OrderBy(n => n.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task SaveAttributeResponsesBulkAsync(List<AnnualAttributeResponse> responses, CancellationToken ct)
        {
            if (!responses.Any()) return;

            using var transaction = await _context.Database.BeginTransactionAsync(ct);
            try
            {
                var reviewId = responses.First().AnnualReviewId;
                var questionIds = responses.Select(r => r.QuestionId).ToList();

                // Fetch existing records for these specific questions
                var existingRecords = await _context.AnnualAttributeResponses
                    .Where(r => r.AnnualReviewId == reviewId && questionIds.Contains(r.QuestionId))
                    .ToListAsync(ct);

                foreach (var incoming in responses)
                {
                    var existing = existingRecords.FirstOrDefault(r => r.QuestionId == incoming.QuestionId);

                    if (existing != null)
                    {
                        // SAFE UPDATE: Only touch Employee fields, preserve Manager fields
                        existing.EmployeeRatingId = incoming.EmployeeRatingId;
                        existing.EmployeeComment = incoming.EmployeeComment;
                        existing.EditedBy = incoming.CreatedBy;
                        existing.EditedAt = DateTime.UtcNow;
                    }
                    else
                    {
                        // INSERT new row if it doesn't exist
                        _context.AnnualAttributeResponses.Add(incoming);
                    }
                }

                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }

        public async Task SaveReflectionAnswersBulkAsync(List<AnnualReflectionAnswer> answers, CancellationToken ct)
        {
            if (!answers.Any()) return;

            using var transaction = await _context.Database.BeginTransactionAsync(ct);

            try
            {
                var reviewId = answers.First().AnnualReviewId;
                var questionIds = answers.Select(a => a.QuestionId).ToList();

                var existingRecords = await _context.AnnualReflectionAnswers
                    .Where(r => r.AnnualReviewId == reviewId && questionIds.Contains(r.QuestionId))
                    .ToListAsync(ct);

                foreach (var incoming in answers)
                {
                    var existing = existingRecords.FirstOrDefault(r => r.QuestionId == incoming.QuestionId);
                    if (existing != null)
                    {
                        existing.AnswerText = incoming.AnswerText;
                        existing.EditedBy = incoming.CreatedBy;
                        existing.EditedAt = DateTime.UtcNow;
                    }
                    else
                    {
                        _context.AnnualReflectionAnswers.Add(incoming);
                    }
                }

                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }

        public async Task SaveManagerAttributeResponsesBulkAsync(List<AnnualAttributeResponse> responses, CancellationToken ct)
        {
            if (!responses.Any()) return;

            using var transaction = await _context.Database.BeginTransactionAsync(ct);

            try
            {
                var reviewId = responses.First().AnnualReviewId;
                var questionIds = responses.Select(r => r.QuestionId).ToList();

                var existingRecords = await _context.AnnualAttributeResponses
                    .Where(r => r.AnnualReviewId == reviewId && questionIds.Contains(r.QuestionId))
                    .ToListAsync(ct);

                foreach (var incoming in responses)
                {
                    var existing = existingRecords.FirstOrDefault(r => r.QuestionId == incoming.QuestionId);

                    if (existing != null)
                    {
                        existing.ManagerRatingId = incoming.ManagerRatingId;
                        existing.ManagerComment = incoming.ManagerComment;
                        existing.EditedBy = incoming.EditedBy;
                        existing.EditedAt = DateTime.UtcNow;
                    }
                    else
                    {
                        // Should theoretically exist if employee started it, but if not, we can add it or handle it.
                        // Assuming we can add it if missing.
                        _context.AnnualAttributeResponses.Add(incoming);
                    }
                }

                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }

        public async Task SaveTrainingNeedsBulkAsync(List<AnnualTrainingNeed> needs, CancellationToken ct)
        {
            if (!needs.Any()) return;

            using var transaction = await _context.Database.BeginTransactionAsync(ct);

            try
            {
                var reviewId = needs.First().AnnualReviewId;
                var programIds = needs.Select(n => n.TrainingProgramId).ToList();

                var existingRecords = await _context.AnnualTrainingNeeds
                    .Where(r => r.AnnualReviewId == reviewId && programIds.Contains(r.TrainingProgramId))
                    .ToListAsync(ct);

                foreach (var incoming in needs)
                {
                    var existing = existingRecords.FirstOrDefault(r => r.TrainingProgramId == incoming.TrainingProgramId);
                    if (existing != null)
                    {
                        existing.Comments = incoming.Comments;
                        existing.EditedBy = incoming.CreatedBy;
                        existing.EditedAt = DateTime.UtcNow;
                    }
                    else
                    {
                        _context.AnnualTrainingNeeds.Add(incoming);
                    }
                }

                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }
        public async Task<(List<User> Employees, int TotalCount)>
            GetManagerEmployeesForAnnualReviewAsync(
            int managerId,
            int quarterlyReviewId,
            int? userId,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
        {
            var review = await _context.QuarterlyReviews
                .AsNoTracking()
                .Include(r => r.QidNavigation)
                .FirstOrDefaultAsync(r =>
                r.ReviewId == quarterlyReviewId &&
                r.IsActive == true, ct);

            if (review == null)
                return (new List<User>(), 0);

            var cycleId = review.QidNavigation.CycleId;


            var query = from u in _context.Users
                        .Include(u => u.Department)
                        .Include(u => u.Designation)
                        .Include(u => u.AnnualReviewEmployees)
                        .ThenInclude(ar => ar.Status)
                        join uc in _context.UserAppraisalCycles
                        on u.UserId equals uc.UserId
                        where
                        u.ReportingTo == managerId &&
                        u.IsActive == true &&
                        uc.IsActive == true &&
                        uc.CycleId == cycleId
                        select u;

            if (userId.HasValue && userId.Value > 0)
                query = query.Where(u => u.UserId == userId.Value);


            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();

                query = query.Where(u =>
                    u.UserName.ToLower().Contains(s) ||
                    (u.Email != null && u.Email.ToLower().Contains(s)) ||
                    (u.EmployeeCode != null && u.EmployeeCode.ToLower().Contains(s)) ||
                    (u.Department != null &&
                        u.Department.DepartmentName.ToLower().Contains(s))
                );
            }

            var totalCount = await query.CountAsync(ct);

            var employees = await query
                .OrderBy(u => u.UserName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (employees, totalCount);
        }


        public async Task SaveManualNineBoxOutcomeAsync(AnnualReviewNineBoxOutcome outcome, CancellationToken ct)
        {
            var existing = await _context.AnnualReviewNineBoxOutcomes
                .FirstOrDefaultAsync(o => o.AnnualReviewId == outcome.AnnualReviewId, ct);

            if (existing != null)
            {
                existing.PerformanceLevel = outcome.PerformanceLevel;
                existing.PotentialLevel = outcome.PotentialLevel;
                existing.NineBoxId = outcome.NineBoxId;
                existing.CategoryName = outcome.CategoryName;
                existing.UpdatedAt = DateTime.UtcNow;
                existing.UpdatedBy = outcome.CreatedBy;
                existing.IsActive = true;
            }
            else
            {
                _context.AnnualReviewNineBoxOutcomes.Add(outcome);
            }

            await _context.SaveChangesAsync(ct);
        }

        public async Task<AnnualReviewNineBoxOutcome?> GetAnnualNineBoxOutcomeAsync(int annualReviewId, CancellationToken ct)
        {
            return await _context.AnnualReviewNineBoxOutcomes
                .Include(o => o.NineBox)
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.AnnualReviewId == annualReviewId && o.IsActive == true, ct);
        }

        public async Task<bool> IsAllAttributesRatedAsync(int annualReviewId, int userId, CancellationToken ct)
        {
            var totalRequired = await _context.AnnualAttributeQuestions
                .Where(q => q.IsActive == true)
                .CountAsync(ct);

            var totalRated = await _context.AnnualAttributeResponses
                .Where(r => r.AnnualReviewId == annualReviewId && r.EmployeeRatingId != null && r.IsActive == true)
                .Where(r => r.AnnualReview.EmployeeId == userId) // Data isolation
                .CountAsync(ct);

            return totalRequired > 0 && totalRated >= totalRequired;
        }

        public async Task<bool> IsAllReflectionsAnsweredAsync(int annualReviewId, int userId, CancellationToken ct)
        {
            var totalRequired = await _context.AnnualReflectionQuestions
                .Where(q => q.IsActive == true)
                .CountAsync(ct);

            var totalAnswered = await _context.AnnualReflectionAnswers
                .Where(r => r.AnnualReviewId == annualReviewId && !string.IsNullOrWhiteSpace(r.AnswerText) && r.IsActive == true)
                .Where(r => r.AnnualReview.EmployeeId == userId) // Data isolation
                .CountAsync(ct);

            return totalRequired > 0 && totalAnswered >= totalRequired;
        }

        public async Task<HRMS_Domain.Models.Entity.AnnualReview?>
GetAnnualReviewForHrAsync(
    int annualReviewId,
    int userId,
    Guid companyId,
    CancellationToken ct)
        {
            return await _context.AnnualReviews
                .Include(a => a.Status)
                .Include(a => a.Employee)
                .Include(a => a.Manager)
                .Include(a => a.AnnualReviewNineBoxOutcomes)
                .FirstOrDefaultAsync(a =>
                    a.AnnualReviewId == annualReviewId &&
                    a.EmployeeId == userId &&
                    a.IsActive == true &&
                    a.Employee!.CompanyId == companyId, 
                    ct);
        }

    }
}
