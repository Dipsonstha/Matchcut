using CMSEngineV2.Controllers.Shared;
using CMSEngineV2.Repos;
using DapperCrud.Extension;
using LogicLayes.Services.Movies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModelEntities.CommonEntities;
using ModelEntities.MovieEntities;
using System;
using System.Threading.Tasks;

namespace CMSEngineV2.Controllers
{
    /// <summary>Admin CRUD for the MatchCut lookup/taxonomy tables: Genres, Languages,
    /// Age Ratings, Streaming Platforms, Movie Categories, Content Descriptors, Cast Members.
    /// Follows TravelController's one-controller-many-regions pattern since each entity here
    /// is a small, simple lookup (no paging needed - matches HeroBanners/Testimonials style).</summary>
    [Authorize]
    public class MovieCatalogController : BaseController
    {
        private readonly IMovieService movieService;

        public MovieCatalogController(ICheckPermission checkPermission, IMovieService movieService) : base(checkPermission)
        {
            this.movieService = movieService;
        }

        #region Genres
        [HttpGet]
        public async Task<IActionResult> GenreList()
        {
            var list = await movieService.Genres.GetListAsync("Where IsDeleted=0 Order by DisplayOrder, Name", null);
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> AddGenre(Guid id)
        {
            var genre = new GenreInfo { IsActive = true };
            if (id != Guid.Empty) genre = await movieService.Genres.GetAsync(id);
            return View(genre);
        }

        [HttpPost]
        public async Task<IActionResult> AddGenre(GenreInfo genre)
        {
            if (!ModelState.IsValid) return View(genre);
            await movieService.SaveGenreAsync(genre);
            SetMessage("Genre saved successfully", true);
            return RedirectToAction("genrelist");
        }

        [HttpGet]
        public IActionResult DeleteGenre()
        {
            ViewBag.Title = "Delete Genre";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteGenre([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete genre";
                return PartialView("_deleteunsuccess");
            }
            await movieService.Genres.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Genre deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region Languages
        [HttpGet]
        public async Task<IActionResult> LanguageList()
        {
            var list = await movieService.Languages.GetListAsync("Where IsDeleted=0 Order by Name", null);
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> AddLanguage(Guid id)
        {
            var language = new LanguageInfo { IsActive = true };
            if (id != Guid.Empty) language = await movieService.Languages.GetAsync(id);
            return View(language);
        }

        [HttpPost]
        public async Task<IActionResult> AddLanguage(LanguageInfo language)
        {
            if (!ModelState.IsValid) return View(language);
            await movieService.SaveLanguageAsync(language);
            SetMessage("Language saved successfully", true);
            return RedirectToAction("languagelist");
        }

        [HttpGet]
        public IActionResult DeleteLanguage()
        {
            ViewBag.Title = "Delete Language";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteLanguage([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete language";
                return PartialView("_deleteunsuccess");
            }
            await movieService.Languages.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Language deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region Age Ratings
        [HttpGet]
        public async Task<IActionResult> AgeRatingList()
        {
            var list = await movieService.AgeRatings.GetListAsync("Where IsDeleted=0 Order by DisplayOrder", null);
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> AddAgeRating(Guid id)
        {
            var ageRating = new AgeRatingInfo { IsActive = true };
            if (id != Guid.Empty) ageRating = await movieService.AgeRatings.GetAsync(id);
            return View(ageRating);
        }

        [HttpPost]
        public async Task<IActionResult> AddAgeRating(AgeRatingInfo ageRating)
        {
            if (!ModelState.IsValid) return View(ageRating);
            await movieService.SaveAgeRatingAsync(ageRating);
            SetMessage("Age rating saved successfully", true);
            return RedirectToAction("ageratinglist");
        }

        [HttpGet]
        public IActionResult DeleteAgeRating()
        {
            ViewBag.Title = "Delete Age Rating";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteAgeRating([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete age rating";
                return PartialView("_deleteunsuccess");
            }
            await movieService.AgeRatings.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Age rating deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region Streaming Platforms
        [HttpGet]
        public async Task<IActionResult> PlatformList()
        {
            var list = await movieService.Platforms.GetListAsync("Where IsDeleted=0 Order by DisplayOrder, Name", null);
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> AddPlatform(Guid id)
        {
            var platform = new StreamingPlatformInfo { IsActive = true };
            if (id != Guid.Empty) platform = await movieService.Platforms.GetAsync(id);
            return View(platform);
        }

        [HttpPost]
        public async Task<IActionResult> AddPlatform(StreamingPlatformInfo platform)
        {
            if (!ModelState.IsValid) return View(platform);
            var logo = AdminUploadHelper.UploadIfPresent(Request, checkPermission, "logofile", "\\media\\movies\\platforms", "platform_logo");
            if (logo != null) platform.LogoUrl = logo;
            await movieService.SavePlatformAsync(platform);
            SetMessage("Streaming platform saved successfully", true);
            return RedirectToAction("platformlist");
        }

        [HttpGet]
        public IActionResult DeletePlatform()
        {
            ViewBag.Title = "Delete Streaming Platform";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeletePlatform([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete streaming platform";
                return PartialView("_deleteunsuccess");
            }
            await movieService.Platforms.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Streaming platform deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region Movie Categories
        [HttpGet]
        public async Task<IActionResult> MovieCategoryList()
        {
            var list = await movieService.Categories.GetListAsync("Where IsDeleted=0 Order by DisplayOrder, Name", null);
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> AddMovieCategory(Guid id)
        {
            var category = new MovieCategoryInfo { IsActive = true };
            if (id != Guid.Empty) category = await movieService.Categories.GetAsync(id);
            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> AddMovieCategory(MovieCategoryInfo category)
        {
            if (!ModelState.IsValid) return View(category);
            await movieService.SaveCategoryAsync(category);
            SetMessage("Movie category saved successfully", true);
            return RedirectToAction("moviecategorylist");
        }

        [HttpGet]
        public IActionResult DeleteMovieCategory()
        {
            ViewBag.Title = "Delete Movie Category";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMovieCategory([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete movie category";
                return PartialView("_deleteunsuccess");
            }
            await movieService.Categories.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Movie category deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region Content Descriptors
        [HttpGet]
        public async Task<IActionResult> ContentDescriptorList()
        {
            var list = await movieService.ContentDescriptors.GetListAsync("Where IsDeleted=0 Order by Label", null);
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> AddContentDescriptor(Guid id)
        {
            var descriptor = new ContentDescriptorInfo { IsActive = true };
            if (id != Guid.Empty) descriptor = await movieService.ContentDescriptors.GetAsync(id);
            return View(descriptor);
        }

        [HttpPost]
        public async Task<IActionResult> AddContentDescriptor(ContentDescriptorInfo descriptor)
        {
            if (!ModelState.IsValid) return View(descriptor);
            await movieService.SaveContentDescriptorAsync(descriptor);
            SetMessage("Content descriptor saved successfully", true);
            return RedirectToAction("contentdescriptorlist");
        }

        [HttpGet]
        public IActionResult DeleteContentDescriptor()
        {
            ViewBag.Title = "Delete Content Descriptor";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteContentDescriptor([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete content descriptor";
                return PartialView("_deleteunsuccess");
            }
            await movieService.ContentDescriptors.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Content descriptor deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region Cast Members
        [HttpGet]
        public async Task<IActionResult> CastMemberList()
        {
            var list = await movieService.CastMembers.GetListAsync("Where IsDeleted=0 Order by Name", null);
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> AddCastMember(Guid id)
        {
            var castMember = new CastMemberInfo { IsActive = true };
            if (id != Guid.Empty) castMember = await movieService.CastMembers.GetAsync(id);
            return View(castMember);
        }

        [HttpPost]
        public async Task<IActionResult> AddCastMember(CastMemberInfo castMember)
        {
            if (!ModelState.IsValid) return View(castMember);
            var photo = AdminUploadHelper.UploadIfPresent(Request, checkPermission, "photofile", "\\media\\movies\\cast", "cast_photo");
            if (photo != null) castMember.PhotoUrl = photo;
            await movieService.SaveCastMemberAsync(castMember);
            SetMessage("Cast member saved successfully", true);
            return RedirectToAction("castmemberlist");
        }

        [HttpGet]
        public IActionResult DeleteCastMember()
        {
            ViewBag.Title = "Delete Cast Member";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCastMember([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete cast member";
                return PartialView("_deleteunsuccess");
            }
            await movieService.CastMembers.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Cast member deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion
    }
}
