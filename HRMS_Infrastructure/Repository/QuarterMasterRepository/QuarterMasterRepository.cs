using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.QuarterMasterRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.QuarterMasterRepository
{
    public class QuarterMasterRepository : IQuarterMasterRepository
    {
        private readonly HRMSDbContext _context;

        public QuarterMasterRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddQuarter(QuarterMaster quarter, int userId, Guid companyId, CancellationToken cancellationToken = default)
        {
            bool exists = await _context.QuarterMasters.AnyAsync(q => q.CompanyId == companyId
                            && q.Title.ToLower() == quarter.Title.ToLower(), cancellationToken);

            if (exists)
                throw new InvalidOperationException(
                    $"A quarter with the title '{quarter.Title}' already exists for this company.");

            await using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);

            _context.QuarterMasters.Add(quarter);
            await _context.SaveChangesAsync(cancellationToken);

            await tx.CommitAsync(cancellationToken);
        }

        public async Task UpdateQuarter(QuarterMaster quarter, int userId, Guid companyId, CancellationToken cancellationToken = default)
        {
            await using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);
            _context.QuarterMasters.Update(quarter);
            await _context.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);
        }

        public async Task DeleteQuarter(QuarterMaster quarter, int userId, Guid companyId, CancellationToken cancellationToken = default)
        {
            await using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);
            _context.QuarterMasters.Update(quarter);
            await _context.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);
        }

        public async Task<QuarterMaster?> GetQuarterById(int qId, CancellationToken cancellationToken = default)
        {
            return await _context.QuarterMasters
                .Include(q => q.CreatedByNavigation)
                .Include(q => q.EditedByNavigation)
                .FirstOrDefaultAsync(q => q.Qid == qId && q.IsActive == true, cancellationToken);
        }

        public async Task<(IEnumerable<QuarterMaster> Quarters, int TotalCount)> GetQuarters(Guid? companyId = null, int? qId = null, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var query = _context.QuarterMasters
                        .Include(q => q.Company)
                        .Include(q => q.CreatedByNavigation)
                        .Include(q => q.EditedByNavigation)
                        .Where(q => q.IsActive == true);

            if (companyId.HasValue)
            {
                query = query.Where(q => q.CompanyId == companyId.Value);
            }
            if (qId.HasValue)
            {
                query = query.Where(q => q.Qid == qId.Value);
            }
            var totalCount = await query.CountAsync(cancellationToken);
            var quarters = await query
                .OrderBy(q => q.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
            return (quarters, totalCount);
        }

        public async Task<bool> QuarterExists(string title, Guid companyId, CancellationToken cancellationToken = default)
        {
            return await _context.QuarterMasters
                .AnyAsync(q => q.Title.ToLower() == title.ToLower() && q.CompanyId == companyId && q.IsActive == true, cancellationToken);
        }

        public async Task AddQuartersAsync(List<QuarterMaster> quarters, CancellationToken ct = default)
        {
            await using var tx = await _context.Database.BeginTransactionAsync(ct);
            try
            {
                _context.QuarterMasters.AddRange(quarters);
                await _context.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
    }
}
