using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement
{
    public  interface IProfileCompletionService
    {
        Task<object> GetProfileCompletionDetailsAsync(int userId, CancellationToken ct = default);
    }
}
