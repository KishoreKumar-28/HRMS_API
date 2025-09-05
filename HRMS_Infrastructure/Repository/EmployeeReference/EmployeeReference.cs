using HRMS_Domain.Context;
using HRMS_Infrastructure.Interfaces.EmployeeReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.EmployeeReference
{
    public class EmployeeReference : IEmployeeReference
    {
        private readonly HRMSDbContext _context;

        public EmployeeReference(HRMSDbContext context)
        {
            _context = context;
        }

    }
}
