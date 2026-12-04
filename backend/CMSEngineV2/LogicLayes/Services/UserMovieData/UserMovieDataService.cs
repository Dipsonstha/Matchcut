using Dapper;
using DapperCrud.Data;
using DapperCrud.Extension;
using ModelEntities.UserMovieEntities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;

namespace LogicLayes.Services.UserMovieData
{
    public sealed class UserMovieDataService : IUserMovieDataService
    {
        private readonly CrudService<MovieReviewInfo> reviews = new();

        private static async Task<DbConnection> OpenConnectionAsync()
        {
            var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            return db;
        }

        public async Task AddToWatchlistAsync(Guid userId, Guid movieId)
        {
            using var db = await OpenConnectionAsync();
            await db.ExecuteAsync(
                @"IF NOT EXISTS (SELECT 1 FROM UserWatchlist WHERE UserID=@userId AND MovieID=@movieId)
                  INSERT INTO UserWatchlist (UserID, MovieID, AddedOn) VALUES (@userId, @movieId, GETDATE())",
                new { userId, movieId });
        }

        public async Task RemoveFromWatchlistAsync(Guid userId, Guid movieId)
        {
            using var db = await OpenConnectionAsync();
            await db.ExecuteAsync("DELETE FROM UserWatchlist WHERE UserID=@userId AND MovieID=@movieId", new { userId, movieId });
        }

        public async Task<IEnumerable<UserWatchlistEntry>> GetWatchlistAsync(Guid userId)
        {
            using var db = await OpenConnectionAsync();
            return await db.QueryAsync<UserWatchlistEntry>(
                "SELECT * FROM UserWatchlist WHERE UserID=@userId ORDER BY AddedOn DESC", new { userId });
        }

        public async Task AddFavoriteAsync(Guid userId, Guid movieId)
        {
            using var db = await OpenConnectionAsync();
            await db.ExecuteAsync(
                @"IF NOT EXISTS (SELECT 1 FROM UserFavorites WHERE UserID=@userId AND MovieID=@movieId)
                  INSERT INTO UserFavorites (UserID, MovieID, AddedOn) VALUES (@userId, @movieId, GETDATE())",
                new { userId, movieId });
        }

        public async Task RemoveFavoriteAsync(Guid userId, Guid movieId)
        {
            using var db = await OpenConnectionAsync();
            await db.ExecuteAsync("DELETE FROM UserFavorites WHERE UserID=@userId AND MovieID=@movieId", new { userId, movieId });
        }

        public async Task<IEnumerable<UserFavoriteEntry>> GetFavoritesAsync(Guid userId)
        {
            using var db = await OpenConnectionAsync();
            return await db.QueryAsync<UserFavoriteEntry>(
                "SELECT * FROM UserFavorites WHERE UserID=@userId ORDER BY AddedOn DESC", new { userId });
        }

        public async Task SetWatchStatusAsync(Guid userId, Guid movieId, string status, decimal progressPercentage, int lastWatchedPositionSeconds)
        {
            using var db = await OpenConnectionAsync();
            var completedDate = status == ModelEntities.MovieEntities.WatchStatusValue.Completed ? (DateTime?)DateTime.Now : null;
            await db.ExecuteAsync(
                @"IF EXISTS (SELECT 1 FROM UserWatchStatus WHERE UserID=@userId AND MovieID=@movieId)
                    UPDATE UserWatchStatus SET Status=@status, ProgressPercentage=@progressPercentage,
                        LastWatchedPositionSeconds=@lastWatchedPositionSeconds,
                        CompletedDate = COALESCE(@completedDate, CompletedDate), UpdatedOn=GETDATE()
                    WHERE UserID=@userId AND MovieID=@movieId
                  ELSE
                    INSERT INTO UserWatchStatus (UserID, MovieID, Status, ProgressPercentage, LastWatchedPositionSeconds, CompletedDate, UpdatedOn)
                    VALUES (@userId, @movieId, @status, @progressPercentage, @lastWatchedPositionSeconds, @completedDate, GETDATE())",
                new { userId, movieId, status, progressPercentage, lastWatchedPositionSeconds, completedDate });
        }

