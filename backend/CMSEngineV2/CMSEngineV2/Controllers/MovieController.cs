using CMSEngineV2.Controllers.Shared;
using CMSEngineV2.Repos;
using DapperCrud.Extension;
using LogicLayes.Services.Movies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModelEntities.CommonEntities;
using ModelEntities.MovieEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMSEngineV2.Controllers
{
    [Authorize]
    public class MovieController : BaseController
    {
        private readonly IMovieService movieService;

        public MovieController(ICheckPermission checkPermission, IMovieService movieService) : base(checkPermission)
        {
            this.movieService = movieService;
        }

        #region Movies
        [HttpGet]
        public async Task<IActionResult> MovieList(SummaryMovie summary)
        {
            summary.ListMovies = await movieService.GetMoviesPagedAsync(summary.Filter,
                string.IsNullOrWhiteSpace(summary.Filter.Tags) ? null : summary.Filter.Tags);
            summary.ListGenres = await movieService.Genres.GetListAsync("Where IsDeleted=0 Order by Name", null);
            return View(summary);
        }

        private async Task<MovieFormViewModel> BuildFormAsync(Guid id)
        {
            var form = new MovieFormViewModel();
            if (id != Guid.Empty)
            {
                var existing = await movieService.GetMovieDetailsAsync(id);
                if (existing != null)
                {
                    form.Movie = existing;
                    form.SelectedGenreIds = existing.Genres.Select(g => g.GenreID).ToList();
                    form.SelectedCategoryIds = existing.Categories.Select(c => c.MovieCategoryID).ToList();
                    form.SelectedContentDescriptorIds = existing.ContentDescriptors.Select(d => d.ContentDescriptorID).ToList();
                }
            }

            form.AllGenres = (await movieService.Genres.GetListAsync("Where IsDeleted=0 Order by DisplayOrder, Name", null)).ToList();
            form.AllCategories = (await movieService.Categories.GetListAsync("Where IsDeleted=0 Order by DisplayOrder, Name", null)).ToList();
            form.AllContentDescriptors = (await movieService.ContentDescriptors.GetListAsync("Where IsDeleted=0 Order by Label", null)).ToList();
            form.AllAgeRatings = (await movieService.AgeRatings.GetListAsync("Where IsDeleted=0 Order by DisplayOrder", null)).ToList();
            form.AllLanguages = (await movieService.Languages.GetListAsync("Where IsDeleted=0 Order by Name", null)).ToList();

            var allCast = (await movieService.CastMembers.GetListAsync("Where IsDeleted=0 Order by Name", null)).ToList();
            var existingCast = form.Movie.Cast.ToDictionary(c => c.CastMemberID);
            form.CastRows = allCast.Select(c => existingCast.TryGetValue(c.CastMemberID, out var row)
                ? new MovieCastRow { CastMemberID = c.CastMemberID, Name = c.Name, PhotoUrl = c.PhotoUrl, Assigned = true, CharacterName = row.CharacterName, DisplayOrder = row.DisplayOrder }
                : new MovieCastRow { CastMemberID = c.CastMemberID, Name = c.Name, PhotoUrl = c.PhotoUrl, Assigned = false }).ToList();

            var allPlatforms = (await movieService.Platforms.GetListAsync("Where IsDeleted=0 Order by DisplayOrder, Name", null)).ToList();
            var existingPlatforms = form.Movie.Platforms.ToDictionary(p => p.StreamingPlatformID);
            form.PlatformRows = allPlatforms.Select(p => existingPlatforms.TryGetValue(p.StreamingPlatformID, out var row)
                ? new MoviePlatformRow { StreamingPlatformID = p.StreamingPlatformID, Name = p.Name, LogoUrl = p.LogoUrl, BrandColorHex = p.BrandColorHex, Assigned = true, DeepLinkUrl = row.DeepLinkUrl }
                : new MoviePlatformRow { StreamingPlatformID = p.StreamingPlatformID, Name = p.Name, LogoUrl = p.LogoUrl, BrandColorHex = p.BrandColorHex, Assigned = false }).ToList();

            return form;
        }

        [HttpGet]
        public async Task<IActionResult> AddMovie(Guid id)
        {
            return View(await BuildFormAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> AddMovie(MovieFormViewModel form)
        {
            if (!ModelState.IsValid || form.Movie == null || string.IsNullOrWhiteSpace(form.Movie.Title))
            {
                var rebuilt = await BuildFormAsync(form.Movie?.MovieID ?? Guid.Empty);
                rebuilt.Movie = form.Movie ?? rebuilt.Movie;
                return View(rebuilt);
            }

            var poster = AdminUploadHelper.UploadIfPresent(Request, checkPermission, "posterimagefile", "\\media\\movies\\posters", "movie_poster");
            if (poster != null) form.Movie.PosterImageUrl = poster;
            var backdrop = AdminUploadHelper.UploadIfPresent(Request, checkPermission, "backdropimagefile", "\\media\\movies\\backdrops", "movie_backdrop");
            if (backdrop != null) form.Movie.BackdropImageUrl = backdrop;

            var cast = (form.CastRows ?? new List<MovieCastRow>()).Where(c => c.Assigned).ToList();
            var platforms = (form.PlatformRows ?? new List<MoviePlatformRow>()).Where(p => p.Assigned).ToList();

            var movieId = await movieService.SaveMovieAsync(
                form.Movie, form.SelectedGenreIds, form.SelectedCategoryIds, form.SelectedContentDescriptorIds, cast, platforms);

            SetMessage("Movie saved successfully", true);
            return RedirectToAction("addmovie", new { id = movieId });
        }

        [HttpGet]
        public IActionResult DeleteMovie()
        {
            ViewBag.Title = "Delete Movie";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMovie([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete movie";
                return PartialView("_deleteunsuccess");
            }
            await movieService.SoftDeleteMovieAsync(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Movie deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region Trailers
        [HttpGet]
        public async Task<IActionResult> TrailerList(Guid movieId)
        {
            var movie = await movieService.Movies.GetAsync(movieId);
            ViewBag.Movie = movie;
            var list = await movieService.Trailers.GetListAsync(
                "Where MovieID=@movieId AND IsDeleted=0 Order by DisplayOrder", new { movieId });
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> AddTrailer(Guid movieId, Guid id)
        {
            ViewBag.Movie = await movieService.Movies.GetAsync(movieId);
            var trailer = new MovieTrailerInfo { IsActive = true, MovieID = movieId };
            if (id != Guid.Empty) trailer = await movieService.Trailers.GetAsync(id);
            return View(trailer);
        }

        [HttpPost]
        public async Task<IActionResult> AddTrailer(MovieTrailerInfo trailer)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Movie = await movieService.Movies.GetAsync(trailer.MovieID);
                return View(trailer);
            }
            await movieService.SaveTrailerAsync(trailer);
            SetMessage("Trailer saved successfully", true);
            return RedirectToAction("trailerlist", new { movieId = trailer.MovieID });
        }

        [HttpGet]
        public IActionResult DeleteTrailer()
        {
            ViewBag.Title = "Delete Trailer";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTrailer([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete trailer";
                return PartialView("_deleteunsuccess");
            }
            await movieService.Trailers.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Trailer deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region Images
        [HttpGet]
        public async Task<IActionResult> ImageList(Guid movieId)
        {
            ViewBag.Movie = await movieService.Movies.GetAsync(movieId);
            var list = await movieService.Images.GetListAsync(
                "Where MovieID=@movieId AND IsDeleted=0 Order by ImageType, DisplayOrder", new { movieId });
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> AddImage(Guid movieId)
        {
            ViewBag.Movie = await movieService.Movies.GetAsync(movieId);
            return View(new MovieImageInfo { IsActive = true, MovieID = movieId, ImageType = MovieImageType.Gallery });
        }

        [HttpPost]
        public async Task<IActionResult> AddImage(MovieImageInfo image)
        {
            var uploaded = AdminUploadHelper.UploadIfPresent(Request, checkPermission, "imagefile", "\\media\\movies\\gallery", "movie_image");
            if (uploaded != null) image.ImageUrl = uploaded;
            if (string.IsNullOrWhiteSpace(image.ImageUrl))
            {
                ViewBag.Movie = await movieService.Movies.GetAsync(image.MovieID);
                SetMessage("Please choose an image to upload", false);
                return View(image);
            }
            await movieService.SaveImageAsync(image);
            SetMessage("Image saved successfully", true);
            return RedirectToAction("imagelist", new { movieId = image.MovieID });
        }

        [HttpGet]
        public IActionResult DeleteImage()
        {
            ViewBag.Title = "Delete Image";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteImage([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete image";
                return PartialView("_deleteunsuccess");
            }
            await movieService.Images.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Image deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion
    }
}
