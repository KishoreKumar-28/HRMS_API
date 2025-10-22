//using HRMS_Application.Interfaces.TalentAcquisition;
//using HRMS_Domain.Models.DTOs.TalentAcquisition;
//using HRMS_Domain.Utilities.JWT;
//using Microsoft.AspNetCore.Mvc;

//namespace HRMS_API.Controllers.Talent_Acquistion
//{
//    [Route("api/pre-offer-documents")]
//    [ApiController]
//    public class EmployeePreOfferDocumentController : ControllerBase
//    {
//        private readonly IEmployeePreOfferDocumentService _service;
//        private readonly CurrentUserAccessor _user;

//        public EmployeePreOfferDocumentController(IEmployeePreOfferDocumentService service, CurrentUserAccessor user)
//        {
//            _service = service;
//            _user = user;
//        }

//        [HttpGet("get-by-candidate")]
//        public async Task<IActionResult> GetByCandidate(
//         [FromQuery] int? candidateId = null,
//         [FromQuery] int? employeeDocumentId = null,
//         [FromQuery] int pageNo = 1,
//         [FromQuery] int pageSize = 10,
//         CancellationToken ct = default)
//        {
//            if (!int.TryParse(_user.UserId, out int loggedInUserId))
//                return Unauthorized("Invalid or missing User ID in token.");

//            var result = await _service.GetCandidateDocumentsAsync(
//                loggedInUserId,
//                employeeDocumentId,
//                candidateId,
//                pageNo,
//                pageSize,
//                ct);

//            return Ok(result);
//        }

//        [HttpPost("create")]
//        public async Task<IActionResult> Create([FromBody] EmployeePreOfferInDocumentDto dto, CancellationToken ct)
//        {
//            var userId = _user.UserIdInt();
//            if (userId <= 0) return Unauthorized();

//            await _service.CreateDocumentAsync(dto, userId, ct);
//            return StatusCode(201);
//        }

//        [HttpPut("update")]
//        public async Task<IActionResult> Update([FromBody] EmployeePreOfferUpdateDocumentDto dto, CancellationToken ct)
//        {
//            var userId = _user.UserIdInt();
//            if (userId <= 0) return Unauthorized();

//            var result = await _service.UpdateDocumentAsync(dto, userId, ct);
//            return result ? Ok("Document updated successfully.") : NotFound();
//        }

//        [HttpDelete("delete/{documentId}")]
//        public async Task<IActionResult> Delete(int documentId, CancellationToken ct)
//        {
//            var userId = _user.UserIdInt();
//            if (userId <= 0) return Unauthorized();

//            var result = await _service.DeleteDocumentAsync(documentId, userId, ct);
//            return result ? Ok("Document deleted successfully.") : NotFound();
//        }
//    }
//}
