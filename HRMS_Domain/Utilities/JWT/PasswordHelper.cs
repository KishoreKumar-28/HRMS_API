using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.JWT
{
    public static class PasswordHelper
    {
        private static bool IsBcrypt(string stored)
            => !string.IsNullOrWhiteSpace(stored)
               && (stored.StartsWith("$2a$") || stored.StartsWith("$2b$") || stored.StartsWith("$2y$"))
               && stored.Length >= 50;

        public static bool Verify(string input, string stored)
        {
            if (IsBcrypt(stored))
            {
                return BCrypt.Net.BCrypt.Verify(input, stored);
            }
            return string.Equals(input, stored);
        }
    }
}
