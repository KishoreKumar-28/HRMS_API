using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Contactaddress
{
    public int Addressid { get; set; }

    public int Userid { get; set; }

    public string? Address { get; set; }

    public int? Countryid { get; set; }

    public int? Stateid { get; set; }

    public int? Cityid { get; set; }

    public string? Cityothers { get; set; }

    public string? Pincode { get; set; }

    public string? Mobileno { get; set; }

    public bool? Issameaspermanent { get; set; }

    public string? Permanentaddress { get; set; }

    public int? Permanentcountryid { get; set; }

    public int? Permanentstateid { get; set; }

    public int? Permanentcityid { get; set; }

    public string? Permanentcityothers { get; set; }

    public string? Permanentpincode { get; set; }

    public DateTime? Createdat { get; set; }

    public DateTime? Editedat { get; set; }

    public int? Createdby { get; set; }

    public int? Editedby { get; set; }

    public long? Reasonid { get; set; }

    public bool? Isactive { get; set; }
}
