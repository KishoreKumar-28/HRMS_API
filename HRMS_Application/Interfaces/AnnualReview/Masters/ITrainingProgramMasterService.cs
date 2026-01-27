using HRMS_Domain.Models.DTOs.AnnualReview.Masters;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.AnnualReview.Masters
{
    public interface ITrainingProgramMasterService
    {
        Task<List<TrainingProgramMasterDto>> GetProgramsAsync(Guid companyId, int? id, CancellationToken ct);
        Task<int> CreateProgramAsync(TrainingProgramMasterCreateDto dto, int userId, CancellationToken ct);
        Task UpdateProgramAsync(TrainingProgramMasterUpdateDto dto, int userId, CancellationToken ct);
        Task DeleteProgramAsync(int id, Guid companyId, int userId, CancellationToken ct);
    }
}
