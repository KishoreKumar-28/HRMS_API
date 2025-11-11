using HRMS_Application.Interfaces.Metadata;
using HRMS_Domain.Models.DTOs.HrMsAppMetadata;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.HrMsAppMetadataRepository;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Metadata
{
    public class HrMsAppMetadataService : IHrMsAppMetadataService
    {
        private readonly IHrMsAppMetadataRepository _repository;

        public HrMsAppMetadataService(IHrMsAppMetadataRepository repository)
        {
            _repository = repository;
        }

        //public async Task<IEnumerable<HrMsAppMetadataResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
        //{
        //    var items = await _repository.GetAllAsync(cancellationToken);
        //    return items.Select(x => new HrMsAppMetadataResponseDto
        //    {
        //        Id = x.Id,
        //        VersionCode = x.Versioncode,
        //        VersionName = x.Versionname,
        //        AppLink = x.Applink,
        //        Os = x.Os,
        //        CreatedAt = x.Createdat
        //    });
        //}

        //public async Task<HrMsAppMetadataResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        //{
        //    var entity = await _repository.GetByIdAsync(id, cancellationToken);
        //    if (entity == null) return null;

        //    return new HrMsAppMetadataResponseDto
        //    {
        //        Id = entity.Id,
        //        VersionCode = entity.Versioncode,
        //        VersionName = entity.Versionname,
        //        AppLink = entity.Applink,
        //        Os = entity.Os,
        //        CreatedAt = entity.Createdat
        //    };
        //}

        //public async Task<HrMsAppMetadataResponseDto> CreateAsync(HrMsAppMetadataRequestDto dto, CancellationToken cancellationToken = default)
        //{
        //    var entity = new HrMsAppMetadatum
        //    {
        //        Versioncode = dto.VersionCode,
        //        Versionname = dto.VersionName,
        //        Applink = dto.AppLink,
        //        Os = dto.Os,
        //        Createdat = DateTime.UtcNow
        //    };

        //    await _repository.AddAsync(entity, cancellationToken);

        //    return new HrMsAppMetadataResponseDto
        //    {
        //        Id = entity.Id,
        //        VersionCode = entity.Versioncode,
        //        VersionName = entity.Versionname,
        //        AppLink = entity.Applink,
        //        Os = entity.Os,
        //        CreatedAt = entity.Createdat
        //    };
        //}

        //public async Task<HrMsAppMetadataResponseDto> UpdateAsync(int id, HrMsAppMetadataRequestDto dto, CancellationToken cancellationToken = default)
        //{
        //    var existing = await _repository.GetByIdAsync(id, cancellationToken)
        //                  ?? throw new KeyNotFoundException("Metadata record not found.");

        //    existing.Versioncode = dto.VersionCode;
        //    existing.Versionname = dto.VersionName;
        //    existing.Applink = dto.AppLink;
        //    existing.Os = dto.Os;

        //    await _repository.UpdateAsync(existing, cancellationToken);

        //    return new HrMsAppMetadataResponseDto
        //    {
        //        Id = existing.Id,
        //        VersionCode = existing.Versioncode,
        //        VersionName = existing.Versionname,
        //        AppLink = existing.Applink,
        //        Os = existing.Os,
        //        CreatedAt = existing.Createdat
        //    };
        //}

        //public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        //{
        //    await _repository.DeleteAsync(id, cancellationToken);
        //}
    }
}
