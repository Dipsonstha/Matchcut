using DapperCrud.Data;
using EmailHelper.Helper;
using LogicLayes.BusinessController;
using LogicLayes.Services.Travel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ModelEntities.BlogEntities;
using ModelEntities.SystemManageModel;
using ModelEntities.TravelEntities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMSEngineV2.Controllers
{
    /// <summary>Public travel website. Deliberately independent of the admin BaseController pipeline.</summary>
    public class TravelSiteController : Controller
    {
        private readonly ITravelService travelService;
        private readonly IEmailHelper emailHelper;
        private readonly CrudService<Blog> blogService = new();
        private readonly CrudService<GalleryInfo> galleryService = new();
        private readonly CrudService<AppMembersInfo> memberService = new();

        public TravelSiteController(ITravelService travelService, IEmailHelper emailHelper)
        {
            this.travelService = travelService;
            this.emailHelper = emailHelper;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            ViewBag.SiteSettings = await travelService.GetSiteSettingsAsync();
            await next();
        }

        private void SetMeta(string title, string description, string keywords = null,
            string canonical = null, string ogImage = null, string ogType = "website")
        {
            ViewBag.TravelMeta = new TravelMeta
            {
                Title = title,
                Description = description,
                Keywords = keywords,
                CanonicalUrl = canonical,
                OgImage = string.IsNullOrWhiteSpace(ogImage) ? null : Img(ogImage),
                OgType = ogType
            };
        }

        private static string Img(string path) =>
            string.IsNullOrWhiteSpace(path) ? null : path.Replace('\\', '/');

        private static List<string> SplitGallery(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<string>();
            try
            {
                return (JsonConvert.DeserializeObject<List<string>>(json) ?? new List<string>())
                    .Select(Img).ToList();
            }
            catch { return new List<string>(); }
        }

        private async Task NotifyAdminAsync(string subject, string body)
        {
            // Best effort: never let a failed notification break a customer submission.
            try
            {
                var smtpList = await new AppSettingsBusinessController().GetAppSettingsNameListAsync();
                var smtpJson = smtpList.FirstOrDefault(x => x.SettingName.ToLower() == "smtp")?.Settings;
                if (string.IsNullOrWhiteSpace(smtpJson)) return;
                var smtp = JsonConvert.DeserializeObject<Smtp>(smtpJson);
                var provider = new SMTPAuthProvider
                {
                    SMTPServerAddress = smtp.SmtpServerAddress,
                    SMTPPort = int.Parse(smtp.SmtpPort),
                    SMTPUsesSSL = true,
                    SMTPUserName = smtp.Email,
                    SMTPPassword = smtp.Password,
                    Name = smtp.FullName ?? "Cheerful Holiday"
                };
                var settings = await travelService.GetSiteSettingsAsync();
                await emailHelper.SendEmailAsync(subject, provider.Name, provider.SMTPUserName,
                    settings.CompanyName, settings.Email, body, provider);
            }
            catch { /* notification is best-effort */ }
        }

        /* ---------------- Home ---------------- */
        [HttpGet]
        [Route("/")]
        public async Task<IActionResult> Home()
        {
            var vm = new TravelHomeViewModel { Settings = await travelService.GetSiteSettingsAsync() };
            vm.HeroBanners = (await travelService.HeroBanners.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 Order by DisplayOrder", null)).ToList();
            vm.FeaturedTours = (await travelService.GetPackagesWithDestinationAsync(
                "Where p.IsDeleted=0 AND p.IsActive=1 AND p.IsFeatured=1", null, "p.DisplayOrder, p.Name")).Take(6).ToList();
            vm.PopularDestinations = (await travelService.Destinations.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 Order by IsFeatured desc, DisplayOrder", null)).Take(6).ToList();
            vm.Testimonials = (await travelService.Testimonials.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 Order by IsFeatured desc, DisplayOrder", null)).Take(6).ToList();
            vm.GalleryPreview = (await galleryService.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 Order by AddedOn desc", null))
                .Take(8)
                .Select(g => new GalleryPreviewItem
                {
                    GalleryID = g.GalleryID,
                    GalleryName = g.GalleryName,
                    CoverImage = Img(g.CoverImage),
                    Image = Img(g.Image?.Split(',').FirstOrDefault()),
                    IsVideo = g.IsVideo
                }).ToList();
            vm.LatestBlogs = (await blogService.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 AND (IsDraft is null OR IsDraft=0) Order by PostedOn desc", null))
                .Take(3)
                .Select(b => new BlogPreviewItem
                {
                    BlogID = b.BlogID,
                    Title = b.Title,
                    Description = b.Description,
                    PageUrl = b.PageUrl,
                    SeoImage = Img(b.SeoImage),
                    PostedOn = b.PostedOn
                }).ToList();
            foreach (var d in vm.PopularDestinations) { d.HeroImage = Img(d.HeroImage); }
            foreach (var t in vm.FeaturedTours) { t.HeroImage = Img(t.HeroImage); }

            SetMeta(null, vm.Settings.AboutShort, "Nepal trekking, Everest, Annapurna, Himalaya tours, Cheerful Holiday");
            return View("Home", vm);
        }

        /* ---------------- Destinations ---------------- */
        [HttpGet]
        [Route("/destinations")]
        public async Task<IActionResult> Destinations()
        {
            var list = (await travelService.Destinations.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 Order by DisplayOrder, Name", null)).ToList();
            foreach (var d in list) d.HeroImage = Img(d.HeroImage);

            // package counts per destination
            var counts = (await travelService.GetPackagesWithDestinationAsync(
                "Where p.IsDeleted=0 AND p.IsActive=1", null, "p.Name"))
                .GroupBy(p => p.DestinationID).ToDictionary(g => g.Key, g => g.Count());
            foreach (var d in list)
                d.PackageCount = counts.TryGetValue(d.DestinationID, out var c) ? c : 0;

            SetMeta("Destinations", "Explore trekking regions and travel destinations across Nepal, Tibet and Bhutan with Cheerful Holiday.");
            return View(list);
        }

        [HttpGet]
        [Route("/destinations/{slug}")]
        public async Task<IActionResult> DestinationDetails(string slug)
        {
            var destination = await travelService.GetDestinationDetailsAsync(slug);
            if (destination == null || !destination.IsActive) return NotFoundPage();
            destination.HeroImage = Img(destination.HeroImage);
            destination.BannerImage = Img(destination.BannerImage);
            destination.GalleryImages = SplitGallery(destination.GalleryJson);

            var vm = new DestinationDetailViewModel { Destination = destination };
            vm.Packages = (await travelService.GetPackagesWithDestinationAsync(
                "Where p.IsDeleted=0 AND p.IsActive=1 AND p.DestinationID=@id",
                new { id = destination.DestinationID }, "p.DisplayOrder, p.Name")).ToList();
            foreach (var p in vm.Packages) p.HeroImage = Img(p.HeroImage);
            vm.Faqs = (await travelService.Faqs.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 AND DestinationID=@id Order by DisplayOrder",
                new { id = destination.DestinationID })).ToList();
            vm.Testimonials = (await travelService.Testimonials.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 Order by IsFeatured desc, DisplayOrder", null)).Take(3).ToList();

            SetMeta(
                string.IsNullOrWhiteSpace(destination.MetaTitle) ? destination.Name : destination.MetaTitle,
                string.IsNullOrWhiteSpace(destination.MetaDescription) ? destination.ShortDescription : destination.MetaDescription,
                destination.MetaKeywords, destination.CanonicalUrl,
                destination.OgImage ?? destination.HeroImage, "article");
            return View(vm);
        }

        /* ---------------- Tours ---------------- */
        [HttpGet]
        [Route("/tours")]
        public async Task<IActionResult> Tours(string destination = null, string difficulty = null)
        {
            var vm = new TravelSearchViewModel { DestinationSlug = destination, Difficulty = difficulty };
            vm.AllDestinations = (await travelService.Destinations.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 Order by Name", null)).ToList();
            vm.Results = (await travelService.GetPackagesWithDestinationAsync(
                @"Where p.IsDeleted=0 AND p.IsActive=1
                  AND (@dest is null OR d.Slug = @dest)
                  AND (@diff is null OR p.Difficulty = @diff)",
                new
                {
                    dest = string.IsNullOrWhiteSpace(destination) ? null : destination,
                    diff = string.IsNullOrWhiteSpace(difficulty) ? null : difficulty
                },
                "p.IsFeatured desc, p.DisplayOrder, p.Name")).ToList();
            foreach (var p in vm.Results) p.HeroImage = Img(p.HeroImage);

            SetMeta("Tour Packages", "Hand-crafted trekking and tour packages across the Himalayas — from classic Everest treks to cultural tours.");
            return View(vm);
        }

        [HttpGet]
        [Route("/tours/{slug}")]
        public async Task<IActionResult> TourDetails(string slug)
        {
            var package = await travelService.GetPackageDetailsAsync(slug);
            if (package == null || !package.IsActive) return NotFoundPage();
            package.HeroImage = Img(package.HeroImage);
            package.GalleryImages = SplitGallery(package.GalleryJson);
            foreach (var day in package.ItineraryDays)
                day.Images = SplitGallery(day.ImagesJson);

            var vm = new TourDetailViewModel { Package = package };
            vm.Destination = await travelService.Destinations.GetAsync(package.DestinationID);
            vm.Faqs = (await travelService.Faqs.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 AND DestinationID=@id Order by DisplayOrder",
                new { id = package.DestinationID })).ToList();
            vm.RelatedTours = (await travelService.GetPackagesWithDestinationAsync(
                "Where p.IsDeleted=0 AND p.IsActive=1 AND p.DestinationID=@id AND p.PackageID<>@pid",
                new { id = package.DestinationID, pid = package.PackageID }, "p.DisplayOrder")).Take(3).ToList();
            foreach (var p in vm.RelatedTours) p.HeroImage = Img(p.HeroImage);

            SetMeta(
                string.IsNullOrWhiteSpace(package.MetaTitle) ? package.Name : package.MetaTitle,
                string.IsNullOrWhiteSpace(package.MetaDescription) ? StripExcerpt(package.Overview) : package.MetaDescription,
                package.MetaKeywords, package.CanonicalUrl,
                package.OgImage ?? package.HeroImage, "article");
            return View(vm);
        }

        private static string StripExcerpt(string html)
        {
            if (string.IsNullOrWhiteSpace(html)) return null;
            var text = System.Text.RegularExpressions.Regex.Replace(html, "<.*?>", " ");
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ").Trim();
            return text.Length > 180 ? text[..177] + "..." : text;
        }

        /* ---------------- Gallery ---------------- */
        [HttpGet]
        [Route("/gallery")]
        public async Task<IActionResult> Gallery()
        {
            var albums = (await galleryService.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 Order by AddedOn desc", null)).ToList();
            foreach (var g in albums)
            {
                g.CoverImage = Img(g.CoverImage);
                g.Image = g.Image == null ? null : string.Join(",", g.Image.Split(',').Select(Img));
            }
            SetMeta("Gallery", "Moments from the mountains — photos and videos from our treks, tours and expeditions.");
            return View(albums);
        }

        /* ---------------- Blog ---------------- */
        [HttpGet]
        [Route("/blog")]
        public async Task<IActionResult> Blog()
        {
            var posts = (await blogService.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 AND (IsDraft is null OR IsDraft=0) Order by PostedOn desc", null))
                .Select(b => new BlogPreviewItem
                {
                    BlogID = b.BlogID,
                    Title = b.Title,
                    Description = b.Description,
                    PageUrl = b.PageUrl,
                    SeoImage = Img(b.SeoImage),
                    Keyword = b.Keyword,
                    PostedOn = b.PostedOn
                }).ToList();
            SetMeta("Travel Stories", "Trip reports, trekking guides and travel inspiration from the Cheerful Holiday team.");
            return View(posts);
        }

        [HttpGet]
        [Route("/blog/{slug}")]
        public async Task<IActionResult> BlogDetails(string slug)
        {
            var post = await blogService.GetAsync(
                "Where IsDeleted=0 AND PageUrl=@slug", new { slug });
            if (post == null) return NotFoundPage();
            var vm = new BlogPreviewItem
            {
                BlogID = post.BlogID,
                Title = post.Title,
                Description = post.Description,
                PageUrl = post.PageUrl,
                SeoImage = Img(post.SeoImage),
                Keyword = post.Keyword,
                Content = post.Content,
                PostedOn = post.PostedOn
            };
            var recent = (await blogService.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 AND PageUrl<>@slug Order by PostedOn desc", new { slug }))
                .Take(3)
                .Select(b => new BlogPreviewItem { Title = b.Title, PageUrl = b.PageUrl, SeoImage = Img(b.SeoImage), PostedOn = b.PostedOn })
                .ToList();
            ViewBag.RecentPosts = recent;
            SetMeta(post.Title, post.Description, post.Keyword, null, post.SeoImage, "article");
            return View(vm);
        }

        /* ---------------- About / Testimonials ---------------- */
        [HttpGet]
        [Route("/about")]
        public async Task<IActionResult> About()
        {
            var team = (await memberService.GetListAsync(
                "Where IsDeleted=0 Order by OrderPeople", null)).ToList();
            foreach (var m in team) m.Photo = Img(m.Photo);
            ViewBag.Team = team;
            ViewBag.Testimonials = (await travelService.Testimonials.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 Order by IsFeatured desc, DisplayOrder", null)).Take(3).ToList();
            SetMeta("About Us", "Cheerful Holiday has been guiding travellers through the Himalayas since 2002 — meet the team behind the journeys.");
            return View();
        }

        [HttpGet]
        [Route("/testimonials")]
        public async Task<IActionResult> Testimonials()
        {
            var list = (await travelService.Testimonials.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 Order by IsFeatured desc, DisplayOrder, AddedOn desc", null)).ToList();
            foreach (var t in list) t.Photo = Img(t.Photo);
            SetMeta("Testimonials", "What our travellers say about their journeys with Cheerful Holiday.");
            return View(list);
        }

        /* ---------------- Travel info / FAQ ---------------- */
        [HttpGet]
        [Route("/travel-info")]
        public async Task<IActionResult> TravelInfo()
        {
            var list = (await travelService.TravelInfos.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 Order by DisplayOrder", null)).ToList();
            SetMeta("Travel Information", "Visa, weather, packing lists, permits, insurance and everything else you need to plan your Himalayan journey.");
            return View(list);
        }

        [HttpGet]
        [Route("/travel-info/{slug}")]
        public async Task<IActionResult> TravelInfoDetails(string slug)
        {
            var info = await travelService.TravelInfos.GetAsync(
                "Where IsDeleted=0 AND IsActive=1 AND Slug=@slug", new { slug });
            if (info == null) return NotFoundPage();
            SetMeta(
                string.IsNullOrWhiteSpace(info.MetaTitle) ? info.Title : info.MetaTitle,
                string.IsNullOrWhiteSpace(info.MetaDescription) ? info.Summary : info.MetaDescription,
                info.MetaKeywords, null, null, "article");
            return View(info);
        }

        [HttpGet]
        [Route("/faq")]
        public async Task<IActionResult> Faq()
        {
            var faqs = (await travelService.GetFaqsWithDestinationAsync(
                "Where f.IsDeleted=0 AND f.IsActive=1")).ToList();
            SetMeta("Frequently Asked Questions", "Answers to common questions about trekking, tours, bookings and travel with Cheerful Holiday.");
            return View(faqs);
        }

        /* ---------------- Contact ---------------- */
        [HttpGet]
        [Route("/contact")]
        public async Task<IActionResult> Contact()
        {
            SetMeta("Contact Us", "Reach the Cheerful Holiday team in Kathmandu or Hong Kong — we reply within 24 hours.");
            return View(new TravelInquiryInfo());
        }

        [HttpPost]
        [Route("/contact")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(TravelInquiryInfo inquiry)
        {
            SetMeta("Contact Us", null);
            if (!ModelState.IsValid) return View(inquiry);
            inquiry.InquiryType = "General";
            inquiry.Status = "New";
            inquiry.IsActive = true;
            inquiry.AutoFillPublic();
            await travelService.Inquiries.InsertGuidAsync(inquiry);
            await NotifyAdminAsync($"New website inquiry from {inquiry.FullName}",
                $"<p><strong>{inquiry.FullName}</strong> ({inquiry.Email}, {inquiry.Phone}) sent a message:</p><p>{inquiry.Message}</p>");
            TempData["FormOk"] = "Thank you! Your message has been received — we will get back to you within 24 hours.";
            return RedirectToAction("Contact");
        }

        /* ---------------- Inquiry (destination / package) ---------------- */
        [HttpPost]
        [Route("/inquiry")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Inquiry(TravelInquiryInfo inquiry, string returnUrl)
        {
            if (string.IsNullOrWhiteSpace(inquiry.FullName) || string.IsNullOrWhiteSpace(inquiry.Email))
            {
                TempData["FormErr"] = "Please provide your name and email so we can reach you.";
                return LocalRedirect(string.IsNullOrWhiteSpace(returnUrl) ? "/contact" : returnUrl);
            }
            if (inquiry.DestinationID == Guid.Empty) inquiry.DestinationID = null;
            if (inquiry.PackageID == Guid.Empty) inquiry.PackageID = null;
            inquiry.InquiryType = inquiry.PackageID != null ? "Package" : inquiry.DestinationID != null ? "Destination" : "General";
            inquiry.Status = "New";
            inquiry.IsActive = true;
            inquiry.AutoFillPublic();
            await travelService.Inquiries.InsertGuidAsync(inquiry);
            await NotifyAdminAsync($"New {inquiry.InquiryType.ToLower()} inquiry from {inquiry.FullName}",
                $"<p><strong>{inquiry.FullName}</strong> ({inquiry.Email}, {inquiry.Phone}) asked:</p><p>{inquiry.Message}</p>");
            TempData["FormOk"] = "Thank you! Your inquiry has been sent — our travel experts will reply within 24 hours.";
            return LocalRedirect(string.IsNullOrWhiteSpace(returnUrl) ? "/contact" : returnUrl);
        }

        /* ---------------- Booking ---------------- */
        [HttpGet]
        [Route("/booking/{slug}")]
        public async Task<IActionResult> Booking(string slug)
        {
            var package = await travelService.GetPackageDetailsAsync(slug);
            if (package == null || !package.IsActive) return NotFoundPage();
            package.HeroImage = Img(package.HeroImage);
            SetMeta("Book: " + package.Name, "Reserve your spot on " + package.Name + " with Cheerful Holiday.");
            return View(new BookingPageViewModel { Package = package });
        }

        [HttpPost]
        [Route("/booking/{slug}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Booking(string slug, TourBookingInfo booking)
        {
            var package = await travelService.GetPackageDetailsAsync(slug);
            if (package == null) return NotFoundPage();
            package.HeroImage = Img(package.HeroImage);
            SetMeta("Book: " + package.Name, null);

            ModelState.Remove(nameof(TourBookingInfo.PackageID));
            ModelState.Remove(nameof(TourBookingInfo.BookingRef));
            if (!ModelState.IsValid)
                return View(new BookingPageViewModel { Package = package, Booking = booking });

            booking.PackageID = package.PackageID;
            booking.AutoFillPublic();
            var saved = await travelService.CreateBookingAsync(booking);
            await NotifyAdminAsync($"New booking {saved.BookingRef} — {package.Name}",
                $"<p><strong>{booking.FullName}</strong> ({booking.Email}, {booking.Phone}) booked <strong>{package.Name}</strong> for {booking.Travelers} traveller(s) on {booking.TravelDate:dd MMM yyyy}.</p><p>Requests: {booking.SpecialRequests}</p>");
            return RedirectToAction("BookingConfirmed", new { reference = saved.BookingRef });
        }

        [HttpGet]
        [Route("/booking-confirmed/{reference}")]
        public async Task<IActionResult> BookingConfirmed(string reference)
        {
            var booking = (await travelService.GetBookingsWithPackageAsync(
                "Where b.BookingRef=@reference", new { reference })).FirstOrDefault();
            if (booking == null) return NotFoundPage();
            SetMeta("Booking Received", null);
            return View(booking);
        }

        /* ---------------- Search ---------------- */
        [HttpGet]
        [Route("/search")]
        public async Task<IActionResult> Search(string q = null, string destination = null, string difficulty = null)
        {
            var vm = new TravelSearchViewModel { Query = q, DestinationSlug = destination, Difficulty = difficulty };
            vm.AllDestinations = (await travelService.Destinations.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 Order by Name", null)).ToList();
            vm.Results = (await travelService.GetPackagesWithDestinationAsync(
                @"Where p.IsDeleted=0 AND p.IsActive=1
                  AND (@q is null OR p.Name like @q OR d.Name like @q OR d.Country like @q)
                  AND (@dest is null OR d.Slug = @dest)
                  AND (@diff is null OR p.Difficulty = @diff)",
                new
                {
                    q = string.IsNullOrWhiteSpace(q) ? null : "%" + q + "%",
                    dest = string.IsNullOrWhiteSpace(destination) ? null : destination,
                    diff = string.IsNullOrWhiteSpace(difficulty) ? null : difficulty
                },
                "p.IsFeatured desc, p.Name")).ToList();
            foreach (var p in vm.Results) p.HeroImage = Img(p.HeroImage);
            SetMeta("Search", "Find your next adventure.");
            return View(vm);
        }

        /* ---------------- Newsletter ---------------- */
        [HttpPost]
        [Route("/newsletter/subscribe")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Subscribe(string email, string returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(email) && email.Contains('@'))
            {
                var existing = await travelService.Subscribers.GetAsync(
                    "Where Email=@ademail AND IsDeleted=0", new { ademail = email.Trim() });
                if (existing == null)
                {
                    var sub = new NewsletterSubscriberInfo { Email = email.Trim(), IsActive = true };
                    sub.AutoFillPublic();
                    await travelService.Subscribers.InsertGuidAsync(sub);
                }
                TempData["FormOk"] = "You're subscribed! Watch your inbox for Himalayan travel inspiration.";
            }
            else
            {
                TempData["FormErr"] = "Please enter a valid email address.";
            }
            return LocalRedirect(string.IsNullOrWhiteSpace(returnUrl) ? "/" : returnUrl);
        }

        /* ---------------- Static / misc ---------------- */
        [HttpGet]
        [Route("/privacy-policy")]
        public IActionResult Privacy()
        {
            SetMeta("Privacy Policy", "How Cheerful Holiday collects, uses and protects your personal information.");
            return View();
        }

        [HttpGet]
        [Route("/terms")]
        public IActionResult Terms()
        {
            SetMeta("Terms & Conditions", "Booking terms and conditions for travelling with Cheerful Holiday.");
            return View();
        }

        [HttpGet]
        [Route("/notfound")]
        public IActionResult PageNotFound()
        {
            SetMeta("Page Not Found", null);
            Response.StatusCode = 404;
            return View("NotFound");
        }

        private IActionResult NotFoundPage()
        {
            SetMeta("Page Not Found", null);
            Response.StatusCode = 404;
            return View("NotFound");
        }
    }

    internal static class PublicAutoFill
    {
        /// <summary>Stamp audit fields for anonymous submissions (no logged-in user context).</summary>
        public static void AutoFillPublic(this ModelEntities.CommonEntities.CrudCommonInfo entity)
        {
            entity.AddedOn = DateTime.Now;
            entity.AddedBy = Guid.Empty;
        }
    }
}
