using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using HRMS_Infrastructure.Interfaces.FileUploadRepository;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.FileUploadRepository
{
    public class FileUploadRepository : IFileUploadRepository
    {
        private readonly string _connectionString;
        private readonly string _containerName;
        public FileUploadRepository(IConfiguration configuration)
        {
            _connectionString = configuration["AzureBlob:ConnectionString"]
                                ?? throw new ArgumentNullException("AzureBlob:ConnectionString not found");
            _containerName = configuration["AzureBlob:EmployeeAsset"]
                                ?? throw new ArgumentNullException("AzureBlob:EmployeeAsset not found");
        }

        public async Task<string> UploadBase64File(string base64File, string fileName)
        {
            if (string.IsNullOrWhiteSpace(base64File))
                throw new ArgumentException("File content is empty.");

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

            if (string.IsNullOrEmpty(mimeType))
            {
                mimeType = GetMimeTypeFromBytes(fileBytes);
            }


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
            var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);

            await containerClient.CreateIfNotExistsAsync(PublicAccessType.None);

            var blobClient = containerClient.GetBlobClient(fileName);

            using var stream = new MemoryStream(fileBytes);
            var headers = new BlobHttpHeaders
            {
                ContentType = mimeType ?? GetContentType(fileName)
            };

            await blobClient.UploadAsync(stream, new BlobUploadOptions { HttpHeaders = headers });

            return blobClient.Uri.ToString();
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
    }
}
