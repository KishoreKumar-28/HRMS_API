using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Attendance
{
    [ApiController]
    [Authorize]
    [Route("api/attendance/punches")]
    public sealed class AttendancePunchesController : ControllerBase
    {
        private readonly IAttendancePunchService _svc;
        private readonly CurrentUserAccessor _me;

        public AttendancePunchesController(IAttendancePunchService svc, CurrentUserAccessor me)
        {
            _svc = svc;
            _me = me;
        }

        [HttpPost("check-in")]
        public async Task<IActionResult> CheckIn([FromBody] PunchRequestDto dto, CancellationToken ct)
        {
            var uid = int.Parse(_me.UserId ?? "0");
            var res = await _svc.CheckInAsync(uid, dto, ct);
            return Ok(res);
        }

        [HttpPost("break-out")]
        public async Task<IActionResult> BreakOut([FromBody] PunchRequestDto dto, CancellationToken ct)
        {
            var uid = int.Parse(_me.UserId ?? "0");
            var res = await _svc.BreakOutAsync(uid, dto, ct);
            return Ok(res);
        }

        [HttpPost("break-in")]
        public async Task<IActionResult> BreakIn([FromBody] PunchRequestDto dto, CancellationToken ct)
        {
            var uid = int.Parse(_me.UserId ?? "0");
            var res = await _svc.BreakInAsync(uid, dto, ct);
            return Ok(res);
        }

        [HttpPost("check-out")]
        public async Task<IActionResult> CheckOut([FromBody] PunchRequestDto dto, CancellationToken ct)
        {
            var uid = int.Parse(_me.UserId ?? "0");
            var res = await _svc.CheckOutAsync(uid, dto, ct);
            return Ok(res);
        }

        [HttpGet("me/timeline")]
        public async Task<IActionResult> GetMyTimeline([FromQuery] DateOnly? date, CancellationToken ct)
        {
            var uid = int.Parse(_me.UserId ?? "0");
            var day = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
            var res = await _svc.GetMyDayTimelineAsync(uid, day, ct);
            return Ok(res);
        }
    }
}
