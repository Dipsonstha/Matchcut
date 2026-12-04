using LogicLayes.Services.Analytics;
using LogicLayes.Services.ContactUs;
using LogicLayes.Services.Message;
using LogicLayes.Services.Movies;
using LogicLayes.Services.Permission;
using LogicLayes.Services.Sponsors;
using LogicLayes.Services.UserMovieData;
using Microsoft.Extensions.DependencyInjection;
using ServicesLayers.AppPageServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayes.Services
{
    public static class ServicesExtensions
    {
        public static IServiceCollection AppServicesExtensions(this IServiceCollection services)
        {
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<IContactusservices, ContactusServices>();
            services.AddScoped<IAppPagesService, AppPagesServices>();
            services.AddScoped<IAppPageService, AppPageService>();
            services.AddScoped<IMessageServices, MessageServices>();
            services.AddScoped<IMovieService, MovieService>();
            services.AddScoped<IUserMovieDataService, UserMovieDataService>();
            services.AddScoped<ISponsorService, SponsorService>();
            services.AddScoped<IAnalyticsService, AnalyticsService>();
            return services;
        }

    }
}
