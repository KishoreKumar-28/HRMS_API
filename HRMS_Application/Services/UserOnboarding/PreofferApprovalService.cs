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
    public class PreofferApprovalService : IPreofferApprovalService
    {
        private readonly IPreofferApproval _repo;
        private readonly IAuditRepository _auditRepository;
        private readonly CurrentUserAccessor _currentUser;
        private readonly IUserManagement _userManagement;
        private readonly IEmailSender _emailSender;
        private readonly PasswordResetOptions _resetOpt;
        private readonly IStatusRepository _statusRepository;
        private readonly IDocumentTypeMaster _documentTypeMasterRepo;
        public PreofferApprovalService(
            IPreofferApproval repo,
            IAuditRepository auditRepository,
            CurrentUserAccessor currentUser,
            IUserManagement userManagement,
            IEmailSender emailSender, IOptions<PasswordResetOptions> resetOpt,IStatusRepository statusRepository, IDocumentTypeMaster documentTypeMasterRepo)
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

        public async Task<long> CreatePreofferApprovalAsync(PreofferApproval entity, CancellationToken ct)
        {
            if (entity == null)
                throw new System.ArgumentNullException(nameof(entity));

            if (entity.PreofferEmpDocId <= 0)
                throw new System.ArgumentException("PreofferEmpDocId is required.", nameof(entity.PreofferEmpDocId));

            entity.CreatedBy = _currentUser.UserIdInt();
            entity.CreatedAt = System.DateTime.UtcNow;
            entity.IsActive = true;

            var id = await _repo.AddAsync(entity, ct);

            // audit
            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferApproval),
                id.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditApprovalObject(entity)),
                "Created new Preoffer Approval",
                _currentUser.UserIdInt(),
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            
            return id;
        }

        #endregion

        #region Update

        public async Task UpdatePreofferApprovalAsync(PreofferApproval entity, CancellationToken ct)
        {
            if (entity == null)
                throw new System.ArgumentNullException(nameof(entity));

            if (entity.PreofferEmpDocId <= 0)
                throw new System.ArgumentException("PreofferEmpDocId is required.", nameof(entity.PreofferEmpDocId));

            var existing = await _repo.GetByEmpDocIdAsync(entity.PreofferEmpDocId, ct)
                ?? throw new KeyNotFoundException($"PreofferApproval ID {entity.PreofferApprovalId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(ToAuditApprovalObject(existing));

            // apply changes - keep only fields you allow to change
            //existing.ApprovalStatusId = entity.ApprovalStatusId;
            //existing.ApprovalDate = entity.ApprovalDate;
            existing.StatusId=entity.StatusId;
            existing.StatusDate= DateTime.UtcNow; 
            existing.EditedBy = _currentUser.UserIdInt();
            existing.EditedAt = System.DateTime.UtcNow;
            existing.IsActive = true;
            existing.Comments = entity.Comments;
            await _repo.UpdateAsync(existing, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferApproval),
                existing.PreofferApprovalId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(ToAuditApprovalObject(existing)),
                "Updated Preoffer Approval",
                _currentUser.UserIdInt(),
                ct);

            existing.ReasonId = auditId;
            await _repo.UpdateAsync(existing, ct);

            
        }
        public async Task<bool> UpadatePreofferApprovalBulkAsync(PreofferApprovalUpdateDto dto, CancellationToken ct)
        {
            if (dto == null )
                throw new ArgumentException("The list of PreofferEmployeeDocument DTOs cannot be null or empty.", nameof(dto));
            if (string.IsNullOrWhiteSpace(dto.Type))
                throw new ArgumentException("Document classification type is required to update the content.", nameof(dto.Type));
            foreach (var id in dto.PreofferEmpDocIds)
            {
                PreofferApproval entity = new PreofferApproval
                {
                    PreofferEmpDocId = id,
                    StatusId = dto.StatusId,
                    Comments = dto.Comments
                };
                await UpdatePreofferApprovalAsync(entity, ct);
            }
            //  var dto = dtos.First();
            //var tempUsers = await _userManagement.GetTempUserListAsync(null, null, dto.UserId, null, null, null, null, true, ct);
            //var tempUser = tempUsers.FirstOrDefault();
            //if (tempUser == null)
            //    throw new Exception("Temporary user not found for sending notification email.");
            //var status = await _statusRepository.GetStatusById(dto.StatusId, ct);
            //var hrUsers = await _userManagement.GetByIdAsync((int)tempUser.CreatedBy, ct);

            //if(status==null || hrUsers==null)
            //    throw new Exception("Status or HR user not found for sending notification email.");
            //string preOfferDocUrl= $"{_resetOpt.BaseUrl}login?tempUser=true&tempRedirectUrl=/temp/pre-joining-documents";
            //string postOfferDocUrl= $"{_resetOpt.BaseUrl}login?offerRedirect=/profile/my-profile-view/my-document?section=post-offer";
            //string url = dto.Type.ToLower() == DocumentTypeConstants.Preoffer ? preOfferDocUrl : postOfferDocUrl;

            //static string ApplyPlaceholders(string template, Dictionary<string, string?> map)
            //{
            //    if (string.IsNullOrEmpty(template)) return string.Empty;
            //    foreach (var kvp in map)
            //        template = template.Replace(kvp.Key, kvp.Value ?? string.Empty);
            //    return template;
            //}
            //string statusColor = status.StatusAction.ToLower() switch
            //{
            //    "approved" => "#2e7d32",     
            //    "rejected" => "#d32f2f",   
            //    "hold" or "on hold" => "#f9a825", 
            //    _ => "#003459"              
            //};
            //if (status.StatusAction == StatusConstants.Rejected)
            //{
            //    if (tempUser != null)
            //    {
            //        //var emailBody = EmailTemplates.BuildEmployeeDocumentStatusEmail(
            //        //  tempUser.UserName, tempUser.EmployeeCode, status.StatusAction, dto.Comments, hrUsers.UserName, url
            //        //  );

            //        //await _emailSender.SendEmailAsync(tempUser.Email, "HRMS Document Status Update", emailBody, ct);

            //        var placeholders = new Dictionary<string, string?>
            //        {
            //            ["{hrName}"] = tempUser.CreatedByNavigation?.UserName ?? string.Empty,
            //            ["{employeeName}"] = tempUser.UserName ?? string.Empty,
            //            ["{employeeCode}"] = tempUser.EmployeeCode ?? string.Empty,
            //            ["{status}"] = status.StatusAction ?? string.Empty,
            //            ["{statusColor}"] = statusColor,
            //            ["{comments}"] = dto.Comments ?? string.Empty
            //        };
            //        var template = await _currentUser.GetEmailConfigurationAsync(
            //          (Guid)tempUser.CompanyId,
            //          null,
            //          ModuleConstants.DocumentsUpload,
            //          ModuleConstants.EmployeeDocumentsStatusUpdate,
            //          ct);
            //        if (template != null && tempUser != null && !string.IsNullOrWhiteSpace(tempUser.Email))
            //        {
            //            var subject = ApplyPlaceholders(template.Subject ?? string.Empty, placeholders);
            //            var body = ApplyPlaceholders(template.Body ?? string.Empty, placeholders);

            //            var toAddr = string.IsNullOrWhiteSpace(template.ToAddress) ? tempUser.Email : template.ToAddress;
            //            var cc = template.CcAddress;
            //            var bcc = template.BccAddress;
            //            var from = template.FromAddress;
            //            var fromName = template.FromName;

            //            try
            //            {
            //                await _emailSender.SendEmail(
            //                  toAddr,
            //                  subject,
            //                  body,
            //                  toAddr,
            //                  cc,
            //                  bcc,
            //                  from,
            //                  fromName,
            //                  ct);
            //                AppLogger.Info($"[Employee Documents Status Update] Notification email was successfully sent to {toAddr} for employee {tempUser.EmployeeCode} – {tempUser.UserName}, Status: {status.StatusAction}");
            //            }
            //            catch (Exception ex)
            //            {
            //                AppLogger.Error($"[Employee DocumentsStatus Update] Failed to send email to {toAddr} for status update documents of employee ={tempUser.EmployeeCode} :{tempUser.UserName}: {ex}");
            //            }

            //        }

            //    }
            //}
            //else if (status.StatusAction == StatusConstants.Approved)
            //{
            //    var allApproved = await _repo.CheckAllEmployeeDocumentPreapprovalStatusApproved(dto.UserId, tempUser.CompanyId, dto.Type, ct);
            //    if (allApproved)
            //    {
            //        if (tempUser != null)
            //        {
            //            //var emailBody = EmailTemplates.BuildEmployeeDocumentStatusEmail(
            //            //  tempUser.UserName, tempUser.EmployeeCode, status.StatusAction, dto.Comments, hrUsers.UserName, url
            //            //  );
            //            //await _emailSender.SendEmailAsync(tempUser.Email, "HRMS Document Status Update", emailBody, ct);
            //            var placeholders = new Dictionary<string, string?>
            //            {
            //                ["{hrName}"] = tempUser.CreatedByNavigation?.UserName ?? string.Empty,
            //                ["{employeeName}"] = tempUser.UserName ?? string.Empty,
            //                ["{employeeCode}"] = tempUser.EmployeeCode ?? string.Empty,
            //                ["{status}"] = status.StatusAction ?? string.Empty,
            //                ["{statusColor}"] = statusColor,
            //                ["{comments}"] = dto.Comments ?? string.Empty
            //            };
            //            var template = await _currentUser.GetEmailConfigurationAsync(
            //              (Guid)tempUser.CompanyId,
            //              null,
            //              ModuleConstants.DocumentsUpload,
            //              ModuleConstants.EmployeeDocumentsStatusUpdate,
            //              ct);
            //            if (template != null && tempUser != null && !string.IsNullOrWhiteSpace(tempUser.Email))
            //            {
            //                var subject = ApplyPlaceholders(template.Subject ?? string.Empty, placeholders);
            //                var body = ApplyPlaceholders(template.Body ?? string.Empty, placeholders);

            //                var toAddr = string.IsNullOrWhiteSpace(template.ToAddress) ? tempUser.Email : template.ToAddress;
            //                var cc = template.CcAddress;
            //                var bcc = template.BccAddress;
            //                var from = template.FromAddress;
            //                var fromName = template.FromName;

            //                try
            //                {
            //                    await _emailSender.SendEmail(
            //                      toAddr,
            //                      subject,
            //                      body,
            //                      toAddr,
            //                      cc,
            //                      bcc,
            //                      from,
            //                      fromName,
            //                      ct);
            //                    AppLogger.Info($"[Employee Documents Status Update] Notification email was successfully sent to {toAddr} for employee {tempUser.EmployeeCode} – {tempUser.UserName}, Status: {status.StatusAction}");
            //                }
            //                catch (Exception ex)
            //                {
            //                    AppLogger.Error($"[Employee DocumentsStatus Update] Failed to send email to {toAddr} for status update documents of employee ={tempUser.EmployeeCode} :{tempUser.UserName}: {ex}");
            //                }
            //            }
            //        }
            //    }
            //}

            await HandleEmployeeDocumentStatusEmailAsync(dto, ct);
            return true;
        }

        private async Task HandleEmployeeDocumentStatusEmailAsync(
    PreofferApprovalUpdateDto dto,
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
    PreofferApprovalUpdateDto dto,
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

        public async Task<bool> DeactivatePreofferApprovalAsync(long id, string reason, CancellationToken ct)
        {
            if (id <= 0)
                throw new System.ArgumentException("Invalid PreofferApprovalId.", nameof(id));

            var userId = _currentUser.UserIdInt();
            if (userId <= 0)
                throw new System.ArgumentException("Invalid EditedBy user.");

            var existing = await _repo.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"PreofferApproval ID {id} not found.");

            var oldSnapshot = JsonSerializer.Serialize(ToAuditApprovalObject(existing));

            existing.IsActive = false;
            existing.EditedBy = userId;
            existing.EditedAt = System.DateTime.UtcNow;

            await _repo.UpdateAsync(existing, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferApproval),
                existing.PreofferApprovalId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(ToAuditApprovalObject(existing)),
                string.IsNullOrWhiteSpace(reason) ? "Deactivated Preoffer Approval" : reason,
                userId,
                ct);

            existing.ReasonId = auditId;
            await _repo.UpdateAsync(existing, ct);

            return true;
        }

        #endregion

        #region Get Methods (pass-through / mapping)

        public async Task<List<PreofferApprovalDto>> GetPreofferApprovalsListAsync(
    long? preofferEmpDocId = null,
    long? preofferApprovalId = null,
    bool? isActive = null,
    Guid? companyId = null,
    CancellationToken ct = default)
        {
            var entities = await _repo.GetPreofferApprovalsListAsync(preofferEmpDocId, preofferApprovalId, isActive, companyId, ct);

            return entities.Select(MapToDto).ToList();
        }

        private static PreofferApprovalDto MapToDto(PreofferApproval e)
        {
            if (e == null) return new PreofferApprovalDto();

            var empDoc = e.PreofferEmpDoc;
            var compDoc = empDoc?.PreofferCompanyDoc;
            var docType = compDoc?.DocumentType;

            return new PreofferApprovalDto
            {
                PreofferApprovalId = e.PreofferApprovalId,
                PreofferEmpDocId = e.PreofferEmpDocId,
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
        public async Task<PagedResult<PreofferApprovalAllUsersDto>> GetPreofferApprovalsAllUsersListAsync(
       Guid companyId,
       string type,
       string? searchText = null,
       int? pageNo = 1,
       int? pageSize = 10,
       string? sortOrder = "asc",
       CancellationToken ct = default)
        {
            // fetch source entities
            var entities = await _repo.GetPreofferApprovalsAllAsync(companyId, searchText, ct);

            // Group and materialize each group's items (so we can await inside the projection)
            var groups = entities
                .GroupBy(e => new
                {
                    UserId = e.PreofferEmpDoc?.UserId ?? 0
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
            var dtoList = new List<PreofferApprovalAllUsersDto>(groups.Count);
            foreach (var g in groups)
            {
                var latestForDay = g.Items
                    .OrderByDescending(x => x.StatusDate)
                    .First();

                // await instead of using .Result
                var docStatus = await CheckEmployeeDocumentStatus(companyId, g.Key.UserId, type, ct);
                var preApprovalStatus = await CheckEmployeePreApprovalDocumentStatus(companyId, g.Key.UserId, type, ct);

                dtoList.Add(new PreofferApprovalAllUsersDto
                {
                    MRFNumber = latestForDay.PreofferEmpDoc?.User?.Candidate?.Mrf?.MrfNumber ?? string.Empty,
                    MRFId = latestForDay.PreofferEmpDoc?.User?.Candidate?.Mrfid ?? 0,
                    UserId = g.Key.UserId,
                    PositionName= latestForDay.PreofferEmpDoc?.User?.Candidate?.Mrf?.PositionName ?? string.Empty,
                    Name = latestForDay.PreofferEmpDoc?.User?.Candidate?.CandidateName ?? string.Empty,
                    Gender = latestForDay.PreofferEmpDoc?.User?.Gender ?? string.Empty,
                    UserName = latestForDay.PreofferEmpDoc?.User?.UserName ?? string.Empty,
                    EmployeeCode = latestForDay.PreofferEmpDoc?.User?.EmployeeCode ?? string.Empty,
                    DocStatusName = docStatus,
                    StatusName = preApprovalStatus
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

            return new PagedResult<PreofferApprovalAllUsersDto>
            {
                Items = paged,
                TotalCount = totalCount,
                PageNo = page,
                PageSize = size
            };
        }

        public async Task<string> CheckEmployeeDocumentStatus(Guid companyId, int userId, string type, CancellationToken ct=default)
        {
            string status = StatusConstants.Pending;
            var TotalCompanyDocs = await _repo.GetPreofferCompanyDocumentCount(companyId, type, ct);
            var TotalEmployeeDocs = await _repo.GetPreofferEmployeeDocumentCount(companyId, type, userId,ct);
            if(TotalCompanyDocs>0 && TotalEmployeeDocs>0)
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
            var TotalEmployeeDocs = await _repo.GetPreofferEmployeeDocumentCount(companyId, type, userId, ct);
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

        public async Task<List<PreofferDocApptovalGetDto>> GetPreofferApprovalUserAsync(int userId,string type,CancellationToken ct = default)
        {
            if (userId <= 0)
                throw new ArgumentException("UserId must have positive values.", nameof(userId));

            var user = await _userManagement.GetTempUserByIdAsync(userId, ct);
            if (user == null)
                throw new KeyNotFoundException($"User with Id {userId} not found.");

            if (user.CompanyId == null || user.CompanyId == Guid.Empty) // adjust check for your CompanyId type
                throw new InvalidOperationException($"User with Id {userId} does not have a CompanyId.");

            // Get masters
            var docMasterIdsQuery = _documentTypeMasterRepo.GetDocumentTypeMastersIdQueryable(null, type, ct);
            var masters = await docMasterIdsQuery.ToListAsync(ct); // keep ToListAsync if this is IQueryable; otherwise adjust
            if (masters == null || masters.Count == 0)
                return new List<PreofferDocApptovalGetDto>();
            var result = new List<PreofferDocApptovalGetDto>();
            foreach (var master in masters)
            {
                var masterDto = new PreofferDocApptovalGetDto
                {
                    DocumentTypeMasterId = master.DocumentTypeMasterId,
                    DocumentTypeMasterName = master.DocumentTypeMasterName,
                    DocumentTypes = new List<PreofferApprovalDto>()
                };
                var entities = await _repo.GetPreofferApprovalsUsersAsync(userId, master.DocumentTypeMasterId, ct);
                masterDto.DocumentTypes=entities.Select(MapToDto).ToList();
                result.Add(masterDto);
            }
          
          return result;

        }

        public Task<PreofferApproval?> GetByIdAsync(long approvalId, CancellationToken ct = default)
        {
            return _repo.GetByIdAsync(approvalId, ct);
        }

      

        public Task<bool> ExistsAsync(long preofferEmpDocId, CancellationToken ct = default)
        {
            return _repo.ExistsAsync(preofferEmpDocId, ct);
        }


        #endregion

        #region Helpers

        private static object ToAuditApprovalObject(PreofferApproval entity)
        {
            return new
            {
                entity.PreofferApprovalId,
                entity.PreofferEmpDocId,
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
