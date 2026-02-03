using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.LeaveManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Domain.Models.DTOs.EmployeeBank;
using HRMS_Domain.Models.DTOs.EmployeeReference;
using HRMS_Domain.Models.DTOs.IdentificationDetail;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Auth;
using HRMS_Infrastructure.Interfaces.Masters;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.Masters;
using HRMS_Infrastructure.Repository.UserManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Org.BouncyCastle.Cms;
using SendGrid.Helpers.Errors.Model;
using SendGrid.Helpers.Mail;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.IO;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;


namespace HRMS_Application.Services.UserManagement
{
    public class UserManagementService : IUserManagementService
    {
        private readonly CurrentUserAccessor _currentUser;
        private readonly IUserManagement _userManagement;
        private readonly IAuditRepository _auditRepository;
        private readonly IPersonalData _personalDataRepo;
        private readonly IDrivingData _drivingDataRepo;
        private readonly IMedicalData _medicalDataRepo;
        private readonly IPassportData _passportDataRepo;
        private readonly IPreviousEmployment _experienceRepo;
        private readonly IEmployeePrefix _employeePrefixRepo;
        private readonly PasswordResetOptions _resetOpt;
        private readonly IEmailSender _emailSender;
        private readonly IMaritalData _maritalData;
        private readonly IServiceProvider _serviceProvider; // Use service provider for lazy resolution
        
        public UserManagementService(IUserManagement userManagement, IAuditRepository auditRepository, CurrentUserAccessor currentUser, IPersonalData personalDataRepo, IDrivingData drivingDataRepo, IMedicalData medicalDataRepo, IPassportData passportDataRepo, IPreviousEmployment experienceRepo,IEmployeePrefix employeePrefix, IOptions<PasswordResetOptions> resetOpt,IEmailSender emailSender,IMaritalData maritalData,IServiceProvider serviceProvider)
        {
            _userManagement = userManagement;
            _auditRepository = auditRepository;
            _currentUser = currentUser;

            _personalDataRepo = personalDataRepo;
            _drivingDataRepo = drivingDataRepo;
            _medicalDataRepo = medicalDataRepo;
            _passportDataRepo = passportDataRepo;
            _experienceRepo = experienceRepo;
            _employeePrefixRepo = employeePrefix;
            _resetOpt = resetOpt.Value;
            _emailSender = emailSender;

            _maritalData = maritalData;
            _serviceProvider = serviceProvider;
        }

        #region Helpers
        // Validate new user dto values
        public static void ValidateUserInputDtoDetails(UserInDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid user data.");
            if (string.IsNullOrWhiteSpace(dto.UserName))
                throw new ArgumentException("UserName cannot be empty.", nameof(dto.UserName));
            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Email cannot be empty.", nameof(dto.Email));
            if (string.IsNullOrWhiteSpace(dto.PersonalEmail))
                throw new ArgumentException("Personal cannot be empty.", nameof(dto.PersonalEmail));

            var mustBeGreaterThanZero = new List<string>();
            var mustBeNonEmptyGuid = new List<string>();
            if (dto.CompanyId == Guid.Empty) mustBeNonEmptyGuid.Add(nameof(dto.CompanyId));
            // Numeric > 0 validations
            if (dto.RoleId <= 0) mustBeGreaterThanZero.Add(nameof(dto.RoleId));
            
            if (dto.BranchId <= 0) mustBeGreaterThanZero.Add(nameof(dto.BranchId));
            if (dto.DepartmentId <= 0) mustBeGreaterThanZero.Add(nameof(dto.DepartmentId));
            if (dto.TeamId <= 0) mustBeGreaterThanZero.Add(nameof(dto.TeamId));
            if (dto.ShiftId <= 0) mustBeGreaterThanZero.Add(nameof(dto.ShiftId));

            if (dto.DesignationId <= 0) mustBeGreaterThanZero.Add(nameof(dto.DesignationId));
            if (dto.ReportingTo <= 0) mustBeGreaterThanZero.Add(nameof(dto.ReportingTo));
            if (dto.EmpTypeId <= 0) mustBeGreaterThanZero.Add(nameof(dto.EmpTypeId));
            if(dto.GradeId <= 0) mustBeGreaterThanZero.Add(nameof(dto.GradeId));
            // Guid non-empty validation
            

            if (mustBeGreaterThanZero.Count > 0 || mustBeNonEmptyGuid.Count > 0)
            {
                var messages = new List<string>();
                if (mustBeGreaterThanZero.Count > 0)
                    messages.Add($"{string.Join(", ", mustBeGreaterThanZero)} must be greater than zero.");
                if (mustBeNonEmptyGuid.Count > 0)
                    messages.Add($"{string.Join(", ", mustBeNonEmptyGuid)} must be a non-empty GUID.");

                throw new ArgumentException(string.Join(" ", messages));
            }
        }
       
        // Validate existing user dto values
        public static void ValidateUserInputDtoDetails(UserUpdateInDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid user data.");

            var mustBeGreaterThanZero = new List<string>();
            var mustBeNonEmptyGuid = new List<string>();
            // Guid non-empty validation
            if (dto.CompanyId == Guid.Empty) mustBeNonEmptyGuid.Add(nameof(dto.CompanyId));

            // Numeric > 0 validations
            if (dto.RoleId <= 0) mustBeGreaterThanZero.Add(nameof(dto.RoleId));
           
            
            if (dto.BranchId <= 0) mustBeGreaterThanZero.Add(nameof(dto.BranchId));
            if (dto.DepartmentId <= 0) mustBeGreaterThanZero.Add(nameof(dto.DepartmentId));
            if (dto.TeamId <= 0) mustBeGreaterThanZero.Add(nameof(dto.TeamId));
            if (dto.ShiftId <= 0) mustBeGreaterThanZero.Add(nameof(dto.ShiftId));
      

            if (dto.ReportingTo <= 0) mustBeGreaterThanZero.Add(nameof(dto.ReportingTo));
            if (dto.EmpTypeId <= 0) mustBeGreaterThanZero.Add(nameof(dto.EmpTypeId));
          
            if (mustBeGreaterThanZero.Count > 0 || mustBeNonEmptyGuid.Count > 0)
            {
                var messages = new List<string>();
                if (mustBeGreaterThanZero.Count > 0)
                    messages.Add($"{string.Join(", ", mustBeGreaterThanZero)} must be greater than zero.");
                if (mustBeNonEmptyGuid.Count > 0)
                    messages.Add($"{string.Join(", ", mustBeNonEmptyGuid)} must be a non-empty GUID.");

                throw new ArgumentException(string.Join(" ", messages));
            }
        }
        public static string ToUpper(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Employee code is required.", nameof(code));
            return code.Trim().ToUpperInvariant();
        }

        private static readonly Regex EmployeeCodePattern = new("^[A-Z0-9_-]{3,10}$", RegexOptions.Compiled);
        // Generate a secure random password
        private static string GenerateSecurePassword(int length = 12)
        {
            if (length < 4)
                throw new ArgumentOutOfRangeException(nameof(length), "Password length must be at least 4.");

            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string specials = "!@#$%&*?";

            string allChars = upper + lower + digits + specials;

            var password = new char[length];
            int i = 0;

            // Ensure at least one of each required type
            password[i++] = upper[RandomNumberGenerator.GetInt32(upper.Length)];
            password[i++] = lower[RandomNumberGenerator.GetInt32(lower.Length)];
            password[i++] = digits[RandomNumberGenerator.GetInt32(digits.Length)];
            password[i++] = specials[RandomNumberGenerator.GetInt32(specials.Length)];

            // Fill remaining characters
            for (; i < length; i++)
                password[i] = allChars[RandomNumberGenerator.GetInt32(allChars.Length)];

            // Crypto-safe Fisher–Yates shuffle
            for (int n = password.Length - 1; n > 0; n--)
            {
                int j = RandomNumberGenerator.GetInt32(n + 1); // [0, n]
                (password[n], password[j]) = (password[j], password[n]);
            }

            return new string(password);
        }
        public void NormalizeAndValidate(UserInDto dto)
        {

            dto.IsProbation ??= false;
            dto.IsConfirmed ??= false;


            if (dto.IsConfirmed == true)
            {
                dto.IsProbation = false;
                if (dto.ConfirmedDate is null)
                    throw new ValidationException("ConfirmedDate is required when IsConfirmed is true.");

                if (dto.JoiningDate is not null && dto.ConfirmedDate < dto.JoiningDate)
                    throw new ValidationException("ConfirmedDate cannot be before JoiningDate.");
            }
            else
            {

                dto.ConfirmedDate = null;


                if (dto.IsProbation == true)
                {
                    if (dto.ProbationMonths is null or <= 0)
                        throw new ValidationException("ProbationMonths must be > 0 when IsProbation is true.");
                }
                else
                {

                    dto.ProbationMonths = null;
                }
            }


            if (dto.RelievedDate is not null)
            {
                if (dto.JoiningDate is not null && dto.RelievedDate < dto.JoiningDate)
                    throw new ValidationException("RelievedDate cannot be before JoiningDate.");
                if (dto.ConfirmedDate is not null && dto.RelievedDate < dto.ConfirmedDate)
                    throw new ValidationException("RelievedDate cannot be before ConfirmedDate.");
            }
        }
        public void NormalizeAndValidate(UserUpdateInDto dto)
        {

            dto.IsProbation ??= false;
            dto.IsConfirmed ??= false;


            if (dto.IsConfirmed == true)
            {
                dto.IsProbation = false;
                if (dto.ConfirmedDate is null)
                    throw new ValidationException("ConfirmedDate is required when IsConfirmed is true.");

                if (dto.JoiningDate is not null && dto.ConfirmedDate < dto.JoiningDate)
                    throw new ValidationException("ConfirmedDate cannot be before JoiningDate.");
            }
            else
            {

                dto.ConfirmedDate = null;


                if (dto.IsProbation == true)
                {
                    if (dto.ProbationMonths is null or <= 0)
                        throw new ValidationException("ProbationMonths must be > 0 when IsProbation is true.");
                }
                else
                {

                    dto.ProbationMonths = null;
                }
            }


            if (dto.RelievedDate is not null)
            {
                if (dto.JoiningDate is not null && dto.RelievedDate < dto.JoiningDate)
                    throw new ValidationException("RelievedDate cannot be before JoiningDate.");
                if (dto.ConfirmedDate is not null && dto.RelievedDate < dto.ConfirmedDate)
                    throw new ValidationException("RelievedDate cannot be before ConfirmedDate.");
            }
        }

