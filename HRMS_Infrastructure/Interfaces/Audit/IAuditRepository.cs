using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Audit
{
    public interface IAuditRepository
    {
        /// <summary>
        /// Serializes old/new objects and writes a row into Reason table.
        /// </summary>
        Task AddAsync(
            string tableName,
            string recordId,
            object? oldValue,
            object? newValue,
            string reasonText,
            int editedBy,
            CancellationToken ct = default);
    }
}
