using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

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
            return await (from r in _context.ExitInterviewResponses.AsNoTracking()
                          join q in _context.ExitInterviewQuestions.AsNoTracking()
                              on r.QuestionId equals q.QuestionId into qj
                          from q in qj.DefaultIfEmpty()
                          where r.OffboardId == offboardId
                          orderby r.QuestionId
                          select new ExitInterviewResponseDto
                          {
                              ResponseId = r.ResponseId,
                              OffboardId = r.OffboardId,
                              EmpId = r.EmpId,
                              QuestionId = r.QuestionId,
                              QuestionText = q != null ? q.QuestionText : null,
                              AnswerText = r.AnswerText,
                              AnswerRating = r.AnswerRating,
                              AnswerBoolean = r.AnswerBoolean
                          })
                .ToListAsync();
        }

        public async Task<IEnumerable<ExitInterviewResponseDto>> GetByEmpIdAsync(int empId)
        {
            return await (from r in _context.ExitInterviewResponses.AsNoTracking()
                          join q in _context.ExitInterviewQuestions.AsNoTracking()
                              on r.QuestionId equals q.QuestionId into qj
                          from q in qj.DefaultIfEmpty()
                          where r.EmpId == empId
                          orderby r.OffboardId descending, r.QuestionId
                          select new ExitInterviewResponseDto
                          {
                              ResponseId = r.ResponseId,
                              OffboardId = r.OffboardId,
                              EmpId = r.EmpId,
                              QuestionId = r.QuestionId,
                              QuestionText = q != null ? q.QuestionText : null,
                              AnswerText = r.AnswerText,
                              AnswerRating = r.AnswerRating,
                              AnswerBoolean = r.AnswerBoolean
                          })
                .ToListAsync();
        }

		public async Task SaveAsync(long offboardId, int empId, IEnumerable<ExitInterviewResponseDto> responses, int createdBy)
		{
			await using var transaction = await _context.Database.BeginTransactionAsync();
			try
			{
				var dtos = responses.ToList();
				var questionIds = dtos
					.Select(r => r.QuestionId)
					.Distinct()
					.ToList();

				var existing = await _context.ExitInterviewResponses
					.Where(r => r.OffboardId == offboardId && r.EmpId == empId && questionIds.Contains(r.QuestionId))
					.ToListAsync();

				var options = new JsonSerializerOptions
				{
					ReferenceHandler = ReferenceHandler.Preserve
				};

				var oldValue = JsonSerializer.Serialize(
					existing.Select(e => new ExitInterviewResponseDto
					{
						ResponseId = e.ResponseId,
						OffboardId = e.OffboardId,
						EmpId = e.EmpId,
						QuestionId = e.QuestionId,
						AnswerText = e.AnswerText,
						AnswerRating = e.AnswerRating,
						AnswerBoolean = e.AnswerBoolean
					}),
					options);

				foreach (var dto in dtos)
				{
					var entity = existing.FirstOrDefault(e => e.QuestionId == dto.QuestionId);
					if (entity == null)
					{
						_context.ExitInterviewResponses.Add(new ExitInterviewResponse
						{
							OffboardId = offboardId,
							EmpId = empId,
							QuestionId = dto.QuestionId,
							AnswerText = dto.AnswerText,
							AnswerRating = dto.AnswerRating,
							AnswerBoolean = dto.AnswerBoolean,
							CreatedBy = createdBy,
							CreatedAt = DateTime.UtcNow,
							UpdatedAt = DateTime.UtcNow,
						});
					}
					else
					{
						entity.AnswerText = dto.AnswerText;
						entity.AnswerRating = dto.AnswerRating;
						entity.AnswerBoolean = dto.AnswerBoolean;
						entity.UpdatedAt = DateTime.UtcNow;
						entity.EditedBy = createdBy;
					}
				}

				await _context.SaveChangesAsync();

				// Snapshot new values after save (includes created rows)
				var newRows = await _context.ExitInterviewResponses
					.AsNoTracking()
					.Where(r => r.OffboardId == offboardId && r.EmpId == empId && questionIds.Contains(r.QuestionId))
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

				var newValue = JsonSerializer.Serialize(newRows, options);

				var auditLog = new AuditLog
				{
					TableName = _context.Model.FindEntityType(typeof(ExitInterviewResponse))?.GetTableName(),
					RecordId = offboardId.ToString(),
					OldValue = oldValue,
					NewValue = newValue,
					AuditInfo = "Saved Exit Interview Responses",
					EditBy = createdBy,
					EditedAt = DateTime.UtcNow
				};

				_context.AuditLogs.Add(auditLog);
				await _context.SaveChangesAsync();

				// Update AuditId on affected rows
				var rowsToUpdate = await _context.ExitInterviewResponses
					.Where(r => r.OffboardId == offboardId && r.EmpId == empId && questionIds.Contains(r.QuestionId))
					.ToListAsync();

				foreach (var r in rowsToUpdate)
					r.AuditId = auditLog.AuditId;

				_context.ExitInterviewResponses.UpdateRange(rowsToUpdate);
				await _context.SaveChangesAsync();

				await transaction.CommitAsync();
			}
			catch
			{
				await transaction.RollbackAsync();
				throw;
			}
		}
    }
}
