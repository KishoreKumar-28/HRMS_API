using HRMS_Application.Interfaces.Masters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Masters
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeGradeMasterController : ControllerBase 
    {
        private readonly IEmployeeGradeService _employeeGradeService;

        public EmployeeGradeMasterController(IEmployeeGradeService employeeGradeService)
        {
            _employeeGradeService = employeeGradeService;
        }

    }
}
