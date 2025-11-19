 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Intervals
{
    public class MonthlyBillableVsNonBillableDto
    {
        public string Month { get; set; }
        public int BillableCount { get; set; }
        public double BillableRatio { get; set; }
        public int NonBillableCount { get; set; }
        public double NonBillableRatio { get; set; }
    }

    public class IntervalsDashboardDto
    {
        public int ActiveProjects { get; set; }
        public int BillableCount { get; set; }
        public int NonBillableCount { get; set; }
        public int ActiveClients { get; set; }
        public int BillableUsers { get; set; }
        public int NonBillableUsers { get; set; }
        public List<MonthlyBillableVsNonBillableDto> MonthlyBillableVsNonBillable { get; set; }
    }




}
