using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    public sealed class ExitInterviewResponseRepository : IExitInterviewResponseRepository
    {
        private readonly HRMSDbContext _context;

        public ExitInterviewResponseRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<IEnumerable<ExitInterviewResponseDto>> GetByOffboardIdAsync(long offboardId)
        {
            return await _context.ExitInterviewResponses
                .AsNoTracking()
                .Where(r => r.OffboardId == offboardId)
                .OrderBy(r => r.QuestionId)
                .Select(r => new ExitInterviewResponseDto
                {
                    ResponseId = r.ResponseId,
                    OffboardId = r.OffboardId,
                    EmpId = r.EmpId,
                    QuestionId = r.QuestionId,
                    AnswerText = r.AnswerText,
                    AnswerRating = r.AnswerRating,
                    AnswerBoolean = r.AnswerBoolean
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<ExitInterviewResponseDto>> GetByEmpIdAsync(int empId)
        {
            return await _context.ExitInterviewResponses
                .AsNoTracking()
                .Where(r => r.EmpId == empId)
                .OrderByDescending(r => r.OffboardId)
                .ThenBy(r => r.QuestionId)
                .Select(r => new ExitInterviewResponseDto
                {
                    ResponseId = r.ResponseId,
                    OffboardId = r.OffboardId,
                    EmpId = r.EmpId,
                    QuestionId = r.QuestionId,
                    AnswerText = r.AnswerText,
                    AnswerRating = r.AnswerRating,
                    AnswerBoolean = r.AnswerBoolean
                })
                .ToListAsync();
        }
    }
}
