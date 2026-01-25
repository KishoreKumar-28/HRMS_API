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
    public class AnnualAttributeMasterService : IAnnualAttributeMasterService
    {
        private readonly IAnnualAttributeMasterRepository _repo;

        public AnnualAttributeMasterService(IAnnualAttributeMasterRepository repo)
        {
            _repo = repo;
        }

        #region Attribute Master
        public async Task<List<AnnualAttributeMasterDto>> GetAttributesAsync(Guid companyId, int? id, CancellationToken ct)
        {
            var attributes = await _repo.GetAttributesAsync(companyId, id, ct);
            return attributes.Select(a => new AnnualAttributeMasterDto
            {
                AttributeId = a.AttributeId,
                CompanyId = a.CompanyId,
                AttributeName = a.AttributeName,
                IsActive = a.IsActive ?? true,
                Questions = a.AnnualAttributeQuestions
                    .Where(q => q.IsActive == true).OrderBy(q => q.CreatedAt)
                    .Select(q => new AnnualAttributeQuestionDto
                    {
                        QuestionId = q.QuestionId,
                        AttributeId = q.AttributeId,
                        QuestionText = q.QuestionText,
                        IsActive = q.IsActive ?? true
                    }).ToList()
            }).ToList();
        }

        public async Task<int> CreateAttributeAsync(AnnualAttributeMasterCreateDto dto, int userId, CancellationToken ct)
        {
            var attribute = new AnnualAttributeMaster
            {
                CompanyId = dto.CompanyId,
                AttributeName = dto.AttributeName,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            await _repo.AddAttributeAsync(attribute, ct);
            return attribute.AttributeId;
        }

        public async Task UpdateAttributeAsync(AnnualAttributeMasterUpdateDto dto, int userId, CancellationToken ct)
        {
            var attributes = await _repo.GetAttributesAsync(dto.CompanyId, dto.AttributeId, ct);
            var attribute = attributes.FirstOrDefault() ?? throw new KeyNotFoundException("Attribute not found");

            if (!string.IsNullOrEmpty(dto.AttributeName)) attribute.AttributeName = dto.AttributeName;
            if (dto.IsActive.HasValue) attribute.IsActive = dto.IsActive.Value;

            attribute.EditedBy = userId;
            attribute.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAttributeAsync(attribute, dto.CompanyId, ct);
        }

        public async Task DeleteAttributeAsync(int id, Guid companyId, int userId, CancellationToken ct)
        {
            await _repo.DeleteAttributeAsync(id, companyId, userId, ct);
        }
        #endregion

        #region Attribute Questions
        public async Task<List<AnnualAttributeQuestionDto>> GetQuestionsAsync(int? attributeId, int? questionId, CancellationToken ct)
        {
            var questions = await _repo.GetQuestionsAsync(attributeId, questionId, ct);
            return questions.Select(q => new AnnualAttributeQuestionDto
            {
                QuestionId = q.QuestionId,
                AttributeId = q.AttributeId,
                QuestionText = q.QuestionText,
                IsActive = q.IsActive ?? true
            }).ToList();
        }

        public async Task<int> CreateQuestionAsync(AnnualAttributeQuestionCreateDto dto, int userId, CancellationToken ct)
        {
            var question = new AnnualAttributeQuestion
            {
                AttributeId = dto.AttributeId,
                QuestionText = dto.QuestionText,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.AddQuestionAsync(question, ct);
            return question.QuestionId;
        }

        public async Task UpdateQuestionAsync(AnnualAttributeQuestionUpdateDto dto, int userId, CancellationToken ct)
        {
            var questions = await _repo.GetQuestionsAsync(dto.AttributeId, dto.QuestionId, ct);
            var question = questions.FirstOrDefault() ?? throw new KeyNotFoundException("Question not found");

            if (!string.IsNullOrEmpty(dto.QuestionText)) question.QuestionText = dto.QuestionText;
            if (dto.IsActive.HasValue) question.IsActive = dto.IsActive.Value;

            await _repo.UpdateQuestionAsync(question, userId, ct);
        }

        public async Task DeleteQuestionAsync(int id, int userId, CancellationToken ct)
        {
            await _repo.DeleteQuestionAsync(id, userId, ct);
        }
        #endregion
    }
}
