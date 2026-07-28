using CMSEngineV2.Repos;
using CommonServices.DataHandling;
using DapperCrud.Extension;
using LogicLayes.Services.Travel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ModelEntities.CommonEntities;
using ModelEntities.TravelEntities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMSEngineV2.Controllers
{
    [Authorize]
    public class TravelController : BaseController
    {
        private readonly ITravelService travelService;

        public TravelController(ICheckPermission checkPermission,
            ITravelService travelService) : base(checkPermission)
        {
            this.travelService = travelService;
        }

        private string UploadIfPresent(string formFileName, string folder, string prefix)
        {
            var file = Request.Form.Files.FirstOrDefault(x => x.Name == formFileName);
            if (file == null) return null;
            return new FileUploadController(checkPermission).SingleUploadimage(folder, prefix, file);
        }

        private List<string> UploadGalleryFiles(string formFileName, string folder, string prefix)
        {
            var uploader = new FileUploadController(checkPermission);
            return Request.Form.Files
                .Where(x => x.Name == formFileName)
                .Select(f => uploader.SingleUploadimage(folder, prefix, f))
                .Where(p => !string.IsNullOrEmpty(p))
                .ToList();
        }

        private static List<string> MergeGallery(string existingJson, string removedCsv, List<string> added)
        {
            var images = string.IsNullOrWhiteSpace(existingJson)
                ? new List<string>()
                : (JsonConvert.DeserializeObject<List<string>>(existingJson) ?? new List<string>());
            if (!string.IsNullOrWhiteSpace(removedCsv))
            {
                var removed = removedCsv.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim());
                images = images.Where(i => !removed.Contains(i)).ToList();
            }
            images.AddRange(added);
            return images;
        }

        #region Hero Banners
        [HttpGet]
        public async Task<IActionResult> HeroBannerList()
        {
            var list = await travelService.HeroBanners.GetListAsync(
                "Where IsDeleted=0 Order by DisplayOrder", null);
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> AddHeroBanner(Guid id)
        {
            var banner = new HeroBannerInfo { IsActive = true };
            if (id != Guid.Empty)
                banner = await travelService.HeroBanners.GetAsync(id);
            return View(banner);
        }

        [HttpPost]
        public async Task<IActionResult> AddHeroBanner(HeroBannerInfo banner)
        {
            if (!ModelState.IsValid) return View(banner);
            var image = UploadIfPresent("backgroundimagefile", "\\media\\travel\\banners", "hero_banner");
            if (image != null) banner.BackgroundImage = image;
            await travelService.SaveHeroBannerAsync(banner);
            SetMessage("Hero banner saved successfully", true);
            return RedirectToAction("herobannerlist");
        }

        [HttpGet]
        public IActionResult DeleteHeroBanner()
        {
            ViewBag.Title = "Delete Hero Banner";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteHeroBanner([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete hero banner";
                return PartialView("_deleteunsuccess");
            }
            ViewBag.Title = "Delete Hero Banner";
            await travelService.HeroBanners.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Hero banner deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region Destinations
        [HttpGet]
        public async Task<IActionResult> DestinationList(SummaryDestination summary)
        {
            summary.ListDestinations = await travelService.Destinations.GetListPagedAsync(
                summary.Filter.Row, summary.Filter.Fetch,
                "Where IsDeleted=0 AND (@search is null OR Name like @search OR Country like @search)",
                "DisplayOrder, Name",
                new { search = string.IsNullOrWhiteSpace(summary.Filter.Search) ? null : "%" + summary.Filter.Search + "%" });
            return View(summary);
        }

        [HttpGet]
        public async Task<IActionResult> AddDestination(Guid id)
        {
            var destination = new TravelDestinationInfo { IsActive = true };
            if (id != Guid.Empty)
            {
                destination = await travelService.Destinations.GetAsync(id);
                if (destination != null && !string.IsNullOrWhiteSpace(destination.GalleryJson))
                    destination.GalleryImages = JsonConvert.DeserializeObject<List<string>>(destination.GalleryJson);
            }
            return View(destination);
        }

        [HttpPost]
        public async Task<IActionResult> AddDestination(TravelDestinationInfo destination, string removedgalleryimages)
        {
            if (!ModelState.IsValid)
            {
                if (!string.IsNullOrWhiteSpace(destination.GalleryJson))
                    destination.GalleryImages = JsonConvert.DeserializeObject<List<string>>(destination.GalleryJson);
                return View(destination);
            }
            var hero = UploadIfPresent("heroimagefile", "\\media\\travel\\destinations", "destination_hero");
            if (hero != null) destination.HeroImage = hero;
            var bannerimg = UploadIfPresent("bannerimagefile", "\\media\\travel\\destinations", "destination_banner");
            if (bannerimg != null) destination.BannerImage = bannerimg;
            var og = UploadIfPresent("ogimagefile", "\\media\\travel\\destinations", "destination_og");
            if (og != null) destination.OgImage = og;

            var added = UploadGalleryFiles("galleryfiles", "\\media\\travel\\destinations\\gallery", "destination_gallery");
            destination.GalleryJson = JsonConvert.SerializeObject(
                MergeGallery(destination.GalleryJson, removedgalleryimages, added));

            await travelService.SaveDestinationAsync(destination);
            SetMessage("Destination saved successfully", true);
            return RedirectToAction("destinationlist");
        }

        [HttpGet]
        public IActionResult DeleteDestination()
        {
            ViewBag.Title = "Delete Destination";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteDestination([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete destination";
                return PartialView("_deleteunsuccess");
            }
            ViewBag.Title = "Delete Destination";
            await travelService.Destinations.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Destination deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region Tour Packages
        [HttpGet]
        public async Task<IActionResult> PackageList(SummaryTourPackage summary)
        {
            summary.ListPackages = await travelService.GetPackagesWithDestinationAsync(
                @"Where p.IsDeleted=0 AND (@search is null OR p.Name like @search OR d.Name like @search)
                  AND (@destinationId is null OR p.DestinationID = @destinationId)",
                new
                {
                    search = string.IsNullOrWhiteSpace(summary.Filter.Search) ? null : "%" + summary.Filter.Search + "%",
                    destinationId = summary.Filter.FilterGuidID == Guid.Empty ? (Guid?)null : summary.Filter.FilterGuidID
                },
                "p.DisplayOrder, p.Name");
            summary.ListDestinations = await travelService.Destinations.GetListAsync(
                "Where IsDeleted=0 Order by Name", null);
            return View(summary);
        }

        [HttpGet]
        public async Task<IActionResult> AddPackage(Guid id)
        {
            var package = new TourPackageInfo { IsActive = true };
            if (id != Guid.Empty)
            {
                package = await travelService.Packages.GetAsync(id);
                if (package != null && !string.IsNullOrWhiteSpace(package.GalleryJson))
                    package.GalleryImages = JsonConvert.DeserializeObject<List<string>>(package.GalleryJson);
            }
            ViewBag.Destinations = await travelService.Destinations.GetListAsync(
                "Where IsDeleted=0 Order by Name", null);
            return View(package);
        }

        [HttpPost]
        public async Task<IActionResult> AddPackage(TourPackageInfo package, string removedgalleryimages)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Destinations = await travelService.Destinations.GetListAsync(
                    "Where IsDeleted=0 Order by Name", null);
                if (!string.IsNullOrWhiteSpace(package.GalleryJson))
                    package.GalleryImages = JsonConvert.DeserializeObject<List<string>>(package.GalleryJson);
                return View(package);
            }
            var hero = UploadIfPresent("heroimagefile", "\\media\\travel\\packages", "package_hero");
            if (hero != null) package.HeroImage = hero;
            var og = UploadIfPresent("ogimagefile", "\\media\\travel\\packages", "package_og");
            if (og != null) package.OgImage = og;

            var added = UploadGalleryFiles("galleryfiles", "\\media\\travel\\packages\\gallery", "package_gallery");
            package.GalleryJson = JsonConvert.SerializeObject(
                MergeGallery(package.GalleryJson, removedgalleryimages, added));

            var isNew = package.PackageID == Guid.Empty;
            await travelService.SavePackageAsync(package);
            SetMessage("Tour package saved successfully", true);
            if (isNew)
            {
                var saved = await travelService.Packages.GetAsync("Where Slug=@slug AND IsDeleted=0", new { slug = package.Slug });
                if (saved != null)
                    return RedirectToAction("itinerarybuilder", new { id = saved.PackageID });
            }
            return RedirectToAction("packagelist");
        }

        [HttpGet]
        public IActionResult DeletePackage()
        {
            ViewBag.Title = "Delete Tour Package";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeletePackage([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete tour package";
                return PartialView("_deleteunsuccess");
            }
            ViewBag.Title = "Delete Tour Package";
            await travelService.Packages.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Tour package deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region Itinerary Builder
        [HttpGet]
        public async Task<IActionResult> ItineraryBuilder(Guid id)
        {
            var package = await travelService.Packages.GetAsync(id);
            if (package == null)
            {
                SetMessage("Tour package not found", false);
                return RedirectToAction("packagelist");
            }
            package.ItineraryDays = await travelService.GetItineraryAsync(id);
            foreach (var day in package.ItineraryDays.Where(d => !string.IsNullOrWhiteSpace(d.ImagesJson)))
                day.Images = JsonConvert.DeserializeObject<List<string>>(day.ImagesJson);
            return View(package);
        }

        [HttpPost]
        public async Task<IActionResult> SaveItinerary(Guid packageId, string itineraryjson)
        {
            if (packageId == Guid.Empty || string.IsNullOrWhiteSpace(itineraryjson))
            {
                SetMessage("Nothing to save", false);
                return RedirectToAction("packagelist");
            }
            var days = JsonConvert.DeserializeObject<List<ItineraryDayInfo>>(itineraryjson)
                       ?? new List<ItineraryDayInfo>();

            // Any freshly uploaded day images arrive as files named dayimage_{index}.
            var uploader = new FileUploadController(checkPermission);
            for (var i = 0; i < days.Count; i++)
            {
                var images = string.IsNullOrWhiteSpace(days[i].ImagesJson)
                    ? new List<string>()
                    : (JsonConvert.DeserializeObject<List<string>>(days[i].ImagesJson) ?? new List<string>());
                foreach (var file in Request.Form.Files.Where(f => f.Name == $"dayimage_{i}"))
                {
                    var path = uploader.SingleUploadimage("\\media\\travel\\itinerary", "itinerary_day", file);
                    if (!string.IsNullOrEmpty(path)) images.Add(path);
                }
                days[i].ImagesJson = JsonConvert.SerializeObject(images);
            }

            await travelService.SaveItineraryAsync(packageId, days);
            SetMessage("Itinerary saved successfully", true);
            return RedirectToAction("itinerarybuilder", new { id = packageId });
        }
        #endregion

        #region Testimonials
        [HttpGet]
        public async Task<IActionResult> TestimonialList()
        {
            var list = await travelService.Testimonials.GetListAsync(
                "Where IsDeleted=0 Order by DisplayOrder, AddedOn desc", null);
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> AddTestimonial(Guid id)
        {
            var testimonial = new TestimonialInfo { IsActive = true };
            if (id != Guid.Empty)
                testimonial = await travelService.Testimonials.GetAsync(id);
            return View(testimonial);
        }

        [HttpPost]
        public async Task<IActionResult> AddTestimonial(TestimonialInfo testimonial)
        {
            if (!ModelState.IsValid) return View(testimonial);
            var photo = UploadIfPresent("photofile", "\\media\\travel\\testimonials", "testimonial");
            if (photo != null) testimonial.Photo = photo;
            await travelService.SaveTestimonialAsync(testimonial);
            SetMessage("Testimonial saved successfully", true);
            return RedirectToAction("testimoniallist");
        }

        [HttpGet]
        public IActionResult DeleteTestimonial()
        {
            ViewBag.Title = "Delete Testimonial";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTestimonial([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete testimonial";
                return PartialView("_deleteunsuccess");
            }
            ViewBag.Title = "Delete Testimonial";
            await travelService.Testimonials.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Testimonial deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region Travel Information
        [HttpGet]
        public async Task<IActionResult> TravelInfoList()
        {
            var list = await travelService.TravelInfos.GetListAsync(
                "Where IsDeleted=0 Order by Category, DisplayOrder", null);
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> AddTravelInfo(Guid id)
        {
            var info = new TravelInformationInfo { IsActive = true };
            if (id != Guid.Empty)
                info = await travelService.TravelInfos.GetAsync(id);
            return View(info);
        }

        [HttpPost]
        public async Task<IActionResult> AddTravelInfo(TravelInformationInfo info)
        {
            if (!ModelState.IsValid) return View(info);
            await travelService.SaveTravelInfoAsync(info);
            SetMessage("Travel information saved successfully", true);
            return RedirectToAction("travelinfolist");
        }

        [HttpGet]
        public IActionResult DeleteTravelInfo()
        {
            ViewBag.Title = "Delete Travel Information";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTravelInfo([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete travel information";
                return PartialView("_deleteunsuccess");
            }
            ViewBag.Title = "Delete Travel Information";
            await travelService.TravelInfos.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Travel information deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region FAQs
        [HttpGet]
        public async Task<IActionResult> FaqList()
        {
            var list = await travelService.GetFaqsWithDestinationAsync("Where f.IsDeleted=0");
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> AddFaq(Guid id)
        {
            var faq = new TravelFaqInfo { IsActive = true };
            if (id != Guid.Empty)
                faq = await travelService.Faqs.GetAsync(id);
            ViewBag.Destinations = await travelService.Destinations.GetListAsync(
                "Where IsDeleted=0 Order by Name", null);
            return View(faq);
        }

        [HttpPost]
        public async Task<IActionResult> AddFaq(TravelFaqInfo faq)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Destinations = await travelService.Destinations.GetListAsync(
                    "Where IsDeleted=0 Order by Name", null);
                return View(faq);
            }
            if (faq.DestinationID == Guid.Empty) faq.DestinationID = null;
            await travelService.SaveFaqAsync(faq);
            SetMessage("FAQ saved successfully", true);
            return RedirectToAction("faqlist");
        }

        [HttpGet]
        public IActionResult DeleteFaq()
        {
            ViewBag.Title = "Delete FAQ";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteFaq([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete FAQ";
                return PartialView("_deleteunsuccess");
            }
            ViewBag.Title = "Delete FAQ";
            await travelService.Faqs.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("FAQ deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region Bookings
        [HttpGet]
        public async Task<IActionResult> BookingList(SummaryBooking summary)
        {
            summary.ListBookings = await travelService.GetBookingsWithPackageAsync(
                @"Where b.IsDeleted=0 AND (@search is null OR b.FullName like @search OR b.Email like @search OR b.BookingRef like @search)
                  AND (@status is null OR b.Status = @status)",
                new
                {
                    search = string.IsNullOrWhiteSpace(summary.Filter.Search) ? null : "%" + summary.Filter.Search + "%",
                    status = string.IsNullOrWhiteSpace(summary.Filter.Tags) ? null : summary.Filter.Tags
                });
            return View(summary);
        }

        [HttpGet]
        public async Task<IActionResult> BookingDetails(Guid id)
        {
            var booking = (await travelService.GetBookingsWithPackageAsync(
                "Where b.BookingID=@id", new { id })).FirstOrDefault();
            if (booking == null)
            {
                SetMessage("Booking not found", false);
                return RedirectToAction("bookinglist");
            }
            return View(booking);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBookingStatus(Guid bookingId, string status, string adminNotes)
        {
            var booking = await travelService.Bookings.GetAsync(bookingId);
            if (booking == null)
            {
                SetMessage("Booking not found", false);
                return RedirectToAction("bookinglist");
            }
            booking.Status = status;
            booking.AdminNotes = adminNotes;
            booking.AutoFill();
            await travelService.Bookings.UpdateAsync(booking);
            SetMessage($"Booking marked as {status}", true);
            return RedirectToAction("bookingdetails", new { id = bookingId });
        }

        [HttpGet]
        public IActionResult DeleteBooking()
        {
            ViewBag.Title = "Delete Booking";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBooking([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete booking";
                return PartialView("_deleteunsuccess");
            }
            ViewBag.Title = "Delete Booking";
            await travelService.Bookings.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Booking deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region Inquiries
        [HttpGet]
        public async Task<IActionResult> InquiryList(SummaryInquiry summary)
        {
            summary.ListInquiries = await travelService.GetInquiriesDetailedAsync(
                @"Where i.IsDeleted=0 AND (@search is null OR i.FullName like @search OR i.Email like @search)
                  AND (@status is null OR i.Status = @status)",
                new
                {
                    search = string.IsNullOrWhiteSpace(summary.Filter.Search) ? null : "%" + summary.Filter.Search + "%",
                    status = string.IsNullOrWhiteSpace(summary.Filter.Tags) ? null : summary.Filter.Tags
                });
            return View(summary);
        }

        [HttpGet]
        public async Task<IActionResult> InquiryDetails(Guid id)
        {
            var inquiry = (await travelService.GetInquiriesDetailedAsync(
                "Where i.InquiryID=@id", new { id })).FirstOrDefault();
            if (inquiry == null)
            {
                SetMessage("Inquiry not found", false);
                return RedirectToAction("inquirylist");
            }
            return View(inquiry);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateInquiryStatus(Guid inquiryId, string status, string reply)
        {
            var inquiry = await travelService.Inquiries.GetAsync(inquiryId);
            if (inquiry == null)
            {
                SetMessage("Inquiry not found", false);
                return RedirectToAction("inquirylist");
            }
            inquiry.Status = status;
            inquiry.Reply = reply;
            inquiry.AutoFill();
            await travelService.Inquiries.UpdateAsync(inquiry);
            SetMessage($"Inquiry marked as {status}", true);
            return RedirectToAction("inquirydetails", new { id = inquiryId });
        }

        [HttpGet]
        public IActionResult DeleteInquiry()
        {
            ViewBag.Title = "Delete Inquiry";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteInquiry([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete inquiry";
                return PartialView("_deleteunsuccess");
            }
            ViewBag.Title = "Delete Inquiry";
            await travelService.Inquiries.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Inquiry deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion

        #region Newsletter
        [HttpGet]
        public async Task<IActionResult> SubscriberList()
        {
            var list = await travelService.Subscribers.GetListAsync(
                "Where IsDeleted=0 Order by AddedOn desc", null);
            return View(list);
        }

        [HttpGet]
        public async Task<IActionResult> ExportSubscribersCsv()
        {
            var list = await travelService.Subscribers.GetListAsync(
                "Where IsDeleted=0 Order by AddedOn desc", null);
            var sb = new StringBuilder();
            sb.AppendLine("Email,FullName,SubscribedOn,Active");
            foreach (var s in list)
            {
                var name = (s.FullName ?? "").Replace("\"", "\"\"");
                sb.AppendLine($"\"{s.Email}\",\"{name}\",\"{s.AddedOn:yyyy-MM-dd}\",\"{(s.IsActive ? "Yes" : "No")}\"");
            }
            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv",
                $"newsletter-subscribers-{DateTime.Now:yyyyMMdd}.csv");
        }

        [HttpGet]
        public IActionResult DeleteSubscriber()
        {
            ViewBag.Title = "Delete Subscriber";
            return PartialView("_delete");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSubscriber([FromBody] DeleteModelInfo deleteModelInfo)
        {
            if (deleteModelInfo == null || deleteModelInfo.DeletedGuidID == Guid.Empty)
            {
                ViewBag.Title = "Unable to delete subscriber";
                return PartialView("_deleteunsuccess");
            }
            ViewBag.Title = "Delete Subscriber";
            await travelService.Subscribers.UpdateAsDeleted(deleteModelInfo.DeletedGuidID, GetUserData().UserID);
            SetMessage("Subscriber deleted successfully", true);
            return PartialView("_deleteSuccess");
        }
        #endregion
    }
}
