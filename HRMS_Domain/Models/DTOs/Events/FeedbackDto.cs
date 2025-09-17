using System;

namespace HRMS_Domain.Models.DTOs.Events
{
    public class FeedbackDto
    {
        public int FeedbackId { get; set; }  
        public int EventId { get; set; }
        public int UserId { get; set; }
        public Guid CompanyId { get; set; }
        public int BranchId { get; set; }
        public string? Comments { get; set; }
        public DateTime CreatedAt { get; set; }  
    }

}
