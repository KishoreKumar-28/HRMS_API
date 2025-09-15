using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Holidays;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.HolidayRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.HolidaysRepository
{
    public class HolidayRepository : IHolidayRepository
    {
        private readonly HRMSDbContext _context;

        public HolidayRepository(HRMSDbContext context)
        {
            _context = context;
        }

        // HR use 
        public async Task AddHoliday(HolidaysDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            if (dto.BranchId == null)
            {
                var branches = await _context.Branches
                    .Where(b => b.CompanyId == dto.CompanyId && b.IsActive == true)
                    .ToListAsync(cancellationToken);

                foreach (var branch in branches)
                {
                    bool holidayExists = await _context.Holidays.AnyAsync(h =>
                        h.Date == dto.Date &&
                        h.CompanyId == dto.CompanyId &&
                        h.BranchId == branch.BranchId &&
                        h.IsActive == true,
                        cancellationToken);

                    if (holidayExists)
                        continue;

                    var holiday = new Holiday
                    {
                        Year = dto.Year,
                        HolidayType = dto.HolidayType,
                        HolidayName = dto.HolidayName,
                        Date = dto.Date,
                        CompanyId = dto.CompanyId,
                        BranchId = branch.BranchId,
                        IsActive = true,
                        CreatedBy = userId,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Holidays.Add(holiday);
                    await _context.SaveChangesAsync(cancellationToken);

                    var newValueJson = JsonSerializer.Serialize(holiday);

                    var reason = new AuditLog
                    {
                        TableName = TableConstants.Holiday,
                        RecordId = holiday.HolidayId.ToString(),
                        OldValue = null,
                        NewValue = newValueJson,
                        AuditInfo = "New Holiday Added",
                        EditBy = userId,
                        EditedAt = DateTime.UtcNow
                    };

                    _context.AuditLogs.Add(reason);
                    await _context.SaveChangesAsync(cancellationToken);

                    holiday.ReasonId = reason.AuditId;
                    _context.Holidays.Update(holiday);
                    await _context.SaveChangesAsync(cancellationToken);
                }
            }
            else 
            {
                bool holidayExists = await _context.Holidays.AnyAsync(h =>
                    h.Date == dto.Date &&
                    h.CompanyId == dto.CompanyId &&
                    h.BranchId == dto.BranchId &&
                    h.IsActive == true,
                    cancellationToken);

                if (holidayExists)
                {
                    throw new InvalidOperationException(
                        $"A holiday already exists on {dto.Date:dd-MMM-yyyy} for Company {dto.CompanyId}, Branch {dto.BranchId}.");
                }

                var holiday = new Holiday
                {
                    Year = dto.Year,
                    HolidayType = dto.HolidayType,
                    HolidayName = dto.HolidayName,
                    Date = dto.Date,
                    CompanyId = dto.CompanyId,
                    BranchId = dto.BranchId,
                    IsActive = true,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Holidays.Add(holiday);
                await _context.SaveChangesAsync(cancellationToken);

                var newValueJson = JsonSerializer.Serialize(holiday);

                var reason = new AuditLog
                {
                    TableName = TableConstants.Holiday,
                    RecordId = holiday.HolidayId.ToString(),
                    OldValue = null,
                    NewValue = newValueJson,
                    AuditInfo = "New Holiday Added",
                    EditBy = userId,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(reason);
                await _context.SaveChangesAsync(cancellationToken);

                holiday.ReasonId = reason.AuditId;
                _context.Holidays.Update(holiday);
                await _context.SaveChangesAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }


        // HR use
        public async Task UpdateHoliday(HolidaysDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            if (dto.BranchId == null)
            {
                var holidays = await _context.Holidays
                    .Where(h => h.CompanyId == dto.CompanyId && h.Date == dto.Date && h.IsActive == true)
                    .ToListAsync(cancellationToken);

                if (!holidays.Any())
                {
                    throw new KeyNotFoundException($"No holidays found for Company {dto.CompanyId} on {dto.Date:dd-MMM-yyyy}.");
                }

                foreach (var holiday in holidays)
                {
                    var oldValueJson = JsonSerializer.Serialize(holiday);

                    holiday.Year = dto.Year;
                    holiday.HolidayType = dto.HolidayType;
                    holiday.HolidayName = dto.HolidayName;
                    holiday.Date = dto.Date;
                    holiday.CompanyId = dto.CompanyId;
                    holiday.EditedBy = userId;
                    holiday.EditedAt = DateTime.UtcNow;

                    _context.Holidays.Update(holiday);
                    await _context.SaveChangesAsync(cancellationToken);

                    var newValueJson = JsonSerializer.Serialize(holiday);

                    var reason = new AuditLog
                    {
                        TableName = TableConstants.Holiday,
                        RecordId = holiday.HolidayId.ToString(),
                        OldValue = oldValueJson,
                        NewValue = newValueJson,
                        AuditInfo = "Holiday Updated for All Branches",
                        EditBy = userId,
                        EditedAt = DateTime.UtcNow
                    };

                    _context.AuditLogs.Add(reason);
                    await _context.SaveChangesAsync(cancellationToken);

                    holiday.ReasonId = reason.AuditId;
                    _context.Holidays.Update(holiday);
                    await _context.SaveChangesAsync(cancellationToken);
                }
            }
            else
            {
                var holiday = await _context.Holidays
                    .FirstOrDefaultAsync(h => h.HolidayId == dto.HolidayId && h.IsActive == true, cancellationToken);

                if (holiday == null)
                {
                    throw new KeyNotFoundException($"Holiday with ID {dto.HolidayId} not found.");
                }

                bool holidayExists = await _context.Holidays.AnyAsync(h =>
                    h.Date == dto.Date &&
                    h.CompanyId == dto.CompanyId &&
                    h.BranchId == dto.BranchId &&
                    h.HolidayId != dto.HolidayId &&
                    h.IsActive == true,
                    cancellationToken);

                if (holidayExists)
                {
                    throw new InvalidOperationException(
                        $"A holiday already exists on {dto.Date:dd-MMM-yyyy} for Company {dto.CompanyId}, Branch {dto.BranchId}.");
                }

                var oldValueJson = JsonSerializer.Serialize(holiday);

                holiday.Year = dto.Year;
                holiday.HolidayType = dto.HolidayType;
                holiday.HolidayName = dto.HolidayName;
                holiday.Date = dto.Date;
                holiday.CompanyId = dto.CompanyId;
                holiday.BranchId = dto.BranchId;
                holiday.EditedBy = userId;
                holiday.EditedAt = DateTime.UtcNow;

                _context.Holidays.Update(holiday);
                await _context.SaveChangesAsync(cancellationToken);

                var newValueJson = JsonSerializer.Serialize(holiday);

                var reason = new AuditLog
                {
                    TableName = TableConstants.Holiday,
                    RecordId = holiday.HolidayId.ToString(),
                    OldValue = oldValueJson,
                    NewValue = newValueJson,
                    AuditInfo = "Holiday Updated",
                    EditBy = userId,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(reason);
                await _context.SaveChangesAsync(cancellationToken);

                holiday.ReasonId = reason.AuditId;
                _context.Holidays.Update(holiday);
                await _context.SaveChangesAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }

        // list by all employees
        public async Task<IEnumerable<HolidaysGetDto>> GetHolidays(string? holidayTypeFilter = null, int? year = null, CancellationToken cancellationToken = default)
        {
            var query = from holiday in _context.Holidays
                        join createdBy in _context.Users on holiday.CreatedBy equals createdBy.UserId
                        join editedBy in _context.Users on holiday.EditedBy equals editedBy.UserId into editedByGroup
                        from editedBy in editedByGroup.DefaultIfEmpty()
                        where holiday.IsActive == true
                        select new HolidaysGetDto
                        {
                            HolidayId = holiday.HolidayId,
                            Year = holiday.Year,
                            HolidayType = holiday.HolidayType,
                            HolidayName = holiday.HolidayName,
                            Date = holiday.Date,
                            CompanyId = holiday.CompanyId,
                            BranchId = holiday.BranchId,
                            CreatedAt = holiday.CreatedAt,
                            EditedAt = holiday.EditedAt,
                            CreatedByName = createdBy.UserName,
                            EditedByName = editedBy != null ? editedBy.UserName : null
                        };

            if (!string.IsNullOrEmpty(holidayTypeFilter))
            {
                query = query.Where(h => h.HolidayType == holidayTypeFilter);
            }

            if (year.HasValue)
            {
                query = query.Where(h => h.Year == year.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }

        // HR use
        public async Task DeleteHolidays(int holidayId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            var holiday = await _context.Holidays
                .FirstOrDefaultAsync(h => h.HolidayId == holidayId && h.IsActive == true, cancellationToken);
            if (holiday == null)
            {
                throw new KeyNotFoundException($"Holiday with ID {holidayId} not found.");
            }
            var oldValueJson = JsonSerializer.Serialize(holiday);
            holiday.IsActive = false;
            holiday.EditedBy = userId;
            holiday.EditedAt = DateTime.UtcNow;
            _context.Holidays.Update(holiday);
            await _context.SaveChangesAsync(cancellationToken);
            var newValueJson = JsonSerializer.Serialize(holiday);
            var reason = new AuditLog
            {
                TableName = TableConstants.Holiday,
                RecordId = holiday.HolidayId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Holiday Deleted",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };
            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(cancellationToken);
            holiday.ReasonId = reason.AuditId;
            _context.Holidays.Update(holiday);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
    }
}
