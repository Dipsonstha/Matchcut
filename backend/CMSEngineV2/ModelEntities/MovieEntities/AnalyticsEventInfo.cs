using System;
using System.ComponentModel.DataAnnotations;

namespace ModelEntities.MovieEntities
{
    /// <summary>High-volume append-only log - no CrudCommonInfo (no soft-delete/update semantics apply).</summary>
    [System.ComponentModel.DataAnnotations.Schema.Table("AnalyticsEvents")]
    public class AnalyticsEventInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public long EventID { get; set; }
        [Required]
        public string EventType { get; set; }
        public Guid? UserID { get; set; }
        public Guid? MovieID { get; set; }
        public string MetadataJson { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }

    public static class AnalyticsEventType
    {
        public const string MovieView = "MovieView";
        public const string BannerClick = "BannerClick";
        public const string Search = "Search";
        public const string WatchlistAdd = "WatchlistAdd";
        public const string MovieCompleted = "MovieCompleted";
        public const string RecommendationClick = "RecommendationClick";
    }
}
