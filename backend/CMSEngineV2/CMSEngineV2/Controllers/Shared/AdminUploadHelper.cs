using CMSEngineV2.Repos;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace CMSEngineV2.Controllers.Shared
{
    /// <summary>Shared single-image upload helper for the new MatchCut admin controllers
    /// (Movies/Sponsors/CastMembers/StreamingPlatforms all need the same "upload if a file
    /// was posted" behavior that TravelController first introduced per-controller).</summary>
    public static class AdminUploadHelper
    {
        public static string UploadIfPresent(HttpRequest request, ICheckPermission checkPermission, string formFileName, string folder, string prefix)
        {
            var file = request.Form.Files.FirstOrDefault(x => x.Name == formFileName);
            if (file == null) return null;
            return new FileUploadController(checkPermission).SingleUploadimage(folder, prefix, file);
        }
    }
}
