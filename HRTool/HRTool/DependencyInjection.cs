using HRTool.Core;

namespace HRTool;

public static class DependencyInjection
{
    public static IServiceCollection AddHRToolServices(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        return services.AddHRToolCore();
    }
}
