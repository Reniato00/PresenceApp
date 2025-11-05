using OnlinePresenceApp.Services;

public static class ServiceCollection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddSingleton<IPresenceTracker, PresenceTracker>();
        return services;
    }
}