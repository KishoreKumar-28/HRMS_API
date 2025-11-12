using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.IIntervalsRepo;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace HRMS_Infrastructure.Repositories.Intervals
{
    public class IntervalsRepository : IIntervalsRepository
    {
        private readonly HRMSDbContext _context;

        public IntervalsRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<string> GetDecodedTokenAsync(Guid companyId, short branchId)
        {
            var tokenEntity = await _context.IntervalsTokens
                .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.BranchId == branchId && t.IsActive);

            if (tokenEntity == null)
                throw new Exception("No active token found.");

            var decodedBytes = Convert.FromBase64String(tokenEntity.Base64Token);
            string plainAccessToken = Encoding.UTF8.GetString(decodedBytes);

            return plainAccessToken;
        }
    }
}
