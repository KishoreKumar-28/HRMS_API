using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Infrastructure.Interfaces.Masters;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Masters
{
    /// <inheritdoc />  
    public class MaritalStatusMasterRepository : IMaritalStatusMasterRepository
    {
        private readonly HRMSDbContext _context;

        public MaritalStatusMasterRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<MaritalStatusMasterDto> CreateMaritalStatusAsync(MaritalStatusMasterDto maritalStatusDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var maritalStatus = new MaritalStatusMaster
                {
                    MaritalStatusName = maritalStatusDto.MaritalStatusName,
                    IsActive = maritalStatusDto.IsActive,
                    CreatedBy = maritalStatusDto.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                };

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(MaritalStatusMaster))?.GetTableName(),
                    RecordId = maritalStatus.MaritalStatusId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(maritalStatusDto),
                    AuditInfo = $"Created Marital Status: {maritalStatusDto.MaritalStatusName}",
                    EditBy = maritalStatusDto.CreatedBy,
                    EditedAt = DateTime.UtcNow
                };

                _context.MaritalStatusMasters.Add(maritalStatus);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Now that MaritalStatusId is generated, update RecordId
                auditLog.RecordId = maritalStatus.MaritalStatusId.ToString();
                maritalStatus.AuditId = auditLog.AuditId;

                _context.MaritalStatusMasters.Update(maritalStatus);
                _context.AuditLogs.Update(auditLog);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var createdEntity = await GetMaritalStatusAsync(maritalStatus.MaritalStatusId);
                return createdEntity;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<bool> DeleteMaritalStatusAsync(int maritalStatusId, int deletedBy)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var maritalStatus = await _context.MaritalStatusMasters.FindAsync(maritalStatusId);
                if (maritalStatus == null)
                    return false;

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(MaritalStatusMaster))?.GetTableName(),
                    RecordId = maritalStatusId.ToString(),
                    OldValue = JsonSerializer.Serialize(maritalStatus),
                    NewValue = null,
                    AuditInfo = $"Deleted Marital Status: {maritalStatus.MaritalStatusName}",
                    EditBy = deletedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Soft delete
                maritalStatus.IsActive = false;
                maritalStatus.UpdatedAt = DateTime.UtcNow;
                maritalStatus.EditedBy = deletedBy;

                // Update Audit Log with new value
                auditLog.NewValue = JsonSerializer.Serialize(maritalStatus);

                _context.AuditLogs.Add(auditLog);
                _context.MaritalStatusMasters.Update(maritalStatus);

                await _context.SaveChangesAsync();

                // Update Audit Id with the generated AuditId
                maritalStatus.AuditId = auditLog.AuditId;
                _context.MaritalStatusMasters.Update(maritalStatus);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }

        public async Task<IEnumerable<MaritalStatusMasterDto>> GetAllMaritalStatusesAsync()
        {
            return await _context.MaritalStatusMasters
                        .Select(ms => new MaritalStatusMasterDto
                        {
                            MaritalStatusId = ms.MaritalStatusId,
                            MaritalStatusName = ms.MaritalStatusName,
                            IsActive = ms.IsActive,
                            CreatedBy = ms.CreatedBy,
                            EditedBy = ms.EditedBy,
                            CreatedAt = ms.CreatedAt,
                            UpdatedAt = ms.UpdatedAt,
                            AuditId = ms.AuditId
                        })
                        .ToListAsync();
        }

        public async Task<MaritalStatusMasterDto> GetMaritalStatusAsync(int? maritalStatusId = null)
        {
            return await _context.MaritalStatusMasters
                                   .Where(ms => !maritalStatusId.HasValue || ms.MaritalStatusId == maritalStatusId.Value)
                                   .Select(ms => new MaritalStatusMasterDto
                                   {
                                       MaritalStatusId = ms.MaritalStatusId,
                                       MaritalStatusName = ms.MaritalStatusName,
                                       IsActive = ms.IsActive,
                                       CreatedBy = ms.CreatedBy,
                                       EditedBy = ms.EditedBy,
                                       CreatedAt = ms.CreatedAt,
                                       UpdatedAt = ms.UpdatedAt,
                                       AuditId = ms.AuditId
                                   })
                                   .FirstOrDefaultAsync() ?? new();
        }

        public async Task<MaritalStatusMasterDto> UpdateMaritalStatusAsync(MaritalStatusMasterDto maritalStatusDto)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var maritalStatus = await _context.MaritalStatusMasters.FindAsync(maritalStatusDto.MaritalStatusId);
                if (maritalStatus == null)
                    return new();

                var options = new JsonSerializerOptions
                {
                    ReferenceHandler = ReferenceHandler.Preserve
                };
                var oldValue = JsonSerializer.Serialize(maritalStatus, options);
                var newValue = JsonSerializer.Serialize(maritalStatusDto, options);

                var auditLog = new AuditLog
                {
                    TableName = _context.Model.FindEntityType(typeof(MaritalStatusMaster))?.GetTableName(),
                    RecordId = maritalStatus.MaritalStatusId.ToString(),
                    AuditInfo = $"Updated Marital Status",
                    OldValue = oldValue,
                    NewValue = newValue,
                    EditBy = maritalStatusDto.EditedBy,
                    EditedAt = DateTime.UtcNow
                };

                // Apply updates
                maritalStatus.MaritalStatusName = maritalStatusDto.MaritalStatusName;
                maritalStatus.IsActive = maritalStatusDto.IsActive;
                maritalStatus.EditedBy = maritalStatusDto.EditedBy;
                maritalStatus.UpdatedAt = DateTime.UtcNow;

                _context.MaritalStatusMasters.Update(maritalStatus);
                _context.AuditLogs.Add(auditLog);

                await _context.SaveChangesAsync();

                // Update Audit Id with the generated AuditId
                maritalStatus.AuditId = auditLog.AuditId;
                _context.MaritalStatusMasters.Update(maritalStatus);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                var updatedEntity = await GetMaritalStatusAsync(maritalStatus.MaritalStatusId);
                return updatedEntity;
            }
            catch
            {
                await transaction.RollbackAsync();
                // TODO: log error
                throw;
            }
        }
    }
}
