using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.AadharApproval;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.AadharApprovals
{
    public class AadharApprovalRepo:IAadharApproval
    {
        private readonly HRMSDbContext _hRMSDbContext;
        public AadharApprovalRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext= hRMSDbContext;
        }

        public async Task<IdentificationDetail?> CheckAadharExists(string aadharNumber,Guid companyId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.IdentificationDetails.Where(x => x.AadharNo == aadharNumber && x.User.CompanyId== companyId && x.IsActive==true).FirstOrDefaultAsync(ct);
        }
    }
}
