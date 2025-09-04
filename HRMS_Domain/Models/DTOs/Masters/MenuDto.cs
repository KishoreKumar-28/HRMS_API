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


}
