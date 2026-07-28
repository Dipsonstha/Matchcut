using DapperCrud.Data;
using ModelEntities.TravelEntities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LogicLayes.Services.Travel
{
    public interface ITravelService
    {
        CrudService<HeroBannerInfo> HeroBanners { get; }
        CrudService<TravelDestinationInfo> Destinations { get; }
        CrudService<TourPackageInfo> Packages { get; }
        CrudService<ItineraryDayInfo> ItineraryDays { get; }
        CrudService<TestimonialInfo> Testimonials { get; }
        CrudService<TravelInformationInfo> TravelInfos { get; }
        CrudService<TravelFaqInfo> Faqs { get; }
        CrudService<TourBookingInfo> Bookings { get; }
        CrudService<TravelInquiryInfo> Inquiries { get; }
        CrudService<NewsletterSubscriberInfo> Subscribers { get; }

        Task SaveHeroBannerAsync(HeroBannerInfo banner);
        Task SaveDestinationAsync(TravelDestinationInfo destination);
        Task SavePackageAsync(TourPackageInfo package);
        Task SaveItineraryAsync(Guid packageId, List<ItineraryDayInfo> days);
        Task SaveTestimonialAsync(TestimonialInfo testimonial);
        Task SaveTravelInfoAsync(TravelInformationInfo info);
        Task SaveFaqAsync(TravelFaqInfo faq);

        Task<TourPackageInfo> GetPackageDetailsAsync(string slug);
        Task<TravelDestinationInfo> GetDestinationDetailsAsync(string slug);
        Task<List<ItineraryDayInfo>> GetItineraryAsync(Guid packageId);
        Task<IEnumerable<TourPackageInfo>> GetPackagesWithDestinationAsync(string condition, object parameters = null, string orderBy = "DisplayOrder, Name");
        Task<IEnumerable<TravelFaqInfo>> GetFaqsWithDestinationAsync(string condition, object parameters = null);
        Task<IEnumerable<TourBookingInfo>> GetBookingsWithPackageAsync(string condition, object parameters = null);
        Task<IEnumerable<TravelInquiryInfo>> GetInquiriesDetailedAsync(string condition, object parameters = null);

        Task<TourBookingInfo> CreateBookingAsync(TourBookingInfo booking);
        Task<TravelDashboardStats> GetDashboardStatsAsync();

        Task SoftDeleteAsync<T>(Guid id, Guid deletedBy);
        string Slugify(string value);
        Task<TravelSiteSettings> GetSiteSettingsAsync();
    }
}
