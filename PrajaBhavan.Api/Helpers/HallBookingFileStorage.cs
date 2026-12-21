namespace PrajaBhavan.Api.Helpers;

public static class HallBookingFileStorage
{
    public static string GetDocumentsDirectory(IWebHostEnvironment environment, int hallBookingId)
    {
        var path = Path.Combine(
            environment.ContentRootPath,
            "uploads",
            "hall-bookings",
            hallBookingId.ToString());

        Directory.CreateDirectory(path);
        return path;
    }

    public static string ToRelativePath(int hallBookingId, string storedFileName) =>
        Path.Combine("uploads", "hall-bookings", hallBookingId.ToString(), storedFileName)
            .Replace('\\', '/');

    public static string ToPhysicalPath(IWebHostEnvironment environment, string storedRelativePath) =>
        Path.Combine(environment.ContentRootPath, storedRelativePath.Replace('/', Path.DirectorySeparatorChar));
}