using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class LanguageDataRepo : ILanguageData
    {
        private readonly HRMSDbContext _dbContext;

        public LanguageDataRepo(HRMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<LanguageDataDto>> GetLanguageDataListAsync(
            int? userId = null, int? languageDataId = null, bool? isActive = null, CancellationToken ct = default)
        {
            var query = from l in _dbContext.LanguageData
                        join createdByUser in _dbContext.Users on l.CreatedBy equals createdByUser.UserId into createdByGroup
                        from createdByUser in createdByGroup.DefaultIfEmpty()
                        join editedByUser in _dbContext.Users on l.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()
                        where (!userId.HasValue || l.UserId == userId)
                           && (!languageDataId.HasValue || l.LanguageDataId == languageDataId)
                           && (!isActive.HasValue || l.IsActive == isActive)
                        select new LanguageDataDto
                        {
                            LanguageDataId = l.LanguageDataId,
                            UserId = l.UserId,
                            LanguageId = l.LanguageId,
                            Read = l.Read,
                            Write = l.Write,
                            Speak = l.Speak,
                            IsActive = l.IsActive,
                            CreatedBy = l.CreatedBy,
                            CreatedByName = createdByUser.UserName,
                            EditedBy = l.EditedBy,
                            EditedByName = editedByUser.UserName,
                            CreatedAt = l.CreatedAt,
                            EditedAt = l.EditedAt,
                            ReasonId = l.ReasonId
                        };

            return await query.ToListAsync(ct);
        }

        public async Task<LanguageDatum?> GetByIdAsync(int languageDataId, CancellationToken ct = default)
        {
            return await _dbContext.LanguageData.FindAsync(new object[] { languageDataId }, ct);
        }

        public async Task SaveAsync(LanguageDatum entity, CancellationToken ct = default)
        {
            await _dbContext.LanguageData.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(LanguageDatum entity, CancellationToken ct = default)
        {
            _dbContext.LanguageData.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(LanguageDatum entity, CancellationToken ct = default)
        {
            entity.IsActive = false; // Soft delete
            _dbContext.LanguageData.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }
    }
}
