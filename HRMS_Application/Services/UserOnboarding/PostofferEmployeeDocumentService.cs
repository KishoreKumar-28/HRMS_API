using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Interfaces.UserOnboarding;
using HRMS_Infrastructure.Repository.UserOnboarding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.ComponentModel.Design;
using System.Text.Json;
using System.Threading;

namespace HRMS_Application.Services.UserOnboarding
{
    public class PostofferEmployeeDocumentService : IPostofferEmployeeDocumentService
    {
        private readonly IDocumentTypeMaster _documentTypeMasterRepo;
        private readonly IPostofferEmployeeDocument _repo;
        private readonly IAuditRepository _auditRepository;
        private readonly CurrentUserAccessor _currentUser;
        private readonly IPostofferApproval _postofferApproval;
        private readonly IUserManagement _userManagement;
        private readonly IEmailSender _emailSender;
        private readonly PasswordResetOptions _resetOpt;
        private readonly IPreofferCompanyDocument _preofferCompanyDocumentRepo;
        private readonly IStatusRepository _statusRepository;
        public PostofferEmployeeDocumentService(IDocumentTypeMaster documentTypeMasterRepo,
            IPostofferEmployeeDocument repo,
            IAuditRepository auditRepository,
            CurrentUserAccessor currentUser,
            IPostofferApproval postofferApproval, IUserManagement userManagement, IEmailSender emailSender, IOptions<PasswordResetOptions> resetOpt, IPreofferCompanyDocument preofferCompanyDocumentRepo, IStatusRepository statusRepository)
        {
            _repo = repo;
            _auditRepository = auditRepository;
            _currentUser = currentUser;
            _postofferApproval = postofferApproval;
            _userManagement = userManagement;
            _emailSender = emailSender;
            _resetOpt = resetOpt.Value;
            _documentTypeMasterRepo = documentTypeMasterRepo;
            _preofferCompanyDocumentRepo = preofferCompanyDocumentRepo;
            _statusRepository = statusRepository;
        }

        #region Create
        public async Task<bool> CreatePostofferEmployeeDocumentAsync(PostofferEmployeeDocumentCreateDto dto, CancellationToken ct)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "PostofferEmployeeDocument DTO cannot be null.");

            if (dto.PreofferCompanyDocId <= 0)
                throw new ArgumentException("PreofferCompanyDocId is required.");

            if (dto.UserId <= 0)
                throw new ArgumentException("UserId is required.");

            if (string.IsNullOrWhiteSpace(dto.FilePath))
                throw new ArgumentException("FilePath is required.");
            if (string.IsNullOrWhiteSpace(dto.FileName))
                throw new ArgumentException("FileName is required.");
          
