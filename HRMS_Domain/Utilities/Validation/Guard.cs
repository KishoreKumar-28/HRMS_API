using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using SendGrid.Helpers.Errors.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.Validation
{
    /// <summary>
    /// Centralized validation helpers for services & repositories.
    /// Throw ArgumentException / InvalidOperationException / KeyNotFoundException
    /// and let your global exception handler translate them.
    /// </summary>
    public static class Guard
    {
        private static readonly Regex CodeRegex =
            new("^[A-Z0-9_-]+$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static void NotNull<T>(T? value, string param) where T : class
        {
            if (value is null) throw new ArgumentNullException(param, $"{param} is required.");
        }
        public static void NotEmpty(string? value, string param, int maxLen = 0)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException($"{param} is required.");
            if (maxLen > 0 && value!.Length > maxLen)
                throw new ArgumentException($"{param} max length is {maxLen}.");
        }
        public static void Positive(int value, string param)
        {
            if (value <= 0) throw new ArgumentException($"{param} must be greater than zero.");
        }

        public static void Positive(int? value, string param)
        {
            if(!value.HasValue || value <= 0) throw new ArgumentException($"{param} must be greater than zero.");
            if (value <= 0) throw new ArgumentException($"{param} must be greater than zero.");
        }

        public static void Positive(long value, string param)
        {
            if (value <= 0) throw new ArgumentException($"{param} must be greater than zero.");
        }
        public static void Positive(decimal value, string param)
        {
            if (value <= 0) throw new ArgumentException($"{param} must be greater than zero.");
        }
        public static void Reason(string? reason, int min = 3, int max = 4000)
        {
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < min)
                throw new ArgumentException($"Reason is required (min {min} chars).");
            if (reason.Length > max)
                throw new ArgumentException($"Reason max length is {max}.");
        }

        public static void Code(string? code, int maxLen, string field = "Code")
        {
            NotEmpty(code, field, maxLen);
            if (!CodeRegex.IsMatch(code!))
                throw new ArgumentException($"{field} must be UPPERCASE letters, digits, '_' or '-'.");
        }
        public static void Name(string? name, int maxLen = 100, string field = "Name")
        {
            NotEmpty(name, field, maxLen);
        }

        public static void GeoFence(bool enabled, decimal? lat, decimal? lon, int radiusMeters)
        {
            if (!enabled) return;
            if (lat is null || lon is null) throw new ArgumentException("Latitude/Longitude are required when geo-fencing is enabled.");
            if (lat < -90 || lat > 90) throw new ArgumentException("Latitude must be between -90 and 90.");
            if (lon < -180 || lon > 180) throw new ArgumentException("Longitude must be between -180 and 180.");
            if (radiusMeters <= 0) throw new ArgumentException("RadiusMeters must be greater than zero.");
        }

        public static T EnsureFound<T>(T? entity, string message) where T : class
            => entity ?? throw new KeyNotFoundException(message);

        public static void EnsureUnique(bool exists, string messageIfExists)
        {
            if (exists) throw new InvalidOperationException(messageIfExists);
        }
        public static string? Normalize(string? value) =>
               string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        public static void ValidateIds(Dictionary<string, int?> parameters)
        {
            var invalidParams = parameters
                .Where(p => p.Value.HasValue && p.Value <= 0)
                .Select(p => p.Key)
                .ToList();

            if (invalidParams.Any())
            {
                throw new ArgumentException($"{string.Join(", ", invalidParams)} must be greater than zero.");
            }
        }

        public static int GetContextUserId(CurrentUserAccessor currentUser)
        {
            if (currentUser?.User == null || string.IsNullOrEmpty(currentUser.UserId))
                throw new UnauthorizedAccessException("Invalid or expired user token.");

            return Convert.ToInt32(currentUser.UserId);
        }


        #region User management null validation
        public static string RequireEmployeeCode(User user)
        {
            if (string.IsNullOrWhiteSpace(user?.EmployeeCode))
                throw new NotFoundException($"Employee code not found for user '{user?.UserName ?? "Unknown"}'.");
            return user.EmployeeCode;
        }

        #endregion
    }

}
