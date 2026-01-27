using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.EmployeeOffboarding;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.EmployeeOffboarding
{
	/// <summary>
	/// Repository for employee offboard state history CRUD operations.
	/// </summary>
	public sealed class EmployeeOffboardStateHistoryRepository : IEmployeeOffboardStateHistoryRepository
	{
		private readonly HRMSDbContext _context;

		public EmployeeOffboardStateHistoryRepository(HRMSDbContext context)
		{
			_context = context ?? throw new ArgumentNullException(nameof(context));
		}

		/// <inheritdoc />
		public async Task<EmployeeOffboardStateHistoryDto> GetByIdAsync(long historyId)
		{
			var entity = await _context.EmployeeOffboardStateHistories
				.AsNoTracking()
				.FirstOrDefaultAsync(h => h.HistoryId == historyId);

			return entity == null ? new EmployeeOffboardStateHistoryDto() : MapToDto(entity);
		}

		/// <inheritdoc />
		public async Task<IEnumerable<EmployeeOffboardStateHistoryDto>> GetByOffboardIdAsync(long offboardId)
		{
			return await _context.EmployeeOffboardStateHistories
				.AsNoTracking()
				.Where(h => h.OffboardId == offboardId)
				.OrderByDescending(h => h.ChangedAt)
				.Select(h => MapToDto(h))
				.ToListAsync();
		}

		/// <inheritdoc />
		public async Task<IEnumerable<EmployeeOffboardStateHistoryDto>> GetAllAsync(long? offboardId = null)
		{
			var query = _context.EmployeeOffboardStateHistories.AsNoTracking();

			if (offboardId.HasValue)
				query = query.Where(h => h.OffboardId == offboardId.Value);

			return await query
				.OrderByDescending(h => h.ChangedAt)
				.Select(h => MapToDto(h))
				.ToListAsync();
		}

		/// <inheritdoc />
		public async Task<EmployeeOffboardStateHistoryDto> CreateAsync(EmployeeOffboardStateHistoryDto dto)
		{
			await using var transaction = await _context.Database.BeginTransactionAsync();
			try
			{
				var entity = new EmployeeOffboardStateHistory
				{
					OffboardId = dto.OffboardId,
					FromStatus = dto.FromStatus,
					ToStatus = dto.ToStatus,
					Remarks = dto.Remarks,
					ChangedBy = dto.ChangedBy,
					ChangedAt = dto.ChangedAt == default ? DateTime.UtcNow : dto.ChangedAt,
					Title = dto.Title,
					Description = dto.Description
				};

				_context.EmployeeOffboardStateHistories.Add(entity);
				await _context.SaveChangesAsync();
				await transaction.CommitAsync();

				AppLogger.Info($"[OFFBOARD][StateHistory] Created history record. HistoryId={entity.HistoryId}, OffboardId={entity.OffboardId}, FromStatus={entity.FromStatus}, ToStatus={entity.ToStatus}");

				return MapToDto(entity);
			}
			catch (Exception ex)
			{
				await transaction.RollbackAsync();
				AppLogger.Error($"[OFFBOARD][StateHistory] Failed to create history record. OffboardId={dto.OffboardId}", ex);
				throw;
			}
		}

		/// <inheritdoc />
		public async Task<EmployeeOffboardStateHistoryDto> UpdateAsync(EmployeeOffboardStateHistoryDto dto)
		{
			await using var transaction = await _context.Database.BeginTransactionAsync();
			try
			{
				var entity = await _context.EmployeeOffboardStateHistories
					.FirstOrDefaultAsync(h => h.HistoryId == dto.HistoryId);

				if (entity == null)
					return new EmployeeOffboardStateHistoryDto();

				entity.FromStatus = dto.FromStatus;
				entity.ToStatus = dto.ToStatus;
				entity.Remarks = dto.Remarks;
				entity.ChangedBy = dto.ChangedBy;
				entity.Title = dto.Title;
				entity.Description = dto.Description;

				_context.EmployeeOffboardStateHistories.Update(entity);
				await _context.SaveChangesAsync();
				await transaction.CommitAsync();

				AppLogger.Info($"[OFFBOARD][StateHistory] Updated history record. HistoryId={entity.HistoryId}, OffboardId={entity.OffboardId}");

				return MapToDto(entity);
			}
			catch (Exception ex)
			{
				await transaction.RollbackAsync();
				AppLogger.Error($"[OFFBOARD][StateHistory] Failed to update history record. HistoryId={dto.HistoryId}", ex);
				throw;
			}
		}

		/// <inheritdoc />
		public async Task<bool> DeleteAsync(long historyId)
		{
			await using var transaction = await _context.Database.BeginTransactionAsync();
			try
			{
				var entity = await _context.EmployeeOffboardStateHistories.FindAsync(historyId);
				if (entity == null)
					return false;

				_context.EmployeeOffboardStateHistories.Remove(entity);
				await _context.SaveChangesAsync();
				await transaction.CommitAsync();

				AppLogger.Info($"[OFFBOARD][StateHistory] Deleted history record. HistoryId={historyId}, OffboardId={entity.OffboardId}");

				return true;
			}
			catch (Exception ex)
			{
				await transaction.RollbackAsync();
				AppLogger.Error($"[OFFBOARD][StateHistory] Failed to delete history record. HistoryId={historyId}", ex);
				throw;
			}
		}

		private static EmployeeOffboardStateHistoryDto MapToDto(EmployeeOffboardStateHistory entity)
		{
			return new EmployeeOffboardStateHistoryDto
			{
				HistoryId = entity.HistoryId,
				OffboardId = entity.OffboardId,
				FromStatus = entity.FromStatus,
				ToStatus = entity.ToStatus,
				Remarks = entity.Remarks,
				ChangedBy = entity.ChangedBy,
				ChangedAt = entity.ChangedAt,
				Title = entity.Title,
				Description = entity.Description
			};
		}
	}
}
