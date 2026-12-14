using ApiBureau.Bullhorn.Api.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Polly;

namespace ApiBureau.Bullhorn.Api;

public static class ServiceExtensions
{
    /// <summary>
    /// Adds Bullhorn REST API
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <param name="key"></param>
    public static void AddBullhorn(this IServiceCollection services, IConfiguration configuration, string key = "BullhornSettings")
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var settings = configuration.GetSection(key).Get<BullhornSettings>() ?? throw new InvalidOperationException($"The configuration section '{key}' was not found or could not be deserialized.");

        services.AddBullhorn(settings);
    }

    public static void AddBullhorn(this IServiceCollection services, BullhornSettings configureSettings)
    {
        services.TryAddSingleton(Options.Create(configureSettings));
        services.AddHttpClient<BullhornHttpClient>()
            // Timeout only: reads and writes are never retried here, see "Retry and recovery" in the README
            .AddResilienceHandler("BullhornTimeout", builder => builder.AddTimeout(TimeSpan.FromSeconds(20)));

        services.AddSingleton<IBullhornClient, BullhornClient>();
    }
}