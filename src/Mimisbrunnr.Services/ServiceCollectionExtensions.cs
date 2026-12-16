using Microsoft.Extensions.DependencyInjection;
using Mimisbrunnr.Persistence;
using Mimisbrunnr.Services.Albums;
using Mimisbrunnr.Services.Accounts;
using Mimisbrunnr.Services.Praesidium;
using Mimisbrunnr.Shared.Praesidium;
using Mimisbrunnr.Services.Events;
using Mimisbrunnr.Services.Socials;
using Mimisbrunnr.Services.Sponsors;
using Mimisbrunnr.Shared.Albums;
using Mimisbrunnr.Shared.Accounts;
using Mimisbrunnr.Shared.Events;
using Mimisbrunnr.Shared.Socials;
using Mimisbrunnr.Shared.Sponsors;
using Mimisbrunnr.Services.Membership;
using Mimisbrunnr.Services.Games;
using Mimisbrunnr.Services.Verkiezingsmodule;
using Mimisbrunnr.Shared.Games;
using Mimisbrunnr.Shared.Membership;
using Mimisbrunnr.Shared.Verkiezingsmodule;

namespace Mimisbrunnr.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IPraesidiumService, PraesidiumService>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<ISponsorService, SponsorService>();
        services.AddScoped<ISocialService, SocialService>();
        services.AddScoped<IAlbumService, AlbumService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IAccountRoleService, AccountRoleService>();
        services.AddScoped<IMembershipFeesService, MembershipFeesService>();
        services.AddScoped<IVerkiezingsmoduleService, VerkiezingsmoduleService>();
        services.AddScoped<ISnakeService, SnakeService>();
        
        services.AddTransient<DbSeeder>();       
        
        return services;
    }
}
