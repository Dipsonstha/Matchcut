using MatchCut.Api.Contracts;
using ModelEntities.MovieEntities;

namespace MatchCut.Api.Mapping
{
    /// <summary>Translates LogicLayes/ModelEntities movie entities into the API's own
    /// wire contracts. Kept separate from the DTOs themselves (single responsibility -
    /// a DTO is a data shape, not a converter) and separate from the controllers
    /// (which should only orchestrate HTTP concerns, not know entity internals).</summary>
    public interface IMovieMapper
    {
        GenreDto ToDto(GenreInfo genre);
        PlatformDto ToDto(MoviePlatformRow platform);
        CastMemberDto ToDto(MovieCastRow cast);
        TrailerDto ToDto(MovieTrailerInfo trailer);
        MovieSummaryDto ToSummary(MovieInfo movie);
        MovieDetailDto ToDetail(MovieInfo movie);
    }
}
