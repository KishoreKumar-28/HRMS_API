using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.TalentAcquisition
{
       public class EmployeePreOfferDocumentDto
        {
            public int EmployeeDocumentId { get; set; } 
            public int DocumentTypeId { get; set; }    
            public string? DocumentTypeName { get; set; } 
            public string? FilePath { get; set; }     
            public int? ApproverStatusId { get; set; }
            public string? ApproverStatusName { get; set; }
            public int CreatedBy { get; set; }         
            public int? EditedBy { get; set; }        
            public DateTime CreatedAt { get; set; }   
            public DateTime? EditedAt { get; set; }     
            public bool IsActive { get; set; }       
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
