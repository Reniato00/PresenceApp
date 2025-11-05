using OnlinePresenceApp.Hubs;

public static class SignalRExtensions
{
    public static IServiceCollection AddSignalRHubs(this IServiceCollection services)
    {
        services.AddSignalR();
        return services;
    }

    public static IEndpointRouteBuilder MapSignalRHubs(this IEndpointRouteBuilder router)
    {
        router.MapHub<PresenceHub>("/hubs/presence");
        return router;
    }
}