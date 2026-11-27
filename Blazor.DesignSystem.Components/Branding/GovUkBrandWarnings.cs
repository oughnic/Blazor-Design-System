using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace Blazor.DesignSystem.Components;

/// <summary>
/// The warnings the library logs about brands, each at most once per process. The wording
/// follows the build warnings of the iStandUK DITA plugin (<c>build_dita2govuk.xml</c>).
/// </summary>
/// <remarks>
/// Components use <see cref="Shared"/>, so "once" means once per process. A test registers
/// its own instance in the service collection to observe the warnings in isolation.
/// </remarks>
internal sealed class GovUkBrandWarnings
{
    /// <summary>The logger category the warnings are written under.</summary>
    public const string Category = "Blazor.DesignSystem.Components.Branding";

    public static readonly EventId RestrictedBrandEvent = new(1, "RestrictedBrand");
    public static readonly EventId UnrecognisedBrandEvent = new(2, "UnrecognisedBrand");
    public static readonly EventId EmbeddedViewIgnoredEvent = new(14, "GOVK014W");

    public const string OfficialMessage =
        "Brand 'official': the GOV.UK crown and GDS Transport font are legally restricted to genuine GOV.UK services. " +
        "Use this only for an official GOV.UK service. GDS Transport is not bundled - install the licensed font on the " +
        "host or text falls back to Arial.";

    public const string NhsMessage =
        "Brand 'nhs': the NHS identity ('NHS' letters and logo) is restricted to NHS organisations; non-NHS bodies need " +
        "permission from NHS England / DHSC. Use this only for a genuine NHS service. The NHS brand font (Frutiger) is " +
        "licensed to NHS organisations and is not bundled - text falls back to Arial.";

    /// <summary>The instance every component uses unless the app's services hold another.</summary>
    public static GovUkBrandWarnings Shared { get; } = new();

    private readonly ConcurrentDictionary<string, byte> _reported = new(StringComparer.Ordinal);

    /// <summary>Warns that a restricted identity is in use. Once for each brand.</summary>
    public void RestrictedBrand(GovUkBrand brand, ILogger? logger)
    {
        if (logger is null || !brand.IsRestricted() || !_reported.TryAdd("brand:" + brand, 0))
        {
            return;
        }
        logger.LogWarning(RestrictedBrandEvent, "{Message}", brand == GovUkBrand.Nhs ? NhsMessage : OfficialMessage);
    }

    /// <summary>Warns that a brand setting value was not recognised. Once for each value.</summary>
    public void UnrecognisedBrand(string value, ILogger? logger)
    {
        if (logger is null || !_reported.TryAdd("unknown:" + value, 0))
        {
            return;
        }
        LogUnrecognised(logger, value);
    }

    /// <summary>Warns that the embedded view is not offered with this brand. Once for each brand.</summary>
    public void EmbeddedViewIgnored(GovUkBrand brand, ILogger? logger)
    {
        if (logger is null || !_reported.TryAdd("embed:" + brand, 0))
        {
            return;
        }
        logger.LogWarning(
            EmbeddedViewIgnoredEvent,
            "[GOVK014W]: AllowEmbeddedView is ignored with brand '{Brand}': that identity's header and footer belong on every page, so no page offers the embedded view.",
            brand.ToSettingValue());
    }

    public static void LogUnrecognised(ILogger logger, string? value) =>
        logger.LogWarning(
            UnrecognisedBrandEvent,
            "Brand value '{Value}' is not recognised; using 'neutral'. The values are neutral, istanduk, nhs and official.",
            value);
}
