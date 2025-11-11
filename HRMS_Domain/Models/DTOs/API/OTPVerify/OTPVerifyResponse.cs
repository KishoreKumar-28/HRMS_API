using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.API.OTPVerify
{
    public class AadhaarOtpVerifyRequest
    {
        [JsonPropertyName("@entity")]
        public string Entity { get; set; } = string.Empty;

        [JsonPropertyName("reference_id")]
        public string ReferenceId { get; set; } = string.Empty;

        [JsonPropertyName("otp")]
        public string OTP { get; set; } = string.Empty;


    }
    public class OTPVerifyResponse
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
        public string status { get; set; }
        public string message { get; set; }
        public string care_of { get; set; }
        public string full_address { get; set; }
        public string date_of_birth { get; set; }
        public string email_hash { get; set; }
        public string gender { get; set; }
        public string name { get; set; }
        public Address address { get; set; }
        public int year_of_birth { get; set; }
        public string mobile_hash { get; set; }
        public string photo { get; set; }
        public string share_code { get; set; }
    }

    public class Address
    {
        public string entity { get; set; }
        public string country { get; set; }
        public string district { get; set; }
        public string house { get; set; }
        public string landmark { get; set; }
        public int pincode { get; set; }
        public string post_office { get; set; }
        public string state { get; set; }
        public string street { get; set; }
        public string subdistrict { get; set; }
        public string vtc { get; set; }
    }

}
