using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.IIntervalsRepo;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Errors.Model;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repositories.Intervals
{
    /// <summary>
    /// Repository implementation for accessing Intervals-related data.
    /// </summary>
    public class IntervalsRepository : IIntervalsRepository
    {
        private readonly HRMSDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="IntervalsRepository"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public IntervalsRepository(HRMSDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public async Task<string> GetDecodedTokenAsync(Guid companyId, short branchId, CancellationToken ct)
        {
            // Retrieve the active token for the given company and branch
            var tokenEntity = await _context.IntervalsTokens
                .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.BranchId == branchId && t.IsActive, ct);

            if (tokenEntity == null)
                throw new NotFoundException("No active token found.");

            // Decode the base64 token to a plain string
            var decodedBytes = Convert.FromBase64String(tokenEntity.Base64Token);
            string plainAccessToken = Encoding.UTF8.GetString(decodedBytes);

            return plainAccessToken;
        }
    }
}
