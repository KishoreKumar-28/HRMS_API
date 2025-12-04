using HRMS_Domain.Context;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserOnboarding
{
    public class UserOnboardDataRepo: IUserOnboardDataRepo
    {
        private readonly HRMSDbContext _dbContext;
        public UserOnboardDataRepo(HRMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

    }
}
