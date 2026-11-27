using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Blazor.DesignSystem.Components;

/// <summary>
/// The visual identity the library renders with. The rules follow the iStandUK DITA plugin
/// <c>org.istanduk.gov-uk</c>, which is their source.
/// </summary>
public enum GovUkBrand
{
    /// <summary>
    /// <c>neutral</c> (the default): system fonts, no crown, no "GOV.UK" wordmark.
    /// Safe for any service.
    /// </summary>
    Neutral,

    /// <summary>
    /// <c>istanduk</c>: the neutral guarantees plus the iStandUK logo, brand blue and white masthead.
    /// </summary>
    IStandUK,

    /// <summary>
    /// <c>official</c>: the GOV.UK identity (crown and wordmark in the header, the Open
    /// Government Licence and Crown copyright in the footer). Only genuine GOV.UK services
    /// may use it. GDS Transport is not bundled.
    /// </summary>
    Official,

    /// <summary>
    /// <c>nhs</c>: the NHS palette and logo on GOV.UK Design System components. Only NHS
    /// organisations may use it. Frutiger is not bundled.
    /// </summary>
    Nhs
}

/// <summary>
/// Conversions between <see cref="GovUkBrand"/> and its setting values
/// (<c>neutral</c>, <c>istanduk</c>, <c>nhs</c>, <c>official</c>).
/// </summary>
public static class GovUkBrandExtensions
{
    /// <summary>The setting value for a brand: <c>neutral</c>, <c>istanduk</c>, <c>nhs</c> or <c>official</c>.</summary>
    public static string ToSettingValue(this GovUkBrand brand) => brand switch
    {
        GovUkBrand.IStandUK => "istanduk",
        GovUkBrand.Official => "official",
        GovUkBrand.Nhs => "nhs",
        _ => "neutral"
    };

    /// <summary>
    /// Whether the brand is an identity that only its owner may use: <c>official</c>
    /// (GOV.UK services) and <c>nhs</c> (NHS organisations). The library logs a warning
    /// when one is used, and the embedded view is not offered with them.
    /// </summary>
    public static bool IsRestricted(this GovUkBrand brand) =>
        brand is GovUkBrand.Official or GovUkBrand.Nhs;

    /// <summary>
    /// Reads a setting value. Returns false, and <see cref="GovUkBrand.Neutral"/>, when the
    /// value is not one of the setting values (including when it is empty or null).
    /// </summary>
    public static bool TryParseBrand(string? value, out GovUkBrand brand)
    {
        switch (value?.Trim().ToLowerInvariant())
        {
            case "neutral":
                brand = GovUkBrand.Neutral;
                return true;
            case "istanduk":
                brand = GovUkBrand.IStandUK;
                return true;
            case "official":
                brand = GovUkBrand.Official;
                return true;
            case "nhs":
                brand = GovUkBrand.Nhs;
                return true;
            default:
                brand = GovUkBrand.Neutral;
                return false;
        }
    }

    /// <summary>
    /// Reads a setting value. Unknown, empty or null values give <see cref="GovUkBrand.Neutral"/>,
    /// so a typing mistake can never switch on a restricted identity. This overload says
    /// nothing about an unknown value: use <see cref="ParseBrand(string?, ILogger)"/>, or
    /// <see cref="GovUkDesignSystemOptions.UseBrand(string?)"/> at start-up, to have it logged.
    /// </summary>
    public static GovUkBrand ParseBrand(string? value)
    {
        TryParseBrand(value, out var brand);
        return brand;
    }

    /// <summary>
    /// Reads a setting value and logs a warning naming the value when it is not recognised.
    /// An empty or null value means "not set": it gives <see cref="GovUkBrand.Neutral"/>
    /// with no warning.
    /// </summary>
    public static GovUkBrand ParseBrand(string? value, ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        if (!TryParseBrand(value, out var brand) && !string.IsNullOrWhiteSpace(value))
        {
            GovUkBrandWarnings.LogUnrecognised(logger, value);
        }
        return brand;
    }
}

/// <summary>
/// Library-wide settings, registered with <c>AddGovUkDesignSystem</c>.
/// </summary>
public class GovUkDesignSystemOptions
{
    /// <summary>The package's static web asset path, relative to the app's base href.</summary>
    public const string DefaultAssetBasePath = "_content/GovUK.Blazor.DesignSystem.Components";

    private GovUkBrand _brand = GovUkBrand.Neutral;

    /// <summary>The brand to render with. Defaults to <see cref="GovUkBrand.Neutral"/>.</summary>
    public GovUkBrand Brand
    {
        get => _brand;
        set
        {
            _brand = value;
            UnrecognisedBrandValue = null;
        }
    }

    /// <summary>
    /// The value given to <see cref="UseBrand(string?)"/> when it was not a brand's setting
    /// value; otherwise null. The library logs it as a warning the first time a branded
    /// component renders.
    /// </summary>
    public string? UnrecognisedBrandValue { get; private set; }

