using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.OnboardingManagement
{
    /// <summary>
    /// Controller for managing onboarding operations.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class ManageOnboardingController : ControllerBase
    {
        public ManageOnboardingController()
        {
                
        }
    }
}
