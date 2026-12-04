using DapperCrud.Attribute;
using ModelEntities.CommonEntities;
using System;
using System.ComponentModel.DataAnnotations;

namespace ModelEntities.UserMovieEntities
{
    /// <summary>Composite-key (UserID, MovieID) table - managed via raw SQL in the service, not CrudService&lt;T&gt;.</summary>
    public class UserWatchlistEntry
    {
        public Guid UserID { get; set; }
        public Guid MovieID { get; set; }
        public DateTime AddedOn { get; set; }
    }

    /// <summary>Composite-key (UserID, MovieID) table - managed via raw SQL in the service, not CrudService&lt;T&gt;.</summary>
    public class UserFavoriteEntry
    {
        public Guid UserID { get; set; }
        public Guid MovieID { get; set; }
        public DateTime AddedOn { get; set; }
    }

    /// <summary>Composite-key (UserID, MovieID) table - managed via raw SQL in the service, not CrudService&lt;T&gt;.</summary>
    public class UserWatchStatusInfo
    {
        public Guid UserID { get; set; }
        public Guid MovieID { get; set; }
        public string Status { get; set; }
        public decimal ProgressPercentage { get; set; }
        public int LastWatchedPositionSeconds { get; set; }
        public DateTime? CompletedDate { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("MovieReviews")]
    public class MovieReviewInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid ReviewID { get; set; }
        public Guid UserID { get; set; }
        public Guid MovieID { get; set; }
        [Range(1, 10)]
        public int Rating { get; set; }
        public string ReviewText { get; set; }
        public bool IsApproved { get; set; }

        [IgnoreAll]
        public string ReviewerName { get; set; }
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("UserWatchHistory")]
    public class UserWatchHistoryInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid WatchHistoryID { get; set; }
        public Guid UserID { get; set; }
        public Guid MovieID { get; set; }
        public DateTime ViewedOn { get; set; } = DateTime.Now;
    }
}
