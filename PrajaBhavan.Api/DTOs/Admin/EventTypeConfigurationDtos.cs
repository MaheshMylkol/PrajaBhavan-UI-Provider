namespace PrajaBhavan.Api.DTOs.Admin;

public sealed class EventTypeConfigurationDto
{
    public int EventTypeConfigurationId { get; init; }
    public string EventTypeCode { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public int? MinMemberCount { get; init; }
    public int? MaxMemberCount { get; init; }
    public int LabourCount { get; init; }
    public int SortOrder { get; init; }
    public bool IsActive { get; init; }
    public DateTime UpdatedUtc { get; init; }
}

public sealed class UpdateEventTypeConfigurationRequest
{
    public string DisplayName { get; init; } = string.Empty;
    public int? MinMemberCount { get; init; }
    public int? MaxMemberCount { get; init; }
    public int LabourCount { get; init; }
}

public sealed class CreateEventTypeConfigurationRequest
{
    public string EventTypeCode { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public int? MinMemberCount { get; init; }
    public int? MaxMemberCount { get; init; }
    public int LabourCount { get; init; }
}