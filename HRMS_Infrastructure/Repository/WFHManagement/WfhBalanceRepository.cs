using HRMS_Domain.Context;
using HRMS_Infrastructure.Interfaces.WFHManagement;

namespace HRMS_Infrastructure.Repository.WFHManagement
{
    public class WfhBalanceRepository : IWfhBalanceRepository
    {
        private readonly HRMSDbContext _context;

        public WfhBalanceRepository(HRMSDbContext context)
        {
            _context = context;
        }
    }
}
