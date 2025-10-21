using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Notifications
{
    public sealed class FirebaseOptions
    {
        public string ProjectId { get; set; } = "";
        public bool UseBase64JsonFromEnv { get; set; }
        public string? EnvVarName { get; set; }
        public bool UseGoogleApplicationCredentials { get; set; }
        public string? CredentialsPath { get; set; }
    }
}
