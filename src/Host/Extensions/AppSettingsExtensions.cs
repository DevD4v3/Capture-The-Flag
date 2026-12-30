namespace CTF.Host.Extensions;

public static class AppSettingsExtensions
{
    public static IServiceCollection AddSettings(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        var serverSettings = configuration
            .GetRequiredSection("ServerInfo")
            .GetRequiredSettings<ServerSettings>();

        var commandCooldowns = configuration
            .GetRequiredSection("CommandCooldowns")
            .GetRequiredSettings<CommandCooldowns>();

        var topPlayersSettings = configuration
            .GetRequiredSection("TopPlayers")
            .GetRequiredSettings<TopPlayersSettings>();

        var serverOwnerSettings = configuration
            .GetRequiredSection("ServerOwner")
            .GetRequiredSettings<ServerOwnerSettings>();

        var flagCarrierSettings = configuration
            .GetRequiredSection("FlagCarrier")
            .GetRequiredSettings<FlagCarrierSettings>();

        var flagAutoReturnSettings = configuration
            .GetRequiredSection("FlagAutoReturn")
            .GetRequiredSettings<FlagAutoReturnSettings>();

        var antiCBugSettings = configuration
            .GetRequiredSection("AntiCBug")
            .GetRequiredSettings<AntiCBugSettings>();

        var headshotSettings = configuration
            .GetRequiredSection("Headshot")
            .GetRequiredSettings<HeadshotSettings>();

        var classSelectionSettings = configuration
            .GetRequiredSection("ClassSelection")
            .GetRequiredSettings<ClassSelectionSettings>();

        var weaponCatalogSettings = configuration
            .GetRequiredSection("WeaponCatalog")
            .GetRequiredSettings<WeaponCatalogSettings>();

        services
            .AddSingleton(serverSettings)
            .AddSingleton(commandCooldowns)
            .AddSingleton(topPlayersSettings)
            .AddSingleton(serverOwnerSettings)
            .AddSingleton(flagCarrierSettings)
            .AddSingleton(flagAutoReturnSettings)
            .AddSingleton(antiCBugSettings)
            .AddSingleton(headshotSettings)
            .AddSingleton(classSelectionSettings)
            .AddSingleton(weaponCatalogSettings);

        return services;
    }

    private static T GetRequiredSettings<T>(this IConfigurationSection section) where T : class
        => section.Get<T>()
            ?? throw new InvalidOperationException(
                $"Configuration section '{section.Path}' could not be bound to '{typeof(T).Name}'.");
}
