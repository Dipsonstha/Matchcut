using LogicLayes.Services.Analytics;
using LogicLayes.Services.Movies;
using MatchCut.Api.Contracts;
using MatchCut.Api.Mapping;
using Microsoft.AspNetCore.Mvc;
using ModelEntities.CommonEntities;
using ModelEntities.MovieEntities;

namespace MatchCut.Api.Controllers
{
    /// <summary>Public, anonymous-friendly read API for the movie catalog. Backs the
    /// Next.js frontend's browse/search/detail screens with live CMS data.</summary>
    [Route("api/movies")]
    public class MoviesApiController : ApiControllerBase
    {
        private readonly IMovieService movieService;
        private readonly IAnalyticsService analyticsService;
        private readonly IMovieMapper mapper;

        public MoviesApiController(IMovieService movieService, IAnalyticsService analyticsService, IMovieMapper mapper)
        {
            this.movieService = movieService;
            this.analyticsService = analyticsService;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search, int page = 1, int pageSize = 20)
        {
            var filter = new NewFilterInfo { Search = search, Row = page < 1 ? 1 : page, Fetch = pageSize <= 0 ? 20 : pageSize };
            var movies = await movieService.GetMoviesPagedAsync(filter, MovieStatus.Published);
            var total = await movieService.GetMoviesCountAsync(filter, MovieStatus.Published);
            return Ok(ApiPagedResponse<MovieSummaryDto>.Ok(movies.Select(mapper.ToSummary), total, filter.Row, filter.Fetch));
        }

        [HttpGet("featured")]
        public async Task<IActionResult> Featured(int take = 10)
        {
            var movies = await movieService.GetFeaturedMoviesAsync(take);
            return ApiOk(movies.Select(mapper.ToSummary));
        }

        [HttpGet("trending")]
        public async Task<IActionResult> Trending(int take = 10)
        {
            var movies = await movieService.GetTrendingMoviesAsync(take);
            return ApiOk(movies.Select(mapper.ToSummary));
        }

        [HttpGet("by-genre/{genreSlug}")]
        public async Task<IActionResult> ByGenre(string genreSlug, int page = 1, int pageSize = 20)
        {
            var row = page < 1 ? 1 : page;
            var fetch = pageSize <= 0 ? 20 : pageSize;
            var movies = await movieService.GetByGenreSlugAsync(genreSlug, row, fetch);
            return ApiOk(movies.Select(mapper.ToSummary));
        }

        [HttpGet("by-ids")]
        public async Task<IActionResult> ByIds([FromQuery] string ids)
        {
            var movieIds = (ids ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => Guid.TryParse(s, out var id) ? id : (Guid?)null)
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .ToList();
            var movies = await movieService.GetByIdsAsync(movieIds);
            return ApiOk(movies.Select(mapper.ToSummary));
        }

        [HttpGet("{slug}")]
        public async Task<IActionResult> Details(string slug)
        {
            var movie = await movieService.GetMovieDetailsBySlugAsync(slug);
            if (movie == null || movie.Status != MovieStatus.Published)
                return ApiFail("Movie not found", 404);

            await analyticsService.LogEventAsync(AnalyticsEventType.MovieView, CurrentUserId, movie.MovieID);
            return ApiOk(mapper.ToDetail(movie));
        }
    }
}
