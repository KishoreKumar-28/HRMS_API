using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.TalentAcquisition
{
    public interface ITalentAcquisitionCountRepo
    {
        Task<int> GetInterviewPendingCountAsync(int userId, CancellationToken ct);
        Task<int> GetMRFPendingCountAsync(int userId, CancellationToken ct);
    }
}
