using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using HRMS_Domain.Models.DTOs.FileUpload;
using HRMS_Infrastructure.Interfaces.FileUploadRepository;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.FileUploadRepository
{
    public class FileUploadRepository : IFileUploadRepository
    {
        private readonly string _connectionString;
        private readonly string _localRootPath;
        private readonly string _containerName;

        public FileUploadRepository(IConfiguration configuration)
        {
            _connectionString = configuration["AzureBlob:ConnectionString"]
                                ?? throw new ArgumentNullException("AzureBlob:ConnectionString not found");
            _localRootPath = configuration["LocalStoragePath"]
                ?? Path.Combine(Directory.GetCurrentDirectory(), "Uploads");

            _containerName = configuration["AzureBlob:Hrms"]
           ?? throw new ArgumentNullException("AzureBlob:Hrms container name not found");
        }

        /// <summary>
        /// Uploads a Base64 file to Azure Blob Storage into the specified container
        /// </summary>
        /// <param name="base64File">Base64 encoded file string</param>
        /// <param name="fileName">File name to save as</param>
        /// <param name="containerName">Blob container name to save file in</param>
        /// <returns>URL of uploaded blob</returns>
        public async Task<string> UploadBase64File(string base64File, string fileName, string containerName)
        {
            if (string.IsNullOrWhiteSpace(base64File))
                throw new ArgumentException("File content is empty.");

            if (string.IsNullOrWhiteSpace(containerName))
                throw new ArgumentException("Container name is required.");

            // Sanitize container name for Azure Blob Storage
            containerName = containerName.Trim().ToLowerInvariant();
            containerName = Regex.Replace(containerName, @"[^a-z0-9-]", "-"); // replace invalid chars
            containerName = Regex.Replace(containerName, @"-+", "-"); // multiple hyphens → single
            containerName = containerName.Trim('-'); // remove leading/trailing hyphen

            if (string.IsNullOrEmpty(containerName) || containerName.Length < 3)
                throw new ArgumentException("Container name is invalid after sanitization.");

            // Extract MIME type from Base64 string
            var match = Regex.Match(base64File, @"^data:(?<mime>.+?);base64,");
            string? mimeType = match.Success ? match.Groups["mime"].Value : null;

            var cleanedBase64 = Regex.Replace(base64File, @"^data:.*;base64,", string.Empty);

            byte[] fileBytes;
            try
            {
                fileBytes = Convert.FromBase64String(cleanedBase64);
            }
            catch (FormatException ex)
            {
                throw new ArgumentException("Invalid Base64 string.", ex);
            }

            // Determine MIME type if not provided
            if (string.IsNullOrEmpty(mimeType))
            {
                mimeType = GetMimeTypeFromBytes(fileBytes);
            }

            // Add file extension based on MIME type if missing
            if (!Path.HasExtension(fileName))
            {
                fileName += mimeType switch
                {
                    "image/png" => ".png",
                    "image/jpeg" => ".jpg",
                    "image/gif" => ".gif",
                    "application/pdf" => ".pdf",
                    "application/msword" => ".doc",
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document" => ".docx",
                    _ => ".bin"
                };
            }

            var blobServiceClient = new BlobServiceClient(_connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            // Create container if it doesn't exist
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            var blobClient = containerClient.GetBlobClient(fileName);

            using var stream = new MemoryStream(fileBytes);
            var headers = new BlobHttpHeaders
            {
                ContentType = mimeType ?? GetContentType(fileName)
            };

            await blobClient.UploadAsync(stream, new BlobUploadOptions { HttpHeaders = headers });

            return blobClient.Uri.ToString();
        }

        #region List All Blobs in Container
        public async Task<List<string>> GetAllFilesInContainer(string containerName)
        {
            if (string.IsNullOrWhiteSpace(containerName))
                throw new ArgumentException("Container name is required.");

            // Sanitize container name
            containerName = SanitizeContainerName(containerName);

            var blobServiceClient = new BlobServiceClient(_connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            // Check if container exists
            if (!await containerClient.ExistsAsync())
                return new List<string>(); // return empty list if container doesn't exist

            var blobList = new List<string>();
            await foreach (BlobItem blobItem in containerClient.GetBlobsAsync())
            {
                var blobClient = containerClient.GetBlobClient(blobItem.Name);
                blobList.Add(blobClient.Uri.ToString());
            }

            return blobList;
        }
        #endregion

        #region List All Containers
        public async Task<List<string>> GetAllContainers()
        {
            var blobServiceClient = new BlobServiceClient(_connectionString);
            var containerList = new List<string>();

            await foreach (var containerItem in blobServiceClient.GetBlobContainersAsync())
            {
                containerList.Add(containerItem.Name);
            }

            return containerList;
        }
        #endregion

        #region Helpers
        private string SanitizeContainerName(string containerName)
        {
            containerName = containerName.Trim().ToLowerInvariant();
            containerName = Regex.Replace(containerName, @"[^a-z0-9-]", "-");
            containerName = Regex.Replace(containerName, @"-+", "-");
            containerName = containerName.Trim('-');

            if (string.IsNullOrEmpty(containerName) || containerName.Length < 3)
                throw new ArgumentException("Container name is invalid after sanitization.");

            return containerName;
        }
        private string GetContentType(string fileName) =>
            fileName.ToLower() switch
            {
                var f when f.EndsWith(".png") => "image/png",
                var f when f.EndsWith(".jpg") || f.EndsWith(".jpeg") => "image/jpeg",
                var f when f.EndsWith(".gif") => "image/gif",
                var f when f.EndsWith(".pdf") => "application/pdf",
                var f when f.EndsWith(".doc") => "application/msword",
                var f when f.EndsWith(".docx") =>
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                var f when f.EndsWith(".xls") => "application/vnd.ms-excel",
                var f when f.EndsWith(".xlsx") =>
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                _ => "application/octet-stream"
            };

        private string GetMimeTypeFromBytes(byte[] bytes)
        {
            if (bytes.Length < 4) return "application/octet-stream";

            // PNG: 89 50 4E 47
            if (bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
                return "image/png";

            // JPEG: FF D8 FF
            if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
                return "image/jpeg";

            // GIF: 47 49 46 38
            if (bytes[0] == 0x47 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x38)
                return "image/gif";

            // PDF: 25 50 44 46
            if (bytes[0] == 0x25 && bytes[1] == 0x50 && bytes[2] == 0x44 && bytes[3] == 0x46)
                return "application/pdf";

            return "application/octet-stream";
        }

        #endregion

        public async Task<string> UploadBase64FileAsync(
            string base64File,
            string fileName,
            string companyName,
            string branchName,
            string empCode,
            string folderName)
        {
            if (string.IsNullOrWhiteSpace(base64File))
                throw new ArgumentException("File content is empty.");

            if (string.IsNullOrWhiteSpace(companyName))
                throw new ArgumentException("CompanyName is required.");

            if (string.IsNullOrWhiteSpace(branchName))
                throw new ArgumentException("BranchName is required.");

            if (string.IsNullOrWhiteSpace(empCode))
                throw new ArgumentException("EmpCode is required.");

            // Extract MIME type
            var match = Regex.Match(base64File, @"^data:(?<mime>.+?);base64,");
            string? mimeType = match.Success ? match.Groups["mime"].Value : null;
            var cleanedBase64 = Regex.Replace(base64File, @"^data:.*;base64,", string.Empty);

            byte[] fileBytes;
            try
            {
                fileBytes = Convert.FromBase64String(cleanedBase64);
            }
            catch (FormatException ex)
            {
                throw new ArgumentException("Invalid Base64 string.", ex);
            }

            mimeType ??= GetMimeTypeFromBytes(fileBytes);

            if (mimeType == "application/octet-stream" &&
    Path.GetExtension(fileName)
        .Equals(".docx", StringComparison.OrdinalIgnoreCase))
            {
                mimeType =
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            }

            // Allow only valid MIME types
            var allowedMimeTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "image/png",
                "image/jpeg",
                "image/gif",
                "application/pdf",
                "application/msword",
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "application/octet-stream"
            };

            if (!allowedMimeTypes.Contains(mimeType))
                throw new InvalidOperationException("Invalid file format. Only image (PNG, JPG, GIF), PDF, DOC, or DOCX files are allowed.");

            // Determine file extension
            if (!Path.HasExtension(fileName))
            {
                fileName += mimeType switch
                {
                    "image/png" => ".png",
                    "image/jpeg" => ".jpg",
                    "image/gif" => ".gif",
                    "application/pdf" => ".pdf",
                    "application/msword" => ".doc",
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document" => ".docx",
                    _ => throw new InvalidOperationException("Invalid file format. Only image (PNG, JPG, GIF), PDF, DOC, or DOCX files are allowed.")
                };
            }

            // Build folder structure
            string companyFolder = Path.Combine(_localRootPath, companyName);
            string branchFolder = Path.Combine(companyFolder, branchName);
            string empFolder = Path.Combine(branchFolder, empCode);
            string categoryFolder = Path.Combine(empFolder, folderName);

            Directory.CreateDirectory(categoryFolder);

            // Final file path
            string filePath = Path.Combine(categoryFolder, fileName);

            // Save file
            await File.WriteAllBytesAsync(filePath, fileBytes);

            // Return relative path
            string relativePath = Path.GetRelativePath(_localRootPath, filePath).Replace("\\", "/");
            return relativePath;
        }


        public async Task<FileUploadResponseDto> UploadBase64File(
            string base64File,
            string fileName,
            string companyName,
            string branchName,
            string empCode,
            string folderName)
        {
            if (string.IsNullOrWhiteSpace(base64File))
                throw new ArgumentException("File content is empty.");
            if (string.IsNullOrWhiteSpace(companyName))
                throw new ArgumentException("CompanyName is required.");
            if (string.IsNullOrWhiteSpace(branchName))
                throw new ArgumentException("BranchName is required.");
            if (string.IsNullOrWhiteSpace(empCode))
                throw new ArgumentException("EmpCode is required.");
            if (string.IsNullOrWhiteSpace(folderName))
                throw new ArgumentException("FolderName is required.");

            // Extract MIME Type
            var match = Regex.Match(base64File, @"^data:(?<mime>.+?);base64,");
            string? mimeType = match.Success ? match.Groups["mime"].Value : null;
            var cleanedBase64 = Regex.Replace(base64File, @"^data:.*;base64,", string.Empty);

            byte[] fileBytes = Convert.FromBase64String(cleanedBase64);

            mimeType ??= GetMimeTypeFromBytes(fileBytes);
            if (mimeType == "application/octet-stream" &&
   Path.GetExtension(fileName)
       .Equals(".docx", StringComparison.OrdinalIgnoreCase))
            {
                mimeType =
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            }
            if (!Path.HasExtension(fileName))
            {
                fileName += mimeType switch
                {
                    "image/png" => ".png",
                    "image/jpeg" or "image/jpg" => ".jpg",
                    "image/gif" => ".gif",
                    "application/pdf" => ".pdf",
                    "application/msword" => ".doc",
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document" => ".docx",
                    _ => ".bin"
                };
            }

            var blobServiceClient = new BlobServiceClient(_connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);

            if (!await containerClient.ExistsAsync())
                throw new InvalidOperationException($"Container '{_containerName}' does not exist in Azure Blob Storage.");

            string blobPath = $"{companyName}/{branchName}/{empCode}/{folderName}/{fileName}";
            var blobClient = containerClient.GetBlobClient(blobPath);

            using var stream = new MemoryStream(fileBytes);
            await blobClient.UploadAsync(stream, overwrite: true);

            return new FileUploadResponseDto
            {
                Message = "File uploaded successfully",
                FileUrl = blobClient.Uri.ToString(), 
                BlobPath = blobPath                  
            };
        }



        #region Delete Container
        public async Task<bool> DeleteContainerAsync(string containerName)
        {
            if (string.IsNullOrWhiteSpace(containerName))
                throw new ArgumentException("Container name is required.", nameof(containerName));

            var blobServiceClient = new BlobServiceClient(_connectionString);

            // Sanitize container name
            containerName = containerName.Trim().ToLowerInvariant();
            containerName = Regex.Replace(containerName, @"[^a-z0-9-]", "-");
            containerName = Regex.Replace(containerName, @"-+", "-").Trim('-');

            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            // Check if container exists
            var exists = await containerClient.ExistsAsync();
            if (!exists.Value)
                return false;

            await containerClient.DeleteAsync();
            return true;
        }
        #endregion

        #region Create Container
        public async Task<bool> CreateContainerAsync(string containerName)
        {
            if (string.IsNullOrWhiteSpace(containerName))
                throw new ArgumentException("Container name is required.", nameof(containerName));

            var blobServiceClient = new BlobServiceClient(_connectionString);

            // Sanitize container name for Azure
            containerName = containerName.Trim().ToLowerInvariant();
            containerName = Regex.Replace(containerName, @"[^a-z0-9-]", "-");
            containerName = Regex.Replace(containerName, @"-+", "-").Trim('-');

            if (string.IsNullOrWhiteSpace(containerName) || containerName.Length < 3)
                throw new ArgumentException("Invalid container name after sanitization.");

            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            var exists = await containerClient.ExistsAsync();
            if (exists.Value)
                return false; // Container already exists

            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);
            return true;
        }
        #endregion

    }
}
