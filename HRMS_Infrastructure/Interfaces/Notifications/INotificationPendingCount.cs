using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Notifications
{
    public interface INotificationPendingCount
    {
        Task<int> GetPendingAttendanceRegularizationCount(int reportingToId, CancellationToken cancellationToken = default);
    }
}
