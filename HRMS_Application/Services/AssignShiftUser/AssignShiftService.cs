using HRMS_Application.Interfaces.AssignShiftUser;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.AssignShiftUser;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OfficeOpenXml;
using System.Text.Json;

namespace HRMS_Application.Services.AssignShiftUser
{
    public class AssignShiftService : IAssignShiftService
    {
        private readonly IAssignShiftRepo _repo;
        private readonly HRMSDbContext _context;
        private readonly IEmailSender _emailSender;
        private readonly CurrentUserAccessor _userAccessor;
        private readonly IServiceProvider _serviceProvider;

        public AssignShiftService(IAssignShiftRepo repository, IEmailSender emailSender, HRMSDbContext context, CurrentUserAccessor userAccessor, IServiceProvider serviceProvider)
        {
            _repo = repository ?? throw new ArgumentNullException(nameof(repository));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _userAccessor = userAccessor ?? throw new ArgumentNullException(nameof(userAccessor));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

        }

        #region Add Assign Shift
        public async Task<ShiftAssignmentResultDto> AddAssignShift(
       AssignShiftDto dto,
       int createdByUserId,
       CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.UserIds == null || !dto.UserIds.Any()) throw new ArgumentException("UserIds list cannot be empty.");
            if (dto.ShiftId <= 0) throw new ArgumentException("Invalid ShiftId.");
            if (dto.FromDate > dto.ToDate) throw new ArgumentException("FromDate must be earlier than ToDate.");

            var result = new ShiftAssignmentResultDto();
            var dateRange = Enumerable.Range(0, dto.ToDate.DayNumber - dto.FromDate.DayNumber + 1)
                                      .Select(offset => dto.FromDate.AddDays(offset))
                                      .ToList();

            var shiftName = await _context.Shifts
                .Where(s => s.ShiftId == dto.ShiftId)
                .Select(s => s.ShiftName)
                .FirstOrDefaultAsync(cancellationToken) ?? "Shift";

            foreach (var userId in dto.UserIds)
            {
                var user = await _context.Users
                    .Where(u => u.UserId == userId && u.IsActive == true)
                    .Select(u => new { u.UserId, u.UserName, u.Email })
                    .FirstOrDefaultAsync(cancellationToken);

                if (user == null)
                {
                    result.SkippedCount += dateRange.Count;
                    result.SkippedDetails.Add($"User {userId} not found or inactive.");
                    continue;
                }

                var assignedDates = new List<DateOnly>();

                foreach (var shiftDate in dateRange)
                {
                    var alreadyAssigned = await _repo.IsShiftAlreadyAssignedAsync(userId, shiftDate, cancellationToken);
                    if (alreadyAssigned)
                    {
                        result.SkippedCount++;
                        result.SkippedDetails.Add($"User {user.UserName} already has shift on {shiftDate:yyyy-MM-dd}");
                        continue;
                    }

                    var newShift = new AssignShift
                    {
                        UserId = userId,
                        ShiftId = dto.ShiftId,
                        ShiftDate = shiftDate,
                        IsActive = true,
                        CreatedBy = createdByUserId,
                        CreatedAt = DateTime.UtcNow,
                        CompanyId = _userAccessor.CompanyId(),
                        BranchId = (short)_userAccessor.BranchId()
                    };

                    await _repo.AddAssignShift(newShift, cancellationToken);

                    var audit = new AuditLog
                    {
                        TableName = "AssignShift",
                        RecordId = newShift.AssignShiftId.ToString(),
                        OldValue = null,
                        NewValue = JsonSerializer.Serialize(newShift),
                        AuditInfo = "Shift Assigned",
                        EditBy = createdByUserId,
                        EditedAt = DateTime.UtcNow
                    };
                    _context.AuditLogs.Add(audit);
                    await _context.SaveChangesAsync(cancellationToken);

                    newShift.ReasonId = audit.AuditId;
                    await _repo.UpdateAssignShift(newShift, cancellationToken);

                    result.AssignedCount++;
                    assignedDates.Add(shiftDate);
                }

                if (assignedDates.Any())
                {
                    var emailBody = EmailTemplates.BuildShiftAssignmentEmail(
                        userName: user.UserName,
                        shiftName: shiftName,
                        shiftDate: assignedDates
                    );

                    await _emailSender.SendEmailAsync(user.Email, "New Shift Assignments", emailBody, cancellationToken);
                }
                var attendanceService = _serviceProvider.GetRequiredService<IAttendancePunchService>();
                await attendanceService.RecalculateAttendanceAsync(userId, dto.FromDate, dto.ToDate, cancellationToken);
            }
            return result;
        }



