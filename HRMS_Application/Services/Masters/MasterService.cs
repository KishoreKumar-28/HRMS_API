using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Masters;
using HRMS_Infrastructure.Repository.Audit;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Linq;
using System.Security;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Transactions;
using static HRMS_Infrastructure.Repository.Masters.MasterRepo;

namespace HRMS_Application.Services.Masters
{
    public class MasterService : IMasterService
    {
        private readonly IMasterRepo _masterRepository;
        private readonly CurrentUserAccessor _user;
        private readonly IAuditRepository _auditRepository;
        public MasterService(IMasterRepo roleRepository, HRMSDbContext context, IAuditRepository auditRepository , CurrentUserAccessor user)
        {
            _masterRepository = roleRepository;
         
            _auditRepository = auditRepository;
            _user = user;
        }

        public async Task<PagedResult<RoleDto>> GetRolesAsync(
         short? id,
         string? name,
         Guid companyId,
         string? sortOrder = "asc",
         int? pageNo = null,
         int? pageSize = null,
         CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching Roles. Id={id}, Name={name}, CompanyId={companyId}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            var roles = await _masterRepository.GetRolesAsync(id, name, companyId, sortOrder, ct);

           
            var filteredRoles = roles.Where(r =>
                !string.Equals(r.RoleName, "Super Admin", StringComparison.OrdinalIgnoreCase)).ToList();

            var roleDtos = filteredRoles.Select(r => new RoleDto
            {
                RoleId = r.RoleId,
                RoleName = r.RoleName,
                IsSuperAdmin = r.IsSuperAdmin,
                IsActive = r.IsActive,
                CreatedBy = r.CreatedBy,
                EditedBy = r.EditedBy,
                CreatedAt = r.CreatedAt,
                EditedAt = r.EditedAt,
                ReasonId = r.ReasonId,
                CompanyId = r.CompanyId
            }).ToList();

            int totalCount = roleDtos.Count;

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var pagedItems = roleDtos     
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToList();

                AppLogger.Debug($"[Service] Retrieved {pagedItems.Count} role(s) out of {totalCount} for CompanyId={companyId}");
                return new PagedResult<RoleDto>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

            return new PagedResult<RoleDto>
            {
                Items = roleDtos,
                TotalCount = totalCount,
                PageNo = 0,
                PageSize = 0
            };
        }



        public async Task AddRoleAsync(string roleName, int userId, Guid companyId, bool isSuperAdmin, CancellationToken ct = default)
        {
            Guard.NotNull(roleName, nameof(roleName));
            Guard.Positive(userId, nameof(userId));

            roleName = roleName.Trim();

            AppLogger.Info($"[Service] Creating Role='{roleName}', IsSuperAdmin={isSuperAdmin}, CompanyId={companyId}, By={userId}");

            if (!Regex.IsMatch(roleName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Role name can only contain letters and spaces.");

            var existingRoles = (await _masterRepository.GetRolesAsync(null, null, companyId, null, ct))
                .Where(r => r.RoleName != null
                            && r.RoleName.Equals(roleName, StringComparison.OrdinalIgnoreCase)
                            && r.CompanyId == companyId)
                .ToList();

            if (existingRoles.Any())
                throw new InvalidOperationException($"Role '{roleName}' already exists for this company.");

            var role = new Role
            {
                RoleName = roleName,
                CompanyId = companyId,
                IsActive = true,
                IsSuperAdmin = false,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            role = await _masterRepository.AddRoleAsync(role, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Role),
                role.RoleId.ToString(),
                null,
                role,
                "Role Created",
                userId,
                ct);

            role.ReasonId = auditId;
            await _masterRepository.UpdateRoleAsync(role, ct);

            AppLogger.Info($"[Service] Role created successfully. RoleId={role.RoleId}, CompanyId={companyId}");
        }




        public async Task<bool> UpdateRoleAsync(
    short id,
    string roleName,
    int userId,
    Guid? companyId,
    bool isSuperAdminUser,
    CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(roleName, nameof(roleName));

            roleName = roleName.Trim();
            AppLogger.Info($"[Service] Updating Role Id={id}, NewName='{roleName}', CompanyId={companyId}, UserId={userId}, SuperAdmin={isSuperAdminUser}");

            // Fetch role
            var role = await _masterRepository.GetRoleByIdAsync(id, ct);
            if (role == null)
                throw new KeyNotFoundException($"Role with Id {id} not found.");

            // Company check for non-SuperAdmin users
            if (!isSuperAdminUser && role.CompanyId != companyId)
                throw new SecurityException("You are not authorized to update this role.");

            // Check for duplicate name
            var existingRoles = (await _masterRepository.GetRolesAsync(
                null,
                null,
                isSuperAdminUser ? Guid.Empty : companyId!.Value,
                null,
                ct))
                .Where(r => r.RoleName != null
                            && r.RoleName.Equals(roleName, StringComparison.OrdinalIgnoreCase)
                            && (isSuperAdminUser || r.CompanyId == companyId)
                            && r.RoleId != id)
                .ToList();

            if (existingRoles.Any())
                throw new InvalidOperationException($"Role '{roleName}' already exists for this company.");

            // Keep old data for audit
            var oldData = new
            {
                role.RoleId,
                role.RoleName,
                role.IsSuperAdmin,
                role.CompanyId,
                role.EditedBy,
                role.EditedAt
            };

            
            role.RoleName = roleName;
            role.EditedBy = userId;
            role.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateRoleAsync(role, ct);

            var newData = new
            {
                role.RoleId,
                role.RoleName,
                role.IsSuperAdmin,
                role.CompanyId,
                role.EditedBy,
                role.EditedAt
            };

            var auditId = await _auditRepository.AddAsync(
                nameof(Role),
                role.RoleId.ToString(),
                oldData,
                newData,
                "Role Updated",
                userId,
                ct
            );

            role.ReasonId = auditId;
            await _masterRepository.UpdateRoleAsync(role, ct);

            AppLogger.Info($"[Service] Role updated successfully. RoleId={id}, CompanyId={role.CompanyId}, SuperAdmin={isSuperAdminUser}");
            return true;
        }




        public async Task<bool> DeleteRoleAsync(short id, int userId, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));

            AppLogger.Info($"[Service] Attempting to delete (soft) Role Id={id}, By={userId}");

            var role = await _masterRepository.GetRoleByIdAsync(id, ct);
            if (role == null)
            {
                AppLogger.Warn($"[Service] Role not found for deletion. Id={id}");
                return false;
            }

           
            var isRoleInUse = await _masterRepository.IsRoleInUseAsync(id, ct);
            if (isRoleInUse)
            {
                AppLogger.Warn($"[Service] Cannot delete Role  because it is in use by other records.");
                throw new InvalidOperationException($"Role is in use and cannot be deleted.");
            }

            // Take snapshot before update
            var oldSnapshot = JsonSerializer.Serialize(role, new JsonSerializerOptions { WriteIndented = true });

            // Soft delete
            role.IsActive = false;
            role.EditedBy = userId;
            role.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateRoleAsync(role, ct);

            // Take snapshot after update
            var newSnapshot = JsonSerializer.Serialize(role, new JsonSerializerOptions { WriteIndented = true });

            var auditId = await _auditRepository.AddAsync(
                nameof(Role),
                role.RoleId.ToString(),
                oldSnapshot,
                newSnapshot,
                "Role marked as inactive (soft delete)",
                userId,
                ct);

            role.ReasonId = auditId;
            await _masterRepository.UpdateRoleAsync(role, ct);

            AppLogger.Info($"[Service] Role soft deleted successfully. RoleId={id}");
            return true;
        }

        public async Task<PagedResult<CountryDto>> GetCountriesAsync(
     short? id,
     string? name,
     int? pageNo = null,
     int? pageSize = null,
     string? sortOrder = "asc",   // new parameter
     CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching Countries. Id={id}, Name={name}, PageNo={pageNo}, PageSize={pageSize}, SortOrder={sortOrder}");

            var countries = await _masterRepository.GetCountriesAsync(id, name, sortOrder, ct);

            int totalCount = countries.Count();

            var countryDtos = countries.Select(c => new CountryDto
            {
                CountryId = c.CountryId,
                CountryName = c.CountryName,
                IsActive = c.IsActive,
                CreatedBy = c.CreatedBy,
                EditedBy = c.EditedBy,
                CreatedAt = c.CreatedAt,
                EditedAt = c.EditedAt,
                ReasonId = c.ReasonId
            }).ToList();

            // Apply pagination if specified
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var pagedItems = countryDtos
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToList();

                AppLogger.Debug($"[Service] Retrieved {pagedItems.Count} country(ies) out of {totalCount}");

                return new PagedResult<CountryDto>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

            // No pagination → return everything
            return new PagedResult<CountryDto>
            {
                Items = countryDtos,
                TotalCount = totalCount,
                PageNo = 0,
                PageSize = 0
            };
        }



        public async Task AddCountryAsync(string countryName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(countryName))
                throw new ArgumentException("CountryName cannot be null or empty", nameof(countryName));

