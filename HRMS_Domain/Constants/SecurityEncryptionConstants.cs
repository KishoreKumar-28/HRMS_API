using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Constants
{
    public class SecurityEncryptionConstants
    {
        // This values remains constant for Salary Encryption/Decryption across the application
        // Never change these values once set and used in production
        public const string SalarySaltKey = "3n8f6WZ9bKcQe4rNq5mFvL2d8S1A0XJH0uR7PZtEwYQ=";
        public const string SalarySaltIV = "A1B2C3D4E5F6G7H8I9J0KQ==";
    }
}
