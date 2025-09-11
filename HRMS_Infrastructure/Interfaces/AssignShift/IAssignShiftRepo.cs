using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.DTOs.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.AssignShift
{
    public interface IAssignShiftRepo
    {
        Task AddAssignShift(AssignShiftDto dto, int userId, CancellationToken cancellationToken = default);

        Task UpdateAssignShift(UpdateAssignShiftDto dto, int userId, CancellationToken cancellationToken = default);

        Task<IEnumerable<AssignShiftDto>> GetAssignShifts(int? assignShiftId = null, CancellationToken cancellationToken = default);

        Task DeleteAssignShift(int assignShiftId, int userId, CancellationToken cancellationToken = default);
    }
}
