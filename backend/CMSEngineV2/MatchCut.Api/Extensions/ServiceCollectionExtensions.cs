using MatchCut.Api.Mapping;
using MatchCut.Api.Services;

namespace MatchCut.Api.Extensions
{
    /// <summary>DI composition for everything this project owns (mappers, auth
    /// service). Mirrors the existing LogicLayes.Services.ServicesExtensions
    /// naming convention used elsewhere in the solution.</summary>
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMatchCutApi(this IServiceCollection services)
        {
            services.AddScoped<IMovieMapper, MovieMapper>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IProfileMapper, ProfileMapper>();
            services.AddScoped<IAvatarStorage, AvatarStorage>();
            services.AddScoped<IProfileService, ProfileService>();
            return services;
        }
    }
}