        #endregion

        public async Task<IEnumerable<UserDto>> GetUserListAsync(Guid? companyId,
     int? branchId, int? userId, string? userName,
     int? departmentId, int? teamId, int? reportingToId,
     bool? isActive, CancellationToken ct)
        {
            Guard.ValidateIds(new Dictionary<string, int?>
            {
                { nameof(branchId), branchId },
                { nameof(userId), userId },
                { nameof(departmentId), departmentId },
                { nameof(teamId), teamId },
                { nameof(reportingToId), reportingToId }
            });

            var users = await _userManagement.GetUserListAsync(companyId, branchId, userId, userName,
                departmentId, teamId, reportingToId, isActive, ct);

            var reasonIds = users
       .Where(u => u.ReasonId.HasValue)
       .Select(u => u.ReasonId!.Value)
       .Distinct()
       .ToList();

            var reasons = reasonIds.Any()
        ? await _auditRepository.GetAuditLogs(reasonIds, ct)
        : new List<AuditLog>();

            var reasonDict = reasons
     .DistinctBy(r => r.AuditId)
     .ToDictionary(r => r.AuditId, r => r.AuditInfo);

            var result = users.Select(u => new UserDto
            {
                UserId = u.UserId,
                UserName = u.UserName,
                Email = u.Email,
                EmployeeCode = u.EmployeeCode,

                CompanyId = u.CompanyId,
                CompanyName = u.Company?.Name,

                RoleId = u.RoleId,
                RoleName = u.Role?.RoleName,

                BranchId = u.BranchId,
                BranchName = u.Branch?.BranchName,

                DepartmentId = u.DepartmentId,
                DepartmentName = u.Department?.DepartmentName,

                TeamId = u.TeamId,
                TeamName = u.Team?.TeamName,

                DesignationId = u.DesignationId,
                Designation = u.Designation?.DesignationName,

                ReportingTo = u.ReportingTo,
                ReportingToName = u.ReportingToNavigation?.UserName,

                ShiftId = u.ShiftId,
                ShiftName = u.Shift?.ShiftName,
                StartTime = u.Shift?.StartTime,
                EndTime = u.Shift?.EndTime,

                CreatedBy = u.CreatedBy,
                CreatedByName = u.CreatedByNavigation?.UserName,

                EditedBy = u.EditedBy,
                EditedByName = u.EditedByNavigation?.UserName,

                CreatedAt = u.CreatedAt,
                EditedAt = u.EditedAt,

                ReasonId = u.ReasonId,
                ReasonName = u.ReasonId.HasValue && reasonDict.TryGetValue(u.ReasonId.Value, out var reasonName)
                        ? reasonName
                        : null,

                IsActive = u.IsActive,
                IsProbation = u.IsProbation,
                IsConfirmed = u.IsConfirmed,
                ConfirmedDate = u.ConfirmedDate,
                RelievedDate = u.RelievedDate,
                JoiningDate = u.JoiningDate,
                ProbationMonths = u.ProbationMonths,
                EmpTypeId = u.EmpTypeId,
                EmpTypeName = u.EmpType?.EmpTypeName,
                Gender = u.Gender,
                FirstLogin=u.FirstLogin,
                PersonalEmail=u.PersonalEmail,
                GradeId = u.GradeId,
                GradeCode = u.Grade?.GradeCode,
                GradeName = u.Grade?.GradeName
            });

            return result;
        }

