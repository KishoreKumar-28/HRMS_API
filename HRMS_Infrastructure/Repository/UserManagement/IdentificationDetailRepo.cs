using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement.IdentificationDetail;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.UserManagement.IdentificationRepository
{
    public class IdentificationDetailRepo : IdentificationRepo
    {
        private readonly HRMSDbContext _context;

        public IdentificationDetailRepo(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddIdentificationDetail(IdentificationDetail entity, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            _context.IdentificationDetails.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        public async Task UpdateIdentificationDetail(IdentificationDetail entity, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            _context.IdentificationDetails.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        public async Task DeleteIdentificationDetail(IdentificationDetail entity, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            _context.IdentificationDetails.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<IdentificationDetail?> GetIdentificationDetailById(int id, CancellationToken cancellationToken = default)
        {
            return await _context.IdentificationDetails
                .Include(x => x.CreatedByNavigation)
                .Include(x => x.EditedByNavigation)
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.IdentificationId == id && x.IsActive, cancellationToken);
        }

        public async Task<IEnumerable<IdentificationDetail>> GetIdentificationDetailsAsync(int callerUserId, int? identificationId, int? targetUserId, CancellationToken cancellationToken = default)
        {
            var query = _context.IdentificationDetails
                .AsNoTracking()
                .Include(x => x.CreatedByNavigation)
                .Include(x => x.EditedByNavigation)
                .Include(x => x.User)
                .Where(x => x.IsActive);

            if (targetUserId.HasValue && targetUserId.Value > 0)
                query = query.Where(x => x.UserId == targetUserId.Value);
            else
                query = query.Where(x => x.UserId == callerUserId);

            if (identificationId.HasValue && identificationId.Value > 0)
                query = query.Where(x => x.IdentificationId == identificationId.Value);

            return await query.ToListAsync(cancellationToken);
        }
    }
}
