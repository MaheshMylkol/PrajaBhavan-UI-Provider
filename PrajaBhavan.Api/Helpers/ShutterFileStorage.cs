namespace PrajaBhavan.Api.Helpers;

public static class ShutterFileStorage
{
    public static string GetDocumentsDirectory(IWebHostEnvironment environment, int shutterTenancyId)
    {
        var path = Path.Combine(
            environment.ContentRootPath,
            "uploads",
            "shutter-tenancies",
            shutterTenancyId.ToString());

        Directory.CreateDirectory(path);
        return path;
    }

    public static string ToRelativePath(int shutterTenancyId, string storedFileName) =>
        Path.Combine("uploads", "shutter-tenancies", shutterTenancyId.ToString(), storedFileName)
            .Replace('\\', '/');

    public static string ToPhysicalPath(IWebHostEnvironment environment, string storedRelativePath) =>
        Path.Combine(environment.ContentRootPath, storedRelativePath.Replace('/', Path.DirectorySeparatorChar));
}