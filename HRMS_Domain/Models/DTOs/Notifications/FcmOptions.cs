using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Notifications
{
    public sealed class FcmOptions
    {
        public bool Enabled { get; set; } = true;
        public bool DryRun { get; set; } = false;
    }
}
