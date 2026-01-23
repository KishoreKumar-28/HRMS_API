using HRMS_Domain.Context;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
	public sealed class OffboardingStatusRepository : IOffboardingStatusRepository
	{
		private readonly HRMSDbContext _context;

		public OffboardingStatusRepository(HRMSDbContext context)
		{
			_context = context ?? throw new ArgumentNullException(nameof(context));
		}

		public async Task<bool> SetOffboardingStatusAsync(long offboardId, string status, int editedBy, CancellationToken ct = default)
		{
			if (string.IsNullOrWhiteSpace(status))
				throw new ArgumentException("Status is required.", nameof(status));

			var offboard = await _context.EmployeeOffboards
				.FirstOrDefaultAsync(o => o.OffboardId == offboardId && o.IsActive, ct);

			if (offboard == null)
				return false;

			offboard.OffboardingStatus = status;
			offboard.EditedBy = editedBy;
			offboard.UpdatedAt = DateTime.UtcNow;

			await _context.SaveChangesAsync(ct);
			return true;
		}
	}
}
