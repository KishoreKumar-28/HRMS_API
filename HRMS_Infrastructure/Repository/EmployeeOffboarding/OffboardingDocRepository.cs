using HRMS_Domain.Context;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
	public sealed class OffboardingDocRepository : IOffboardingDocRepository
	{
		private readonly HRMSDbContext _context;

		public OffboardingDocRepository(HRMSDbContext context)
		{
			_context = context ?? throw new ArgumentNullException(nameof(context));
		}

		public Task<HRMS_Domain.Models.Entity.EmployeeOffboard?> GetActiveWithEmployeeAsync(long offboardId, CancellationToken ct = default)
		{
			return _context.EmployeeOffboards
				.AsTracking()
				.Include(o => o.Emp)
				.FirstOrDefaultAsync(o => o.OffboardId == offboardId && o.IsActive, ct);
		}

		public async Task UpdateRelievingLetterAsync(long offboardId, string letterUrl, int userId, DateTime utcNow, CancellationToken ct = default)
		{
			var offboard = await _context.EmployeeOffboards
				.AsTracking()
				.FirstOrDefaultAsync(o => o.OffboardId == offboardId && o.IsActive, ct);

			if (offboard == null)
				throw new KeyNotFoundException("Offboarding record not found.");

			offboard.RelievingLetterUrl = letterUrl;
			offboard.RelievingLetterSentAt = utcNow;
			offboard.RelievingLetterSentBy = userId;
			offboard.EditedBy = userId;
			offboard.UpdatedAt = utcNow;

			await _context.SaveChangesAsync(ct);
		}
	}
}
