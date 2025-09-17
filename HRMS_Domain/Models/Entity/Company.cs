using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Company
{
    public Guid CompanyId { get; set; }

    public string Name { get; set; } = null!;

    public bool? IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<AttendancePolicy> AttendancePolicies { get; set; } = new List<AttendancePolicy>();

    public virtual ICollection<BranchAddress> BranchAddresses { get; set; } = new List<BranchAddress>();

    public virtual ICollection<Branch> Branches { get; set; } = new List<Branch>();

    public virtual User? CreatedByNavigation { get; set; }

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    public virtual ICollection<Designation> Designations { get; set; } = new List<Designation>();

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<EventAttendee> EventAttendees { get; set; } = new List<EventAttendee>();

    public virtual ICollection<EventPost> EventPosts { get; set; } = new List<EventPost>();

    public virtual ICollection<EventType> EventTypes { get; set; } = new List<EventType>();

    public virtual ICollection<Event> Events { get; set; } = new List<Event>();

    public virtual ICollection<Holiday> Holidays { get; set; } = new List<Holiday>();

    public virtual ICollection<PasswordResetToken> PasswordResetTokens { get; set; } = new List<PasswordResetToken>();

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();

    public virtual ICollection<Team> Teams { get; set; } = new List<Team>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
