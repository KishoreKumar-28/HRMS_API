using HRMS_Domain.Models.DTOs.FileUpload;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.FileUploadRepository
{
    public interface IFileUploadRepository
    {
        Task<string> UploadBase64File(string base64File, string fileName, string containerName);
        Task<List<string>> GetAllFilesInContainer(string containerName);
        Task<List<string>> GetAllContainers();

        Task<string> UploadBase64FileAsync(
  string base64File,
  string fileName,
  string companyName,
  string branchName,
  string empCode,
  string folderName);

        Task<FileUploadResponseDto> UploadBase64File(
            string base64File,
            string fileName,
            string companyName,
            string branchName,
            string empCode,
            string folderName);

        Task<bool> DeleteContainerAsync(string containerName);
        Task<bool> CreateContainerAsync(string containerName);

    }
}
