using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserManagement
{



    public sealed class UserMapperDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? EmployeeCode { get; set; }

        public short? RoleId { get; set; }
        public string? RoleName { get; set; }

        public short? BranchId { get; set; }
        public string? BranchName { get; set; }

        public short? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        public short? DesignationId { get; set; }
        public string? DesignationName { get; set; }

        public short? TeamId { get; set; }
        public string? TeamName { get; set; }

        public bool? IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public DateOnly? JoiningDate { get; set; }

        public string? CompanyName { get; set; }
        public string? ProfileImage { get; set; }

        public string? Gender { get; set; }
        public string? PersonalEmail { get; set; }
        public bool? FirstLogin { get; set; }
        public int? ReportingTo { get; set; }
        public long? GradeId { get; set; }
        public string? GradeCode { get; set; } = null!;
        public string? GradeName { get; set; } = null!;
    }

    public class UserDto
    {
        public int UserId { get; set; }

        public string UserName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;

        public string? EmployeeCode { get; set; }

        public Guid CompanyId { get; set; }
        public string? CompanyName { get; set; } = null!;


        public short? RoleId { get; set; }
        public string? RoleName { get; set; } = null!;

        public short? BranchId { get; set; }
        public string? BranchName { get; set; } = null!;

        public short? DepartmentId { get; set; }
        public string? DepartmentName { get; set; } = null!;

        public short? TeamId { get; set; }
        public string? TeamName { get; set; } = null!;

        public short? DesignationId { get; set; }
        public string? Designation { get; set; } = null!;

        public int? ReportingTo { get; set; }
        public string? ReportingToName { get; set; } = null!;

        public short? ShiftId { get; set; }
        public string? ShiftName { get; set; } = null!;
        public Decimal? StartTime { get; set; } = 0;
        public Decimal? EndTime { get; set; } = 0;
        public bool? IsActive { get; set; }

        public int? CreatedBy { get; set; }
        public string? CreatedByName { get; set; } = null!;

        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; } = null!;

        public DateTime? CreatedAt { get; set; }

        public DateTime? EditedAt { get; set; }

        public long? ReasonId { get; set; }
        public string? ReasonName { get; set; } = null!;

        public bool? IsProbation { get; set; }

        public bool? IsConfirmed { get; set; }

        public DateOnly? ConfirmedDate { get; set; }

        public DateOnly? RelievedDate { get; set; }

        public int? ProbationMonths { get; set; }

        public DateOnly? JoiningDate { get; set; }
        public int? EmpTypeId { get; set; }
        public string? EmpTypeName { get; set; } = null!;
        public string? Gender { get; set; }
        public string? PersonalEmail { get; set; }
        public bool? FirstLogin { get; set; }
        public long? GradeId { get; set; }
        public string? GradeCode { get; set; } = null!;
        public string? GradeName { get; set; } = null!;

    }

    public class UserInDto
    {
        public int UserId { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }
        public string PersonalEmail { get; set; }


        public Guid CompanyId { get; set; }
        public short RoleId { get; set; }

        public short BranchId { get; set; }

        public short DepartmentId { get; set; }

        public short TeamId { get; set; }

        public short DesignationId { get; set; }

        public int ReportingTo { get; set; }

        public short ShiftId { get; set; }

        public bool IsActive { get; set; } = true;


        public string? ReasonToEdit { get; set; }
        public bool? IsProbation { get; set; } = false;

        public bool? IsConfirmed { get; set; } = false;

        public DateOnly? ConfirmedDate { get; set; } = null;

        public DateOnly? RelievedDate { get; set; } = null;

        public int? ProbationMonths { get; set; }

        public DateOnly? JoiningDate { get; set; } = null;
        public int? EmpTypeId { get; set; }
        public string? Gender { get; set; }

        public long? GradeId { get; set; }
        public string? GradeCode { get; set; } = null!;
        public string? GradeName { get; set; } = null!;
        public int? TempUserId = null;
    }

    public class UserUpdateInDto
    {
        public int UserId { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }


        public Guid CompanyId { get; set; }
        public short RoleId { get; set; }

        public short BranchId { get; set; }

        public short DepartmentId { get; set; }

        public short TeamId { get; set; }

        public short DesignationId { get; set; }

        public int ReportingTo { get; set; }

        public short ShiftId { get; set; }

        public bool IsActive { get; set; } = true;

        public string? ReasonToEdit { get; set; }
        public bool? IsProbation { get; set; } = false;

        public bool? IsConfirmed { get; set; } = false;

        public DateOnly? ConfirmedDate { get; set; } = null;

        public DateOnly? RelievedDate { get; set; } = null;

        public int? ProbationMonths { get; set; }

        public DateOnly? JoiningDate { get; set; } = null;
        public int? EmpTypeId { get; set; }
        public string? Gender { get; set; }
        public string? PersonalEmail { get; set; }
        public long? GradeId { get; set; }
        public string? GradeCode { get; set; } = null!;
        public string? GradeName { get; set; } = null!;
    }
    public partial class PersonalDatumInDto
    {
        public int PersonalId { get; set; }

        public int UserId { get; set; }

        public string? Name { get; set; }

        public string? ShortName { get; set; }

        public DateTime? Dob { get; set; }

        public string? OfficialEmail { get; set; }

        public string? PersonalEmail { get; set; }

        public string? CountryOfBirth { get; set; }

        public string? DomicileState { get; set; }

        public string? PlaceOfBirth { get; set; }

        public string? HighQualification { get; set; }

        public bool? IsSpeciallyAbled { get; set; }

        public string? Religion { get; set; }

        public string? ReasonToEdit { get; set; }
        public bool? IsActive { get; set; }
        public string? ContactNumber { get; set; }

        public string? AlternateContactNumber { get; set; }

        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactNumber { get; set; }
    }
    public class PersonalDataDto
    {
        public int PersonalId { get; set; }
        public int UserId { get; set; }
        public string? Name { get; set; }
        public string? ShortName { get; set; }
        public DateTime? DOB { get; set; }
        public string? OfficialEmail { get; set; }
        public string? PersonalEmail { get; set; }
        public string? CountryOfBirth { get; set; }
        public string? DomicileState { get; set; }
        public string? PlaceOfBirth { get; set; }
        public string? HighQualification { get; set; }
        public bool? IsSpeciallyAbled { get; set; }
        public string? Religion { get; set; }

        public int? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }

        public long? ReasonId { get; set; }
        public string? ReasonName { get; set; }
        public bool? IsActive { get; set; }

        public string? Gender { get; set; } = "";
        public string? MaritalStatus { get; set; } = "";
        public DateTime? WeddingDate { get; set; }
        public string? ContactNumber { get; set; }
        public string? AlternateContactNumber { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactNumber { get; set; }
    }

    public class MaritalDataDto
    {
        public int MaritalInfoId { get; set; }
        public int UserId { get; set; }
        public int MaritalStatusId { get; set; }
        public string MaritalStatus { get; set; }
        public DateTime? WeddingDate { get; set; }
        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public int? EditedBy { get; set; }
        public string EditedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
        public string ReasonName { get; set; }
        public bool? IsActive { get; set; }
    }
    public class MaritalDatumInDto
    {
        public int MaritalInfoId { get; set; }
        public int MaritalStatusId { get; set; }
        public DateTime? WeddingDate { get; set; }
        public int UserId { get; set; }
        public string? ReasonToEdit { get; set; }
    }

    public partial class DrivingDataDto
    {
        public int Dlid { get; set; }

        public int UserId { get; set; }

        public bool? HasLicense { get; set; }

        public bool? TwoWheeler { get; set; }

        public bool? FourWheeler { get; set; }

        public bool? National { get; set; }

        public bool? International { get; set; }

        public string? LicenseNo { get; set; }

        public bool? IsActive { get; set; }

        public string? PlaceOfIssue { get; set; }

        public string? ValidMonth { get; set; }

        public string? ValidYear { get; set; }

        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public int? EditedBy { get; set; }
        public string EditedByName { get; set; }
        public DateTime? CreatedAt { get; set; }

        public DateTime? EditedAt { get; set; }

        public long? ReasonId { get; set; }
        public string? ReasonName { get; set; }

    }

    public partial class DrivingDatumInDto
    {
        public int Dlid { get; set; }

        public int? UserId { get; set; }

        [Required]
        public bool? HasLicense { get; set; }

        public bool? TwoWheeler { get; set; }

        public bool? FourWheeler { get; set; }

        public bool? National { get; set; }

        public bool? International { get; set; }

        public string? LicenseNo { get; set; }

        public bool? IsActive { get; set; }

        public string? PlaceOfIssue { get; set; }

        public string? ValidMonth { get; set; }

        public string? ValidYear { get; set; }

        public string? ReasonToEdit { get; set; }

    }
    public class MaritalDatumDto
    {
        public int MaritalInfoId { get; set; }
        public int UserId { get; set; }
        public int? MaritalStatusId { get; set; }
        public string? MaritalStatusName { get; set; }
        public DateTime? WeddingDate { get; set; }
        public bool IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? EditedBy { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
    }
    public partial class MedicalDataDto
    {
        public int MedicalId { get; set; }

        public int UserId { get; set; }

        public string? BloodGroup { get; set; }

        public string? EyePowerRight { get; set; }

        public string? EyePowerLeft { get; set; }

        public string? Height { get; set; }

        public string? Weight { get; set; }

        public string? Hospitalization { get; set; }

        public bool? IsActive { get; set; }

        public string? History { get; set; }

        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public int? EditedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? EditedAt { get; set; }
        public string EditedByName { get; set; } = string.Empty;
        public long? ReasonId { get; set; }
        public string ReasonName { get; set; } = string.Empty;
    }
    public class MedicalDatumDto
    {
        public int MedicalId { get; set; }
        public int UserId { get; set; }
        public string? BloodGroup { get; set; }
        public string? EyePowerRight { get; set; }
        public string? EyePowerLeft { get; set; }
        public string? Height { get; set; }
        public string? Weight { get; set; }
        public string? Hospitalization { get; set; }
        public bool IsActive { get; set; }
        public string? History { get; set; }
        public int? CreatedBy { get; set; }
        public int? EditedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
    }
    public class CustomFractionRangeAttribute : ValidationAttribute
    {
        private readonly int _minValue;
        private readonly int _maxValue;

        public CustomFractionRangeAttribute(int minValue, int maxValue)
        {
            _minValue = minValue;
            _maxValue = maxValue;
        }

        public override bool IsValid(object? value)
        {
            if (value == null) return true;  // Null is allowed, you can modify if you want to disallow null

            string? fraction = value.ToString();

            if (string.IsNullOrWhiteSpace(fraction)) return false;

            // Split the fraction into numerator and denominator
            var parts = fraction.Split('/');
            if (parts.Length != 2) return false;  // Ensure it's in the form numerator/denominator

            if (int.TryParse(parts[0], out int numerator) && int.TryParse(parts[1], out int denominator))
            {
                // Check if both the numerator and denominator are within the valid range
                if (numerator >= _minValue && numerator <= _maxValue && denominator >= _minValue && denominator <= _maxValue)
                {
                    return true;  // Valid fraction
                }
            }

            return false;  // Invalid fraction
        }
    }
    public partial class MedicalDatumInDto
    {
        public int MedicalId { get; set; }


        public string? BloodGroup { get; set; }

        [MaxLength(6, ErrorMessage = "EyePowerRight cannot exceed 6 characters.")]
        public string? EyePowerRight { get; set; }

        [MaxLength(6, ErrorMessage = "EyePowerLeft cannot exceed 6 characters.")]
        public string? EyePowerLeft { get; set; }

        [MaxLength(6, ErrorMessage = "Height cannot exceed 6 characters.")]
        public string? Height { get; set; }

        [MaxLength(6, ErrorMessage = "Weight cannot exceed 6 characters.")]
        public string? Weight { get; set; }

        public string? Hospitalization { get; set; }

        public string? History { get; set; }

        [Required]
        public int UserId { get; set; }
        public string? ReasonToEdit { get; set; }
    }


    public partial class PassportDataDto
    {
        public int PassportId { get; set; }

        public int UserId { get; set; }

        public bool? HasPassport { get; set; }

        public string? PassportNumber { get; set; }

        public string? Name { get; set; }

        public string? PlaceOfIssue { get; set; }

        public DateTime? IssuedOn { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? ValidityExpired { get; set; }

        public bool? Ecnrstatus { get; set; }

        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public int? EditedBy { get; set; }
        public string EditedByName { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }

        public DateTime? EditedAt { get; set; }

        public long? ReasonId { get; set; }
        public string ReasonName { get; set; } = string.Empty;
    }
    public class PassportDatumInDto
    {
        public int PassportId { get; set; }

        public int UserId { get; set; }

        [Required]
        public bool? HasPassport { get; set; }

        public string? PassportNumber { get; set; }

        public string? Name { get; set; }

        public string? PlaceOfIssue { get; set; }

        public DateTime? IssuedOn { get; set; }

        //public bool? IsActive { get; set; }

        public DateTime? ValidityExpired { get; set; }

        public bool? Ecnrstatus { get; set; }

        public string? ReasonToEdit { get; set; }
    }

    public partial class LanguageDataDto
    {
        public int LanguageDataId { get; set; }

        public int UserId { get; set; }

        public short LanguageId { get; set; }
        public string LanguageName { get; set; } = string.Empty;
        public bool? Read { get; set; }

        public bool? Write { get; set; }

        public bool? Speak { get; set; }

        public int? CreatedBy { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public int? EditedBy { get; set; }
        public string EditedByName { get; set; } = string.Empty;
        public bool? IsActive { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? EditedAt { get; set; }

        public long? ReasonId { get; set; }
        public string ReasonName { get; set; } = string.Empty;
        public int StatusId { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
    }
    public partial class LanguageDatumInDto
    {
        public int LanguageDataId { get; set; }

        public int UserId { get; set; }

        public short LanguageId { get; set; }

        public bool? Read { get; set; }

        public bool? Write { get; set; }

        public bool? Speak { get; set; }

        public string? ReasonToEdit { get; set; }

    }

    public partial class MembershipDto
    {
        public int MembershipId { get; set; }

        public bool? IsMember { get; set; }

        public string? Name { get; set; }

        public string? MembershipNo { get; set; }

        public string? Category { get; set; }

        public string? SubCategory { get; set; }

        public bool? Status { get; set; }


        public DateTime? MembershipFrom { get; set; }

        public int? MembershipTenureYears { get; set; }

        public int? MembershipTenureMonths { get; set; }

        public string? Notes { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? EditedAt { get; set; }

        public int? CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public long? ReasonId { get; set; }

        public int? UserId { get; set; }

        public bool? IsActive { get; set; }
        public string ReasonName { get; set; } = string.Empty;
        public string EditedByName { get; set; } = string.Empty;
        public string CreatedByName { get; set; } = string.Empty;
        public int StatusId { get; set; } = 0;
        public string StatusName { get; set; } = string.Empty;
    }

    public class MembershipOldDto
    {
        public int MembershipId { get; set; }
        public bool? IsMember { get; set; }
        public string? Name { get; set; }
        public string? MembershipNo { get; set; }
        public string? Category { get; set; }
        public string? SubCategory { get; set; }
        public bool? Status { get; set; }
        public DateTime? MembershipFrom { get; set; }
        public int? MembershipTenureYears { get; set; }
        public int? MembershipTenureMonths { get; set; }
        public string? Notes { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public int? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }
        public long? ReasonId { get; set; }
        public int? UserId { get; set; }
        public bool? IsActive { get; set; }
        public int? StatusId { get; set; }
        public string? StatusName { get; set; }
    }


    public partial class MembershipInDto
    {
        public int MembershipId { get; set; }

        [Required]
        public bool? IsMember { get; set; }

        public string? Name { get; set; }

        public string? MembershipNo { get; set; }

        public string? Category { get; set; }

        public string? SubCategory { get; set; }

        public bool? Status { get; set; }


        public DateTime? MembershipFrom { get; set; }

        public int? MembershipTenureYears { get; set; }

        public int? MembershipTenureMonths { get; set; }

        public string? Notes { get; set; }

        public int? UserId { get; set; }

        public bool? IsActive { get; set; }

        public string? ReasonToEdit { get; set; }

    }


    public partial class ContactAddressInDto
    {
        public int AddressId { get; set; }

        public int? UserId { get; set; }

        public string? Address { get; set; }

        public short? CountryId { get; set; }

        public short? StateId { get; set; }

        public short? CityId { get; set; }

        public string? CityOthers { get; set; }
        [MaxLength(10)]
        public string? PinCode { get; set; }
        [MaxLength(15)]
        public string? MobileNo { get; set; }

        public bool? IsSameAsPermanent { get; set; }

        public string? PermanentAddress { get; set; }

        public short? PermanentCountryId { get; set; }

        public short? PermanentStateId { get; set; }

        public short? PermanentCityId { get; set; }

        public string? PermanentCityOthers { get; set; }
        [MaxLength(10)]
        public string? PermanentPinCode { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? EditedAt { get; set; }

        public int? CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public long? ReasonId { get; set; }

        public bool? IsActive { get; set; }
        public string ReasonToEdit { get; set; } = string.Empty;

    }
    public partial class ContactAddressDto
    {
        public int AddressId { get; set; }

        public int UserId { get; set; }

        public string? Address { get; set; }

        public int? CountryId { get; set; }
        public string? CountryName { get; set; }
        public int? StateId { get; set; }
        public string? StateName { get; set; }
        public int? CityId { get; set; }
        public string? CityName { get; set; }
        public string? CityOthers { get; set; }

        public string? PinCode { get; set; }

        public string? MobileNo { get; set; }

        public bool? IsSameAsPermanent { get; set; }

        public string? PermanentAddress { get; set; }

        public int? PermanentCountryId { get; set; }
        public string? PermanentCountryName { get; set; }
        public int? PermanentStateId { get; set; }
        public string? PermanentStateName { get; set; }
        public int? PermanentCityId { get; set; }
        public string? PermanentCityName { get; set; }
        public string? PermanentCityOthers { get; set; }

        public string? PermanentPinCode { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? EditedAt { get; set; }

        public int? CreatedBy { get; set; }


        public int? EditedBy { get; set; }

        public long? ReasonId { get; set; }

        public bool? IsActive { get; set; }
        public string ReasonName { get; set; } = string.Empty;
        public string EditedByName { get; set; } = string.Empty;
        public string CreatedByName { get; set; } = string.Empty;
    }

    public class PreviousEmploymentDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public int StatusId { get; set; }
        public string? StatusName { get; set; }
        public string CompanyName { get; set; } = null!;
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public short? RoleId { get; set; }
        public string? RoleName { get; set; }
        public short? DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public double? Salary { get; set; }
        public string? FunctionalArea { get; set; }
        public string? Location { get; set; }
        public string? Others { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; } = null!;
        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
    }

    public class PreviousEmploymentInDto
    {

        public int? UserId { get; set; }
        public string CompanyName { get; set; } = null!;
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public short? RoleId { get; set; }
        public short? DesignationId { get; set; }
        public double? Salary { get; set; }
        public string? FunctionalArea { get; set; }
        public string? Location { get; set; }
        public string? Others { get; set; }

    }
    public class PreviousEmploymentUpdateDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string CompanyName { get; set; } = null!;
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public short? RoleId { get; set; }
        public short? DesignationId { get; set; }
        public double? Salary { get; set; }
        public string? FunctionalArea { get; set; }
        public string? Location { get; set; }
        public string? Others { get; set; }
        public string ReasonToEdit { get; set; } = string.Empty;

    }

    public class EmployeeOtherCourseDto
    {
        public int CourseId { get; set; }
        public int? UserId { get; set; }
        public string? Qualification { get; set; }
        public string? Institute { get; set; }
        public int? YearOfPassing { get; set; }
        public string? CourseAppraisal { get; set; }
        public int? StatusId { get; set; }
        public string? StatusName { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsOtherCourse { get; set; }

        public int CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
    }

    public class EmployeeOtherCourseInDto
    {
        public int? UserId { get; set; }
        public string? Qualification { get; set; }
        public string? Institute { get; set; }
        public int? YearOfPassing { get; set; }
        public string? CourseAppraisal { get; set; }

        public bool IsEmployeeOtherCourse { get; set; }
    }

    public class EmployeeOtherCourseUpdateDto
    {
        public int CourseId { get; set; }
        public int? UserId { get; set; }
        public string? Qualification { get; set; }
        public string? Institute { get; set; }
        public int? YearOfPassing { get; set; }
        public string? CourseAppraisal { get; set; }
        public bool? Status { get; set; }
        public bool IsEmployeeOtherCourse { get; set; }
        public string ReasonToEdit { get; set; } = string.Empty;


    }
    public class EmployeeFamilyDto
    {
        public int FamilyId { get; set; }
        public int UserId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string Relationship { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string? Occupation { get; set; }
        public decimal? IncomePerAnnum { get; set; }
        public bool? NomineeForPf { get; set; }
        public decimal? PfsharePercentage { get; set; }
        public bool? NomineeForGratuity { get; set; }
        public decimal? GratuitySharePercentage { get; set; }
        public bool? IsActive { get; set; }
        public long? ReasonId { get; set; }
        public int StatusId { get; set; }
        public string? StatusName { get; set; }
        public int CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
    }

    // For creating a new EmployeeFamily record
    public class EmployeeFamilyInDto
    {
        public int UserId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string Relationship { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string? Occupation { get; set; }
        public decimal? IncomePerAnnum { get; set; }
        public bool? NomineeForPf { get; set; }
        public decimal? PfsharePercentage { get; set; }
        public bool? NomineeForGratuity { get; set; }
        public decimal? GratuitySharePercentage { get; set; }
    }

    // For updating an existing EmployeeFamily record
    public class EmployeeFamilyUpdateDto
    {
        public int FamilyId { get; set; }
        public int UserId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string Relationship { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public string? Occupation { get; set; }
        public decimal? IncomePerAnnum { get; set; }
        public string ReasonToEdit { get; set; } = string.Empty;
        public bool? NomineeForPf { get; set; }
        public decimal? PfsharePercentage { get; set; }
        public bool? NomineeForGratuity { get; set; }
        public decimal? GratuitySharePercentage { get; set; }

    }
    public class EmployeeQualificationDto
    {
        public int QualificationId { get; set; }
        public int UserId { get; set; }
        public int StatusId { get; set; }
        public string? StatusName { get; set; }
        public string Qualification { get; set; } = null!;
        public string? Specialization { get; set; }
        public string? University { get; set; }
        public string? Institute { get; set; }
        public string? MediumOfInstruction { get; set; }
        public int? YearOfPassing { get; set; }
        public string? CourseType { get; set; }
        public string? CourseAppraisal { get; set; }
        public bool? IsActive { get; set; }
        public int CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
    }

    public class EmployeeQualificationInDto
    {
        public int? UserId { get; set; }
        public string Qualification { get; set; } = null!;
        public string? Specialization { get; set; }
        public string? University { get; set; }
        public string? Institute { get; set; }
        public string? MediumOfInstruction { get; set; }
        public int? YearOfPassing { get; set; }
        public string? CourseType { get; set; }
        public string? CourseAppraisal { get; set; }
    }

    public class EmployeeQualificationUpdateDto : EmployeeQualificationInDto
    {
        public int QualificationId { get; set; }
        public string ReasonToEdit { get; set; } = string.Empty;

    }

    #region User Profile Dtos
    public class UserPersonalDataInfoDto
    {
        // Core user data
        public int UserId { get; set; }
        public string? UserName { get; set; } = string.Empty;
        public string? EmployeeCode { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? Role { get; set; } = string.Empty;
        public string? Designation { get; set; } = string.Empty;
        public string? Department { get; set; } = string.Empty;
        public string? CompanyName { get; set; } = string.Empty;
        public string? Branch { get; set; } = string.Empty;
        public string? Team { get; set; } = string.Empty;
        public string? ProfileImage { get; set; } = string.Empty;
        public string? GradeCode { get; set; } = null!;
        public string? GradeName { get; set; } = null!;
        public List<PersonalDataDto> PersonalData { get; set; } = new();
        public List<DrivingDataDto> DrivingData { get; set; } = new();
        public List<MedicalDataDto> MedicalData { get; set; } = new();
        public List<PassportDataDto> PassportData { get; set; } = new();

    }


    #endregion

    public class EmployeeEducationDetailsDto
    {
        public IEnumerable<EmployeeQualificationDto> Qualifications { get; set; }
        public IEnumerable<EmployeeOtherCourseDto> OtherCourses { get; set; }
        public IEnumerable<CertificationCourseGetDto> CertificationCourses { get; set; }
    }

    #region Dashboard Dto
    public class DashboardReportingToDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string ProfileImage { get; set; }
        public short? DesignationId { get; set; }
        public string? Designation { get; set; } = null!;

    }

    #endregion

}
