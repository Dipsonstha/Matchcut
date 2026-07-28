using CMSEngineV2.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CMSEngineV2.Controllers
{
    /// <summary>
    /// Minimal error endpoints. The public travel website lives in TravelSiteController;
    /// the old college frontend that used to live here has been removed.
    /// </summary>
    public class HomeController : Controller
    {
        [Route("/home/error")]
        public IActionResult Error()
        {
            return View("Error", new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        [Route("/home/pagenotfound")]
        public IActionResult PageNotFound()
        {
            Response.StatusCode = 404;
            return View("~/Views/TravelSite/NotFound.cshtml");
        }
    }
}
