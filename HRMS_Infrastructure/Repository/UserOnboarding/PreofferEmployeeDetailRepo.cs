using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserOnboarding
{
    public class PreofferEmployeeDetailRepo:IPreofferEmployeeDetail
    {
        private readonly HRMSDbContext _hRMSDbContext;
        private readonly IAuditRepository _auditRepository;
        public PreofferEmployeeDetailRepo(HRMSDbContext hRMSDbContext,IAuditRepository auditRepository) 
        { 
            _hRMSDbContext = hRMSDbContext;
            _auditRepository = auditRepository;
        }
        public async Task<long> AddAsync(PreofferEmployeeDetail entity, CancellationToken ct = default)
        {
            await _hRMSDbContext.PreofferEmployeeDetails.AddAsync(entity, ct);
            await _hRMSDbContext.SaveChangesAsync(ct);
            return entity.PreofferEmpDetailId;
        }

        public async Task UpdateAsync(PreofferEmployeeDetail entity, CancellationToken ct = default)
        {
            _hRMSDbContext.PreofferEmployeeDetails.Update(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }

        public async Task<PreofferEmployeeDetail?> GetByTempUserIdAsync(int tempUserId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.PreofferEmployeeDetails
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.TempUserId == tempUserId, ct);
        }

        public async Task<bool> ExistsByTempUserIdAsync(int tempUserId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.PreofferEmployeeDetails
                .AsNoTracking()
                .AnyAsync(p => p.TempUserId == tempUserId && p.IsActive==true, ct);
        }
    }
}
