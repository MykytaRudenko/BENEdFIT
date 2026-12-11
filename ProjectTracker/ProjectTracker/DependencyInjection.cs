using ProjectTracker.Core;

namespace ProjectTracker;

public static class DependencyInjection
{
    public static IServiceCollection AddProjectTrackerServices(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        return services.AddProjectTrackerCore();
    }
}
