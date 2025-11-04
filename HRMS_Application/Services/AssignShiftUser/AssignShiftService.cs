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
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using OfficeOpenXml;
using System.Text.Json;

namespace HRMS_Application.Services.AssignShiftUser
{
    public class AssignShiftService : IAssignShiftService
    {
        private readonly IAssignShiftRepo _repo;
        private readonly IEmailSender _emailSender;
        private readonly CurrentUserAccessor _userAccessor;
        private readonly IServiceProvider _serviceProvider;

        public AssignShiftService(IAssignShiftRepo repository, IEmailSender emailSender, HRMSDbContext context, CurrentUserAccessor userAccessor, IServiceProvider serviceProvider)
        {
            _repo = repository ?? throw new ArgumentNullException(nameof(repository));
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
            // Validation
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.UserIds == null || !dto.UserIds.Any())
                throw new ArgumentException("UserIds list cannot be empty.");
            if (dto.ShiftId <= 0)
                throw new ArgumentException("Invalid ShiftId.");
            if (dto.FromDate > dto.ToDate)
                throw new ArgumentException("FromDate must be earlier than ToDate.");

            var result = new ShiftAssignmentResultDto();
            var dateRange = Enumerable.Range(0, dto.ToDate.DayNumber - dto.FromDate.DayNumber + 1)
                                      .Select(offset => dto.FromDate.AddDays(offset))
                                      .ToList();

            // Get shift name
            var shiftName = await _repo.GetShiftNameAsync(dto.ShiftId, cancellationToken) ?? "Shift";

            // Get all users at once
            var users = await _repo.GetActiveUsersByIdsAsync(dto.UserIds, cancellationToken);
            var userDict = users.ToDictionary(u => u.UserId);

            foreach (var userId in dto.UserIds)
            {
                if (!userDict.TryGetValue(userId, out var user))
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

                    await _repo.AddAssignShiftAsync(newShift, cancellationToken);

                    // Create audit log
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

                    var auditId = await _repo.AddAuditLogAsync(audit, cancellationToken);

                    // Update shift with audit reference
                    newShift.ReasonId = auditId;
                    await _repo.UpdateAssignShiftAsync(newShift, cancellationToken);

                    result.AssignedCount++;
                    assignedDates.Add(shiftDate);
                }

