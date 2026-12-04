using DapperCrud.Attribute;
using ModelEntities.CommonEntities;
using System;
using System.ComponentModel.DataAnnotations;

namespace ModelEntities.MovieEntities
{
    [System.ComponentModel.DataAnnotations.Schema.Table("Genres")]
    public class GenreInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid GenreID { get; set; }
        [Required]
        public string Name { get; set; }
        public string Slug { get; set; }
        public int DisplayOrder { get; set; }
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("Languages")]
    public class LanguageInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid LanguageID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Code { get; set; }
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("AgeRatings")]
    public class AgeRatingInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid AgeRatingID { get; set; }
        [Required]
        public string Code { get; set; }
        public string Description { get; set; }
        public int? MinAge { get; set; }
        public int DisplayOrder { get; set; }
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("StreamingPlatforms")]
    public class StreamingPlatformInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid StreamingPlatformID { get; set; }
        [Required]
        public string Name { get; set; }
        public string Slug { get; set; }
        public string LogoUrl { get; set; }
        public string BrandColorHex { get; set; }
        public int DisplayOrder { get; set; }
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("MovieCategories")]
    public class MovieCategoryInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid MovieCategoryID { get; set; }
        [Required]
        public string Name { get; set; }
        public string Slug { get; set; }
        public string Description { get; set; }
        public int DisplayOrder { get; set; }
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("ContentDescriptors")]
    public class ContentDescriptorInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid ContentDescriptorID { get; set; }
        [Required]
        public string Label { get; set; }
        public string Slug { get; set; }
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("CastMembers")]
    public class CastMemberInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid CastMemberID { get; set; }
        [Required]
        public string Name { get; set; }
        public string PhotoUrl { get; set; }
    }

    public static class MovieStatus
    {
        public const string Draft = "Draft";
        public const string Published = "Published";
    }

    public static class WatchStatusValue
    {
        public const string WantToWatch = "WantToWatch";
        public const string Watching = "Watching";
        public const string Completed = "Completed";
        public const string Dropped = "Dropped";
        public const string Rewatching = "Rewatching";
    }

    public static class MovieImageType
    {
        public const string Poster = "Poster";
        public const string Backdrop = "Backdrop";
        public const string Gallery = "Gallery";
    }
}
