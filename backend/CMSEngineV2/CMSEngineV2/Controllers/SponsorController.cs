using CMSEngineV2.Controllers.Shared;
using CMSEngineV2.Repos;
using DapperCrud.Extension;
using LogicLayes.Services.Movies;
using LogicLayes.Services.Sponsors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModelEntities.CommonEntities;
using ModelEntities.SponsorEntities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMSEngineV2.Controllers
{
    [Authorize]
    public class SponsorController : BaseController
    {
        private readonly ISponsorService sponsorService;
        private readonly IMovieService movieService;

        public SponsorController(ICheckPermission checkPermission, ISponsorService sponsorService, IMovieService movieService)
            : base(checkPermission)
        {
            this.sponsorService = sponsorService;
            this.movieService = movieService;
        }

        [HttpGet]
        public async Task<IActionResult> SponsorList()
        {
            var list = await sponsorService.Sponsors.GetListAsync("Where IsDeleted=0 Order by DisplayOrder, Name", null);
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> AddSponsor(Guid id)
        {
            var sponsor = new SponsorInfo { IsActive = true };
            if (id != Guid.Empty) sponsor = await sponsorService.GetSponsorDetailsAsync(id);
            ViewBag.AllMovies = (await movieService.Movies.GetListAsync("Where IsDeleted=0 Order by Title", null)).ToList();
            return View(sponsor);
        }

        [HttpPost]
        public async Task<IActionResult> AddSponsor(SponsorInfo sponsor, Guid[] sponsoredMovieIds)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AllMovies = (await movieService.Movies.GetListAsync("Where IsDeleted=0 Order by Title", null)).ToList();
                return View(sponsor);
            }
            var logo = AdminUploadHelper.UploadIfPresent(Request, checkPermission, "logofile", "\\media\\sponsors", "sponsor_logo");
            if (logo != null) sponsor.LogoUrl = logo;
            await sponsorService.SaveSponsorAsync(sponsor, sponsoredMovieIds?.ToList());
            SetMessage("Sponsor saved successfully", true);
            return RedirectToAction("sponsorlist");
        }

        [HttpGet]
        public IActionResult DeleteSponsor()
        {
            ViewBag.Title = "Delete Sponsor";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSponsor([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete sponsor";
                return PartialView("_deleteunsuccess");
            }
            await sponsorService.SoftDeleteSponsorAsync(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Sponsor deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
    }
}
