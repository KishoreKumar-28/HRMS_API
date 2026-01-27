using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.AnnualReview;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.AnnualReview
{
    public class AnnualAttributeMasterRepository : IAnnualAttributeMasterRepository
    {
        private readonly HRMSDbContext _context;

        public AnnualAttributeMasterRepository(HRMSDbContext context)
        {
            _context = context;
        }

        #region Attribute Master
        public async Task<List<AnnualAttributeMaster>> GetAttributesAsync(Guid companyId, int? id, CancellationToken ct)
        {
            var query = _context.AnnualAttributeMasters
                .Include(a => a.AnnualAttributeQuestions)
                .Where(a => a.CompanyId == companyId && a.IsActive == true);

            if (id.HasValue)
            {
                query = query.Where(a => a.AttributeId == id.Value);
            }

            return await query.OrderBy(a => a.CreatedAt).ToListAsync(ct);
        }

        public async Task AddAttributeAsync(AnnualAttributeMaster attribute, CancellationToken ct)
        {
            await _context.AnnualAttributeMasters.AddAsync(attribute, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateAttributeAsync(AnnualAttributeMaster attribute, Guid companyId, CancellationToken ct)
        {
            if (attribute.CompanyId != companyId)
                throw new UnauthorizedAccessException("Company mismatch.");

            _context.AnnualAttributeMasters.Update(attribute);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteAttributeAsync(int id, Guid companyId, int userId, CancellationToken ct)
        {
            var attribute = await _context.AnnualAttributeMasters
                .FirstOrDefaultAsync(a => a.AttributeId == id && a.CompanyId == companyId, ct);

            if (attribute != null)
            {
                attribute.IsActive = false;
                attribute.EditedBy = userId;
                attribute.EditedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync(ct);
            }
        }
        #endregion

        #region Attribute Questions
        public async Task<List<AnnualAttributeQuestion>> GetQuestionsAsync(int? attributeId, int? questionId, CancellationToken ct)
        {
            var query = _context.AnnualAttributeQuestions.Where(q => q.IsActive == true);

            if (attributeId.HasValue)
            {
                query = query.Where(q => q.AttributeId == attributeId.Value);
            }

            if (questionId.HasValue)
            {
                query = query.Where(q => q.QuestionId == questionId.Value);
            }

            return await query.ToListAsync(ct);
        }

        public async Task AddQuestionAsync(AnnualAttributeQuestion question, CancellationToken ct)
        {
            await _context.AnnualAttributeQuestions.AddAsync(question, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateQuestionAsync(AnnualAttributeQuestion question, int userId, CancellationToken ct)
        {
            question.EditedBy = userId;
            question.EditedAt = DateTime.UtcNow;
            _context.AnnualAttributeQuestions.Update(question);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteQuestionAsync(int id, int userId, CancellationToken ct)
        {
            var question = await _context.AnnualAttributeQuestions.FindAsync(new object[] { id }, ct);
            if (question != null)
            {
                question.IsActive = false;
                question.EditedBy = userId;
                question.EditedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync(ct);
            }
        }
        #endregion
    }
}
