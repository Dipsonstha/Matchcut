using Dapper;
using DapperCrud.Data;
using DapperCrud.Extension;
using ModelEntities.SponsorEntities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;

namespace LogicLayes.Services.Sponsors
{
    public sealed class SponsorService : ISponsorService
    {
        public CrudService<SponsorInfo> Sponsors { get; } = new();

        public async Task SaveSponsorAsync(SponsorInfo sponsor, List<Guid> sponsoredMovieIds)
        {
            sponsor.AutoFill();
            var isNew = sponsor.SponsorID == Guid.Empty;
            if (isNew)
            {
                sponsor.SponsorID = Guid.NewGuid();
                await Sponsors.InsertAsync(sponsor);
            }
            else
            {
                await Sponsors.UpdateAsync(sponsor);
            }

            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            using var tx = await db.BeginTransactionAsync();
            await ReplaceSponsoredMoviesAsync(db, tx, sponsor.SponsorID, sponsoredMovieIds);
            await tx.CommitAsync();
        }

        private static async Task ReplaceSponsoredMoviesAsync(DbConnection db, IDbTransaction tx, Guid sponsorId, List<Guid> movieIds)
        {
            await db.ExecuteAsync("DELETE FROM SponsoredMovies WHERE SponsorID=@sponsorId", new { sponsorId }, tx);
            if (movieIds == null) return;
            foreach (var movieId in movieIds.Distinct())
                await db.ExecuteAsync(
                    "INSERT INTO SponsoredMovies (SponsorID, MovieID, StartDate, EndDate) VALUES (@sponsorId, @movieId, NULL, NULL)",
                    new { sponsorId, movieId }, tx);
        }

        public async Task<SponsorInfo> GetSponsorDetailsAsync(Guid sponsorId)
        {
            var sponsor = await Sponsors.GetAsync(sponsorId);
            if (sponsor == null) return null;
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            sponsor.SponsoredMovieIds = (await db.QueryAsync<Guid>(
                "SELECT MovieID FROM SponsoredMovies WHERE SponsorID=@sponsorId", new { sponsorId })).ToList();
            return sponsor;
        }

        public async Task<IEnumerable<SponsorInfo>> GetActiveSponsorsAsync()
        {
            return await Sponsors.GetListAsync(
                @"Where IsDeleted=0 AND IsActive=1
                  AND (CampaignStartDate IS NULL OR CampaignStartDate <= GETDATE())
                  AND (CampaignEndDate IS NULL OR CampaignEndDate >= GETDATE())
                  Order by DisplayOrder", null);
        }

        public async Task SoftDeleteSponsorAsync(Guid sponsorId, Guid deletedBy) => await Sponsors.UpdateAsDeleted(sponsorId, deletedBy);
    }
}