    /// <summary>
    /// Sets the brand from a setting value (<c>neutral</c>, <c>istanduk</c>, <c>nhs</c>,
    /// <c>official</c>), for example from configuration. An unrecognised value gives
    /// <see cref="GovUkBrand.Neutral"/> and is kept in <see cref="UnrecognisedBrandValue"/>
    /// so that it is logged as a warning; an empty or null value gives neutral silently.
    /// </summary>
    public GovUkDesignSystemOptions UseBrand(string? settingValue)
    {
        var recognised = GovUkBrandExtensions.TryParseBrand(settingValue, out var brand);
        _brand = brand;
        UnrecognisedBrandValue = recognised || string.IsNullOrWhiteSpace(settingValue) ? null : settingValue;
        return this;
    }

    /// <summary>
    /// Where the library's static files are served from. Defaults to
    /// <see cref="DefaultAssetBasePath"/>; change it only if the files are hosted elsewhere.
    /// </summary>
    public string AssetBasePath { get; set; } = DefaultAssetBasePath;

    /// <summary>
    /// Offers the embedded view (the plugin's <c>govuk.embed</c>). Off by default. When on,
    /// a page shown inside a frame and opened with <c>?embed=1</c> shows its content without
    /// the header, service navigation, phase banner or footer, and its links stay in the
    /// frame. Ignored, with a logged warning, for the <c>official</c> and <c>nhs</c> brands.
    /// The host app must itself allow the framing (<c>frame-ancestors</c>).
    /// </summary>
    public bool AllowEmbeddedView { get; set; }
}

/// <summary>
/// Base class for components whose markup depends on the brand. The brand is taken from,
/// in order: the component's own <see cref="Brand"/> parameter, a cascading
/// <see cref="GovUkBrand"/> value, the registered <see cref="GovUkDesignSystemOptions"/>,
/// and finally <see cref="GovUkBrand.Neutral"/>.
/// </summary>
public abstract class GovUkBrandedComponentBase : ComponentBase
{
    [Inject]
    private IServiceProvider Services { get; set; } = default!;

    /// <summary>
    /// The brand for this component. Leave unset to use the cascaded or registered brand.
    /// </summary>
    [Parameter]
    public GovUkBrand? Brand { get; set; }

    [CascadingParameter]
    private GovUkBrand? CascadedBrand { get; set; }

    private GovUkDesignSystemOptions? _options;
    private GovUkBrandWarnings? _warnings;
    private ILogger? _logger;
    private bool _loggerResolved;

    /// <summary>The registered settings, or the defaults when none were registered.</summary>
    protected GovUkDesignSystemOptions Options =>
        _options ??= Services.GetService<GovUkDesignSystemOptions>() ?? new GovUkDesignSystemOptions();

    /// <summary>The brand in effect for this component.</summary>
    protected GovUkBrand EffectiveBrand => Brand ?? CascadedBrand ?? Options.Brand;

    /// <summary>
    /// Whether the embedded view is offered here: the option is on and the brand allows it.
    /// </summary>
    protected bool EmbeddedViewOffered => Options.AllowEmbeddedView && !EffectiveBrand.IsRestricted();

    /// <summary>The URL of one of the library's static files.</summary>
    protected string Asset(string path) => $"{Options.AssetBasePath.TrimEnd('/')}/{path}";

    /// <summary>
    /// The app's logger for brand warnings, or null when the app registered no logging.
    /// </summary>
    private ILogger? Logger
    {
        get
        {
            if (!_loggerResolved)
            {
                _logger = Services.GetService<ILoggerFactory>()?.CreateLogger(GovUkBrandWarnings.Category);
                _loggerResolved = true;
            }
            return _logger;
        }
    }

    private GovUkBrandWarnings Warnings =>
        _warnings ??= Services.GetService<GovUkBrandWarnings>() ?? GovUkBrandWarnings.Shared;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();

        // Whichever way the brand was set (options, cascading value or parameter), a
        // restricted identity is reported once per process.
        var brand = EffectiveBrand;
        if (brand.IsRestricted())
        {
            Warnings.RestrictedBrand(brand, Logger);
        }
        if (Options.UnrecognisedBrandValue is { } value)
        {
            Warnings.UnrecognisedBrand(value, Logger);
        }
    }

    /// <summary>
    /// Reports that the embedded view was asked for with a brand that does not offer it
    /// (the plugin's GOVK014W). Once per process for each brand.
    /// </summary>
    protected void ReportEmbeddedViewIgnored()
    {
        if (Options.AllowEmbeddedView && EffectiveBrand.IsRestricted())
        {
            Warnings.EmbeddedViewIgnored(EffectiveBrand, Logger);
        }
    }
}
