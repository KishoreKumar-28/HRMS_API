using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.WFH;
using HRMS_Infrastructure.Interfaces;

namespace HRMS_Infrastructure.Repository
{
    public class WFHTransactionRepository : IWFHTransactionRepository
    {
        private readonly HRMSDbContext _context;

        public WFHTransactionRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<WfhTransactionDto> CreateLeaveTransactionAsync(WfhTransactionDto wfhTransactionDto)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteLeaveTransactionAsync(long wfhTransactionId, int deletedBy)
        {
            throw new NotImplementedException();
        }

        public async Task<WfhTransactionDto> GetLeaveTransactionByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<IQueryable<WfhTransactionDto>> QueryWfhTransactions()
        {
            throw new NotImplementedException();
        }

        public async Task<WfhTransactionDto> UpdateLeaveTransactionAsync(WfhTransactionDto wfhTransactionDto)
        {
            throw new NotImplementedException();
        }
    }
}
