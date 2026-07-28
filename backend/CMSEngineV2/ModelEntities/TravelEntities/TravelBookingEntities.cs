using DapperCrud.Attribute;
using ModelEntities.CommonEntities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ModelEntities.TravelEntities
{
    [System.ComponentModel.DataAnnotations.Schema.Table("TourBookings")]
    public class TourBookingInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid BookingID { get; set; }
        public string BookingRef { get; set; }
        [Required]
        public Guid PackageID { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Country { get; set; }
        [Range(1, 100)]
        public int Travelers { get; set; } = 1;
        public DateTime? TravelDate { get; set; }
        public string SpecialRequests { get; set; }
        public string Status { get; set; } = "Pending";
        public string AdminNotes { get; set; }

        [IgnoreAll]
        public string PackageName { get; set; }
        [IgnoreAll]
        public string PackageSlug { get; set; }
        [IgnoreAll]
        public decimal Price { get; set; }
        [IgnoreAll]
        public decimal? DiscountPrice { get; set; }
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("TravelInquiries")]
    public class TravelInquiryInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid InquiryID { get; set; }
        public string InquiryType { get; set; } = "General";
        public Guid? DestinationID { get; set; }
        public Guid? PackageID { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Country { get; set; }
        public int? Travelers { get; set; }
        public DateTime? TravelDate { get; set; }
        public string Message { get; set; }
        public string Status { get; set; } = "New";
        public string Reply { get; set; }

        [IgnoreAll]
        public string DestinationName { get; set; }
        [IgnoreAll]
        public string PackageName { get; set; }
    }

    public sealed class SummaryBooking
    {
        public IEnumerable<TourBookingInfo> ListBookings { get; set; }
        public NewFilterInfo Filter { get; set; } = new NewFilterInfo();
    }

    public sealed class SummaryInquiry
    {
        public IEnumerable<TravelInquiryInfo> ListInquiries { get; set; }
        public NewFilterInfo Filter { get; set; } = new NewFilterInfo();
    }

    public sealed class TravelDashboardStats
    {
        public int TotalDestinations { get; set; }
        public int TotalTours { get; set; }
        public int TotalGalleryImages { get; set; }
        public int TotalBlogs { get; set; }
        public int TotalTestimonials { get; set; }
        public int TotalBookings { get; set; }
        public int PendingBookings { get; set; }
        public int TotalEnquiries { get; set; }
        public int NewEnquiries { get; set; }
        public int TotalSubscribers { get; set; }
    }
}
