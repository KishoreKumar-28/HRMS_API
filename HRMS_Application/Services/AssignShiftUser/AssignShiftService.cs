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

            if (dto.UserId <= 0)
                throw new ArgumentException("UserId must be greater than 0.", nameof(dto.UserId));

            if (dto.ShiftId <= 0)
                throw new ArgumentException("ShiftId must be greater than 0.", nameof(dto.ShiftId));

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

        public async Task<IEnumerable<AssignShiftResponseDto>> GetAssignShifts(int? assignShiftId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.AssignShifts
                .Include(x => x.User)
                .Include(x => x.Shift)
                .Where(x => x.IsActive &&
                            x.CompanyId == _userAccessor.CompanyId() &&
                            x.BranchId == _userAccessor.BranchId());

            if (assignShiftId.HasValue)
                query = query.Where(x => x.AssignShiftId == assignShiftId.Value);

            var entities = await query.ToListAsync(cancellationToken);

            return entities.Select(a => new AssignShiftResponseDto
            {
                AssignShiftId = a.AssignShiftId,
                UserId = a.UserId,
                ShiftId = a.ShiftId,
                FromDate = a.ShiftDate,
                ToDate = a.ShiftDate,
                ShiftName = a.Shift?.ShiftName,
                EmployeeCode = a.User.EmployeeCode,
                EmployeeName = a.User.UserName
            }).ToList();
        }

        public async Task UpdateAssignShift(UpdateAssignShiftDto dto, int userId, CancellationToken cancellationToken = default)
        {
            var shiftDateUtc = dto.ShiftDate.ToUniversalTime().Date;

            var shift = await _context.AssignShifts
                .FirstOrDefaultAsync(s => s.AssignShiftId == dto.AssignShiftId && s.IsActive, cancellationToken);

            if (shift == null)
                throw new KeyNotFoundException("Assigned shift not found.");

            bool isDuplicate = await _context.AssignShifts
             .Where(s => s.IsActive && s.AssignShiftId != dto.AssignShiftId)
             .Where(s => s.UserId == dto.UserId)
             .Where(s => s.ShiftId == dto.ShiftId)
             .Where(s => s.ShiftDate.Date == shiftDateUtc.Date) 
             .AnyAsync(cancellationToken);


            if (isDuplicate)
                throw new InvalidOperationException($"Shift already assigned for user on {shiftDateUtc:yyyy-MM-dd}.");

            var oldValue = JsonSerializer.Serialize(shift);

            shift.UserId = dto.UserId;
            shift.ShiftId = dto.ShiftId;
            shift.ShiftDate = shiftDateUtc;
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
            var conflicts = new List<string>();

            foreach (var dtoRow in excelDtos)
            {
                if (!users.TryGetValue(dtoRow.EmployeeCode.Trim().ToLower(), out int userId))
                {
                    conflicts.Add($"EmployeeCode '{dtoRow.EmployeeCode}' not found.");
                    continue;
                }

                if (!shifts.TryGetValue(dtoRow.ShiftName.Trim().ToLower(), out short shiftId))
                {
                    conflicts.Add($"ShiftName '{dtoRow.ShiftName}' not found.");
                    continue;
                }

                var fromDate = dtoRow.FromDate.Date.ToUniversalTime();
                var toDate = dtoRow.ToDate.Date.ToUniversalTime();

                if (fromDate > toDate)
                {
                    conflicts.Add($"FromDate is after ToDate for EmployeeCode '{dtoRow.EmployeeCode}'.");
                    continue;
                }

                var dateRange = Enumerable.Range(0, (toDate - fromDate).Days + 1)
                                          .Select(offset => fromDate.AddDays(offset));

                foreach (var shiftDate in dateRange)
                {
                    if (existingAssignments.Any(s => s.UserId == userId && s.ShiftDate.Date == shiftDate.Date))
                    {
                        conflicts.Add($"Shift already assigned to EmployeeCode '{dtoRow.EmployeeCode}' on {shiftDate:yyyy-MM-dd}.");
                        continue;
                    }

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

            if (conflicts.Any())
            {
                // Combine all conflict messages into one exception message
                var errorMessage = string.Join(Environment.NewLine, conflicts);
                throw new InvalidOperationException($"Bulk upload failed due to the following conflicts:\n{errorMessage}");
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
                        NewValue = JsonSerializer.Serialize(new
                        {
                            shift.AssignShiftId,
                            shift.UserId,
                            shift.ShiftId,
                            shift.ShiftDate,
                            shift.IsActive,
                            shift.CreatedBy,
                            shift.CreatedAt,
                            shift.CompanyId,
                            shift.BranchId,
                            shift.EditedBy,
                            shift.EditedAt,
                            shift.ReasonId
                        }),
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
