 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Intervals
{
    //public class IntervalsDashboardDto
    //{
    //    public int ActiveProjects { get; set; }
    //    public int ActiveClients { get; set; }
    //    public int TotalProjectUsers { get; set; }
    //    public int BillableCount { get; set; }
    //    public int NonBillableCount { get; set; }
    //}

    public class IntervalsDashboardDto
    {
        // Projects
        public int ActiveProjects { get; set; }
        public int BillableProjects { get; set; }
        public int NonBillableProjects { get; set; }

        // Clients
        public int ActiveClients { get; set; }

        // Resources
        public int ResourcesInProjects { get; set; }
        public int BillableResources { get; set; }
        public int NonBillableResources { get; set; }

        // Per Month Summary (Jan–Dec)
        public Dictionary<string, MonthlySummaryDto> PerMonthResourceSummary { get; set; }
     = new();

    }


    public class MonthlySummaryDto
        {
            public string Month { get; set; } = string.Empty;
            public int BillableCount { get; set; }
            public int NonBillableCount { get; set; }
            public int BillableRatio { get; set; }
            public int NonBillableRatio { get; set; }
        }

}
