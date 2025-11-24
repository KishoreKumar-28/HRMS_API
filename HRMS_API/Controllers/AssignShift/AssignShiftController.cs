using HRMS_Application.Interfaces.AssignShiftUser;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers.AssignShiftController
{
    /// <summary>
    /// Controller for managing shift assignments.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AssignShiftController : ControllerBase
    {
        private readonly IAssignShiftService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssignShiftController"/> class.
        /// </summary>
        public AssignShiftController(
            IAssignShiftService service,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> permissionSettings)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _permissions = permissionSettings?.Value ?? throw new ArgumentNullException(nameof(permissionSettings));
        }

        /// <summary>
        /// Assign shifts to one or more users.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Add(
            [FromBody] AssignShiftDto dto,
            CancellationToken cancellationToken = default)
        {
            if (dto == null)
                return BadRequest("Request body is empty.");

            var currentUserId = _user.UserIdInt();
            if (currentUserId <= 0)
                return Unauthorized("Invalid user.");


            // Check permissions
            var isHR = await _user.HasPermissionAsync(
                currentUserId,
                _permissions.UserManagement.ManageHr,
                cancellationToken);

            if (!isHR)
            {
                // Validate manager can only assign to reportees
                var reportees = await _user.GetReportingTeamUserIdsAsync(currentUserId, cancellationToken);

                if (dto.UserIds == null || !dto.UserIds.Any())
                    return BadRequest("UserIds list cannot be empty.");

                var unauthorizedUsers = dto.UserIds.Except(reportees).ToList();
                if (unauthorizedUsers.Any())
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new
                    {
                        message = "You can only assign shifts to your direct reportees."
                    });
                }

                if (!await ValidateUsersBelongToSameCompanyBranch(dto.UserIds, cancellationToken))
                {
                    return BadRequest("One or more selected users do not belong to your company or branch.");
                }
            }

            var result = await _service.AddAssignShift(dto, currentUserId, cancellationToken);

            if (result.SkippedCount > 0)
            {
                return StatusCode(StatusCodes.Status409Conflict, new
                {
                    message = $"{result.AssignedCount} shifts assigned, {result.SkippedCount} skipped because already assigned",
                    assignedCount = result.AssignedCount,
                    skippedCount = result.SkippedCount,
                    skippedDetails = result.SkippedDetails
                });
            }

            return StatusCode(StatusCodes.Status201Created, new
            {
                message = $"The shift has been successfully assigned.",
                assignedCount = result.AssignedCount
            });

        }

        /// <summary>
        /// Update an existing shift assignment.
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update(
            [FromBody] UpdateAssignShiftDto dto,
            CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            if (dto == null || dto.UserIds == null || !dto.UserIds.Any() || dto.ShiftId <= 0)
                return BadRequest("Invalid input.");

            // Check HR permission
            if (!await _user.HasPermissionAsync(
                userId,
                _permissions.UserManagement.ManageHr,
                cancellationToken))
            {
                throw new SecurityException("You do not have permission to update shifts.");
            }

            await _service.UpdateAssignShift(dto, userId, cancellationToken);

            return Ok(new { message = "Shifts updated successfully." });
        }

        /// <summary>
        /// Retrieve assigned shifts based on various filters.
        /// </summary>

        [HttpGet]
        public async Task<IActionResult> Get(
        [FromQuery] int? assignShiftId,
        [FromQuery] string? searchTerm,
        [FromQuery] int? employeeId,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user.");

            // permissions
            bool canViewAll = await _user.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken);
            bool canViewTeam = await _user.HasPermissionAsync(userId, _permissions.ShiftPermissions.ShiftManagerViewTeam, cancellationToken);
            bool canViewOwn = await _user.HasPermissionAsync(userId, _permissions.UserManagement.ViewOwn, cancellationToken);

            if (!canViewAll && !canViewTeam && !canViewOwn)
                return Forbid("You do not have permission to view assigned shifts.");

            List<int>? allowedEmployeeIds = null; // null means "no employee-level restriction" (HR -> all)

            // If user can only view own
            if (!canViewAll && canViewOwn && !canViewTeam)
            {
                allowedEmployeeIds = new List<int> { userId };
            }

            // If manager (reporting team) - get their team
            if (canViewTeam && !canViewAll)
            {
                var teamIds = await _user.GetReportingTeamUserIdsAsync(userId, cancellationToken);
                // If specific employeeId was passed, ensure it's in team
                if (employeeId.HasValue && !teamIds.Contains(employeeId.Value))
                    return Forbid("You can only view shifts for your direct reports.");

                // If caller specified employeeId and it is allowed -> apply single employee filter
                if (employeeId.HasValue)
                    allowedEmployeeIds = new List<int> { employeeId.Value };
                else
                    allowedEmployeeIds = teamIds.ToList();
            }

            // If HR (canViewAll) and a specific employeeId provided -> apply it
            if (canViewAll && employeeId.HasValue)
            {
                allowedEmployeeIds = new List<int> { employeeId.Value };
            }

            // Call service
            var result = await _service.GetAssignShiftsAsync(
                assignShiftId,
                searchTerm,
                allowedEmployeeIds,
                fromDate,
                toDate,
                page,
                pageSize,
                cancellationToken);

            return Ok(result);
        }

        /// <summary>
        /// Delete a shift assignment.
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> Delete(
            [FromQuery] int assignShiftId,
            CancellationToken cancellationToken = default)
        {
            if (assignShiftId <= 0)
                return BadRequest("Invalid AssignShiftId.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            // Check HR permission
            if (!await _user.HasPermissionAsync(
                userId,
                _permissions.UserManagement.ManageHr,
                cancellationToken))
            {
                throw new SecurityException("You do not have permission to delete shifts.");
            }

            await _service.DeleteAssignShift(assignShiftId, userId, cancellationToken);

            return NoContent();
        }

        /// <summary>
        /// Uploads an Excel file containing shift assignments and processes it in bulk.
        /// </summary>
        [HttpPost("upload-excel")]
        public async Task<IActionResult> UploadExcel(
            [FromForm] UploadExcelDto uploadDto,
            CancellationToken cancellationToken = default)
        {
            if (uploadDto.File == null || uploadDto.File.Length == 0)
                return BadRequest("No file uploaded.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            // Check HR permission
            if (!await _user.HasPermissionAsync(
                userId,
                _permissions.UserManagement.ManageHr,
                cancellationToken))
            {
                throw new SecurityException("You do not have permission to upload shifts.");
            }

            await _service.BulkUploadAssignShiftsFromExcelFile(uploadDto, userId, cancellationToken);

            return Ok(new
            {
                message = "Shifts imported successfully."
            });
        }

        /// <summary>
        /// Retrieves a list of users who report to the current manager.
        /// </summary>
        [HttpGet("ReportingUsers")]
        public async Task<IActionResult> GetReportingUsers(CancellationToken cancellationToken)
        {
            var managerId = _user.UserIdInt();
            if (managerId <= 0)
                return Unauthorized("Invalid user.");

            var reportingUsers = await _service.GetReportingUsersAsync(managerId, cancellationToken);

            return Ok(new
            {
                Success = true,
                Message = reportingUsers.Any() ? "Records retrieved successfully." : "No records found.",
                Data = reportingUsers
            });
        }

        #region Private Helper Methods
        /// <summary>
        /// Validates that all specified users belong to the same company and branch as the current user.
        /// </summary>
        private async Task<bool> ValidateUsersBelongToSameCompanyBranch(
            List<int> userIds,
            CancellationToken cancellationToken)
        {
            // This validation should be moved to service layer in production
            // For now, keeping it simple - the actual validation logic would call
            // a service method that uses the repository
            return true; // Placeholder - implement in service layer
        }
        #endregion
    }
}