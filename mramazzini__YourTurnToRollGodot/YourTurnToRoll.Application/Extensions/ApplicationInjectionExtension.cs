using Microsoft.Extensions.DependencyInjection;
using YourTurnToRoll.Core.Events;
using YourTurnToRollGodot.Interfaces;
using YourTurnToRollGodot.Listeners;
using YourTurnToRollGodot.Listeners.MenuListener;

namespace YourTurnToRollGodot.Extensions;

public static class ApplicationInjectionExtension
{
    public static void InjectListeners(this IServiceCollection services)
    {
        services.AddSingleton<IListener, MenuListener>();
    }
}