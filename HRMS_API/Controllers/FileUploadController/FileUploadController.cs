using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Domain.Models.DTOs.FileUpload;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.FileUploadController
{
    /// <summary>
    /// Controller for handling file upload operations.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class FileUploadController : ControllerBase
    {
        private readonly IFileUploadService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="FileUploadController"/> class.
        /// </summary>
        /// <param name="service">The file upload service.</param>
        /// <param name="currentUser">The current user accessor.</param>
        public FileUploadController(IFileUploadService service, CurrentUserAccessor currentUser)
        {
            _service = service;
            _user = currentUser;
        }

        /// <summary>
        /// Uploads a file using a base64 encoded string.
        /// </summary>
        /// <param name="request">The upload request containing file data.</param>
        /// <returns>The result of the upload operation.</returns>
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
        /// <summary>
        /// Gets all files in the specified container.
        /// </summary>
        /// <param name="containerName">The name of the container.</param>
        /// <returns>A list of file names in the container.</returns>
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
        /// <summary>
        /// Gets all available containers.
        /// </summary>
        /// <returns>A list of container names.</returns>
        [HttpGet("containers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllContainers()
        {
            var containers = await _service.GetAllContainers();
            return Ok(containers);
        }
        #endregion

        /// <summary>
        /// Uploads a file using a base64 encoded string with additional user and folder information.
        /// </summary>
        /// <param name="uploads">The upload details.</param>
        /// <returns>The result of the upload operation.</returns>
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

        /// <summary>
        /// Uploads a file using a base64 encoded string and stores it in Azure Blob Storage 
        /// with folder structure: Container/Company/Branch/EmpCode/Folder/File.
        /// </summary>
        /// <param name="request">The upload details.</param>
        /// <returns>Returns the uploaded file URL.</returns>
        [HttpPost("fileupload/blob")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UploadBase64FileToBlobAsync([FromBody] Uploads request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Base64File))
                return BadRequest("Invalid file payload.");

            string? companyName;
            string? branchName;

            string empCode = _user.EmpCode;
            if (string.IsNullOrWhiteSpace(empCode))
                return BadRequest("EmpCode not found in token.");

            if (_user.IsSuperAdmin())
            {
                if (string.IsNullOrWhiteSpace(request.CompanyName))
                    return BadRequest("CompanyName is required for Super Admin.");

                if (string.IsNullOrWhiteSpace(request.BranchName))
                    return BadRequest("BranchName is required for Super Admin.");
              
                companyName = request.CompanyName;
                branchName = request.BranchName;
            }
            else
            {
                companyName = _user.CompanyName;
                if (string.IsNullOrWhiteSpace(companyName))
                    return BadRequest("CompanyName not found in token.");

                branchName = _user.BranchName;
                if (string.IsNullOrWhiteSpace(branchName))
                    return BadRequest("BranchName not found in token.");               
            }
            try
            {
                var response = await _service.UploadBase64File(
                    request.Base64File,
                    request.FileName,
                    companyName!,
                    branchName!,
                    empCode,
                    request.FolderName
                    );
                return Created("", response);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Deletes a container from Azure Blob Storage.
        /// </summary>
        /// <param name="containerName">The container name to delete</param>
        /// <returns>Status message</returns>
        [HttpDelete("delete-container/{containerName}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteContainer(string containerName)
        {
            if (string.IsNullOrWhiteSpace(containerName))
                return BadRequest("Container name is required.");

            try
            {
                bool isDeleted = await _service.DeleteContainerAsync(containerName);

                if (!isDeleted)
                    return NotFound(new { Message = $"Container '{containerName}' not found." });

                return Ok(new { Message = $"Container '{containerName}' deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { Message = "An error occurred while deleting the container.", Details = ex.Message });
            }
        }


        /// <summary>
        /// Creates a new container in Azure Blob Storage.
        /// </summary>
        /// <param name="containerName">Container name to create</param>
        /// <returns>Status message</returns>
        [HttpPost("create-container/{containerName}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateContainer(string containerName)
        {
            if (string.IsNullOrWhiteSpace(containerName))
                return BadRequest("Container name is required.");

            try
            {
                bool created = await _service.CreateContainerAsync(containerName);

                return Created(string.Empty, new { Message = $"Container '{containerName}' created successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { Message = "An error occurred while creating the container.", Details = ex.Message });
            }
        }



    }
}
