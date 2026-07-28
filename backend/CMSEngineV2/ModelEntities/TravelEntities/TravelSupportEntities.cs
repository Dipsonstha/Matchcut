using DapperCrud.Attribute;
using ModelEntities.CommonEntities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ModelEntities.TravelEntities
{
    [System.ComponentModel.DataAnnotations.Schema.Table("HeroBanners")]
    public class HeroBannerInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid BannerID { get; set; }
        [Required]
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string BackgroundImage { get; set; }
        public string CtaText { get; set; }
        public string CtaUrl { get; set; }
        public int DisplayOrder { get; set; }
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("Testimonials")]
    public class TestimonialInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid TestimonialID { get; set; }
        [Required]
        public string CustomerName { get; set; }
        public string Country { get; set; }
        public string Photo { get; set; }
        [Range(1, 5)]
        public int Rating { get; set; } = 5;
        [Required]
        public string Review { get; set; }
        public string TourName { get; set; }
        public bool IsFeatured { get; set; }
        public int DisplayOrder { get; set; }
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("TravelInformation")]
    public class TravelInformationInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid InfoID { get; set; }
        [Required]
        public string Title { get; set; }
        public string Slug { get; set; }
        [Required]
        public string Category { get; set; }
        public string Icon { get; set; }
        public string Summary { get; set; }
        public string Content { get; set; }
        public string MetaTitle { get; set; }
        public string MetaDescription { get; set; }
        public string MetaKeywords { get; set; }
        public int DisplayOrder { get; set; }
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("TravelFaqs")]
    public class TravelFaqInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid FaqID { get; set; }
        public Guid? DestinationID { get; set; }
        [Required]
        public string Question { get; set; }
        [Required]
        public string Answer { get; set; }
        public int DisplayOrder { get; set; }

        [IgnoreAll]
        public string DestinationName { get; set; }
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("NewsletterSubscribers")]
    public class NewsletterSubscriberInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid SubscriberID { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string FullName { get; set; }
    }

    public static class TravelInfoCategories
    {
        public static readonly string[] All = new[]
        {
            "Visa", "Weather", "PackingList", "Currency",
            "TravelTips", "Insurance", "Permits", "EmergencyContact"
        };
    }
}
