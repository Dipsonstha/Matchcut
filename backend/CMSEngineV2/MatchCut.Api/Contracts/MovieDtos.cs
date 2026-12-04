namespace MatchCut.Api.Contracts
{
    public class GenreDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
    }

    public class PlatformDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public string? BrandColorHex { get; set; }
        public string? DeepLinkUrl { get; set; }
    }

    public class CastMemberDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Character { get; set; }
        public string? PhotoUrl { get; set; }
    }

    public class MovieSummaryDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? PosterImageUrl { get; set; }
        public string? BackdropImageUrl { get; set; }
        public int? ReleaseYear { get; set; }
        public int? RuntimeMinutes { get; set; }
        public decimal VoteAverage { get; set; }
        public List<GenreDto> Genres { get; set; } = new();
        public List<string> AvailableOn { get; set; } = new();
    }

    public class MovieDetailDto : MovieSummaryDto
    {
        public string? Overview { get; set; }
        public string? Tagline { get; set; }
        public string? AgeRatingCode { get; set; }
        public string? LanguageName { get; set; }
        public List<CastMemberDto> Cast { get; set; } = new();
        public List<PlatformDto> Platforms { get; set; } = new();
        public List<string> ContentDescriptors { get; set; } = new();
        public List<TrailerDto> Trailers { get; set; } = new();
        public List<string> GalleryImages { get; set; } = new();
    }

    public class TrailerDto
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string VideoUrl { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
    }
}
