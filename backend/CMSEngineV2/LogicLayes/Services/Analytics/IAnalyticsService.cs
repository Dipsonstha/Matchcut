using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LogicLayes.Services.Analytics
{
    public interface IAnalyticsService
    {
        Task LogEventAsync(string eventType, Guid? userId, Guid? movieId, string metadataJson = null);
        Task<IDictionary<string, int>> GetEventCountsAsync(DateTime since);
        Task<IEnumerable<(Guid MovieID, int ViewCount)>> GetMostViewedMoviesAsync(DateTime since, int take = 10);
    }
}
