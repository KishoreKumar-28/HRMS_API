using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.WFHManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HRMS_Infrastructure.Repository.WFHManagement
{
    public class WfhBalanceRepository : IWfhBalanceRepository
    {
        private readonly HRMSDbContext _context;

        public WfhBalanceRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<WfhBalanceDto> CreateWfhBalanceAsync(WfhBalanceDto wfhBalanceDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = new WfhBalance
                {
                    EmpId = wfhBalanceDto.EmpId,
                    Year = wfhBalanceDto.Year,
                    Month = wfhBalanceDto.Month,
                    WfhUsedInMonth = wfhBalanceDto.WfhUsedInMonth,
                    WfhUsedInYear = wfhBalanceDto.WfhUsedInYear,
                    Balance = wfhBalanceDto.Balance,
                    LastUpdatedAt = wfhBalanceDto.LastUpdatedAt,
                    AuditId = wfhBalanceDto.AuditId
                };
                _context.WfhBalances.Add(entity);
                await _context.SaveChangesAsync();

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(WfhBalance))?.GetTableName(),
                    RecordId = entity.WfhBalanceId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(wfhBalanceDto),
                    AuditInfo = "Created WFH Balance",
                    EditBy = wfhBalanceDto.EmpId,
                    EditedAt = DateTime.UtcNow
                };
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                entity.AuditId = auditLog.AuditId;
                _context.WfhBalances.Update(entity);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                wfhBalanceDto.WfhBalanceId = entity.WfhBalanceId;
                wfhBalanceDto.AuditId = entity.AuditId;
                return wfhBalanceDto;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteWfhBalanceAsync(long wfhBalanceId, int deletedBy)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = await _context.WfhBalances.FindAsync(wfhBalanceId);
                if (entity == null) return false;

                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve
                };

                var oldValue = JsonSerializer.Serialize(entity, options);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(WfhBalance))?.GetTableName(),
                    RecordId = wfhBalanceId.ToString(),
                    OldValue = oldValue,
                    NewValue = null,
                    AuditInfo = $"Deleted WFH Balance: {wfhBalanceId}",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                _context.WfhBalances.Remove(entity);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<WfhBalanceDto>> GetAllWfhBalancesAsync()
        {
            return await _context.WfhBalances
                .Select(b => new WfhBalanceDto
                {
                    WfhBalanceId = b.WfhBalanceId,
                    EmpId = b.EmpId,
                    Year = b.Year,
                    Month = b.Month,
                    WfhUsedInMonth = b.WfhUsedInMonth,
                    WfhUsedInYear = b.WfhUsedInYear,
                    Balance = b.Balance,
                    LastUpdatedAt = b.LastUpdatedAt,
                    AuditId = b.AuditId
                })
                .ToListAsync();
        }

        public async Task<WfhBalanceDto> GetWfhBalanceAsync(long? wfhBalanceId = null)
        {
            var query = _context.WfhBalances.AsQueryable();
            if (wfhBalanceId.HasValue)
                query = query.Where(b => b.WfhBalanceId == wfhBalanceId.Value);
            var entity = await query.FirstOrDefaultAsync();
            if (entity == null) return null;
            return new WfhBalanceDto
            {
                WfhBalanceId = entity.WfhBalanceId,
                EmpId = entity.EmpId,
                Year = entity.Year,
                Month = entity.Month,
                WfhUsedInMonth = entity.WfhUsedInMonth,
                WfhUsedInYear = entity.WfhUsedInYear,
                Balance = entity.Balance,
                LastUpdatedAt = entity.LastUpdatedAt,
                AuditId = entity.AuditId
            };
        }

        public async Task<WfhBalanceDto> UpdateWfhBalanceAsync(WfhBalanceDto wfhBalanceDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = await _context.WfhBalances.FindAsync(wfhBalanceDto.WfhBalanceId);
                if (entity == null) return null;

                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve
                };
                var oldValue = JsonSerializer.Serialize(entity, options);
                var newValue = JsonSerializer.Serialize(wfhBalanceDto, options);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(WfhBalance))?.GetTableName(),
                    RecordId = entity.WfhBalanceId.ToString(),
                    AuditInfo = "Updated WFH Balance",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = wfhBalanceDto.EmpId,
                    EditedAt = DateTime.UtcNow
                };

                entity.EmpId = wfhBalanceDto.EmpId;
                entity.Year = wfhBalanceDto.Year;
                entity.Month = wfhBalanceDto.Month;
                entity.WfhUsedInMonth = wfhBalanceDto.WfhUsedInMonth;
                entity.WfhUsedInYear = wfhBalanceDto.WfhUsedInYear;
                entity.Balance = wfhBalanceDto.Balance;
                entity.LastUpdatedAt = wfhBalanceDto.LastUpdatedAt;
                entity.AuditId = wfhBalanceDto.AuditId;

                _context.WfhBalances.Update(entity);
                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                entity.AuditId = auditLog.AuditId;
                _context.WfhBalances.Update(entity);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new WfhBalanceDto
                {
                    WfhBalanceId = entity.WfhBalanceId,
                    EmpId = entity.EmpId,
                    Year = entity.Year,
                    Month = entity.Month,
                    WfhUsedInMonth = entity.WfhUsedInMonth,
                    WfhUsedInYear = entity.WfhUsedInYear,
                    Balance = entity.Balance,
                    LastUpdatedAt = entity.LastUpdatedAt,
                    AuditId = entity.AuditId
                };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
