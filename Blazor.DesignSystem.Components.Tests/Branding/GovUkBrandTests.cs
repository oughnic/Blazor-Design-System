using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Blazor.DesignSystem.Components.Tests.StaticRendering;

namespace Blazor.DesignSystem.Components.Tests.Branding;

/// <summary>
/// The brand setting: neutral (default), istanduk, nhs and official.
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
    [InlineData("nhs", GovUkBrand.Nhs)]
    [InlineData("NHS", GovUkBrand.Nhs)]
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
    [InlineData(GovUkBrand.Nhs, "nhs")]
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
    public void Head_Nhs_LoadsTheRecolouredStylesheetInPlaceOfTheStockOne_AndNoNeutralOverlay()
    {
        var cut = Render<GovUkHead>(p => p.Add(x => x.Brand, GovUkBrand.Nhs));

        Assert.Equal(
            [Base + "css/govuk-frontend-nhs.min.css", Base + "css/blazor-design-system.css", Base + "css/overlay-nhs.css"],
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

        Assert.NotNull(cut.Find(".app-masthead img.app-masthead__logo"));
    }

    [Fact]
    public void Brand_CascadingValueOverridesOptions()
    {
        Services.AddGovUkDesignSystem(o => o.Brand = GovUkBrand.IStandUK);

        var cut = Render<CascadingValue<GovUkBrand?>>(p => p
            .Add(x => x.Value, GovUkBrand.Neutral)
            .AddChildContent<GovUkHeader>());

        Assert.NotNull(cut.Find(".app-masthead"));
        Assert.Empty(cut.FindAll("img.app-masthead__logo"));
    }

    [Fact]
    public void Brand_ParameterOverridesCascadingValue()
    {
        var cut = Render<CascadingValue<GovUkBrand?>>(p => p
            .Add(x => x.Value, GovUkBrand.IStandUK)
            .AddChildContent<GovUkHeader>(h => h.Add(x => x.Brand, GovUkBrand.Neutral)));

        Assert.NotNull(cut.Find(".app-masthead"));
        Assert.Empty(cut.FindAll("img.app-masthead__logo"));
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
        Assert.Contains("My service", cut.Find(".app-masthead__title").TextContent);
        Assert.DoesNotContain("app-masthead--nhs", cut.Markup);
    }

    [Fact]
    public void Header_Nhs_ShowsTheNhsLogoInTheSameMasthead()
    {
        var cut = Render<GovUkHeader>(p => p
            .Add(x => x.Brand, GovUkBrand.Nhs)
            .Add(x => x.OrganisationName, "Ignored")
            .Add(x => x.ProductName, "Find a service"));

        var logo = cut.Find("header .app-masthead.app-masthead--nhs .app-masthead__row a.app-masthead__title svg.app-masthead__nhs-logo");
        Assert.Equal("NHS", logo.GetAttribute("aria-label"));
        Assert.Equal("img", logo.GetAttribute("role"));
        Assert.Equal("0 0 200 80", logo.GetAttribute("viewBox"));
        Assert.Equal("currentColor", logo.QuerySelector("path")!.GetAttribute("fill"));
        Assert.StartsWith("M200 0v80H0V0h200Z", logo.QuerySelector("path")!.GetAttribute("d"));
        Assert.Equal("Find a service", cut.Find(".app-masthead__title").TextContent.Trim());
        Assert.DoesNotContain("GOV.UK", cut.Markup);
        Assert.Empty(cut.FindAll("img"));
    }

    [Theory]
    [InlineData(GovUkBrand.Neutral)]
    [InlineData(GovUkBrand.IStandUK)]
    [InlineData(GovUkBrand.Nhs)]
    public void Header_EveryBrandButOfficial_UsesThePluginMasthead(GovUkBrand brand)
    {
        var cut = Render<GovUkHeader>(p => p.Add(x => x.Brand, brand));

        Assert.NotNull(cut.Find("header > div.app-masthead > div.app-masthead__row.govuk-width-container > a.app-masthead__title"));
        Assert.Empty(cut.FindAll(".govuk-header"));
        Assert.DoesNotContain("govuk-generic-header", cut.Markup);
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
        Assert.Empty(cut.FindAll(".app-masthead"));
    }

    [Theory]
    [InlineData(GovUkBrand.Neutral)]
    [InlineData(GovUkBrand.IStandUK)]
    [InlineData(GovUkBrand.Nhs)]
    public void Footer_NotOfficial_ShowsOnlyTheCallersLicenceAndCopyright(GovUkBrand brand)
    {
        var cut = Render<GovUkFooter>(p => p
            .Add(x => x.Brand, brand)
            .Add(x => x.LicenceText, "© 2026 Example Council")
            .Add(x => x.CopyrightText, "Example Council")
            .Add(x => x.CopyrightUrl, "/copyright"));

        Assert.Equal("© 2026 Example Council", cut.Find(".govuk-footer__licence-description").TextContent.Trim());
        var copyright = cut.Find(".govuk-footer__meta-item:not(.govuk-footer__meta-item--grow) a.govuk-footer__link");
        Assert.Equal("Example Council", copyright.TextContent);
        Assert.Equal("/copyright", copyright.GetAttribute("href"));
        // never the crest class, the crown, the OGL statement or Crown copyright
        Assert.DoesNotContain("govuk-footer__copyright-logo", cut.Markup);
        Assert.DoesNotContain("govuk-footer__crown", cut.Markup);
        Assert.DoesNotContain("Open Government Licence", cut.Markup);
        Assert.DoesNotContain("Crown copyright", cut.Markup);
        Assert.Empty(cut.FindAll("svg"));
    }

    [Theory]
    [InlineData(GovUkBrand.Neutral)]
    [InlineData(GovUkBrand.IStandUK)]
    [InlineData(GovUkBrand.Nhs)]
    public void Footer_NotOfficial_SaysNothingByDefault(GovUkBrand brand)
    {
        var cut = Render<GovUkFooter>(p => p.Add(x => x.Brand, brand));

        Assert.Empty(cut.FindAll(".govuk-footer__licence-description"));
        Assert.Empty(cut.FindAll("a"));
        Assert.Empty(cut.FindAll("svg"));
        Assert.Equal(string.Empty, cut.Find(".govuk-footer__meta").TextContent.Trim());
    }

    [Fact]
    public void Footer_NotOfficial_CopyrightWithoutAUrl_IsPlainText()
    {
        var cut = Render<GovUkFooter>(p => p.Add(x => x.CopyrightText, "© 2026 Example Council"));

        Assert.Empty(cut.FindAll("a"));
        Assert.Contains("© 2026 Example Council", cut.Find(".govuk-footer__meta-item:not(.govuk-footer__meta-item--grow)").TextContent);
    }

    [Fact]
    public void Footer_Official_AlwaysShowsTheOpenGovernmentLicenceAndCrownCopyright()
    {
        // The caller's own text does not replace them.
        var cut = Render<GovUkFooter>(p => p
            .Add(x => x.Brand, GovUkBrand.Official)
            .Add(x => x.LicenceText, "Our own licence")
            .Add(x => x.CopyrightText, "Our own copyright"));

        var licence = cut.Find(".govuk-footer__licence-description");
        Assert.Contains("All content is available under the", licence.TextContent);
        Assert.Contains("except where otherwise stated", licence.TextContent);
        var ogl = licence.QuerySelector("a.govuk-footer__link")!;
        Assert.Equal("Open Government Licence v3.0", ogl.TextContent);
        Assert.Equal("license", ogl.GetAttribute("rel"));
        Assert.Equal("https://www.nationalarchives.gov.uk/doc/open-government-licence/version/3/", ogl.GetAttribute("href"));
        Assert.Equal("true", cut.Find("svg.govuk-footer__licence-logo").GetAttribute("aria-hidden"));

        var crown = cut.Find("a.govuk-footer__link.govuk-footer__copyright-logo");
        Assert.Equal("© Crown copyright", crown.TextContent);
        Assert.EndsWith("/crown-copyright/", crown.GetAttribute("href"));

        Assert.DoesNotContain("Our own", cut.Markup);
    }

    [Fact]
    public void Footer_Official_HasNoCrown_TheCrownIsOnlyInTheHeaderLogo()
    {
        var cut = Render<GovUkFooter>(p => p.Add(x => x.Brand, GovUkBrand.Official));

        Assert.Empty(cut.FindAll(".govuk-footer__crown"));
        Assert.Single(cut.FindAll("svg"));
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

    private static string WwwRoot() => VendoredFilesTests.WwwRoot();

    [Fact]
    public void BundledGovUkFrontend_Is_6_6_0()
    {
        var css = File.ReadAllText(Path.Combine(WwwRoot(), "css", "govuk-frontend.min.css"));
        var js = File.ReadAllText(Path.Combine(WwwRoot(), "js", "govuk-frontend.min.js"));

        Assert.Contains("--govuk-frontend-version:\"6.6.0\"", css);
        Assert.StartsWith("const version=\"6.6.0\"", js);
    }

    [Fact]
    public void NhsStylesheet_IsTheSameReleaseRecoloured_WithNoFontFile()
    {
        var css = File.ReadAllText(Path.Combine(WwwRoot(), "css", "govuk-frontend-nhs.min.css"));

        Assert.Contains("--govuk-frontend-version: \"6.6.0\"", css);
        Assert.Contains("\"Frutiger W01\",arial,sans-serif", css);
        Assert.DoesNotContain("@font-face", css);
        Assert.DoesNotContain("GDS Transport", css);
    }

    [Fact]
    public void OfficialStylesheet_HidesTheCrest_AndBundlesNoFont()
    {
        var css = System.Text.RegularExpressions.Regex.Replace(
            File.ReadAllText(Path.Combine(WwwRoot(), "css", "brand-official.css")),
            @"/\*.*?\*/", string.Empty, System.Text.RegularExpressions.RegexOptions.Singleline);

        Assert.Contains(".govuk-footer__copyright-logo::before", css);
        Assert.Contains("display: none", css);
        Assert.DoesNotContain("@font-face", css);
        Assert.DoesNotContain("url(", css);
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

    #region Warnings

    private CapturingLoggerFactory UseLog()
    {
        var log = new CapturingLoggerFactory();
        Services.AddSingleton<ILoggerFactory>(log);
        // Its own "once per process" record, so that other tests cannot use it up.
        Services.AddSingleton(new GovUkBrandWarnings());
        return log;
    }

    [Fact]
    public void RestrictedBrand_FromOptions_IsLoggedOnce()
    {
        var log = UseLog();
        Services.AddGovUkDesignSystem(o => o.Brand = GovUkBrand.Official);

        Render<GovUkHead>();
        Render<GovUkHeader>();
        Render<GovUkFooter>();
        Render<GovUkHeader>();

        var entry = Assert.Single(log.Entries);
        Assert.Equal(LogLevel.Warning, entry.Level);
        Assert.StartsWith("Brand 'official': the GOV.UK crown and GDS Transport font are legally restricted to genuine GOV.UK services.", entry.Message);
        Assert.Contains("GDS Transport is not bundled", entry.Message);
        Assert.Contains("falls back to Arial", entry.Message);
    }

    [Fact]
    public void RestrictedBrand_FromACascadingValue_IsLogged()
    {
        var log = UseLog();

        Render<CascadingValue<GovUkBrand?>>(p => p
            .Add(x => x.Value, GovUkBrand.Nhs)
            .AddChildContent<GovUkHeader>());

        var message = Assert.Single(log.Warnings);
        Assert.StartsWith("Brand 'nhs': the NHS identity ('NHS' letters and logo) is restricted to NHS organisations", message);
        Assert.Contains("permission from NHS England / DHSC", message);
        Assert.Contains("Frutiger", message);
    }

    [Fact]
    public void RestrictedBrand_FromAParameter_IsLogged()
    {
        var log = UseLog();

        Render<GovUkFooter>(p => p.Add(x => x.Brand, GovUkBrand.Official));

        Assert.StartsWith("Brand 'official'", Assert.Single(log.Warnings));
    }

    [Fact]
    public void RestrictedBrands_AreEachLoggedOnce()
    {
        var log = UseLog();

        for (var i = 0; i < 3; i++)
        {
            Render<GovUkHeader>(p => p.Add(x => x.Brand, GovUkBrand.Official));
            Render<GovUkHeader>(p => p.Add(x => x.Brand, GovUkBrand.Nhs));
        }

        Assert.Equal(2, log.Warnings.Count());
        Assert.Single(log.Warnings, m => m.StartsWith("Brand 'official'"));
        Assert.Single(log.Warnings, m => m.StartsWith("Brand 'nhs'"));
    }

    [Theory]
    [InlineData(GovUkBrand.Neutral)]
    [InlineData(GovUkBrand.IStandUK)]
    public void UnrestrictedBrands_LogNothing(GovUkBrand brand)
    {
        var log = UseLog();
        Services.AddGovUkDesignSystem(o => o.Brand = brand);

        Render<GovUkHead>();
        Render<GovUkHeader>();
        Render<GovUkFooter>();

        Assert.Empty(log.Entries);
    }

    [Fact]
    public async Task RestrictedBrand_WithNoLoggingRegistered_StillRenders()
    {
        var document = await StaticRenderer.RenderAsync<GovUkHeader>(
            StaticRenderer.Parameters(("Brand", (GovUkBrand?)GovUkBrand.Nhs)));

        Assert.NotNull(document.QuerySelector(".app-masthead--nhs"));
    }

    [Fact]
    public void UseBrand_UnknownValue_FallsBackToNeutral_AndIsLoggedByName()
    {
        var log = UseLog();
        Services.AddGovUkDesignSystem(o => o.UseBrand("offical"));

        var cut = Render<GovUkHead>();
        Render<GovUkHeader>();

        Assert.Contains(Base + "css/overlay-neutral.css", Stylesheets(cut));
        var message = Assert.Single(log.Warnings);
        Assert.Equal("Brand value 'offical' is not recognised; using 'neutral'. The values are neutral, istanduk, nhs and official.", message);
    }

    [Theory]
    [InlineData("istanduk", GovUkBrand.IStandUK, null)]
    [InlineData("NHS", GovUkBrand.Nhs, null)]
    [InlineData("", GovUkBrand.Neutral, null)]
    [InlineData(null, GovUkBrand.Neutral, null)]
    [InlineData("gov.uk", GovUkBrand.Neutral, "gov.uk")]
    public void UseBrand_ReadsSettingValues_AndKeepsAnUnknownOne(string? value, GovUkBrand expected, string? unrecognised)
    {
        var options = new GovUkDesignSystemOptions().UseBrand(value);

        Assert.Equal(expected, options.Brand);
        Assert.Equal(unrecognised, options.UnrecognisedBrandValue);
    }

    [Fact]
    public void SettingTheBrandDirectly_ClearsAnEarlierUnknownValue()
    {
        var options = new GovUkDesignSystemOptions().UseBrand("gov.uk");

        options.Brand = GovUkBrand.IStandUK;

        Assert.Null(options.UnrecognisedBrandValue);
    }

    [Fact]
    public void ParseBrand_WithALogger_NamesAnUnknownValue_ButNotAMissingOne()
    {
        var log = new CapturingLoggerFactory();
        var logger = log.CreateLogger("Blazor.DesignSystem.Components.Branding");

        Assert.Equal(GovUkBrand.Neutral, GovUkBrandExtensions.ParseBrand("crown", logger));
        Assert.Equal(GovUkBrand.Neutral, GovUkBrandExtensions.ParseBrand(null, logger));
        Assert.Equal(GovUkBrand.Neutral, GovUkBrandExtensions.ParseBrand(" ", logger));
        Assert.Equal(GovUkBrand.Nhs, GovUkBrandExtensions.ParseBrand("nhs", logger));

        Assert.Contains("'crown'", Assert.Single(log.Warnings));
    }

    [Theory]
    [InlineData("neutral", true, GovUkBrand.Neutral)]
    [InlineData("nhs", true, GovUkBrand.Nhs)]
    [InlineData("gov.uk", false, GovUkBrand.Neutral)]
    [InlineData(null, false, GovUkBrand.Neutral)]
    public void TryParseBrand_SaysWhetherTheValueWasRecognised(string? value, bool recognised, GovUkBrand expected)
    {
        Assert.Equal(recognised, GovUkBrandExtensions.TryParseBrand(value, out var brand));
        Assert.Equal(expected, brand);
    }

    [Theory]
    [InlineData(GovUkBrand.Neutral, false)]
    [InlineData(GovUkBrand.IStandUK, false)]
    [InlineData(GovUkBrand.Official, true)]
    [InlineData(GovUkBrand.Nhs, true)]
    public void IsRestricted_IsTrueForOfficialAndNhs(GovUkBrand brand, bool expected)
    {
        Assert.Equal(expected, brand.IsRestricted());
    }

    #endregion

    #region Embedded view

    private IEnumerable<string?> HeadScripts(GovUkBrand brand, bool allow)
    {
        Services.AddGovUkDesignSystem(o =>
        {
            o.Brand = brand;
            o.AllowEmbeddedView = allow;
        });
        return Render<GovUkHead>().FindAll("script").Select(script => script.GetAttribute("src"));
    }

    [Fact]
    public void EmbeddedView_IsOffByDefault()
    {
        Assert.False(new GovUkDesignSystemOptions().AllowEmbeddedView);
        Assert.Empty(Render<GovUkHead>().FindAll("script"));
    }

    [Theory]
    [InlineData(GovUkBrand.Neutral)]
    [InlineData(GovUkBrand.IStandUK)]
    public void EmbeddedView_WhenOn_LoadsTheScriptInTheHead_NotDeferred(GovUkBrand brand)
    {
        UseLog();
        Services.AddGovUkDesignSystem(o =>
        {
            o.Brand = brand;
            o.AllowEmbeddedView = true;
        });

        var scripts = Render<GovUkHead>().FindAll("script");

        // embed.js first: it decides; embed-forms.js then carries embed=1 through forms.
        Assert.Equal([Base + "js/embed.js", Base + "js/embed-forms.js"], scripts.Select(script => script.GetAttribute("src")));
        Assert.All(scripts, script =>
        {
            Assert.False(script.HasAttribute("defer"));
            Assert.False(script.HasAttribute("async"));
            Assert.False(script.HasAttribute("type"));
        });
    }

    [Theory]
    [InlineData(GovUkBrand.Official, "official")]
    [InlineData(GovUkBrand.Nhs, "nhs")]
    public void EmbeddedView_IsIgnoredWithARestrictedBrand_AndSaysSo(GovUkBrand brand, string name)
    {
        var log = UseLog();

        Assert.Empty(HeadScripts(brand, allow: true));
        Render<GovUkHead>();

        var entry = Assert.Single(log.Entries, e => e.Event.Name == "GOVK014W");
        Assert.Equal(LogLevel.Warning, entry.Level);
        Assert.Equal(
            $"[GOVK014W]: AllowEmbeddedView is ignored with brand '{name}': that identity's header and footer belong on every page, so no page offers the embedded view.",
            entry.Message);
    }

    [Fact]
    public void EmbeddedView_Off_WithARestrictedBrand_SaysNothingAboutEmbedding()
    {
        var log = UseLog();

        Assert.Empty(HeadScripts(GovUkBrand.Official, allow: false));

        Assert.DoesNotContain(log.Entries, e => e.Event.Name == "GOVK014W");
    }

    [Fact]
    public void EmbeddedView_StylesHideTheFurniture_ButNotTheSkipLinkOrContent()
    {
        var css = File.ReadAllText(Path.Combine(WwwRoot(), "css", "blazor-design-system.css"));
        var rule = css[css.IndexOf(".app-embed .govuk-template__header", StringComparison.Ordinal)..];
        rule = rule[..(rule.IndexOf('}') + 1)];

        Assert.Contains(".app-embed .app-masthead", rule);
        Assert.Contains(".app-embed .govuk-service-navigation", rule);
        Assert.Contains(".app-embed .govuk-phase-banner", rule);
        Assert.Contains(".app-embed .govuk-template__footer", rule);
        Assert.Contains("display: none", rule);
        Assert.DoesNotContain("skip-link", rule);
        Assert.DoesNotContain("govuk-main-wrapper", rule);
    }

    [Fact]
    public void EmbeddedView_FormsScript_OnlyActsInTheEmbeddedView()
    {
        var script = File.ReadAllText(Path.Combine(WwwRoot(), "js", "embed-forms.js"));

        // It leaves the decision to embed.js: nothing happens unless that set the class.
        Assert.Contains("if (!embedded()) return;", script);
        Assert.Contains("url.origin !== window.location.origin", script);
        Assert.Contains("url.searchParams.set('embed', '1')", script);
    }

    #endregion
}
