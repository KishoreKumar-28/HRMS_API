namespace HRMS_Worker.Core.Configuration;

/// <summary>
/// Configuration model for HRMS API connection settings
/// </summary>
public sealed class HrmsApiConfiguration
{
    public const string SectionName = "HrmsApi";

    public string BaseUrl { get; set; } = string.Empty;
    public string ServiceAccountToken { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 600;
    public bool ValidateSslCertificate { get; set; } = true;
}
