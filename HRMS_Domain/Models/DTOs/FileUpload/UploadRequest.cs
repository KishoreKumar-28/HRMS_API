using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.FileUpload
{
    public class UploadRequest
    {
        public string Base64File { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;

        public string ContainerName { get; set; } = string.Empty;
    }

    public class Uploads
    {
        public string? CompanyName { get; set; }
        public string? BranchName { get; set; }
        public string Base64File { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FolderName { get; set; } = string.Empty;
    }

    public class FileUploadResponseDto
    {
        public string Message { get; set; }
        public string FileUrl { get; set; } 
        public string BlobPath { get; set; } 
    }
}
