using System;
using System.Collections.Generic;

namespace ModelEntities.TravelEntities
{
    /// <summary>Site-wide settings stored as JSON in the AppSettings table (SettingName = TravelSiteSettings).</summary>
    public class TravelSiteSettings
    {
        public string CompanyName { get; set; } = "Cheerful Holiday";
        public string Tagline { get; set; } = "Land of Majestic Himalayas";
        public string AboutShort { get; set; } = "Guiding travellers through the Himalayas since 2002 — treks, tours and expeditions across Nepal, Tibet, Bhutan and beyond.";
        public string Address { get; set; } = "110 Newplaza Rd., Putalisadak, Kathmandu, Nepal";
        public string SecondaryAddress { get; set; } = "B3, 2/F., Carnarvan Mansion, 12 Carnarvan Road, Tsimshatsui, Hong Kong";
        public string Phone { get; set; } = "+977-1-4511953";
        public string SecondaryPhone { get; set; } = "+852-23695333";
        public string Email { get; set; } = "koneyschts@gmail.com";
        public string SecondaryEmail { get; set; } = "koneys@mos.com.np";
        public string MapEmbed { get; set; } = "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3532.273940794841!2d85.31853407546823!3d27.707170676182675!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x39eb190a74aa1f23%3A0x74ebef82ad0e5c15!2sPutalisadak%2C%20Kathmandu%2044600!5e0!3m2!1sen!2snp!4v1700000000000";
        public string Facebook { get; set; } = "https://www.facebook.com/cheerfulholiday";
        public string Instagram { get; set; } = "https://www.instagram.com/cheerfulholiday";
        public string Youtube { get; set; }
        public string Twitter { get; set; }
        public string Whatsapp { get; set; } = "+9779851031953";
        public string FoundedYear { get; set; } = "2002";
        public string LicenseNo { get; set; } = "714/059";
        public int YearsExperience { get; set; } = 24;
        public int HappyTravelers { get; set; } = 12500;
        public int ToursCompleted { get; set; } = 1800;
        public int SatisfactionRate { get; set; } = 98;
    }

    /// <summary>Per-page SEO payload rendered by the travel layout head.</summary>
    public class TravelMeta
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Keywords { get; set; }
        public string CanonicalUrl { get; set; }
        public string OgImage { get; set; }
        public string OgType { get; set; } = "website";
    }

    public class TravelHomeViewModel
    {
        public List<HeroBannerInfo> HeroBanners { get; set; } = new();
        public List<TourPackageInfo> FeaturedTours { get; set; } = new();
        public List<TravelDestinationInfo> PopularDestinations { get; set; } = new();
        public List<TestimonialInfo> Testimonials { get; set; } = new();
        public List<GalleryPreviewItem> GalleryPreview { get; set; } = new();
        public List<BlogPreviewItem> LatestBlogs { get; set; } = new();
        public TravelSiteSettings Settings { get; set; } = new();
    }

    public class GalleryPreviewItem
    {
        public Guid GalleryID { get; set; }
        public string GalleryName { get; set; }
        public string Category { get; set; }
        public string CoverImage { get; set; }
        public string Image { get; set; }
        public bool IsVideo { get; set; }
        public string VideoLink { get; set; }
    }

    public class BlogPreviewItem
    {
        public Guid BlogID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string PageUrl { get; set; }
        public string SeoImage { get; set; }
        public string Keyword { get; set; }
        public string Content { get; set; }
        public DateTime? PostedOn { get; set; }
    }

    public class DestinationDetailViewModel
    {
        public TravelDestinationInfo Destination { get; set; }
        public List<TourPackageInfo> Packages { get; set; } = new();
        public List<TravelFaqInfo> Faqs { get; set; } = new();
        public List<TestimonialInfo> Testimonials { get; set; } = new();
    }

    public class TourDetailViewModel
    {
        public TourPackageInfo Package { get; set; }
        public TravelDestinationInfo Destination { get; set; }
        public List<TravelFaqInfo> Faqs { get; set; } = new();
        public List<TourPackageInfo> RelatedTours { get; set; } = new();
    }

    public class TravelSearchViewModel
    {
        public string Query { get; set; }
        public string DestinationSlug { get; set; }
        public string Difficulty { get; set; }
        public List<TourPackageInfo> Results { get; set; } = new();
        public List<TravelDestinationInfo> AllDestinations { get; set; } = new();
    }

    public class BookingPageViewModel
    {
        public TourPackageInfo Package { get; set; }
        public TourBookingInfo Booking { get; set; } = new();
    }
}
