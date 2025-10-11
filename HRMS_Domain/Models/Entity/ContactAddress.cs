using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class ContactAddress
{
    public int AddressId { get; set; }

    public int UserId { get; set; }

    public string? Address { get; set; }

    public short? CountryId { get; set; }

    public short? StateId { get; set; }

    public short? CityId { get; set; }

    public string? CityOthers { get; set; }

    public string? PinCode { get; set; }

    public string? MobileNo { get; set; }

    public bool? IsSameAsPermanent { get; set; }

    public string? PermanentAddress { get; set; }

    public short? PermanentCountryId { get; set; }

    public short? PermanentStateId { get; set; }

    public short? PermanentCityId { get; set; }

    public string? PermanentCityOthers { get; set; }

    public string? PermanentPinCode { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public long? ReasonId { get; set; }

    public bool? IsActive { get; set; }

    public int? StatusId { get; set; }

    public virtual City? City { get; set; }

    public virtual Country? Country { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual User? EditedByNavigation { get; set; }

    public virtual City? PermanentCity { get; set; }

    public virtual Country? PermanentCountry { get; set; }

    public virtual State? PermanentState { get; set; }

    public virtual State? State { get; set; }

    public virtual Status? Status { get; set; }

    public virtual User User { get; set; } = null!;
}
