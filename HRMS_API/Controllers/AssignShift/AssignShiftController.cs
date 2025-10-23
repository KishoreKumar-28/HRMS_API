using HRMS_Application.Interfaces.AssignShiftUser;
using HRMS_Domain.Configuration;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
        private readonly HRMSDbContext _context;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssignShiftController"/> class.
        /// </summary>
        /// <param name="service">The service to handle shift assignments.</param>
        /// <param name="user">Accessor for the current user information.</param>
        /// <param name="context">The database context for accessing user and shift data.</param>
        /// <param name="permissionSettings">The permission settings to control access.</param>
        public AssignShiftController(
            IAssignShiftService service,
            CurrentUserAccessor user,
            HRMSDbContext context,
            IOptions<PermissionSettings> permissionSettings)
        {
            _service = service;
            _user = user;
            _permissions = permissionSettings.Value;
            _context = context;
        }

        /// <summary>
        /// Assign shifts to one or more users.
        /// </summary>
        /// <param name="dto">The shift assignment data.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AssignShiftDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                return BadRequest("Request body is empty.");

            var currentUserId = _user.UserIdInt();
            if (currentUserId <= 0)
                return Unauthorized("Invalid user.");

            if (dto.FromDate > dto.ToDate)
                return BadRequest("FromDate must be earlier than or equal to ToDate.");

            var isHR = await _user.HasPermissionAsync(currentUserId, _permissions.UserManagement.ManageHr, cancellationToken);
            if (!isHR)
            {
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

                var currentCompanyId = _user.CompanyId();
                var currentBranchId = (short)_user.BranchId();

                var users = await _context.Users
                    .Where(u => dto.UserIds.Contains(u.UserId))
                    .Select(u => new { u.UserId, u.CompanyId, u.BranchId })
                    .ToListAsync(cancellationToken);

                var invalidUsers = users
                    .Where(u => u.CompanyId != currentCompanyId || u.BranchId != currentBranchId)
                    .Select(u => u.UserId)
                    .ToList();

                if (invalidUsers.Any())
                    return BadRequest("One or more selected users do not belong to your company or branch.");
            }

            var result = await _service.AddAssignShift(dto, currentUserId, cancellationToken);

            if (result.SkippedCount > 0)
            {
                return StatusCode(StatusCodes.Status409Conflict, new
                {
                    message = $"{result.AssignedCount} shifts assigned, {result.SkippedCount} skipped because already assigned",
                    skippedDetails = result.SkippedDetails
                });
            }
            else
            {
                return StatusCode(StatusCodes.Status201Created, new
                {
                    message = $"{result.AssignedCount} shifts assigned",
                    skippedDetails = result.SkippedDetails
                });
            }
        }

        /// <summary>
        /// Update an existing shift assignment.
        /// </summary>
        /// <param name="dto">The updated shift assignment data.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateAssignShiftDto dto, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            if (dto == null || dto.UserIds == null || !dto.UserIds.Any() || dto.ShiftId <= 0)
                return BadRequest("Invalid input.");

            dto.FromDate = dto.FromDate;
            dto.ToDate = dto.ToDate;

            if (dto.FromDate > dto.ToDate)
                return BadRequest("FromDate must be earlier than or equal to ToDate.");

            if (!await _user.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken))
                throw new SecurityException("You do not have permission to update shifts.");

            await _service.UpdateAssignShift(dto, userId, cancellationToken);
            return Ok(new { message = "Shifts updated successfully." });
        }

        /// <summary>
        /// Retrieve assigned shifts based on various filters.
        /// </summary>
        /// <param name="assignShiftId">The shift assignment ID (optional).</param>
        /// <param name="searchTerm">Search term for filtering by user name, shift type, etc.</param>
        /// <param name="employeeId">The employee ID to filter by (optional).</param>
        /// <param name="fromDate">Start date of the assignment period (optional).</param>
        /// <param name="toDate">End date of the assignment period (optional).</param>
        /// <param name="pageNumber">The page number for pagination (default is 1).</param>
        /// <param name="pageSize">The number of records per page (default is 10).</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> containing the assigned shifts.</returns>
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] int? assignShiftId,
            [FromQuery] string? searchTerm,
            [FromQuery] int? employeeId,
            [FromQuery] DateOnly? fromDate,
            [FromQuery] DateOnly? toDate,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            bool canViewAll = await _user.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken);
            bool canViewOwn = await _user.HasPermissionAsync(userId, _permissions.UserManagement.ViewOwn, cancellationToken);

            if (!canViewAll && !canViewOwn)
                throw new SecurityException("You do not have permission to view assigned shifts.");

            if (!canViewAll && canViewOwn)
                employeeId = userId;

            var (data, totalCount) = await _service.GetAssignShifts(
                assignShiftId,
                searchTerm,
                employeeId,
                fromDate,
                toDate,
                pageNumber,
                pageSize,
                cancellationToken);

            return Ok(new
            {
                Success = true,
                Message = data.Any() ? "Records retrieved successfully." : "No records found.",
                Data = data,
                Pagination = new
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalRecords = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                }
            });
        }

        /// <summary>
        /// Delete a shift assignment.
        /// </summary>
        /// <param name="assignShiftId">The ID of the shift assignment to delete.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>
        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] int assignShiftId, CancellationToken cancellationToken = default)
        {
            if (assignShiftId <= 0)
                return BadRequest("Invalid AssignShiftId.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user.");

            if (!await _user.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken))
                throw new SecurityException("You do not have permission to delete shifts.");

            await _service.DeleteAssignShift(assignShiftId, userId, cancellationToken);
            return NoContent();
        }

        /// <summary>
        /// Uploads an Excel file containing shift assignments and processes it in bulk.
        /// </summary>
        /// <param name="uploadDto">The data transfer object containing the Excel file.</param>
        /// <param name="cancellationToken">The cancellation token to cancel the operation if needed.</param>
        /// <returns>An <see cref="IActionResult"/> with a message indicating whether the upload was successful.</returns>
        /// <exception cref="ArgumentException">Thrown if no file is uploaded.</exception>
        /// <exception cref="UnauthorizedAccessException">Thrown if the user is not authorized to upload shifts.</exception>
        /// <exception cref="SecurityException">Thrown if the user lacks permission to upload shifts.</exception>
        [HttpPost("upload-excel")]
        public async Task<IActionResult> UploadExcel([FromForm] UploadExcelDto uploadDto, CancellationToken cancellationToken = default)
        {
            if (uploadDto.File == null || uploadDto.File.Length == 0)
                throw new ArgumentException("No file uploaded.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                throw new UnauthorizedAccessException("Invalid user.");

            if (!await _user.HasPermissionAsync(userId, _permissions.UserManagement.ManageHr, cancellationToken))
                throw new SecurityException("You do not have permission to upload shifts.");

            await _service.BulkUploadAssignShiftsFromExcelFile(uploadDto, userId, cancellationToken);

            return Ok(new
            {
                message = "Shifts imported successfully."
            });
        }

        /// <summary>
        /// Retrieves a list of users who report to the current manager.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token to cancel the operation if needed.</param>
        /// <returns>An <see cref="IActionResult"/> containing a list of reporting users.</returns>
        /// <exception cref="UnauthorizedAccessException">Thrown if the user is not authorized.</exception>
        [HttpGet("ReportingUsers")]
        public async Task<IActionResult> GetReportingUsers(CancellationToken cancellationToken)
        {
            var managerId = _user.UserIdInt();
            if (managerId <= 0)
                return Unauthorized("Invalid user.");

            var reportingUsers = await _context.Users
                .Where(u => u.IsActive == true && u.ReportingTo == managerId)
                .Select(u => new ReportingUserDto
                {
                    UserId = u.UserId,
                    EmployeeCode = u.EmployeeCode ?? string.Empty,
                    UserName = u.UserName,
                    Email = u.Email
                })

                .ToListAsync(cancellationToken);

            return Ok(new
            {
                Success = true,
                Message = reportingUsers.Any() ? "Records retrieved successfully." : "No records found.",
                Data = reportingUsers
            });
        }

    }

}

