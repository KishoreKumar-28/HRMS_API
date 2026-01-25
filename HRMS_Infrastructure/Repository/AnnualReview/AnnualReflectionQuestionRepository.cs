using HRMS_Domain.Models.Entity;
using HRMS_Domain.Context;
using HRMS_Infrastructure.Interfaces.AnnualReview;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.AnnualReview
{
    public class AnnualReflectionQuestionRepository : IAnnualReflectionQuestionRepository
    {
        private readonly HRMSDbContext _context;

        public AnnualReflectionQuestionRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<AnnualReflectionQuestion>> GetQuestionsAsync(Guid companyId, int? id, CancellationToken ct)
        {
            var query = _context.AnnualReflectionQuestions
                .Where(q => q.CompanyId == companyId && q.IsActive == true);

            if (id.HasValue)
            {
                query = query.Where(q => q.QuestionId == id.Value);
            }

            return await query.OrderBy(q => q.CreatedAt).ToListAsync(ct);
        }

        public async Task AddQuestionAsync(AnnualReflectionQuestion question, CancellationToken ct)
        {
            await _context.AnnualReflectionQuestions.AddAsync(question, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateQuestionAsync(AnnualReflectionQuestion question, Guid companyId, CancellationToken ct)
        {
            if (question.CompanyId != companyId)
                throw new UnauthorizedAccessException("Company mismatch.");

            _context.AnnualReflectionQuestions.Update(question);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteQuestionAsync(int id, Guid companyId, int userId, CancellationToken ct)
        {
            var question = await _context.AnnualReflectionQuestions
                .FirstOrDefaultAsync(q => q.QuestionId == id && q.CompanyId == companyId, ct);

            if (question != null)
            {
                question.IsActive = false;
                question.EditedBy = userId;
                question.EditedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync(ct);
            }
        }
    }
}
