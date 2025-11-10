using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Dashboard
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class DashboardController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get(Guid companyId, CancellationToken ct)
       => Ok(await _service.GetDashboardAsync(companyId, User, ct));
    }
}