        #endregion

        #region Get Assign Shifts
        public async Task<(IEnumerable<AssignShiftResponseDto> Data, int TotalCount)> GetAssignShifts(
            int? assignShiftId = null,
            string? searchTerm = null,
            int? employeeId = null,
            DateOnly? fromDate = null,
            DateOnly? toDate = null,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var query = _context.AssignShifts
                .Include(x => x.User)
                .Include(x => x.Shift)
                .Where(x => x.IsActive &&
                            x.CompanyId == _userAccessor.CompanyId() &&
                            x.BranchId == _userAccessor.BranchId());

            if (assignShiftId.HasValue) query = query.Where(x => x.AssignShiftId == assignShiftId.Value);
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.ToLower();
                query = query.Where(x =>
                    x.User.UserName.ToLower().Contains(term) ||
                    x.User.EmployeeCode.ToLower().Contains(term) ||
                    x.Shift.ShiftName.ToLower().Contains(term));
            }
            if (employeeId.HasValue) query = query.Where(x => x.User.UserId == employeeId.Value);
            if (fromDate.HasValue)
                query = query.Where(x => x.ShiftDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(x => x.ShiftDate <= toDate.Value);


            var totalCount = await query.CountAsync(cancellationToken);

            var shifts = await query
                .OrderBy(x => x.AssignShiftId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var data = shifts.Select(a => new AssignShiftResponseDto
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

            return (data, totalCount);
        }
        #endregion

        #region Update Assign Shift
        public async Task UpdateAssignShift(UpdateAssignShiftDto dto, int editedByUserId, CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.FromDate > dto.ToDate) throw new ArgumentException("FromDate must be before or equal to ToDate.");

            var dateRange = Enumerable.Range(0, dto.ToDate.DayNumber - dto.FromDate.DayNumber + 1)
                                      .Select(offset => dto.FromDate.AddDays(offset))
                                      .ToList();

            var existingShifts = await _context.AssignShifts
                .Where(s => dto.UserIds.Contains(s.UserId) && s.IsActive &&
                            s.ShiftDate >= dto.FromDate && s.ShiftDate <= dto.ToDate)
                .ToListAsync(cancellationToken);

            foreach (var shift in existingShifts)
            {
                var oldValue = JsonSerializer.Serialize(shift);

                shift.ShiftId = dto.ShiftId;
                shift.EditedBy = editedByUserId;
                shift.EditedAt = DateTime.UtcNow;

                var newValue = JsonSerializer.Serialize(shift);

                var audit = new AuditLog
                {
                    TableName = "AssignShift",
                    RecordId = shift.AssignShiftId.ToString(),
                    OldValue = oldValue,
                    NewValue = newValue,
                    AuditInfo = "Shift updated",
                    EditBy = editedByUserId,
                    EditedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(audit);
                await _context.SaveChangesAsync(cancellationToken);

                shift.ReasonId = audit.AuditId;
                await _repo.UpdateAssignShift(shift, cancellationToken);
                var attendanceService = _serviceProvider.GetRequiredService<IAttendancePunchService>();
                await attendanceService.RecalculateAttendanceAsync(shift.UserId, dto.FromDate, dto.ToDate, cancellationToken);

            }
        }
        #endregion

        #region Delete Assign Shift
        public async Task DeleteAssignShift(int assignShiftId, int userId, CancellationToken cancellationToken = default)
        {
            var shift = await _repo.GetAssignShiftById(assignShiftId, cancellationToken)
                        ?? throw new KeyNotFoundException("Assigned shift not found.");

            var oldValue = JsonSerializer.Serialize(shift);

            shift.IsActive = false;
            shift.EditedBy = userId;
            shift.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(shift);

            var audit = new AuditLog
            {
                TableName = "AssignShift",
                RecordId = shift.AssignShiftId.ToString(),
                OldValue = oldValue,
                NewValue = newValue,
                AuditInfo = "Assigned Shift Deleted (Soft Delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(audit);
            await _context.SaveChangesAsync(cancellationToken);

            shift.ReasonId = audit.AuditId;
            await _repo.UpdateAssignShift(shift, cancellationToken);
        }
        #endregion

        #region Bulk Upload Assign Shifts
        public async Task BulkUploadAssignShiftsFromExcelFile(UploadExcelDto dto, int createdByUserId, CancellationToken cancellationToken = default)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            if (dto.File == null || dto.File.Length == 0)
                throw new ArgumentException("Excel file is required.");

            var excelRows = new List<AssignShiftExcelDto>();

            using (var stream = new MemoryStream())
            {
                await dto.File.CopyToAsync(stream, cancellationToken);
                using var package = new ExcelPackage(stream);
                var ws = package.Workbook.Worksheets.FirstOrDefault()
                         ?? throw new InvalidOperationException("No worksheet found in Excel file.");

                int rows = ws.Dimension.Rows;
                for (int r = 2; r <= rows; r++)
                {
                    var empCode = ws.Cells[r, 1].Text?.Trim();
                    var shiftName = ws.Cells[r, 2].Text?.Trim();
                    var fromText = ws.Cells[r, 3].Text?.Trim();
                    var toText = ws.Cells[r, 4].Text?.Trim();

                    if (string.IsNullOrWhiteSpace(empCode) || string.IsNullOrWhiteSpace(shiftName)) continue;
                    if (!DateOnly.TryParse(fromText, out var from) || !DateOnly.TryParse(toText, out var to)) continue;

                    excelRows.Add(new AssignShiftExcelDto
                    {
                        EmployeeCode = empCode,
                        ShiftName = shiftName,
                        FromDate = from,
                        ToDate = to
                    });
                }
            }

            if (!excelRows.Any()) throw new InvalidOperationException("No valid data found in Excel.");

            var currentCompanyId = _userAccessor.CompanyId();
            var currentBranchId = (short)_userAccessor.BranchId();

            var users = await _context.Users
                .Where(u => u.IsActive == true && !string.IsNullOrWhiteSpace(u.EmployeeCode))
                .ToDictionaryAsync(u => u.EmployeeCode.Trim().ToLower(), u => new { u.UserId, u.CompanyId, u.BranchId }, cancellationToken);

            var shifts = await _context.Shifts
                .Where(s => s.IsActive)
                .ToDictionaryAsync(s => s.ShiftName.Trim().ToLower(), s => s.ShiftId, cancellationToken);

            var existing = await _context.AssignShifts
                .Where(s => s.IsActive)
                .Select(s => new { s.UserId, s.ShiftDate })
                .ToListAsync(cancellationToken);

            var toAdd = new List<AssignShift>();
            var logs = new List<AuditLog>();
            var conflicts = new List<string>();

            foreach (var row in excelRows)
            {
                if (!users.TryGetValue(row.EmployeeCode.Trim().ToLower(), out var user))
                {
                    conflicts.Add($"Employee '{row.EmployeeCode}' not found.");
                    continue;
                }

                if (user.CompanyId != currentCompanyId || user.BranchId != currentBranchId)
                {
                    conflicts.Add($"Employee '{row.EmployeeCode}' does not belong to your company or branch.");
                    continue;
                }

                if (!shifts.TryGetValue(row.ShiftName.Trim().ToLower(), out var shiftId))
                {
                    conflicts.Add($"Shift '{row.ShiftName}' not found.");
                    continue;
                }

                if (row.FromDate > row.ToDate)
                {
                    conflicts.Add($"Invalid date range for employee '{row.EmployeeCode}'.");
                    continue;
                }

                foreach (var date in Enumerable.Range(0, row.ToDate.DayNumber - row.FromDate.DayNumber + 1)
                                               .Select(i => row.FromDate.AddDays(i)))
                {
                    if (existing.Any(e => e.UserId == user.UserId && e.ShiftDate == date))
                    {
                        conflicts.Add($"Shift already exists for '{row.EmployeeCode}' on {date:yyyy-MM-dd}.");
                        continue;
                    }

                    toAdd.Add(new AssignShift
                    {
                        UserId = user.UserId,
                        ShiftId = shiftId,
                        ShiftDate = date,
                        IsActive = true,
                        CreatedBy = createdByUserId,
                        CreatedAt = DateTime.UtcNow,
                        CompanyId = currentCompanyId,
                        BranchId = currentBranchId
                    });
                }
            }

            if (conflicts.Any())
                throw new InvalidOperationException($"Bulk upload failed:\n{string.Join("\n", conflicts)}");

            await _context.AssignShifts.AddRangeAsync(toAdd, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            logs.AddRange(toAdd.Select(s => new AuditLog
            {
                TableName = "AssignShift",
                RecordId = s.AssignShiftId.ToString(),
                OldValue = null,
                NewValue = JsonSerializer.Serialize(s),
                AuditInfo = "Shift Assigned (Bulk Upload)",
                EditBy = createdByUserId,
                EditedAt = DateTime.UtcNow
            }));

            await _context.AuditLogs.AddRangeAsync(logs, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }



        #endregion
    }
}
