using HRMS_Application.Interfaces.OnboardingManagement;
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
        private readonly IOnboardingManagerService _onboardingManagerService;
        
        /// <summary>
        /// Initializes a new instance of the ManageOnboardingController class with the specified onboarding manager
        /// service.
        /// </summary>
        /// <param name="onboardingManagerService">The service used to manage onboarding operations. Cannot be null.</param>
        public ManageOnboardingController(IOnboardingManagerService onboardingManagerService)
        {
            _onboardingManagerService = onboardingManagerService ?? throw new ArgumentNullException(nameof(onboardingManagerService));
        }

        [HttpGet]
        public async Task<IActionResult> GetOnboardingUsersAsync()
        {
            var result = await _onboardingManagerService.GetOnboardingUsers();
            return Ok(result);
        }
    }
}
