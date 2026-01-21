using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
    /// <inheritdoc />
    public sealed class ClearanceTypeRepository : IClearanceTypeRepository
    {
        private readonly HRMSDbContext _context;

        public ClearanceTypeRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <inheritdoc />
        public async Task<IEnumerable<ClearanceTypeDto>> GetAllAsync(Guid? companyId = null)
        {
            var query = _context.ClearanceTypes.AsNoTracking().Where(c => c.IsActive);

            if (companyId.HasValue)
            {
                query = query.Where(c => c.CompanyId == companyId.Value || c.CompanyId == null);
            }

            return await query
                .OrderBy(c => c.ClearanceName)
                .Select(c => new ClearanceTypeDto
                {
                    ClearanceTypeId = c.ClearanceTypeId,
                    CompanyId = c.CompanyId,
                    ClearanceName = c.ClearanceName,
                    IsActive = c.IsActive,
                    CreatedBy = c.CreatedBy,
                    EditedBy = c.EditedBy,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    AuditId = c.AuditId
                })
                .ToListAsync();
        }
    }
}
