using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class ContactAddress
{
    public int AddressId { get; set; }

    public int UserId { get; set; }

    public string? Address { get; set; }

    public int? CountryId { get; set; }

    public int? StateId { get; set; }

    public int? CityId { get; set; }

    public string? CityOthers { get; set; }

    public string? PinCode { get; set; }

    public string? MobileNo { get; set; }

    public bool? IsSameAsPermanent { get; set; }

    public string? PermanentAddress { get; set; }

    public int? PermanentCountryId { get; set; }

    public int? PermanentStateId { get; set; }

    public int? PermanentCityId { get; set; }

    public string? PermanentCityOthers { get; set; }

    public string? PermanentPinCode { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public long? ReasonId { get; set; }

    public bool? IsActive { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual User User { get; set; } = null!;
}
