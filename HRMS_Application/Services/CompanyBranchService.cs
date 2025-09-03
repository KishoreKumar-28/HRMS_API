using HRMS_Application.Interfaces;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.ICompanyBranchRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services
{
    public class CompanyBranchService : ICompanyBranchService
    {
        private readonly ICompanyBranchRepository _repository;

        public CompanyBranchService(ICompanyBranchRepository repository)
        {
            _repository = repository;
        }

        public async Task AddBranch(short companyId, string branchName)
        {
            if(companyId <= 0 || String.IsNullOrEmpty(branchName))
            {
                throw new ArgumentException("Invalid branch data.");
            }

            await _repository.AddBranch(companyId, branchName);
        }

        public async Task DeleteBranch(short branchId)
        {
            await _repository.DeleteBranch(branchId);
        }

        public async Task<IEnumerable<Branch>> GetBranches(short? companyId = null, short? branchId = null)
        {
            return await _repository.GetBranches(companyId, branchId);
        }

        public async Task UpdateBranch(short branchId, short companyId, string branchName)
        {
            if(branchId <= 0 || companyId <= 0 || String.IsNullOrEmpty(branchName))
            {
                throw new ArgumentException("Invalid branch data.");
            }

            await _repository.UpdateBranch(branchId, companyId, branchName);
        }
    }
}
