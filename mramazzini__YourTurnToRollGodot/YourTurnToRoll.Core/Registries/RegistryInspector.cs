using YourTurnToRoll.Core.Enums.EnumType;
using YourTurnToRoll.Core.Interfaces.Creatures;
using YourTurnToRoll.Core.Interfaces.EnumType;
using YourTurnToRoll.Core.Interfaces.Registry;

namespace YourTurnToRoll.Core.Registries;

public static class RegistryInspector
{
    public static void PrintRegisteredFactories(IServiceProvider serviceProvider)
    {
        Console.WriteLine("\n--- Injected Registries and Implementations ---\n");

        var factoryTypes = new List<Type>
        {
            typeof(IRegistry<ClassType, IClass>),
            typeof(IRegistry<BackgroundType, IBackground>),
            typeof(IRegistry<SpeciesType, ISpecies>),
            typeof(IRegistry<CampaignType, ICampaign>),
            typeof(IRegistry<DiceSetType, IDiceSet>),
            typeof(IRegistry<CreatureType, ICreature>),
            typeof(IRegistry<ItemType, IItem>),
            typeof(IRegistry<SceneType, IScene>),
            typeof(IRegistry<WeaponType, IWeapon>),
            typeof(IRegistry<LocationModifierType, ILocationModifier>),
            typeof(IRegistry<LocationType, ILocation>)
        };

        foreach (var factoryType in factoryTypes)
        {
            // Retrieve the factory instance
            var factory = serviceProvider.GetService(factoryType);
            if (factory == null)
            {
                Console.WriteLine($"[ERROR] Registry not found for {factoryType.Name}");
                continue;
            }

            Console.WriteLine($"✅ Registry: {factoryType.Name}");

            // Use reflection to call GetInstance on the factory
            var enumType = factoryType.GenericTypeArguments[0];
            var interfaceType = factoryType.GenericTypeArguments[1];

            var enumValues = Enum.GetValues(enumType);
            foreach (var enumValue in enumValues)
                try
                {
                    var method = factoryType.GetMethod("GetInstance");
                    var instance = method.Invoke(factory, new[] { enumValue });

                    Console.WriteLine($"   - [{enumValue}] -> {instance.GetType().Name}");
                }
                catch
                {
                    Console.WriteLine($"   - [{enumValue}] -> ❌ No implementation found");
                }
        }

        Console.WriteLine("\n--- End of Factory List ---\n");
    }
}