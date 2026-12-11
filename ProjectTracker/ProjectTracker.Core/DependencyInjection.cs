using Microsoft.Extensions.DependencyInjection;

namespace ProjectTracker.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddProjectTrackerCore(this IServiceCollection services)
    {
        return services;
    }
}
