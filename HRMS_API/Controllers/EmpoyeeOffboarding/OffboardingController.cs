using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmpoyeeOffboarding
{
    /// <summary>
    /// Controller for managing Employee Offboarding Period.
    /// Provides endpoints to manage offboarding employees.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class OffboardingController : ControllerBase
    {
        private readonly IEmployeeNoticePeriodService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the OffboardingController class.
        /// </summary>
        public OffboardingController(IEmployeeNoticePeriodService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }


    }
}
