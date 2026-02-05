using HRMS_Domain.Models.Entity;
using HRMS_Domain.Context;
using HRMS_Infrastructure.Interfaces.AnnualReview;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.AnnualReview
{
    public class TrainingProgramMasterRepository : ITrainingProgramMasterRepository
    {
        private readonly HRMSDbContext _context;

        public TrainingProgramMasterRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<List<TrainingProgramMaster>> GetProgramsAsync(Guid companyId, int? id, CancellationToken ct)
        {
            var query = _context.TrainingProgramMasters
                .Where(p => p.CompanyId == companyId && p.IsActive == true);

            if (id.HasValue)
            {
                query = query.Where(p => p.TrainingProgramId == id.Value);
            }

            return await query.OrderBy(p => p.ProgramName).ToListAsync(ct);
        }

        public async Task AddProgramAsync(TrainingProgramMaster program, CancellationToken ct)
        {
            await _context.TrainingProgramMasters.AddAsync(program, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateProgramAsync(TrainingProgramMaster program, Guid companyId, CancellationToken ct)
        {
            if (program.CompanyId != companyId)
                throw new UnauthorizedAccessException("Company mismatch.");

            _context.TrainingProgramMasters.Update(program);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteProgramAsync(int id, Guid companyId, int userId, CancellationToken ct)
        {
            var program = await _context.TrainingProgramMasters
                .FirstOrDefaultAsync(p => p.TrainingProgramId == id && p.CompanyId == companyId, ct);

            if (program != null)
            {
                program.IsActive = false;
                program.EditedBy = userId;
                program.EditedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync(ct);
            }
        }
    }
}
