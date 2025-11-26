using HRMS_Domain.Context;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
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

    }
}
