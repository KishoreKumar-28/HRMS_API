using HRMS_Application.Interfaces.AssignShiftUser;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.AssignShiftUser;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace HRMS_Application.Services.AssignShiftUser
{
    public class AssignShiftService : IAssignShiftService
    {
        private readonly IAssignShiftRepo _repo;
        private readonly HRMSDbContext _context;

        public AssignShiftService(IAssignShiftRepo repository, HRMSDbContext context)
        {
            _repo = repository ?? throw new ArgumentNullException(nameof(repository));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task AddAssignShift(AssignShiftDto dto, int createdByUserId, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var fromDate = dto.FromDate.Date.ToUniversalTime();
            var toDate = dto.ToDate.Date.ToUniversalTime();

            if (fromDate > toDate)
                throw new ArgumentException("FromDate must be earlier than or equal to ToDate.");

            // Query directly from DbContext instead of repo
            var existingShifts = await _context.AssignShifts
                .Where(s => s.UserId == dto.UserId && s.IsActive)
                .ToListAsync(cancellationToken);

            var datesToAssign = Enumerable.Range(0, (toDate - fromDate).Days + 1)
                                          .Select(offset => fromDate.AddDays(offset));

            foreach (var shiftDate in datesToAssign)
            {
                if (existingShifts.Any(s => s.ShiftDate.Date == shiftDate.Date))
                    throw new InvalidOperationException($"Shift already assigned for user on {shiftDate:yyyy-MM-dd}.");

                var shift = new AssignShift
                {
                    UserId = dto.UserId,
                    ShiftId = dto.ShiftId,
                    IsActive = true,
                    CreatedBy = createdByUserId,
                    CreatedAt = DateTime.UtcNow,
                    ShiftDate = shiftDate
                };

                await _repo.AddAssignShift(shift, cancellationToken);

                var log = new AuditLog
                {
                    TableName = "AssignShift",
                    RecordId = shift.AssignShiftId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(shift),
                    AuditInfo = "New Shift Assigned",
                    EditBy = createdByUserId,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(log);
                await _context.SaveChangesAsync(cancellationToken);

                shift.ReasonId = log.AuditId;
                await _repo.UpdateAssignShift(shift, cancellationToken);
            }
        }

        public async Task BulkUploadAssignShiftsFromExcelFile(UploadExcelDto dto, int createdByUserId, CancellationToken cancellationToken = default)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            if (dto.File == null || dto.File.Length == 0)
                throw new ArgumentException("Excel file is required.");

            var excelDtos = new List<AssignShiftExcelDto>();

            using (var stream = new MemoryStream())
            {
                await dto.File.CopyToAsync(stream, cancellationToken);
                using var package = new ExcelPackage(stream);

                var worksheet = package.Workbook.Worksheets.Count >= 2
                    ? package.Workbook.Worksheets[1] 
                    : package.Workbook.Worksheets.FirstOrDefault();

                if (worksheet == null)
                    throw new InvalidOperationException("No worksheet found in the Excel file.");

                int rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++) 
                {
                    var userName = worksheet.Cells[row, 1].Text?.Trim();
                    var shiftName = worksheet.Cells[row, 2].Text?.Trim();
                    var fromDateText = worksheet.Cells[row, 3].Text?.Trim();
                    var toDateText = worksheet.Cells[row, 4].Text?.Trim();

                    if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(shiftName))
                        continue;

                    bool parsedFromDate = DateTime.TryParse(fromDateText, out DateTime fromDate);
                    bool parsedToDate = DateTime.TryParse(toDateText, out DateTime toDate);

                    if (!parsedFromDate || !parsedToDate)
                        continue;

                    excelDtos.Add(new AssignShiftExcelDto
                    {
                        UserName = userName,
                        ShiftName = shiftName,
                        FromDate = fromDate,
                        ToDate = toDate
                    });
                }
            }

            if (!excelDtos.Any())
                throw new InvalidOperationException("No valid data found in Excel.");

            var users = await _context.Users
                .Where(u => u.IsActive==true)
                .ToDictionaryAsync(u => u.UserName.Trim().ToLower(), u => u.UserId, cancellationToken);

            var shifts = await _context.Shifts
                .Where(s => s.IsActive)
                .ToDictionaryAsync(s => s.ShiftName.Trim().ToLower(), s => s.ShiftId, cancellationToken);

            var existingAssignments = await _context.AssignShifts
                .Where(s => s.IsActive)
                .ToListAsync(cancellationToken);

            var shiftsToAdd = new List<AssignShift>();
            var auditLogs = new List<AuditLog>();

            foreach (var dtoRow in excelDtos)
            {
                if (!users.TryGetValue(dtoRow.UserName.Trim().ToLower(), out int userId))
                    continue;

                if (!shifts.TryGetValue(dtoRow.ShiftName.Trim().ToLower(), out short shiftId))
                    continue;

                var fromDate = dtoRow.FromDate.Date.ToUniversalTime();
                var toDate = dtoRow.ToDate.Date.ToUniversalTime();

                if (fromDate > toDate)
                    continue;

                var dateRange = Enumerable.Range(0, (toDate - fromDate).Days + 1)
                                          .Select(offset => fromDate.AddDays(offset));

                foreach (var date in dateRange)
                {
                    var alreadyAssigned = existingAssignments.Any(s =>
                        s.UserId == userId &&
                        s.ShiftDate.Date == date.Date);

                    if (alreadyAssigned)
                        continue;

                    var shift = new AssignShift
                    {
                        UserId = userId,
                        ShiftId = shiftId,
                        IsActive = true,
                        CreatedBy = createdByUserId,
                        CreatedAt = DateTime.UtcNow,
                        ShiftDate = date
                    };

                    shiftsToAdd.Add(shift);
                }
            }

            if (shiftsToAdd.Count == 0)
                throw new InvalidOperationException("No new valid shifts to assign.");

            await _repo.AddMultipleAssignShifts(shiftsToAdd, cancellationToken);

            foreach (var shift in shiftsToAdd)
            {
                var auditDto = new
                {
                    shift.UserId,
                    shift.ShiftId,
                    shift.ShiftDate,
                    shift.IsActive,
                    shift.CreatedBy,
                    shift.CreatedAt
                };

                var log = new AuditLog
                {
                    TableName = "AssignShift",
                    RecordId = shift.AssignShiftId.ToString(),
                    OldValue = null,
                    NewValue = JsonSerializer.Serialize(auditDto),
                    AuditInfo = "Shift Assigned via Excel Upload",
                    EditBy = createdByUserId,
                    EditedAt = DateTime.UtcNow
                };

                auditLogs.Add(log);
            }

            _context.AuditLogs.AddRange(auditLogs);
            await _context.SaveChangesAsync(cancellationToken);

            for (int i = 0; i < shiftsToAdd.Count; i++)
            {
                shiftsToAdd[i].ReasonId = auditLogs[i].AuditId;
            }

            await _repo.UpdateMultipleAssignShifts(shiftsToAdd, cancellationToken);
        }


        public async Task UpdateAssignShift(UpdateAssignShiftDto dto, int userId, CancellationToken cancellationToken = default)
        {
            var shiftDateUtc = dto.ShiftDate.ToUniversalTime().Date;

            var shift = await _context.AssignShifts
                .FirstOrDefaultAsync(s => s.UserId == dto.UserId && s.ShiftDate.Date == shiftDateUtc && s.IsActive, cancellationToken);

            if (shift == null)
                throw new KeyNotFoundException("No active shift found on this date for the user.");

            var oldValue = JsonSerializer.Serialize(shift);

            shift.ShiftId = dto.ShiftId;
            shift.EditedBy = userId;
            shift.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(shift);

            var log = new AuditLog
            {
                TableName = "AssignShift",
                RecordId = shift.AssignShiftId.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = "Shift updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync(cancellationToken);

            shift.ReasonId = log.AuditId;
            await _repo.UpdateAssignShift(shift, cancellationToken);
        }

        public async Task<IEnumerable<AssignShiftDto>> GetAssignShifts(int? assignShiftId = null, CancellationToken cancellationToken = default)
        {
            // Query directly from context
            var query = _context.AssignShifts.AsQueryable();

            if (assignShiftId.HasValue)
                query = query.Where(x => x.AssignShiftId == assignShiftId.Value);

            var entities = await query.ToListAsync(cancellationToken);

            return entities.Select(a => new AssignShiftDto
            {
                AssignShiftId = a.AssignShiftId,
                UserId = a.UserId,
                ShiftId = a.ShiftId,
                FromDate = a.ShiftDate,
                ToDate = a.ShiftDate  // Since each AssignShift is for a single date, FromDate and ToDate are the same here
            }).ToList();
        }

        public async Task DeleteAssignShift(int assignShiftId, int userId, CancellationToken cancellationToken = default)
        {
            var entity = await _repo.GetAssignShiftById(assignShiftId, cancellationToken);
            if (entity == null)
                throw new KeyNotFoundException("Assigned shift not found.");

            var oldValue = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(entity);

            var log = new AuditLog
            {
                TableName = "AssignShift",
                RecordId = entity.AssignShiftId.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = "Assigned Shift Deleted (Soft Delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync(cancellationToken);

            entity.ReasonId = log.AuditId;
            await _repo.UpdateAssignShift(entity, cancellationToken);
        }
    }
}