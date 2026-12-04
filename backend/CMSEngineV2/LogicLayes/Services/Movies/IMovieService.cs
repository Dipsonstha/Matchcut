using DapperCrud.Data;
using ModelEntities.CommonEntities;
using ModelEntities.MovieEntities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LogicLayes.Services.Movies
{
    public interface IMovieService
    {
        CrudService<GenreInfo> Genres { get; }
        CrudService<LanguageInfo> Languages { get; }
        CrudService<AgeRatingInfo> AgeRatings { get; }
        CrudService<StreamingPlatformInfo> Platforms { get; }
        CrudService<MovieCategoryInfo> Categories { get; }
        CrudService<ContentDescriptorInfo> ContentDescriptors { get; }
        CrudService<CastMemberInfo> CastMembers { get; }
        CrudService<MovieInfo> Movies { get; }
        CrudService<MovieTrailerInfo> Trailers { get; }
        CrudService<MovieImageInfo> Images { get; }

        string Slugify(string value);

        Task SaveGenreAsync(GenreInfo genre);
        Task SaveLanguageAsync(LanguageInfo language);
        Task SaveAgeRatingAsync(AgeRatingInfo ageRating);
        Task SavePlatformAsync(StreamingPlatformInfo platform);
        Task SaveCategoryAsync(MovieCategoryInfo category);
        Task SaveContentDescriptorAsync(ContentDescriptorInfo descriptor);
        Task SaveCastMemberAsync(CastMemberInfo castMember);

        Task<Guid> SaveMovieAsync(
            MovieInfo movie,
            List<Guid> genreIds,
            List<Guid> categoryIds,
            List<Guid> contentDescriptorIds,
            List<MovieCastRow> cast,
            List<MoviePlatformRow> platforms);

        Task SaveTrailerAsync(MovieTrailerInfo trailer);
        Task SaveImageAsync(MovieImageInfo image);
        Task DeleteTrailerAsync(Guid movieTrailerId);
        Task DeleteImageAsync(Guid movieImageId);

        Task<MovieInfo> GetMovieDetailsAsync(Guid movieId);
        Task<MovieInfo> GetMovieDetailsBySlugAsync(string slug);
        Task<IEnumerable<MovieInfo>> GetMoviesPagedAsync(NewFilterInfo filter, string statusFilter = null);
        Task<int> GetMoviesCountAsync(NewFilterInfo filter, string statusFilter = null);
        Task<IEnumerable<MovieInfo>> GetFeaturedMoviesAsync(int take = 10);
        Task<IEnumerable<MovieInfo>> GetTrendingMoviesAsync(int take = 10);
        Task<IEnumerable<MovieInfo>> GetByGenreSlugAsync(string genreSlug, int row, int fetch);
        Task<IEnumerable<MovieInfo>> GetByIdsAsync(IEnumerable<Guid> movieIds);

        Task SoftDeleteMovieAsync(Guid movieId, Guid deletedBy);
    }
}
