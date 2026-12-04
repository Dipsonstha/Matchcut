using MatchCut.Api.Contracts;
using ModelEntities.Users;

namespace MatchCut.Api.Mapping
{
    /// <summary>Translates the existing AfterUserLogin entity into the API's own
    /// ProfileDto - same separation-of-concerns reasoning as IMovieMapper.</summary>
    public interface IProfileMapper
    {
        ProfileDto ToDto(AfterUserLogin user);
    }
}
