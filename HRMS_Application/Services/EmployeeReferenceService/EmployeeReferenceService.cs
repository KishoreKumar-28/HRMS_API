using HRMS_Application.Interfaces.EmployeeReferenceService;
using HRMS_Domain.Models.DTOs.EmployeeReference;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.EmployeeReferenceRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.EmployeeReferenceService
{
    public class EmployeeReferenceService : IEmployeeReferenceService
    {
        private readonly IEmployeeReferenceRepository _repo;

        public EmployeeReferenceService(IEmployeeReferenceRepository repo)
        {
            _repo = repo;
        }

        public async Task AddEmployeeReference(EmployeeReferenceDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if(dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "EmployeeReferenceDto cannot be null");
            }
            await _repo.AddEmployeeReference(dto, userId, cancellationToken);
        }

        public async Task DeleteEmployeeReference(int referenceId, int userId, CancellationToken cancellationToken = default)
        {
            if(referenceId <= 0)
            {
                throw new ArgumentException("ReferenceId must be greater than zero", nameof(referenceId));
            }
            await _repo.DeleteEmployeeReference(referenceId, userId, cancellationToken);
        }

        // HR use
        public async Task<IEnumerable<EmployeeReference>> GetEmployeeReferenceByStatus(int? referenceId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            if(statusId <= 0)
            {
                throw new ArgumentException("StatusId must be greater than zero", nameof(statusId));
            }
            return await _repo.GetEmployeeReferenceByStatus(referenceId, statusId, userId, cancellationToken);
        }

        public async Task<IEnumerable<EmployeeReferenceGetDto>> GetEmployeeReferences(int userId, int? referenceId = null, CancellationToken cancellationToken = default)
        {
            return await _repo.GetEmployeeReferences(userId, referenceId, cancellationToken);
        }

        public async Task UpdateEmployeeReference(EmployeeReferenceDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "EmployeeReferenceDto cannot be null");
            }
            await _repo.UpdateEmployeeReference(dto, userId, cancellationToken);
        }

        // HR use
        public async Task UpdateEmployeeReferenceStatus(int referenceId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            if(referenceId <= 0)
            {
                throw new ArgumentException("ReferenceId must be greater than zero", nameof(referenceId));
            }
            if (statusId <= 0)
            {
                throw new ArgumentException("StatusId must be greater than zero", nameof(statusId));
            }
            await _repo.UpdateEmployeeReferenceStatus(referenceId, statusId, userId, cancellationToken);
        }       
    }
}
