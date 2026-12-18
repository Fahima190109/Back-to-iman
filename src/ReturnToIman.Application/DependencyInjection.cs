using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ReturnToIman.Application.Features.Categories;
using ReturnToIman.Application.Features.Stats;
using ReturnToIman.Application.Features.Stories;
using ReturnToIman.Application.Features.Users;
using ReturnToIman.Application.Features.Videos;

namespace ReturnToIman.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, includeInternalTypes: true);
        services.AddSingleton(TimeProvider.System);

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IStoryService, StoryService>();
        services.AddScoped<IVideoService, VideoService>();
        services.AddScoped<IStatsService, StatsService>();

        return services;
    }
}
