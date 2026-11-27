using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Blazor.DesignSystem.Components.Tests.StaticRendering;

namespace Blazor.DesignSystem.Components.Tests.Branding;

/// <summary>
/// The brand setting: neutral (default), istanduk and official.
/// </summary>
public class GovUkBrandTests : BunitContext
{
    private const string Base = "_content/GovUK.Blazor.DesignSystem.Components/";

    #region Setting values

    [Theory]
    [InlineData("neutral", GovUkBrand.Neutral)]
    [InlineData("istanduk", GovUkBrand.IStandUK)]
    [InlineData("IStandUK", GovUkBrand.IStandUK)]
    [InlineData(" official ", GovUkBrand.Official)]
    [InlineData("", GovUkBrand.Neutral)]
    [InlineData(null, GovUkBrand.Neutral)]
    [InlineData("gov.uk", GovUkBrand.Neutral)]
    public void ParseBrand_ReadsSettingValues_AndFallsBackToNeutral(string? value, GovUkBrand expected)
    {
        Assert.Equal(expected, GovUkBrandExtensions.ParseBrand(value));
    }

    [Theory]
    [InlineData(GovUkBrand.Neutral, "neutral")]
    [InlineData(GovUkBrand.IStandUK, "istanduk")]
    [InlineData(GovUkBrand.Official, "official")]
    public void ToSettingValue_GivesTheSettingValue(GovUkBrand brand, string expected)
    {
        Assert.Equal(expected, brand.ToSettingValue());
    }

    [Fact]
    public void Options_DefaultToNeutral()
    {
        Assert.Equal(GovUkBrand.Neutral, new GovUkDesignSystemOptions().Brand);
    }

    #endregion

    #region Stylesheets

    private static string[] Stylesheets(IRenderedComponent<GovUkHead> cut) =>
        cut.FindAll("link[rel='stylesheet']").Select(l => l.GetAttribute("href")!).ToArray();

    [Fact]
    public void Head_Default_LoadsNeutralOverlay_AndNothingRestricted()
    {
        var cut = Render<GovUkHead>();

        Assert.Equal(
            [Base + "css/govuk-frontend.min.css", Base + "css/blazor-design-system.css", Base + "css/overlay-neutral.css"],
            Stylesheets(cut));
    }

    [Fact]
    public void Head_IStandUK_LoadsNeutralThenIStandUKOverlay()
    {
        var cut = Render<GovUkHead>(p => p.Add(x => x.Brand, GovUkBrand.IStandUK));

        Assert.Equal(
            [Base + "css/govuk-frontend.min.css", Base + "css/blazor-design-system.css", Base + "css/overlay-neutral.css", Base + "css/overlay-istanduk.css"],
            Stylesheets(cut));
    }

    [Fact]
    public void Head_Official_LoadsOfficialStylesheet_AndNoNeutralOverlay()
    {
        var cut = Render<GovUkHead>(p => p.Add(x => x.Brand, GovUkBrand.Official));

        Assert.Equal(
            [Base + "css/govuk-frontend.min.css", Base + "css/blazor-design-system.css", Base + "css/brand-official.css"],
            Stylesheets(cut));
    }

    [Fact]
    public void Scripts_LoadGovUkFrontendAsAModule()
    {
        var cut = Render<GovUkScripts>();

        var module = cut.Find("script[type='module']");
        Assert.Equal(Base + "js/govuk-init.js", module.GetAttribute("src"));
        Assert.Equal(Base + "js/govuk-accessibility.js", cut.Find("script:not([type])").GetAttribute("src"));
    }

    [Fact]
    public void Scripts_CanLeaveOutTheBlazorHelpers()
    {
        var cut = Render<GovUkScripts>(p => p.Add(x => x.IncludeBlazorHelpers, false));

        Assert.Single(cut.FindAll("script"));
    }

    #endregion

    #region Where the brand comes from

    [Fact]
    public void Brand_ComesFromRegisteredOptions()
    {
        Services.AddGovUkDesignSystem(o => o.Brand = GovUkBrand.IStandUK);

        var cut = Render<GovUkHeader>();

        Assert.NotNull(cut.Find(".app-masthead"));
    }

    [Fact]
    public void Brand_CascadingValueOverridesOptions()
    {
        Services.AddGovUkDesignSystem(o => o.Brand = GovUkBrand.IStandUK);

        var cut = Render<CascadingValue<GovUkBrand?>>(p => p
            .Add(x => x.Value, GovUkBrand.Neutral)
            .AddChildContent<GovUkHeader>());

        Assert.NotNull(cut.Find(".govuk-generic-header"));
        Assert.Empty(cut.FindAll(".app-masthead"));
    }

    [Fact]
    public void Brand_ParameterOverridesCascadingValue()
    {
        var cut = Render<CascadingValue<GovUkBrand?>>(p => p
            .Add(x => x.Value, GovUkBrand.IStandUK)
            .AddChildContent<GovUkHeader>(h => h.Add(x => x.Brand, GovUkBrand.Neutral)));

        Assert.NotNull(cut.Find(".govuk-generic-header"));
    }

    [Fact]
    public void AssetBasePath_CanBeChanged()
    {
        Services.AddGovUkDesignSystem(o => o.AssetBasePath = "/static/govuk/");

        var cut = Render<GovUkHead>();

        Assert.Equal("/static/govuk/css/govuk-frontend.min.css", Stylesheets(cut)[0]);
    }

