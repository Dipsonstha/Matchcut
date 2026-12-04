namespace MatchCut.Api.Services
{
    /// <summary>Saves an uploaded avatar image to disk and returns its web-relative path.
    /// This is new code, not a reuse of CMSEngineV2/FileUpload/FileUploadController.cs -
    /// that class lives in the CMSEngineV2 project, constructed against
    /// CMSEngineV2.Repos.ICheckPermission, which MatchCut.Api cannot reference (two
    /// sibling host projects shouldn't reference each other). This mirrors the SAME
    /// convention instead (validated extension, unique filename, wwwroot/media/*
    /// storage) as new, small infrastructure local to this project.</summary>
    public interface IAvatarStorage
    {
        /// <summary>Returns null if the file's extension isn't an accepted image type.</summary>
        Task<string?> SaveAsync(Guid userId, IFormFile file);
    }
}
