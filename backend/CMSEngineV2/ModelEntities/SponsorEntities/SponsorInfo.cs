using DapperCrud.Attribute;
using ModelEntities.CommonEntities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ModelEntities.SponsorEntities
{
    [System.ComponentModel.DataAnnotations.Schema.Table("Sponsors")]
    public class SponsorInfo : CrudCommonInfo
    {
        [System.ComponentModel.DataAnnotations.Key]
        public Guid SponsorID { get; set; }
        [Required]
        public string Name { get; set; }
        public string LogoUrl { get; set; }
        public string WebsiteUrl { get; set; }
        public string CTAText { get; set; }
        public string CTAUrl { get; set; }
        public DateTime? CampaignStartDate { get; set; }
        public DateTime? CampaignEndDate { get; set; }
        public int DisplayOrder { get; set; }

        [IgnoreAll]
        public List<Guid> SponsoredMovieIds { get; set; } = new List<Guid>();
    }

    /// <summary>Composite-key (SponsorID, MovieID) table - managed via raw SQL in the service, not CrudService&lt;T&gt;.</summary>
    public class SponsoredMovieEntry
    {
        public Guid SponsorID { get; set; }
        public Guid MovieID { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
