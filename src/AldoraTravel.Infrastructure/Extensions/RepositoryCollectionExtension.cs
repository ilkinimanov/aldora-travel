using AldoraTravel.Domain.Entities;
using AldoraTravel.Domain.Interfaces;
using AldoraTravel.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AldoraTravel.Infrastructure.Extensions;

public static class RepositoryCollectionExtension
{
    public static IServiceCollection AddRepositories(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IDestinationRepository, DestinationRepository>();
        services.AddScoped<ITravelRepository, TravelRepository>();
        services.AddScoped<IImageRepository, ImageRepository>();

        return services;
    }
}
