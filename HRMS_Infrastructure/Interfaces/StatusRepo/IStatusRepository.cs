using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.StatusRepo
{
    public interface IStatusRepository
    {
        Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken);
    }
}
