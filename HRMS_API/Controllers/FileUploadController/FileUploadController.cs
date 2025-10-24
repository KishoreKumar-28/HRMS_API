using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Domain.Models.DTOs.FileUpload;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.FileUploadController
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileUploadController : ControllerBase
    {
        private readonly IFileUploadService _service;
        private readonly CurrentUserAccessor _user;
        public FileUploadController(IFileUploadService service, CurrentUserAccessor currentUser)
        {
            _service = service;
            _user = currentUser;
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

            if (string.IsNullOrWhiteSpace(request.ContainerName))
            {
                return BadRequest("Container name is required");
            }
            var fileUrl = await _service.UploadBase64File(request.Base64File, request.FileName, request.ContainerName);          

            if (string.IsNullOrWhiteSpace(fileUrl))
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "File upload failed.");
            }

            return StatusCode(StatusCodes.Status201Created, new { FileUrl = fileUrl });
        }

        #region Get All Files in a Container
        [HttpGet("files/{containerName}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllFiles(string containerName)
        {
            var files = await _service.GetAllFilesInContainer(containerName);

            if (files == null || files.Count == 0)
                return NotFound($"No files found in container '{containerName}'.");

            return Ok(files);
        }
        #endregion

        #region Get All Containers
        [HttpGet("containers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllContainers()
        {
            var containers = await _service.GetAllContainers();
            return Ok(containers);
        }
        #endregion

        [HttpPost("fileupload")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<string> UploadBase64FileAsync([FromBody] Uploads uploads)
        {
            string? companyName = _user.CompanyName;
            if (string.IsNullOrWhiteSpace(companyName))
                return "companyName not found in token.";

            string? branchName = _user.BranchName;
            if (string.IsNullOrWhiteSpace(branchName))
                return "branchName not found in token.";

            string? empCode = _user.EmpCode;
            if (string.IsNullOrWhiteSpace(empCode))
                return "EmpCode not found in token.";

            return await _service.UploadBase64FileAsync(uploads.Base64File, uploads.FileName, companyName.ToString(), branchName.ToString(), empCode, uploads.FolderName);

        }
    }
}
