using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Menu
{
    public int MenuId { get; set; }

    public string MenuName { get; set; } = null!;

    public string? Path { get; set; }

    public int? MenuParentId { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public bool IsActive { get; set; }

    public long? ReasonId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<Menu> InverseMenuParent { get; set; } = new List<Menu>();

    public virtual Menu? MenuParent { get; set; }

    public virtual ICollection<MenuTransaction> MenuTransactions { get; set; } = new List<MenuTransaction>();
}