        public async Task<UserWatchStatusInfo> GetWatchStatusAsync(Guid userId, Guid movieId)
        {
            using var db = await OpenConnectionAsync();
            return await db.QueryFirstOrDefaultAsync<UserWatchStatusInfo>(
                "SELECT * FROM UserWatchStatus WHERE UserID=@userId AND MovieID=@movieId", new { userId, movieId });
        }

        public async Task<IEnumerable<UserWatchStatusInfo>> GetByStatusAsync(Guid userId, string status)
        {
            using var db = await OpenConnectionAsync();
            return await db.QueryAsync<UserWatchStatusInfo>(
                "SELECT * FROM UserWatchStatus WHERE UserID=@userId AND Status=@status ORDER BY UpdatedOn DESC",
                new { userId, status });
        }

        public async Task<Guid> SaveReviewAsync(MovieReviewInfo review)
        {
            review.AutoFill();
            if (review.ReviewID == Guid.Empty)
            {
                review.ReviewID = Guid.NewGuid();
                await reviews.InsertAsync(review);
            }
            else
            {
                await reviews.UpdateAsync(review);
            }
            return review.ReviewID;
        }

        public async Task<IEnumerable<MovieReviewInfo>> GetReviewsForMovieAsync(Guid movieId, bool approvedOnly = true)
        {
            using var db = await OpenConnectionAsync();
            return await db.QueryAsync<MovieReviewInfo>(
                @"SELECT r.*, u.FullName AS ReviewerName FROM MovieReviews r
                  JOIN AppUser u ON u.UserID = r.UserID
                  WHERE r.MovieID=@movieId AND r.IsDeleted=0 AND (@approvedOnly = 0 OR r.IsApproved = 1)
                  ORDER BY r.AddedOn DESC",
                new { movieId, approvedOnly });
        }

        public async Task<IEnumerable<MovieReviewInfo>> GetPendingReviewsAsync()
        {
            using var db = await OpenConnectionAsync();
            return await db.QueryAsync<MovieReviewInfo>(
                @"SELECT r.*, u.FullName AS ReviewerName FROM MovieReviews r
                  JOIN AppUser u ON u.UserID = r.UserID
                  WHERE r.IsDeleted=0 AND r.IsApproved=0
                  ORDER BY r.AddedOn ASC");
        }

        public async Task ApproveReviewAsync(Guid reviewId, Guid updatedBy)
        {
            var review = await reviews.GetAsync(reviewId);
            if (review == null) return;
            review.IsApproved = true;
            review.AutoFill();
            await reviews.UpdateAsync(review);
        }

        public async Task DeleteReviewAsync(Guid reviewId, Guid deletedBy) => await reviews.UpdateAsDeleted(reviewId, deletedBy);

        public async Task RecordWatchHistoryAsync(Guid userId, Guid movieId)
        {
            using var db = await OpenConnectionAsync();
            await db.ExecuteAsync(
                "INSERT INTO UserWatchHistory (WatchHistoryID, UserID, MovieID, ViewedOn) VALUES (@id, @userId, @movieId, GETDATE())",
                new { id = Guid.NewGuid(), userId, movieId });
        }

        public async Task<IEnumerable<UserWatchHistoryInfo>> GetRecentlyViewedAsync(Guid userId, int take = 20)
        {
            using var db = await OpenConnectionAsync();
            return await db.QueryAsync<UserWatchHistoryInfo>(
                @"SELECT h.* FROM UserWatchHistory h
                  WHERE h.UserID=@userId AND h.ViewedOn = (
                      SELECT MAX(h2.ViewedOn) FROM UserWatchHistory h2 WHERE h2.MovieID = h.MovieID AND h2.UserID = h.UserID)
                  ORDER BY h.ViewedOn DESC
                  OFFSET 0 ROWS FETCH NEXT @take ROWS ONLY",
                new { userId, take });
        }
    }
}
