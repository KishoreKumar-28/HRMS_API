using HRMS_Domain.Context;
using HRMS_Infrastructure.Interfaces.KnowledgeBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.KnowledgeBase
{
    public class KnowledgeBaseRepo
    {
        private readonly HRMSDbContext _context;
        public KnowledgeBaseRepo(HRMSDbContext context) 
        {
            _context = context;
        }

        
    }
}
