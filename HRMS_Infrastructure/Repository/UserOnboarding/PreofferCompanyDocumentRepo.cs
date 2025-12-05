using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserOnboarding
{
    public class PreofferCompanyDocumentRepository : IPreofferCompanyDocument
    {
        private readonly HRMSDbContext _context;

        public PreofferCompanyDocumentRepository(HRMSDbContext context)
        {
            _context = context;
        }

        #region Create
        public async Task<long> CreatePreofferCompanyDocumentAsync(PreofferCompanyDocument entity, CancellationToken ct)
        {
            await _context.PreofferCompanyDocuments.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);
            return entity.PreofferCompanyDocId;
        }
        #endregion

        #region Update
        public async Task<bool> UpdatePreofferCompanyDocumentAsync(PreofferCompanyDocument entity, CancellationToken ct)
        {
            var db = await _context.PreofferCompanyDocuments
       .FirstOrDefaultAsync(x => x.PreofferCompanyDocId == entity.PreofferCompanyDocId, ct);
            if (db == null) return false;

            db.DocumentTypeId = entity.DocumentTypeId;
            db.IsActive = entity.IsActive;
            db.IsRequired = entity.IsRequired;
            db.EditedBy = entity.EditedBy;
            db.EditedAt = entity.EditedAt;
            db.ReasonId = entity.ReasonId;
            await _context.SaveChangesAsync(ct);
            return true;
        }
        #endregion

        #region Get By Id
        public async Task<PreofferCompanyDocument?> GetPreofferCompanyDocumentByIdAsync(long id, CancellationToken ct)
        {
            return await _context.PreofferCompanyDocuments
                .AsNoTracking()
                .Include(d => d.DocumentType)
                .FirstOrDefaultAsync(x => x.PreofferCompanyDocId == id, ct);
        }

        public async Task<PreofferCompanyDocument?> GetPreofferCompanyDocumentByDocIdAsync(long docId,Guid companyId, CancellationToken ct)
        {
            return await _context.PreofferCompanyDocuments
                .AsNoTracking()
                .Include(d => d.DocumentType)
                .FirstOrDefaultAsync(x => x.CompanyId== companyId && x.DocumentType.DocumentTypeId == docId && x.IsActive==true, ct);
        }

        #endregion

        #region Get All By Company
        public async Task<IEnumerable<PreofferCompanyDocument>> GetPreofferCompanyDocumentsByCompanyIdAsync(Guid companyId, CancellationToken ct)
        {
            return await _context.PreofferCompanyDocuments
                .AsNoTracking()
                .Include(d => d.DocumentType).ThenInclude(dt => dt.DocumentTypeMaster)
                .Where(x => x.CompanyId == companyId && x.IsActive)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<IEnumerable<PreofferCompanyDocument>> GetPreofferCompanyDocumentsByCompanyIdInActiveAsync(Guid companyId, CancellationToken ct)
        {
            return await _context.PreofferCompanyDocuments
                .AsNoTracking()
                .Include(d => d.DocumentType).ThenInclude(dt => dt.DocumentTypeMaster)
                .Where(x => x.CompanyId == companyId && x.IsActive==false)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<IEnumerable<PreofferCompanyDocumentListDto>> GetPreofferCompanyDocumentsWithMasterAsync(Guid companyId, CancellationToken ct)
        {
            var result = await _context.PreofferCompanyDocuments
                .AsNoTracking()
                .Include(p => p.Company)
                .Include(p => p.DocumentType)
                    .ThenInclude(dt => dt.DocumentTypeMaster) // 🔹 include master level
                .Where(p => p.CompanyId == companyId && p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PreofferCompanyDocumentListDto
                {
                    PreofferCompanyDocId = p.PreofferCompanyDocId,
                    CompanyId = p.CompanyId,
                    CompanyName = p.Company.Name,
                    DocumentTypeId = p.DocumentTypeId,
                    DocumentTypeName = p.DocumentType.DocumentTypeName,
                    DocumentTypeMasterId = p.DocumentType.DocumentTypeMasterId,
                    DocumentTypeMasterName = p.DocumentType.DocumentTypeMaster.DocumentTypeMasterName,
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt
                })
                .ToListAsync(ct);

            return result;
        }

        public IQueryable<PreofferCompanyDocumentListDto> QueryPreofferCompanyDocumentsWithMaster(Guid companyId, int docTypeMasterId)
        {
            // Project directly — no Include required because we are selecting scalar/related fields.
            var query = _context.PreofferCompanyDocuments
                .AsNoTracking()
                .Include(p=>p.DocumentType).ThenInclude(pt=>pt.DocumentTypeMaster)
                .Where(p => p.IsActive && p.CompanyId == companyId
                            && p.DocumentType != null
                            && p.DocumentType.DocumentTypeMasterId == docTypeMasterId)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PreofferCompanyDocumentListDto
                {
                    PreofferCompanyDocId = p.PreofferCompanyDocId,
                    CompanyId = p.CompanyId,
                    // use null-propagation to avoid possible null navigation properties
                    IsRequired = p.IsRequired??false,
                    CompanyName = p.Company != null ? p.Company.Name : null,
                    DocumentTypeId = p.DocumentTypeId,
                    DocumentTypeName = p.DocumentType != null ? p.DocumentType.DocumentTypeName : null,
                    DocumentTypeMasterId = (int)(p.DocumentType != null ? p.DocumentType.DocumentTypeMasterId : (int?)null),
                    DocumentTypeMasterName = p.DocumentType != null && p.DocumentType.DocumentTypeMaster != null
                        ? p.DocumentType.DocumentTypeMaster.DocumentTypeMasterName
                        : null,
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt
                });

            return query;
        }

        #endregion

        #region Deactivate
        public async Task<bool> DeactivatePreofferCompanyDocumentAsync(long id, int userId, string? reason, CancellationToken ct)
        {
            var entity = await _context.PreofferCompanyDocuments.FirstOrDefaultAsync(x => x.PreofferCompanyDocId == id, ct);
            if (entity == null) return false;

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            _context.PreofferCompanyDocuments.Update(entity);
            return await _context.SaveChangesAsync(ct) > 0;
        }
        #endregion

        #region Exists Check
        public async Task<bool> ExistsAsync(Guid companyId, int documentTypeId, CancellationToken ct)
        {
            return await _context.PreofferCompanyDocuments
                .AsNoTracking()
                .AnyAsync(x => x.CompanyId == companyId && x.DocumentTypeId == documentTypeId && x.IsActive, ct);
        }

        public async Task<bool> ExistsForCompanyExceptIdAsync(Guid companyId, int documentTypeId, long exceptId, CancellationToken ct)
        {
            return await _context.PreofferCompanyDocuments
                .AsNoTracking()
                .AnyAsync(x =>
                    x.CompanyId == companyId &&
                    x.DocumentTypeId == documentTypeId &&
                    x.PreofferCompanyDocId != exceptId &&
                    x.IsActive, ct);
        }
        #endregion


       


    }
}
