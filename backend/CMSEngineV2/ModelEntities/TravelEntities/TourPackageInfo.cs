using DapperCrud.Attribute;
using ModelEntities.CommonEntities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ModelEntities.TravelEntities
{
    [System.ComponentModel.DataAnnotations.Schema.Table("TourPackages")]
    public class TourPackageInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid PackageID { get; set; }
        [Required]
        public Guid DestinationID { get; set; }
        [Required]
        public string Name { get; set; }
        public string Slug { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int DurationDays { get; set; } = 1;
        public int? MaxPeople { get; set; }
        public string Difficulty { get; set; }
        public string Overview { get; set; }
        public string Highlights { get; set; }
        public string Included { get; set; }
        public string Excluded { get; set; }
        public string GalleryJson { get; set; }
        public string HeroImage { get; set; }
        public string MetaTitle { get; set; }
        public string MetaDescription { get; set; }
        public string MetaKeywords { get; set; }
        public string CanonicalUrl { get; set; }
        public string OgImage { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsPopular { get; set; }
        public int DisplayOrder { get; set; }

        [IgnoreAll]
        public string DestinationName { get; set; }
        [IgnoreAll]
        public string DestinationSlug { get; set; }
        [IgnoreAll]
        public List<string> GalleryImages { get; set; } = new List<string>();
        [IgnoreAll]
        public List<ItineraryDayInfo> ItineraryDays { get; set; } = new List<ItineraryDayInfo>();
    }

    [System.ComponentModel.DataAnnotations.Schema.Table("TourItineraryDays")]
    public class ItineraryDayInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid ItineraryDayID { get; set; }
        public Guid PackageID { get; set; }
        public int DayNumber { get; set; } = 1;
        public string Title { get; set; }
        public string Description { get; set; }
        public string Meals { get; set; }
        public string Accommodation { get; set; }
        public string Distance { get; set; }
        public string Altitude { get; set; }
        public string ImagesJson { get; set; }

        [IgnoreAll]
        public List<string> Images { get; set; } = new List<string>();
    }

    public sealed class SummaryTourPackage
    {
        public IEnumerable<TourPackageInfo> ListPackages { get; set; }
        public IEnumerable<TravelDestinationInfo> ListDestinations { get; set; }
        public NewFilterInfo Filter { get; set; } = new NewFilterInfo();
    }
}
