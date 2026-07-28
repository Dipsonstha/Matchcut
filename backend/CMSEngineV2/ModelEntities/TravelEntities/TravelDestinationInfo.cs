using DapperCrud.Attribute;
using ModelEntities.CommonEntities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ModelEntities.TravelEntities
{
    [System.ComponentModel.DataAnnotations.Schema.Table("TravelDestinations")]
    public class TravelDestinationInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid DestinationID { get; set; }
        [Required]
        public string Name { get; set; }
        public string Slug { get; set; }
        public string Country { get; set; }
        public string Region { get; set; }
        public string ShortDescription { get; set; }
        public string FullDescription { get; set; }
        public string HeroImage { get; set; }
        public string BannerImage { get; set; }
        public string GalleryJson { get; set; }
        public string Duration { get; set; }
        public string BestSeason { get; set; }
        public string Difficulty { get; set; }
        public string Altitude { get; set; }
        public string GroupSize { get; set; }
        public string MapEmbed { get; set; }
        public string Included { get; set; }
        public string Excluded { get; set; }
        public string MetaTitle { get; set; }
        public string MetaDescription { get; set; }
        public string MetaKeywords { get; set; }
        public string CanonicalUrl { get; set; }
        public string OgImage { get; set; }
        public bool IsFeatured { get; set; }
        public int DisplayOrder { get; set; }

        [IgnoreAll]
        public List<string> GalleryImages { get; set; } = new List<string>();
        [IgnoreAll]
        public int PackageCount { get; set; }
    }

    public sealed class SummaryDestination
    {
        public IEnumerable<TravelDestinationInfo> ListDestinations { get; set; }
        public NewFilterInfo Filter { get; set; } = new NewFilterInfo();
    }
}
