using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Domain.Models.DTOs.FileUpload;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.FileUploadController
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileUploadController : ControllerBase
    {
        private readonly IFileUploadService _service;

        public FileUploadController(IFileUploadService service)
        {
            _service = service;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UploadFile([FromBody] UploadRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Base64File))
            {
                return BadRequest("Base64 file content is required.");
            }

            if (string.IsNullOrWhiteSpace(request.FileName))
            {
                return BadRequest("File name is required.");
            }
            var fileUrl = await _service.UploadBase64File(request.Base64File, request.FileName);          

            if (string.IsNullOrWhiteSpace(fileUrl))
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "File upload failed.");
            }

            return StatusCode(StatusCodes.Status201Created, new { FileUrl = fileUrl });
        }
    }
}
