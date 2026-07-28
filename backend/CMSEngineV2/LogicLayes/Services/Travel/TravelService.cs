using Dapper;
using DapperCrud.Data;
using DapperCrud.Extension;
using DapperCrud.Helper;
using ModelEntities.TravelEntities;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LogicLayes.Services.Travel
{
    public sealed class TravelService : ITravelService
    {
        public CrudService<HeroBannerInfo> HeroBanners { get; } = new();
        public CrudService<TravelDestinationInfo> Destinations { get; } = new();
        public CrudService<TourPackageInfo> Packages { get; } = new();
        public CrudService<ItineraryDayInfo> ItineraryDays { get; } = new();
        public CrudService<TestimonialInfo> Testimonials { get; } = new();
        public CrudService<TravelInformationInfo> TravelInfos { get; } = new();
        public CrudService<TravelFaqInfo> Faqs { get; } = new();
        public CrudService<TourBookingInfo> Bookings { get; } = new();
        public CrudService<TravelInquiryInfo> Inquiries { get; } = new();
        public CrudService<NewsletterSubscriberInfo> Subscribers { get; } = new();

        public string Slugify(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            var slug = value.Trim().ToLowerInvariant();
            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
            slug = Regex.Replace(slug, @"[\s-]+", "-").Trim('-');
            return slug;
        }

        private async Task<string> EnsureUniqueSlugAsync(string table, string keyColumn, string slug, Guid currentId)
        {
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            var candidate = slug;
            var suffix = 1;
            while (await db.ExecuteScalarAsync<int>(
                $"SELECT COUNT(1) FROM {table} WHERE Slug=@slug AND IsDeleted=0 AND {keyColumn}<>@id",
                new { slug = candidate, id = currentId }) > 0)
            {
                candidate = $"{slug}-{++suffix}";
            }
            return candidate;
        }

        public async Task SaveHeroBannerAsync(HeroBannerInfo banner)
        {
            banner.AutoFill();
            if (banner.BannerID == Guid.Empty)
                await HeroBanners.InsertGuidAsync(banner);
            else
                await HeroBanners.UpdateAsync(banner);
        }

        public async Task SaveDestinationAsync(TravelDestinationInfo destination)
        {
            destination.Slug = string.IsNullOrWhiteSpace(destination.Slug)
                ? Slugify(destination.Name) : Slugify(destination.Slug);
            destination.Slug = await EnsureUniqueSlugAsync("TravelDestinations", "DestinationID", destination.Slug, destination.DestinationID);
            destination.AutoFill();
            if (destination.DestinationID == Guid.Empty)
                await Destinations.InsertGuidAsync(destination);
            else
                await Destinations.UpdateAsync(destination);
        }

        public async Task SavePackageAsync(TourPackageInfo package)
        {
            package.Slug = string.IsNullOrWhiteSpace(package.Slug)
                ? Slugify(package.Name) : Slugify(package.Slug);
            package.Slug = await EnsureUniqueSlugAsync("TourPackages", "PackageID", package.Slug, package.PackageID);
            package.AutoFill();
            if (package.PackageID == Guid.Empty)
                await Packages.InsertGuidAsync(package);
            else
                await Packages.UpdateAsync(package);
        }

        public async Task SaveItineraryAsync(Guid packageId, List<ItineraryDayInfo> days)
        {
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            using var tx = await db.BeginTransactionAsync();
            // Replace strategy: hard-delete previous days, then insert the submitted set in order.
            await db.ExecuteAsync("DELETE FROM TourItineraryDays WHERE PackageID=@packageId",
                new { packageId }, tx);
            var dayNumber = 1;
            foreach (var day in days.Where(d => !string.IsNullOrWhiteSpace(d.Title)))
            {
                day.ItineraryDayID = Guid.NewGuid();
                day.PackageID = packageId;
                day.DayNumber = dayNumber++;
                day.IsActive = true;
                day.AutoFill();
                await db.ExecuteAsync(@"INSERT INTO TourItineraryDays
                    (ItineraryDayID, PackageID, DayNumber, Title, Description, Meals, Accommodation, Distance, Altitude, ImagesJson, IsActive, IsDeleted, AddedOn, AddedBy)
                    VALUES (@ItineraryDayID, @PackageID, @DayNumber, @Title, @Description, @Meals, @Accommodation, @Distance, @Altitude, @ImagesJson, 1, 0, @AddedOn, @AddedBy)",
                    day, tx);
            }
            await tx.CommitAsync();
        }

        public async Task SaveTestimonialAsync(TestimonialInfo testimonial)
        {
            testimonial.AutoFill();
            if (testimonial.TestimonialID == Guid.Empty)
                await Testimonials.InsertGuidAsync(testimonial);
            else
                await Testimonials.UpdateAsync(testimonial);
        }

        public async Task SaveTravelInfoAsync(TravelInformationInfo info)
        {
            info.Slug = string.IsNullOrWhiteSpace(info.Slug) ? Slugify(info.Title) : Slugify(info.Slug);
            info.AutoFill();
            if (info.InfoID == Guid.Empty)
                await TravelInfos.InsertGuidAsync(info);
            else
                await TravelInfos.UpdateAsync(info);
        }

        public async Task SaveFaqAsync(TravelFaqInfo faq)
        {
            faq.AutoFill();
            if (faq.FaqID == Guid.Empty)
                await Faqs.InsertGuidAsync(faq);
            else
                await Faqs.UpdateAsync(faq);
        }

        public async Task<TravelDestinationInfo> GetDestinationDetailsAsync(string slug)
        {
            return await Destinations.GetAsync("Where Slug=@slug AND IsDeleted=0", new { slug });
        }

        public async Task<TourPackageInfo> GetPackageDetailsAsync(string slug)
        {
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            var package = (await db.QueryAsync<TourPackageInfo>(@"
                SELECT p.*, d.Name AS DestinationName, d.Slug AS DestinationSlug
                FROM TourPackages p
                JOIN TravelDestinations d ON d.DestinationID = p.DestinationID
                WHERE p.Slug=@slug AND p.IsDeleted=0", new { slug })).FirstOrDefault();
            if (package != null)
                package.ItineraryDays = (await db.QueryAsync<ItineraryDayInfo>(@"
                    SELECT * FROM TourItineraryDays
                    WHERE PackageID=@id AND IsDeleted=0 ORDER BY DayNumber",
                    new { id = package.PackageID })).ToList();
            return package;
        }

        public async Task<List<ItineraryDayInfo>> GetItineraryAsync(Guid packageId)
        {
            var days = await ItineraryDays.GetListAsync(
                "Where PackageID=@packageId AND IsDeleted=0 Order by DayNumber", new { packageId });
            return days.ToList();
        }

        public async Task<IEnumerable<TourPackageInfo>> GetPackagesWithDestinationAsync(string condition, object parameters = null, string orderBy = "DisplayOrder, Name")
        {
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            return await db.QueryAsync<TourPackageInfo>($@"
                SELECT p.*, d.Name AS DestinationName, d.Slug AS DestinationSlug
                FROM TourPackages p
                JOIN TravelDestinations d ON d.DestinationID = p.DestinationID
                {condition} ORDER BY {orderBy}", parameters);
        }

        public async Task<IEnumerable<TravelFaqInfo>> GetFaqsWithDestinationAsync(string condition, object parameters = null)
        {
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            return await db.QueryAsync<TravelFaqInfo>($@"
                SELECT f.*, d.Name AS DestinationName
                FROM TravelFaqs f
                LEFT JOIN TravelDestinations d ON d.DestinationID = f.DestinationID
                {condition} ORDER BY ISNULL(d.Name, ''), f.DisplayOrder", parameters);
        }

        public async Task<IEnumerable<TourBookingInfo>> GetBookingsWithPackageAsync(string condition, object parameters = null)
        {
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            return await db.QueryAsync<TourBookingInfo>($@"
                SELECT b.*, p.Name AS PackageName, p.Slug AS PackageSlug, p.Price, p.DiscountPrice
                FROM TourBookings b
                JOIN TourPackages p ON p.PackageID = b.PackageID
                {condition} ORDER BY b.AddedOn DESC", parameters);
        }

        public async Task<IEnumerable<TravelInquiryInfo>> GetInquiriesDetailedAsync(string condition, object parameters = null)
        {
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            return await db.QueryAsync<TravelInquiryInfo>($@"
                SELECT i.*, d.Name AS DestinationName, p.Name AS PackageName
                FROM TravelInquiries i
                LEFT JOIN TravelDestinations d ON d.DestinationID = i.DestinationID
                LEFT JOIN TourPackages p ON p.PackageID = i.PackageID
                {condition} ORDER BY i.AddedOn DESC", parameters);
        }

        public async Task<TourBookingInfo> CreateBookingAsync(TourBookingInfo booking)
        {
            booking.BookingRef = $"CH-{DateTime.UtcNow:yyMMdd}-{Guid.NewGuid().ToString("N")[..5].ToUpper()}";
            booking.Status = "Pending";
            booking.IsActive = true;
            booking.AutoFill();
            await Bookings.InsertGuidAsync(booking);
            return booking;
        }

        public async Task<TravelDashboardStats> GetDashboardStatsAsync()
        {
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            return await db.QueryFirstAsync<TravelDashboardStats>(@"
                SELECT
                    (SELECT COUNT(1) FROM TravelDestinations WHERE IsDeleted=0) AS TotalDestinations,
                    (SELECT COUNT(1) FROM TourPackages WHERE IsDeleted=0) AS TotalTours,
                    (SELECT COUNT(1) FROM Gallery WHERE IsDeleted=0) AS TotalGalleryImages,
                    (SELECT COUNT(1) FROM AppBlogs WHERE IsDeleted=0) AS TotalBlogs,
                    (SELECT COUNT(1) FROM Testimonials WHERE IsDeleted=0) AS TotalTestimonials,
                    (SELECT COUNT(1) FROM TourBookings WHERE IsDeleted=0) AS TotalBookings,
                    (SELECT COUNT(1) FROM TourBookings WHERE IsDeleted=0 AND Status='Pending') AS PendingBookings,
                    (SELECT COUNT(1) FROM TravelInquiries WHERE IsDeleted=0) AS TotalEnquiries,
                    (SELECT COUNT(1) FROM TravelInquiries WHERE IsDeleted=0 AND Status='New') AS NewEnquiries,
                    (SELECT COUNT(1) FROM NewsletterSubscribers WHERE IsDeleted=0) AS TotalSubscribers");
        }

        private static TravelSiteSettings _cachedSettings;
        private static DateTime _settingsCachedAt;

        public async Task<TravelSiteSettings> GetSiteSettingsAsync()
        {
            if (_cachedSettings != null && (DateTime.UtcNow - _settingsCachedAt).TotalSeconds < 120)
                return _cachedSettings;
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            var json = await db.ExecuteScalarAsync<string>(
                "SELECT TOP 1 Settings FROM AppSettings WHERE SettingName='TravelSiteSettings'");
            _cachedSettings = string.IsNullOrWhiteSpace(json)
                ? new TravelSiteSettings()
                : (Newtonsoft.Json.JsonConvert.DeserializeObject<TravelSiteSettings>(json) ?? new TravelSiteSettings());
            _settingsCachedAt = DateTime.UtcNow;
            return _cachedSettings;
        }

        public async Task SoftDeleteAsync<T>(Guid id, Guid deletedBy)
        {
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            await db.UpdateAsDeleted<T>(id, deletedBy);
        }
    }
}
