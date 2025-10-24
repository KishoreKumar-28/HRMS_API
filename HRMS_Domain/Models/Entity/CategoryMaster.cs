using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class CategoryMaster
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? UpdatedByNavigation { get; set; }
}
