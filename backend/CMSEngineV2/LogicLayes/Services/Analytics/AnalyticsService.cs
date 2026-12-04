using Dapper;
using DapperCrud.Data;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;

namespace LogicLayes.Services.Analytics
{
    public sealed class AnalyticsService : IAnalyticsService
    {
        public async Task LogEventAsync(string eventType, Guid? userId, Guid? movieId, string metadataJson = null)
        {
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            await db.ExecuteAsync(
                "INSERT INTO AnalyticsEvents (EventType, UserID, MovieID, MetadataJson, CreatedOn) VALUES (@eventType, @userId, @movieId, @metadataJson, GETDATE())",
                new { eventType, userId, movieId, metadataJson });
        }

        public async Task<IDictionary<string, int>> GetEventCountsAsync(DateTime since)
        {
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            var rows = await db.QueryAsync<(string EventType, int Count)>(
                "SELECT EventType, COUNT(1) AS Count FROM AnalyticsEvents WHERE CreatedOn >= @since GROUP BY EventType",
                new { since });
            return rows.ToDictionary(r => r.EventType, r => r.Count);
        }

        public async Task<IEnumerable<(Guid MovieID, int ViewCount)>> GetMostViewedMoviesAsync(DateTime since, int take = 10)
        {
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            return await db.QueryAsync<(Guid MovieID, int ViewCount)>(
                @"SELECT TOP (@take) MovieID, COUNT(1) AS ViewCount FROM AnalyticsEvents
                  WHERE EventType=@eventType AND MovieID IS NOT NULL AND CreatedOn >= @since
                  GROUP BY MovieID ORDER BY COUNT(1) DESC",
                new { take, eventType = ModelEntities.MovieEntities.AnalyticsEventType.MovieView, since });
        }
    }
}
