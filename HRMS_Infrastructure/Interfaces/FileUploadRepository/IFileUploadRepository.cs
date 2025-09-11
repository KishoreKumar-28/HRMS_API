using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.FileUploadRepository
{
    public interface IFileUploadRepository
    {
        Task<string> UploadBase64File(string base64File, string fileName);
    }
}
