namespace PrajaBhavan.Api.Configuration;

public sealed class PodupuSangamOptions
{
    public const string SectionName = "PodupuSangam";

    /// <summary>When true, uses in-memory sample members instead of calling Podupu API.</summary>
    public bool UseStub { get; set; } = true;

    public string BaseUrl { get; set; } = "https://localhost:7032";

    public string IntegrationApiKey { get; set; } = string.Empty;
}