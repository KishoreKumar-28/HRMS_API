using DocumentFormat.OpenXml.Math;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.UserOnboarding
{
    public class SalaryCalculation
    {
        public SalaryCalculation() { }
        public SalaryBreakupResult CalculateSalaryBreakup(
    decimal annualCTC,
    decimal pfMonthly,
    decimal performancePay,
    decimal retentionPay,
    decimal medicalInsurance,decimal pfEmployeeMonthly=0)
        {
            var pfAnnual = pfMonthly * 12;
            var pfEmployeeAnnual = pfEmployeeMonthly * 12;

            // Reduce deductible items
            var salaryPool = annualCTC - (pfAnnual + performancePay + retentionPay + medicalInsurance+ pfEmployeeAnnual);

            // Breakup distribution logic (example ratios based on standard HR method)
            var basic = salaryPool * 0.40m;            // 40%
            var hra = basic * 0.60m;                   // 60% of basic
            var conveyance = 19200m;                   // Fixed yearly
            var medicalAllowance = 15000m;             // Fixed yearly
            decimal gratuity = Math.Round(basic * 0.05m, 2);
            var reduction = (basic + hra + conveyance + medicalAllowance+ gratuity);
            decimal specialAllowance = 0;
            if (reduction > salaryPool)
                specialAllowance = 0;
            else
                specialAllowance = salaryPool - (basic + hra + conveyance + medicalAllowance + gratuity);

            return new SalaryBreakupResult
            {
                AnnualCTC = annualCTC,
                CTCForSalary = salaryPool,
                PFEmployerAnnual = pfAnnual,
                PerformanceLinkedPay = performancePay,
                RetentionPay = retentionPay,
                MedicalInsuranceAmount = medicalInsurance,

                Basic = Math.Round(basic),
                HRA = Math.Round(hra),
                Conveyance = conveyance,
                MedicalAllowance = medicalAllowance,
                SpecialAllowance = Math.Round(specialAllowance),
                Gratuity = gratuity,
                PFEmployeeAnnual= pfEmployeeAnnual
            };
        }

        public ESISalaryBreakupResult CalculateESISalaryMonthlyBreakup(
       decimal annualCTC,
       decimal pfMonthly,
       decimal performancePay,
       decimal retentionPay,
       decimal medicalInsurance, decimal pfEmployeeMonthly = 0)
        {
            // Annual deduction components
            decimal annualPF = pfMonthly * 12;
            decimal annualInsurance = medicalInsurance;
            var pfEmployeeAnnual = pfEmployeeMonthly * 12;
            // Calculative CTC
            decimal calculativeCTC = annualCTC - (annualPF + performancePay + retentionPay + annualInsurance + pfEmployeeAnnual);

            // Fixed components
            decimal conveyanceMonthly = 1600m;
            decimal medicalMonthly = 1250m;

            var conveyance = 19200m;                   // Fixed yearly
            var medicalAllowance = 15000m;             // Fixed yearly

            // Basic 40% of calculative CTC
            decimal basicAnnual = calculativeCTC * 0.40m;
            decimal monthlyBasic = Math.Round(basicAnnual / 12, 2);

            // HRA 60% of basic
            decimal hraAnnual = basicAnnual * 0.60m;
            decimal monthlyHRA = Math.Round(hraAnnual / 12, 2);

            // Gratuity = 4.81% of basic annual
            decimal gratuity = Math.Round(basicAnnual * 0.05m, 2);

            // Monthly Gross Calculation (placeholder before ESI & Special Allowance)
            decimal grossWithoutSpecial = monthlyBasic + monthlyHRA + conveyanceMonthly + medicalMonthly;

            // ESI Employer = 3.25% of monthly gross
            decimal employerESI = Math.Round(grossWithoutSpecial * 0.0325m, 2);
           // decimal specialAllowanceAnnual = calculativeCTC - (basicAnnual + hraAnnual+(conveyanceMonthly * 12) +(medicalMonthly * 12));

            var reduction = (basicAnnual + hraAnnual + conveyance + medicalAllowance + gratuity);
            decimal specialAllowanceAnnual = 0;
            if (reduction > calculativeCTC)
                specialAllowanceAnnual = 0;
            else
                specialAllowanceAnnual = calculativeCTC - reduction;


            // Remaining goes to Special Allowance to ensure total annual matches calculative CTC
            decimal monthlySpecialAllowance =
                Math.Round((specialAllowanceAnnual / 12), 2);

            decimal monthlyGross = grossWithoutSpecial + monthlySpecialAllowance + employerESI;
            decimal annualGross = Math.Round(monthlyGross * 12, 2);

            return new ESISalaryBreakupResult
            {
                AnnualCTC = annualCTC,
                CTCForSalary = calculativeCTC,
                PFEmployerAnnual = annualPF,
                PerformanceLinkedPay = performancePay,
                RetentionPay = retentionPay,
                MedicalInsuranceAmount = medicalInsurance,

                Basic = basicAnnual,
                HRA = hraAnnual,
                Conveyance = conveyance,
                MedicalAllowance = medicalAllowance,
                SpecialAllowance = specialAllowanceAnnual,
                EmployerPF = pfMonthly,
                EmployerESI = employerESI,
                Gratuity = gratuity,
                PFEmployeeAnnual= pfEmployeeAnnual
            };
        }

        public SalaryBreakupEncryptedResult CalculateSalaryBreakupEncrypted(
    decimal annualCTC,
    decimal pfMonthly,
    decimal performancePay,
    decimal retentionPay,
    decimal medicalInsurance)
        {
            var pfAnnual = pfMonthly * 12;
            var salaryPool = annualCTC - (pfAnnual + performancePay + retentionPay + medicalInsurance);

            var basic = salaryPool * 0.40m;
            var hra = basic * 0.60m;
            var conveyance = 19200m;
            var medicalAllowance = 15000m;
            var gratuity = Math.Round(basic * 0.05m, 2);

            var reduction = basic + hra + conveyance + medicalAllowance + gratuity + 1800;
            var specialAllowance = reduction > salaryPool
                ? 0
                : salaryPool - reduction;

            return new SalaryBreakupEncryptedResult
            {
                AnnualCTC = SalaryCryptoHelper.Encrypt(annualCTC),
                CTCForSalary = SalaryCryptoHelper.Encrypt(salaryPool),
                PFEmployerAnnual = SalaryCryptoHelper.Encrypt(pfAnnual),
                PerformanceLinkedPay = SalaryCryptoHelper.Encrypt(performancePay),
                RetentionPay = SalaryCryptoHelper.Encrypt(retentionPay),
                MedicalInsuranceAmount = SalaryCryptoHelper.Encrypt(medicalInsurance),

                Basic = SalaryCryptoHelper.Encrypt(Math.Round(basic)),
                HRA = SalaryCryptoHelper.Encrypt(Math.Round(hra)),
                Conveyance = SalaryCryptoHelper.Encrypt(conveyance),
                MedicalAllowance = SalaryCryptoHelper.Encrypt(medicalAllowance),
                SpecialAllowance = SalaryCryptoHelper.Encrypt(Math.Round(specialAllowance)),
                Gratuity = SalaryCryptoHelper.Encrypt(gratuity)
            };
        }

        public ESISalaryBreakupEncryptedResult CalculateESISalaryMonthlyBreakupEncrypted(
    decimal annualCTC,
    decimal pfMonthly,
    decimal performancePay,
    decimal retentionPay,
    decimal medicalInsurance)
        {
            decimal annualPF = pfMonthly * 12;
            decimal calculativeCTC =
                annualCTC - (annualPF + performancePay + retentionPay + medicalInsurance);

            decimal conveyanceMonthly = 1600m;
            decimal medicalMonthly = 1250m;

            decimal conveyance = 19200m;
            decimal medicalAllowance = 15000m;

            decimal basicAnnual = calculativeCTC * 0.40m;
            decimal hraAnnual = basicAnnual * 0.60m;

            decimal gratuity = Math.Round(basicAnnual * 0.05m, 2);

            decimal grossWithoutSpecial =
                (basicAnnual / 12) +
                (hraAnnual / 12) +
                conveyanceMonthly +
                medicalMonthly;

            decimal employerESI =
                Math.Round(grossWithoutSpecial * 0.0325m, 2);

            var reduction =
                basicAnnual + hraAnnual + conveyance + medicalAllowance + gratuity + 1800;

            decimal specialAllowanceAnnual =
                reduction > calculativeCTC ? 0 : calculativeCTC - reduction;

            return new ESISalaryBreakupEncryptedResult
            {
                AnnualCTC = SalaryCryptoHelper.Encrypt(annualCTC),
                CTCForSalary = SalaryCryptoHelper.Encrypt(calculativeCTC),
                PFEmployerAnnual = SalaryCryptoHelper.Encrypt(annualPF),
                PerformanceLinkedPay = SalaryCryptoHelper.Encrypt(performancePay),
                RetentionPay = SalaryCryptoHelper.Encrypt(retentionPay),
                MedicalInsuranceAmount = SalaryCryptoHelper.Encrypt(medicalInsurance),

                Basic = SalaryCryptoHelper.Encrypt(basicAnnual),
                HRA = SalaryCryptoHelper.Encrypt(hraAnnual),
                Conveyance = SalaryCryptoHelper.Encrypt(conveyance),
                MedicalAllowance = SalaryCryptoHelper.Encrypt(medicalAllowance),
                SpecialAllowance = SalaryCryptoHelper.Encrypt(specialAllowanceAnnual),

                EmployerPF = SalaryCryptoHelper.Encrypt(pfMonthly),
                EmployerESI = SalaryCryptoHelper.Encrypt(employerESI),
                Gratuity = SalaryCryptoHelper.Encrypt(gratuity)
            };
        }


    }

    public static class SalaryCryptoHelper
    {
        // Store securely (Key Vault / AppSettings / Environment Variable)
        private static readonly byte[] Key =
            Convert.FromBase64String(SecurityEncryptionConstants.SalarySaltKey);

        private static readonly byte[] IV =
            Convert.FromBase64String(SecurityEncryptionConstants.SalarySaltIV);

        public static string Encrypt(decimal value)
        {
            using var aes = Aes.Create();
            aes.Key = Key;
            aes.IV = IV;

            var plainText = value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
            var bytes = Encoding.UTF8.GetBytes(plainText);

            using var encryptor = aes.CreateEncryptor();
            var encrypted = encryptor.TransformFinalBlock(bytes, 0, bytes.Length);

            return Convert.ToBase64String(encrypted);
        }

        public static decimal Decrypt(string encryptedValue)
        {
            using var aes = Aes.Create();
            aes.Key = Key;
            aes.IV = IV;

            var encryptedBytes = Convert.FromBase64String(encryptedValue);

            using var decryptor = aes.CreateDecryptor();
            var decrypted = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);

            var plainText = Encoding.UTF8.GetString(decrypted);
            return decimal.Parse(plainText, System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
   

