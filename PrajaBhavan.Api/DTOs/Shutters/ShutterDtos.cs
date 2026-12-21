namespace PrajaBhavan.Api.DTOs.Shutters;

public sealed class ShutterDto
{
    public int ShutterId { get; init; }
    public string ShutterNo { get; init; } = string.Empty;
    public int ShutterFloorId { get; init; }
    public string FloorName { get; init; } = string.Empty;
    public decimal RentPerMonth { get; init; }
    public decimal MaintenancePerMonth { get; init; }
    public DateTime CreatedUtc { get; init; }
    public DateTime UpdatedUtc { get; init; }
    public bool IsOccupied { get; init; }
    public int? ShutterTenancyId { get; init; }
    public string? TenantName { get; init; }
    public string? Mobile { get; init; }
    public string? Village { get; init; }
    public string? City { get; init; }
    public string? Pincode { get; init; }
    public string? State { get; init; }
    public decimal? AdvanceAmount { get; init; }
    public DateOnly? AllocatedDate { get; init; }
}

public sealed class CreateShutterRequest
{
    public string ShutterNo { get; init; } = string.Empty;
    public decimal RentPerMonth { get; init; }
    public decimal MaintenancePerMonth { get; init; }
    public int? ShutterFloorId { get; init; }
}

public sealed class UpdateShutterRequest
{
    public string ShutterNo { get; init; } = string.Empty;
    public decimal RentPerMonth { get; init; }
    public decimal MaintenancePerMonth { get; init; }
    public int ShutterFloorId { get; init; }
}

public sealed class AllocateShutterRequest
{
    public string TenantName { get; init; } = string.Empty;
    public string Mobile { get; init; } = string.Empty;
    public string Village { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Pincode { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public decimal? RentPerMonth { get; init; }
    public decimal? MaintenancePerMonth { get; init; }
    public decimal AdvanceAmount { get; init; }
    public DateOnly AllocatedDate { get; init; }
}

public sealed class VacateShutterRequest
{
    public DateOnly VacatedDate { get; init; }
}

public sealed class ShutterTenancyDto
{
    public int ShutterTenancyId { get; init; }
    public int ShutterId { get; init; }
    public string TenantName { get; init; } = string.Empty;
    public string Mobile { get; init; } = string.Empty;
    public string Village { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Pincode { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public decimal RentPerMonth { get; init; }
    public decimal MaintenancePerMonth { get; init; }
    public decimal AdvanceAmount { get; init; }
    public DateOnly AllocatedDate { get; init; }
    public DateOnly? VacatedDate { get; init; }
    public DateTime CreatedUtc { get; init; }
}

public sealed class ShutterFloorDto
{
    public int ShutterFloorId { get; init; }
    public string Name { get; init; } = string.Empty;
    public int DisplayOrder { get; init; }
}

public sealed class CreateShutterFloorRequest
{
    public string Name { get; init; } = string.Empty;
}

public sealed class ShutterBillingSettingsDto
{
    public int ShutterFloorId { get; init; }
    public string FloorName { get; init; } = string.Empty;
    public int RentDueDay { get; init; }
    public int MaintenanceDueDay { get; init; }
    public decimal DefaultRentPerMonth { get; init; }
    public decimal DefaultMaintenancePerMonth { get; init; }
    public string LateFineMode { get; init; } = string.Empty;
    public decimal LateFineValue { get; init; }
    public string LateFineAppliesTo { get; init; } = string.Empty;
    public DateTime UpdatedUtc { get; init; }
}

public sealed class UpdateShutterBillingSettingsRequest
{
    public int ShutterFloorId { get; init; }
    public int RentDueDay { get; init; }
    public int MaintenanceDueDay { get; init; }
    public decimal DefaultRentPerMonth { get; init; }
    public decimal DefaultMaintenancePerMonth { get; init; }
    public string LateFineMode { get; init; } = string.Empty;
    public decimal LateFineValue { get; init; }
    public string LateFineAppliesTo { get; init; } = string.Empty;
}

public sealed class ApplyShutterRentHikeRequest
{
    public IReadOnlyList<int> ShutterFloorIds { get; init; } = Array.Empty<int>();
    public string HikeType { get; init; } = string.Empty;
    public decimal HikeValue { get; init; }
    public string AppliesTo { get; init; } = string.Empty;
    public DateOnly EffectiveFrom { get; init; }
    public bool UpdateActiveTenancies { get; init; } = true;
}

public sealed class ShutterRentHikePreviewRow
{
    public int ShutterId { get; init; }
    public string ShutterNo { get; init; } = string.Empty;
    public decimal OldRentPerMonth { get; init; }
    public decimal NewRentPerMonth { get; init; }
    public decimal OldMaintenancePerMonth { get; init; }
    public decimal NewMaintenancePerMonth { get; init; }
}

public sealed class ApplyShutterRentHikeResponse
{
    public int ShutterRentHikeEventId { get; init; }
    public IReadOnlyList<int> ShutterRentHikeEventIds { get; init; } = Array.Empty<int>();
}

public sealed class ShutterDocumentDto
{
    public int ShutterDocumentId { get; init; }
    public int ShutterTenancyId { get; init; }
    public string DocumentType { get; init; } = string.Empty;
    public string OriginalFileName { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public long FileSizeBytes { get; init; }
    public DateTime UploadedUtc { get; init; }
}