            AppLogger.Info($"[Service] Creating Country='{countryName}', By={userId}");
            if (!Regex.IsMatch(countryName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Country name can only contain letters and spaces. Numbers or special characters are not allowed.");
            var existingCountries = await _masterRepository.GetCountriesAsync(null, countryName,null, ct); ;
            if (existingCountries.Any(c => c.CountryName.Equals(countryName, StringComparison.OrdinalIgnoreCase)))
            {
                AppLogger.Warn($"[Service] Duplicate Country creation attempt. Country='{countryName}'");
                throw new InvalidOperationException($"Country '{countryName}' already exists.");
            }

            var country = new Country
            {
                CountryName = countryName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            country = await _masterRepository.AddCountryAsync(country, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Country),
                country.CountryId.ToString(),
                null,
                country,
                "Country Created",
                userId,
                ct);

            country.ReasonId = auditId;
            await _masterRepository.UpdateCountryAsync(country, ct);

            AppLogger.Info($"[Service] Country created successfully. CountryId={country.CountryId}, Name='{country.CountryName}'");
        }

        public async Task<bool> UpdateCountryAsync(short id, string countryName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(countryName))
                throw new ArgumentException("CountryName cannot be null or empty", nameof(countryName));

            AppLogger.Info($"[Service] Updating Country Id={id}, NewName='{countryName}', By={userId}");
            if (!Regex.IsMatch(countryName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Country name can only contain letters and spaces. Numbers or special characters are not allowed.");
            var existingCountries = await _masterRepository.GetCountriesAsync(null, countryName,null, ct);
            if (existingCountries.Any(c => c.CountryId != id && c.CountryName.Equals(countryName, StringComparison.OrdinalIgnoreCase)))
            {
                AppLogger.Warn($"[Service] Duplicate Country update attempt. Country='{countryName}'");
                throw new InvalidOperationException($"Country '{countryName}' already exists.");
            }

            var country = await _masterRepository.GetCountryByIdAsync(id, ct);
            if (country == null)
            {
                AppLogger.Error($"[Service] Country not found for update. Id={id}");
                throw new InvalidOperationException($"Country with Id {id} not found for update.");
            }

            var oldValueJson = country;

            country.CountryName = countryName;
            country.EditedBy = userId;
            country.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateCountryAsync(country, ct);

            var newValueJson = country;

            var auditId = await _auditRepository.AddAsync(
                nameof(Country),
                country.CountryId.ToString(),
                oldValueJson,
                newValueJson,
                "Country Updated",
                userId,
                ct);

            country.ReasonId = auditId;
            await _masterRepository.UpdateCountryAsync(country, ct);

            AppLogger.Info($"[Service] Country updated successfully. CountryId={id}, NewName='{countryName}'");

            return true;
        }

        public async Task<bool> DeleteCountryAsync(short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            AppLogger.Info($"[Service] Deleting (soft) Country Id={id}, By={userId}");

            var country = await _masterRepository.GetCountryByIdAsync(id, ct);
            if (country == null)
            {
                AppLogger.Error($"[Service] Country not found for deletion. Id={id}");
                throw new InvalidOperationException($"Country with Id {id} not found for deletion.");
            }

           
            var isCountryInUse = await _masterRepository.IsCountryInUseAsync(id, ct);
            if (isCountryInUse)
            {
                AppLogger.Warn($"[Service] Country Id={id} cannot be deleted because it is referenced in other tables.");
                throw new InvalidOperationException($"Cannot delete Country Id={id} because it is referenced in other tables (States or Contact Addresses).");
            }



            var oldValueJson = country;

            country.IsActive = false;
            country.EditedBy = userId;
            country.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateCountryAsync(country, ct);

            var newValueJson = country;

            var auditId = await _auditRepository.AddAsync(
                nameof(Country),
                country.CountryId.ToString(),
                oldValueJson,
                newValueJson,
                "Country marked as inactive (soft delete)",
                userId,
                ct);

            country.ReasonId = auditId;
            await _masterRepository.UpdateCountryAsync(country, ct);

            AppLogger.Info($"[Service] Country soft deleted successfully. CountryId={id}");

            return true;
        }



        public async Task<PagedResult<StateDto>> GetStatesAsync(
      short? id,
      string? name,
      short? countryId,
      int? pageNo = null,
      int? pageSize = null,
      string? sortOrder = "asc",
      CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching States. Id={id}, Name={name}, CountryId={countryId}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            // Fetch states from repo with sorting
            var states = await _masterRepository.GetStatesAsync(id, name, countryId, sortOrder, ct);

            int totalCount = states.Count();

            var stateDtos = states.Select(s => new StateDto
            {
                StateId = s.StateId,
                StateName = s.StateName,
                CountryId = s.CountryId,
                CountryName = s.Country?.CountryName ?? string.Empty,
                IsActive = s.IsActive,
                CreatedBy = s.CreatedBy,
                EditedBy = s.EditedBy,
                CreatedAt = s.CreatedAt,
                EditedAt = s.EditedAt,
                ReasonId = s.ReasonId
            }).ToList();

            // Pagination
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var pagedItems = stateDtos
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToList();

                return new PagedResult<StateDto>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

            return new PagedResult<StateDto>
            {
                Items = stateDtos,
                TotalCount = totalCount,
                PageNo = 0,
                PageSize = 0
            };
        }
        public async Task AddStateAsync(string stateName, int userId, short countryId, CancellationToken ct = default)
        {
            Guard.NotNull(stateName, nameof(stateName));
            Guard.Positive(userId, nameof(userId));
            Guard.Positive(countryId, nameof(countryId)); // Ensure valid countryId

            // Normalize input: trim and replace multiple spaces with a single space
            var normalizedStateName = Regex.Replace(stateName.Trim(), @"\s+", " ");

            AppLogger.Info($"[Service] Creating State='{normalizedStateName}', CountryId={countryId}, By={userId}");

            
            

            var existingStates = await _masterRepository.GetStatesAsync(null, null, countryId, null,ct);

            // Check for duplicates (case-insensitive, ignoring extra spaces)
            if (existingStates.Any(s =>
                string.Equals(
                    Regex.Replace(s.StateName.Trim(), @"\\s+", " "),
                    normalizedStateName,
                    StringComparison.OrdinalIgnoreCase)))
            {
                AppLogger.Warn($"[Service] Duplicate State creation attempt. State='{normalizedStateName}' already exists in CountryId={countryId}.");
                throw new InvalidOperationException($"State '{normalizedStateName}' already exists for this country.");
            }

            var state = new State
            {
                StateName = normalizedStateName,
                CountryId = countryId,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

        
            state = await _masterRepository.AddStateAsync(state, ct);

            
            var stateForAudit = new
            {
                state.StateId,
                state.StateName,
                state.CountryId,
                state.IsActive,
                state.CreatedBy,
                state.CreatedAt
            };

            // Add audit log entry
            var auditId = await _auditRepository.AddAsync(
                nameof(State),
                state.StateId.ToString(),
                null,
                stateForAudit, 
                reasonText: "State Created",
                userId,
                ct);

            // Update ReasonId
            state.ReasonId = auditId;
            await _masterRepository.UpdateStateAsync(state, ct);

            AppLogger.Info($"[Service] State created successfully. StateId={state.StateId}, CountryId={countryId}, Name='{normalizedStateName}'");
        }




        public async Task<bool> UpdateStateAsync(short id, string stateName, short countryId, int userId, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(stateName, nameof(stateName));
            Guard.Positive(countryId, nameof(countryId));

            // Normalize name by trimming and collapsing multiple spaces
            var normalizedStateName = Regex.Replace(stateName.Trim(), @"\s+", " ");

            AppLogger.Info($"[Service] Updating State Id={id}, NewName='{normalizedStateName}', CountryId={countryId}, By={userId}");

            // Validate: only alphabets and spaces
            if (!Regex.IsMatch(normalizedStateName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("State name can only contain letters and spaces. Numbers or special characters are not allowed.");

            // Check for duplicates (ignore spaces & case)
            var existingStates = await _masterRepository.GetStatesAsync(null, normalizedStateName, null,null, ct);
            if (existingStates.Any(s =>
                s.StateId != id &&
                string.Equals(
                    Regex.Replace(s.StateName.Trim(), @"\s+", " "),
                    normalizedStateName,
                    StringComparison.OrdinalIgnoreCase)))
            {
                AppLogger.Warn($"[Service] Duplicate State update attempt. State='{normalizedStateName}'");
                throw new InvalidOperationException($"State '{normalizedStateName}' already exists.");
            }

            // Get existing record
            var state = await _masterRepository.GetStateByIdAsync(id, ct)
                ?? throw new InvalidOperationException($"State with Id {id} not found for update.");

            // Prepare lightweight objects for audit (avoid circular references)
            var oldValue = new
            {
                state.StateId,
                state.StateName,
                state.CountryId,
                state.IsActive,
                state.CreatedBy,
                state.CreatedAt,
                state.EditedBy,
                state.EditedAt
            };

            // Update fields
            state.StateName = normalizedStateName;
            state.CountryId = countryId;
            state.EditedBy = userId;
            state.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateStateAsync(state, ct);

            var newValue = new
            {
                state.StateId,
                state.StateName,
                state.CountryId,
                state.IsActive,
                state.CreatedBy,
                state.CreatedAt,
                state.EditedBy,
                state.EditedAt
            };

            // Add audit entry
            var auditId = await _auditRepository.AddAsync(
                nameof(State),
                state.StateId.ToString(),
                oldValue,
                newValue,
                "State Updated",
                userId,
                ct);

            // Update ReasonId
            state.ReasonId = auditId;
            await _masterRepository.UpdateStateAsync(state, ct);

            AppLogger.Info($"[Service] State updated successfully. StateId={id}, NewName='{normalizedStateName}', CountryId={countryId}'");

            return true;
        }




        public async Task<bool> DeleteStateAsync(short id, int userId, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));

            AppLogger.Info($"[Service] Deleting (soft) State Id={id}, By={userId}");

            var state = await _masterRepository.GetStateByIdAsync(id, ct);
            if (state == null)
            {
                AppLogger.Error($"[Service] State not found for deletion. Id={id}");
                throw new InvalidOperationException($"State with Id {id} not found for deletion.");
            }

            // Check if state is in use
            if (await _masterRepository.IsStateInUseAsync(id, ct))
            {
                AppLogger.Warn($"[Service] State  cannot be deleted because it is referenced in Cities or ContactAddresses.");
                throw new InvalidOperationException($"Cannot delete State because it is referenced in Cities or Contact Addresses.");
            }

            var oldValueJson = state;

            state.IsActive = false;
            state.EditedBy = userId;
            state.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateStateAsync(state, ct);

            var newValueJson = state;

            var auditId = await _auditRepository.AddAsync(
                nameof(State),
                state.StateId.ToString(),
                oldValueJson,
                newValueJson,
                "State marked as inactive (soft delete)",
                userId,
                ct);

            state.ReasonId = auditId;
            await _masterRepository.UpdateStateAsync(state, ct);

            AppLogger.Info($"[Service] State soft deleted successfully. StateId={id}");

            return true;
        }


        public async Task<PagedResult<CityDto>> GetCitiesAsync(
     short? stateId = null,
     short? countryId = null,
     string? name = null,
     string? sortOrder = null, // optional
     int? pageNo = null,
     int? pageSize = null,
     CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching Cities. StateId={stateId}, CountryId={countryId}, Name={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            var cities = await _masterRepository.GetCitiesAsync(stateId, name, sortOrder, ct);

            if (countryId.HasValue)
                cities = cities.Where(c => c.State != null && c.State.CountryId == countryId.Value).ToList();

            int totalCount = cities.Count();

            var cityDtos = cities.Select(c => new CityDto
            {
                CityId = c.CityId,
                CityName = c.CityName,
                StateId = c.StateId,
                StateName = c.State?.StateName ?? string.Empty,
                CountryName = c.State?.Country?.CountryName ?? string.Empty,
                CountryId = c.State?.CountryId,
                IsActive = c.IsActive,
                CreatedBy = c.CreatedBy,
                EditedBy = c.EditedBy,
                CreatedAt = c.CreatedAt,
                EditedAt = c.EditedAt,
                ReasonId = c.ReasonId
            }).ToList();

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var pagedItems = cityDtos
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToList();

                return new PagedResult<CityDto>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

            return new PagedResult<CityDto>
            {
                Items = cityDtos,
                TotalCount = totalCount,
                PageNo = 0,
                PageSize = 0
            };
        }








        public async Task AddCityAsync(string cityName, short stateId, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(cityName, nameof(cityName));
            Guard.Positive(stateId, nameof(stateId));
            Guard.Positive(userId, nameof(userId));

            // Normalize input (remove extra spaces and trim)
            var normalizedCityName = Regex.Replace(cityName.Trim(), @"\s+", " ");

            AppLogger.Info($"[Service] Creating City='{normalizedCityName}' for StateId={stateId}, By={userId}");

            // Validate allowed characters (letters and spaces only)
            if (!Regex.IsMatch(normalizedCityName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("City name can only contain letters and spaces. Numbers or special characters are not allowed.");

            // Check if the State exists
            var stateExists = await _masterRepository.GetStateByIdAsync(stateId, ct);
            if (stateExists == null)
                throw new InvalidOperationException($"Invalid StateId: {stateId}. The specified state does not exist.");

            // Get all existing cities and compare normalized names (to prevent duplicates within same state)
            var existingCities = await _masterRepository.GetCitiesAsync(null, null,null, ct);
            if (existingCities.Any(c =>
                c.StateId == stateId &&
                string.Equals(
                    Regex.Replace(c.CityName.Trim(), @"\s+", " "),
                    normalizedCityName,
                    StringComparison.OrdinalIgnoreCase)))
            {
                AppLogger.Warn($"[Service] Duplicate City creation attempt. City='{normalizedCityName}' already exists in StateId={stateId}");
                throw new InvalidOperationException($"City '{normalizedCityName}' already exists in the selected state.");
            }

            // Create the new city
            var city = new City
            {
                CityName = normalizedCityName,
                StateId = stateId,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            city = await _masterRepository.AddCityAsync(city, ct);

            // Add to audit log using a shallow object to avoid JSON cycles
            var cityForAudit = new
            {
                city.CityId,
                city.CityName,
                city.StateId,
                city.IsActive,
                city.CreatedBy,
                city.CreatedAt
            };

            var auditId = await _auditRepository.AddAsync(
                nameof(City),
                city.CityId.ToString(),
                null,
                cityForAudit,
                "City Created",
                userId,
                ct);

            // Update ReasonId
            city.ReasonId = auditId;
            await _masterRepository.UpdateCityAsync(city, ct);

            AppLogger.Info($"[Service] City created successfully. CityId={city.CityId}, Name='{normalizedCityName}', StateId={stateId}");
        }


        public async Task<bool> UpdateCityAsync(short id, string cityName, short stateId, int userId, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(cityName, nameof(cityName));
            Guard.Positive(stateId, nameof(stateId));
            Guard.Positive(userId, nameof(userId));

            // Normalize input
            var normalizedCityName = Regex.Replace(cityName.Trim(), @"\s+", " ");
            AppLogger.Info($"[Service] Updating City Id={id}, NewName='{normalizedCityName}', StateId={stateId}, By={userId}");

            // Validate allowed characters
            if (!Regex.IsMatch(normalizedCityName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("City name can only contain letters and spaces. Numbers or special characters are not allowed.");

            // Check if state exists
            var stateExists = await _masterRepository.GetStateByIdAsync(stateId, ct);
            if (stateExists == null)
            {
                AppLogger.Error($"[Service] Invalid StateId={stateId} for City update Id={id}");
                throw new InvalidOperationException($"Invalid StateId: {stateId}. The specified state does not exist.");
            }

            // Check for duplicates
            var existingCities = await _masterRepository.GetCitiesAsync(null, null,null, ct);
            if (existingCities.Any(c =>
                c.CityId != id &&
                c.StateId == stateId &&
                string.Equals(
                    Regex.Replace(c.CityName.Trim(), @"\s+", " "),
                    normalizedCityName,
                    StringComparison.OrdinalIgnoreCase)))
            {
                AppLogger.Warn($"[Service] Duplicate City update attempt. City='{normalizedCityName}' already exists in StateId={stateId}");
                throw new InvalidOperationException($"City '{normalizedCityName}' already exists in the selected state.");
            }

            // Fetch the city for update
            var city = await _masterRepository.GetCityByIdAsync(id, ct);
            if (city == null)
            {
                AppLogger.Error($"[Service] City not found for update. Id={id}");
                throw new InvalidOperationException($"City with Id {id} not found for update.");
            }

            // Use lightweight objects for audit to avoid cycles
            var oldValue = new
            {
                city.CityId,
                city.CityName,
                city.StateId,
                city.IsActive,
                city.CreatedBy,
                city.CreatedAt,
                city.EditedBy,
                city.EditedAt
            };

            // Update fields
            city.CityName = normalizedCityName;
            city.StateId = stateId;
            city.EditedBy = userId;
            city.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateCityAsync(city, ct);

            var newValue = new
            {
                city.CityId,
                city.CityName,
                city.StateId,
                city.IsActive,
                city.CreatedBy,
                city.CreatedAt,
                city.EditedBy,
                city.EditedAt
            };

            // Create audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(City),
                city.CityId.ToString(),
                oldValue,
                newValue,
                "City Updated",
                userId,
                ct);

            // Update ReasonId
            city.ReasonId = auditId;
            await _masterRepository.UpdateCityAsync(city, ct);

            AppLogger.Info($"[Service] City updated successfully. CityId={id}, NewName='{normalizedCityName}', StateId={stateId}");

            return true;
        }




        public async Task<bool> DeleteCityAsync(short id, int userId, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));

            AppLogger.Info($"[Service] Deleting (soft) City Id={id}, By={userId}");

            var city = await _masterRepository.GetCityByIdAsync(id, ct);
            if (city == null)
            {
                AppLogger.Error($"[Service] City not found for deletion. Id={id}");
                throw new InvalidOperationException($"City with Id {id} not found for deletion.");
            }

            // Prevent deletion if city is used in ContactAddresses
            if (await _masterRepository.IsCityInUseAsync(id, ct))
            {
                AppLogger.Warn($"[Service] City Id={id} cannot be deleted because it is referenced in ContactAddresses.");
                throw new InvalidOperationException($"Cannot delete City Id={id} because it is referenced in Contact Addresses.");
            }

            var oldValueJson = city;

            city.IsActive = false;
            city.EditedBy = userId;
            city.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateCityAsync(city, ct);

            var newValueJson = city;

            var auditId = await _auditRepository.AddAsync(
                nameof(City),
                city.CityId.ToString(),
                oldValueJson,
                newValueJson,
                "City marked as inactive (soft delete)",
                userId,
                ct);

            city.ReasonId = auditId;
            await _masterRepository.UpdateCityAsync(city, ct);

            AppLogger.Info($"[Service] City soft deleted successfully. CityId={id}");

            return true;
        }


        public async Task<PagedResult<DepartmentDto>> GetDepartmentsAsync(
     Guid companyId,
     short? id,
     string? name,
     string sortOrder = "asc", // default ascending
     int? pageNo = null,
     int? pageSize = null,
     CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching Departments. CompanyId={companyId}, Id={id}, Name={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            // Fetch all departments (ignore name filter at repo level for flexibility)
            var departments = await _masterRepository.GetDepartmentsAsync(id, null, string.Empty, ct);

            // Filter by company
            var filtered = departments.Where(d => d.CompanyId == companyId).ToList();

            // Apply case-insensitive name filter
            if (!string.IsNullOrWhiteSpace(name))
            {
                filtered = filtered
                    .Where(d => d.DepartmentName != null &&
                                d.DepartmentName.Contains(name, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Sort by DepartmentName
            filtered = sortOrder == "desc"
                ? filtered.OrderByDescending(d => d.DepartmentName).ToList()
                : filtered.OrderBy(d => d.DepartmentName).ToList();

            int totalCount = filtered.Count();

            // Map to DTOs
            var departmentDtos = filtered.Select(d => new DepartmentDto
            {
                DepartmentId = d.DepartmentId,
                DepartmentName = d.DepartmentName,
                CompanyId = d.CompanyId,
                IsActive = d.IsActive,
                CreatedBy = d.CreatedBy,
                EditedBy = d.EditedBy,
                CreatedAt = d.CreatedAt,
                EditedAt = d.EditedAt,
                ReasonId = d.ReasonId
            }).ToList();

            // Apply pagination if provided
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var pagedItems = departmentDtos
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToList();

                AppLogger.Debug($"[Service] Retrieved {pagedItems.Count} department(s) out of {totalCount} for CompanyId={companyId}");

                return new PagedResult<DepartmentDto>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

            // No pagination → return all
            AppLogger.Debug($"[Service] Retrieved all {totalCount} department(s) for CompanyId={companyId}");

            return new PagedResult<DepartmentDto>
            {
                Items = departmentDtos,
                TotalCount = totalCount,
                PageNo = 0,
                PageSize = 0
            };
        }



        public async Task AddDepartmentAsync(Guid companyId, string departmentName, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(departmentName, nameof(departmentName));
            Guard.Positive(userId, nameof(userId));

            // Normalize input
            var normalizedDepartmentName = Regex.Replace(departmentName.Trim(), @"\s+", " ");

            AppLogger.Info($"[Service] Creating Department='{normalizedDepartmentName}', CompanyId={companyId}, By={userId}");

            // Validate department name
            if (!Regex.IsMatch(normalizedDepartmentName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Department can only contain letters and spaces. Numbers or special characters are not allowed.");

            // Fetch all departments
            var existingDepartments = await _masterRepository.GetDepartmentsAsync(
                null,     // id filter not needed
                null,     // name filter not needed
                "asc",    // optional sort order
                ct        // cancellation token
            );

            // Check duplicate only if same companyId
            if (existingDepartments.Any(d =>
                d.CompanyId == companyId &&
                string.Equals(
                    Regex.Replace(d.DepartmentName.Trim(), @"\s+", " "),
                    normalizedDepartmentName,
                    StringComparison.OrdinalIgnoreCase)))
            {
                AppLogger.Warn($"[Service] Duplicate Department creation attempt. Department='{normalizedDepartmentName}', CompanyId={companyId}");
                throw new InvalidOperationException($"Department '{normalizedDepartmentName}' already exists for this company.");
            }

            // Create new department
            var department = new Department
            {
                DepartmentName = normalizedDepartmentName,
                CompanyId = companyId,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            department = await _masterRepository.AddDepartmentAsync(department, ct);

            // Add audit record
            var auditId = await _auditRepository.AddAsync(
                nameof(Department),
                department.DepartmentId.ToString(),
                null,
                department,
                "Department Created",
                userId,
                ct);

            department.ReasonId = auditId;
            await _masterRepository.UpdateDepartmentAsync(department, ct);

            AppLogger.Info($"[Service] Department created successfully. DepartmentId={department.DepartmentId}, CompanyId={companyId}");
        }


        public async Task<bool> UpdateDepartmentAsync(Guid? companyId, short id, string departmentName, int userId, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(departmentName, nameof(departmentName));

            // Normalize input
            var normalizedDepartmentName = Regex.Replace(departmentName.Trim(), @"\s+", " ");

            AppLogger.Info($"[Service] Updating Department Id={id}, NewName='{normalizedDepartmentName}', CompanyId={(companyId?.ToString() ?? "NULL (SuperAdmin)")}, By={userId}");

            // Validate department name
            if (!Regex.IsMatch(normalizedDepartmentName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Department name can only contain letters and spaces. Numbers or special characters are not allowed.");

            // Fetch existing department
            var department = await _masterRepository.GetDepartmentByIdAsync(id, ct);
            if (department == null)
            {
                AppLogger.Error($"[Service] Department not found for update. Id={id}");
                throw new InvalidOperationException($"Department with Id {id} not found.");
            }

            
            if (companyId.HasValue && department.CompanyId != companyId.Value)
            {
                AppLogger.Error($"[Service] Department-Company mismatch. DeptCompany={department.CompanyId}, TokenCompany={companyId}");
                throw new InvalidOperationException("You cannot update departments from another company.");
            }

            // Fetch all departments for duplicate check
            var existingDepartments = await _masterRepository.GetDepartmentsAsync(
                null, // id filter not needed
                null, // name filter not needed
                "asc",
                ct
            );

          
            var duplicateExists = existingDepartments.Any(d =>
                d.DepartmentId != id &&
                string.Equals(
                    Regex.Replace(d.DepartmentName.Trim(), @"\s+", " "),
                    normalizedDepartmentName,
                    StringComparison.OrdinalIgnoreCase) &&
                (!companyId.HasValue || d.CompanyId == department.CompanyId) // only filter company if not SuperAdmin
            );

            if (duplicateExists)
            {
                AppLogger.Warn($"[Service] Duplicate Department update attempt. Department='{normalizedDepartmentName}', CompanyId={(companyId?.ToString() ?? "NULL (SuperAdmin)")}");
                throw new InvalidOperationException($"Department '{normalizedDepartmentName}' already exists.");
            }

            // Save old value for audit
            var oldValueJson = department;

            // Update department
            department.DepartmentName = normalizedDepartmentName;
            department.EditedBy = userId;
            department.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateDepartmentAsync(department, ct);

            // Save new value for audit
            var newValueJson = department;

            var auditId = await _auditRepository.AddAsync(
                nameof(Department),
                department.DepartmentId.ToString(),
                oldValueJson,
                newValueJson,
                "Department Updated",
                userId,
                ct
            );

            department.ReasonId = auditId;
            await _masterRepository.UpdateDepartmentAsync(department, ct);

            AppLogger.Info($"[Service] Department updated successfully. DepartmentId={id}, CompanyId={(companyId?.ToString() ?? "NULL (SuperAdmin)")}");
            return true;
        }



        public async Task<bool> DeleteDepartmentAsync(Guid? companyId, short id, int userId, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));

            AppLogger.Info($"[Service] Deleting (soft) Department Id={id}, CompanyId={companyId?.ToString() ?? "NULL (SuperAdmin)"}, By={userId}");

            // Fetch the department
            var department = await _masterRepository.GetDepartmentByIdAsync(id, ct);
            if (department == null)
            {
                AppLogger.Error($"[Service] Department not found for deletion. Id={id}");
                throw new InvalidOperationException($"Department with Id {id} not found.");
            }

           
            if (companyId.HasValue && department.CompanyId != companyId.Value)
            {
                AppLogger.Error($"[Service] Department CompanyId mismatch. Expected={companyId.Value}, Found={department.CompanyId}");
                throw new InvalidOperationException($"Department with Id {id} does not belong to the specified company.");
            }

           
            bool isUsed = await _masterRepository.IsDepartmentUsedInUsersAsync(id, ct);
            if (isUsed)
            {
                AppLogger.Warn($"[Service] Cannot delete Department Id={id} as it is assigned to users.");
                throw new InvalidOperationException($"Department cannot be deleted because it is assigned to one or more users.");
            }

            
            var oldSnapshot = new
            {
                department.DepartmentId,
                department.DepartmentName,
                department.CompanyId,
                department.IsActive,
                department.CreatedBy,
                department.CreatedAt,
                department.EditedBy,
                department.EditedAt
            };

            department.IsActive = false;
            department.EditedBy = userId;
            department.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateDepartmentAsync(department, ct);

            var newSnapshot = new
            {
                department.DepartmentId,
                department.DepartmentName,
                department.CompanyId,
                department.IsActive,
                department.CreatedBy,
                department.CreatedAt,
                department.EditedBy,
                department.EditedAt
            };

            var auditId = await _auditRepository.AddAsync(
                nameof(Department),
                department.DepartmentId.ToString(),
                oldSnapshot,
                newSnapshot,
                "Department marked as inactive (soft delete)",
                userId,
                ct);

            department.ReasonId = auditId;
            await _masterRepository.UpdateDepartmentAsync(department, ct);

            AppLogger.Info($"[Service] Department soft deleted successfully. DepartmentId={id}, CompanyId={department.CompanyId}");
            return true;
        }




        public async Task<PagedResult<DesignationDto>> GetDesignationsAsync(
     Guid companyId,
     short? id,
     string? name,
     string? sortOrder = null, // nullable
     int? pageNo = null,
     int? pageSize = null,
     CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching Designations. CompanyId={companyId}, Id={id}, Name={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            var designations = await _masterRepository.GetDesignationsAsync(id, null, sortOrder, ct);

            var filtered = designations
                .Where(d => d.CompanyId == companyId && d.IsActive)
                .ToList();

            if (!string.IsNullOrWhiteSpace(name))
            {
                filtered = filtered
                    .Where(d => d.DesignationName != null &&
                                d.DesignationName.Contains(name, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            int totalCount = filtered.Count;

            var designationDtos = filtered.Select(d => new DesignationDto
            {
                DesignationId = d.DesignationId,
                DesignationName = d.DesignationName,
                CompanyId = d.CompanyId,
                IsActive = d.IsActive,
                CreatedBy = d.CreatedBy,
                EditedBy = d.EditedBy,
                CreatedAt = d.CreatedAt,
                EditedAt = d.EditedAt,
                ReasonId = d.ReasonId
            }).ToList();

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var pagedItems = designationDtos
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToList();

                return new PagedResult<DesignationDto>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

            return new PagedResult<DesignationDto>
            {
                Items = designationDtos,
                TotalCount = totalCount,
                PageNo = 0,
                PageSize = 0
            };
        }






        public async Task AddDesignationAsync(Guid companyId, string designationName, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(designationName, nameof(designationName));
            Guard.Positive(userId, nameof(userId));

            // Normalize the name: trim & collapse multiple spaces
            var normalizedDesignationName = Regex.Replace(designationName.Trim(), @"\s+", " ");

            AppLogger.Info($"[Service] Creating Designation='{normalizedDesignationName}', CompanyId={companyId}, By={userId}");

            // Validate allowed characters
            if (!Regex.IsMatch(normalizedDesignationName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Designation name can only contain letters and spaces. Numbers or special characters are not allowed.");

            // Fetch all existing designations
            var existing = await _masterRepository.GetDesignationsAsync(
                id: null,        // no specific Id filter
                name: null,      // no specific Name filter
                sortOrder: null, // optional, defaults to ascending
                ct: ct
            );

            // Check for duplicates only for the same company
            if (existing.Any(d =>
                d.CompanyId == companyId &&
                string.Equals(
                    Regex.Replace(d.DesignationName.Trim(), @"\s+", " "),
                    normalizedDesignationName,
                    StringComparison.OrdinalIgnoreCase)))
            {
                AppLogger.Warn($"[Service] Duplicate Designation creation attempt. Name='{normalizedDesignationName}', CompanyId={companyId}");
                throw new InvalidOperationException($"Designation '{normalizedDesignationName}' already exists for this company.");
            }

            // Create new designation
            var designation = new Designation
            {
                DesignationName = normalizedDesignationName,
                CompanyId = companyId,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            designation = await _masterRepository.AddDesignationAsync(designation, ct);

            // Add audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(Designation),
                designation.DesignationId.ToString(),
                null,
                designation,
                "Designation Created",
                userId,
                ct
            );

            designation.ReasonId = auditId;
            await _masterRepository.UpdateDesignationAsync(designation, ct);

            AppLogger.Info($"[Service] Designation created successfully. Id={designation.DesignationId}, CompanyId={companyId}");
        }

        public async Task<bool> UpdateDesignationAsync(
     short id,
     string designationName,
     int userId,
     Guid? companyId,
     bool isSuperAdmin,
     CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(designationName, nameof(designationName));

            var normalizedDesignationName = Regex.Replace(designationName.Trim(), @"\s+", " ");

            AppLogger.Info($"[Service] Updating Designation Id={id}, NewName='{normalizedDesignationName}', CompanyId={companyId}, UserId={userId}, SuperAdmin={isSuperAdmin}");

            if (!Regex.IsMatch(normalizedDesignationName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Designation name can only contain letters and spaces.");

            // Fetch designation
            var designation = await _masterRepository.GetDesignationByIdAsync(id, ct);

            // For normal users, check companyId; SuperAdmin can update any
            if (designation == null || (!isSuperAdmin && designation.CompanyId != companyId))
            {
                AppLogger.Error($"[Service] Designation not found or mismatch for update. Id={id}, CompanyId={companyId}");
                throw new InvalidOperationException($"Designation with Id {id} not found for this company.");
            }

            // Fetch all designations for duplicate check
            var existingDesignations = await _masterRepository.GetDesignationsAsync(null, null, null, ct);

            // Check duplicates only if not SuperAdmin
            if (!isSuperAdmin)
            {
                bool isDuplicate = existingDesignations.Any(d =>
                    d.CompanyId == companyId &&
                    d.DesignationId != id &&
                    string.Equals(
                        Regex.Replace(d.DesignationName.Trim(), @"\s+", " "),
                        normalizedDesignationName,
                        StringComparison.OrdinalIgnoreCase)
                );

                if (isDuplicate)
                {
                    AppLogger.Warn($"[Service] Duplicate Designation update attempt. Name='{normalizedDesignationName}', CompanyId={companyId}");
                    throw new InvalidOperationException($"Designation '{normalizedDesignationName}' already exists for this company.");
                }
            }

            // Save old value for audit
            var oldValueJson = designation;

            // Update designation
            designation.DesignationName = normalizedDesignationName;
            designation.EditedBy = userId;
            designation.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateDesignationAsync(designation, ct);

            // Save new value for audit
            var newValueJson = designation;

            // Add audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(Designation),
                designation.DesignationId.ToString(),
                oldValueJson,
                newValueJson,
                "Designation Updated",
                userId,
                ct
            );

            designation.ReasonId = auditId;
            await _masterRepository.UpdateDesignationAsync(designation, ct);

            AppLogger.Info($"[Service] Designation updated successfully. Id={id}, CompanyId={designation.CompanyId}");
            return true;
        }

        public async Task<bool> DeleteDesignationAsync(
     short id,
     int userId,
     Guid? companyId,
     bool isSuperAdmin,
     CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));

            AppLogger.Info($"[Service] Deleting (soft) Designation Id={id}, CompanyId={companyId}, By={userId}, SuperAdmin={isSuperAdmin}");

            var designation = await _masterRepository.GetDesignationByIdAsync(id, ct);

            // Check companyId only if not SuperAdmin
            if (designation == null || (!isSuperAdmin && designation.CompanyId != companyId))
            {
                AppLogger.Error($"[Service] Designation not found or mismatch for deletion. Id={id}, CompanyId={companyId}");
                throw new InvalidOperationException($"Designation with Id {id} not found for this company.");
            }

            // Check if designation is assigned to any user
            var isUsed = await _masterRepository.IsDesignationUsedAsync(id, ct);
            if (isUsed)
            {
                AppLogger.Warn($"Cannot delete Designation Id because it is assigned to one or more users.");
                throw new InvalidOperationException($"Designation Id cannot be deleted because it is assigned to existing users.");
            }

            var oldValueJson = designation;

            // Soft delete
            designation.IsActive = false;
            designation.EditedBy = userId;
            designation.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateDesignationAsync(designation, ct);

            var newValueJson = designation;

            var auditId = await _auditRepository.AddAsync(
                nameof(Designation),
                designation.DesignationId.ToString(),
                oldValueJson,
                newValueJson,
                "Designation marked as inactive (soft delete)",
                userId,
                ct);

            designation.ReasonId = auditId;
            await _masterRepository.UpdateDesignationAsync(designation, ct);

            AppLogger.Info($"[Service] Designation soft deleted successfully. Id={id}, CompanyId={designation.CompanyId}, SuperAdmin={isSuperAdmin}");
            return true;
        }


        public async Task<PagedResult<LanguageDto>> GetLanguagesAsync(
      short? id,
      string? name,
      string? sortOrder = "asc",
      int? pageNo = null,
      int? pageSize = null,
      CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching Languages. Id={id}, Name={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            var languages = await _masterRepository.GetLanguagesAsync(id, name, sortOrder, ct);

            if (!string.IsNullOrWhiteSpace(name))
            {
                languages = languages
                    .Where(l => l.LanguageName != null &&
                                l.LanguageName.Contains(name, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            int totalCount = languages.Count();

            var languageDtos = languages.Select(l => new LanguageDto
            {
                LanguageId = l.LanguageId,
                LanguageName = l.LanguageName,
                IsActive = l.IsActive,
                CreatedBy = l.CreatedBy,
                EditedBy = l.EditedBy,
                CreatedAt = l.CreatedAt,
                EditedAt = l.EditedAt,
                ReasonId = l.ReasonId
            }).ToList();

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var pagedItems = languageDtos
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToList();

                AppLogger.Debug($"[Service] Retrieved {pagedItems.Count} language(s) out of {totalCount}");

                return new PagedResult<LanguageDto>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

            AppLogger.Debug($"[Service] Retrieved all {totalCount} language(s) without pagination");

            return new PagedResult<LanguageDto>
            {
                Items = languageDtos,
                TotalCount = totalCount,
                PageNo = 0,
                PageSize = 0
            };
        }





        public async Task AddLanguageAsync(string languageName, int userId, CancellationToken ct = default)
    {
        Guard.NotNull(languageName, nameof(languageName));
        Guard.Positive(userId, nameof(userId));

        // Normalize the name: trim & collapse multiple spaces
        var normalizedLanguageName = Regex.Replace(languageName.Trim(), @"\s+", " ");

        AppLogger.Info($"[Service] Creating Language='{normalizedLanguageName}', By={userId}");
            if (!Regex.IsMatch(normalizedLanguageName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("languageName  can only contain letters and spaces. Numbers or special characters are not allowed.");
            var existing = await _masterRepository.GetLanguagesAsync(null, null, sortOrder: "asc", ct: ct);

            if (existing.Any(l =>
            string.Equals(
                Regex.Replace(l.LanguageName.Trim(), @"\s+", " "),
                normalizedLanguageName,
                StringComparison.OrdinalIgnoreCase)))
        {
            AppLogger.Warn($"[Service] Duplicate Language creation attempt. Name='{normalizedLanguageName}'");
            throw new InvalidOperationException($"Language '{normalizedLanguageName}' already exists.");
        }

        var language = new Language
        {
            LanguageName = normalizedLanguageName,
            IsActive = true,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        language = await _masterRepository.AddLanguageAsync(language, ct);

        var auditId = await _auditRepository.AddAsync(
            nameof(Language),
            language.LanguageId.ToString(),
            null,
            language,
            "Language Created",
            userId,
            ct);

        language.ReasonId = auditId;
        await _masterRepository.UpdateLanguageAsync(language, ct);

        AppLogger.Info($"[Service] Language created successfully. Id={language.LanguageId}, Name='{normalizedLanguageName}'");
    }

    public async Task<bool> UpdateLanguageAsync(short id, string languageName, int userId, CancellationToken ct = default)
    {
        Guard.Positive(id, nameof(id));
        Guard.NotNull(languageName, nameof(languageName));

        // Normalize the name: trim & collapse multiple spaces
        var normalizedLanguageName = Regex.Replace(languageName.Trim(), @"\s+", " ");

            AppLogger.Info($"[Service] Updating Language Id={id}, NewName='{normalizedLanguageName}', By={userId}");
            if (!Regex.IsMatch(normalizedLanguageName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Language name can only contain letters and spaces. Numbers or special characters are not allowed.");
            var existing = await _masterRepository.GetLanguagesAsync(null, null, sortOrder: "asc", ct: ct);
            if (existing.Any(l =>
            l.LanguageId != id &&
            string.Equals(
                Regex.Replace(l.LanguageName.Trim(), @"\s+", " "),
                normalizedLanguageName,
                StringComparison.OrdinalIgnoreCase)))
        {
            AppLogger.Warn($"[Service] Duplicate Language update attempt. Name='{normalizedLanguageName}'");
            throw new InvalidOperationException($"Language '{normalizedLanguageName}' already exists.");
        }

        var language = await _masterRepository.GetLanguageByIdAsync(id, ct);
        if (language == null)
        {
            AppLogger.Error($"[Service] Language not found for update. Id={id}");
            throw new InvalidOperationException($"Language with Id {id} not found.");
        }

        var oldValueJson = language;

        language.LanguageName = normalizedLanguageName;
        language.EditedBy = userId;
        language.EditedAt = DateTime.UtcNow;

        await _masterRepository.UpdateLanguageAsync(language, ct);

        var newValueJson = language;

        var auditId = await _auditRepository.AddAsync(
            nameof(Language),
            language.LanguageId.ToString(),
            oldValueJson,
            newValueJson,
            "Language Updated",
            userId,
            ct);

        language.ReasonId = auditId;
        await _masterRepository.UpdateLanguageAsync(language, ct);

        AppLogger.Info($"[Service] Language updated successfully. Id={id}, NewName='{normalizedLanguageName}'");

        return true;
    }


        public async Task<bool> DeleteLanguageAsync(short id, int userId, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));

            AppLogger.Info($"[Service] Deleting (soft) Language Id={id}, By={userId}");

            // Fetch language
            var language = await _masterRepository.GetLanguageByIdAsync(id, ct);
            if (language == null)
            {
                AppLogger.Error($"[Service] Language not found for deletion. Id={id}");
                throw new InvalidOperationException($"Language with Id {id} not found.");
            }

            // Check if language is referenced in LanguageData table
            bool isReferenced = await _masterRepository.IsLanguageReferencedAsync(id, ct);
            if (isReferenced)
            {
                AppLogger.Warn($"[Service] Cannot delete Language Id={id} because it is referenced in LanguageData table.");
                throw new InvalidOperationException("Cannot delete this language because it is being used in other records.");
            }

            var oldValueJson = language;

            // Soft delete
            language.IsActive = false;
            language.EditedBy = userId;
            language.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateLanguageAsync(language, ct);

            var newValueJson = language;

            var auditId = await _auditRepository.AddAsync(
                nameof(Language),
                language.LanguageId.ToString(),
                oldValueJson,
                newValueJson,
                "Language marked as inactive (soft delete)",
                userId,
                ct);

            language.ReasonId = auditId;
            await _masterRepository.UpdateLanguageAsync(language, ct);

            AppLogger.Info($"[Service] Language soft deleted successfully. Id={id}");

            return true;
        }


        public async Task<PagedResult<TeamDto>> GetTeamsAsync(
     Guid companyId,
     short? id,
     string? name,
     short? departmentId,
     string? sortOrder = "asc",
     int? pageNo = null,
     int? pageSize = null,
     CancellationToken ct = default)
        {
            AppLogger.Info($"[Service] Fetching Teams for CompanyId={companyId}, Id={id}, Name={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            // Fetch from repository without filtering by name (we handle it here)
            var teams = await _masterRepository.GetTeamsAsync(id, null, departmentId, sortOrder, ct);

            // Filter by company and active status
            var filtered = teams.Where(t => t.CompanyId == companyId && t.IsActive).ToList();

            // Filter by name
            if (!string.IsNullOrWhiteSpace(name))
            {
                filtered = filtered
                    .Where(t => t.TeamName != null &&
                                t.TeamName.Contains(name, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            int totalCount = filtered.Count();

            // Map to DTO
            var teamDtos = filtered.Select(t => new TeamDto
            {
                TeamId = t.TeamId,
                TeamName = t.TeamName,
                DepartmentId = t.DepartmentId,
                CompanyId = t.CompanyId,
                IsActive = t.IsActive,
                CreatedBy = t.CreatedBy,
                EditedBy = t.EditedBy,
                CreatedAt = t.CreatedAt,
                EditedAt = t.EditedAt,
                ReasonId = t.ReasonId
            }).ToList();

            // Apply pagination if provided
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var pagedItems = teamDtos
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToList();

                AppLogger.Debug($"[Service] Retrieved {pagedItems.Count} team(s) out of {totalCount} for CompanyId={companyId}");

                return new PagedResult<TeamDto>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

            // No pagination → return all
            AppLogger.Debug($"[Service] Retrieved all {totalCount} team(s) for CompanyId={companyId} without pagination");

            return new PagedResult<TeamDto>
            {
                Items = teamDtos,
                TotalCount = totalCount,
                PageNo = 0,
                PageSize = 0
            };
        }



        public async Task AddTeamAsync(Guid companyId, string teamName, short departmentId, int userId, CancellationToken ct = default)
        {
            AppLogger.Info($"[Service] Request received to add Team. CompanyId={companyId}, TeamName={teamName}, UserId={userId}");

            if (string.IsNullOrWhiteSpace(teamName))
            {
                AppLogger.Warn("[Service] TeamName cannot be null or empty.");
                throw new ArgumentException("TeamName cannot be null or empty.", nameof(teamName));
            }

            if (departmentId <= 0)
                throw new ValidationException("Invalid DepartmentId. It must be a valid Department record.");

            // Normalize team name: trim + collapse multiple spaces
            var normalizedTeamName = Regex.Replace(teamName.Trim(), @"\s+", " ");

            // Validate allowed characters
            if (!Regex.IsMatch(normalizedTeamName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Team name can only contain letters and spaces. Numbers or special characters are not allowed.");

            // Fetch existing teams for duplicate check
            var existingTeams = await _masterRepository.GetTeamsAsync(
                id: null,
                name: null,
                departmentId,
                sortOrder: "asc",
                ct: ct
            );

            // Check for duplicate team names **within the same company**
            if (existingTeams.Any(t =>
                t.CompanyId == companyId &&
                string.Equals(
                    Regex.Replace(t.TeamName.Trim(), @"\s+", " "),
                    normalizedTeamName,
                    StringComparison.OrdinalIgnoreCase)))
            {
                AppLogger.Warn($"[Service] Duplicate Team creation attempt. TeamName={normalizedTeamName}, CompanyId={companyId}");
                throw new InvalidOperationException($"Team '{normalizedTeamName}' already exists for this company.");
            }

            // Create new team entity
            var team = new Team
            {
                CompanyId = companyId,
                TeamName = normalizedTeamName,
                DepartmentId = departmentId,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            // Save to repository
            team = await _masterRepository.AddTeamAsync(team, ct);
            AppLogger.Info($"[Service] Team created successfully. Id={team.TeamId}, Name={team.TeamName}");

            // Add audit entry
            var auditId = await _auditRepository.AddAsync(
                nameof(Team),
                team.TeamId.ToString(),
                oldValue: null,
                newValue: team,
                reasonText: "Team Created",
                userId,
                ct
            );

            // Update team with audit Id
            team.ReasonId = auditId;
            await _masterRepository.UpdateTeamAsync(team, ct);

            AppLogger.Info($"[Service] Audit log created for Team creation. AuditId={auditId}, TeamId={team.TeamId}");
        }


        public async Task<bool> UpdateTeamAsync(
     short id,
     string teamName,
     short departmentId,
     int userId,
     Guid? companyId,
     bool isSuperAdmin,
     CancellationToken ct = default)
        {
            AppLogger.Info($"[Service] Request received to update Team. Id={id}, NewName={teamName}, UserId={userId}, CompanyId={companyId}, SuperAdmin={isSuperAdmin}");

            if (string.IsNullOrWhiteSpace(teamName))
                throw new ArgumentException("TeamName cannot be null or empty.", nameof(teamName));

            if (departmentId <= 0)
                throw new ValidationException("Invalid DepartmentId. It must be greater than zero.");

            if (!Regex.IsMatch(teamName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Team name can only contain letters and spaces.");

            var normalizedTeamName = Regex.Replace(teamName.Trim(), @"\s+", " ");

            // Fetch all teams
            var existingTeams = await _masterRepository.GetTeamsAsync(null, null, departmentId, "asc", ct);

            // Duplicate check
            var duplicateCheck = existingTeams
                .Where(t => t.TeamName != null
                            && t.TeamId != id
                            && string.Equals(
                                Regex.Replace(t.TeamName.Trim(), @"\s+", " "),
                                normalizedTeamName,
                                StringComparison.OrdinalIgnoreCase));

            if (!isSuperAdmin)
                duplicateCheck = duplicateCheck.Where(t => t.CompanyId == companyId);

            if (duplicateCheck.Any())
            {
                AppLogger.Warn($"[Service] Duplicate Team update attempt. TeamName={normalizedTeamName}, CompanyId={companyId}");
                throw new InvalidOperationException($"Team '{normalizedTeamName}' already exists for this company.");
            }

            // Fetch the team to update
            var team = await _masterRepository.GetTeamByIdAsync(id, ct);

            if (team == null || (!isSuperAdmin && team.CompanyId != companyId))
            {
                AppLogger.Warn($"[Service] Team not found or company mismatch. Id={id}, CompanyId={companyId}");
                return false;
            }

            var oldValueJson = team;

            // Update team details
            team.TeamName = normalizedTeamName;
            team.DepartmentId = departmentId;
            team.EditedBy = userId;
            team.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateTeamAsync(team, ct);

            // Add audit entry
            var auditId = await _auditRepository.AddAsync(
                nameof(Team),
                team.TeamId.ToString(),
                oldValueJson,
                team,
                "Team Updated",
                userId,
                ct
            );

            team.ReasonId = auditId;
            await _masterRepository.UpdateTeamAsync(team, ct);

            AppLogger.Info($"[Service] Team updated successfully. Id={team.TeamId}, Name={team.TeamName}, AuditId={auditId}, SuperAdmin={isSuperAdmin}");
            return true;
        }



        public async Task<bool> DeleteTeamAsync(
    short id,
    short departmentId,
    int userId,
    Guid? companyId,
    bool isSuperAdmin,
    CancellationToken ct = default)
        {
            AppLogger.Info($"[Service] Request received to soft delete Team. Id={id}, UserId={userId}, CompanyId={companyId}, SuperAdmin={isSuperAdmin}");

            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            if (departmentId <= 0)
                throw new ValidationException("Invalid DepartmentId. It must be greater than zero.");


            // Check if the team is referenced by any active users
            var isReferenced = await _masterRepository.IsTeamReferencedAsync(id, ct);
            if (isReferenced)
            {
                AppLogger.Warn($"Cannot delete Team Id={id} because it is assigned to one or more users.");
                throw new InvalidOperationException("Cannot delete this team because users are assigned to it.");
            }

            // Fetch the team
            var team = await _masterRepository.GetTeamByIdAsync(id, ct);
            if (team == null || (!isSuperAdmin && team.CompanyId != companyId) || team.DepartmentId != departmentId)
            {
                AppLogger.Warn($"[Service] Team not found, department mismatch, or company mismatch. Id={id}, DepartmentId={departmentId}, CompanyId={companyId}");
                return false;
            }

            var oldValueJson = team;

            // Soft delete
            team.IsActive = false;
            team.EditedBy = userId;
            team.EditedAt = DateTime.UtcNow;

            await _masterRepository.DeleteTeamAsync(team, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Team),
                team.TeamId.ToString(),
                oldValueJson,
                team,
                "Team marked as inactive (soft delete)",
                userId,
                ct
            );

            team.ReasonId = auditId;
            await _masterRepository.UpdateTeamAsync(team, ct);

            AppLogger.Info($"[Service] Team soft deleted successfully. Id={team.TeamId}, AuditId={auditId}, SuperAdmin={isSuperAdmin}");
            return true;
        }
        public async Task<PagedResult<ShiftDto>> GetShiftsAsync(
    Guid companyId,
    int? shiftId = null,
    string? Name = null,
    string? sortOrder = "asc",
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            AppLogger.Info($"[Service] Fetching active Shifts. CompanyId={companyId}, ShiftId={shiftId}, ShiftName='{Name}', SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            var shifts = await _masterRepository.GetShiftsAsync(shiftId, Name, companyId, sortOrder, ct);

            // Map to DTO
            var shiftDtos = shifts.Select(s => new ShiftDto
            {
                ShiftId = s.ShiftId,
                ShiftCode = s.ShiftCode,
                ShiftName = s.ShiftName,
                ShiftTypeId = s.ShiftTypeId,
                ShiftTypeName = s.ShiftType?.ShiftTypeName ?? string.Empty,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                CrossMidnight = s.CrossMidnight,
                //BreakMinutes = s.BreakMinutes,
                //GraceInMinutes = s.GraceInMinutes,
                //GraceOutMinutes = s.GraceOutMinutes,
                //MinHours = s.MinHours,
                //MaxHours = s.MaxHours,
                IsActive = s.IsActive,
                CreatedBy = s.CreatedBy,
                CreatedByName = s.CreatedByNavigation?.UserName,
                EditedBy = s.EditedBy,
                EditedByName = s.EditedByNavigation?.UserName,
                CreatedAt = s.CreatedAt,
                EditedAt = s.EditedAt,
                ReasonId = s.ReasonId
            });

            int totalCount = shiftDtos.Count();

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var pagedItems = shiftDtos.Skip((pageNo.Value - 1) * pageSize.Value)
                                          .Take(pageSize.Value);

                return new PagedResult<ShiftDto>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

            return new PagedResult<ShiftDto>
            {
                Items = shiftDtos,
                TotalCount = totalCount,
                PageNo = 0,
                PageSize = 0
            };
        }


        public async Task<PagedResult<ShiftDto>> GetShiftsAsync(
     Guid companyId,
     int? shiftId = null,
     string? Name = null,
     bool? isActive = null,
     string? sortOrder = "asc", // nullable, default ascending
     int? pageNo = null,
     int? pageSize = null,
     CancellationToken ct = default)
        {
            AppLogger.Info($"[Service] Fetching Shifts. CompanyId={companyId}, ShiftId={shiftId}, ShiftName='{Name}', IsActive={isActive}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            var shifts = await _masterRepository.GetShiftsAsync(shiftId, Name, companyId, sortOrder, ct);

            if (isActive.HasValue)
                shifts = shifts.Where(s => s.IsActive == isActive.Value);

            // Map to DTO
            var shiftDtos = shifts.Select(s => new ShiftDto
            {
                ShiftId = s.ShiftId,
                ShiftCode = s.ShiftCode,
                ShiftName = s.ShiftName,
                ShiftTypeId = s.ShiftTypeId,
                ShiftTypeName = s.ShiftType?.ShiftTypeName ?? string.Empty,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                CrossMidnight = s.CrossMidnight,
                //BreakMinutes = s.BreakMinutes,
                //GraceInMinutes = s.GraceInMinutes,
                //GraceOutMinutes = s.GraceOutMinutes,
                //MinHours = s.MinHours,
                //MaxHours = s.MaxHours,
                IsActive = s.IsActive,
                CreatedBy = s.CreatedBy,
                CreatedByName = s.CreatedByNavigation?.UserName,
                EditedBy = s.EditedBy,
                EditedByName = s.EditedByNavigation?.UserName,
                CreatedAt = s.CreatedAt,
                EditedAt = s.EditedAt,
                ReasonId = s.ReasonId
            });

            int totalCount = shiftDtos.Count();

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var pagedItems = shiftDtos.Skip((pageNo.Value - 1) * pageSize.Value)
                                          .Take(pageSize.Value);

                return new PagedResult<ShiftDto>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

            return new PagedResult<ShiftDto>
            {
                Items = shiftDtos,
                TotalCount = totalCount,
                PageNo = 0,
                PageSize = 0
            };
        }



        public async Task<ShiftDto> CreateShiftAsync(ShiftInDto dto, int userId, Guid companyId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(userId, nameof(userId));

            // Normalize shift name
            var normalizedShiftName = Regex.Replace(dto.ShiftName.Trim(), @"\s+", " ");

            AppLogger.Info($"[Service] Creating Shift. Code={dto.ShiftCode}, Name={normalizedShiftName}, UserId={userId}");

            if (!Regex.IsMatch(normalizedShiftName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Shift name can only contain letters and spaces. Numbers or special characters are not allowed.");

            // Check for duplicate shift names **only for the same company**
            var existingShifts = await _masterRepository.GetShiftsAsync(
                shiftId: null,
                Name: null,
                companyId: companyId, // filter by companyId
                sortOrder: "asc",
                ct: ct
            );

            if (existingShifts.Any(s =>
                s.CompanyId == companyId &&
                string.Equals(Regex.Replace(s.ShiftName.Trim(), @"\s+", " "), normalizedShiftName, StringComparison.OrdinalIgnoreCase)))
            {
                AppLogger.Warn($"[Service] Duplicate Shift creation attempt. Name='{normalizedShiftName}', CompanyId={companyId}, UserId={userId}");
                throw new InvalidOperationException($"Shift '{normalizedShiftName}' already exists for this company.");
            }

            // Generate shift code if not provided
            var shiftCode = !string.IsNullOrWhiteSpace(dto.ShiftCode)
                ? dto.ShiftCode.Trim()
                : $"SFT-{DateTime.UtcNow:yyyyMMddHHmmssfff}";

            var entity = new Shift
            {
                ShiftCode = shiftCode,
                ShiftTypeId = dto.ShiftTypeId,
                ShiftName = normalizedShiftName,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                CrossMidnight = dto.CrossMidnight,
                //BreakMinutes = dto.BreakMinutes,
                //GraceInMinutes = dto.GraceInMinutes,
                //GraceOutMinutes = dto.GraceOutMinutes,
                //MinHours = dto.MinHours,
                //MaxHours = dto.MaxHours,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                CompanyId = companyId
            };

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var savedShift = await _masterRepository.AddShiftAsync(entity, ct);

            // Use a DTO / anonymous object for audit logging to avoid cycles
            var auditDto = new
            {
                savedShift.ShiftId,
                savedShift.ShiftCode,
                savedShift.ShiftName,
                savedShift.ShiftTypeId,
                savedShift.StartTime,
                savedShift.EndTime,
                savedShift.CrossMidnight,
                //savedShift.BreakMinutes,
                //savedShift.GraceInMinutes,
                //savedShift.GraceOutMinutes,
                //savedShift.MinHours,
                //savedShift.MaxHours,
                savedShift.IsActive,
                savedShift.CreatedBy,
                savedShift.CreatedAt,
                savedShift.EditedBy,
                savedShift.EditedAt
            };

            var auditId = await _auditRepository.AddAsync(
                nameof(Shift),
                savedShift.ShiftId.ToString(),
                oldValue: null,
                newValue: auditDto,
                reasonText: "Created new shift record",
                userId,
                ct
            );

            savedShift.ReasonId = auditId;
            await _masterRepository.UpdateShiftAsync(savedShift, ct);

            scope.Complete();

            AppLogger.Info($"[Service] Shift created successfully. Id={savedShift.ShiftId}, AuditId={auditId}");

            // Map to DTO to return
            var shiftDto = new ShiftDto
            {
                ShiftId = savedShift.ShiftId,
                ShiftCode = savedShift.ShiftCode,
                ShiftName = savedShift.ShiftName,
                ShiftTypeId = savedShift.ShiftTypeId,
                ShiftTypeName = savedShift.ShiftType?.ShiftTypeName ?? string.Empty,
                StartTime = savedShift.StartTime,
                EndTime = savedShift.EndTime,
                CrossMidnight = savedShift.CrossMidnight,
                //BreakMinutes = savedShift.BreakMinutes,
                //GraceInMinutes = savedShift.GraceInMinutes,
                //GraceOutMinutes = savedShift.GraceOutMinutes,
                //MinHours = savedShift.MinHours,
                //MaxHours = savedShift.MaxHours,
                IsActive = savedShift.IsActive,
                CreatedBy = savedShift.CreatedBy,
                CreatedByName = savedShift.CreatedByNavigation?.UserName,
                EditedBy = savedShift.EditedBy,
                EditedByName = savedShift.EditedByNavigation?.UserName,
                CreatedAt = savedShift.CreatedAt,
                EditedAt = savedShift.EditedAt,
                ReasonId = savedShift.ReasonId
            };

            return shiftDto;
        }



        public async Task<bool> UpdateShiftAsync(ShiftUpdateDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(userId, nameof(userId));

            // Normalize shift name
            var normalizedShiftName = Regex.Replace(dto.ShiftName.Trim(), @"\s+", " ");

            AppLogger.Info($"[Service] Updating Shift. Id={dto.ShiftId}, UserId={userId}");

            // Validate shift name
            if (!Regex.IsMatch(normalizedShiftName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Shift name can only contain letters and spaces. Numbers or special characters are not allowed.");

            // Get the existing shift entity
            var entity = await _masterRepository.GetShiftByIdAsync(dto.ShiftId, ct);
            if (entity == null)
            {
                AppLogger.Warn($"[Service] Shift not found. Id={dto.ShiftId}");
                throw new KeyNotFoundException($"Shift record {dto.ShiftId} not found.");
            }

            // CompanyId from user context (token)
            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
                throw new UnauthorizedAccessException("CompanyId missing in token.");

            // Create an audit-safe snapshot (exclude navigation properties)
            var oldSnapshot = new
            {
                entity.ShiftId,
                entity.ShiftCode,
                entity.ShiftTypeId,
                entity.ShiftName,
                entity.StartTime,
                entity.EndTime,
                entity.CrossMidnight,
                //entity.BreakMinutes,
                //entity.GraceInMinutes,
                //entity.GraceOutMinutes,
                //entity.MinHours,
                //entity.MaxHours,
                entity.IsActive,
                entity.CreatedBy,
                entity.CreatedAt,
                entity.EditedBy,
                entity.EditedAt
            };

            // Check for duplicate shift name within the same company
            var existingShifts = await _masterRepository.GetShiftsAsync(
                shiftId: null,
                Name: null,
                companyId: companyId,
                sortOrder: "asc",
                ct: ct
            );

            if (existingShifts.Any(s =>
                s.ShiftId != dto.ShiftId &&
                s.CompanyId == companyId && // check companyId match
                string.Equals(Regex.Replace(s.ShiftName.Trim(), @"\s+", " "), normalizedShiftName, StringComparison.OrdinalIgnoreCase)))
            {
                AppLogger.Warn($"[Service] Duplicate Shift update attempt. Name='{normalizedShiftName}', CompanyId={companyId}");
                throw new InvalidOperationException($"Shift '{normalizedShiftName}' already exists for this company.");
            }

            // Update entity properties
            entity.ShiftCode = dto.ShiftCode;
            entity.ShiftTypeId = dto.ShiftTypeId;
            entity.ShiftName = normalizedShiftName;
            entity.StartTime = dto.StartTime;
            entity.EndTime = dto.EndTime;
            entity.CrossMidnight = dto.CrossMidnight;
            //entity.BreakMinutes = dto.BreakMinutes;
            //entity.GraceInMinutes = dto.GraceInMinutes;
            //entity.GraceOutMinutes = dto.GraceOutMinutes;
            //entity.MinHours = dto.MinHours;
            //entity.MaxHours = dto.MaxHours;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _masterRepository.UpdateShiftAsync(entity, ct);

            // Create audit entry with JSON-safe snapshots
            var auditId = await _auditRepository.AddAsync(
                nameof(Shift),
                entity.ShiftId.ToString(),
                oldSnapshot,
                new
                {
                    entity.ShiftId,
                    entity.ShiftCode,
                    entity.ShiftTypeId,
                    entity.ShiftName,
                    entity.StartTime,
                    entity.EndTime,
                    entity.CrossMidnight,
                    //entity.BreakMinutes,
                    //entity.GraceInMinutes,
                    //entity.GraceOutMinutes,
                    //entity.MinHours,
                    //entity.MaxHours,
                    entity.IsActive,
                    entity.CreatedBy,
                    entity.CreatedAt,
                    entity.EditedBy,
                    entity.EditedAt
                },
                dto.ReasonToEdit ?? "Updated shift record",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateShiftAsync(entity, ct);

            scope.Complete();

            AppLogger.Info($"[Service] Shift updated successfully. Id={entity.ShiftId}, AuditId={auditId}");
            return true;
        }



        public async Task<bool> DeleteShiftAsync(short shiftId, int deletedBy, CancellationToken ct = default)
        {
            AppLogger.Info($"[Service] Request to soft delete Shift. Id={shiftId}, DeletedBy={deletedBy}");

            var entity = await _masterRepository.GetShiftByIdAsync(shiftId, ct);
            if (entity == null)
            {
                AppLogger.Warn($"[Service] Shift not found. Id={shiftId}");
                throw new KeyNotFoundException($"Shift record {shiftId} not found.");
            }

            // Prevent deletion if referenced in AssignShift
            var isReferenced = await _masterRepository.IsShiftReferencedAsync(shiftId, ct);
            if (isReferenced)
            {
                AppLogger.Warn($"[Service] Shift cannot be deleted as it is assigned in AssignShift. Id={shiftId}");
                throw new InvalidOperationException("Shift cannot be deleted because it is assigned to an employee.");
            }

            var oldSnapshot = entity;

            // Soft delete
            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _masterRepository.DeleteShiftAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Shift),
                entity.ShiftId.ToString(),
                oldSnapshot,
                entity,
                "Shift marked as inactive (soft delete)",
                deletedBy,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateShiftAsync(entity, ct);

            scope.Complete();

            AppLogger.Info($"[Service] Shift soft deleted successfully. Id={entity.ShiftId}, AuditId={auditId}");
            return true;
        }



        public async Task<PagedResult<AchievementTypeDto>> GetAchievementTypesAsync(
     int? id = null,
     string? name = null,
     int? pageNo = null,
     int? pageSize = null,
     string? sortOrder = "asc",  
     CancellationToken ct = default)
        {
            AppLogger.Info($"[Service] Fetching AchievementTypes. Id={id}, Name={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

           
            var achievementTypes = await _masterRepository.GetAchievementTypesAsync(id, null, sortOrder, ct);

            if (id.HasValue)
                achievementTypes = achievementTypes.Where(a => a.AchievementTypeId == id.Value).ToList();

            if (!string.IsNullOrWhiteSpace(name))
            {
                achievementTypes = achievementTypes
                    .Where(a => a.TypeName != null && a.TypeName.Contains(name, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            int totalCount = achievementTypes.Count();

            var dtos = achievementTypes.Select(a => new AchievementTypeDto
            {
                AchievementTypeId = a.AchievementTypeId,
                TypeName = a.TypeName,
                IsActive = a.IsActive,
                CreatedBy = a.CreatedBy,
                EditedBy = a.EditedBy,
                CreatedAt = a.CreatedAt,
                EditedAt = a.EditedAt,
                ReasonId = a.ReasonId
            }).ToList();

            
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var pagedItems = dtos
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToList();

                AppLogger.Info($"[Service] Retrieved {pagedItems.Count} AchievementTypes out of {totalCount}");

                return new PagedResult<AchievementTypeDto>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

          
            AppLogger.Info($"[Service] Retrieved all {totalCount} AchievementTypes without pagination");

            return new PagedResult<AchievementTypeDto>
            {
                Items = dtos,
                TotalCount = totalCount,
                PageNo = 0,
                PageSize = 0
            };
        }




        public async Task AddAchievementTypeAsync(string typeName, int userId, CancellationToken ct = default)
    {
        AppLogger.Info($"[Service] Creating AchievementType. Name={typeName}, UserId={userId}");

        if (string.IsNullOrWhiteSpace(typeName))
        {
            AppLogger.Warn("[Service] TypeName cannot be null or empty.");
            throw new ArgumentException("TypeName cannot be null or empty.", nameof(typeName));
        }

        // Normalize type name
        var normalizedTypeName = Regex.Replace(typeName.Trim(), @"\s+", " ");

            // Check for duplicate
            var existingTypes = await _masterRepository.GetAchievementTypesAsync(null, null, "asc", ct);

            if (existingTypes.Any(a =>
            string.Equals(Regex.Replace(a.TypeName.Trim(), @"\s+", " "), normalizedTypeName, StringComparison.OrdinalIgnoreCase)))
        {
            AppLogger.Warn($"[Service] Duplicate AchievementType creation attempt. Name={normalizedTypeName}");
            throw new InvalidOperationException($"Achievement type '{normalizedTypeName}' already exists.");
        }

        var entity = new AchievementType
        {
            TypeName = normalizedTypeName,
            IsActive = true,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        await _masterRepository.AddAsync(entity, ct);

        var auditId = await _auditRepository.AddAsync(
            nameof(AchievementType),
            entity.AchievementTypeId.ToString(),
            oldValue: null,
            newValue: entity,
            reasonText: "Achievement Type Created",
            userId,
            ct
        );

        entity.ReasonId = auditId;
        await _masterRepository.UpdateAsync(entity, ct);

        scope.Complete();

        AppLogger.Info($"[Service] AchievementType created successfully. Id={entity.AchievementTypeId}, AuditId={auditId}");
    }

    public async Task<bool> UpdateAchievementTypeAsync(int id, string typeName, int userId, CancellationToken ct = default)
    {
        AppLogger.Info($"[Service] Updating AchievementType. Id={id}, NewName={typeName}, UserId={userId}");

        if (string.IsNullOrWhiteSpace(typeName))
        {
            AppLogger.Warn("[Service] TypeName cannot be null or empty.");
            throw new ArgumentException("TypeName cannot be null or empty.", nameof(typeName));
        }

        var entity = await _masterRepository.GetByIdAsync(id, ct);
        if (entity == null)
        {
            AppLogger.Warn($"[Service] AchievementType not found. Id={id}");
            throw new KeyNotFoundException($"Achievement Type with Id {id} not found.");
        }

        var normalizedTypeName = Regex.Replace(typeName.Trim(), @"\s+", " ");

            
            var existingTypes = await _masterRepository.GetAchievementTypesAsync(null, null, "asc", ct);

            if (existingTypes.Any(a =>
            a.AchievementTypeId != id &&
            string.Equals(Regex.Replace(a.TypeName.Trim(), @"\s+", " "), normalizedTypeName, StringComparison.OrdinalIgnoreCase)))
        {
            AppLogger.Warn($"[Service] Duplicate AchievementType update attempt. Name={normalizedTypeName}, Id={id}");
            throw new InvalidOperationException($"Achievement type '{normalizedTypeName}' already exists.");
        }

        var oldValueJson = entity;

        entity.TypeName = normalizedTypeName;
        entity.EditedBy = userId;
        entity.EditedAt = DateTime.UtcNow;

        using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        await _masterRepository.UpdateAsync(entity, ct);

        var auditId = await _auditRepository.AddAsync(
            nameof(AchievementType),
            entity.AchievementTypeId.ToString(),
            oldValueJson,
            entity,
            "Achievement Type Updated",
            userId,
            ct
        );

        entity.ReasonId = auditId;
        await _masterRepository.UpdateAsync(entity, ct);

        scope.Complete();

        AppLogger.Info($"[Service] AchievementType updated successfully. Id={entity.AchievementTypeId}, AuditId={auditId}");
        return true;
    }

        public async Task<bool> DeleteAchievementTypeAsync(int id, int userId, CancellationToken ct = default)
        {
            AppLogger.Info($"[Service] Soft deleting AchievementType. Id={id}, UserId={userId}");

            // Step 1: Fetch entity
            var entity = await _masterRepository.GetByIdAsync(id, ct);
            if (entity == null)
            {
                AppLogger.Warn($"[Service] AchievementType not found for deletion. Id={id}");
                throw new KeyNotFoundException($"Achievement Type with Id {id} not found.");
            }

           
            bool isUsed = await _masterRepository.IsAchievementTypeInUseAsync(id, ct);
            if (isUsed)
            {
                AppLogger.Warn($"[Service] Cannot delete AchievementType Id={id} as it is in use in Achievements table.");
                throw new InvalidOperationException("Cannot delete this Achievement Type because it is already used in Achievements.");
            }

            var oldValueJson = entity;

            // Step 3: Perform soft delete
            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _masterRepository.DeleteAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(AchievementType),
                entity.AchievementTypeId.ToString(),
                oldValueJson,
                entity,
                "Achievement Type marked as inactive (soft delete)",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            scope.Complete();

            AppLogger.Info($"[Service] AchievementType soft deleted successfully. Id={entity.AchievementTypeId}, AuditId={auditId}");
            return true;
        }

        public async Task<IEnumerable<MenusDto>> GetMenusAsyncs(int? menuId, CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching menus. MenuId={menuId?.ToString() ?? "null"}");

            var menus = await _masterRepository.GetMenusAsync(menuId, ct);

            var menuDtos = menus.Select(m => new MenusDto
            {
                MenuId = m.MenuId,
                MenuName = m.MenuName,
                Path = m.Path,
                ParentId = m.MenuParentId,
                IsActive = m.IsActive
            }).ToList();

            AppLogger.Info($"[Service] Retrieved {menuDtos.Count} menus.");
            return menuDtos;
        }

        public async Task<IEnumerable<GetMenuDto>> GetMenusAsync(int? id = null, CancellationToken ct = default)
        {
            AppLogger.Info($"Fetching menus. Id filter = {id}");

            var menus = await _masterRepository.GetMenusAsync(id, ct);

            if (id.HasValue)
            {
                var target = menus.FirstOrDefault(m => m.MenuId == id.Value);
                if (target == null)
                {
                    AppLogger.Warn($"Menu with Id {id} not found.");
                    return Enumerable.Empty<GetMenuDto>();
                }

                AppLogger.Info($"Menu with Id {id} retrieved successfully.");
                return new List<GetMenuDto> { BuildMenuDto(target) };
            }

            AppLogger.Info("Fetching root menus with children.");
            return menus
                .Where(m => m.MenuParentId == null)
                .Select(BuildMenuDto)
                .ToList();
        }
        private GetMenuDto BuildMenuDto(Menu menu) { var children = menu.InverseMenuParent?.Where(c => c.IsActive).Select(BuildMenuDto).ToList(); return new GetMenuDto { MenuId = menu.MenuId, MenuName = menu.MenuName, Path = menu.Path, MenuParentId = menu.MenuParentId, Children = children?.Any() == true ? children : null }; }
        public async Task AddMenuAsync(MenuDto menuDto, int userId, CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Attempting to add menu: {JsonSerializer.Serialize(menuDto)}");

            if (string.IsNullOrWhiteSpace(menuDto.MenuName))
            {
                AppLogger.Warn("[Service] MenuName cannot be null or empty.");
                throw new ArgumentException("MenuName cannot be null or empty.", nameof(menuDto.MenuName));
            }

            
            var existingMenus = await _masterRepository.GetMenusAsync(null, ct);
            if (existingMenus.Any(m =>
                m.MenuName.Equals(menuDto.MenuName, StringComparison.OrdinalIgnoreCase) &&
                m.MenuParentId == menuDto.ParentId &&
                m.IsActive)) 
            {
                AppLogger.Warn($"[Service] Duplicate menu '{menuDto.MenuName}' detected under ParentId {menuDto.ParentId}");
                throw new InvalidOperationException($"A menu with name '{menuDto.MenuName}' already exists.");
            }

            var entity = new Menu
            {
                MenuName = menuDto.MenuName,
                Path = menuDto.Path,
                MenuParentId = menuDto.ParentId,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _masterRepository.AddAsync(entity, ct);

            var auditDto = new
            {
                entity.MenuId,
                entity.MenuName,
                entity.Path,
                entity.MenuParentId,
                entity.IsActive,
                entity.CreatedBy,
                entity.CreatedAt
            };

            var auditId = await _auditRepository.AddAsync(
                nameof(Menu),
                entity.MenuId.ToString(),
                oldValue: null,
                newValue: JsonSerializer.Serialize(auditDto),
                reasonText: "Menu Created",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            scope.Complete();

            AppLogger.Info($"[Service] Menu '{entity.MenuName}' created successfully with Id {entity.MenuId}, AuditId={auditId}");
        }

        public async Task<bool> UpdateMenuAsync(int id, MenuDto menuDto, int userId, CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Updating menu {id} with data: {JsonSerializer.Serialize(menuDto)}");

            if (string.IsNullOrWhiteSpace(menuDto.MenuName))
            {
                AppLogger.Warn("[Service] MenuName cannot be null or empty.");
                throw new ArgumentException("MenuName cannot be null or empty.", nameof(menuDto.MenuName));
            }

            // Fetch existing menu
            var entity = await _masterRepository.GetByMenuIdAsync(id, ct);
            if (entity == null)
            {
                AppLogger.Warn($"[Service] Menu with Id {id} not found for update.");
                throw new KeyNotFoundException($"Menu with Id {id} not found.");
            }

            // Check for duplicates
            var existingMenus = await _masterRepository.GetMenusAsync(null, ct);
            if (existingMenus.Any(m =>
                m.MenuId != id &&
                m.MenuName.Equals(menuDto.MenuName, StringComparison.OrdinalIgnoreCase) &&
                m.MenuParentId == menuDto.ParentId))
            {
                AppLogger.Warn($"[Service] Duplicate menu '{menuDto.MenuName}' detected under ParentId {menuDto.ParentId}");
                throw new InvalidOperationException($"Menu '{menuDto.MenuName}' already exists under the same parent.");
            }

            var oldValueJson = entity;

            // Apply updates
            entity.MenuName = menuDto.MenuName;
            entity.Path = menuDto.Path;
            entity.MenuParentId = menuDto.ParentId;
            entity.EditedBy = userId;
            entity.UpdatedAt = DateTime.UtcNow;

            // Use TransactionScope instead of _context
            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _masterRepository.UpdateAsync(entity, ct);

            // Audit the changes
            var auditId = await _auditRepository.AddAsync(
                nameof(Menu),
                entity.MenuId.ToString(),
                oldValueJson,
                entity,
                "Menu Updated",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            scope.Complete();

            AppLogger.Info($"[Service] Menu {id} updated successfully. AuditId={auditId}");
            return true;
        }


        public async Task<bool> DeleteMenuAsync(int id, int userId, CancellationToken ct = default)
        {
            AppLogger.Debug($"Deleting menu {id} by user {userId}");

            var menu = await _masterRepository.GetByMenuIdAsync(id, ct);
            if (menu == null)
            {
                AppLogger.Warn($"Menu with Id {id} not found for delete.");
                return false;
            }

            var oldValueJson = JsonSerializer.Serialize(menu);

            menu.IsActive = false;
            menu.EditedBy = userId;
            menu.UpdatedAt = DateTime.UtcNow;

            await _masterRepository.UpdateAsync(menu, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Menu),
                menu.MenuId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(menu),
                "Menu marked as inactive (soft delete)",
                userId,
                ct
            );

            menu.ReasonId = auditId;
            await _masterRepository.UpdateAsync(menu, ct);

            AppLogger.Info($"Menu {id} soft deleted by user {userId}");
            return true;
        }

        public async Task<IEnumerable<MenuTransactionResponseDto>> GetMenuTransactionsAsync(
         long? id = null,
         short? roleId = null,
         string? userRole = null,
         Guid? companyId = null,
         CancellationToken ct = default)
        {
            bool isSuperAdmin = string.Equals(userRole, "Super Admin", StringComparison.OrdinalIgnoreCase);

            // For non–Super Admin users, companyId must be present
            if (!isSuperAdmin && (!companyId.HasValue || companyId == Guid.Empty))
                throw new UnauthorizedAccessException("CompanyId is required for non–Super Admin users.");

            // Repository handles filtering logic
            var transactions = await _masterRepository.GetMenuTransactionsAsync(
                id,
                roleId,
                companyId,
                isSuperAdmin,
                ct);

            if (!transactions.Any())
                return Enumerable.Empty<MenuTransactionResponseDto>();

            var roleIds = transactions.Select(t => t.RoleId).Distinct().ToList();

            var allMenuIds = transactions
                .Where(t => t.MenuId.HasValue)
                .Select(t => t.MenuId!.Value)
                .Distinct()
                .ToList();

            var menus = await _masterRepository.GetMenusByIdsAsync(allMenuIds, ct);

            var result = roleIds.Select(rid => new MenuTransactionResponseDto
            {
                RoleId = rid,
                Menus = transactions
                    .Where(t => t.RoleId == rid && t.IsActive)
                    .Select(t =>
                    {
                        var menu = menus.FirstOrDefault(m => m.MenuId == t.MenuId);
                        return menu != null
                            ? new GetMenusDto
                            {
                                MenuTransactionId = t.MenuTransactionId,
                                MenuId = menu.MenuId,
                                MenuName = menu.MenuName,
                                Path = menu.Path
                            }
                            : null;
                    })
                    .Where(x => x != null)
                    .Cast<GetMenusDto>()
                    .ToList()
            }).ToList();

            return result;
        }
        public async Task<List<RoleMenuResponseDto>> GetRoleMenusAsync(
     Guid companyId,
     int? menuId,
     CancellationToken ct)
        {
            var roles = await _masterRepository.GetRolesAsync(companyId, ct);

            List<Menu> rootMenus;

            if (menuId == null || menuId == 0)
                rootMenus = await _masterRepository.GetAllActiveMenusWithTreeAsync(ct);
            else
                rootMenus = await _masterRepository.GetMenuTreeByMenuIdAsync(menuId.Value, ct);

            var response = new List<RoleMenuResponseDto>();

            foreach (var role in roles)
            {
                var transactions = await _masterRepository.GetMenuTransactionsAsync(role.RoleId, companyId, ct);

                var allowedMenuIds = transactions.Select(t => t.MenuId).ToHashSet();
                var allowedMenuIdsClean = allowedMenuIds
            .Where(id => id.HasValue)
            .Select(id => id.Value)
            .ToHashSet();

                var mappedMenus = rootMenus
                    .Where(m => allowedMenuIdsClean.Contains(m.MenuId))
                    .Select(m => MapMenuTree(m, allowedMenuIdsClean))
                    .ToList();


                response.Add(new RoleMenuResponseDto
                {
                    RoleId = role.RoleId,
                    RoleName = role.RoleName,
                    Menus = mappedMenus
                });
            }

            return response;
        }



        private MenuDtos MapMenuTree(Menu menu, HashSet<int> allowedMenuIds)
        {
            return new MenuDtos
            {
                MenuId = menu.MenuId,
                MenuName = menu.MenuName,
                Path = menu.Path,
                Children = menu.InverseMenuParent
                    .Where(c => c.IsActive && allowedMenuIds.Contains(c.MenuId))
                    .Select(c => MapMenuTree(c, allowedMenuIds))
                    .ToList()
            };
        }
        public async Task AddMenuTransactionAsync(
         List<MenuTransactionInDto> dtos,
         int userId,
         Guid companyId,
         CancellationToken ct = default)
        {
            if (dtos == null || !dtos.Any())
                throw new ArgumentException("Request payload cannot be empty.", nameof(dtos));

            await using var transaction = await _masterRepository.BeginTransactionAsync(ct);

            try
            {
                foreach (var dto in dtos)
                {
                    if (dto.RoleId <= 0)
                        throw new ArgumentException("RoleId must be provided.", nameof(dto.RoleId));

                    if (dto.MenuIds == null || !dto.MenuIds.Any())
                        throw new ArgumentException("MenuIds must be provided.", nameof(dto.MenuIds));

                    // 🔹 Fetch existing active transactions for this role & company
                    var existingTransactions = (await _masterRepository.GetMenuTransactionsAsync(
                        id: null,
                        roleId: dto.RoleId,
                        companyId: companyId,
                        ct: ct
                    )).ToList();

                    var existingMenuIds = existingTransactions
                        .Where(x => x.IsActive)
                        .Select(x => x.MenuId)
                        .ToHashSet();

                    var newMenuIds = dto.MenuIds.ToHashSet();

                    
                    var toDeactivate = existingTransactions
                        .Where(x => x.IsActive && !newMenuIds.Contains((int)x.MenuId))
                        .ToList();

                    foreach (var old in toDeactivate)
                    {
                        old.IsActive = false;
                        old.EditedBy = userId;
                        old.EditedAt = DateTime.UtcNow;
                        await _masterRepository.UpdateAsync(old, ct);

                        await _auditRepository.AddAsync(
                            nameof(MenuTransaction),
                            old.MenuTransactionId.ToString(),
                            oldValue: JsonSerializer.Serialize(old),
                            newValue: JsonSerializer.Serialize(new { old.MenuId, old.RoleId, old.IsActive }),
                            reasonText: $"Menu Transaction deactivated for RoleId {dto.RoleId}, MenuId {old.MenuId}",
                            userId,
                            ct
                        );
                    }

                   
                    foreach (var menuId in newMenuIds)
                    {
                        var existing = existingTransactions
                            .FirstOrDefault(x => x.MenuId == menuId);

                        if (existing != null)
                        {
                            if (!existing.IsActive)
                            {
                                existing.IsActive = true;
                                existing.EditedBy = userId;
                                existing.EditedAt = DateTime.UtcNow;
                                await _masterRepository.UpdateAsync(existing, ct);
                            }
                            continue; // already active or reactivated
                        }

                       
                        var entity = new MenuTransaction
                        {
                            RoleId = dto.RoleId,
                            MenuId = menuId,
                            CompanyId = companyId,
                            IsActive = true,
                            CreatedBy = userId,
                            CreatedAt = DateTime.UtcNow
                        };

                        entity = await _masterRepository.AddAsync(entity, ct);

                        var auditId = await _auditRepository.AddAsync(
                            nameof(MenuTransaction),
                            entity.MenuTransactionId.ToString(),
                            oldValue: null,
                            newValue: JsonSerializer.Serialize(entity),
                            reasonText: $"Menu Transaction added for RoleId {dto.RoleId}, MenuId {menuId}",
                            userId,
                            ct
                        );

                        entity.ReasonId = auditId;
                        await _masterRepository.UpdateAsync(entity, ct);
                    }
                }

                await transaction.CommitAsync(ct);
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }



        public async Task<bool> UpdateMenuTransactionAsync(
        List<MenuTransactionInDto> dtos,
        int userId,
        Guid companyId,               
        CancellationToken ct = default)
        {
            if (dtos == null || !dtos.Any())
                throw new ArgumentException("Payload cannot be empty.", nameof(dtos));

            await using var transaction = await _masterRepository.BeginTransactionAsync(ct);

            try
            {
                foreach (var dto in dtos)
                {
                    if (dto.RoleId <= 0)
                        throw new ArgumentException("RoleId is required.");

                    if (dto.MenuIds == null || !dto.MenuIds.Any())
                        throw new ArgumentException("MenuIds must be provided for update.", nameof(dto.MenuIds));

                    var existing = await _masterRepository.GetMenuTransactionsAsync(
                        id: null,
                        roleId: dto.RoleId,
                        companyId: companyId,         
                        ct: ct
                    );

                    // Deactivate old
                    var toDeactivate = existing
                        .Where(x => x.IsActive && !dto.MenuIds.Contains((int)x.MenuId))
                        .ToList();

                    foreach (var old in toDeactivate)
                    {
                        old.IsActive = false;
                        old.EditedBy = userId;
                        old.EditedAt = DateTime.UtcNow;

                        await _masterRepository.UpdateAsync(old, ct);

                        await _auditRepository.AddAsync(
                            nameof(MenuTransaction),
                            old.MenuTransactionId.ToString(),
                            oldValue: JsonSerializer.Serialize(old),
                            newValue: null,
                            reasonText: $"Menu Deactivated for RoleId {dto.RoleId}, MenuId {old.MenuId}",
                            userId,
                            ct
                        );
                    }

                    // Activate / Create new
                    foreach (var menuId in dto.MenuIds)
                    {
                        var active = existing.FirstOrDefault(x => x.MenuId == menuId && x.IsActive);
                        if (active != null)
                            continue;

                        var entity = existing.FirstOrDefault(x => x.MenuId == menuId);

                        if (entity == null)
                        {
                            entity = new MenuTransaction
                            {
                                RoleId = dto.RoleId,
                                MenuId = menuId,
                                CompanyId = companyId,
                                IsActive = true,
                                CreatedBy = userId,
                                CreatedAt = DateTime.UtcNow
                            };

                            entity = await _masterRepository.AddAsync(entity, ct);
                        }
                        else
                        {
                            entity.IsActive = true;
                            entity.EditedBy = userId;
                            entity.EditedAt = DateTime.UtcNow;
                            await _masterRepository.UpdateAsync(entity, ct);
                        }

                        var auditId = await _auditRepository.AddAsync(
                            nameof(MenuTransaction),
                            entity.MenuTransactionId.ToString(),
                            oldValue: null,
                            newValue: JsonSerializer.Serialize(entity),
                            reasonText: $"Menu Activated for RoleId {dto.RoleId}, MenuId {menuId}",
                            userId,
                            ct
                        );

                        entity.ReasonId = auditId;
                        await _masterRepository.UpdateAsync(entity, ct);
                    }
                }

                await transaction.CommitAsync(ct);
                return true;
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }



        public async Task<bool> DeleteMenuTransactionsByRoleAsync(short roleId, int userId, Guid companyId, CancellationToken ct = default)
        {
            AppLogger.Debug($"Deleting MenuTransactions for RoleId={roleId}, CompanyId={companyId}, by UserId={userId}");

            if (roleId <= 0)
                throw new ArgumentException("RoleId must be greater than 0.", nameof(roleId));

            // Fetch MenuTransactions for this role and company (repo handles SuperAdmin)
            var entities = await _masterRepository.GetMenuTransactionsAsync(
                id: null,
                roleId: roleId,
                companyId: companyId,
                ct: ct
            );

            var activeEntities = entities.Where(mt => mt.IsActive).ToList();

            if (!activeEntities.Any())
            {
                AppLogger.Warn($"No active MenuTransactions found for RoleId {roleId} and CompanyId {companyId}.");
                throw new InvalidOperationException($"No active MenuTransactions found for RoleId {roleId}.");
            }

            foreach (var entity in activeEntities)
            {
                var oldValue = entity.MenuId;

                entity.IsActive = false;
                entity.EditedBy = userId;
                entity.EditedAt = DateTime.UtcNow;

                await _masterRepository.UpdateAsync(entity, ct);

                var auditId = await _auditRepository.AddAsync(
                    nameof(MenuTransaction),
                    entity.MenuTransactionId.ToString(),
                    oldValue,
                    entity,
                    reasonText: $"Menu Transaction for RoleId {roleId} marked inactive (soft delete)",
                    userId,
                    ct
                );

                entity.ReasonId = auditId;
                await _masterRepository.UpdateAsync(entity, ct);
            }

            AppLogger.Info($"MenuTransactions for RoleId={roleId}, CompanyId={companyId} soft deleted successfully.");
            return true;
        }





        public async Task<PagedResult<MasterMetaDto>> GetMasterMetaAsync(
    short? id = null,
    string? name = null,
    string? sortOrder = "asc", 
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            AppLogger.Info($"Fetching MasterMeta. Id={id}, Name={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            
            var entities = await _masterRepository.GetMasterMetaAsync(id, null, sortOrder, ct);

            // Filter again for extra safety
            if (id.HasValue)
                entities = entities.Where(m => m.MasterId == id.Value).ToList();

            if (!string.IsNullOrWhiteSpace(name))
            {
                entities = entities
                    .Where(m => m.MasterName != null && m.MasterName.Contains(name, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            int totalCount = entities.Count();

            // Pagination
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var pagedItems = entities
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .Select(m => new MasterMetaDto
                    {
                        MasterId = m.MasterId,
                        MasterName = m.MasterName,
                        ColumnName = m.ColumnName,
                        ColumnId = m.ColumnId ?? string.Empty,
                        EndpointName = m.EndpointName,
                        IsActive = m.IsActive
                    })
                    .ToList();

                return new PagedResult<MasterMetaDto>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

            // Return all if no pagination
            var allItems = entities.Select(m => new MasterMetaDto
            {
                MasterId = m.MasterId,
                MasterName = m.MasterName,
                ColumnName = m.ColumnName,
                ColumnId = m.ColumnId ?? string.Empty,
                EndpointName = m.EndpointName,
                IsActive = m.IsActive
            }).ToList();

            return new PagedResult<MasterMetaDto>
            {
                Items = allItems,
                TotalCount = totalCount,
                PageNo = 0,
                PageSize = 0
            };
        }
        public async Task AddMasterMetaAsync(MasterMetaInDto dto, int userId, CancellationToken ct = default)
    {
        AppLogger.Debug($"[Service] Attempting to add MasterMeta: {JsonSerializer.Serialize(dto)}");

        if (string.IsNullOrWhiteSpace(dto.MasterName))
            throw new ArgumentException("MasterName cannot be null or empty.", nameof(dto.MasterName));

        // Normalize MasterName
        var normalizedMasterName = Regex.Replace(dto.MasterName.Trim(), @"\s+", " ");

           
            var existing = await _masterRepository.GetMasterMetaAsync(
                id: null,
                name: null,
                sortOrder: "asc",
                ct: ct
            );
            if (existing.Any(m =>
            string.Equals(Regex.Replace(m.MasterName.Trim(), @"\s+", " "), normalizedMasterName, StringComparison.OrdinalIgnoreCase)))
        {
            AppLogger.Warn($"[Service] Duplicate MasterMeta detected: '{normalizedMasterName}'");
            throw new InvalidOperationException($"MasterMeta '{normalizedMasterName}' already exists.");
        }

        var entity = new MasterMetum
        {
            MasterName = normalizedMasterName,
            ColumnName = dto.ColumnName ?? string.Empty,
            ColumnId = dto.ColumnId ?? string.Empty,
            EndpointName = dto.EndpointName ?? string.Empty,
            IsActive = true,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        await _masterRepository.AddAsync(entity, ct);

        var auditId = await _auditRepository.AddAsync(
            nameof(MasterMetum),
            entity.MasterId.ToString(),
            oldValue: null,
            newValue: entity,
            reasonText: "MasterMeta Created",
            userId,
            ct
        );

        entity.ReasonId = auditId;
        await _masterRepository.UpdateAsync(entity, ct);

        scope.Complete();

        AppLogger.Info($"[Service] MasterMeta '{normalizedMasterName}' created successfully with Id {entity.MasterId}, AuditId={auditId}");
    }


    public async Task<bool> UpdateMasterMetaAsync(short id, MasterMetaInDto dto, int userId, CancellationToken ct = default)
    {
        AppLogger.Debug($"[Service] Updating MasterMeta {id} with data: {JsonSerializer.Serialize(dto)}");

        if (string.IsNullOrWhiteSpace(dto.MasterName))
            throw new ArgumentException("MasterName cannot be null or empty.", nameof(dto.MasterName));

        var entity = await _masterRepository.GetByMasterIdAsync(id, ct);
        if (entity == null)
        {
            AppLogger.Warn($"[Service] MasterMeta with Id {id} not found for update.");
            throw new KeyNotFoundException($"MasterMeta with Id {id} not found.");
        }

        // Normalize MasterName
        var normalizedMasterName = Regex.Replace(dto.MasterName.Trim(), @"\s+", " ");

            // Check for duplicate
            var existing = await _masterRepository.GetMasterMetaAsync(
          id: null,
          name: null,
          sortOrder: "asc", 
          ct: ct
      );

            if (existing.Any(m =>
            m.MasterId != id &&
            string.Equals(Regex.Replace(m.MasterName.Trim(), @"\s+", " "), normalizedMasterName, StringComparison.OrdinalIgnoreCase)))
        {
            AppLogger.Warn($"[Service] Duplicate MasterMeta detected: '{normalizedMasterName}'");
            throw new InvalidOperationException($"MasterMeta '{normalizedMasterName}' already exists.");
        }

        var oldValueJson = entity;

        entity.MasterName = normalizedMasterName;
        entity.ColumnName = dto.ColumnName ?? string.Empty;
        entity.ColumnId = dto.ColumnId ?? string.Empty;
        entity.EndpointName = dto.EndpointName?? string.Empty;
        entity.EditedBy = userId;
        entity.EditedAt = DateTime.UtcNow;

        using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        await _masterRepository.UpdateAsync(entity, ct);

        var auditId = await _auditRepository.AddAsync(
            nameof(MasterMetum),
            entity.MasterId.ToString(),
            oldValueJson,
            entity,
            "MasterMeta Updated",
            userId,
            ct
        );

        entity.ReasonId = auditId;
        await _masterRepository.UpdateAsync(entity, ct);

        scope.Complete();

        AppLogger.Info($"[Service] MasterMeta {id} updated successfully with AuditId={auditId}.");
        return true;
    }
    public async Task<bool> DeleteMasterMetaAsync(short id, int userId, CancellationToken ct = default)
        {
            AppLogger.Debug($"Deleting MasterMeta {id} by user {userId}");

            var entity = await _masterRepository.GetByMasterIdAsync(id, ct);
            if (entity == null)
            {
                AppLogger.Warn($"MasterMeta with Id {id} not found for delete.");
                return false;
            }

            var oldValueJson = entity;

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(MasterMetum),
                entity.MasterId.ToString(),
                oldValueJson,
                entity,
                "MasterMeta marked as inactive (soft delete)",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            AppLogger.Info($"MasterMeta {id} soft deleted successfully.");
            return true;
        }
        public async Task<PagedResult<ShiftTypeDto>> GetShiftTypesAsync(
       int? id = null,
       string? name = null,
       int? pageNo = null,
       int? pageSize = null,
       string? sortOrder = "asc",  // new parameter
       CancellationToken ct = default)
        {
            AppLogger.Info($"Fetching ShiftTypes. Id={id}, Name={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            // Fetch with sort order
            var shiftTypes = await _masterRepository.GetShiftTypesAsync(id, null, sortOrder, ct);

            if (id.HasValue)
                shiftTypes = shiftTypes.Where(s => s.ShiftTypeId == id.Value).ToList();

            if (!string.IsNullOrWhiteSpace(name))
            {
                shiftTypes = shiftTypes
                    .Where(s => s.ShiftTypeName != null && s.ShiftTypeName.Contains(name, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            int totalCount = shiftTypes.Count();

            var dtos = shiftTypes.Select(s => new ShiftTypeDto
            {
                ShiftTypeId = s.ShiftTypeId,
                ShiftTypeName = s.ShiftTypeName,
                IsActive = s.IsActive,
                CreatedBy = s.CreatedBy,
                EditedBy = s.EditedBy,
                CreatedAt = s.CreatedAt,
                EditedAt = s.EditedAt,
                ReasonId = s.ReasonId
            }).ToList();

            // Apply pagination if specified
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var pagedItems = dtos
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToList();

                AppLogger.Info($"Retrieved {pagedItems.Count} ShiftTypes out of {totalCount}");

                return new PagedResult<ShiftTypeDto>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

            // No pagination
            AppLogger.Info($"Retrieved all {totalCount} ShiftTypes without pagination");

            return new PagedResult<ShiftTypeDto>
            {
                Items = dtos,
                TotalCount = totalCount,
                PageNo = 0,
                PageSize = 0
            };
        }
        public async Task AddShiftTypeAsync(string shiftTypeName, int userId, CancellationToken ct = default)
        {
            // Normalize name: trim and collapse multiple spaces
            var normalizedName = Regex.Replace(shiftTypeName?.Trim() ?? string.Empty, @"\s+", " ");
            AppLogger.Debug($"[Service] Attempting to add ShiftType: '{normalizedName}'");

            if (string.IsNullOrWhiteSpace(shiftTypeName) || !Regex.IsMatch(shiftTypeName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("ShiftType name can only contain letters and spaces. Numbers or special characters are not allowed.");

            if (string.IsNullOrWhiteSpace(normalizedName))
                throw new ArgumentException("ShiftTypeName cannot be null or empty", nameof(shiftTypeName));

            var existing = await _masterRepository.GetShiftTypesAsync(null, null, "asc", ct);
            if (existing.Any(s => string.Equals(Regex.Replace(s.ShiftTypeName.Trim(), @"\s+", " "), normalizedName, StringComparison.OrdinalIgnoreCase)))
            {
                AppLogger.Warn($"[Service] Duplicate ShiftType detected: '{normalizedName}'");
                throw new InvalidOperationException($"ShiftType '{normalizedName}' already exists.");
            }

            var entity = new ShiftType
            {
                ShiftTypeName = normalizedName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _masterRepository.AddAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(ShiftType),
                entity.ShiftTypeId.ToString(),
                oldValue: null,
                newValue: entity,
                reasonText: "ShiftType Created",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            scope.Complete();

            AppLogger.Info($"[Service] ShiftType '{normalizedName}' created successfully with Id {entity.ShiftTypeId}, AuditId={auditId}");
        }


    public async Task<bool> UpdateShiftTypeAsync(int id, string shiftTypeName, int userId, CancellationToken ct = default)
    {
        // Normalize name: trim and collapse multiple spaces
        var normalizedName = Regex.Replace(shiftTypeName?.Trim() ?? string.Empty, @"\s+", " ");
        AppLogger.Debug($"[Service] Updating ShiftType {id} with name '{normalizedName}'");
            if (string.IsNullOrWhiteSpace(shiftTypeName) || !Regex.IsMatch(shiftTypeName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("ShiftType name can only contain letters and spaces. Numbers or special characters are not allowed.");
            if (string.IsNullOrWhiteSpace(normalizedName))
            throw new ArgumentException("ShiftTypeName cannot be null or empty", nameof(shiftTypeName));

        var entity = await _masterRepository.GetByshiftIdAsync(id, ct);
        if (entity == null)
        {
            AppLogger.Warn($"[Service] ShiftType with Id {id} not found for update.");
            throw new KeyNotFoundException($"ShiftType with Id {id} not found.");
        }

            var existing = await _masterRepository.GetShiftTypesAsync(null, null, "asc", ct);

            if (existing.Any(s =>
            s.ShiftTypeId != id &&
            string.Equals(Regex.Replace(s.ShiftTypeName.Trim(), @"\s+", " "), normalizedName, StringComparison.OrdinalIgnoreCase)))
        {
            AppLogger.Warn($"[Service] Duplicate ShiftType detected: '{normalizedName}'");
            throw new InvalidOperationException($"ShiftType '{normalizedName}' already exists.");
        }

        var oldValueJson = entity;

        entity.ShiftTypeName = normalizedName;
        entity.EditedBy = userId;
        entity.EditedAt = DateTime.UtcNow;

        using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        await _masterRepository.UpdateAsync(entity, ct);

        var auditId = await _auditRepository.AddAsync(
            nameof(ShiftType),
            entity.ShiftTypeId.ToString(),
            oldValueJson,
            entity,
            "ShiftType Updated",
            userId,
            ct
        );

        entity.ReasonId = auditId;
        await _masterRepository.UpdateAsync(entity, ct);

        scope.Complete();

        AppLogger.Info($"[Service] ShiftType {id} updated successfully with AuditId={auditId}");
        return true;
    }



        public async Task<bool> DeleteShiftTypeAsync(int id, int userId, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(userId, nameof(userId));

            AppLogger.Info($"[Service] Request received to soft delete ShiftType. Id={id}, UserId={userId}");

            var entity = await _masterRepository.GetByshiftIdAsync(id, ct);
            if (entity == null)
            {
                AppLogger.Warn($"[Service] ShiftType not found. Id={id}");
                return false;
            }

           
            var linkedShifts = await _masterRepository.GetShiftsByShiftTypeIdAsync(id, ct);
            if (linkedShifts != null && linkedShifts.Any())
            {
                AppLogger.Warn($"[Service] Cannot delete ShiftType {id} because it is mapped with existing Shifts.");
                throw new InvalidOperationException($"Cannot delete this ShiftType because it is assigned to one or more Shifts.");
            }

            var oldValueJson = entity;

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _masterRepository.DeleteAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(ShiftType),
                entity.ShiftTypeId.ToString(),
                oldValueJson,
                entity,
                "ShiftType marked as inactive (soft delete)",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.DeleteAsync(entity, ct);

            AppLogger.Info($"[Service] ShiftType soft deleted successfully. Id={id}, AuditId={auditId}");
            return true;
        }


        public async Task<PagedResult<ApproveCheckListDto>> GetApproveCheckListsAsync(
    short? id,
    int? checkListId,
    string? name,
    Guid companyId,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching ApproveCheckLists. Id={id}, Name={name}, CompanyId={companyId}, PageNo={pageNo}, PageSize={pageSize}");

            var checkLists = await _masterRepository.GetApproveCheckListsAsync(id, checkListId,name, companyId, ct);

            var checkListDtos = checkLists.Select(c => new ApproveCheckListDto
            {
                ApproveCheckListId = c.ApproveCheckListId,
                 CheckListId = c.CheckListId,
                 CheckListName= c.CheckListName,
                IsActive = c.IsActive,
                CreatedBy = c.CreatedBy,
                EditedBy = c.EditedBy,
                CreatedAt = c.CreatedAt,
                EditedAt = c.EditedAt,
                ReasonId = c.ReasonId,
                CompanyId = c.CompanyId
            });

            int totalCount = checkListDtos.Count();

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var pagedItems = checkListDtos
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value);

                AppLogger.Debug($"[Service] Retrieved {pagedItems.Count()} ApproveCheckList(s) out of {totalCount} for CompanyId={companyId}");

                return new PagedResult<ApproveCheckListDto>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

            return new PagedResult<ApproveCheckListDto>
            {
                Items = checkListDtos,
                TotalCount = totalCount,
                PageNo = 0,
                PageSize = 0
            };
        }

        public async Task AddApproveCheckListAsync(int checkListId, int userId, Guid companyId, CancellationToken ct = default)
        {
            Guard.Positive(checkListId, nameof(checkListId));
            Guard.Positive(userId, nameof(userId));

            AppLogger.Info($"[Service] Creating ApproveCheckList='{checkListId}' for CompanyId={companyId}, By={userId}");

            var existing = await _masterRepository.GetApproveCheckListsAsync(null, checkListId, null, companyId, ct);
            if (existing.Any(c => c.CheckListId==checkListId))
            {
                AppLogger.Warn($"[Service] Duplicate ApproveCheckList creation attempt. Checklist Id='{checkListId}', CompanyId={companyId}");
                throw new InvalidOperationException($"ApproveCheckList of CheckListId '{checkListId}' already exists for this company.");
            }

            var entity = new ApproveCheckList
            {
                CheckListId = checkListId,
                CompanyId = companyId,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            entity = await _masterRepository.AddApproveCheckListAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(ApproveCheckList),
                entity.ApproveCheckListId.ToString(),
                null,
                entity,
                "ApproveCheckList Created",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _masterRepository.UpdateApproveCheckListAsync(entity, ct);

            AppLogger.Info($"[Service] ApproveCheckList created successfully. Id={entity.ApproveCheckListId}, CompanyId={companyId}");
        }

        public async Task<bool> UpdateApproveCheckListAsync(short id, int checkListId , int userId, Guid companyId, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(checkListId, nameof(checkListId));

            AppLogger.Info($"[Service] Updating ApproveCheckList Id={id}, NewId='{checkListId}', CompanyId={companyId}, By={userId}");

            var existing = await _masterRepository.GetApproveCheckListsAsync(null, checkListId,null, companyId, ct);
            if (existing.Any(c => c.CheckListId == checkListId))
            {
                AppLogger.Warn($"[Service] Duplicate ApproveCheckList creation attempt. Checklist Id='{checkListId}', CompanyId={companyId}");
                throw new InvalidOperationException($"ApproveCheckList of CheckListId '{checkListId}' already exists for this company.");
            }


            var entity = await _masterRepository.GetApproveCheckListByIdAsync(id, ct);
            if (entity == null || entity.CompanyId != companyId)
            {
                AppLogger.Error($"[Service] ApproveCheckList not found for update. Id={id}, CompanyId={companyId}");
                throw new InvalidOperationException($"ApproveCheckList with Id {id} not found for update in this company.");
            }

            var oldValue = entity;

            entity.CheckListId = checkListId;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;
            entity.IsActive = true;
            await _masterRepository.UpdateApproveCheckListAsync(entity, ct);

            var newValue = entity;

            var auditId = await _auditRepository.AddAsync(
                nameof(ApproveCheckList),
                entity.ApproveCheckListId.ToString(),
                oldValue,
                newValue,
                "ApproveCheckList Updated",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _masterRepository.UpdateApproveCheckListAsync(entity, ct);

            AppLogger.Info($"[Service] ApproveCheckList updated successfully. Id={id}, CompanyId={companyId}");

            return true;
        }

        public async Task<bool> DeleteApproveCheckListAsync(short id, int userId, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));

            AppLogger.Info($"[Service] Deleting (soft) ApproveCheckList Id={id}, By={userId}");

            var entity = await _masterRepository.GetApproveCheckListByIdAsync(id, ct);
            if (entity == null)
            {
                AppLogger.Error($"[Service] ApproveCheckList not found for deletion. Id={id}");
                throw new InvalidOperationException($"ApproveCheckList with Id {id} not found for deletion.");
            }

            var oldValue = entity;

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateApproveCheckListAsync(entity, ct);

            var newValue = entity;

            var auditId = await _auditRepository.AddAsync(
                nameof(ApproveCheckList),
                entity.ApproveCheckListId.ToString(),
                oldValue,
                newValue,
                "ApproveCheckList marked as inactive (soft delete)",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _masterRepository.UpdateApproveCheckListAsync(entity, ct);

            AppLogger.Info($"[Service] ApproveCheckList soft deleted successfully. Id={id}");

            return true;
        }


        public async Task<PagedResult<CheckList>> GetCheckListAsync(
        short? id,
        string? name,
        string? sortOrder = "asc",
        int? pageNo = null,
        int? pageSize = null,
        CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching CheckLists. Id={id}, Name={name}SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            var checkLists = await _masterRepository.GetCheckListAsync(id, name, sortOrder, ct);


            

            var checkListDtos = checkLists.Select(r => new CheckList
            {
                CheckListId = r.CheckListId,
                CheckListName = r.CheckListName,
                
                IsActive = r.IsActive,
                CreatedBy = r.CreatedBy,
                EditedBy = r.EditedBy,
                CreatedAt = r.CreatedAt,
             
            }).ToList();

            int totalCount = checkListDtos.Count;

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                var pagedItems = checkListDtos
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToList();

                AppLogger.Debug($"[Service] Retrieved {pagedItems.Count} role(s) out of {totalCount} ");
                return new PagedResult<CheckList>
                {
                    Items = pagedItems,
                    TotalCount = totalCount,
                    PageNo = pageNo.Value,
                    PageSize = pageSize.Value
                };
            }

            return new PagedResult<CheckList>
            {
                Items = checkListDtos,
                TotalCount = totalCount,
                PageNo = 0,
                PageSize = 0
            };
        }

    }
}
