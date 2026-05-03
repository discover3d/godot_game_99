using Microsoft.Extensions.DependencyInjection;

namespace YourTurnToRollGodot;

public static class ServiceLocator
{
    private static ServiceProvider  _serviceProvider;
    public static void StoreServices(ServiceProvider serviceProvider)
    {
            _serviceProvider = serviceProvider;
    }

    public static T GetService<T>()
    {
        return _serviceProvider.GetService<T>();
    }
}