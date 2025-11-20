using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.AadharApproval
{
    public interface IAadharApproval
    {
        Task<IdentificationDetail?> CheckAadharExists(string aadharNumber, Guid companyId, CancellationToken ct = default);
    }
}
