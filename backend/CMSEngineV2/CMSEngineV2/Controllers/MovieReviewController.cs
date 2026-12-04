using CMSEngineV2.Repos;
using LogicLayes.Services.UserMovieData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModelEntities.CommonEntities;
using System;
using System.Threading.Tasks;

namespace CMSEngineV2.Controllers
{
    [Authorize]
    public class MovieReviewController : BaseController
    {
        private readonly IUserMovieDataService userMovieDataService;

        public MovieReviewController(ICheckPermission checkPermission, IUserMovieDataService userMovieDataService) : base(checkPermission)
        {
            this.userMovieDataService = userMovieDataService;
        }

        [HttpGet]
        public async Task<IActionResult> PendingReviewList()
        {
            var list = await userMovieDataService.GetPendingReviewsAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveReview(Guid reviewId)
        {
            await userMovieDataService.ApproveReviewAsync(reviewId, GetUserData().UserID);
            SetMessage("Review approved", true);
            return RedirectToAction("pendingreviewlist");
        }

        [HttpGet]
        public IActionResult DeleteReview()
        {
            ViewBag.Title = "Delete Review";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteReview([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete review";
                return PartialView("_deleteunsuccess");
            }
            await userMovieDataService.DeleteReviewAsync(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Review deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
    }
}
