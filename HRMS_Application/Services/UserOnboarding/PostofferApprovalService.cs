using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using HRMS_Infrastructure.Repository.UserOnboarding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserOnboarding
{
    public class PostofferApprovalService : IPostofferApprovalService
    {
        private readonly IPostofferApproval _repo;
        private readonly IAuditRepository _auditRepository;
        private readonly CurrentUserAccessor _currentUser;
        private readonly IUserManagement _userManagement;
        private readonly IEmailSender _emailSender;
        private readonly PasswordResetOptions _resetOpt;
        private readonly IStatusRepository _statusRepository;
        private readonly IDocumentTypeMaster _documentTypeMasterRepo;
        public PostofferApprovalService(
            IPostofferApproval repo,
            IAuditRepository auditRepository,
            CurrentUserAccessor currentUser,
            IUserManagement userManagement,
            IEmailSender emailSender, IOptions<PasswordResetOptions> resetOpt, IStatusRepository statusRepository, IDocumentTypeMaster documentTypeMasterRepo)
        {
            _repo = repo;
            _auditRepository = auditRepository;
            _currentUser = currentUser;
            _userManagement = userManagement;
            _emailSender = emailSender;
            _resetOpt = resetOpt.Value;
            _statusRepository = statusRepository;
            _documentTypeMasterRepo = documentTypeMasterRepo;
        }

        #region Create

        public async Task<long> CreatePostofferApprovalAsync(PostofferApproval entity, CancellationToken ct)
        {
            if (entity == null)
                throw new System.ArgumentNullException(nameof(entity));

            if (entity.PostofferEmpDocId <= 0)
                throw new System.ArgumentException("PostofferEmpDocId is required.", nameof(entity.PostofferEmpDocId));

            entity.CreatedBy = _currentUser.UserIdInt();
            entity.CreatedAt = System.DateTime.UtcNow;
            entity.IsActive = true;

            var id = await _repo.AddAsync(entity, ct);

            // audit
            var auditId = await _auditRepository.AddAsync(
                nameof(PostofferApproval),
                id.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditApprovalObject(entity)),
                "Created new Postoffer Approval",
                _currentUser.UserIdInt(),
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);


            return id;
        }

        #endregion

        #region Update

        public async Task UpdatePostofferApprovalAsync(PostofferApproval entity, CancellationToken ct)
        {
            if (entity == null)
                throw new System.ArgumentNullException(nameof(entity));

            if (entity.PostofferEmpDocId <= 0)
                throw new System.ArgumentException("PostofferEmpDocId is required.", nameof(entity.PostofferEmpDocId));

            var existing = await _repo.GetByEmpDocIdAsync(entity.PostofferEmpDocId, ct)
                ?? throw new KeyNotFoundException($"PostofferApproval ID {entity.PostofferApprovalId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(ToAuditApprovalObject(existing));

            // apply changes - keep only fields you allow to change
            //existing.ApprovalStatusId = entity.ApprovalStatusId;
            //existing.ApprovalDate = entity.ApprovalDate;
            existing.StatusId = entity.StatusId;
            existing.StatusDate = DateTime.UtcNow;
            existing.EditedBy = _currentUser.UserIdInt();
            existing.EditedAt = System.DateTime.UtcNow;
            existing.IsActive = true;
            existing.Comments = entity.Comments;
            await _repo.UpdateAsync(existing, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PostofferApproval),
                existing.PostofferApprovalId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(ToAuditApprovalObject(existing)),
                "Updated Postoffer Approval",
                _currentUser.UserIdInt(),
                ct);

            existing.ReasonId = auditId;
            await _repo.UpdateAsync(existing, ct);


        }
        public async Task<bool> UpadatePostofferApprovalBulkAsync(PostofferApprovalUpdateDto dto, CancellationToken ct)
        {
            if (dto == null)
                throw new ArgumentException("The list of PostofferEmployeeDocument DTOs cannot be null or empty.", nameof(dto));
            if (string.IsNullOrWhiteSpace(dto.Type))
                throw new ArgumentException("Document classification type is required to update the content.", nameof(dto.Type));
            foreach (var id in dto.PostofferEmpDocIds)
            {
                PostofferApproval entity = new PostofferApproval
                {
                    PostofferEmpDocId = id,
                    StatusId = dto.StatusId,
                    Comments = dto.Comments
                };
                await UpdatePostofferApprovalAsync(entity, ct);
            }
            ////  var dto = dtos.First();
            //var tempUsers = await _userManagement.GetUserListAsync(null, null, dto.UserId, null, null, null, null, true, ct);
            //var tempUser = tempUsers.FirstOrDefault();
            //if (tempUser == null)
            //    throw new Exception("User not found for sending notification email.");
            //var status = await _statusRepository.GetStatusById(dto.StatusId, ct);
            //var hrUsers = await _userManagement.GetByIdAsync((int)tempUser.CreatedBy, ct);

            //if (status == null || hrUsers == null)
            //    throw new Exception("Status or HR user not found for sending notification email.");
            //string PostofferDocUrl = $"{_resetOpt.BaseUrl}login?tempUser=true&tempRedirectUrl=/temp/pre-joining-documents";
            //string postOfferDocUrl = $"{_resetOpt.BaseUrl}login?offerRedirect=/profile/my-profile-view/my-document?section=post-offer";
            //string url = dto.Type.ToLower() == DocumentTypeConstants.Postoffer ? PostofferDocUrl : postOfferDocUrl;
            //if (status.StatusAction == StatusConstants.Rejected)
            //{
            //    if (tempUser != null)
            //    {
            //        var emailBody = EmailTemplates.BuildEmployeeDocumentStatusEmail(
            //          tempUser.UserName, tempUser.EmployeeCode, status.StatusAction, dto.Comments, hrUsers.UserName, url
            //          );

            //        await _emailSender.SendEmailAsync(tempUser.Email, "HRMS Document Status Update", emailBody, ct);
            //    }
            //}
            //else if (status.StatusAction == StatusConstants.Approved)
            //{
            //    var allApproved = await _repo.CheckAllEmployeeDocumentPreapprovalStatusApproved(dto.UserId, tempUser.CompanyId, dto.Type, ct);
            //    if (allApproved)
            //    {
            //        if (tempUser != null)
            //        {
            //            var emailBody = EmailTemplates.BuildEmployeeDocumentStatusEmail(
            //              tempUser.UserName, tempUser.EmployeeCode, status.StatusAction, dto.Comments, hrUsers.UserName, url
            //              );
            //            await _emailSender.SendEmailAsync(tempUser.Email, "HRMS Document Status Update", emailBody, ct);
            //        }
            //    }
            //}
            await HandleEmployeeDocumentStatusEmailAsync(dto, ct);

            return true;
        }

        private async Task HandleEmployeeDocumentStatusEmailAsync(
   PostofferApprovalUpdateDto dto,
   CancellationToken ct)
        {
            var tempUser = (await _userManagement.GetTempUserListAsync(
                null, null, dto.UserId, null, null, null, null, true, ct))
                .FirstOrDefault();

            if (tempUser == null)
                throw new Exception("Temporary user not found.");

            var status = await _statusRepository.GetStatusById(dto.StatusId, ct);
            if (status == null)
                throw new Exception("Status not found.");

            if (status.StatusAction == StatusConstants.Approved)
            {
                var allApproved = await _repo.CheckAllEmployeeDocumentPreapprovalStatusApproved(
                    dto.UserId, tempUser.CompanyId, dto.Type, ct);

                if (!allApproved)
                    return; // Don't send mail until all approved
            }

            await SendDocumentStatusEmailAsync(tempUser, status, dto, ct);
        }

        private async Task SendDocumentStatusEmailAsync(
    TempUser tempUser,
    Status status,
    PostofferApprovalUpdateDto dto,
    CancellationToken ct)
        {
            string statusColor = status.StatusAction.ToLower() switch
            {
                "approved" => "#2e7d32",
                "rejected" => "#d32f2f",
                "hold" or "on hold" => "#f9a825",
                _ => "#003459"
            };

            var placeholders = new Dictionary<string, string?>
            {
                ["{hrName}"] = tempUser.CreatedByNavigation?.UserName ?? "",
                ["{employeeName}"] = tempUser.UserName ?? "",
                ["{employeeCode}"] = tempUser.EmployeeCode ?? "",
                ["{status}"] = status.StatusAction ?? "",
                ["{statusColor}"] = statusColor,
                ["{comments}"] = dto.Comments ?? ""
            };

            var template = await _currentUser.GetEmailConfigurationAsync(
                (Guid)tempUser.CompanyId,
                null,
                ModuleConstants.DocumentsUpload,
                ModuleConstants.EmployeeDocumentsStatusUpdate,
                ct);

            if (template == null || string.IsNullOrWhiteSpace(tempUser.Email))
                return;

            string Apply(string text) =>
                placeholders.Aggregate(text ?? "", (t, kv) => t.Replace(kv.Key, kv.Value));

            var subject = Apply(template.Subject);
            var body = Apply(template.Body);
            var toAddr = string.IsNullOrWhiteSpace(template.ToAddress) ? tempUser.Email : template.ToAddress;

            try
            {
                await _emailSender.SendEmail(toAddr, subject, body, toAddr,
                    template.CcAddress, template.BccAddress, template.FromAddress, template.FromName, ct);

                AppLogger.Info($"[Employee Documents Status Update] Email sent to {toAddr} for employee {tempUser.EmployeeCode} – {tempUser.UserName}, Status: {status.StatusAction}");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Employee Documents Status Update] Failed for {tempUser.EmployeeCode}: {ex}");
            }
        }

        #endregion

        #region Deactivate

        public async Task<bool> DeactivatePostofferApprovalAsync(long id, string reason, CancellationToken ct)
        {
            if (id <= 0)
                throw new System.ArgumentException("Invalid PostofferApprovalId.", nameof(id));

            var userId = _currentUser.UserIdInt();
            if (userId <= 0)
                throw new System.ArgumentException("Invalid EditedBy user.");

            var existing = await _repo.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"PostofferApproval ID {id} not found.");

            var oldSnapshot = JsonSerializer.Serialize(ToAuditApprovalObject(existing));

            existing.IsActive = false;
            existing.EditedBy = userId;
            existing.EditedAt = System.DateTime.UtcNow;

            await _repo.UpdateAsync(existing, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PostofferApproval),
                existing.PostofferApprovalId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(ToAuditApprovalObject(existing)),
                string.IsNullOrWhiteSpace(reason) ? "Deactivated Postoffer Approval" : reason,
                userId,
                ct);

            existing.ReasonId = auditId;
            await _repo.UpdateAsync(existing, ct);

            return true;
        }

        #endregion

        #region Get Methods (pass-through / mapping)

        public async Task<List<PostofferApprovalDto>> GetPostofferApprovalsListAsync(
    long? PostofferEmpDocId = null,
    long? PostofferApprovalId = null,
    bool? isActive = null,
    Guid? companyId = null,
    CancellationToken ct = default)
        {
            var entities = await _repo.GetPostofferApprovalsListAsync(PostofferEmpDocId, PostofferApprovalId, isActive, companyId, ct);

            return entities.Select(MapToDto).ToList();
        }

        private static PostofferApprovalDto MapToDto(PostofferApproval e)
        {
            if (e == null) return new PostofferApprovalDto();

            var empDoc = e.PostofferEmpDoc;
            var compDoc = empDoc?.PreofferCompanyDoc;
            var docType = compDoc?.DocumentType;

            return new PostofferApprovalDto
            {
                PostofferApprovalId = e.PostofferApprovalId,
                PostofferEmpDocId = e.PostofferEmpDocId,
                IsRequired = compDoc?.IsRequired ?? false,
                PreofferCompanyDocId = empDoc?.PreofferCompanyDocId ?? 0,
                UserId = empDoc?.UserId ?? 0,
                UserName = empDoc?.User?.UserName ?? string.Empty,
                EmployeeCode = empDoc?.User?.EmployeeCode ?? string.Empty,
                DocStatusId = empDoc?.DocStatusId ?? 0,
                DocStatusName = empDoc?.DocStatus?.StatusAction ?? string.Empty,
                DocumentTypeId = docType?.DocumentTypeId ?? 0,
                DocumentTypeName = docType?.DocumentTypeName ?? string.Empty,
                FilePath = empDoc?.FilePath ?? string.Empty,
                FileName = empDoc?.FileName ?? string.Empty,
                StatusId = (int)e.StatusId,
                StatusName = e.Status?.StatusAction ?? string.Empty,
                //ApprovalStatusId = (int)e.ApprovalStatusId,
                //ApprovalStatusName = e.ApprovalStatus?.StatusAction ?? string.Empty,
                //ApprovalDate = e.ApprovalDate,

                CreatedBy = e.CreatedBy,
                CreatedByName = e.CreatedByNavigation?.UserName,
                CreatedAt = e.CreatedAt,

                EditedBy = e.EditedBy,
                EditedByName = e.EditedByNavigation?.UserName,
                EditedAt = e.EditedAt,

                IsActive = e.IsActive,
                ReasonId = e.ReasonId
            };
        }


        //   public async Task<PagedResult<List<PreofferApprovalAllUsersDto>>> GetPreofferApprovalsAllUsersListAsync(
        //Guid companyId,
        //string type,
        //string? searchText = null,
        //int? pageNo = 1,
        //int? pageSize = 10,
        //string? sortOrder = "asc",
        //CancellationToken ct = default)
        //   {
        //       var entities = await _repo.GetPreofferApprovalsAllAsync(companyId, searchText,ct);

        //       // Group & project
        //       var groupedQuery = entities
        //           .GroupBy(e => new
        //           {
        //               UserId = e.PreofferEmpDoc?.UserId ?? 0
        //               //,
        //               //StatusDate = e.StatusDate.HasValue
        //               //    ? e.StatusDate.Value.Date
        //               //    : DateTime.MinValue.Date
        //           })
        //           .Select(g =>
        //           {
        //               var latestForDay = g
        //                   .OrderByDescending(x => x.StatusDate)
        //                   .First();

        //               return new PreofferApprovalAllUsersDto
        //               {
        //                   MRFId = latestForDay.PreofferEmpDoc?.User?.Candidate?.Mrfid ?? 0,
        //                   UserId = g.Key.UserId,
        //                   Name = latestForDay.PreofferEmpDoc?.User?.Candidate?.CandidateName ?? string.Empty,
        //                   Gender = latestForDay.PreofferEmpDoc?.User?.Gender ?? string.Empty,
        //                   UserName = latestForDay.PreofferEmpDoc?.User?.UserName ?? string.Empty,
        //                   EmployeeCode = latestForDay.PreofferEmpDoc?.User?.EmployeeCode ?? string.Empty,
        //                   DocStatusName= CheckEmployeeDocumentStatus(companyId, g.Key.UserId, type, ct).Result,
        //                   StatusName = CheckEmployeePreApprovalDocumentStatus(companyId, g.Key.UserId, type, ct).Result,
        //                  // StatusDate = g.Key.StatusDate
        //               };
        //           });

        //       // Sorting with sortOrder
        //       bool isDesc = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);

        //       var orderedQuery = isDesc
        //           ? groupedQuery
        //               .OrderByDescending(x => x.UserName)
        //               .ThenByDescending(x => x.StatusDate)
        //           : groupedQuery
        //               .OrderBy(x => x.UserName)
        //               .ThenBy(x => x.StatusDate);

        //       var totalCount = orderedQuery.Count();
        //       // Pagination
        //       int page = pageNo.GetValueOrDefault(1);
        //       int size = pageSize.GetValueOrDefault(10);
        //       if (page <= 0) page = 1;
        //       if (size <= 0) size = 10;

        //       var paged = orderedQuery
        //           .Skip((page - 1) * size)
        //           .Take(size)
        //           .ToList();

        //       return new PagedResult<List<PreofferApprovalAllUsersDto>>
        //       {
        //           Items = (IEnumerable<List<PreofferApprovalAllUsersDto>>)orderedQuery,
        //           TotalCount = totalCount,
        //           PageNo = pageNo,
        //           PageSize = pageSize
        //       };
        //   }
        public async Task<PagedResult<PostofferApprovalAllUsersDto>> GetPostofferApprovalsAllUsersListAsync(
       Guid companyId,
       string type,
       string? searchText = null,
       int? pageNo = 1,
       int? pageSize = 10,
       string? sortOrder = "asc",
       CancellationToken ct = default)
        {
            // fetch source entities
            var entities = await _repo.GetPostofferApprovalsAllAsync(companyId, searchText, ct);

            // Group and materialize each group's items (so we can await inside the projection)
            var groups = entities
                .GroupBy(e => new
                {
                    UserId = e.PostofferEmpDoc?.UserId ?? 0
                    //,
                    //StatusDate = e.StatusDate.HasValue ? e.StatusDate.Value.Date : DateTime.MinValue.Date
                })
                .Select(g => new
                {
                    Key = g.Key,
                    Items = g.ToList()
                })
                .ToList();

            // Build DTO list with awaited status lookups
            var dtoList = new List<PostofferApprovalAllUsersDto>(groups.Count);
            foreach (var g in groups)
            {
                var latestForDay = g.Items
                    .OrderByDescending(x => x.StatusDate)
                    .First();

                // await instead of using .Result
                var docStatus = await CheckEmployeeDocumentStatus(companyId, g.Key.UserId, type, ct);
                var preApprovalStatus = await CheckEmployeePreApprovalDocumentStatus(companyId, g.Key.UserId, type, ct);

                dtoList.Add(new PostofferApprovalAllUsersDto
                {
                    MRFNumber = latestForDay.PostofferEmpDoc?.User?.TempUser?.Candidate?.Mrf?.MrfNumber ?? string.Empty,
                    MRFId = latestForDay.PostofferEmpDoc?.User?.TempUser?.Candidate?.Mrfid ?? 0,
                    UserId = g.Key.UserId,
                    PositionName = latestForDay.PostofferEmpDoc?.User?.TempUser?.Candidate?.Mrf?.PositionName ?? string.Empty,
                    Name = latestForDay.PostofferEmpDoc?.User?.TempUser?.Candidate?.CandidateName ?? string.Empty,
                    Gender = latestForDay.PostofferEmpDoc?.User?.Gender ?? string.Empty,
                    UserName = latestForDay.PostofferEmpDoc?.User?.UserName ?? string.Empty,
                    EmployeeCode = latestForDay.PostofferEmpDoc?.User?.EmployeeCode ?? string.Empty,
                    DocStatusName = docStatus,
                    StatusName = preApprovalStatus,
                    //StatusDate = g.Key.StatusDate
                });
            }

            // Sorting
            bool isDesc = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
            var ordered = isDesc
                ? dtoList.OrderByDescending(x => x.MRFId).ThenByDescending(x => x.UserName)
                : dtoList.OrderBy(x => x.MRFId).ThenBy(x => x.UserName);

            // Pagination
            int page = pageNo.GetValueOrDefault(1);
            int size = pageSize.GetValueOrDefault(10);
            if (page <= 0) page = 1;
            if (size <= 0) size = 10;

            var totalCount = ordered.Count();
            var paged = ordered
                .Skip((page - 1) * size)
                .Take(size)
                .ToList();

            return new PagedResult<PostofferApprovalAllUsersDto>
            {
                Items = paged,
                TotalCount = totalCount,
                PageNo = page,
                PageSize = size
            };
        }

        public async Task<string> CheckEmployeeDocumentStatus(Guid companyId, int userId, string type, CancellationToken ct = default)
        {
            string status = StatusConstants.Pending;
            var TotalCompanyDocs = await _repo.GetPreofferCompanyDocumentCount(companyId, type, ct);
            var TotalEmployeeDocs = await _repo.GetPostofferEmployeeDocumentCount(companyId, type, userId, ct);
            if (TotalCompanyDocs > 0 && TotalEmployeeDocs > 0)
            {
                if (TotalCompanyDocs == TotalEmployeeDocs)
                {
                    if (await _repo.CheckAllEmployeeDocumentStatusProvided(userId, companyId, type, ct))
                        status = StatusConstants.Provided;
                    else if (await _repo.CheckAllEmployeeDocumentStatusApproved(userId, companyId, type, ct))
                        status = StatusConstants.Approved;
                }
            }
            return status;
        }
        public async Task<string> CheckEmployeePreApprovalDocumentStatus(Guid companyId, int userId, string type, CancellationToken ct = default)
        {
            string status = StatusConstants.Pending;
            var TotalCompanyDocs = await _repo.GetPreofferCompanyDocumentCount(companyId, type, ct);
            var TotalEmployeeDocs = await _repo.GetPostofferEmployeeDocumentCount(companyId, type, userId, ct);
            if (TotalCompanyDocs > 0 && TotalEmployeeDocs > 0)
            {
                if (TotalCompanyDocs == TotalEmployeeDocs)
                {
                    if (await _repo.CheckAnyEmployeeDocumentPreapprovalStatusRejected(userId, companyId, type, ct))
                        status = StatusConstants.Rejected;
                    else if (await _repo.CheckAllEmployeeDocumentPreapprovalStatusApproved(userId, companyId, type, ct))
                        status = StatusConstants.Approved;
                }
            }
            return status;
        }

        public async Task<List<PostofferDocApptovalGetDto>> GetPostofferApprovalUserAsync(int userId, string type, CancellationToken ct = default)
        {
            if (userId <= 0)
                throw new ArgumentException("UserId must have positive values.", nameof(userId));

            var user = await _userManagement.GetByIdAsync(userId, ct);
            if (user == null)
                throw new KeyNotFoundException($"User with Id {userId} not found.");

            if (user.CompanyId == null || user.CompanyId == Guid.Empty) // adjust check for your CompanyId type
                throw new InvalidOperationException($"User with Id {userId} does not have a CompanyId.");

            // Get masters
            var docMasterIdsQuery = _documentTypeMasterRepo.GetDocumentTypeMastersIdQueryable(null, type, ct);
            var masters = await docMasterIdsQuery.ToListAsync(ct); // keep ToListAsync if this is IQueryable; otherwise adjust
            if (masters == null || masters.Count == 0)
                return new List<PostofferDocApptovalGetDto>();
            var result = new List<PostofferDocApptovalGetDto>();
            foreach (var master in masters)
            {
                var masterDto = new PostofferDocApptovalGetDto
                {
                    DocumentTypeMasterId = master.DocumentTypeMasterId,
                    DocumentTypeMasterName = master.DocumentTypeMasterName,
                    DocumentTypes = new List<PostofferApprovalDto>()
                };
                var entities = await _repo.GetPostofferApprovalsUsersAsync(userId, master.DocumentTypeMasterId, ct);
                masterDto.DocumentTypes = entities.Select(MapToDto).ToList();
                result.Add(masterDto);
            }

            return result;

        }

        public Task<PostofferApproval?> GetByIdAsync(long approvalId, CancellationToken ct = default)
        {
            return _repo.GetByIdAsync(approvalId, ct);
        }



        public Task<bool> ExistsAsync(long PostofferEmpDocId, CancellationToken ct = default)
        {
            return _repo.ExistsAsync(PostofferEmpDocId, ct);
        }


        #endregion

        #region Helpers

        private static object ToAuditApprovalObject(PostofferApproval entity)
        {
            return new
            {
                entity.PostofferApprovalId,
                entity.PostofferEmpDocId,
                //entity.ApprovalDate,
                //entity.ApprovalStatusId,
                //ApprovalStatusName = entity.ApprovalStatus?.StatusAction ?? string.Empty,
                entity.IsActive,
                entity.CreatedBy,
                CreatedByName = entity.CreatedByNavigation?.UserName ?? string.Empty,
                entity.CreatedAt,
                entity.EditedBy,
                EditedByName = entity.EditedByNavigation?.UserName ?? string.Empty,
                entity.EditedAt,
                entity.ReasonId,
                entity.Comments
            };
        }



        #endregion
    }
}
