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

        public async Task<string> UploadBase64File(string base64File, string fileName)
        {
            if(base64File == null || fileName == null)
            {
                throw new ArgumentNullException("File content or file name is null.");
            }
            return await _repository.UploadBase64File(base64File, fileName);
        }
    }
}
