using HRMS_Application.Interfaces.AssignShiftUser;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.AssignShiftUser;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NLog;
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
        private readonly IAuditRepository _audit;


        public AssignShiftService(IAssignShiftRepo repository, IAuditRepository audit, IEmailSender emailSender, HRMSDbContext context, CurrentUserAccessor userAccessor, IServiceProvider serviceProvider)
        {
            _repo = repository ?? throw new ArgumentNullException(nameof(repository));
            _userAccessor = userAccessor ?? throw new ArgumentNullException(nameof(userAccessor));
            _emailSender = emailSender ?? throw new ArgumentNullException(nameof(emailSender));
            _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
            _audit = audit;

        }

        #region Add Assign Shift
        public async Task<ShiftAssignmentResultDto> AddAssignShift(
    AssignShiftDto dto,
    int createdByUserId,
    CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.UserIds == null || !dto.UserIds.Any())
                throw new ArgumentException("UserIds list cannot be empty.");
            if (dto.ShiftId <= 0)
                throw new ArgumentException("Invalid ShiftId.");
            if (dto.ShiftDates == null || !dto.ShiftDates.Any())
                throw new ArgumentException("ShiftDates cannot be empty.");

            var result = new ShiftAssignmentResultDto();

            var (shiftName, startTime, endTime) = await _repo.GetShiftDetailsAsync(dto.ShiftId, cancellationToken);
            shiftName = shiftName ?? "Shift";
            var shiftCode = await _repo.GetShiftCodeAsync(dto.ShiftId, cancellationToken) ?? "";

            var users = await _repo.GetActiveUsersByIdsAsync(dto.UserIds, cancellationToken);
            var userDict = users.ToDictionary(u => u.UserId);

            foreach (var userId in dto.UserIds)
            {
                if (!userDict.TryGetValue(userId, out var user))
                {
                    result.SkippedCount += dto.ShiftDates.Count;
                    result.SkippedDetails.Add($"User {userId} not found or inactive.");
                    continue;
                }

                var assignedDates = new List<DateOnly>();

                foreach (var shiftDate in dto.ShiftDates)
                {
                    var existingShift = await _repo.GetActiveShiftByUserAndDateAsync(userId, shiftDate, cancellationToken);

                    if (existingShift != null)
                    {
                        var oldValue = JsonSerializer.Serialize(new
                        {
                            existingShift.AssignShiftId,
                            existingShift.UserId,
                            existingShift.ShiftId,
                            existingShift.ShiftDate,
                            existingShift.IsActive
                        });

                        existingShift.IsActive = false;
                        existingShift.EditedBy = createdByUserId;
                        existingShift.EditedAt = DateTime.UtcNow;

                        await _repo.UpdateAssignShiftAsync(existingShift, cancellationToken);

                        var deactivateAudit = new AuditLog
                        {
                            TableName = "AssignShift",
                            RecordId = existingShift.AssignShiftId.ToString(),
                            OldValue = oldValue,
                            NewValue = JsonSerializer.Serialize(new { IsActive = existingShift.IsActive }),
                            AuditInfo = $"Previous shift deactivated for {shiftDate:yyyy-MM-dd}",
                            EditBy = createdByUserId,
                            EditedAt = DateTime.UtcNow
                        };

                        await _repo.AddAuditLogAsync(deactivateAudit, cancellationToken);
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

                    var newValueSlim = new
                    {
                        newShift.AssignShiftId,
                        newShift.UserId,
                        newShift.ShiftId,
                        newShift.ShiftDate,
                        newShift.IsActive
                    };

                    var audit = new AuditLog
                    {
                        TableName = "AssignShift",
                        RecordId = newShift.AssignShiftId.ToString(),
                        OldValue = null,
                        NewValue = JsonSerializer.Serialize(newValueSlim),
                        AuditInfo = $"Shift '{shiftName}' assigned on {shiftDate:yyyy-MM-dd}",
                        EditBy = createdByUserId,
                        EditedAt = DateTime.UtcNow
                    };

                    var auditId = await _repo.AddAuditLogAsync(audit, cancellationToken);
                    newShift.ReasonId = auditId;

                    await _repo.UpdateAssignShiftAsync(newShift, cancellationToken);

                    result.AssignedCount++;
                    assignedDates.Add(shiftDate);
                }

                if (assignedDates.Any())
                {
                    var today = DateOnly.FromDateTime(DateTime.UtcNow);
                    var yesterday = today.AddDays(-1);

                    var validRecalcDates = dto.ShiftDates
                        .Where(d => d <= yesterday)
                        .ToList();
                    if (validRecalcDates.Any() && shiftCode != AttendanceConstants.WeekOffCode)
                    {
                        var attendanceService = _serviceProvider.GetRequiredService<IAttendancePunchService>();
                        await attendanceService.RecalculateAttendanceForShiftAssignmentAsync(
                            userId, validRecalcDates, cancellationToken);
                    }

                    // Send email notification
                    /*var emailConfig = await _userAccessor.GetEmailConfigurationAsync(
                        _userAccessor.CompanyId(),
                        (short?)_userAccessor.BranchId(),
                        ModuleConstants.AssignShift,
                        ModuleConstants.ShiftManagement,
                        cancellationToken);

                    if (emailConfig == null)
                        throw new InvalidOperationException("Email configuration for Shift Assignment not found.");

                    var sortedAssignedDates = assignedDates.OrderBy(d => d).ToList();

                    var shiftDatesTableRows = string.Join("", sortedAssignedDates.Select(d =>
                        $"<tr><td>{d:dd-MMM-yyyy}</td><td>{shiftName}</td><td>{startTime:00.00} - {endTime:00.00}</td></tr>"));  // Added shift times

                    var htmlBody = emailConfig.Body
                        .Replace("{{UserName}}", user.UserName ?? string.Empty)
                        .Replace("{{UserEmail}}", user.Email ?? string.Empty)
                        .Replace("{{ShiftName}}", shiftName ?? string.Empty)
                        .Replace("{{CurrentYear}}", DateTime.UtcNow.Year.ToString())
                        .Replace("{{ShiftTable}}", $"<table><thead><tr><th>Date</th><th>Shift</th><th>Shift Time</th></tr></thead><tbody>{shiftDatesTableRows}</tbody></table>");

                    try
                    {
                        await _emailSender.SendEmail(
                            user.Email,
                            emailConfig.Subject ?? "New Shift Assignment",
                            htmlBody,
                            emailConfig.ToAddress,
                            emailConfig.CcAddress,
                            emailConfig.BccAddress,
                            emailConfig.FromAddress,
                            emailConfig.FromName,
                            cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error("Error sending shift assignment email", ex);
                    }

 */
                }
            }

            return result;
        }

        #endregion

        #region Get Assign Shifts
        public async Task<PagedResult<AssignShiftResponseDto>> GetAssignShiftsAsync(
        int? assignShiftId,
        string? searchTerm,
        List<int>? allowedEmployeeIds,
        DateOnly? fromDate,
        DateOnly? toDate,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
        {
            // Determine month date range defaulting to current month if not provided
            var start = fromDate ?? new DateOnly(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            var end = toDate ?? start.AddMonths(1).AddDays(-1);

            // Delegate to repository which will ensure LEFT JOIN semantics (employees with no shifts included)
            var paged = await _repo.GetAssignShiftsAsync(
                assignShiftId,
                searchTerm,
                allowedEmployeeIds,
                start,
                end,
                pageNumber,
                pageSize,
                cancellationToken);

            return paged;
        }

        #endregion

        #region Update Assign Shift
        public async Task UpdateAssignShift(
            UpdateAssignShiftDto dto,
            int editedByUserId,
            CancellationToken cancellationToken = default)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));


            var shiftDates = dto.ShiftDates?.Distinct().OrderBy(d => d).ToList()
                ?? throw new ArgumentException("ShiftDates cannot be null or empty.");

            var fromDate = shiftDates.First();
            var toDate = shiftDates.Last();

            var existingShifts = await _repo.GetExistingShiftsAsync(dto.UserIds, fromDate, toDate, cancellationToken);

            var existingDict = existingShifts.ToDictionary(e => (e.UserId, e.ShiftDate));


            var shiftsToUpdate = new List<AssignShift>();
            var auditLogs = new List<AuditLog>();

            foreach (var userId in dto.UserIds)
            {
                foreach (var date in dto.ShiftDates)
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

            var excelRows = await ParseExcelFileAsync(dto.File, cancellationToken);

            if (!excelRows.Any())
                throw new InvalidOperationException("No valid data found in Excel.");

            var currentCompanyId = _userAccessor.CompanyId();
            var currentBranchId = (short)_userAccessor.BranchId();

            var employeeCodes = excelRows.Select(r => r.EmployeeCode).Distinct().ToList();
            var shiftCodes = excelRows.Select(r => r.ShiftCode).Distinct().ToList();

            var users = await _repo.GetUsersByEmployeeCodesAsync(employeeCodes, cancellationToken);

            var shifts = await _repo.GetShiftsByCodesAsync(shiftCodes, currentCompanyId, cancellationToken);

            var usersById = users.Values
                .GroupBy(u => u.UserId)
                .ToDictionary(g => g.Key, g => g.First());

            var (shiftsToAdd, conflicts) = ValidateAndPrepareShifts(
                excelRows,
                users,
                shifts,
                currentCompanyId,
                currentBranchId,
                createdByUserId);

            if (conflicts.Any())
                throw new InvalidOperationException($"Bulk upload failed:\n{string.Join("\n", conflicts)}");

            if (!shiftsToAdd.Any())
                throw new InvalidOperationException("No valid shift assignments found in Excel.");

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var yesterday = today.AddDays(-1);

            var groupsByUserAndShift = shiftsToAdd
                .GroupBy(s => new { s.UserId, s.ShiftId });

            var attendanceService = _serviceProvider.GetRequiredService<IAttendancePunchService>();

            foreach (var group in groupsByUserAndShift)
            {
                var userId = group.Key.UserId;
                var shiftId = group.Key.ShiftId;

                if (!usersById.TryGetValue(userId, out var user))
                {
                    continue;
                }

                var shiftName = await _repo.GetShiftNameAsync(shiftId, cancellationToken) ?? "Shift";
                var shiftCode = await _repo.GetShiftCodeAsync(shiftId, cancellationToken) ?? string.Empty;

                var assignedDates = new List<DateOnly>();

                foreach (var shift in group.OrderBy(g => g.ShiftDate))
                {
                    var shiftDate = shift.ShiftDate;

                    var existingShift = await _repo.GetActiveShiftByUserAndDateAsync(
                        userId,
                        shiftDate,
                        cancellationToken);

                    if (existingShift != null)
                    {
                        var oldValueSlim = new
                        {
                            existingShift.AssignShiftId,
                            existingShift.UserId,
                            existingShift.ShiftId,
                            existingShift.ShiftDate,
                            existingShift.IsActive
                        };

                        existingShift.IsActive = false;
                        existingShift.EditedBy = createdByUserId;
                        existingShift.EditedAt = DateTime.UtcNow;

                        await _repo.UpdateAssignShiftAsync(existingShift, cancellationToken);

                        var deactivateAudit = new AuditLog
                        {
                            TableName = "AssignShift",
                            RecordId = existingShift.AssignShiftId.ToString(),
                            OldValue = JsonSerializer.Serialize(oldValueSlim),
                            NewValue = JsonSerializer.Serialize(new { IsActive = existingShift.IsActive }),
                            AuditInfo = $"Previous shift deactivated for {shiftDate:yyyy-MM-dd}",
                            EditBy = createdByUserId,
                            EditedAt = DateTime.UtcNow
                        };

                        await _repo.AddAuditLogAsync(deactivateAudit, cancellationToken);
                    }

                    var newShift = new AssignShift
                    {
                        UserId = userId,
                        ShiftId = shiftId,
                        ShiftDate = shiftDate,
                        IsActive = true,
                        CreatedBy = createdByUserId,
                        CreatedAt = DateTime.UtcNow,
                        CompanyId = currentCompanyId,
                        BranchId = currentBranchId
                    };

                    await _repo.AddAssignShiftAsync(newShift, cancellationToken);

                    var newValueSlim = new
                    {
                        newShift.AssignShiftId,
                        newShift.UserId,
                        newShift.ShiftId,
                        newShift.ShiftDate,
                        newShift.IsActive
                    };

                    var audit = new AuditLog
                    {
                        TableName = "AssignShift",
                        RecordId = newShift.AssignShiftId.ToString(),
                        OldValue = null,
                        NewValue = JsonSerializer.Serialize(newValueSlim),
                        AuditInfo = $"Shift '{shiftName}' assigned on {shiftDate:yyyy-MM-dd} (Bulk Upload)",
                        EditBy = createdByUserId,
                        EditedAt = DateTime.UtcNow
                    };

                    var auditId = await _repo.AddAuditLogAsync(audit, cancellationToken);
                    newShift.ReasonId = auditId;

                    await _repo.UpdateAssignShiftAsync(newShift, cancellationToken);

                    assignedDates.Add(shiftDate);
                }

                if (assignedDates.Any())
                {
                    /*var emailConfig = await _userAccessor.GetEmailConfigurationAsync(
                        currentCompanyId,
                        currentBranchId,
                        ModuleConstants.AssignShift,
                        ModuleConstants.ShiftManagement,
                        cancellationToken);

                    if (emailConfig == null)
                        throw new InvalidOperationException("Email configuration for Shift Assignment not found.");

                    var sortedAssignedDates = assignedDates.OrderBy(d => d).ToList();

                    var shiftDatesTableRows = string.Join("", sortedAssignedDates.Select(d =>
                        $"<tr><td>{d:dd-MMM-yyyy}</td><td>{shiftName}</td></tr>"));

                    var htmlBody = emailConfig.Body
                        .Replace("{{UserName}}", user.UserName ?? string.Empty)
                        .Replace("{{UserEmail}}", user.Email ?? string.Empty)
                        .Replace("{{ShiftName}}", shiftName ?? string.Empty)
                        .Replace("{{CurrentYear}}", DateTime.UtcNow.Year.ToString())
                        .Replace("{{ShiftTable}}",
                            $"<table><thead><tr><th>Date</th><th>Shift</th></tr></thead><tbody>{shiftDatesTableRows}</tbody></table>");

                    try
                    {
                        await _emailSender.SendEmail(
                            user.Email,
                            emailConfig.Subject ?? "New Shift Assignment",
                            htmlBody,
                            emailConfig.ToAddress,
                            emailConfig.CcAddress,
                            emailConfig.BccAddress,
                            emailConfig.FromAddress,
                            emailConfig.FromName,
                            cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error("Error sending shift assignment email (bulk upload)", ex);
                    }*/

                    var validRecalcDates = assignedDates
                        .Where(d => d <= yesterday)
                        .ToList();

                    if (validRecalcDates.Any() && shiftCode != AttendanceConstants.WeekOffCode)
                    {
                        await attendanceService.RecalculateAttendanceForShiftAssignmentAsync(
                            userId,
                            validRecalcDates,
                            cancellationToken);
                    }

                }
            }
        }



        private async Task<List<AssignShiftExcelDto>> ParseExcelFileAsync(
          IFormFile file,
          CancellationToken cancellationToken)
        {
            var excelRows = new List<AssignShiftExcelDto>();

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream, cancellationToken);
            stream.Position = 0;

            using var package = new ExcelPackage(stream);
            var worksheet = package.Workbook.Worksheets.FirstOrDefault()
                            ?? throw new InvalidOperationException("No worksheet found.");

            int totalRows = worksheet.Dimension.Rows;

            for (int r = 2; r <= totalRows; r++)
            {
                var empCode = worksheet.Cells[r, 1].Text?.Trim();
                var shiftCode = worksheet.Cells[r, 2].Text?.Trim();
                var fromText = worksheet.Cells[r, 3].Text?.Trim();
                var toText = worksheet.Cells[r, 4].Text?.Trim();

                if (string.IsNullOrWhiteSpace(empCode) || string.IsNullOrWhiteSpace(shiftCode))
                    continue;

                var shiftDates = new List<DateOnly>();

                if (!string.IsNullOrWhiteSpace(fromText) && fromText.Contains(","))
                {
                    var parts = fromText.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    foreach (var part in parts)
                    {
                        if (DateOnly.TryParse(part, out var date))
                            shiftDates.Add(date);
                    }
                }
                else if (DateOnly.TryParse(fromText, out var fromDate) &&
                         DateOnly.TryParse(toText, out var toDate))
                {
                    if (toDate >= fromDate)
                    {
                        shiftDates = Enumerable.Range(0, toDate.DayNumber - fromDate.DayNumber + 1)
                                               .Select(x => fromDate.AddDays(x))
                                               .ToList();
                    }
                }
                else if (DateOnly.TryParse(fromText, out var singleDate))
                {
                    shiftDates.Add(singleDate);
                }

                if (!shiftDates.Any())
                    continue;

                excelRows.Add(new AssignShiftExcelDto
                {
                    EmployeeCode = empCode,
                    ShiftCode = shiftCode,
                    ShiftDates = shiftDates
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
                if (string.IsNullOrWhiteSpace(row.EmployeeCode))
                {
                    conflicts.Add("Employee code cannot be empty.");
                    continue;
                }

                var normalizedEmpCode = row.EmployeeCode.Trim().ToLower();
                if (!users.TryGetValue(normalizedEmpCode, out var user))
                {
                    conflicts.Add($"Employee '{row.EmployeeCode}' not found or inactive.");
                    continue;
                }

                if (user.CompanyId != currentCompanyId || user.BranchId != currentBranchId)
                {
                    conflicts.Add($"Employee '{row.EmployeeCode}' does not belong to your company or branch.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(row.ShiftCode))
                {
                    conflicts.Add($"Shift code missing for employee '{row.EmployeeCode}'.");
                    continue;
                }

                var normalizedShiftCode = row.ShiftCode.Trim().ToLower();

                if (!shifts.TryGetValue(normalizedShiftCode, out var shiftId))
                {
                    conflicts.Add($"Shift code '{row.ShiftCode}' not found in master data.");
                    continue;
                }

                if (row.ShiftDates == null || !row.ShiftDates.Any())
                {
                    conflicts.Add($"No valid shift dates for employee '{row.EmployeeCode}'.");
                    continue;
                }

                foreach (var date in row.ShiftDates.Distinct().OrderBy(d => d))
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