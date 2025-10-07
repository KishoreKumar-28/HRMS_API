using HRMS_Application.Interfaces.AssignShiftUser;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.AssignShiftUser;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.Text.Json;

namespace HRMS_Application.Services.AssignShiftUser
{
    public class AssignShiftService : IAssignShiftService
    {
        private readonly IAssignShiftRepo _repo;
        private readonly HRMSDbContext _context;
        private readonly CurrentUserAccessor _userAccessor;

        public AssignShiftService(IAssignShiftRepo repository, HRMSDbContext context, CurrentUserAccessor userAccessor)
        {
            _repo = repository ?? throw new ArgumentNullException(nameof(repository));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _userAccessor = userAccessor ?? throw new ArgumentNullException(nameof(userAccessor));
        }

        public async Task AddAssignShift(AssignShiftDto dto, int createdByUserId, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var fromDate = dto.FromDate.Date.ToUniversalTime();
            var toDate = dto.ToDate.Date.ToUniversalTime();

            if (fromDate > toDate)
                throw new ArgumentException("FromDate must be earlier than or equal to ToDate.");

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
                    ShiftDate = shiftDate,
                    IsActive = true,
                    CreatedBy = createdByUserId,
                    CreatedAt = DateTime.UtcNow,
                    CompanyId = _userAccessor.CompanyId(),
                    BranchId = (short)_userAccessor.BranchId()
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

        public async Task<IEnumerable<AssignShiftDto>> GetAssignShifts(int? assignShiftId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.AssignShifts
                .Include(x => x.Shift)
                .Where(x => x.IsActive &&
                            x.CompanyId == _userAccessor.CompanyId() &&
                            x.BranchId == _userAccessor.BranchId());

            if (assignShiftId.HasValue)
                query = query.Where(x => x.AssignShiftId == assignShiftId.Value);

            var entities = await query.ToListAsync(cancellationToken);

            return entities.Select(a => new AssignShiftDto
            {
                UserId = a.UserId,
                ShiftId = a.ShiftId,
                FromDate = a.ShiftDate,
                ToDate = a.ShiftDate,
                ShiftName = a.Shift?.ShiftName
            }).ToList();
        }

        public async Task UpdateAssignShift(UpdateAssignShiftDto dto, int userId, CancellationToken cancellationToken = default)
        {
            var shiftDateUtc = dto.ShiftDate.ToUniversalTime().Date;

            var shift = await _context.AssignShifts
                .FirstOrDefaultAsync(s => s.UserId == dto.UserId &&
                                          s.ShiftDate.Date == shiftDateUtc &&
                                          s.IsActive, cancellationToken);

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

                var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                if (worksheet == null)
                    throw new InvalidOperationException("No worksheet found in the Excel file.");

                int rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++)
                {
                    var employeeCode = worksheet.Cells[row, 1].Text?.Trim();
                    var shiftName = worksheet.Cells[row, 2].Text?.Trim();
                    var fromDateText = worksheet.Cells[row, 3].Text?.Trim();
                    var toDateText = worksheet.Cells[row, 4].Text?.Trim();

                    if (string.IsNullOrWhiteSpace(employeeCode) || string.IsNullOrWhiteSpace(shiftName))
                        continue;

                    if (!DateTime.TryParse(fromDateText, out DateTime fromDate) ||
                        !DateTime.TryParse(toDateText, out DateTime toDate))
                        continue;

                    excelDtos.Add(new AssignShiftExcelDto
                    {
                        EmployeeCode = employeeCode,
                        ShiftName = shiftName,
                        FromDate = fromDate,
                        ToDate = toDate
                    });
                }
            }

            if (!excelDtos.Any())
                throw new InvalidOperationException("No valid data found in Excel.");

            var users = await _context.Users
            .Where(u => u.IsActive == true && !string.IsNullOrWhiteSpace(u.EmployeeCode))
            .GroupBy(u => u.EmployeeCode.Trim().ToLower())
            .ToDictionaryAsync(g => g.Key, g => g.First().UserId, cancellationToken);


            var shifts = await _context.Shifts
                .Where(s => s.IsActive)
                .GroupBy(s => s.ShiftName.Trim().ToLower())
                .ToDictionaryAsync(g => g.Key, g => g.First().ShiftId, cancellationToken);

            var existingAssignments = await _context.AssignShifts
                .Where(s => s.IsActive)
                .ToListAsync(cancellationToken);

            var shiftsToAdd = new List<AssignShift>();
            var auditLogs = new List<AuditLog>();

            foreach (var dtoRow in excelDtos)
            {
                if (!users.TryGetValue(dtoRow.EmployeeCode.Trim().ToLower(), out int userId) ||
                    !shifts.TryGetValue(dtoRow.ShiftName.Trim().ToLower(), out short shiftId))
                    continue;

                var fromDate = dtoRow.FromDate.Date.ToUniversalTime();
                var toDate = dtoRow.ToDate.Date.ToUniversalTime();

                if (fromDate > toDate)
                    continue;

                var dateRange = Enumerable.Range(0, (toDate - fromDate).Days + 1)
                                          .Select(offset => fromDate.AddDays(offset));

                foreach (var shiftDate in dateRange)
                {
                    if (existingAssignments.Any(s => s.UserId == userId && s.ShiftDate.Date == shiftDate.Date))
                        continue;

                    var shift = new AssignShift
                    {
                        UserId = userId,
                        ShiftId = shiftId,
                        ShiftDate = shiftDate,
                        IsActive = true,
                        CreatedBy = createdByUserId,
                        CreatedAt = DateTime.UtcNow,
                        CompanyId = _userAccessor.CompanyId(),
                        BranchId = (short)_userAccessor.BranchId()
                    };

                    shiftsToAdd.Add(shift);
                }
            }

            if (shiftsToAdd.Any())
            {
                await _context.AssignShifts.AddRangeAsync(shiftsToAdd, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                foreach (var shift in shiftsToAdd)
                {
                    var log = new AuditLog
                    {
                        TableName = "AssignShift",
                        RecordId = shift.AssignShiftId.ToString(),
                        OldValue = null,
                        NewValue = JsonSerializer.Serialize(shift),
                        AuditInfo = "Shift Assigned (Bulk Upload)",
                        EditBy = createdByUserId,
                        EditedAt = DateTime.UtcNow
                    };
                    auditLogs.Add(log);
                }

                await _context.AuditLogs.AddRangeAsync(auditLogs, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

    }
}
