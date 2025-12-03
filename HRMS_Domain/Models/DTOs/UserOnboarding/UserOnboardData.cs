using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    public class UserOnboardData
    {
    }

    public class  UpcomingJoiningCandidate
    {
        public string CandidateName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string MRFId { get; set; } = string.Empty;
        public DateTime JoiningDate { get; set; }
        public DateTime OfferReleaseDate { get; set; }
    }
}