    #endregion

    #region Header and footer per brand

    [Fact]
    public void Header_Neutral_HasNoCrownNoWordmarkNoLogoImage()
    {
        var cut = Render<GovUkHeader>(p => p.Add(x => x.ProductName, "My service"));

        Assert.DoesNotContain("GOV.UK", cut.Markup);
        Assert.Empty(cut.FindAll("svg"));
        Assert.Empty(cut.FindAll("img"));
        Assert.Contains("My service", cut.Find(".govuk-generic-header__homepage-link").TextContent);
    }

    [Fact]
    public void Header_IStandUK_ShowsTheLogoInTheMasthead()
    {
        var cut = Render<GovUkHeader>(p => p
            .Add(x => x.Brand, GovUkBrand.IStandUK)
            .Add(x => x.ProductName, "Service finder"));

        var logo = cut.Find("header .app-masthead a.app-masthead__title img.app-masthead__logo");
        Assert.Equal(Base + "brand/istanduk/istanduk-logo.svg", logo.GetAttribute("src"));
        Assert.Equal("iStandUK", logo.GetAttribute("alt"));
        Assert.Contains("Service finder", cut.Find(".app-masthead__title").TextContent);
        Assert.NotNull(cut.Find(".app-masthead__row.govuk-width-container"));
        Assert.DoesNotContain("GOV.UK", cut.Markup);
        Assert.Empty(cut.FindAll("svg"));
    }

    [Fact]
    public void Header_Official_ShowsTheGovUkLogo()
    {
        var cut = Render<GovUkHeader>(p => p
            .Add(x => x.Brand, GovUkBrand.Official)
            .Add(x => x.ProductName, "Product"));

        var logo = cut.Find("header .govuk-header a.govuk-header__homepage-link svg.govuk-header__logotype");
        Assert.Equal("GOV.UK", logo.GetAttribute("aria-label"));
        Assert.Equal("0 0 324 60", logo.GetAttribute("viewBox"));
        Assert.Equal("Product", cut.Find(".govuk-header__product-name").TextContent.Trim());
    }

    [Theory]
    [InlineData(GovUkBrand.Neutral)]
    [InlineData(GovUkBrand.IStandUK)]
    public void Footer_NotOfficial_HasNoCrown(GovUkBrand brand)
    {
        var cut = Render<GovUkFooter>(p => p.Add(x => x.Brand, brand));

        Assert.Empty(cut.FindAll(".govuk-footer__crown"));
        Assert.Empty(cut.FindAll("svg"));
    }

    [Fact]
    public void Footer_Official_HasTheCrown()
    {
        var cut = Render<GovUkFooter>(p => p.Add(x => x.Brand, GovUkBrand.Official));

        Assert.Equal("0 0 64 60", cut.Find("svg.govuk-footer__crown").GetAttribute("viewBox"));
    }

    [Fact]
    public async Task Header_IStandUK_RendersStatically()
    {
        var document = await StaticRenderer.RenderAsync<GovUkHeader>(
            StaticRenderer.Parameters(("ProductName", "Service finder")),
            services => services.AddGovUkDesignSystem(o => o.Brand = GovUkBrand.IStandUK));

        Assert.Single(document.QuerySelectorAll("header"));
        Assert.NotNull(document.QuerySelector("img.app-masthead__logo"));
    }

    #endregion

    #region The vendored files

    private static string WwwRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Blazor.DesignSystem.sln")))
        {
            directory = directory.Parent;
        }
        Assert.NotNull(directory);
        return Path.Combine(directory!.FullName, "Blazor.DesignSystem.Components", "wwwroot");
    }

    [Fact]
    public void BundledGovUkFrontend_Is_6_6_0()
    {
        var css = File.ReadAllText(Path.Combine(WwwRoot(), "css", "govuk-frontend.min.css"));
        var js = File.ReadAllText(Path.Combine(WwwRoot(), "js", "govuk-frontend.min.js"));

        Assert.Contains("--govuk-frontend-version:\"6.6.0\"", css);
        Assert.StartsWith("const version=\"6.6.0\"", js);
    }

    [Fact]
    public void NeutralOverlay_NeverFetchesTheRestrictedFontOrCrest()
    {
        var overlay = File.ReadAllText(Path.Combine(WwwRoot(), "css", "overlay-neutral.css"));

        Assert.DoesNotContain("url(", overlay);
        Assert.Contains("local(\"Arial\")", overlay);
    }

    [Fact]
    public void InitScript_OnlyHandsOverComponentsThatAreNotBlazorDriven()
    {
        var script = File.ReadAllText(Path.Combine(WwwRoot(), "js", "govuk-init.js"));
        var imports = script[script.IndexOf("import {", StringComparison.Ordinal)..script.IndexOf("} from", StringComparison.Ordinal)];

        Assert.Contains("ServiceNavigation", imports);
        Assert.Contains("Radios", imports);
        // These carry data-module but are driven by Blazor event handlers in this library.
        Assert.DoesNotContain("Accordion", imports);
        Assert.DoesNotContain("Tabs", imports);
        Assert.DoesNotContain("CharacterCount", imports);
        Assert.DoesNotContain("PasswordInput", imports);
        Assert.DoesNotContain("initAll", imports);
    }

    #endregion
}