        public async Task<int> CreateUserAsync(UserInDto dto, CancellationToken ct)
        {
            // Validate the new user inputs
            ValidateUserInputDtoDetails(dto);
            int loogedUserId = _currentUser.UserIdInt();
            if (loogedUserId <= 0)
                throw new ArgumentException("Invalid user information in token.");
            
            var superAdminRoles = await _userManagement.GetSuperAdminRolesAsync(dto.CompanyId, ct);
            if (superAdminRoles != null && superAdminRoles.Any(r => r.RoleId == dto.RoleId))
                throw new ForbiddenException("You are not allowed to create users with a Super Admin role.");
            var companyRoles = await _userManagement.GetRolesAsync(dto.CompanyId, ct);
            if (companyRoles == null || !companyRoles.Any(r => r.RoleId == dto.RoleId))
                throw new ArgumentException("Invalid RoleId for the specified CompanyId.", nameof(dto.RoleId));
            var existPrefix = await _employeePrefixRepo.GetPrefixesAsync(dto.CompanyId, dto.EmpTypeId);
            if (!existPrefix.Any())
                throw new ArgumentException($"No active prefix configured for Company & Employee type");
            var prefix = existPrefix.FirstOrDefault();
            if (prefix == null)
                throw new InvalidOperationException("Prefix configuration not found. Cannot generate Employee Code.");

            int nextNumber = prefix.Sequence + 1;
            string employeeCode = $"{prefix.Prefix}{nextNumber:D3}";

            var normalizedUserName = Guard.Normalize(dto.UserName);
            var normalizedEmail = Guard.Normalize(dto.Email)?.ToLowerInvariant();
            var normalizedPersonalEmail = Guard.Normalize(dto.PersonalEmail)?.ToLowerInvariant();
            var normalizedEmployeeCode = Guard.Normalize(employeeCode);
            if(normalizedEmail != null)
            {
                bool resultEmail = false;
                resultEmail= await _userManagement.ExistsUserEmailAsync(normalizedEmail);
                if (resultEmail)
                    throw new InvalidOperationException("Email already exists.");
            }
            
            if (normalizedPersonalEmail != null)
            {
                bool personalEmail = false;
                personalEmail = await _userManagement.ExistsUserPersonalEmailAsync(normalizedPersonalEmail);
                if(personalEmail)
                    throw new InvalidOperationException("Personal Email already exists.");
            }
                
            if(normalizedEmployeeCode != null)
            {
                bool existEmployeeCode = false;
                existEmployeeCode = await _userManagement.ExistsUserEmployeeCodeAsync(normalizedEmployeeCode);
                if (existEmployeeCode)
                    throw new InvalidOperationException("EmployeeCode already exists.");
            }
           
            if (string.IsNullOrWhiteSpace(normalizedUserName))
                throw new ArgumentException("UserName is required.", nameof(dto.UserName));
            if (string.IsNullOrWhiteSpace(normalizedEmail))
                throw new ArgumentException("Email is required.", nameof(dto.Email));
            if (string.IsNullOrWhiteSpace(normalizedPersonalEmail))
                throw new ArgumentException("Personal Email is required.", nameof(dto.PersonalEmail));

            if (!string.IsNullOrWhiteSpace(normalizedEmployeeCode) && normalizedEmployeeCode.Length > 10)
                throw new ArgumentException("EmployeeCode cannot be more than 10 characters.", nameof(employeeCode));

            if(dto.IsProbation==true && (dto.ProbationMonths is null or <=0))
                throw new ArgumentException("ProbationMonths must be > 0 when IsProbation is true.", nameof(dto.ProbationMonths));
            if(dto.IsConfirmed==true && dto.ConfirmedDate is null)
                throw new ArgumentException("ConfirmedDate is required when IsConfirmed is true.", nameof(dto.ConfirmedDate));
            if(dto.IsConfirmed==true && dto.JoiningDate is not null && dto.ConfirmedDate < dto.JoiningDate)
                throw new ArgumentException("ConfirmedDate cannot be before JoiningDate.", nameof(dto.ConfirmedDate));
            if(dto.IsProbation==true && dto.IsConfirmed==true)
                throw new ArgumentException("IsProbation cannot be true when IsConfirmed is true.", nameof(dto.IsProbation));

            NormalizeAndValidate(dto);
            var plainPassword = GenerateSecurePassword();
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(plainPassword);
           
            var user = new User
            {
                CreatedAt = DateTime.UtcNow,
                CreatedBy = loogedUserId,
                UserName = normalizedUserName!,
                Email = normalizedEmail!,
                Password = hashedPassword,
                EmployeeCode = normalizedEmployeeCode?.ToUpperInvariant()
               ?? throw new ArgumentException("Employee code cannot be null or empty.", nameof(normalizedEmployeeCode)),
                CompanyId = dto.CompanyId,
                RoleId = dto.RoleId,
                BranchId = dto.BranchId,
                DepartmentId = dto.DepartmentId,
                TeamId = dto.TeamId,
                DesignationId = dto.DesignationId,
                ReportingTo = dto.ReportingTo,
                ShiftId = dto.ShiftId,
                IsProbation = dto.IsProbation ?? false,
                ProbationMonths = dto.ProbationMonths,
                IsConfirmed = dto.IsConfirmed ?? false,
                ConfirmedDate = (dto.IsConfirmed == true && dto.ConfirmedDate.HasValue)? dto.ConfirmedDate: null,
                JoiningDate = dto.JoiningDate,
                IsActive = true,
                EmpTypeId = dto.EmpTypeId,               
                Gender = !string.IsNullOrWhiteSpace(dto.Gender) ? dto.Gender : "N/A",
                FirstLogin = true,
                PersonalEmail = dto.PersonalEmail,
                GradeId = dto.GradeId,
                TempUserId = dto.TempUserId
            };

            var userId = await _userManagement.AddAsync(user, ct);
            if(userId <= 0)
                throw new InvalidOperationException("Failed to create user.");
            AppLogger.Info($"Created new user with UserId={userId}, EmployeeCode={normalizedEmployeeCode}, CompanyId={dto.CompanyId}.Done by {loogedUserId}");
            if (dto.EmpTypeId!=null)
              await _employeePrefixRepo.UpdateSequenceAsync(dto.CompanyId,(int)dto.EmpTypeId, nextNumber, _currentUser.UserIdInt(), ct);
            
            //var emailBody = EmailTemplates.BuildUserCreationEmail(
            //          userName: user.UserName, ToUpper(normalizedEmployeeCode),user.Email, plainPassword, _resetOpt.BaseUrl
            //      );
            //await _emailSender.SendEmailAsync(user.PersonalEmail, "New user created", emailBody, ct);

            var auditId = await _auditRepository.AddAsync(nameof(User), userId.ToString(), null, ToDto(user), "Created new user", loogedUserId, ct);
            user.ReasonId = auditId;
            await _userManagement.UpdateAsync(user, ct);

            var emailConfig = await _currentUser.GetEmailConfigurationAsync(
               dto.CompanyId,
               null,
               ModuleConstants.UserManagement,
               ModuleConstants.UserCreation,
               ct);

            if (emailConfig == null)
                return userId;
            string htmlBody = emailConfig.Body
                   .Replace("{userName}", user.UserName)
                   .Replace("{employeeCode}", ToUpper(normalizedEmployeeCode) ?? string.Empty)
                   .Replace("{email}", user.Email ?? string.Empty)
                   .Replace("{tempPassword}", plainPassword?? string.Empty)
                   .Replace("{loginUrl}", _resetOpt.BaseUrl ?? string.Empty)
                   .Replace("{DateTime.UtcNow.Year}", DateTime.UtcNow.Year.ToString());
            string subject = emailConfig.Subject;

            try { 
            await _emailSender.SendEmail(
                    user.PersonalEmail,
                    subject,
                    htmlBody,
                    emailConfig.ToAddress,
                    emailConfig.CcAddress,
                    emailConfig.BccAddress,
                    emailConfig.FromAddress,
                    emailConfig.FromName,
                    ct);
            AppLogger.Info($"Sent user creation email to {user.PersonalEmail} for UserId={userId}");
            }catch(Exception ex)
            {
                AppLogger.Error($"Failed to send user creation email to {user.PersonalEmail} for UserId={userId}: {ex.Message}", ex);
            }

            // Credit Leave Entitlement for the created User
            AppLogger.Info($"Attempting to credit leave entitlement for newly created UserId={userId}");
            try
            {
                // Lazy resolve ILeaveManagerService to avoid circular dependency
                var leaveManagerService = _serviceProvider.GetService(typeof(ILeaveManagerService)) as ILeaveManagerService;
                if (leaveManagerService != null)
                {
                    var leaveEntitlement = await leaveManagerService.CreditEmployeeLeave(new CreditLeaveRequest { EmpId = userId }, loogedUserId);
                    AppLogger.Info($"Successfully credited leave entitlement for UserId={userId}");
                }
                else
                {
                    AppLogger.Info($"ILeaveManagerService not available. Skipping leave entitlement credit for UserId={userId}");
                }
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Failed to credit leave entitlement for UserId={userId}: {ex.Message}", ex);
            }

            return userId;
        }
     
        public async Task<bool> UpdateUserAsync(UserUpdateInDto dto, CancellationToken ct)
        {
            int loogedUserId = _currentUser.UserIdInt();
            if (loogedUserId <= 0)
                throw new ArgumentException("Invalid user information in token.");
            ValidateUserInputDtoDetails(dto);

            var superAdminRoles = await _userManagement.GetSuperAdminRolesAsync(dto.CompanyId, ct);
            if (superAdminRoles != null && superAdminRoles.Any(r => r.RoleId == dto.RoleId))
                throw new ForbiddenException("You are not allowed to update users with a Super Admin role.");
            var companyRoles = await _userManagement.GetRolesAsync(dto.CompanyId, ct);
            if (companyRoles == null || !companyRoles.Any(r => r.RoleId == dto.RoleId))
                throw new ArgumentException("Invalid RoleId for the specified CompanyId.", nameof(dto.RoleId));

            var user = await _userManagement.GetByIdAsync(dto.UserId, ct);
            if (user == null) throw new KeyNotFoundException($"User with ID {dto.UserId} not found.");

            var normalizedUserName = Guard.Normalize(dto.UserName);
            var normalizedEmail = Guard.Normalize(dto.Email)?.ToLowerInvariant();
            var normalizedPersonalEmail = Guard.Normalize(dto.PersonalEmail)?.ToLowerInvariant();
            if(normalizedEmail!=null)
            if (await _userManagement.ExcludeUserEmailExistsAsync(normalizedEmail, dto.UserId))
                throw new InvalidOperationException("Email already exists.");
            if (normalizedPersonalEmail != null)
                if (await _userManagement.ExcludeUserPersonalEmailAsync(normalizedPersonalEmail, dto.UserId))
                throw new InvalidOperationException("Personal Email already exists.");
       
            if (string.IsNullOrWhiteSpace(normalizedUserName))
                throw new ArgumentException("UserName is required.", nameof(dto.UserName));
            if (string.IsNullOrWhiteSpace(normalizedEmail))
                throw new ArgumentException("Email is required.", nameof(dto.Email));
            if (string.IsNullOrWhiteSpace(normalizedPersonalEmail))
                throw new ArgumentException("Email is required.", nameof(dto.PersonalEmail));

           
            if (dto.IsProbation == true && (dto.ProbationMonths is null or <= 0))
                throw new ArgumentException("ProbationMonths must be > 0 when IsProbation is true.", nameof(dto.ProbationMonths));
            if (dto.IsConfirmed == true && dto.ConfirmedDate is null)
                throw new ArgumentException("ConfirmedDate is required when IsConfirmed is true.", nameof(dto.ConfirmedDate));
            if (dto.IsConfirmed == true && dto.JoiningDate is not null && dto.ConfirmedDate < dto.JoiningDate)
                throw new ArgumentException("ConfirmedDate cannot be before JoiningDate.", nameof(dto.ConfirmedDate));
            if (dto.IsProbation == true && dto.IsConfirmed == true)
                throw new ArgumentException("IsProbation cannot be true when IsConfirmed is true.", nameof(dto.IsProbation));

            NormalizeAndValidate(dto);
            var oldUserSnapshot = user;
            user.UserName = normalizedUserName;
            user.Email = normalizedEmail;
            user.CompanyId = dto.CompanyId;
            user.RoleId = dto.RoleId;
            user.BranchId = dto.BranchId;
            user.DepartmentId = dto.DepartmentId;
            user.TeamId = dto.TeamId;
            user.DesignationId = dto.DesignationId;
            user.ReportingTo = dto.ReportingTo;
            user.ShiftId = dto.ShiftId;
            user.IsActive = dto.IsActive;
            user.EmpTypeId = dto.EmpTypeId;
            user.EditedAt = DateTime.UtcNow;
            user.EditedBy = loogedUserId;
            user.IsProbation = dto.IsProbation ?? user.IsProbation;
            user.ProbationMonths = dto.ProbationMonths;
            user.IsConfirmed = dto.IsConfirmed ?? user.IsConfirmed;
            user.ConfirmedDate = (dto.IsConfirmed == true && dto.ConfirmedDate.HasValue) ? dto.ConfirmedDate : null;
            user.Gender = !string.IsNullOrWhiteSpace(dto.Gender) ? dto.Gender : "N/A";
            user.PersonalEmail = dto.PersonalEmail;
            user.GradeId = dto.GradeId;


            await _userManagement.UpdateAsync(user, ct);

            var auditId = await _auditRepository.AddAsync(nameof(User), user.UserId.ToString(),
            ToDto(oldUserSnapshot), ToDto(user), dto.ReasonToEdit ?? "Updated user", loogedUserId, ct);
            user.ReasonId = auditId;
            await _userManagement.UpdateAsync(user, ct);
            AppLogger.Info($"Updated user with UserId={user.UserId}, EmployeeCode={user.EmployeeCode}, CompanyId={dto.CompanyId}. Done by {loogedUserId}");
            return true;
        }

