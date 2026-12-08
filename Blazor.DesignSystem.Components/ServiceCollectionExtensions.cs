using Blazor.DesignSystem.Components.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Blazor.DesignSystem.Components;

/// <summary>
/// Extension methods for configuring GOV.UK Design System services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the library's settings, including the brand. Without this call every
    /// component renders with <see cref="GovUkBrand.Neutral"/>.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Sets the brand and other options.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddGovUkDesignSystem(
        this IServiceCollection services,
        Action<GovUkDesignSystemOptions>? configure = null)
    {
        var options = new GovUkDesignSystemOptions();
        configure?.Invoke(options);
        services.RemoveAll<GovUkDesignSystemOptions>();
        services.AddSingleton(options);
        return services;
    }

    /// <summary>
    /// Adds the GOV.UK Design System cookie consent service to the dependency injection container.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddGovUkCookieConsent(this IServiceCollection services)
    {
        services.AddScoped<ICookieConsentService, CookieConsentService>();
        return services;
    }
}
