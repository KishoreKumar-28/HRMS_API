using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Auth
{
    public sealed class PasswordResetOptions
    {
        public string BaseUrl { get; set; } = null!;
        public string ResetPath { get; set; } = "/reset-password";
        public int ExpiryHours { get; set; } = 1;
    }
}
