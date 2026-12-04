using MatchCut.Api.Contracts;
using ModelEntities.MovieEntities;

namespace MatchCut.Api.Mapping
{
    public sealed class MovieMapper : IMovieMapper
    {
        public GenreDto ToDto(GenreInfo genre) => new GenreDto
        {
            Id = genre.GenreID,
            Name = genre.Name,
            Slug = genre.Slug,
        };

        public PlatformDto ToDto(MoviePlatformRow platform) => new PlatformDto
        {
            Id = platform.StreamingPlatformID,
            Name = platform.Name,
            Slug = platform.Slug,
            LogoUrl = platform.LogoUrl,
            BrandColorHex = platform.BrandColorHex,
            DeepLinkUrl = platform.DeepLinkUrl,
        };

        public CastMemberDto ToDto(MovieCastRow cast) => new CastMemberDto
        {
            Id = cast.CastMemberID,
            Name = cast.Name,
            Character = cast.CharacterName,
            PhotoUrl = cast.PhotoUrl,
        };

        public TrailerDto ToDto(MovieTrailerInfo trailer) => new TrailerDto
        {
            Id = trailer.MovieTrailerID,
            Title = trailer.Title,
            VideoUrl = trailer.VideoUrl,
            ThumbnailUrl = trailer.ThumbnailUrl,
        };

        public MovieSummaryDto ToSummary(MovieInfo movie) => new MovieSummaryDto
        {
            Id = movie.MovieID,
            Title = movie.Title,
            Slug = movie.Slug,
            PosterImageUrl = movie.PosterImageUrl,
            BackdropImageUrl = movie.BackdropImageUrl,
            ReleaseYear = movie.ReleaseDate?.Year,
            RuntimeMinutes = movie.RuntimeMinutes,
            VoteAverage = movie.VoteAverage,
            Genres = movie.Genres?.Select(ToDto).ToList() ?? new List<GenreDto>(),
            AvailableOn = movie.Platforms?.Select(p => p.Slug).Where(s => s != null).ToList() ?? new List<string>(),
        };

        public MovieDetailDto ToDetail(MovieInfo movie)
        {
            var summary = ToSummary(movie);
            return new MovieDetailDto
            {
                Id = summary.Id,
                Title = summary.Title,
                Slug = summary.Slug,
                PosterImageUrl = summary.PosterImageUrl,
                BackdropImageUrl = summary.BackdropImageUrl,
                ReleaseYear = summary.ReleaseYear,
                RuntimeMinutes = summary.RuntimeMinutes,
                VoteAverage = summary.VoteAverage,
                Genres = summary.Genres,
                AvailableOn = summary.AvailableOn,
                Overview = movie.Overview,
                Tagline = movie.Tagline,
                AgeRatingCode = movie.AgeRatingCode,
                LanguageName = movie.LanguageName,
                Cast = movie.Cast?.OrderBy(c => c.DisplayOrder).Select(ToDto).ToList() ?? new List<CastMemberDto>(),
                Platforms = movie.Platforms?.Select(ToDto).ToList() ?? new List<PlatformDto>(),
                ContentDescriptors = movie.ContentDescriptors?.Select(d => d.Slug).ToList() ?? new List<string>(),
                Trailers = movie.Trailers?.OrderBy(t => t.DisplayOrder).Select(ToDto).ToList() ?? new List<TrailerDto>(),
                GalleryImages = movie.Images?.OrderBy(i => i.DisplayOrder).Select(i => i.ImageUrl).ToList() ?? new List<string>(),
            };
        }
    }
}
