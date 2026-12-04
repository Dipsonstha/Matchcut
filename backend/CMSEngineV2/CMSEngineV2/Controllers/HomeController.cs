using CMSEngineV2.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CMSEngineV2.Controllers
{
    /// <summary>
    /// Minimal error endpoints for the admin CMS. There is no public site anymore -
    /// this backend is admin-only, with the Next.js frontend and MatchCut.Api serving
    /// end users separately.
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
            return View("PageNotFound");
        }
    }
}
