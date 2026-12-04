using DapperCrud.Data;
using ModelEntities.SponsorEntities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LogicLayes.Services.Sponsors
{
    public interface ISponsorService
    {
        CrudService<SponsorInfo> Sponsors { get; }

        Task SaveSponsorAsync(SponsorInfo sponsor, List<Guid> sponsoredMovieIds);
        Task<SponsorInfo> GetSponsorDetailsAsync(Guid sponsorId);
        Task<IEnumerable<SponsorInfo>> GetActiveSponsorsAsync();
        Task SoftDeleteSponsorAsync(Guid sponsorId, Guid deletedBy);
    }
}
