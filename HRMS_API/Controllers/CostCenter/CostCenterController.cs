using HRMS_Application.Interfaces.CostCenter;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.CostCenter;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.CostCenter
{
    [Route("api/[controller]")]
    [ApiController]
    public class CostCenterController : ControllerBase
    {
        private readonly ICostCenterService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        public CostCenterController(
            ICostCenterService service,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> permissions)
        {
            _service = service;
            _user = user;
            _permissions = permissions.Value;
        }

        // ------------------------------------------------------
        // POST: Create Cost Center
        // ------------------------------------------------------
        /// <summary>
        /// Creates a new cost center under a company.
        /// Requires HR Manager permission.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Add([FromBody] CostCenterDto dto, CancellationToken ct)
        {
            if (dto == null)
                return BadRequest("Invalid cost center data.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user token.");

            if (!await _user.HasPermissionAsync(userId, _permissions.CostCenter.CostCenterFinance))
                return Forbid("You do not have permission to manage cost centers.");

            await _service.AddAsync(dto, userId, ct);

            AppLogger.Info($"[CostCenterController] Cost center '{dto.CostCenterName}' created by User={userId}");

            return StatusCode(StatusCodes.Status201Created,
                new { message = "Cost center created successfully." });
        }

        // ------------------------------------------------------
        // PUT: Update Cost Center
        // ------------------------------------------------------
        /// <summary>
        /// Updates an existing cost center.
        /// Requires HR Manager permission.
        /// </summary>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update([FromBody] CostCenterDto dto, CancellationToken ct)
        {
            if (dto == null || dto.CostCenterId == null || dto.CostCenterId <= 0)
                return BadRequest("Valid CostCenterId and data are required.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user token.");

            if (!await _user.HasPermissionAsync(userId, _permissions.CostCenter.CostCenterFinance))
                return Forbid("You do not have permission to update cost centers.");

            await _service.UpdateAsync(dto, userId, ct);

            AppLogger.Info($"[CostCenterController] Cost center '{dto.CostCenterId}' updated by User={userId}");

            return Ok(new { message = "Cost center updated successfully." });
        }

        // ------------------------------------------------------
        // GET: List Cost Centers for Logged-in User's Company
        // ------------------------------------------------------
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetByCompany(CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (!await _user.HasPermissionAsync(userId, _permissions.CostCenter.CostCenterManage))
                return Forbid("You do not have permission to view cost centers.");

            // Get CompanyId from token
            var companyId = _user.CompanyId();

            if (companyId == Guid.Empty)
                return Unauthorized("CompanyId missing in token.");

            var list = await _service.GetByCompanyAsync(companyId, ct);

            return Ok(list);
        }


        // ------------------------------------------------------
        // DELETE (Soft Delete)
        // ------------------------------------------------------
        /// <summary>
        /// Soft deletes a cost center. Marks IsActive = false.
        /// Requires HR Manager permission.
        /// </summary>
        [HttpDelete("{costCenterId:long}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Delete(long costCenterId, CancellationToken ct)
        {
            if (costCenterId <= 0)
                return BadRequest("Invalid CostCenterId.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user token.");

            if (!await _user.HasPermissionAsync(userId, _permissions.CostCenter.CostCenterFinance))
                return Forbid("You do not have permission to delete cost centers.");

            await _service.SoftDeleteAsync(costCenterId, userId, ct);

            AppLogger.Warn($"[CostCenterController] Cost center {costCenterId} soft-deleted by User={userId}");

            return Ok(new { message = "Cost center deleted successfully." });
        }

    }
}
