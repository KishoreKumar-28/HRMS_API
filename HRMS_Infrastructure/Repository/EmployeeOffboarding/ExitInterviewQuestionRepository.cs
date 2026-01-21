using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    public sealed class ExitInterviewQuestionRepository : IExitInterviewQuestionRepository
    {
        private readonly HRMSDbContext _context;

        public ExitInterviewQuestionRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IEnumerable<ExitInterviewQuestionDto>> GetAllAsync(Guid? companyId = null)
        {
            var query = _context.ExitInterviewQuestions.AsNoTracking().Where(q => q.IsActive);

            if (companyId.HasValue)
            {
                query = query.Where(q => q.CompanyId == companyId.Value || q.CompanyId == null);
            }

            return await query
                .OrderBy(q => q.DisplayOrder)
                .Select(q => new ExitInterviewQuestionDto
                {
                    QuestionId = q.QuestionId,
                    QuestionText = q.QuestionText,
                    QuestionType = q.QuestionType,
                    IsRequired = q.IsRequired,
                    DisplayOrder = q.DisplayOrder,
                    CompanyId = q.CompanyId,
                    IsActive = q.IsActive
                })
                .ToListAsync();
        }
    }
}
