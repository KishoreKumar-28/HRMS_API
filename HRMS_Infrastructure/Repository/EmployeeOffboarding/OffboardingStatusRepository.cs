using HRMS_Domain.Context;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
	/// <summary>
	/// Repository for updating employee offboarding workflow status.
	/// </summary>
	public sealed class OffboardingStatusRepository : IOffboardingStatusRepository
	{
		private readonly HRMSDbContext _context;

		public OffboardingStatusRepository(HRMSDbContext context)
		{
			_context = context ?? throw new ArgumentNullException(nameof(context));
		}

		/// <summary>
		/// Updates the <c>OffboardingStatus</c> of an active offboarding record.
		/// </summary>
		/// <param name="offboardId">The offboarding record identifier.</param>
		/// <param name="status">The new workflow status to set.</param>
		/// <param name="editedBy">The user identifier performing the update.</param>
		/// <param name="ct">Cancellation token.</param>
		/// <returns><c>true</c> if the record was found and updated; otherwise <c>false</c>.</returns>
		public async Task<bool> SetOffboardingStatusAsync(long offboardId, string status, int editedBy, CancellationToken ct = default)
		{
			if (string.IsNullOrWhiteSpace(status))
				throw new ArgumentException("Status is required.", nameof(status));

			if (offboardId <= 0)
				throw new ArgumentException("Invalid offboardId.", nameof(offboardId));
			if (editedBy <= 0)
				throw new ArgumentException("Invalid editedBy.", nameof(editedBy));

			AppLogger.Info($"[OFFBOARD][Status] Updating offboarding status. offboardId={offboardId}, status={status}, editedBy={editedBy}");


			await using var tx = await _context.Database.BeginTransactionAsync(ct);
			try
			{
				var offboard = await _context.EmployeeOffboards
					.FirstOrDefaultAsync(o => o.OffboardId == offboardId && o.IsActive, ct);

				if (offboard == null)
				{
					AppLogger.Warn($"[OFFBOARD][Status] Offboarding record not found. offboardId={offboardId}");
					return false;
				}

				offboard.OffboardingStatus = status;
				offboard.EditedBy = editedBy;
				offboard.UpdatedAt = DateTime.UtcNow;

				await _context.SaveChangesAsync(ct);
				await tx.CommitAsync(ct);

				AppLogger.Info($"[OFFBOARD][Status] Offboarding status updated successfully. offboardId={offboardId}, status={status}");
				return true;
			}
			catch (Exception ex)
			{
				await tx.RollbackAsync(ct);
				AppLogger.Error($"[OFFBOARD][Status] Failed to update offboarding status. offboardId={offboardId}, status={status}", ex);
				throw;
			}
		}
	}
}
