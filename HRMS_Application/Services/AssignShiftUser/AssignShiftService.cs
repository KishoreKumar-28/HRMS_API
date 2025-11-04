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
            if (dto.ShiftDates == null || !dto.ShiftDates.Any())
                throw new ArgumentException("ShiftDates list cannot be empty.");

            var result = new ShiftAssignmentResultDto();

            // Get shift name
            var shiftName = await _repo.GetShiftNameAsync(dto.ShiftId, cancellationToken) ?? "Shift";

            // Get all users at once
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

                // Loop through each shift date and check if the shift is already assigned
                foreach (var shiftDate in dto.ShiftDates)
                {
                    var alreadyAssigned = await _repo.IsShiftAlreadyAssignedAsync(userId, shiftDate, cancellationToken);
                    if (alreadyAssigned)
                    {
                        // If a shift is already assigned, mark the existing shift as inactive
                        var existingShifts = await _repo.GetAssignShiftsByDatesAsync(userId, new List<DateOnly> { shiftDate }, cancellationToken);
                        foreach (var existingShift in existingShifts)
                        {
                            existingShift.IsActive = false; // Mark existing shift as inactive
                            await _repo.UpdateAssignShiftAsync(existingShift, cancellationToken); // Update in database
                        }

                        result.SkippedCount++;
                        result.SkippedDetails.Add($"User {user.UserName} already had a shift on {shiftDate:yyyy-MM-dd}, deactivating old shift.");
                    }

                    // Add the current date to the list of assigned dates
                    assignedDates.Add(shiftDate);
                }

                // If there are new valid assigned dates (after deactivating the old ones), create new shift records
                if (assignedDates.Any())
                {
                    var newShift = new AssignShift
                    {
                        UserId = userId,
                        ShiftId = dto.ShiftId,
                        ShiftDate = assignedDates, // Multiple dates allowed
                        IsActive = true, // New shift will be active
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

                    result.AssignedCount += assignedDates.Count;

                    // Send email notification
                    var emailBody = EmailTemplates.BuildShiftAssignmentEmail(
                        userName: user.UserName,
                        shiftName: shiftName,
                        shiftDate: assignedDates
                    );

                    await _emailSender.SendEmailAsync(user.Email, "New Shift Assignments", emailBody, cancellationToken);

                    // Recalculate attendance
                    var attendanceService = _serviceProvider.GetRequiredService<IAttendancePunchService>();
                    var minDate = assignedDates.Min();
                    var maxDate = assignedDates.Max();
                    await attendanceService.RecalculateAttendanceAsync(userId, minDate, maxDate, cancellationToken);
                }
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
            return await _repo.GetAssignShiftsAsync(
                assignShiftId,
                searchTerm,
                employeeId,
                fromDate,
                toDate,
                pageNumber,
                pageSize,
                cancellationToken);
        }
        #endregion

        #region Update Assign Shift
        public async Task UpdateAssignShift(
            UpdateAssignShiftDto dto,
            int editedByUserId,
            CancellationToken cancellationToken = default)
        {
            // Validation
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (dto.ShiftDates == null || !dto.ShiftDates.Any())
                throw new ArgumentException("ShiftDates list cannot be empty.");

            var shiftsToUpdate = new List<AssignShift>();
            var auditLogs = new List<AuditLog>();

            foreach (var userId in dto.UserIds)
            {
                // Get existing shift assignments for this user
                var existingShift = await _repo.GetAssignShiftByUserIdAsync(userId, cancellationToken);

                if (existingShift != null)
                {
                    var oldValue = JsonSerializer.Serialize(existingShift);

                    // Update the shift
                    existingShift.ShiftId = dto.ShiftId;
                    existingShift.ShiftDate = dto.ShiftDates;
                    existingShift.EditedBy = editedByUserId;
                    existingShift.EditedAt = DateTime.UtcNow;

                    var newValue = JsonSerializer.Serialize(existingShift);

                    var audit = new AuditLog
                    {
                        TableName = "AssignShift",
                        RecordId = existingShift.AssignShiftId.ToString(),
                        OldValue = oldValue,
                        NewValue = newValue,
                        AuditInfo = "Shift updated",
                        EditBy = editedByUserId,
                        EditedAt = DateTime.UtcNow
                    };

                    auditLogs.Add(audit);
                    shiftsToUpdate.Add(existingShift);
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
            var allDates = shiftsToAdd.SelectMany(s => s.ShiftDate).Distinct().ToList();
            var minDate = allDates.Min();
            var maxDate = allDates.Max();

            var existingShifts = await _repo.GetExistingShiftsAsync(allUserIds, minDate, maxDate, cancellationToken);
            var existingDict = existingShifts.ToDictionary(e => (e.UserId, e.ShiftDate));

            // Filter out dates that already exist
            foreach (var shift in shiftsToAdd)
            {
                shift.ShiftDate = shift.ShiftDate
                    .Where(date => !existingDict.ContainsKey((shift.UserId, date)))
                    .ToList();
            }

            // Remove shifts with no valid dates
            var finalShifts = shiftsToAdd.Where(s => s.ShiftDate.Any()).ToList();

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
                var datesText = ws.Cells[r, 3].Text?.Trim(); // Comma-separated dates or date range

                if (string.IsNullOrWhiteSpace(empCode) || string.IsNullOrWhiteSpace(shiftName) || string.IsNullOrWhiteSpace(datesText))
                    continue;

                var shiftDates = ParseShiftDates(datesText);
                if (!shiftDates.Any())
                    continue;

                excelRows.Add(new AssignShiftExcelDto
                {
                    EmployeeCode = empCode,
                    ShiftName = shiftName,
                    ShiftDates = shiftDates
                });
            }

            return excelRows;
        }

        private List<DateOnly> ParseShiftDates(string datesText)
        {
            var dates = new List<DateOnly>();

            // Split by comma for multiple dates
            var parts = datesText.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var part in parts)
            {
                var trimmed = part.Trim();

                // Check if it's a date range (contains '-' or 'to')
                if (trimmed.Contains(" to ") || trimmed.Contains('-'))
                {
                    var rangeParts = trimmed.Split(new[] { " to ", "-" }, StringSplitOptions.RemoveEmptyEntries);
                    if (rangeParts.Length == 2 &&
                        DateOnly.TryParse(rangeParts[0].Trim(), out var startDate) &&
                        DateOnly.TryParse(rangeParts[1].Trim(), out var endDate))
                    {
                        for (var date = startDate; date <= endDate; date = date.AddDays(1))
                        {
                            dates.Add(date);
                        }
                    }
                }
                else if (DateOnly.TryParse(trimmed, out var singleDate))
                {
                    dates.Add(singleDate);
                }
            }

            return dates.Distinct().OrderBy(d => d).ToList();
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

                if (!row.ShiftDates.Any())
                {
                    conflicts.Add($"No valid dates for employee '{row.EmployeeCode}'.");
                    continue;
                }

                toAdd.Add(new AssignShift
                {
                    UserId = user.UserId,
                    ShiftId = shiftId,
                    ShiftDate = row.ShiftDates,
                    IsActive = true,
                    CreatedBy = createdByUserId,
                    CreatedAt = DateTime.UtcNow,
                    CompanyId = currentCompanyId,
                    BranchId = currentBranchId
                });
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