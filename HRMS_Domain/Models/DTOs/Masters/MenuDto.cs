using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Masters
{
    public class MenuDto
    {
        public string MenuName { get; set; } = string.Empty;
        public string? Path { get; set; }
        public int? ParentId { get; set; }
    }
    public class GetMenuDto
    {

        public int MenuId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public string? Path { get; set; }
        public int? MenuParentId { get; set; }
        public List<GetMenuDto>? Children { get; set; }
    }
    public class MenuTransactionInDto
    {
        public short RoleId { get; set; }
        public List<int> MenuIds { get; set; } = new();
    }
    public class UpdateMenuTransactionInDto
    {
      public long? MenuTransactionId { get; set; }
        public short RoleId { get; set; }
        public List<int> MenuIds { get; set; } = new();
    }
    public class MenuTransactionResponseDto
    {
       
        public short? RoleId { get; set; }
        public List<GetMenusDto> Menus { get; set; } = new();
    }

    public class GetMenusDto
    {
        public long MenuTransactionId { get; set; }
        public int MenuId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public string? Path { get; set; }
    }

    public class MenuTransactionDto
    {
        public short RoleId { get; set; }
        public List<MenuPermissionDto> Menus { get; set; } = new();
    }

    public class MenuPermissionDto
    {
        public int Id { get; set; }
        public List<string> Actions { get; set; } = new();
    }

    public class MenuTransactionDtos
    {
        public long MenuTransactionId { get; set; }
        public short? RoleId { get; set; }
        public List<MenuPermissionDto> Menus { get; set; } = new();
        public bool? IsActive { get; set; }
    }
    public class MenusDto
    {
        public int MenuId { get; set; }           // For GET responses
        public string MenuName { get; set; } = null!;
        public string? Path { get; set; }
        public int? ParentId { get; set; }        // Parent menu reference
        public bool IsActive { get; set; }        // Helps in filtering active menus
    }
}
