using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.TalentAcquisition
{
       public class EmployeePreOfferDocumentDto
        {
            public int EmployeeDocumentId { get; set; } // optional for Create
         
            public int DocumentTypeId { get; set; }     // required
            public string? DocumentTypeName { get; set; } // for display purposes
            public string? FilePath { get; set; }       // URL or storage path
            public int? ApproverStatusId { get; set; }
            public string? ApproverStatusName { get; set; }// Pending / Provided / Approved etc.
        public int? CreatedBy { get; set; }         // optional, auto-filled
            public int? EditedBy { get; set; }          // optional, auto-filled
            public DateTime? CreatedAt { get; set; }    // optional, auto-filled
            public DateTime? EditedAt { get; set; }     // optional, auto-filled
            public bool? IsActive { get; set; }         // optional, default true
        }
    public class EmployeePreOfferInDocumentDto
    {
      
        
        public int DocumentTypeId { get; set; }    
        public string? FilePath { get; set; }       
       
     
    }
    public class EmployeePreOfferUpdateDocumentDto
    {
        public int EmployeeDocumentId { get; set; }
       
        public int DocumentTypeId { get; set; }
        public string? FilePath { get; set; }


    }
}