        public async Task<bool> DeleteUserAsync(int userId, int deletedBy, string reasonText, CancellationToken ct)
        {
            if (deletedBy <= 0)
                throw new ArgumentException("DeletedBy is required.");
            var user = await _userManagement.GetByIdAsync(userId, ct);
            if (user == null) throw new KeyNotFoundException("User not found.");
            var oldUserSnapshot = user;
            user.IsActive = false;
            user.EditedBy = deletedBy;
            user.EditedAt = DateTime.UtcNow;

            await _userManagement.UpdateAsync(user, ct);

            var auditId = await _auditRepository.AddAsync(nameof(User), user.UserId.ToString(),
            ToDto(oldUserSnapshot), ToDto(user), reasonText ?? "Soft deleted user", deletedBy, ct);
            user.ReasonId = auditId;
            await _userManagement.UpdateAsync(user, ct);

            return true;
        }

        public async Task<PagedResult<UserDto>> GetUserListPagedAsync(Guid? CompanyId, 
    string? searchText,
    int? UserId=null,
    int? pageNo = null,
    int? pageSize = null,
    bool? isActive = null,
    short? branchId = null,
    CancellationToken ct = default)
        {
            var userslist = _userManagement.GetUserListQueryable(companyId: CompanyId, searchText,
        branchId: branchId,
        userId: UserId,
        userName: null,
        departmentId: null,
        teamId: null,
        reportingToId: null,
        isActive: isActive);

            var totalCount = await userslist.CountAsync(ct);


            //   var users = await userslist
            //.OrderBy(u => u.UserId) 
            //.Skip((pageNo - 1) * pageSize)
            //.Take(pageSize)
            //.ToListAsync(ct);

            List<User> users;
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {

                users = await userslist
                    .OrderByDescending(u => u.UserId)
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToListAsync(ct);
            }
            else
            {

                users = await userslist
                   .OrderByDescending(u => u.UserId)
                   .ToListAsync(ct);
            }


            var reasonIds = users.Where(u => u.ReasonId.HasValue)
                .Select(u => u.ReasonId!.Value)
                .Distinct()
                .ToList();

            var reasons = reasonIds.Any()
                ? await _auditRepository.GetAuditLogs(reasonIds, ct)
                : new List<AuditLog>();

            var reasonDict = reasons
                .DistinctBy(r => r.AuditId)
                .ToDictionary(r => r.AuditId, r => r.AuditInfo);


            var result = users.Select(u => new UserDto
            {
                UserId = u.UserId,
                UserName = u.UserName,
                Email = u.Email,
                EmployeeCode = u.EmployeeCode,
                
                CompanyId = u.CompanyId,
                CompanyName = u.Company?.Name,
                
                RoleId = u.RoleId,
                RoleName = u.Role?.RoleName,
                
                BranchId = u.BranchId,
                BranchName = u.Branch?.BranchName,
                
                DepartmentId = u.DepartmentId,
                DepartmentName = u.Department?.DepartmentName,
                
                DesignationId=u.DesignationId,
                Designation=u.Designation?.DesignationName,
                
                ReportingTo = u.ReportingTo,
                ReportingToName = u.ReportingToNavigation?.UserName,
                
                TeamId = u.TeamId,
                TeamName = u.Team?.TeamName,
                
                ShiftId = u.ShiftId,
                ShiftName = u.Shift?.ShiftName,
                
                CreatedBy = u.CreatedBy,
                CreatedByName = u.CreatedByNavigation?.UserName,
               
                EditedBy = u.EditedBy,
                EditedByName = u.EditedByNavigation?.UserName,
                
                CreatedAt = u.CreatedAt,
                EditedAt = u.EditedAt,
                
                ReasonId = u.ReasonId,
                ReasonName = u.ReasonId.HasValue && reasonDict.TryGetValue(u.ReasonId.Value, out var reasonName) ? reasonName : null,
                
                IsActive = u.IsActive,

                IsProbation = u.IsProbation,
                IsConfirmed = u.IsConfirmed,
                ConfirmedDate = u.ConfirmedDate,
                RelievedDate = u.RelievedDate,
                JoiningDate = u.JoiningDate,
                ProbationMonths = u.ProbationMonths,

                EmpTypeId = u.EmpTypeId,
                EmpTypeName = u.EmpType?.EmpTypeName,
                Gender = u.Gender,

                PersonalEmail=u.PersonalEmail,
                FirstLogin=u.FirstLogin,
                GradeId = u.GradeId,
                GradeCode = u.Grade?.GradeCode,
                GradeName = u.Grade?.GradeName
            });

            return new PagedResult<UserDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        public async Task<IEnumerable<UserDto>> GetReportListAsync(
    Guid companyId,
    int? branchId,
    int? departmentId,
    CancellationToken ct)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.", nameof(companyId));

            // fetch users with companyId + optional filters
            var users = await _userManagement.GetUserListAsync(
                companyId: companyId,
                branchId: branchId,
                userId: null,
                userName: null,
                departmentId: departmentId,
                teamId: null,
                reportingToId: null,
                isActive: null,
                ct: ct);


            users = users.Where(u =>
         !string.IsNullOrWhiteSpace(u.Role?.RoleName) &&
         !u.Role.RoleName.Contains("user", StringComparison.OrdinalIgnoreCase));

            var reasonIds = users
                .Where(u => u.ReasonId.HasValue)
                .Select(u => u.ReasonId!.Value)
                .Distinct()
                .ToList();

            var reasons = reasonIds.Any()
                ? await _auditRepository.GetAuditLogs(reasonIds, ct)
                : new List<AuditLog>();

            var reasonDict = reasons
                .DistinctBy(r => r.AuditId)
                .ToDictionary(r => r.AuditId, r => r.AuditInfo);

            // map to DTO
            var result = users.Select(u => new UserDto
            {
                UserId = u.UserId,
                UserName = u.UserName,
                Email = u.Email,
                EmployeeCode = u.EmployeeCode,
                CompanyId = u.CompanyId,
                CompanyName = u.Company?.Name,
                RoleId = u.RoleId,
                RoleName = u.Role?.RoleName,

                BranchId = u.BranchId,
                BranchName = u.Branch?.BranchName,

                DepartmentId = u.DepartmentId,
                DepartmentName = u.Department?.DepartmentName,

                TeamId = u.TeamId,
                TeamName = u.Team?.TeamName,

                DesignationId = u.DesignationId,
                Designation = u.Designation?.DesignationName,

                ReportingTo = u.ReportingTo,
                ReportingToName = u.ReportingToNavigation?.UserName,

                ShiftId = u.ShiftId,
                ShiftName = u.Shift?.ShiftName,
                StartTime = u.Shift?.StartTime,
                EndTime = u.Shift?.EndTime,

                CreatedBy = u.CreatedBy,
                CreatedByName = u.CreatedByNavigation?.UserName,

                EditedBy = u.EditedBy,
                EditedByName = u.EditedByNavigation?.UserName,

                CreatedAt = u.CreatedAt,
                EditedAt = u.EditedAt,

                ReasonId = u.ReasonId,
                ReasonName = u.ReasonId.HasValue && reasonDict.TryGetValue(u.ReasonId.Value, out var reasonName)
                    ? reasonName
                    : null,

                IsActive = u.IsActive,
                IsProbation = u.IsProbation,
                IsConfirmed = u.IsConfirmed,
                ConfirmedDate = u.ConfirmedDate,
                RelievedDate = u.RelievedDate,
                JoiningDate = u.JoiningDate,
                ProbationMonths = u.ProbationMonths,
                EmpTypeId = u.EmpTypeId,
                EmpTypeName = u.EmpType?.EmpTypeName,
                Gender = u.Gender,

                PersonalEmail = u.PersonalEmail,
                FirstLogin = u.FirstLogin,
                GradeId = u.GradeId,
                GradeCode = u.Grade?.GradeCode,
                GradeName = u.Grade?.GradeName
            });

            return result;
        }

