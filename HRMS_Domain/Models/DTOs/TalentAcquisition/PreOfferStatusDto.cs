using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.TalentAcquisition
{
    public class GenerateOfferRequest
    {
        /// <summary>Candidate Id to generate offer for.</summary>
        public int CandidateId { get; set; }

        /// <summary>Company Id to select template.</summary>
        public Guid CompanyId { get; set; }

        /// <summary>Branch Id to select template.</summary>
        public short BranchId { get; set; }

        /// <summary>Optional destination container/folder in blob storage.</summary>
       
    }

    public class GenerateOfferResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? OfferLetterUrl { get; set; }
    }

}
