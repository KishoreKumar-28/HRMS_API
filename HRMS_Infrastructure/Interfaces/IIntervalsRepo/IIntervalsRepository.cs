using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.IIntervalsRepo
{
    public interface IIntervalsRepository
    {
        Task<string?> GetDecodedTokenAsync(Guid companyId, short branchId);
    }
}