        public async Task<IEnumerable<DashboardReportingToDto>> GetDashboardReportingToAsync(
    Guid companyId,
    int UserId,
    CancellationToken ct)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.", nameof(companyId));

            // fetch users with companyId + optional filters
            var users = await _userManagement.GetUserListAsync(
                companyId: companyId,
                branchId: null,
                userId: UserId,
                userName: null,
                departmentId: null,
                teamId: null,
                reportingToId: null,
                isActive: true,
                ct: ct);
            var user = users.FirstOrDefault();
            if (user == null) throw new NotFoundException($"User not found for the is user { UserId }.");
            var reportToUsers = await _userManagement.GetUserListAsync(
                companyId: companyId,
                branchId: null,
                userId: user.ReportingTo,
                userName: null,
                departmentId: null,
                teamId: null,
                reportingToId: null,
                isActive: true,
                ct: ct);


            // map to DTO
            var result = reportToUsers.Select(u => new DashboardReportingToDto
            {
                UserId = u.UserId,
                UserName = u.UserName,

                DesignationId = u.DesignationId,
                Designation = u.Designation?.DesignationName,

                ProfileImage=!string.IsNullOrWhiteSpace(u.ProfileImage) ? u.ProfileImage : "N/A"
            });

            return result;
        }

        public async Task<bool> UpdateUserProfileImageAsync(int userId, string profileImageUrl, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(profileImageUrl))
                throw new ArgumentException("Profile image URL is required.", nameof(profileImageUrl));

            var user = await _userManagement.GetByIdAsync(userId, ct);
            if (user == null)
                throw new KeyNotFoundException("User not found.");

            var oldUserSnapshot = ToDto(user);

            user.ProfileImage = profileImageUrl;
            user.EditedAt = DateTime.UtcNow;

            await _userManagement.UpdateAsync(user, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(User),
                user.UserId.ToString(),
                oldUserSnapshot,
                ToDto(user),
                "Profile image updated",
                user.UserId,
                ct);

            user.ReasonId = auditId;
            await _userManagement.UpdateAsync(user, ct);

