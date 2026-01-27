using HRMS_Application.Interfaces.AnnualReview.Masters;
using HRMS_Domain.Constants;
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
    public class GlobalAnnualMasterService : IGlobalAnnualMasterService
    {
        private readonly IGlobalAnnualMasterRepository _repo;
        private readonly IAnnualAttributeMasterRepository _attrRepo;
        private readonly IAnnualReflectionQuestionRepository _reflectRepo;
        private readonly ITrainingProgramMasterRepository _trainingRepo;

        public GlobalAnnualMasterService(
            IGlobalAnnualMasterRepository repo,
            IAnnualAttributeMasterRepository attrRepo,
            IAnnualReflectionQuestionRepository reflectRepo,
            ITrainingProgramMasterRepository trainingRepo)
        {
            _repo = repo;
            _attrRepo = attrRepo;
            _reflectRepo = reflectRepo;
            _trainingRepo = trainingRepo;
        }

        public async Task<List<GlobalAnnualMasterDto>> GetTabsAsync(Guid companyId, int? id, CancellationToken ct)
        {
            var tabs = await _repo.GetTabsAsync(companyId, id, ct);

            // Fetch all master data for bulk mapping
            var attributes = await _attrRepo.GetAttributesAsync(companyId, null, ct);
            var reflections = await _reflectRepo.GetQuestionsAsync(companyId, null, ct);
            var programs = await _trainingRepo.GetProgramsAsync(companyId, null, ct);

            return tabs.Select(t =>
            {
                var dto = new GlobalAnnualMasterDto
                {
                    GlobalAnnualId = t.GlobalAnnualId,
                    CompanyId = t.CompanyId,
                    TabKey = t.TabKey,
                    TabName = t.TabName,
                    DisplayOrder = t.DisplayOrder,
                    IsActive = t.IsActive ?? true
                };

                // Dynamic data mapping without a switch statement
                var key = t.TabKey?.ToUpper();

                if (key == TableConstants.AnnualTabAttribute)
                {
                    dto.Attributes = attributes.Select(a => new AnnualAttributeMasterDto
                    {
                        AttributeId = a.AttributeId,
                        CompanyId = a.CompanyId,
                        AttributeName = a.AttributeName,
                        IsActive = a.IsActive ?? false,
                        Questions = a.AnnualAttributeQuestions.Select(q => new AnnualAttributeQuestionDto
                        {
                            QuestionId = q.QuestionId,
                            AttributeId = q.AttributeId,
                            QuestionText = q.QuestionText,
                            IsActive = q.IsActive ?? false
                        }).ToList()
                    }).ToList();
                }
                else if (key == TableConstants.AnnualTabReflection)
                {
                    dto.ReflectionQuestions = reflections.Select(q => new AnnualReflectionQuestionDto
                    {
                        QuestionId = q.QuestionId,
                        CompanyId = q.CompanyId,
                        QuestionText = q.QuestionText,
                        IsActive = q.IsActive ?? false
                    }).ToList();
                }
                else if (key == TableConstants.AnnualTabTraining)
                {
                    dto.TrainingPrograms = programs.Select(p => new TrainingProgramMasterDto
                    {
                        TrainingProgramId = p.TrainingProgramId,
                        CompanyId = p.CompanyId,
                        ProgramName = p.ProgramName,
                        ProgramType = p.ProgramType,
                        IsActive = p.IsActive ?? false
                    }).ToList();
                }

                return dto;
            }).ToList();
        }

        public async Task<int> CreateTabAsync(GlobalAnnualMasterCreateDto dto, int userId, CancellationToken ct)
        {
            var tab = new GlobalAnnualMaster
            {
                CompanyId = dto.CompanyId,
                TabKey = dto.TabKey,
                TabName = dto.TabName,
                DisplayOrder = dto.DisplayOrder,
                CreatedBy = userId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddTabAsync(tab, ct);
            return tab.GlobalAnnualId;
        }

        public async Task UpdateTabAsync(GlobalAnnualMasterUpdateDto dto, int userId, CancellationToken ct)
        {
            var tabs = await _repo.GetTabsAsync(dto.CompanyId, dto.GlobalAnnualId, ct);
            var tab = tabs.FirstOrDefault() ?? throw new KeyNotFoundException("Tab not found");

            if (!string.IsNullOrEmpty(dto.TabKey)) tab.TabKey = dto.TabKey;
            if (!string.IsNullOrEmpty(dto.TabName)) tab.TabName = dto.TabName;
            if (dto.DisplayOrder.HasValue) tab.DisplayOrder = dto.DisplayOrder.Value;
            if (dto.IsActive.HasValue) tab.IsActive = dto.IsActive.Value;
            tab.EditedBy = userId;
            tab.EditedAt = DateTime.UtcNow;

            await _repo.UpdateTabAsync(tab, dto.CompanyId, ct);
        }

        public async Task DeleteTabAsync(int id, Guid companyId, int userId, CancellationToken ct)
        {
            await _repo.DeleteTabAsync(id, companyId, userId, ct);
        }
    }
}
