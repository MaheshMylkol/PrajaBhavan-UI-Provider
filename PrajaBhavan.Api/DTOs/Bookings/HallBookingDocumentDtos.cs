namespace PrajaBhavan.Api.DTOs.Bookings;

public sealed class HallBookingDocumentDto
{
    public int HallBookingDocumentId { get; init; }
    public int HallBookingId { get; init; }
    public string DocumentType { get; init; } = string.Empty;
    public string OriginalFileName { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public long FileSizeBytes { get; init; }
    public DateTime UploadedUtc { get; init; }
}