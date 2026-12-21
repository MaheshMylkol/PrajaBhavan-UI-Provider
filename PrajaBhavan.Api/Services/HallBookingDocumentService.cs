using PrajaBhavan.Api.DTOs.Bookings;
using PrajaBhavan.Api.Helpers;
using PrajaBhavan.Api.Repositories;

namespace PrajaBhavan.Api.Services;

public interface IHallBookingDocumentService
{
    Task<IReadOnlyList<HallBookingDocumentDto>> GetDocumentsAsync(
        int hallBookingId,
        CancellationToken cancellationToken);

    Task<HallBookingDocumentDto> UploadAsync(
        int hallBookingId,
        string documentType,
        IFormFile file,
        CancellationToken cancellationToken);

    Task<(string PhysicalPath, string ContentType, string FileName)> GetFileAsync(
        int hallBookingId,
        int hallBookingDocumentId,
        CancellationToken cancellationToken);
}

public sealed class HallBookingDocumentService : IHallBookingDocumentService
{
    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    private static readonly HashSet<string> AllowedDocumentTypes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "AadhaarCard",
            "PanCard",
            "Others",
        };

    private static readonly HashSet<string> AllowedContentTypes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "image/jpeg",
            "image/png",
            "image/webp",
            "application/pdf",
        };

    private readonly IHallBookingDocumentRepository _documents;
    private readonly IHallRepository _halls;
    private readonly IWebHostEnvironment _environment;

    public HallBookingDocumentService(
        IHallBookingDocumentRepository documents,
        IHallRepository halls,
        IWebHostEnvironment environment)
    {
        _documents = documents;
        _halls = halls;
        _environment = environment;
    }

    public async Task<IReadOnlyList<HallBookingDocumentDto>> GetDocumentsAsync(
        int hallBookingId,
        CancellationToken cancellationToken)
    {
        await EnsureBookingExistsAsync(hallBookingId, cancellationToken);
        var items = await _documents.GetByBookingIdAsync(hallBookingId, cancellationToken);
        return items.Select(Map).ToList();
    }

    public async Task<HallBookingDocumentDto> UploadAsync(
        int hallBookingId,
        string documentType,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        await EnsureBookingExistsAsync(hallBookingId, cancellationToken);
        ValidateUpload(documentType, file);

        var normalizedType = AllowedDocumentTypes.First(type =>
            type.Equals(documentType.Trim(), StringComparison.OrdinalIgnoreCase));

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(extension))
        {
            extension = file.ContentType switch
            {
                "image/png" => ".png",
                "image/webp" => ".webp",
                "application/pdf" => ".pdf",
                _ => ".jpg",
            };
        }

        var directory = HallBookingFileStorage.GetDocumentsDirectory(_environment, hallBookingId);
        var storedFileName = $"{normalizedType}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(directory, storedFileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        var relativePath = HallBookingFileStorage.ToRelativePath(hallBookingId, storedFileName);

        var saved = await _documents.UpsertAsync(
            hallBookingId,
            normalizedType,
            relativePath,
            Path.GetFileName(file.FileName),
            file.ContentType,
            file.Length,
            cancellationToken);

        return Map(saved);
    }

    public async Task<(string PhysicalPath, string ContentType, string FileName)> GetFileAsync(
        int hallBookingId,
        int hallBookingDocumentId,
        CancellationToken cancellationToken)
    {
        var document = await _documents.GetByIdAsync(
            hallBookingDocumentId,
            hallBookingId,
            cancellationToken)
            ?? throw new FileNotFoundException("Document was not found.");

        var physicalPath = HallBookingFileStorage.ToPhysicalPath(
            _environment,
            document.StoredRelativePath);

        if (!File.Exists(physicalPath))
        {
            throw new FileNotFoundException("Document file is missing on disk.");
        }

        return (physicalPath, document.ContentType, document.OriginalFileName);
    }

    private async Task EnsureBookingExistsAsync(int hallBookingId, CancellationToken cancellationToken)
    {
        if (hallBookingId <= 0)
        {
            throw new ArgumentException("Invalid booking id.");
        }

        var booking = await _halls.GetBookingByIdAsync(hallBookingId, cancellationToken);
        if (booking is null)
        {
            throw new KeyNotFoundException("Booking was not found.");
        }
    }

    private static void ValidateUpload(string documentType, IFormFile file)
    {
        if (string.IsNullOrWhiteSpace(documentType))
        {
            throw new ArgumentException("Document type is required.");
        }

        if (!AllowedDocumentTypes.Contains(documentType.Trim()))
        {
            throw new ArgumentException("Invalid document type.");
        }

        if (file is null || file.Length == 0)
        {
            throw new ArgumentException("Document file is required.");
        }

        if (file.Length > MaxFileSizeBytes)
        {
            throw new ArgumentException("Document must be 5 MB or smaller.");
        }

        if (!AllowedContentTypes.Contains(file.ContentType))
        {
            throw new ArgumentException("Document must be a JPEG, PNG, WebP image, or PDF.");
        }
    }

    private static HallBookingDocumentDto Map(HallBookingDocumentRecord record) =>
        new()
        {
            HallBookingDocumentId = record.HallBookingDocumentId,
            HallBookingId = record.HallBookingId,
            DocumentType = record.DocumentType,
            OriginalFileName = record.OriginalFileName,
            ContentType = record.ContentType,
            FileSizeBytes = record.FileSizeBytes,
            UploadedUtc = record.UploadedUtc,
        };
}