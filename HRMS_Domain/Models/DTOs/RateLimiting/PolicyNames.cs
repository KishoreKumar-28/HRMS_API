using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.RateLimiting
{
    public static class PolicyNames
    {
        public const string FixedPerUserOrIp = "fixed-per-user-ip";
        public const string TokenBucketPerUserOrIp = "token-per-user-ip";
        public const string SlidingPerIp = "sliding-per-ip";
        public const string ConcurrencyHeavy = "concurrency-heavy";
    }
}
