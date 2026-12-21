namespace PrajaBhavan.Api.DTOs.Admin;

public sealed class PackageTypeDto
{
    public int PackageTypeId { get; init; }
    public string PackageTypeCode { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public bool RequiresEventType { get; init; }
    public int SortOrder { get; init; }
    public bool IsActive { get; init; }
    public DateTime UpdatedUtc { get; init; }
}

public sealed class PackageTypePricingDto
{
    public int PackageTypePricingId { get; init; }
    public int PackageTypeId { get; init; }
    public string PackageTypeCode { get; init; } = string.Empty;
    public string PackageTypeDisplayName { get; init; } = string.Empty;
    public bool RequiresEventType { get; init; }
    public string? EventTypeCode { get; init; }
    public string? EventTypeDisplayName { get; init; }
    public decimal HallCharge { get; init; }
    public decimal LabourCharge { get; init; }
    public int LabourCount { get; init; }
    public DateTime UpdatedUtc { get; init; }
}

public sealed class UpdatePackageTypePricingRequest
{
    public decimal HallCharge { get; init; }
    public decimal LabourCharge { get; init; }
}

public sealed class CreatePackageTypePricingRequest
{
    public int PackageTypeId { get; init; }
    public string? EventTypeCode { get; init; }
    public decimal HallCharge { get; init; }
    public decimal LabourCharge { get; init; }
}