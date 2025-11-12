
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.API.GenerateOTP
{
    public class AadhaarOtpRequest
    {
        [JsonPropertyName("@entity")]
        public string Entity { get; set; } = string.Empty;

        [JsonPropertyName("aadhaar_number")]
        public string AadhaarNumber { get; set; } = string.Empty;

        [JsonPropertyName("consent")]
        public string Consent { get; set; } = "y";

        [JsonPropertyName("reason")]
        public string Reason { get; set; } = "KYC";
    }
    public class OTPResponse
    {
        public int code { get; set; }
        public long timestamp { get; set; }
        public Data data { get; set; }
        public string transaction_id { get; set; }
    }

    public class Data
    {
        public string entity { get; set; }
        public int reference_id { get; set; }
        public string message { get; set; }
    }
}
