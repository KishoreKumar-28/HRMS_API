using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Masters;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Masters
{
    public class EmployeePrefixRepo : IEmployeePrefix
    {
        private readonly HRMSDbContext _context;
        private readonly IAuditRepository _auditRepository;
        public EmployeePrefixRepo(HRMSDbContext context, IAuditRepository auditRepository)
        {
            _auditRepository = auditRepository;
            _context = context;
        }

        public IQueryable<EmployeePrefixMaster> GetPrefixesQueryable(
             string? searchText,
     Guid? companyId = null,
        int? empTypeId = null,
        bool? isActive = true,
        string? sortOrder = "asc",
        CancellationToken ct = default
    )
        {
            var query = _context.EmployeePrefixMasters
                .AsNoTracking()
                .Include(x=>x.Company)
                .Include(x => x.EmpType)
                .Include(p => p.CreatedByNavigation)
                .Include(p => p.EditedByNavigation)
                .AsQueryable();

            if (companyId.HasValue)
                query = query.Where(p => p.CompanyId == companyId.Value);

            if (empTypeId.HasValue)
                query = query.Where(p => p.EmpTypeId == empTypeId.Value);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);


            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();

                query = query.Where(p =>
                    p.Prefix.Contains(searchText)
                );
            }

            return query;
        }


        public async Task<IEnumerable<EmployeePrefixLoadDto>> GetPrefixesAsync(
        Guid? companyId = null,
        int? empTypeId = null,
        bool? isActive = true,
        string? sortOrder = "asc",
        CancellationToken ct = default)
        {
            var query = _context.EmployeePrefixMasters.AsQueryable();

            if (companyId.HasValue)
                query = query.Where(p => p.CompanyId == companyId.Value);

            if (empTypeId.HasValue)
                query = query.Where(p => p.EmpTypeId == empTypeId.Value);

            if (isActive.HasValue)
                query = query.Where(p => p.IsActive == isActive.Value);

            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(p => p.Prefix)
                : query.OrderBy(p => p.Prefix);

            return await query
                .Select(p => new EmployeePrefixLoadDto
                {
                    PrefixId = p.PrefixId,
                    Prefix = p.Prefix,
                    CompanyId = p.CompanyId,
                    EmpTypeId = p.EmpTypeId,
                    Sequence = p.Sequence,
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt,
                    EditedAt = p.EditedAt,
                    ReasonId = p.ReasonId
                })
                .ToListAsync(ct);
        }

      
        // Get by ID
        public async Task<EmployeePrefixMaster?> GetPrefixByIdAsync(int prefixId, CancellationToken ct = default)
        {
            var entity = await _context.EmployeePrefixMasters.FindAsync(new object[] { prefixId }, ct);
            if (entity == null) return null;

            return entity;
        }

        // Add prefix
        public async Task<int> CreatePrefixAsync(EmployeePrefixMaster entity, CancellationToken ct = default)
        {
            _context.EmployeePrefixMasters.Add(entity);
            await _context.SaveChangesAsync(ct);
            return entity.PrefixId;
        }

        // Update prefix
        public async Task UpdatePrefixAsync(EmployeePrefixMaster entity, CancellationToken ct = default)
        {        
            _context.EmployeePrefixMasters.Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        // Soft delete prefix
        public async Task DeletePrefixAsync(int prefixId, int logUserId, CancellationToken ct = default)
        {
            var entity = await _context.EmployeePrefixMasters.FindAsync(new object[] { prefixId }, ct)
                         ?? throw new KeyNotFoundException($"PrefixId {prefixId} not found.");

            entity.IsActive = false;
            entity.EditedBy = logUserId;
            entity.EditedAt = DateTime.UtcNow;

            _context.EmployeePrefixMasters.Update(entity);
            await _context.SaveChangesAsync(ct);
        }


        public async Task UpdateSequenceAsync(Guid companyId, int empTypeId, int sequence, int loggedUser, CancellationToken ct = default)
        {
            // Fetch the prefix record for the given company and employee type
            var prefixMaster = await _context.EmployeePrefixMasters
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.EmpTypeId == empTypeId, ct);

            if (prefixMaster == null)
                throw new KeyNotFoundException($"EmployeePrefixMaster not found for CompanyId {companyId} and EmpTypeId {empTypeId}.");

            // Update the sequence to the new value
            prefixMaster.Sequence = sequence;
            prefixMaster.EditedAt = DateTime.UtcNow;
            // Optionally, set EditedBy if you track it
            prefixMaster.EditedBy = loggedUser;

            _context.EmployeePrefixMasters.Update(prefixMaster);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> ExcludePrefixExistAsync(
  string prefix,
      int prefixId,
  CancellationToken ct = default)
        {

            var query = _context.EmployeePrefixMasters.AsNoTracking()
                .Where(u =>
                    u.Prefix.ToLower().Trim() == prefix.ToLower().Trim()
                    );
            if (prefixId is int id)
                query = query.Where(u => u.PrefixId != id);
            return await query.AnyAsync(ct);
        }
        public async Task<bool> ExistsPrefixAsync(
    string prefix,
    CancellationToken ct = default)
        {

            return await _context.EmployeePrefixMasters.AnyAsync(u =>
                    u.Prefix.ToLower().Trim() == prefix.ToLower().Trim(),
                    ct);
        }

        public async Task<bool> IsEmployeePrefixInUseAsync(string prefix, CancellationToken ct = default)
        {
            
            return await _context.EmployeePrefixMasters.AnyAsync(a => a.Prefix == prefix && a.Sequence>0, ct);
        }

    }
}
