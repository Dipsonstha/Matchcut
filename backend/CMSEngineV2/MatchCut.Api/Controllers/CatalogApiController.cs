using LogicLayes.Services.Movies;
using Microsoft.AspNetCore.Mvc;

namespace MatchCut.Api.Controllers
{
    /// <summary>Public read API for the movie taxonomy/lookup tables (genres, languages,
    /// age ratings, streaming platforms) - powers filter chips/dropdowns on the frontend.</summary>
    [Route("api/catalog")]
    public class CatalogApiController : ApiControllerBase
    {
        private readonly IMovieService movieService;

        public CatalogApiController(IMovieService movieService)
        {
            this.movieService = movieService;
        }

        [HttpGet("genres")]
        public async Task<IActionResult> Genres()
        {
            var genres = await movieService.Genres.GetListAsync("Where IsDeleted=0 AND IsActive=1 Order by DisplayOrder, Name", null);
            return ApiOk(genres.Select(g => new { id = g.GenreID, name = g.Name, slug = g.Slug }));
        }

        [HttpGet("languages")]
        public async Task<IActionResult> Languages()
        {
            var languages = await movieService.Languages.GetListAsync("Where IsDeleted=0 AND IsActive=1 Order by Name", null);
            return ApiOk(languages.Select(l => new { id = l.LanguageID, name = l.Name, code = l.Code }));
        }

        [HttpGet("age-ratings")]
        public async Task<IActionResult> AgeRatings()
        {
            var ratings = await movieService.AgeRatings.GetListAsync("Where IsDeleted=0 AND IsActive=1 Order by DisplayOrder", null);
            return ApiOk(ratings.Select(r => new { id = r.AgeRatingID, code = r.Code, description = r.Description, minAge = r.MinAge }));
        }

        [HttpGet("platforms")]
        public async Task<IActionResult> Platforms()
        {
            var platforms = await movieService.Platforms.GetListAsync("Where IsDeleted=0 AND IsActive=1 Order by DisplayOrder, Name", null);
            return ApiOk(platforms.Select(p => new
            {
                id = p.StreamingPlatformID,
                name = p.Name,
                slug = p.Slug,
                logoUrl = p.LogoUrl,
                brandColorHex = p.BrandColorHex,
            }));
        }

        [HttpGet("content-descriptors")]
        public async Task<IActionResult> ContentDescriptors()
        {
            var descriptors = await movieService.ContentDescriptors.GetListAsync("Where IsDeleted=0 AND IsActive=1 Order by Label", null);
            return ApiOk(descriptors.Select(d => new { id = d.ContentDescriptorID, label = d.Label, slug = d.Slug }));
        }
    }
}