                // Send email notification
/*                if (assignedDates.Any())
                {
                    var emailBody = EmailTemplates.BuildShiftAssignmentEmail(
                        userName: user.UserName,
                        shiftName: shiftName,
                        shiftDate: assignedDates
                    );

                    await _emailSender.SendEmailAsync(user.Email, "New Shift Assignments", emailBody, cancellationToken);
                }*/
                var attendanceService = _serviceProvider.GetRequiredService<IAttendancePunchService>();
                await attendanceService.RecalculateAttendanceAsync(userId, dto.FromDate, dto.ToDate, cancellationToken);
            }
            return result;
        }
        #endregion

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
            var query = _repo.GetActiveAssignShiftsQuery();

            // Apply filters
            if (assignShiftId.HasValue)
                query = query.Where(x => x.AssignShiftId == assignShiftId.Value);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var loweredTerm = searchTerm.ToLower();
                query = query.Where(x =>
                    x.User.UserName.ToLower().Contains(loweredTerm) ||
                    x.User.EmployeeCode.ToLower().Contains(loweredTerm) ||
                    x.Shift.ShiftName.ToLower().Contains(loweredTerm));
            }

            if (employeeId.HasValue)
                query = query.Where(x => x.User.UserId == employeeId.Value);

            if (fromDate.HasValue)
                query = query.Where(x => x.ShiftDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(x => x.ShiftDate <= toDate.Value);

            // Count total records before pagination
            var totalCount = await query.CountAsync(cancellationToken);

            // Apply pagination
            var entities = await query
                .OrderBy(x => x.AssignShiftId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            // Map to DTO
            var data = entities.Select(a => new AssignShiftResponseDto
            {
                AssignShiftId = a.AssignShiftId,
                UserId = a.UserId,
                ShiftId = a.ShiftId,
                FromDate = a.ShiftDate,
                ToDate = a.ShiftDate,
                ShiftName = a.Shift?.ShiftName,
                EmployeeCode = a.User.EmployeeCode,
                EmployeeName = a.User.UserName,
                StartTime = a.Shift?.StartTime.ToString("F2"),
                EndTime = a.Shift?.EndTime.ToString("F2")
            }).ToList();

            return (data, totalCount);
        }

        #region Update Assign Shift
        public async Task UpdateAssignShift(
            UpdateAssignShiftDto dto,
            int editedByUserId,
            CancellationToken cancellationToken = default)
        {
            // Validation
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.FromDate > dto.ToDate)
                throw new ArgumentException("FromDate must be before or equal to ToDate.");

            var dateRange = Enumerable.Range(0, dto.ToDate.DayNumber - dto.FromDate.DayNumber + 1)
                                      .Select(offset => dto.FromDate.AddDays(offset))
                                      .ToList();

            // Get existing shifts
            var existingShifts = await _repo.GetExistingShiftsAsync(dto.UserIds, dto.FromDate, dto.ToDate, cancellationToken);
            var existingDict = existingShifts.ToDictionary(e => (e.UserId, e.ShiftDate));

            var shiftsToUpdate = new List<AssignShift>();
            var auditLogs = new List<AuditLog>();

            foreach (var userId in dto.UserIds)
            {
                foreach (var date in dateRange)
                {
                    if (existingDict.TryGetValue((userId, date), out _))
                    {
                        var shift = await _repo.GetAssignShiftByIdAsync(userId, cancellationToken);
                        if (shift != null)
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

                            auditLogs.Add(audit);
                            shiftsToUpdate.Add(shift);
                        }
                    }
                }
            }

            // Batch operations
            if (auditLogs.Any())
            {
                await _repo.AddMultipleAuditLogsAsync(auditLogs, cancellationToken);

                // Update ReasonId references
                for (int i = 0; i < shiftsToUpdate.Count; i++)
                {
                    shiftsToUpdate[i].ReasonId = auditLogs[i].AuditId;
                }

                await _repo.UpdateMultipleAssignShiftsAsync(shiftsToUpdate, cancellationToken);
            }
        }
        #endregion

        #region Delete Assign Shift
        public async Task DeleteAssignShift(
            int assignShiftId,
            int userId,
            CancellationToken cancellationToken = default)
        {
            var shift = await _repo.GetAssignShiftByIdAsync(assignShiftId, cancellationToken)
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

            var auditId = await _repo.AddAuditLogAsync(audit, cancellationToken);

            shift.ReasonId = auditId;
            await _repo.UpdateAssignShiftAsync(shift, cancellationToken);
        }
        #endregion

        #region Bulk Upload Assign Shifts
        public async Task BulkUploadAssignShiftsFromExcelFile(
            UploadExcelDto dto,
            int createdByUserId,
            CancellationToken cancellationToken = default)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            if (dto.File == null || dto.File.Length == 0)
                throw new ArgumentException("Excel file is required.");

            // Parse Excel file
            var excelRows = await ParseExcelFileAsync(dto.File, cancellationToken);

            if (!excelRows.Any())
                throw new InvalidOperationException("No valid data found in Excel.");

            var currentCompanyId = _userAccessor.CompanyId();
            var currentBranchId = (short)_userAccessor.BranchId();

            // Get all employee codes and shift names
            var employeeCodes = excelRows.Select(r => r.EmployeeCode).Distinct().ToList();
            var shiftNames = excelRows.Select(r => r.ShiftName).Distinct().ToList();

            // Fetch data from repository
            var users = await _repo.GetUsersByEmployeeCodesAsync(employeeCodes, cancellationToken);
            var shifts = await _repo.GetShiftsByNamesAsync(shiftNames, cancellationToken);

            // Validate and prepare shifts
            var (shiftsToAdd, conflicts) = ValidateAndPrepareShifts(
                excelRows,
                users,
                shifts,
                currentCompanyId,
                currentBranchId,
                createdByUserId);

            if (conflicts.Any())
                throw new InvalidOperationException($"Bulk upload failed:\n{string.Join("\n", conflicts)}");

            // Check for existing assignments
            var allUserIds = shiftsToAdd.Select(s => s.UserId).Distinct().ToList();
            var minDate = shiftsToAdd.Min(s => s.ShiftDate);
            var maxDate = shiftsToAdd.Max(s => s.ShiftDate);

            var existingShifts = await _repo.GetExistingShiftsAsync(allUserIds, minDate, maxDate, cancellationToken);
            var existingDict = existingShifts.ToDictionary(e => (e.UserId, e.ShiftDate));

            // Filter out existing assignments
            var finalShifts = shiftsToAdd
                .Where(s => !existingDict.ContainsKey((s.UserId, s.ShiftDate)))
                .ToList();

            if (!finalShifts.Any())
                throw new InvalidOperationException("All shifts in the file are already assigned.");

            // Bulk insert
            await _repo.AddMultipleAssignShiftsAsync(finalShifts, cancellationToken);

            // Create audit logs
            var auditLogs = finalShifts.Select(s => new AuditLog
            {
                TableName = "AssignShift",
                RecordId = s.AssignShiftId.ToString(),
                OldValue = null,
                NewValue = JsonSerializer.Serialize(s),
                AuditInfo = "Shift Assigned (Bulk Upload)",
                EditBy = createdByUserId,
                EditedAt = DateTime.UtcNow
            }).ToList();

            await _repo.AddMultipleAuditLogsAsync(auditLogs, cancellationToken);
        }

        private async Task<List<AssignShiftExcelDto>> ParseExcelFileAsync(
            IFormFile file,
            CancellationToken cancellationToken)
        {
            var excelRows = new List<AssignShiftExcelDto>();

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream, cancellationToken);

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

                if (string.IsNullOrWhiteSpace(empCode) || string.IsNullOrWhiteSpace(shiftName))
                    continue;
                if (!DateOnly.TryParse(fromText, out var from) || !DateOnly.TryParse(toText, out var to))
                    continue;

                excelRows.Add(new AssignShiftExcelDto
                {
                    EmployeeCode = empCode,
                    ShiftName = shiftName,
                    FromDate = from,
                    ToDate = to
                });
            }

            return excelRows;
        }

        private (List<AssignShift> Shifts, List<string> Conflicts) ValidateAndPrepareShifts(
            List<AssignShiftExcelDto> excelRows,
            Dictionary<string, UserCompanyBranchDto> users,
            Dictionary<string, short> shifts,
            Guid currentCompanyId,
            short currentBranchId,
            int createdByUserId)
        {
            var toAdd = new List<AssignShift>();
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

            return (toAdd, conflicts);
        }
        #endregion

        #region Get Reporting Users
        public async Task<List<ReportingUserDto>> GetReportingUsersAsync(
            int managerId,
            CancellationToken cancellationToken = default)
        {
            return await _repo.GetReportingUsersAsync(managerId, cancellationToken);
        }
        #endregion
    }
}