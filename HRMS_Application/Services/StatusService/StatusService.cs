using HRMS_Application.Interfaces.StatusService;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.StatusService
{
    public class StatusService:IStatusService
    {
        private readonly IStatusRepository _statusRepository;
        public StatusService(IStatusRepository statusRepository)
        {
            _statusRepository = statusRepository;
        }
        public Task<List<Status>> GetActiveStatusesAsync(CancellationToken cancellationToken = default)
        {
            return _statusRepository.GetActiveStatusesAsync(cancellationToken);
        }
    }
}
