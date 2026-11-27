using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Blazor.DesignSystem.Components;

/// <summary>
/// The visual identity the library renders with.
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
    /// <c>official</c>: the GOV.UK identity (crown, wordmark, GDS Transport).
    /// Only genuine GOV.UK services may use it.
    /// </summary>
    Official
}

/// <summary>
/// Conversions between <see cref="GovUkBrand"/> and its setting values
/// (<c>neutral</c>, <c>istanduk</c>, <c>official</c>).
/// </summary>
public static class GovUkBrandExtensions
{
    /// <summary>The setting value for a brand: <c>neutral</c>, <c>istanduk</c> or <c>official</c>.</summary>
    public static string ToSettingValue(this GovUkBrand brand) => brand switch
    {
        GovUkBrand.IStandUK => "istanduk",
        GovUkBrand.Official => "official",
        _ => "neutral"
    };

    /// <summary>
    /// Reads a setting value. Unknown, empty or null values give <see cref="GovUkBrand.Neutral"/>,
    /// so a typing mistake can never switch on a restricted identity.
    /// </summary>
    public static GovUkBrand ParseBrand(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "istanduk" => GovUkBrand.IStandUK,
        "official" => GovUkBrand.Official,
        _ => GovUkBrand.Neutral
    };
}

/// <summary>
/// Library-wide settings, registered with <c>AddGovUkDesignSystem</c>.
/// </summary>
public class GovUkDesignSystemOptions
{
    /// <summary>The package's static web asset path, relative to the app's base href.</summary>
    public const string DefaultAssetBasePath = "_content/GovUK.Blazor.DesignSystem.Components";

    /// <summary>The brand to render with. Defaults to <see cref="GovUkBrand.Neutral"/>.</summary>
    public GovUkBrand Brand { get; set; } = GovUkBrand.Neutral;

    /// <summary>
    /// Where the library's static files are served from. Defaults to
    /// <see cref="DefaultAssetBasePath"/>; change it only if the files are hosted elsewhere.
    /// </summary>
    public string AssetBasePath { get; set; } = DefaultAssetBasePath;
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

    private GovUkDesignSystemOptions Options =>
        _options ??= Services.GetService<GovUkDesignSystemOptions>() ?? new GovUkDesignSystemOptions();

    /// <summary>The brand in effect for this component.</summary>
    protected GovUkBrand EffectiveBrand => Brand ?? CascadedBrand ?? Options.Brand;

    /// <summary>The URL of one of the library's static files.</summary>
    protected string Asset(string path) => $"{Options.AssetBasePath.TrimEnd('/')}/{path}";
}