            return true;
        }

        public async Task<UserPersonalDataInfoDto?> ViewPersonalUserInfoAsync(int userId, CancellationToken ct)
        {
            var personalList = await _personalDataRepo.GetByUserIdAsync(userId, ct);
            var drivingList = await _drivingDataRepo.GetByUserIdAsync(userId, ct);
            var medicalList = await _medicalDataRepo.GetByUserIdAsync(userId, ct);
            var passportList = await _passportDataRepo.GetByUserIdAsync(userId, ct);
            var user = await _userManagement.GetByIdAsync(userId, ct);
            var maritalStatuses = _maritalData.GetMaritalDataQueryable(null, userId,null,true);
           
            var userMarital=maritalStatuses.FirstOrDefault();
            //var maritals = _maritalData.GetMaritalDataQueryable(null, userId, userMarital.MaritalInfoId, true);
            if (user == null)
                return null;

            return new UserPersonalDataInfoDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                EmployeeCode = user.EmployeeCode,
                Email = user.Email,
                Branch=user.Branch?.BranchName,
                CompanyName= user.Company?.Name,
                Designation = user.Designation?.DesignationName,
                Department = user.Department?.DepartmentName,
                Team = user.Team?.TeamName,
                Role=user.Role?.RoleName,
                ProfileImage = user.ProfileImage,
                GradeCode = user.Grade?.GradeCode,
                GradeName = user.Grade?.GradeName,
                PersonalData = personalList?
                    .Where(p => p.IsActive == true)
                    .OrderByDescending(p => p.EditedAt ?? p.CreatedAt)
                    .Take(1)
                    .Select(p => new PersonalDataDto
                    {
                        PersonalId = p.PersonalId,
                        UserId = p.UserId,
                        Name = p.Name,
                        ShortName = p.ShortName,
                        DOB = p.Dob,
                        OfficialEmail = p.OfficialEmail,
                        PersonalEmail = p.PersonalEmail,
                        CountryOfBirth = p.CountryOfBirth,
                        DomicileState = p.DomicileState,
                        PlaceOfBirth = p.PlaceOfBirth,
                        HighQualification = p.HighQualification,
                        IsSpeciallyAbled = p.IsSpeciallyAbled,
                        Religion = p.Religion,
                        CreatedBy = p.CreatedBy,
                        CreatedByName = p.CreatedByNavigation?.UserName,
                        EditedBy = p.EditedBy,
                        EditedByName = p.EditedByNavigation?.UserName,
                        CreatedAt = p.CreatedAt ?? DateTime.MinValue,
                        EditedAt = p.EditedAt,
                        ReasonId = p.ReasonId,
                        ReasonName = "",
                        IsActive = p.IsActive,
                        Gender=user.Gender,
                        MaritalStatus= userMarital != null ? userMarital.MaritalStatus?.MaritalStatusName??"":"",
                        WeddingDate=userMarital!=null ? userMarital.WeddingDate : null,
                        ContactNumber=p.ContactNumber,
                        AlternateContactNumber=p.AlternateContactNumber,
                        EmergencyContactName=p.EmergencyContactName,
                        EmergencyContactNumber=p.EmergencyContactNumber
                    }).ToList() ?? new(),

                DrivingData = drivingList?
                    .Where(d => d.IsActive == true)
                    .OrderByDescending(d => d.EditedAt ?? d.CreatedAt)
                    .Take(1)
                    .Select(d => new DrivingDataDto
                    {
                        Dlid = d.Dlid,
                        UserId = d.UserId,
                        HasLicense = d.HasLicense,
                        TwoWheeler = d.TwoWheeler,
                        FourWheeler = d.FourWheeler,
                        National = d.National,
                        International = d.International,
                        LicenseNo = d.LicenseNo,
                        IsActive = d.IsActive,
                        PlaceOfIssue = d.PlaceOfIssue,
                        ValidMonth = d.ValidMonth,
                        ValidYear = d.ValidYear,
                        CreatedBy = d.CreatedBy,
                        CreatedByName = d.CreatedByNavigation?.UserName ?? string.Empty,
                        EditedBy = d.EditedBy,
                        EditedByName = d.EditedByNavigation?.UserName ?? string.Empty,
                        CreatedAt = d.CreatedAt,
                        EditedAt = d.EditedAt,
                        ReasonId = d.ReasonId,
                        ReasonName = ""
                    }).ToList() ?? new(),

                MedicalData = medicalList?
                    .Where(m => m.IsActive == true)
                    .OrderByDescending(m => m.EditedAt ?? m.CreatedAt)
                    .Take(1)
                    .Select(m => new MedicalDataDto
                    {
                        MedicalId = m.MedicalId,
                        UserId = m.UserId,
                        BloodGroup = m.BloodGroup,
                        EyePowerRight = m.EyePowerRight,
                        EyePowerLeft = m.EyePowerLeft,
                        Height = m.Height,
                        Weight = m.Weight,
                        Hospitalization = m.Hospitalization,
                        IsActive = m.IsActive,
                        History = m.History,
                        CreatedBy = m.CreatedBy,
                        CreatedByName = m.CreatedByNavigation?.UserName ?? string.Empty,
                        EditedBy = m.EditedBy,
                        EditedByName = m.EditedByNavigation?.UserName ?? string.Empty,
                        CreatedAt = m.CreatedAt,
                        EditedAt = m.EditedAt,
                        ReasonId = m.ReasonId,
                        ReasonName = ""
                    }).ToList() ?? new(),

                PassportData = passportList?
                    .Where(p => p.IsActive == true)
                    .OrderByDescending(p => p.EditedAt ?? p.CreatedAt)
                    .Take(1)
                    .Select(p => new PassportDataDto
                    {
                        PassportId = p.PassportId,
                        UserId = p.UserId,
                        HasPassport = p.HasPassport,
                        PassportNumber = p.PassportNumber,
                        Name = p.Name,
                        PlaceOfIssue = p.PlaceOfIssue,
                        IssuedOn = p.IssuedOn,
                        IsActive = p.IsActive,
                        ValidityExpired = p.ValidityExpired,
                        Ecnrstatus = p.Ecnrstatus,
                        CreatedBy = p.CreatedBy,
                        CreatedByName = p.CreatedByNavigation?.UserName ?? string.Empty,
                        EditedBy = p.EditedBy,
                        EditedByName = p.EditedByNavigation?.UserName ?? string.Empty,
                        CreatedAt = p.CreatedAt,
                        EditedAt = p.EditedAt,
                        ReasonId = p.ReasonId,
                        ReasonName = ""
                    }).ToList() ?? new()
            };
        }

        public async Task<UserContactFamilyDto?> GetUserContactAndFamilyAsync(int userId, CancellationToken ct)
        {
            var contact = await _userManagement.GetUserContactAsync(userId, ct);
            var family = await _userManagement.GetUserFamilyAsync(userId, ct);

            if (contact == null && !family.Any())
                return null;

            return new UserContactFamilyDto
            {
                Contact = contact == null ? null : new ContactAddressGetDto
                {
                    Address = contact.Address,
                    City = contact.City?.CityName ?? contact.CityOthers,
                    PinCode = contact.PinCode,
                    State = contact.State?.StateName ?? string.Empty,
                    Country = contact.Country?.CountryName ?? string.Empty,
                    MobileNo = contact.MobileNo,

                    PermanentAddress = contact.PermanentAddress,
                    PermanentCity = contact.PermanentCity?.CityName ?? contact.PermanentCityOthers,
                    PermanentPinCode = contact.PermanentPinCode,
                    PermanentState = contact.PermanentState?.StateName ?? string.Empty,
                    PermanentCountry = contact.PermanentCountry?.CountryName ?? string.Empty
                },
                FamilyMembers = family.Select(f => new FamilyMemberGetDto
                {
                    MemberName = f.MemberName,
                    Relationship = f.Relationship,
                    DateOfBirth = f.DateOfBirth,
                    Occupation = f.Occupation,
                    IncomePerAnnum = f.IncomePerAnnum,
                    NomineeForPf = f.NomineeForPf,
                    PfSharePercentage = f.PfsharePercentage,
                    NomineeForGratuity = f.NomineeForGratuity,
                    GratuitySharePercentage = f.GratuitySharePercentage,
                    IsDependent = f.StatusId == 1 // or map properly from Status table
                }).ToList()
            };
        }
        public async Task<UserSkillProfileDto?> GetUserSkillProfileAsync(int userId, CancellationToken ct)
        {
            // run fetches in parallel
            var langTask = await _userManagement.GetLanguageSkillsAsync(userId, ct);
            if (langTask !=null)
                langTask = langTask.Where(x=>x.Status?.StatusAction== StatusConstants.Approved).ToList();

            var coreTask = await _userManagement.GetCoreSkillsAsync(userId, ct);
            if (coreTask != null)
                coreTask = coreTask.Where(x => x.Status?.StatusAction == StatusConstants.Approved).ToList();
            var memTask = await _userManagement.GetMembershipsAsync(userId, ct);
            if (memTask != null)
                memTask = memTask.Where(x => x.StatusNavigation?.StatusAction == StatusConstants.Approved).ToList();
            var achTask = await _userManagement.GetAchievementsAsync(userId, ct);
            if (achTask != null)
                achTask = achTask.Where(x => x.Status?.StatusAction == StatusConstants.Approved).ToList();

           // await Task.WhenAll(langTask, coreTask, memTask, achTask);

            // guard against null returns from repository/service
            var languages = langTask ?? Enumerable.Empty<LanguageDatum>();   // replace with actual entity type
            var coreSkills = coreTask ?? Enumerable.Empty<CoreSkill>();
            var memberships = memTask ?? Enumerable.Empty<Membership>();
            var achievements = achTask ?? Enumerable.Empty<EmployeeAchievement>();

            // if all are empty, return null (same as original logic)
            if (!languages.Any() && !coreSkills.Any() && !memberships.Any() && !achievements.Any())
                return null;

            var dto = new UserSkillProfileDto
            {
                Languages = languages.Select(l => new LanguageSkillDto
                {
                    LanguageName = l?.Language?.LanguageName ?? string.Empty,
                    CanRead = l?.Read ?? false,
                    CanWrite = l?.Write ?? false,
                    CanSpeak = l?.Speak ?? false,
                    StatusName=l?.Status?.StatusAction ?? string.Empty

                }).ToList(),

                CoreSkills = coreSkills.Select(c => new CoreSkillDto
                {
                    SkillName = c?.SkillName ?? string.Empty,
                    Notes = c?.Notes ?? string.Empty,
                    // if LevelOfProficiency is nullable and DTO expects int, pick a default; else use c.LevelOfProficiency
                    LevelOfProficiency = c?.LevelOfProficiency ?? 0
                }).ToList(),                

                Memberships = memberships.Select(m => new MembershipGetDto
                {
                    IsMember = m?.IsMember ?? false,
                    Name = m?.Name ?? string.Empty,
                    MembershipNo = m?.MembershipNo ?? string.Empty,
                    Category = m?.Category ?? string.Empty,
                    SubCategory = m?.SubCategory ?? string.Empty,
                    MembershipFrom = m?.MembershipFrom,
                    TenureYears = m?.MembershipTenureYears ?? 0,
                    TenureMonths = m?.MembershipTenureMonths ?? 0,
                    Notes = m?.Notes ?? string.Empty,
                    StatusName=m?.StatusNavigation?.StatusAction ?? string.Empty
                }).ToList(),

                Achievements = achievements.Select(a => new AchievementDto
                {
                    Achievement = a?.Achievement ?? string.Empty,
                    AchievementType = a?.AchievementType?.TypeName ?? string.Empty,
                    Notes = a?.Notes ?? string.Empty,
                    AchievementApplicable = a?.AchievementApplicable ?? false
                }).ToList()
            };

            return dto;
        }



        public async Task<EmployeeProfileOthersDto> GetEmployeeProfileAsync(int userId, CancellationToken ct = default)
        {
            var (references, bankInfos, identifications) =
        await _userManagement.GetEmployeeProfileByUserAsync(userId, ct);

            var referenceDtos = references.Select(r => new EmployeeReferenceGetDto
            {
                ReferenceId = r.ReferenceId,
                ReferrerName = r.ReferrerName,
                CompanyCollegeName = r.CompanyCollegeName,
                Designation = r.Designation,
                Address = r.Address,
                PhoneNo = r.PhoneNo,
                StatusId = r.StatusId,
                StatusName = r.Status?.StatusAction ?? "N/A",
                CreatedByName = r.CreatedByNavigation?.UserName?? "N/A",
                EditedByName = r.EditedByNavigation?.UserName ?? "N/A",
                UserName = r.User?.UserName ?? "N/A",
                IsActive = r.IsActive,
                CreatedAt = r.CreatedAt,
                EditedAt = r.EditedAt
            }).ToList();

            referenceDtos = referenceDtos.Where(x => x.StatusName == StatusConstants.Approved).ToList();

            var bankInfoDtos = bankInfos.Select(b => new EmployeeBankInfoGetDto
            {
                BankInfoId = b.BankInfoId,
                UserId = b.UserId,
                EffectiveDate = b.EffectiveDate,
                PaymentTransaction = b.PaymentTransaction,
                Ifsccode = b.Ifsccode,
                BranchName = b.BranchName,
                BankAccountName = b.BankAccountName,
                BankAccountNo = b.BankAccountNo,
                AccountName = b.AccountName,
                AttachmentFilePath = b.AttachmentFilePath,
                AttachmentFilePathName = b.AttachmentFilePathName,
                StatusId = b.StatusId,
                StatusName = b.Status?.StatusAction ?? "N/A",
                CreatedAt = b.CreatedAt,
                EditedAt = b.EditedAt,
                IsActive = b.IsActive,
                CreatedByUserName = b.CreatedByNavigation?.UserName ?? "N/A",
                EditedByUserName = b.EditedByNavigation?.UserName ?? "N/A"
            }).ToList();

            bankInfoDtos = bankInfoDtos.Where(x => x.StatusName == StatusConstants.Approved).ToList();

            var identificationDtos = identifications.Select(i => new IdentificationDetailGetDto
            {
                IdentificationId = i.IdentificationId,
                UserId = i.UserId,
                PanNo = i.PanNo,
                PanFileName = i.PanFileName,
                PanFileUrl = i.PanFileUrl,
                NameAsPerPanNo = i.NameAsPerPanNo,
                AadharNo = i.AadharNo,
                NameAsPerAadhar = i.NameAsPerAadhar,
                AadharFileName = i.AadharFileName,
                AadharFileUrl = i.AadharFileUrl,
                Pfno = i.Pfno,
                Esino = i.Esino,
                ElectionCardNo = i.ElectionCardNo,
                RationCardNo = i.RationCardNo,
                NationalPopulationRegister = i.NationalPopulationRegister,
                IsActive = i.IsActive,
                CreatedAt = i.CreatedAt,
                EditedAt = i.EditedAt,
                
            }).ToList();

            return new EmployeeProfileOthersDto
            {
                References = referenceDtos,
                BankInfos = bankInfoDtos,
                Identifications = identificationDtos  
            };

        }
        public async Task<EmployeeEducationDetailsDto> GetEmployeeEducationDetailsAsync(int userId, CancellationToken ct = default)
        {
            // _logger.LogDebug("[Service] Fetching EmployeeEducationDetails for UserId={UserId}", userId);

            var (qualifications, otherCourses, certifications) = await _userManagement.GetEmployeeEducationDetailsAsync(userId, ct);

            var dto = new EmployeeEducationDetailsDto
            {
                Qualifications = qualifications.Select(q => new EmployeeQualificationDto
                {
                    QualificationId = q.QualificationId,
                    UserId = q.UserId,
                    Qualification = q.Qualification,
                    Specialization = q.Specialization,
                    University = q.University,
                    Institute = q.Institute,
                    MediumOfInstruction = q.MediumOfInstruction,
                    YearOfPassing = q.YearOfPassing,
                    CourseType = q.CourseType,
                    StatusId = q.StatusId,
                    StatusName = q.Status?.StatusAction,
                    CourseAppraisal = q.CourseAppraisal,
                    IsActive = q.IsActive,
                    CreatedBy = q.CreatedBy,
                    CreatedByName = q.CreatedByNavigation?.UserName,
                    EditedBy = q.EditedBy,
                    EditedByName = q.EditedByNavigation?.UserName,
                    CreatedAt = q.CreatedAt,
                    EditedAt = q.EditedAt,
                    ReasonId = q.ReasonId
                }),

                OtherCourses = otherCourses.Select(c => new EmployeeOtherCourseDto
                {
                    CourseId = c.CourseId,
                    UserId = c.UserId,
                    Qualification = c.Qualification,
                    Institute = c.Institute,
                    YearOfPassing = c.YearOfPassing,
                    CourseAppraisal = c.CourseAppraisal,
                    StatusId = c.StatusId,
                    StatusName = c.StatusNavigation?.StatusAction,
                    IsActive = c.IsActive,
                    CreatedBy = c.CreatedBy,
                    CreatedByName = c.CreatedByNavigation?.UserName,
                    EditedBy = c.EditedBy,
                    EditedByName = c.EditedByNavigation?.UserName,
                    CreatedAt = c.CreatedAt,
                    EditedAt = c.EditedAt,
                    ReasonId = c.ReasonId,
                    IsOtherCourse = c.IsOtherCourse
                }).Where(x => x.StatusName == StatusConstants.Approved).ToList(),

                CertificationCourses = certifications.Select(c => new CertificationCourseGetDto
                {
                    CourseId = c.CourseId,
                    CertificationCourseName = c.CertificationCourseName,
                    IsCertification = c.IsCertification,
                    Institute = !string.IsNullOrWhiteSpace(c.Institute) ? c.Institute : "N/A",
                    InstituteName = c.InstituteName,
                    ValidUpto = c.ValidUpto,
                    YearOfPassing = c.YearOfPassing,
                    CourseAppraisal = c.CourseAppraisal,
                    StatusId = c.StatusId,
                    StatusName = c.Status?.StatusAction ?? "N/A",
                    CreatedAt = c.CreatedAt,
                    EditedAt = c.EditedAt,
                    IsActive = c.IsActive,
                    CreatedByName = c.CreatedByNavigation?.UserName ?? "N/A",
                    EditedByName = c.EditedByNavigation?.UserName ?? "N/A",
                    UserName = c.User?.UserName ?? "N/A"
                }).Where(x => x.StatusName == StatusConstants.Approved).ToList()
            };

            AppLogger.Debug(
                $"[Service] Retrieved {dto.Qualifications.Count()} qualifications, " +
                $"{dto.OtherCourses.Count()} other courses, " +
                $"{dto.CertificationCourses.Count()} certifications for UserId={userId}"
            );


            return dto;
        }
        public async Task<EmployeePortfolioDto?> GetPortfolioAsync(int userId, CancellationToken ct)
        {
            var user = await _userManagement.GetByIdAsync(userId, ct);
            if (user == null) return null;

            var personalData = await _personalDataRepo.GetByUserIdAsync(userId, ct);
            var dob = personalData?
                .Where(p => p.IsActive == true && p.Dob.HasValue)
                .OrderByDescending(p => p.EditedAt ?? p.CreatedAt)
                .Select(p => p.Dob)
                .FirstOrDefault();

            DateOnly? retirementDate = dob != null
                ? DateOnly.FromDateTime((DateTime)dob).AddYears(60)
                : (DateOnly?)null;

            var prevEmployments = await _experienceRepo.GetAsync(userId: userId, ct: ct);
            var employmentList = prevEmployments.PreviousEmployments.ToList();

            double prevExpDays = employmentList.Sum(pe =>
            {
                var from = pe.FromDate;
                var to = pe.ToDate ?? DateTime.UtcNow;
                return (to - from).TotalDays;
            });

            var joinDate = user.JoiningDate?.ToDateTime(TimeOnly.MinValue) ?? DateTime.UtcNow;
            double currentExpDays = (DateTime.UtcNow - joinDate).TotalDays;
            if (currentExpDays < 0) currentExpDays = 0;

            double totalExpDays = prevExpDays + currentExpDays;

            string FormatExp(double days) =>
                $"{Math.Floor(days / 365)} Year(s) {Math.Floor((days % 365) / 30)} Month(s)";

            var branchAddress = user.Branch?.BranchAddresses
                .Where(b => b.IsActive == true)
                .OrderByDescending(b => b.EditedAt ?? b.CreatedAt)
                .FirstOrDefault();

            string? fullAddress = branchAddress != null
                ? string.Join(", ", new[] {
        branchAddress.Address,
        branchAddress.City?.CityName,
        branchAddress.State?.StateName,
        branchAddress.Country?.CountryName,
        branchAddress.Pincode?.ToString()
                  }.Where(s => !string.IsNullOrWhiteSpace(s)))
                : null;


            return new EmployeePortfolioDto
            {
                PersonalInfo = new PersonalInfoDto
                {
                    UserId = user.UserId,
                    EmployeeCode = Guard.RequireEmployeeCode(user),
                    FullName = user.UserName,
                    DateOfJoining = user.JoiningDate ?? DateOnly.FromDateTime(DateTime.UtcNow),
                    DateOfRetirement = retirementDate,
                    EmploymentStatus = user.IsProbation
                                        ? $"Probation (w.e.f {user.JoiningDate})"
                                        : $"Permanent (w.e.f {user.ConfirmedDate})"
                },
                CurrentJobInfo = new CurrentJobInfoDto
                {
                    DateOfJoining = user.JoiningDate,
                    LegalEntity = user.Company?.Name,
                    Department = user.Department?.DepartmentName,
                    Role = user.Role?.RoleName,
                    Designation = user.Designation?.DesignationName,
                    HubLocation = user.Branch?.BranchName,
                    EmploymentStatus = user.IsProbation
                                        ? $"Probation (w.e.f {user.JoiningDate})"
                                        : $"Permanent (w.e.f {user.ConfirmedDate})",
                    ReportingManager = user.ReportingTo.HasValue
                        ? new ManagerInfoDto
                        {
                            ManagerId = user.ReportingTo.Value,
                            ManagerName = user.ReportingToNavigation?.UserName ?? "N/A"
                        }
                        : null,
                    CompanyAddress = fullAddress
                },
                ExperienceSummary = new ExperienceSummaryDto
                {
                    CurrentExperience = FormatExp(currentExpDays),
                    PreviousExperience = FormatExp(prevExpDays),
                    TotalExperience = FormatExp(totalExpDays),
                    GroupExperience = FormatExp(totalExpDays),
                    TraineeStart = user.JoiningDate,
                    PermanentStart = user.ConfirmedDate,
                    DateOfJoiningGroup = user.JoiningDate,
                    NoticePeriod = "90 Days"
                },
                PreviousEmployment = employmentList.Select(p => new PreviousEmploymentGetDto
                {
                    Company = p.CompanyName,
                    Role = p.Role?.RoleName,
                    From = DateOnly.FromDateTime(p.FromDate),
                    To = p.ToDate.HasValue ? DateOnly.FromDateTime(p.ToDate.Value) : null,
                    Location = p.Location ?? "N/A",
                    FunctionalArea = p.FunctionalArea ?? "N/A",
                    LastCTC = p.Salary
                }).ToList(),
                JobTracking = new List<JobTrackingDto>
        {
            new JobTrackingDto
            {
                EffectiveFrom = user.JoiningDate ?? DateOnly.FromDateTime(DateTime.UtcNow),
                ReasonForMovement = "New Hire",
                LegalEntity = user.Company?.Name??"N/A",
                Department = user.Department ?.DepartmentName ?? "N/A",            
                Role = user.Role ?.RoleName ?? "N/A",
                Designation = user.Designation ?.DesignationName ?? "N/A",
                HubLocation = user.Branch ?.BranchName ?? "N/A",
                EmploymentStatus = user.IsProbation ? "Probation" : "Permanent"
            }
        }
            };
        }

        //public async Task<CompanyHierarchyDto> GetCompanyEmployeeArchitectureHierarchyAsync(
        //  Guid companyId,
        //  CancellationToken ct = default)
        //{
        //    var data = await _userManagement.GetUsersHierarchyAsync(companyId, ct);

        //    // Convert to DTOs
        //    var usersDto = data.Select(d => new UserHierarchyDto
        //    {
        //        UserId = d.User.UserId,
        //        UserName = d.User.UserName,
        //        EmployeeCode = d.User.EmployeeCode ?? "",
        //        Designation = d.User.Designation?.DesignationName ?? "",
        //        ProfileImage = d.User.ProfileImage,
        //        ReportingTo = d.User.ReportingTo,
        //    }).ToList();

        //    // Dictionary for fast lookup
        //    var dict = usersDto.ToDictionary(u => u.UserId);
        //    foreach (var user in usersDto)
        //    {
        //        if (user.ReportingTo.HasValue && dict.ContainsKey(user.ReportingTo.Value))
        //        {
        //            dict[user.ReportingTo.Value].Reports.Add(user);
        //        }
        //    }

        //    // 1️⃣ Pick CEOs (no ReportingTo)
        //    var ceos = usersDto
        //        .Where(u => !u.ReportingTo.HasValue)
        //        .ToList();

        //    // 2️⃣ Group remaining by department
        //    var deptGroups = data
        //        .Where(x => x.User.ReportingTo.HasValue) // exclude CEOs from department roots
        //        .GroupBy(x => new { x.DepartmentId, x.DepartmentName });

        //    var deptResult = new List<ArchitectureView>();
        //    foreach (var dept in deptGroups)
        //    {
        //        var deptUsers = dept.Select(d => dict[d.User.UserId]).ToList();

        //        // Roots in this department
        //        var roots = deptUsers.Where(u =>
        //            !u.ReportingTo.HasValue || !deptUsers.Any(x => x.UserId == u.ReportingTo)).ToList();

        //        deptResult.Add(new ArchitectureView
        //        {
        //            DepartmentId = dept.Key.DepartmentId,
        //            DepartmentName = dept.Key.DepartmentName ?? string.Empty,
        //            Users = roots
        //        });
        //    }

        //    // 3️⃣ Return final combined structure
        //    return new CompanyHierarchyDto
        //    {
        //        Ceos = ceos,
        //        Departments = deptResult
        //    };
        //}


        //    public async Task<CompanyHierarchyDto> GetCompanyEmployeeArchitectureHierarchyAsync(
        //Guid companyId,
        //CancellationToken ct = default)
        //    {
        //        var data = await _userManagement.GetUsersHierarchyAsync(companyId, ct);

        //        // Convert to DTOs
        //        var usersDto = data.Select(d => new UserHierarchyDto
        //        {
        //            UserId = d.User.UserId,
        //            UserName = d.User.UserName,
        //            EmployeeCode = d.User.EmployeeCode ?? "",
        //            Designation = d.User.Designation?.DesignationName ?? "",
        //            ProfileImage = d.User.ProfileImage,
        //            ReportingTo = d.User.ReportingTo,
        //        }).ToList();

        //        // Dictionary for fast lookup
        //        var dict = usersDto.ToDictionary(u => u.UserId);
        //        foreach (var user in usersDto)
        //        {
        //            if (user.ReportingTo.HasValue && dict.ContainsKey(user.ReportingTo.Value))
        //            {
        //                dict[user.ReportingTo.Value].Reports.Add(user);
        //            }
        //        }

        //        // 1️⃣ Pick CEOs (no ReportingTo)
        //        var ceos = usersDto
        //            .Where(u => !u.ReportingTo.HasValue)
        //            .ToList();

        //        // Collect all IDs under CEO tree (to avoid duplication in departments)
        //        var ceoTreeIds = new HashSet<int>();
        //        var stack = new Stack<UserHierarchyDto>(ceos);
        //        while (stack.Count > 0)
        //        {
        //            var node = stack.Pop();
        //            if (!ceoTreeIds.Contains(node.UserId))
        //            {
        //                ceoTreeIds.Add(node.UserId);
        //                foreach (var child in node.Reports)
        //                    stack.Push(child);
        //            }
        //        }

        //        // 2️⃣ Group remaining by department, excluding users already under CEO
        //        var deptGroups = data
        //            .Where(x => !ceoTreeIds.Contains(x.User.UserId)) // ✅ exclude CEO tree members
        //            .GroupBy(x => new { x.DepartmentId, x.DepartmentName });

        //        var deptResult = new List<ArchitectureView>();
        //        foreach (var dept in deptGroups)
        //        {
        //            var deptUsers = dept.Select(d => dict[d.User.UserId]).ToList();

        //            // Roots in this department
        //            var roots = deptUsers.Where(u =>
        //                !u.ReportingTo.HasValue || !deptUsers.Any(x => x.UserId == u.ReportingTo)).ToList();

        //            deptResult.Add(new ArchitectureView
        //            {
        //                DepartmentId = dept.Key.DepartmentId,
        //                DepartmentName = dept.Key.DepartmentName ?? string.Empty,
        //                Users = roots
        //            });
        //        }

        //        // 3️⃣ Return final combined structure
        //        return new CompanyHierarchyDto
        //        {
        //            Ceos = ceos,
        //            Departments = deptResult
        //        };
        //    }


        public async Task<List<UserHierarchyDto>> GetCompanyEmployeeArchitectureHierarchyAsync(
    Guid companyId,
    CancellationToken ct = default)
        {
            var data = await _userManagement.GetUsersHierarchyAsync(companyId, ct);

            // Convert to DTOs
            var usersDto = data.Select(d => new UserHierarchyDto
            {
                UserId = d.User.UserId,
                UserName = d.User.UserName,
                EmployeeCode = d.User.EmployeeCode ?? "",
                Designation = d.User.Designation?.DesignationName ?? "",
                ProfileImage = d.User.ProfileImage,
                ReportingTo = d.User.ReportingTo,
            }).ToList();

            // Dictionary for fast lookup
            var dict = usersDto.ToDictionary(u => u.UserId);

            // Build parent-child relationships
            foreach (var user in usersDto)
            {
                if (user.ReportingTo.HasValue && dict.ContainsKey(user.ReportingTo.Value))
                {
                    dict[user.ReportingTo.Value].Reports.Add(user);
                }
            }

            // ✅ Only return CEO roots
            var ceos = usersDto
                .Where(u => !u.ReportingTo.HasValue)
                .ToList();

            return ceos;
        }

        
            public UserMapperDto ToDto(User user)
            {
                if (user == null)
                    throw new ArgumentNullException(nameof(user));

                return new UserMapperDto
                {
                    UserId = user.UserId,
                    UserName = user.UserName,
                    Email = user.Email,
                    EmployeeCode = user.EmployeeCode,
                    RoleId = user.RoleId,
                    RoleName = user.Role?.RoleName ?? string.Empty,
                    BranchId = user.BranchId,
                    BranchName = user.Branch?.BranchName ?? string.Empty,
                    DepartmentId = user.DepartmentId,
                    DepartmentName = user.Department?.DepartmentName ?? string.Empty,
                    DesignationId = user.DesignationId,
                    DesignationName = user.Designation?.DesignationName ?? string.Empty,
                    TeamId = user.TeamId,
                    TeamName = user.Team?.TeamName ?? string.Empty,
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt,
                    EditedAt = user.EditedAt,
                    JoiningDate = user.JoiningDate,
                    CompanyName = user.Company?.Name ?? string.Empty,
                    ProfileImage = user.ProfileImage,
                    ReportingTo = user.ReportingTo,
                    FirstLogin=user.FirstLogin,
                    PersonalEmail=user.PersonalEmail,
                    GradeId = user.GradeId,
                    GradeCode = user.Grade?.GradeCode, 
                    GradeName = user.Grade?.GradeName
                };
            }



        public async Task<User?> GetUserByIdAsync(int userId, CancellationToken ct)
        {
            return await _userManagement.GetByIdAsync(userId, ct);
        }

        public async Task<TempUser?> GetTempUserByIdAsync(int userId, CancellationToken ct)
        {
            return await _userManagement.GetTempUserByIdAsync(userId, ct);
        }
        public async Task<TempUser?> GetTempUserByCandidateIdAsync(int candidateId, CancellationToken ct)
        {
            return await _userManagement.GetTempUserByCandidateIdAsync(candidateId, ct);
        }

        public async Task<User?> GetUserByTempIdAsync(int tempUserId, CancellationToken ct)
        {
            return await _userManagement.GetByTempIdAsync(tempUserId, ct);
        }

        public async Task<List<User>> GetAllReporteesAsync(int managerId, CancellationToken ct = default)
        {
            return await _userManagement.GetAllReporteesAsync(managerId, ct);
        }
        public async Task<List<int>> GetAllReporteeIdsAsync(
    int managerId,
    CancellationToken ct = default)
        {
            return await _userManagement.GetAllReporteeIdsAsync(managerId, ct);
        }
    }
}

