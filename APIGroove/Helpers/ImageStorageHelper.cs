namespace APIGroove.Helpers
{
    public static class ImageStorageHelper
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
        private const int MaxFileSizeBytes = 5 * 1024 * 1024;

        public const string BannersSubFolder = "banners";
        public const string LogoSubFolder = "logo";
        public const string HallsSubFolder = "halls";

        public static async Task<string> SaveImageAsync(IFormFile file, string imagesSubFolder)
        {
            ValidateImageFile(file);

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid()}{extension}";
            var physicalFolder = Path.Combine(
                Directory.GetCurrentDirectory(), "wwwroot", "images", imagesSubFolder);
            Directory.CreateDirectory(physicalFolder);

            var physicalPath = Path.Combine(physicalFolder, fileName);
            await using (var stream = new FileStream(physicalPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"images/{imagesSubFolder}/{fileName}";
        }

        public static void DeleteImageIfExists(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return;

            var normalized = relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", normalized);
            if (File.Exists(physicalPath))
                File.Delete(physicalPath);
        }

        public static string ToPublicUrl(HttpRequest request, string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return string.Empty;

            if (Uri.TryCreate(relativePath, UriKind.Absolute, out var absolute)
                && (absolute.Scheme == Uri.UriSchemeHttp || absolute.Scheme == Uri.UriSchemeHttps))
            {
                return relativePath;
            }

            var path = relativePath.StartsWith('/') ? relativePath : $"/{relativePath}";
            return $"{request.Scheme}://{request.Host}{path}";
        }

        /// <summary>Путь для клиентского приложения: всегда относительный (/images/...).</summary>
        public static string? ToClientImagePath(string? storedPath)
        {
            if (string.IsNullOrWhiteSpace(storedPath)) return null;

            if (Uri.TryCreate(storedPath, UriKind.Absolute, out var absolute)
                && (absolute.Scheme == Uri.UriSchemeHttp || absolute.Scheme == Uri.UriSchemeHttps))
            {
                return absolute.AbsolutePath;
            }

            return storedPath.StartsWith('/') ? storedPath : $"/{storedPath}";
        }

        private static void ValidateImageFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new InvalidOperationException("Файл не выбран");

            if (file.Length > MaxFileSizeBytes)
                throw new InvalidOperationException("Файл слишком большой (макс. 5 МБ)");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                throw new InvalidOperationException("Допустимы только JPG и PNG");
        }
    }
}