            // Check for duplicate (same user + company doc)
            bool exists = await _repo.ExistsAsync(dto.PreofferCompanyDocId, dto.UserId, ct);
            if (exists)
                throw new InvalidOperationException("A document already exists for this user under the selected company document.");
            var providedStatus = await _statusRepository.GetStatusByAction(StatusConstants.Provided, ct);
            if (providedStatus == null)
                throw new Exception("Required statuses (Provided) are not properly configured in the database.");
            var pendingStatus = await _statusRepository.GetStatusByAction(StatusConstants.Pending, ct);
            if (pendingStatus == null)
                throw new Exception("Required statuses (Pending) are not properly configured in the database.");
            var entity = new PostofferEmployeeDocument
            {
                PreofferCompanyDocId = dto.PreofferCompanyDocId,
                UserId = dto.UserId,
                FilePath = dto.FilePath,
                FileName = dto.FileName,
                DocStatusId = providedStatus.StatusId,
                CreatedBy = _currentUser.UserIdInt(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var id = await _repo.AddAsync(entity, ct);

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(PostofferEmployeeDocument),
                id.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                "Created new Postoffer Employee Document",
                _currentUser.UserIdInt(),
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            if (id <= 0)
                throw new Exception("Failed to create Postoffer Employee Document.");
            var tempUsers = await _userManagement.GetUserListAsync(null, null, dto.UserId, null, null, null, null, true, ct);
            var tempUser = tempUsers.FirstOrDefault();
            if (tempUser == null)
                throw new Exception("User not found for sending notification email.");

            var approvalEntity = new PostofferApproval
            {
                PostofferEmpDocId = id,
                //ApprovalStatusId = pendingStatus.StatusId,
                CreatedBy = (int)tempUser.CreatedBy,
                StatusId = pendingStatus.StatusId,
                StatusDate = DateTime.UtcNow,
                //CreatedBy = tempUser.Candidate.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                Comments = "Candidate" + tempUser.UserName + "-" + tempUser.EmployeeCode + " uploaded document."
            };

            var checkExists = await _postofferApproval.CheckIfExistsAsync(id);

            if (!checkExists)
            {
                var approverId = await _postofferApproval.AddAsync(approvalEntity, ct);


                var auditapproverId = await _auditRepository.AddAsync(
                    nameof(PostofferApproval),
                    approverId.ToString(),
                    null,
                    JsonSerializer.Serialize(ToAuditApprovalObject(approvalEntity)),
                    "Created new Postoffer Approval Document",
                    _currentUser.UserIdInt(),
                    ct);

                approvalEntity.ReasonId = auditId;
                await _postofferApproval.UpdateAsync(approvalEntity, ct);

            }
            return true;
        }

        public async Task<bool> CreatePostofferEmployeeDocumentBulkAsync(IEnumerable<PostofferEmployeeDocumentCreateDto> dtos, CancellationToken ct)
        {
            if (dtos == null || !dtos.Any())
                throw new ArgumentException("The list of PostofferEmployeeDocument DTOs cannot be null or empty.", nameof(dtos));
            foreach (var dtoObj in dtos)
            {
                await CreatePostofferEmployeeDocumentAsync(dtoObj, ct);
            }
            var dto = dtos.First();
            var tempUsers = await _userManagement.GetUserListAsync(null, null, dto.UserId, null, null, null, null, true, ct);
            var tempUser = tempUsers.FirstOrDefault();
            if (tempUser == null)
                throw new Exception("User not found for sending notification email.");

            //if (tempUser != null)
            //{
            //    var emailBody = EmailTemplates.BuildEmployeeDocumentsUploadedEmail(
            //     tempUser.CreatedByNavigation?.UserName, tempUser.UserName, tempUser.EmployeeCode, tempUser.UserName, _resetOpt.BaseUrl
            //      );
            //    var hrUsers = await _userManagement.GetByIdAsync((int)tempUser.CreatedBy, ct);
            //    await _emailSender.SendEmailAsync(hrUsers.Email, "Candidate uploaded documents", emailBody, ct);
            //}
            static string ApplyPlaceholders(string template, Dictionary<string, string?> map)
            {
                if (string.IsNullOrEmpty(template)) return string.Empty;
                foreach (var kvp in map)
                    template = template.Replace(kvp.Key, kvp.Value ?? string.Empty);
                return template;
            }
            if (tempUser != null)
            {

                var placeholders = new Dictionary<string, string?>
                {
                    ["{hrName}"] = tempUser.CreatedByNavigation?.UserName ?? string.Empty,
                    ["{employeeName}"] = tempUser.UserName ?? string.Empty,
                    ["{employeeCode}"] = tempUser.EmployeeCode ?? string.Empty,
                    ["{uploadedBy}"] = tempUser.UserName ?? string.Empty,
                    ["{portalUrl}"] = _resetOpt.BaseUrl
                };
                var template = await _currentUser.GetEmailConfigurationAsync(
                  (Guid)tempUser.CompanyId,
                  null,
                  ModuleConstants.DocumentsUpload,
                  ModuleConstants.EmployeeDocumentsUpload,
                  ct);
                var hrUsers = await _userManagement.GetByIdAsync((int)tempUser.CreatedBy, ct);
                if (template != null && hrUsers != null && !string.IsNullOrWhiteSpace(hrUsers.Email))
                {
                    var subject = ApplyPlaceholders(template.Subject ?? string.Empty, placeholders);
                    var body = ApplyPlaceholders(template.Body ?? string.Empty, placeholders);

                    var toAddr = string.IsNullOrWhiteSpace(template.ToAddress) ? hrUsers.Email : template.ToAddress;
                    var cc = template.CcAddress;
                    var bcc = template.BccAddress;
                    var from = template.FromAddress;
                    var fromName = template.FromName;

                    try
                    {
                        await _emailSender.SendEmail(
                          toAddr,
                          subject,
                          body,
                          toAddr,
                          cc,
                          bcc,
                          from,
                          fromName,
                          ct);
                        AppLogger.Info($"[Employee Documents]  Email sent successfully to {toAddr} for uploading documents of employee ={tempUser.EmployeeCode} :{tempUser.UserName}");
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"[Employee Documents] Failed to send email to {toAddr} for uploading documents of employee ={tempUser.EmployeeCode} :{tempUser.UserName}: {ex}");
                    }

                }
            }
            return true;
        }
        #endregion

