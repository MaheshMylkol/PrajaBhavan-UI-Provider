using PrajaBhavan.Api.DTOs.Shutters;
using PrajaBhavan.Api.Helpers;
using PrajaBhavan.Api.Repositories;

namespace PrajaBhavan.Api.Services;

public interface IShutterDocumentService
{
    Task<IReadOnlyList<ShutterDocumentDto>> GetDocumentsAsync(
        int shutterTenancyId,
        CancellationToken cancellationToken);

    Task<ShutterDocumentDto> UploadAsync(
        int shutterTenancyId,
        string documentType,
        IFormFile file,
        CancellationToken cancellationToken);

    Task<(string PhysicalPath, string ContentType, string FileName)> GetFileAsync(
        int shutterTenancyId,
        int shutterDocumentId,
        CancellationToken cancellationToken);
}

public sealed class ShutterDocumentService : IShutterDocumentService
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

    private readonly IShutterDocumentRepository _documents;
    private readonly IShutterTenancyRepository _tenancies;
    private readonly IWebHostEnvironment _environment;

    public ShutterDocumentService(
        IShutterDocumentRepository documents,
        IShutterTenancyRepository tenancies,
        IWebHostEnvironment environment)
    {
        _documents = documents;
        _tenancies = tenancies;
        _environment = environment;
    }

    public async Task<IReadOnlyList<ShutterDocumentDto>> GetDocumentsAsync(
        int shutterTenancyId,
        CancellationToken cancellationToken)
    {
        await EnsureTenancyExistsAsync(shutterTenancyId, cancellationToken);
        var items = await _documents.GetByTenancyIdAsync(shutterTenancyId, cancellationToken);
        return items.Select(Map).ToList();
    }

    public async Task<ShutterDocumentDto> UploadAsync(
        int shutterTenancyId,
        string documentType,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        await EnsureTenancyExistsAsync(shutterTenancyId, cancellationToken);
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

        var directory = ShutterFileStorage.GetDocumentsDirectory(_environment, shutterTenancyId);
        var storedFileName = $"{normalizedType}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(directory, storedFileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        var relativePath = ShutterFileStorage.ToRelativePath(shutterTenancyId, storedFileName);

        var saved = await _documents.UpsertAsync(
            shutterTenancyId,
            normalizedType,
            relativePath,
            Path.GetFileName(file.FileName),
            file.ContentType,
            file.Length,
            cancellationToken);

        return Map(saved);
    }

    public async Task<(string PhysicalPath, string ContentType, string FileName)> GetFileAsync(
        int shutterTenancyId,
        int shutterDocumentId,
        CancellationToken cancellationToken)
    {
        var document = await _documents.GetByIdAsync(
            shutterDocumentId,
            shutterTenancyId,
            cancellationToken)
            ?? throw new FileNotFoundException("Document was not found.");

        var physicalPath = ShutterFileStorage.ToPhysicalPath(
            _environment,
            document.StoredRelativePath);

        if (!File.Exists(physicalPath))
        {
            throw new FileNotFoundException("Document file is missing on disk.");
        }

        return (physicalPath, document.ContentType, document.OriginalFileName);
    }

    private async Task EnsureTenancyExistsAsync(int shutterTenancyId, CancellationToken cancellationToken)
    {
        if (shutterTenancyId <= 0)
        {
            throw new ArgumentException("Invalid tenancy id.");
        }

        var tenancy = await _tenancies.GetByIdAsync(shutterTenancyId, cancellationToken);
        if (tenancy is null)
        {
            throw new KeyNotFoundException("Tenancy was not found.");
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

    private static ShutterDocumentDto Map(ShutterDocumentRecord record) =>
        new()
        {
            ShutterDocumentId = record.ShutterDocumentId,
            ShutterTenancyId = record.ShutterTenancyId,
            DocumentType = record.DocumentType,
            OriginalFileName = record.OriginalFileName,
            ContentType = record.ContentType,
            FileSizeBytes = record.FileSizeBytes,
            UploadedUtc = record.UploadedUtc,
        };
}