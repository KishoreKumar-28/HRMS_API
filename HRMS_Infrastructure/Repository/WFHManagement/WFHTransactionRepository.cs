using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Infrastructure.Interfaces.WFHManagement;

namespace HRMS_Infrastructure.Repository.WFHManagement
{
    public class WFHTransactionRepository : IWFHTransactionRepository
    {
        private readonly HRMSDbContext _context;

        public WFHTransactionRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<WfhTransactionDto> CreateWfhTransactionAsync(WfhTransactionDto wfhTransactionDto)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteWfhTransactionAsync(long wfhTransactionId, int deletedBy)
        {
            throw new NotImplementedException();
        }

        public async Task<WfhTransactionDto> GetWfhTransactionByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public async Task<IQueryable<WfhTransactionDto>> QueryWfhTransactions()
        {
            throw new NotImplementedException();
        }

        public async Task<WfhTransactionDto> UpdateWfhTransactionAsync(WfhTransactionDto wfhTransactionDto)
        {
            throw new NotImplementedException();
        }
    }
}
