using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.WFHManagement
{
    /// <summary>
    /// Provides API endpoints for managing work-from-home (WFH) policy resources.
    /// </summary>
    /// <remarks>This controller is intended for use in ASP.NET Core applications and requires user
    /// authorization. All responses are formatted as JSON. The controller is accessible via the route
    /// 'api/wfhpolicy'.</remarks>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class WfhPolicyController : ControllerBase
    {
        private readonly IWfhPolicyService _wfhPolicyService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;
        public WfhPolicyController(IWfhPolicyService wfhPolicyService, CurrentUserAccessor user, IOptions<PermissionSettings> permissions)
        {
            _wfhPolicyService = wfhPolicyService;
            _user = user ?? throw new ArgumentNullException(nameof(_user));
            _permissions = permissions?.Value ?? throw new ArgumentNullException(nameof(_permissions));
        }


    }
}
