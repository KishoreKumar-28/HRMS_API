using HRMS_Domain.Models.DTOs.Intervals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.IIntervals
{
    public interface IIntervalsService
    {
        Task<IntervalsDashboardDto> GetDashboardSummaryAsync(Guid companyId, short branchId);
    }
}
