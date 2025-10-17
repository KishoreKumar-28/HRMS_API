using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    /// <summary>
    /// Data Transfer Object representing a leave policy, including rules, limits, and eligibility criteria for leave types.
    /// </summary>
    public class LeavePolicyDto
    {
        /// <summary>Unique identifier for the leave policy.</summary>
        public long LeavePolicyId { get; set;
