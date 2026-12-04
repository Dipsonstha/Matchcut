using DapperCrud.Attribute;
using ModelEntities.CommonEntities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ModelEntities.MovieEntities
{
    [System.ComponentModel.DataAnnotations.Schema.Table("Movies")]
    public class MovieInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid MovieID { get; set; }
        [Required]
        public string Title { get; set; }
        public string Slug { get; set; }
        public string Tagline { get; set; }
        public string Overview { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int? RuntimeMinutes { get; set; }
        public Guid? AgeRatingID { get; set; }
        public Guid? LanguageID { get; set; }
        public string PosterImageUrl { get; set; }
        public string BackdropImageUrl { get; set; }
        public decimal VoteAverage { get; set; }
        public int VoteCount { get; set; }
        public string Status { get; set; } = MovieStatus.Draft;
        public bool IsFeatured { get; set; }
        public bool IsTrending { get; set; }
        public int DisplayOrder { get; set; }

        [IgnoreAll]
        public string AgeRatingCode { get; set; }
        [IgnoreAll]
        public string LanguageName { get; set; }
        [IgnoreAll]
        public List<GenreInfo> Genres { get; set; } = new List<GenreInfo>();
        [IgnoreAll]
        public List<MovieCategoryInfo> Categories { get; set; } = new List<MovieCategoryInfo>();
        [IgnoreAll]
        public List<ContentDescriptorInfo> ContentDescriptors { get; set; } = new List<ContentDescriptorInfo>();
        [IgnoreAll]
        public List<MovieCastRow> Cast { get; set; } = new List<MovieCastRow>();
        [IgnoreAll]
        public List<MoviePlatformRow> Platforms { get; set; } = new List<MoviePlatformRow>();
        [IgnoreAll]
        public List<MovieTrailerInfo> Trailers { get; set; } = new List<MovieTrailerInfo>();
        [IgnoreAll]
        public List<MovieImageInfo> Images { get; set; } = new List<MovieImageInfo>();
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("MovieTrailers")]
    public class MovieTrailerInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid MovieTrailerID { get; set; }
        public Guid MovieID { get; set; }
        public string Title { get; set; }
        [Required]
        public string VideoUrl { get; set; }
        public string ThumbnailUrl { get; set; }
        public int DisplayOrder { get; set; }
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("MovieImages")]
    public class MovieImageInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid MovieImageID { get; set; }
        public Guid MovieID { get; set; }
        [Required]
        public string ImageUrl { get; set; }
        public string Caption { get; set; }
        public string ImageType { get; set; } = MovieImageType.Gallery;
        public int DisplayOrder { get; set; }
    }

    /// <summary>Row shape for MovieCast reads/writes - not a CrudService entity (composite key).
    /// Assigned is form-binding only: the Add Movie form renders one row per existing CastMember
    /// so indexed model binding never has gaps, and the service filters to Assigned rows on save.</summary>
    public class MovieCastRow
    {
        public Guid CastMemberID { get; set; }
        public string CharacterName { get; set; }
        public int DisplayOrder { get; set; }
        public string Name { get; set; }
        public string PhotoUrl { get; set; }
        public bool Assigned { get; set; }
    }

    /// <summary>Row shape for MoviePlatforms reads/writes - not a CrudService entity (composite key).
    /// Assigned is form-binding only, see MovieCastRow.</summary>
    public class MoviePlatformRow
    {
        public Guid StreamingPlatformID { get; set; }
        public string DeepLinkUrl { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public string LogoUrl { get; set; }
        public string BrandColorHex { get; set; }
        public bool Assigned { get; set; }
    }

    public sealed class SummaryMovie
    {
        public IEnumerable<MovieInfo> ListMovies { get; set; }
        public IEnumerable<GenreInfo> ListGenres { get; set; }
        public NewFilterInfo Filter { get; set; } = new NewFilterInfo();
    }

    /// <summary>Add/Edit Movie form model. Cast/Platform rows are rendered one-per-existing-lookup
    /// (with an Assigned checkbox) so posted-back indexed model binding never has gaps.</summary>
    public sealed class MovieFormViewModel
    {
        public MovieInfo Movie { get; set; } = new MovieInfo { IsActive = true };
        public List<Guid> SelectedGenreIds { get; set; } = new List<Guid>();
        public List<Guid> SelectedCategoryIds { get; set; } = new List<Guid>();
        public List<Guid> SelectedContentDescriptorIds { get; set; } = new List<Guid>();
        public List<MovieCastRow> CastRows { get; set; } = new List<MovieCastRow>();
        public List<MoviePlatformRow> PlatformRows { get; set; } = new List<MoviePlatformRow>();

        public List<GenreInfo> AllGenres { get; set; } = new List<GenreInfo>();
        public List<MovieCategoryInfo> AllCategories { get; set; } = new List<MovieCategoryInfo>();
        public List<ContentDescriptorInfo> AllContentDescriptors { get; set; } = new List<ContentDescriptorInfo>();
        public List<AgeRatingInfo> AllAgeRatings { get; set; } = new List<AgeRatingInfo>();
        public List<LanguageInfo> AllLanguages { get; set; } = new List<LanguageInfo>();
    }
}
