using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Biometric
{
    public sealed class BiometricContext
    {
        public string ConnectionString { get; init; } = null!;
        public string TablePattern { get; init; } = null!;
        public string UserColumnName { get; init; } = null!;
        public string DateTimeColumnName { get; init; } = null!;
        public string? DirectionColumnName { get; init; }
    }
}
