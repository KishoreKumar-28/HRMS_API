using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.HrMsAppMetadata
{
    public class HrMsAppMetadataRequestDto
    {
        [Required]
        public decimal VersionCode { get; set; }

        [Required]
        [StringLength(100)]
        public string VersionName { get; set; } = null!;

        [Required]
        [StringLength(200)]
        public string AppLink { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string Os { get; set; } = null!;
    }

    public class HrMsAppMetadataResponseDto
    {
        public int Id { get; set; }
        public decimal VersionCode { get; set; }
        public string VersionName { get; set; } = null!;
        public string AppLink { get; set; } = null!;
        public string Os { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
    }
}
