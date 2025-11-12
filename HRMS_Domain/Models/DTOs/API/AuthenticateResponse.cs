using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.API
{
    public class AuthenticateResponse
    {
        public int code { get; set; }
        public long timestamp { get; set; }
        public string access_token { get; set; }
        public Data data { get; set; }
        public string transaction_id { get; set; }
    }

    public class GenerateOTPRequest
    {
        public string entity { get; set; }
        public string aadhaar_number { get; set; }
        public string consent { get; set; }
        public string reason { get; set; }
    }

    public class Data
    {
        public string access_token { get; set; }
    }


}
