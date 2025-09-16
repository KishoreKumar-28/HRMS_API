using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Masters
{
    public class MasterMetaDto
    {
        public short MasterId { get; set; }
        public string MasterName { get; set; } = null!;
        public string ColumnName { get; set; } = null!;
        public string ColumnId { get; set; } = null!;
        public string EndpointName { get; set; } = null!;
        public bool IsActive { get; set; }
    }
    public class MasterMetaInDto
    {
        public string MasterName { get; set; } = null!;
        public string? ColumnName { get; set; }
        public string? ColumnId{ get; set; }
        public string? EndpointName { get; set; }
    }

}
