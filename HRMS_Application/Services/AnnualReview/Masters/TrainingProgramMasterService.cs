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
    public class TrainingProgramMasterService : ITrainingProgramMasterService
    {
        private readonly ITrainingProgramMasterRepository _repo;

        public TrainingProgramMasterService(ITrainingProgramMasterRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<TrainingProgramMasterDto>> GetProgramsAsync(Guid companyId, int? id, CancellationToken ct)
        {
            var programs = await _repo.GetProgramsAsync(companyId, id, ct);
            return programs.OrderBy(p => p.CreatedAt).Select(p => new TrainingProgramMasterDto
            {
                TrainingProgramId = p.TrainingProgramId,
                CompanyId = p.CompanyId,
                ProgramName = p.ProgramName,
                ProgramType = p.ProgramType,
                IsActive = p.IsActive ?? true
            }).ToList();
        }

        public async Task<int> CreateProgramAsync(TrainingProgramMasterCreateDto dto, int userId, CancellationToken ct)
        {
            var program = new TrainingProgramMaster
            {
                CompanyId = dto.CompanyId,
                ProgramName = dto.ProgramName,
                ProgramType = dto.ProgramType,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.AddProgramAsync(program, ct);
            return program.TrainingProgramId;
        }

        public async Task UpdateProgramAsync(TrainingProgramMasterUpdateDto dto, int userId, CancellationToken ct)
        {
            var programs = await _repo.GetProgramsAsync(dto.CompanyId, dto.TrainingProgramId, ct);
            var program = programs.FirstOrDefault() ?? throw new KeyNotFoundException("Training program not found");

            if (!string.IsNullOrEmpty(dto.ProgramName)) program.ProgramName = dto.ProgramName;
            if (!string.IsNullOrEmpty(dto.ProgramType)) program.ProgramType = dto.ProgramType;
            if (dto.IsActive.HasValue) program.IsActive = dto.IsActive.Value;

            program.EditedBy = userId;
            program.EditedAt = DateTime.UtcNow;

            await _repo.UpdateProgramAsync(program, dto.CompanyId, ct);
        }

        public async Task DeleteProgramAsync(int id, Guid companyId, int userId, CancellationToken ct)
        {
            await _repo.DeleteProgramAsync(id, companyId, userId, ct);
        }
    }
}
