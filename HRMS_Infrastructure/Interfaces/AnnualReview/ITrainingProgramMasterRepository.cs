using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.AnnualReview
{
    public interface ITrainingProgramMasterRepository
    {
        Task<List<TrainingProgramMaster>> GetProgramsAsync(Guid companyId, int? id, CancellationToken ct);
        Task AddProgramAsync(TrainingProgramMaster program, CancellationToken ct);
        Task UpdateProgramAsync(TrainingProgramMaster program, Guid companyId, CancellationToken ct);
        Task DeleteProgramAsync(int id, Guid companyId, int userId, CancellationToken ct);
    }
}