        #region Update
        public async Task<bool> UpdatePostofferEmployeeDocumentAsync(PostofferEmployeeDocumentUpdateDto dto, CancellationToken ct)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.PostofferEmpDocId <= 0)
                throw new ArgumentException("PostofferEmpDocId is required.");
            if (string.IsNullOrWhiteSpace(dto.FilePath))
                throw new ArgumentException("FilePath is required.");
            if (string.IsNullOrWhiteSpace(dto.FileName))
                throw new ArgumentException("FileName is required.");
            var existing = await _repo.GetByIdAsync(dto.PostofferEmpDocId, ct)
                ?? throw new KeyNotFoundException($"PostofferEmployeeDocument ID {dto.PostofferEmpDocId} not found.");

            // Prevent accidental cross-user modification
            if (existing.UserId != dto.UserId)
                throw new InvalidOperationException("UserId mismatch for the requested document.");
            var providedStatus = await _statusRepository.GetStatusByAction(StatusConstants.Provided, ct);
            if (providedStatus == null)
                throw new Exception("Required statuses (Provided) are not properly configured in the database.");
            var pendingStatus = await _statusRepository.GetStatusByAction(StatusConstants.Pending, ct);
            if (pendingStatus == null)
                throw new Exception("Required statuses (Pending) are not properly configured in the database.");
            //var checkTempUser = await _userManagement.IsTemporaryUserAsync(dto.UserId, ct);
            //if (!checkTempUser)
            //    throw new InvalidOperationException("Documents can only be updated for temporary users.");
            var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(existing));


            existing.FilePath = dto.FilePath;
            existing.FileName = dto.FileName;
            existing.DocStatusId = providedStatus.StatusId;
            existing.EditedBy = _currentUser.UserIdInt();
            existing.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(existing, ct);

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(PostofferEmployeeDocument),
                existing.PostofferEmpDocId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(ToAuditObject(existing)),
                string.IsNullOrWhiteSpace(dto.ReasonToEdit) ? "Updated Postoffer Employee Document" : dto.ReasonToEdit!,
                _currentUser.UserIdInt(),
                ct);

            existing.ReasonId = auditId;
            await _repo.UpdateAsync(existing, ct);

            var tempUsers = await _userManagement.GetUserListAsync(null, null, dto.UserId, null, null, null, null, true, ct);
            var tempUser = tempUsers.FirstOrDefault();
            if (tempUser == null)
                throw new Exception("User not found for sending notification email.");
            var approvalEntity = new PostofferApproval
            {
                PostofferEmpDocId = existing.PostofferEmpDocId,
                //ApprovalStatusId = pendingStatus.StatusId,
                CreatedBy = (int)tempUser.CreatedBy,
                StatusId = pendingStatus.StatusId,
                StatusDate = DateTime.UtcNow,
                //CreatedBy = tempUser.Candidate.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                Comments = "Candidate" + tempUser.UserName + "-" + tempUser.EmployeeCode + " uploaded document."
            };

            var checkExists = await _postofferApproval.CheckIfExistsAsync(existing.PostofferEmpDocId);

            if (!checkExists)
            {
                var approverId = await _postofferApproval.AddAsync(approvalEntity, ct);

                var auditapproverId = await _auditRepository.AddAsync(
                    nameof(PostofferApproval),
                    approverId.ToString(),
                    null,
                    JsonSerializer.Serialize(ToAuditApprovalObject(approvalEntity)),
                    "Updated new Postoffer Approval Document",
                    _currentUser.UserIdInt(),
                    ct);

                approvalEntity.ReasonId = auditId;
                await _postofferApproval.UpdateAsync(approvalEntity, ct);
            }
            return true;
        }

        public async Task<bool> UpadatePostofferEmployeeDocumentBulkAsync(IEnumerable<PostofferEmployeeDocumentUpdateDto> dtos, CancellationToken ct)
        {
            if (dtos == null || !dtos.Any())
                throw new ArgumentException("The list of PostofferEmployeeDocument DTOs cannot be null or empty.", nameof(dtos));
            foreach (var dtoObj in dtos)
            {
                await UpdatePostofferEmployeeDocumentAsync(dtoObj, ct);
            }
            var dto = dtos.First();
            var tempUsers = await _userManagement.GetUserListAsync(null, null, dto.UserId, null, null, null, null, true, ct);
            var tempUser = tempUsers.FirstOrDefault();
            if (tempUser == null)
                throw new Exception("Temporary user not found for sending notification email.");

            //if (tempUser != null)
            //{
            //    var emailBody = EmailTemplates.BuildEmployeeDocumentsUploadedEmail(
            //     tempUser.CreatedByNavigation?.UserName, tempUser.UserName, tempUser.EmployeeCode, tempUser.UserName, _resetOpt.BaseUrl
            //      );
            //    var hrUsers = await _userManagement.GetByIdAsync((int)tempUser.CreatedBy, ct);
            //    await _emailSender.SendEmailAsync(hrUsers.Email, "Candidate uploaded documents", emailBody, ct);
            //}
            static string ApplyPlaceholders(string template, Dictionary<string, string?> map)
            {
                if (string.IsNullOrEmpty(template)) return string.Empty;
                foreach (var kvp in map)
                    template = template.Replace(kvp.Key, kvp.Value ?? string.Empty);
                return template;
            }
            if (tempUser != null)
            {
               
                var placeholders = new Dictionary<string, string?>
                {
                    ["{hrName}"] = tempUser.CreatedByNavigation?.UserName ?? string.Empty,
                    ["{employeeName}"] = tempUser.UserName ?? string.Empty,
                    ["{employeeCode}"] = tempUser.EmployeeCode ?? string.Empty,
                    ["{uploadedBy}"] = tempUser.UserName ?? string.Empty,
                    ["{portalUrl}"] = _resetOpt.BaseUrl
                };
                var template = await _currentUser.GetEmailConfigurationAsync(
                  (Guid)tempUser.CompanyId,
                  null,
                  ModuleConstants.DocumentsUpload,
                  ModuleConstants.EmployeeDocumentsUpload,
                  ct);
                var hrUsers = await _userManagement.GetByIdAsync((int)tempUser.CreatedBy, ct);
                if (template != null && hrUsers != null && !string.IsNullOrWhiteSpace(hrUsers.Email))
                {
                    var subject = ApplyPlaceholders(template.Subject ?? string.Empty, placeholders);
                    var body = ApplyPlaceholders(template.Body ?? string.Empty, placeholders);

                    var toAddr = string.IsNullOrWhiteSpace(template.ToAddress) ? hrUsers.Email : template.ToAddress;
                    var cc = template.CcAddress;
                    var bcc = template.BccAddress;
                    var from = template.FromAddress;
                    var fromName = template.FromName;

                    try
                    {
                        await _emailSender.SendEmail(
                          toAddr,
                          subject,
                          body,
                          toAddr,
                          cc,
                          bcc,
                          from,
                          fromName,
                          ct);
                        AppLogger.Info($"[Employee Documents]  Email sent successfully to {toAddr} for uploading documents of employee ={tempUser.EmployeeCode} :{tempUser.UserName}");
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"[Employee Documents] Failed to send email to {toAddr} for uploading documents of employee ={tempUser.EmployeeCode} :{tempUser.UserName}: {ex}");
                    }

                }
            }

            return true;
        }

        #endregion

        #region Deactivate
        public async Task<bool> DeactivatePostofferEmployeeDocumentAsync(long id, string reason, CancellationToken ct)
        {
            var userId = _currentUser.UserIdInt();
            if (userId <= 0)
                throw new ArgumentException("Invalid EditedBy user.");

            var existing = await _repo.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"PostofferEmployeeDocument ID {id} not found.");

            var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(existing));

            existing.IsActive = false;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(existing, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PostofferEmployeeDocument),
                existing.PostofferEmpDocId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(ToAuditObject(existing)),
                reason ?? "Deactivated Postoffer Employee Document",
                userId,
                ct);

            existing.ReasonId = auditId;
            await _repo.UpdateAsync(existing, ct);

            return true;
        }
        #endregion

        #region Get Methods

        public async Task<IEnumerable<PostofferEmployeeDocumentDataDto>> GetPostofferEmployeeDocumentsByUserIdAsync(int userId, CancellationToken ct)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            var data = await _repo.GetByUserIdAsync(userId, ct);

            return data.Select(x => new PostofferEmployeeDocumentDataDto
            {
                PostofferEmpDocId = x.PostofferEmpDocId,
                PreofferCompanyDocId = x.PreofferCompanyDocId,
                UserId = x.UserId,
                UserName = x.User?.UserName,
                FilePath = x.FilePath,
                FileName = x.FileName ?? "",
                DocStatusId = x.DocStatusId,
                DocStatusName = x.DocStatus?.StatusAction,
                CreatedBy = x.CreatedBy,
                CreatedByName = x.CreatedByNavigation?.UserName,
                CreatedAt = x.CreatedAt,
                EditedBy = x.EditedBy,
                EditedByName = x.EditedByNavigation?.UserName,
                EditedAt = x.EditedAt,
                IsActive = x.IsActive,
                ReasonId = x.ReasonId,
                DocumentTypeName = x.PreofferCompanyDoc?.DocumentType?.DocumentTypeName,
                Reason = x.Reason?.AuditInfo
            }).ToList();
        }

        public async Task<IEnumerable<PostofferEmployeeDocGetDto>> GetPostofferEmployeeDocumentsWithMasterAsync(int userId, string? type, CancellationToken ct)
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
                return new List<PostofferEmployeeDocGetDto>();

            var result = new List<PostofferEmployeeDocGetDto>();

            foreach (var master in masters)
            {
                // 1) Get company documents for this master
                var docCompItemsQuery = _preofferCompanyDocumentRepo.QueryPreofferCompanyDocumentsWithMaster(user.CompanyId, master.DocumentTypeMasterId);
                // docCompItemsQuery might be IQueryable<T> or IEnumerable<T>.
                // Prefer ToListAsync if IQueryable; otherwise call ToList().
                List<PreofferCompanyDocumentListDto> companyDocs;
                if (docCompItemsQuery is IQueryable<PreofferCompanyDocumentListDto> queryable)
                {
                    companyDocs = await queryable.ToListAsync(ct);
                }
                else
                {
                    companyDocs = docCompItemsQuery.ToList();
                }

                // 2) Get employee docs once for this master (avoid calling inside company-doc loop)
                // Assumes this returns employee docs for the user filtered by master. Adjust if your method signature is different.
                var empDocs = await GetPostofferEmployeeDocumentsWithMastersync(userId, master.DocumentTypeMasterId, ct);
                // If the above method name is different in your code, replace accordingly.

                // Build employee DTO grouped by company doc
                var masterDto = new PostofferEmployeeDocGetDto
                {
                    DocumentTypeMasterId = master.DocumentTypeMasterId,
                    DocumentTypeMasterName = master.DocumentTypeMasterName,
                    DocumentTypes = new List<PostofferEmployeeDocumentDataDto>()
                };

                // Create a lookup of employee docs by PreofferCompanyDocId (or DocumentTypeId depending on your model)
                var empDocsList = (empDocs ?? Enumerable.Empty<PostofferEmployeeDocumentDataDto>()).ToList();

                // If empDocs are in a DTO different than PreofferEmployeeDocumentDataDto, adapt mapping/filtering below
                foreach (var companyDoc in companyDocs)
                {
                    // Expecting companyDoc has PreofferCompanyDocId and DocumentTypeId, DocumentTypeName, CreatedAt, etc.
                    var companyDocId = (int)companyDoc.PreofferCompanyDocId; // adjust cast/type to actual type

                    // Filter employee docs that belong to this company doc
                    var matchingEmpDocs = empDocsList
                        .Where(e => e.PreofferCompanyDocId == companyDocId)
                        .ToList();

                    if (!matchingEmpDocs.Any())
                    {
                        // Optionally: if you want to show placeholders even when no emp doc exists,
                        // create a default PreofferEmployeeDocumentDataDto here with companyDoc info.
                        var mapped = new PostofferEmployeeDocumentDataDto
                        {
                            PostofferEmpDocId = 0,
                            PreofferCompanyDocId = companyDoc.PreofferCompanyDocId,
                            DocumentTypeId = companyDoc.DocumentTypeId,
                            DocumentTypeName = companyDoc.DocumentTypeName,
                            IsRequired = companyDoc.IsRequired,
                            UserId = userId,
                            UserName = user.UserName,
                            FilePath = "",
                            FileName = string.Empty,
                            DocStatusId = null,
                            DocStatusName = "",
                            StatusId = null,
                            StatusName = ""

                        };

                        masterDto.DocumentTypes.Add(mapped);

                        continue;
                    }

                    foreach (var emp in matchingEmpDocs)
                    {
                        // Map to the final DTO type expected by the caller
                        var mapped = new PostofferEmployeeDocumentDataDto
                        {
                            PostofferEmpDocId = emp.PostofferEmpDocId,
                            PreofferCompanyDocId = emp.PreofferCompanyDocId,
                            DocumentTypeId = emp.DocumentTypeId,
                            DocumentTypeName = emp.DocumentTypeName,
                            IsRequired = emp.IsRequired,
                            UserId = emp.UserId,
                            UserName = emp.UserName,
                            FilePath = emp.FilePath,
                            FileName = emp.FileName ?? string.Empty,
                            DocStatusId = emp.DocStatusId,
                            DocStatusName = emp.DocStatusName,
                            CreatedBy = emp.CreatedBy,
                            CreatedByName = emp.CreatedByName,
                            CreatedAt = emp.CreatedAt,
                            EditedBy = emp.EditedBy,
                            EditedByName = emp.EditedByName,
                            EditedAt = emp.EditedAt,
                            IsActive = emp.IsActive,
                            ReasonId = emp.ReasonId,
                            Reason = emp.Reason,
                            StatusId = emp.StatusId,
                            StatusName = emp.StatusName
                        };

                        masterDto.DocumentTypes.Add(mapped);
                    }
                }

                result.Add(masterDto);
            }

            return result;
        }



        public async Task<IEnumerable<PostofferEmployeeDocumentDataDto>> GetPostofferEmployeeDocumentsWithMastersync(
    int userId,
    int docMasterId,
    CancellationToken ct)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.", nameof(userId));

            var data = await _repo.GetByUserWithDocumentsAsync(userId, docMasterId, ct);

            return data.Select(x =>
            {
                // Safely get latest active approval (if any)
                var latestApproval = x.PostofferApprovals?
                    .Where(pa => pa.PostofferEmpDocId == x.PostofferEmpDocId && pa.IsActive)
                    .OrderByDescending(pa => pa.StatusDate)
                    .FirstOrDefault();

                return new PostofferEmployeeDocumentDataDto
                {
                    PostofferEmpDocId = x.PostofferEmpDocId,
                    PreofferCompanyDocId = x.PreofferCompanyDocId,
                    DocumentTypeId = x.PreofferCompanyDoc?.DocumentTypeId ?? 0,
                    IsRequired = x.PreofferCompanyDoc?.IsRequired ?? false,
                    DocumentTypMastereId = x.PreofferCompanyDoc?.DocumentType?.DocumentTypeMasterId ?? 0,
                    UserId = x.UserId,
                    UserName = x.User?.UserName,
                    FilePath = x.FilePath,
                    FileName = x.FileName ?? string.Empty,
                    DocStatusId = x.DocStatusId,
                    DocStatusName = x.DocStatus?.StatusAction,
                    CreatedBy = x.CreatedBy,
                    CreatedByName = x.CreatedByNavigation?.UserName,
                    CreatedAt = x.CreatedAt,
                    EditedBy = x.EditedBy,
                    EditedByName = x.EditedByNavigation?.UserName,
                    EditedAt = x.EditedAt,
                    IsActive = x.IsActive,
                    ReasonId = x.ReasonId,
                    DocumentTypeName = x.PreofferCompanyDoc?.DocumentType?.DocumentTypeName,
                    Reason = x.Reason?.AuditInfo,

                    // Use null-conditional so it doesn't throw if latestApproval is null
                    StatusId = latestApproval?.StatusId,
                    StatusName = latestApproval?.Status?.StatusAction
                };
            }).ToList();
        }




        public async Task<PostofferEmployeeDocumentDataDto> GetPostofferEmployeeDocumentByIdAsync(long id, CancellationToken ct)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid PostofferEmpDocId.", nameof(id));

            var entity = await _repo.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"PostofferEmployeeDocument ID {id} not found.");

            return new PostofferEmployeeDocumentDataDto
            {
                PostofferEmpDocId = entity.PostofferEmpDocId,
                PreofferCompanyDocId = entity.PreofferCompanyDocId,
                UserId = entity.UserId,
                UserName = entity.User?.UserName,
                FilePath = entity.FilePath,
                FileName = entity.FileName ?? "",
                DocStatusId = entity.DocStatusId,
                DocStatusName = entity.DocStatus?.StatusAction,
                CreatedBy = entity.CreatedBy,
                CreatedByName = entity.CreatedByNavigation?.UserName,
                CreatedAt = entity.CreatedAt,
                EditedBy = entity.EditedBy,
                EditedByName = entity.EditedByNavigation?.UserName,
                EditedAt = entity.EditedAt,
                IsActive = entity.IsActive,
                ReasonId = entity.ReasonId,
                DocumentTypeName = entity.PreofferCompanyDoc?.DocumentType?.DocumentTypeName,
                Reason = entity.Reason?.AuditInfo
            };
        }

        #endregion

        #region Helpers

        private static object ToAuditObject(PostofferEmployeeDocument entity)
        {
            return new
            {
                entity.PostofferEmpDocId,
                entity.PreofferCompanyDocId,
                CompanyDocumentName = entity.PreofferCompanyDoc?.DocumentType?.DocumentTypeName ?? string.Empty,
                entity.UserId,
                UserName = entity.User?.UserName ?? string.Empty,
                entity.FilePath,
                entity.FileName,
                entity.DocStatusId,
                DocStatusName = entity.DocStatus?.StatusAction ?? string.Empty,
                entity.IsActive,
                entity.CreatedBy,
                CreatedByName = entity.CreatedByNavigation?.UserName ?? string.Empty,
                entity.CreatedAt,
                entity.EditedBy,
                EditedByName = entity.EditedByNavigation?.UserName ?? string.Empty,
                entity.EditedAt,
                entity.ReasonId
            };
        }
        private static object ToAuditApprovalObject(PostofferApproval entity)
        {
            return new
            {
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
