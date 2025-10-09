using HRMS_Application.Interfaces.FileUploadService;
using HRMS_Infrastructure.Interfaces.FileUploadRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.FileUploadService
{
    public class FileUploadService : IFileUploadService
    {
        private readonly IFileUploadRepository _repository;
        public FileUploadService(IFileUploadRepository repository)
        {
            _repository = repository;
        }

        public async Task<string> UploadBase64File(string base64File, string fileName, string containerName)
        {
            if(base64File == null || fileName == null || containerName == null)
            {
                throw new ArgumentNullException("File content, file name or containername is null.");
            }
            return await _repository.UploadBase64File(base64File, fileName, containerName);
        }

        public async Task<List<string>> GetAllFilesInContainer(string containerName)
        {
            if (string.IsNullOrWhiteSpace(containerName))
            {
                throw new ArgumentNullException("Container name is required.");
            }

            return await _repository.GetAllFilesInContainer(containerName);
        }

        public async Task<List<string>> GetAllContainers()
        {
            return await _repository.GetAllContainers();
        }

    }
}
