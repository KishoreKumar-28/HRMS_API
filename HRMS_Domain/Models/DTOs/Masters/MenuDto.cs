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
    public class MenuTransactionRequestDto
    {
        public Guid CompanyId { get; set; }
        public List<MenuTransactionInDto> MenuTransactions { get; set; } = new();
    }
    public class MenuTransactionInDto
    {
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

    public class MenuDtos
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; }
        public string? Path { get; set; }
        public List<MenuDtos> Children { get; set; } = new();
    }

    public class RoleMenuResponseDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public List<MenuDtos> Menus { get; set; } = new();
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
