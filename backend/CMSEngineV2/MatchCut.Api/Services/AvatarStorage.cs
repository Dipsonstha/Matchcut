namespace MatchCut.Api.Services
{
    public sealed class AvatarStorage : IAvatarStorage
    {
        // Same whitelist as CMSEngineV2/FileUpload/ImageValidation.cs's image branch -
        // not a stricter or looser rule invented for this project.
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            "png", "jpg", "jpeg", "gif", "webp",
        };

        private const string UploadFolder = "media/avatars";

        private readonly IWebHostEnvironment env;

        public AvatarStorage(IWebHostEnvironment env)
        {
            this.env = env;
        }

        public async Task<string?> SaveAsync(Guid userId, IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).TrimStart('.').ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                return null;

            var directory = Path.Combine(env.WebRootPath, UploadFolder);
            Directory.CreateDirectory(directory);

            // {userId}_{unix-timestamp}.{ext} - unique per upload (so a browser/CDN
            // never serves a stale cached copy under the same URL) and traceable back
            // to the owning user at a glance, without needing a DB lookup.
            var fileName = $"{userId:N}_{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}.{extension}";
            var fullPath = Path.Combine(directory, fileName);

            await using var stream = File.Create(fullPath);
            await file.CopyToAsync(stream);

            return $"/{UploadFolder}/{fileName}";
        }
    }
}
