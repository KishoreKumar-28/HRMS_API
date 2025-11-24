using HRMS_Application.Interfaces.Masters;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.Masters
{
    [Authorize]
    [Route("api/employee-prefix")]
    [ApiController]
    public class EmployeePrefixController : ControllerBase
    {
        private readonly IEmployeePrefixServices _employeePrefix;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;

        public EmployeePrefixController(
            IEmployeePrefixServices employeePrefix,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> options,
            IUserPermissionValidator permissionValidator,
            IUserManagementService userManagementService)
        {
            _employeePrefix = employeePrefix;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
            _userManagementService = userManagementService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateEmployeePrefix([FromBody] EmployeePrefixInDto dto, CancellationToken ct)
        {

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (dto == null)
                return BadRequest("Invalid employee prefix data.");

            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                return await CreateEmployeePrefixAsync(dto, ct);
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, ct))
            {
                if (dto.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only create employee prefix data of users for your own company.");

                return await CreateEmployeePrefixAsync(dto, ct);
            }

            throw new ForbiddenException("You do not have permission to create employee prefix data of users.");

        }

        private async Task<IActionResult> CreateEmployeePrefixAsync(EmployeePrefixInDto dto, CancellationToken ct)
        {
            var result = await _employeePrefix.CreatePrefixAsync(dto, ct);
            return result
                ? StatusCode(StatusCodes.Status201Created, "Employee prefix data created successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Employee prefix data creation failed.");
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateEmployeePrefix([FromBody] EmployeePrefixInDto dto, CancellationToken ct)
        {

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (dto == null)
                return BadRequest("Invalid employee prefix data.");

            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                return await UpdateEmployeePrefixAsync(dto, ct);
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, ct))
            {
                if (dto.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update employee prefix data of users for your own company.");

                return await UpdateEmployeePrefixAsync(dto, ct);
            }

            throw new ForbiddenException("You do not have permission to update employee prefix data of users.");

        }
        private async Task<IActionResult> UpdateEmployeePrefixAsync(EmployeePrefixInDto dto, CancellationToken ct)
        {
            var result = await _employeePrefix.UpdatePrefixAsync(dto, ct);
            return result
                ? StatusCode(StatusCodes.Status200OK, "Employee prefix data update successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Employee prefix data update failed.");
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteEmployeePrefix(int prefixId, string reasonText, CancellationToken ct)
        {

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (prefixId <= 0)
                throw new ArgumentException("prefixId is required.");

            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
            {
                return await DeletePrefixAsync(prefixId, reasonText, ct);
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, ct))
            {
                var dto = await _employeePrefix.GetPrefixByIdAsync(prefixId, ct);

                if (dto == null)
                    return NotFound($"Employee prefix data {prefixId} not found.");
                if (dto.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only delete employee prefix data of users for your own company.");

                return await DeletePrefixAsync(prefixId, reasonText, ct);
            }

            throw new ForbiddenException("You do not have permission to update employee prefix data of users.");

        }

        private async Task<IActionResult> DeletePrefixAsync(int prefixId, string reason, CancellationToken ct)
        {
            var result = await _employeePrefix.DeletePrefixAsync(prefixId, reason, ct);
            return result
                ? StatusCode(StatusCodes.Status200OK, "Employee prefix deleted successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to delete employee prefix data.");
        }

        [HttpGet("get-prefix-list-paged")]
        public async Task<IActionResult> GetPassportDataListPagedAsync(
     CancellationToken ct,
     Guid? companyId = null,
     int? empTypeId = null,
     bool? isActive = null,
     string? searchText = null,
     int? pageNo = null,
     int? pageSize = null)
        {
            var loguserId = _user.UserIdInt();
            if (loguserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(loguserId, ct))
            {
                return await GetPrefixDataListPaged(
                    searchText,
                    companyId,
                    empTypeId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);
            }
            else if (await _user.HasPermissionAsync(loguserId, _options.UserManagement.ManageHr, ct))
            {
                if (companyId.HasValue)
                {
                    if (companyId != loggedCompanyId)
                        throw new ForbiddenException("You can only view passport data of users in your own company.");

                    return await GetPrefixDataListPaged(
                    searchText,
                    companyId,
                    empTypeId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);

                }
                else
                {
                    return await GetPrefixDataListPaged(
                    searchText,
                    loggedCompanyId,
                    empTypeId,
                    isActive,
                    pageNo,
                    pageSize,
                    ct);

                }


            }
            throw new ForbiddenException("You do not have permission to view passport data of users.");

        }

        private async Task<IActionResult> GetPrefixDataListPaged(
    string? searchText,
    Guid? companyId,
    int? empTypeId,
    bool? isActive,
   int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var result = await _employeePrefix.GetPrefixesPagedAsync(
                   searchText,
                   companyId,
                   empTypeId,
                   isActive,
                   pageNo,
                   pageSize,
                   ct);

            return Ok(result);
        }

        [HttpGet("check-exists-create")]
        public async Task<IActionResult> CheckPrefixExistsForCreateAsync(
            [FromQuery] string prefix,
            CancellationToken ct)
        {
            var exists = await _employeePrefix.ExistsPrefixAsync(prefix, ct);
            return Ok(new { Exists = exists });
        }

    }
}
