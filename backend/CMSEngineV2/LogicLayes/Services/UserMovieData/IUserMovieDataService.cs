using ModelEntities.UserMovieEntities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LogicLayes.Services.UserMovieData
{
    public interface IUserMovieDataService
    {
        Task AddToWatchlistAsync(Guid userId, Guid movieId);
        Task RemoveFromWatchlistAsync(Guid userId, Guid movieId);
        Task<IEnumerable<UserWatchlistEntry>> GetWatchlistAsync(Guid userId);

        Task AddFavoriteAsync(Guid userId, Guid movieId);
        Task RemoveFavoriteAsync(Guid userId, Guid movieId);
        Task<IEnumerable<UserFavoriteEntry>> GetFavoritesAsync(Guid userId);

        Task SetWatchStatusAsync(Guid userId, Guid movieId, string status, decimal progressPercentage, int lastWatchedPositionSeconds);
        Task<UserWatchStatusInfo> GetWatchStatusAsync(Guid userId, Guid movieId);
        Task<IEnumerable<UserWatchStatusInfo>> GetByStatusAsync(Guid userId, string status);

        Task<Guid> SaveReviewAsync(MovieReviewInfo review);
        Task<IEnumerable<MovieReviewInfo>> GetReviewsForMovieAsync(Guid movieId, bool approvedOnly = true);
        Task<IEnumerable<MovieReviewInfo>> GetPendingReviewsAsync();
        Task ApproveReviewAsync(Guid reviewId, Guid updatedBy);
        Task DeleteReviewAsync(Guid reviewId, Guid deletedBy);

        Task RecordWatchHistoryAsync(Guid userId, Guid movieId);
        Task<IEnumerable<UserWatchHistoryInfo>> GetRecentlyViewedAsync(Guid userId, int take = 20);
    }
}
