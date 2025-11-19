using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Audit;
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
    public class PreofferEmployeeDocumentService : IPreofferEmployeeDocumentService
    {
        private readonly IDocumentTypeMaster _documentTypeMasterRepo;
        private readonly IPreofferEmployeeDocument _repo;
        private readonly IAuditRepository _auditRepository;
        private readonly CurrentUserAccessor _currentUser;
        private readonly IPreofferApproval _preofferApproval;
        private readonly IUserManagement _userManagement;
        private readonly IEmailSender _emailSender;
        private readonly PasswordResetOptions _resetOpt;
        private readonly IPreofferCompanyDocument _preofferCompanyDocumentRepo;
        public PreofferEmployeeDocumentService(IDocumentTypeMaster documentTypeMasterRepo,
            IPreofferEmployeeDocument repo,
            IAuditRepository auditRepository,
            CurrentUserAccessor currentUser,
            IPreofferApproval preofferApproval,IUserManagement userManagement,IEmailSender emailSender, IOptions<PasswordResetOptions> resetOpt,IPreofferCompanyDocument preofferCompanyDocumentRepo)
        {
            _repo = repo;
            _auditRepository = auditRepository;
            _currentUser = currentUser;
            _preofferApproval = preofferApproval;
            _userManagement = userManagement;
            _emailSender = emailSender;
            _resetOpt = resetOpt.Value;
            _documentTypeMasterRepo = documentTypeMasterRepo;
            _preofferCompanyDocumentRepo = preofferCompanyDocumentRepo;
        }

        #region Create
        public async Task<bool> CreatePreofferEmployeeDocumentAsync(PreofferEmployeeDocumentCreateDto dto, CancellationToken ct)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "PreofferEmployeeDocument DTO cannot be null.");

            if (dto.PreofferCompanyDocId <= 0)
                throw new ArgumentException("PreofferCompanyDocId is required.");

            if (dto.UserId <= 0)
                throw new ArgumentException("UserId is required.");

            if (string.IsNullOrWhiteSpace(dto.FilePath))
                throw new ArgumentException("FilePath is required.");
            if (string.IsNullOrWhiteSpace(dto.FileName))
                throw new ArgumentException("FileName is required.");
            var checkTempUser = await _userManagement.IsTemporaryUserAsync(dto.UserId, ct);
            if (!checkTempUser)
                throw new InvalidOperationException("Documents can only be added for temporary users.");
            // Check for duplicate (same user + company doc)
            bool exists = await _repo.ExistsAsync(dto.PreofferCompanyDocId, dto.UserId, ct);
            if (exists)
                throw new InvalidOperationException("A document already exists for this user under the selected company document.");
            var providedStatus = await _repo.GetStatusByAction("Provided", ct);
            if (providedStatus == null)
                throw new Exception("Required statuses (Provided) are not properly configured in the database.");
            var pendingStatus = await _repo.GetStatusByAction("Pending", ct);
            if (pendingStatus == null)
                throw new Exception("Required statuses (Pending) are not properly configured in the database.");
            var entity = new PreofferEmployeeDocument
            {
                PreofferCompanyDocId = dto.PreofferCompanyDocId,
                UserId = dto.UserId,
                FilePath = dto.FilePath,
                FileName=dto.FileName,
                DocStatusId = providedStatus.StatusId,
                CreatedBy = _currentUser.UserIdInt(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var id = await _repo.AddAsync(entity, ct);
            
            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferEmployeeDocument),
                id.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditObject(entity)),
                "Created new Preoffer Employee Document",
                _currentUser.UserIdInt(),
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            if (id <= 0)
                throw new Exception("Failed to create Preoffer Employee Document.");
            var approvalEntity = new PreofferApproval
            {
                PreofferEmpDocId = id,
                ApprovalStatusId = pendingStatus.StatusId,
                CreatedBy = _currentUser.UserIdInt(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            var approverId = await _preofferApproval.AddAsync(approvalEntity, ct);

            var auditapproverId = await _auditRepository.AddAsync(
                nameof(PreofferApproval),
                approverId.ToString(),
                null,
                JsonSerializer.Serialize(ToAuditApprovalObject(approvalEntity)),
                "Created new Preoffer Approval Document",
                _currentUser.UserIdInt(),
                ct);

            approvalEntity.ReasonId = auditId;
            await _preofferApproval.UpdateAsync(approvalEntity, ct);
            var tempUsers = await _userManagement.GetUserListAsync(null,null,dto.UserId,null,null,null,null,true,ct);
            var tempUser = tempUsers.FirstOrDefault();
            if (tempUser == null)
                throw new Exception("Temporary user not found for sending notification email.");
            if (tempUser != null)
            {
                var emailBody = EmailTemplates.BuildEmployeeDocumentsUploadedEmail(
                 tempUser.CreatedByNavigation?.UserName, tempUser.UserName, tempUser.EmployeeCode, tempUser.UserName, _resetOpt.BaseUrl
                  );
                var hrUsers = await _userManagement.GetByIdAsync((int)tempUser.CreatedBy, ct);
                await _emailSender.SendEmailAsync(hrUsers.Email, "Candidate uploaded documents", emailBody, ct);
            }
            

            return true;
        }
        #endregion

        #region Update
        public async Task<bool> UpdatePreofferEmployeeDocumentAsync(PreofferEmployeeDocumentUpdateDto dto, CancellationToken ct)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.PreofferEmpDocId <= 0)
                throw new ArgumentException("PreofferEmpDocId is required.");
            if (string.IsNullOrWhiteSpace(dto.FilePath))
                throw new ArgumentException("FilePath is required.");
            if (string.IsNullOrWhiteSpace(dto.FileName))
                throw new ArgumentException("FileName is required.");
            var existing = await _repo.GetByIdAsync(dto.PreofferEmpDocId, ct)
                ?? throw new KeyNotFoundException($"PreofferEmployeeDocument ID {dto.PreofferEmpDocId} not found.");

            // Prevent accidental cross-user modification
            if (existing.UserId != dto.UserId)
                throw new InvalidOperationException("UserId mismatch for the requested document.");

            var checkTempUser = await _userManagement.IsTemporaryUserAsync(dto.UserId, ct);
            if (!checkTempUser)
                throw new InvalidOperationException("Documents can only be updated for temporary users.");
            var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(existing));

            existing.PreofferCompanyDocId = dto.PreofferCompanyDocId;
            existing.FilePath = dto.FilePath;
            existing.FileName = dto.FileName;
            existing.DocStatusId = dto.DocStatusId;
            existing.EditedBy = _currentUser.UserIdInt();
            existing.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(existing, ct);

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferEmployeeDocument),
                existing.PreofferEmpDocId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(ToAuditObject(existing)),
                string.IsNullOrWhiteSpace(dto.ReasonToEdit) ? "Updated Preoffer Employee Document" : dto.ReasonToEdit!,
                _currentUser.UserIdInt(),
                ct);

            existing.ReasonId = auditId;
            await _repo.UpdateAsync(existing, ct);
            var tempUsers = await _userManagement.GetUserListAsync(null, null, dto.UserId, null, null, null, null, true, ct);
            var tempUser = tempUsers.FirstOrDefault();
            if (tempUser == null)
                throw new Exception("Temporary user not found for sending notification email.");
            if (tempUser != null)
            {
                var emailBody = EmailTemplates.BuildEmployeeDocumentsUploadedEmail(
                 tempUser.CreatedByNavigation?.UserName, tempUser.UserName, tempUser.EmployeeCode, tempUser.UserName, _resetOpt.BaseUrl
                  );
                var hrUsers = await _userManagement.GetByIdAsync((int)tempUser.CreatedBy, ct);
                await _emailSender.SendEmailAsync(hrUsers.Email, "Candidate uploaded documents", emailBody, ct);
            }
            return true;
        }
        #endregion

        #region Deactivate
        public async Task<bool> DeactivatePreofferEmployeeDocumentAsync(long id, string reason, CancellationToken ct)
        {
            var userId = _currentUser.UserIdInt();
            if (userId <= 0)
                throw new ArgumentException("Invalid EditedBy user.");

            var existing = await _repo.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"PreofferEmployeeDocument ID {id} not found.");

            var oldSnapshot = JsonSerializer.Serialize(ToAuditObject(existing));

            existing.IsActive = false;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(existing, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(PreofferEmployeeDocument),
                existing.PreofferEmpDocId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(ToAuditObject(existing)),
                reason ?? "Deactivated Preoffer Employee Document",
                userId,
                ct);

            existing.ReasonId = auditId;
            await _repo.UpdateAsync(existing, ct);

            return true;
        }
        #endregion

        #region Get Methods

        public async Task<IEnumerable<PreofferEmployeeDocumentDataDto>> GetPreofferEmployeeDocumentsByUserIdAsync(int userId, CancellationToken ct)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            var data = await _repo.GetByUserIdAsync(userId, ct);

            return data.Select(x => new PreofferEmployeeDocumentDataDto
            {
                PreofferEmpDocId = x.PreofferEmpDocId,
                PreofferCompanyDocId = x.PreofferCompanyDocId,
                UserId = x.UserId,
                UserName = x.User?.UserName,
                FilePath = x.FilePath,
                FileName = x.FileName??"",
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

        public async Task<IEnumerable<PreofferEmployeeDocGetDto>> GetPreofferEmployeeDocumentsWithMasterAsync(int userId, CancellationToken ct)
        {
            if (userId<=0)
                throw new ArgumentException("UserId must have positive values.");
            var user= await _userManagement.GetByIdAsync(userId, ct);
            if(user==null)
                throw new KeyNotFoundException($"User with Id {userId} not found.");
            List<PreofferCompanyDocGetDto> preofferCompanyDocGetDtos = new List<PreofferCompanyDocGetDto>();
            List<PreofferEmployeeDocGetDto> preofferEmpDocGetDtos = new List<PreofferEmployeeDocGetDto>();
            var docMasterIds = _documentTypeMasterRepo.GetDocumentTypeMastersIdQueryable(null, ct);
            var items = await docMasterIds.ToListAsync(ct);
            if (items == null || items.Count == 0)
            {
                return new List<PreofferEmployeeDocGetDto>();
            }
            foreach (var item in items)
            {
                PreofferCompanyDocGetDto documentTypeMasterGetDto = new PreofferCompanyDocGetDto
                {
                    DocumentTypeMasterId = item.DocumentTypeMasterId,
                    DocumentTypeMasterName = item.DocumentTypeMasterName,
                    DocumentTypes = new List<PreofferCompanyDocTypeGetDto>()
                };
                var docCompItems = _preofferCompanyDocumentRepo.QueryPreofferCompanyDocumentsWithMaster(user.CompanyId, item.DocumentTypeMasterId);
              
                documentTypeMasterGetDto.DocumentTypes = docCompItems.Select(d => new PreofferCompanyDocTypeGetDto
                {
                    PreofferCompanyDocId = d.PreofferCompanyDocId,
                    DocumentTypeId = d.DocumentTypeId,
                    DocumentTypeName = d.DocumentTypeName,
                    CreatedAt = d.CreatedAt
                })
    .ToList();
                preofferCompanyDocGetDtos.Add(documentTypeMasterGetDto);
            }
            foreach(var masterDto in preofferCompanyDocGetDtos)
            {
                PreofferEmployeeDocGetDto preofferEmployeeDocGetDto = new PreofferEmployeeDocGetDto
                {
                    DocumentTypeMasterId = masterDto.DocumentTypeMasterId,
                    DocumentTypeMasterName = masterDto.DocumentTypeMasterName,
                    DocumentTypes = new List<PreofferEmployeeDocumentDataDto>()
                };
                foreach (var companyDoc in masterDto.DocumentTypes)
                {
                    var empDocs = await GetPreofferEmployeeDocumentsWithMastersync(userId, masterDto.DocumentTypeMasterId, ct);
                    if (empDocs != null && empDocs.Any())
                    {
                        foreach (var empDoc in empDocs)
                        {
                            PreofferEmployeeDocumentDataDto empDocDto = new PreofferEmployeeDocumentDataDto
                            {
                                PreofferEmpDocId = empDoc.PreofferEmpDocId,
                                PreofferCompanyDocId = empDoc.PreofferCompanyDocId,
                                UserId = empDoc.UserId,
                                UserName = empDoc.UserName,
                                FilePath = empDoc.FilePath,
                                FileName = empDoc.FileName ?? "",
                                DocStatusId = empDoc.DocStatusId,
                                DocStatusName = empDoc.DocStatusName,
                                CreatedBy = empDoc.CreatedBy,
                                CreatedByName = empDoc.CreatedByName,
                                CreatedAt = empDoc.CreatedAt,
                                EditedBy = empDoc.EditedBy,
                                EditedByName = empDoc.EditedByName,
                                EditedAt = empDoc.EditedAt,
                                IsActive = empDoc.IsActive,
                                ReasonId = empDoc.ReasonId,
                                DocumentTypeName = empDoc.DocumentTypeName,
                                Reason = empDoc.Reason
                            };
                            preofferEmployeeDocGetDto.DocumentTypes.Add(empDocDto);
                        }
                    }
                }
                preofferEmpDocGetDtos.Add(preofferEmployeeDocGetDto);
            }

            return preofferEmpDocGetDtos;
        }


        public async Task<IEnumerable<PreofferEmployeeDocumentDataDto>> GetPreofferEmployeeDocumentsWithMastersync(int userId,int docMasterId, CancellationToken ct)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            var data = await _repo.GetByUserWithDocumentsAsync(userId, docMasterId, ct);

            return data.Select(x => new PreofferEmployeeDocumentDataDto
            {
                PreofferEmpDocId = x.PreofferEmpDocId,
                PreofferCompanyDocId = x.PreofferCompanyDocId,
                DocumentTypeId = x.PreofferCompanyDoc?.DocumentTypeId ?? 0,
                DocumentTypMastereId = x.PreofferCompanyDoc?.DocumentType?.DocumentTypeMasterId ?? 0,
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



        public async Task<PreofferEmployeeDocumentDataDto> GetPreofferEmployeeDocumentByIdAsync(long id, CancellationToken ct)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid PreofferEmpDocId.", nameof(id));

            var entity = await _repo.GetByIdAsync(id, ct)
                ?? throw new KeyNotFoundException($"PreofferEmployeeDocument ID {id} not found.");

            return new PreofferEmployeeDocumentDataDto
            {
                PreofferEmpDocId = entity.PreofferEmpDocId,
                PreofferCompanyDocId = entity.PreofferCompanyDocId,
                UserId = entity.UserId,
                UserName = entity.User?.UserName,
                FilePath = entity.FilePath,
                FileName = entity.FileName,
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

        private static object ToAuditObject(PreofferEmployeeDocument entity)
        {
            return new
            {
                entity.PreofferEmpDocId,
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
        private static object ToAuditApprovalObject(PreofferApproval entity)
        {
            return new
            {
                entity.PreofferEmpDocId,
                entity.ApprovalDate,
                entity.ApprovalStatusId,
                ApprovalStatusName = entity.ApprovalStatus?.StatusAction ?? string.Empty,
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
        #endregion
    }
}
