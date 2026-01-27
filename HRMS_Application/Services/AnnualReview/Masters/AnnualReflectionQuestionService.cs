using HRMS_Application.Interfaces.AnnualReview.Masters;
using HRMS_Domain.Models.DTOs.AnnualReview.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.AnnualReview;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.AnnualReview.Masters
{
    public class AnnualReflectionQuestionService : IAnnualReflectionQuestionService
    {
        private readonly IAnnualReflectionQuestionRepository _repo;

        public AnnualReflectionQuestionService(IAnnualReflectionQuestionRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<AnnualReflectionQuestionDto>> GetQuestionsAsync(Guid companyId, int? id, CancellationToken ct)
        {
            var questions = await _repo.GetQuestionsAsync(companyId, id, ct);
            return questions.Select(q => new AnnualReflectionQuestionDto
            {
                QuestionId = q.QuestionId,
                CompanyId = q.CompanyId,
                QuestionText = q.QuestionText,
                IsActive = q.IsActive ?? true
            }).ToList();
        }

        public async Task<int> CreateQuestionAsync(AnnualReflectionQuestionCreateDto dto, int userId, CancellationToken ct)
        {
            var question = new AnnualReflectionQuestion
            {
                CompanyId = dto.CompanyId,
                QuestionText = dto.QuestionText,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.AddQuestionAsync(question, ct);
            return question.QuestionId;
        }

        public async Task UpdateQuestionAsync(AnnualReflectionQuestionUpdateDto dto, int userId, CancellationToken ct)
        {
            var questions = await _repo.GetQuestionsAsync(dto.CompanyId, dto.QuestionId, ct);
            var question = questions.FirstOrDefault() ?? throw new KeyNotFoundException("Reflection question not found");

            if (!string.IsNullOrEmpty(dto.QuestionText)) question.QuestionText = dto.QuestionText;
            if (dto.IsActive.HasValue) question.IsActive = dto.IsActive.Value;

            question.EditedBy = userId;
            question.EditedAt = DateTime.UtcNow;

            await _repo.UpdateQuestionAsync(question, dto.CompanyId, ct);
        }

        public async Task DeleteQuestionAsync(int id, Guid companyId, int userId, CancellationToken ct)
        {
            await _repo.DeleteQuestionAsync(id, companyId, userId, ct);
        }
    }
}
