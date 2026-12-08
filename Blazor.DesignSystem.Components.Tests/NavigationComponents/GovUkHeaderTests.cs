using Bunit;
using Microsoft.AspNetCore.Components;
using Blazor.DesignSystem.Components;
using Xunit;

namespace Blazor.DesignSystem.Components.Tests.NavigationComponents;

/// <summary>
/// Unit tests for GovUkHeader and GovUkHeaderNavItem components covering rendering and accessibility.
/// These use the default (neutral) brand; the other brands are covered in GovUkBrandTests.
/// </summary>
public class GovUkHeaderTests : BunitContext
{
    #region Basic Rendering Tests

    [Fact]
    public void Header_RendersThePageHeaderElement()
    {
        // GOV.UK Frontend 6: one <header class="govuk-template__header"> wraps the brand bar.
        var cut = Render<GovUkHeader>();

        var header = cut.Find("header.govuk-template__header");
        Assert.NotNull(header.QuerySelector("div.app-masthead"));
    }

    [Fact]
    public void Header_HasNoRedundantBannerRole()
    {
        var cut = Render<GovUkHeader>();

        Assert.False(cut.Find("header").HasAttribute("role"));
    }

    [Fact]
    public void Header_HasNoDataModule()
    {
        // GOV.UK Frontend 6 has no header script: the menu belongs to the service navigation.
        var cut = Render<GovUkHeader>();

        Assert.Empty(cut.FindAll("[data-module='govuk-header']"));
    }

    [Fact]
    public void Header_DoesNotSayGovUkByDefault()
    {
        var cut = Render<GovUkHeader>();

        Assert.DoesNotContain("GOV.UK", cut.Markup);
    }

    [Fact]
    public void Header_RendersCustomOrganisationName()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .Add(p => p.OrganisationName, "My Organisation"));

        Assert.Equal("My Organisation", cut.Find(".app-masthead__title").TextContent.Trim());
    }

    [Fact]
    public void Header_RendersProductName()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .Add(p => p.ProductName, "Design System"));

        Assert.Equal("Design System", cut.Find(".app-masthead__title").TextContent.Trim());
    }

    [Fact]
    public void Header_OrganisationAndProductName_AreSeparateWords()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .Add(p => p.OrganisationName, "My Organisation")
            .Add(p => p.ProductName, "Design System"));

        Assert.Equal("My Organisation Design System", cut.Find(".app-masthead__title").TextContent.Trim());
    }

    [Fact]
    public void Header_Neutral_IsThePluginMasthead_NotTheGenericHeader()
    {
        var cut = Render<GovUkHeader>(parameters => parameters.Add(p => p.OrganisationName, "My Organisation"));

        Assert.NotNull(cut.Find("header > div.app-masthead > div.app-masthead__row > a.app-masthead__title"));
        Assert.DoesNotContain("govuk-generic-header", cut.Markup);
        Assert.DoesNotContain("app-masthead--nhs", cut.Markup);
    }

    [Fact]
    public void Header_RendersCustomLogoContent()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .Add(p => p.LogoContent, "<img id=\"logo\" src=\"/logo.svg\" alt=\"Acme\">")
            .Add(p => p.OrganisationName, "Ignored"));

        Assert.Equal("Acme", cut.Find(".app-masthead__title img#logo").GetAttribute("alt"));
        Assert.DoesNotContain("Ignored", cut.Markup);
    }

    [Fact]
    public void Header_AppliesCustomCssClass()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .Add(p => p.CssClass, "custom-class"));

        Assert.Contains("custom-class", cut.Find(".app-masthead").ClassName);
    }

    [Fact]
    public void Header_AppliesAdditionalAttributesToTheBrandBar()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .AddUnmatched("data-test", "brand-bar"));

        Assert.Equal("brand-bar", cut.Find(".app-masthead").GetAttribute("data-test"));
    }

    #endregion

    #region Homepage Link Tests

    [Fact]
    public void Header_HomepageLinkDefaultsToRoot()
    {
        var cut = Render<GovUkHeader>();

        var link = cut.Find(".app-masthead__title");
        Assert.Equal("/", link.GetAttribute("href"));
    }

    [Fact]
    public void Header_CustomHomepageUrl()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .Add(p => p.HomepageUrl, "/home"));

        var link = cut.Find(".app-masthead__title");
        Assert.Equal("/home", link.GetAttribute("href"));
    }

    [Fact]
    public void Header_DoesNotUseTheRemovedHomepageLinkClasses()
    {
        // 6.0.0 replaced "govuk-header__link govuk-header__link--homepage".
        var cut = Render<GovUkHeader>(parameters => parameters.Add(p => p.Brand, GovUkBrand.Official));

        Assert.NotNull(cut.Find("a.govuk-header__homepage-link"));
        Assert.Empty(cut.FindAll(".govuk-header__link"));
        Assert.Empty(cut.FindAll(".govuk-header__link--homepage"));
    }

    #endregion

    #region Navigation Tests

    // GOV.UK Frontend 6 removed navigation from the header. The Navigation parameter is kept
    // and rendered as a service navigation inside the page header.

    private static RenderFragment NavItem => b =>
    {
        b.OpenComponent<GovUkHeaderNavItem>(0);
        b.AddAttribute(1, "Text", "Menu item");
        b.AddAttribute(2, "Href", "/item");
        b.CloseComponent();
    };

    [Fact]
    public void Header_RendersNavigationAsServiceNavigation()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .Add(p => p.Navigation, NavItem));

        var nav = cut.Find("header > .govuk-service-navigation nav.govuk-service-navigation__wrapper");
        Assert.NotNull(nav);
        Assert.Empty(cut.FindAll("nav.govuk-header__navigation"));
    }

    [Fact]
    public void Header_NavigationHasAriaLabel()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .Add(p => p.Navigation, NavItem));

        Assert.Equal("Menu", cut.Find("nav").GetAttribute("aria-label"));
    }

    [Fact]
    public void Header_CustomNavigationLabel()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .Add(p => p.NavigationLabel, "Main navigation")
            .Add(p => p.Navigation, NavItem));

        Assert.Equal("Main navigation", cut.Find("nav").GetAttribute("aria-label"));
    }

    [Fact]
    public void Header_NoNavigation_WhenNotProvided()
    {
        var cut = Render<GovUkHeader>();

        Assert.Empty(cut.FindAll("nav"));
        Assert.Empty(cut.FindAll(".govuk-service-navigation"));
    }

    [Fact]
    public void Header_RendersNavigationList()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .Add(p => p.Navigation, NavItem));

        var list = cut.Find("ul.govuk-service-navigation__list");
        Assert.Equal("navigation", list.Id);
    }

    [Fact]
    public void HeaderNavItem_RendersAsServiceNavigationItem()
    {
        var cut = Render<GovUkHeaderNavItem>(parameters => parameters
            .Add(p => p.Href, "/about")
            .Add(p => p.Text, "About")
            .Add(p => p.IsActive, true)
            .AddUnmatched("data-test", "about"));

        Assert.Contains("govuk-service-navigation__item--active", cut.Find("li.govuk-service-navigation__item").ClassName);
        var link = cut.Find("a.govuk-service-navigation__link");
        Assert.Equal("/about", link.GetAttribute("href"));
        Assert.Equal("About", link.TextContent.Trim());
        Assert.Equal("about", link.GetAttribute("data-test"));
        Assert.Empty(cut.FindAll("[class*='govuk-header__']"));
    }

    #endregion

    #region Menu Button Tests

    [Fact]
    public void Header_ShowsMenuButton_ByDefault()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .Add(p => p.Navigation, NavItem));

        Assert.NotNull(cut.Find(".govuk-service-navigation__toggle"));
    }

    [Fact]
    public void Header_MenuButton_HasCorrectAttributes()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .Add(p => p.Navigation, NavItem));

        var menuButton = cut.Find(".govuk-service-navigation__toggle");
        Assert.Equal("button", menuButton.GetAttribute("type"));
        Assert.Equal("navigation", menuButton.GetAttribute("aria-controls"));
        Assert.True(menuButton.HasAttribute("hidden"));
    }

    [Fact]
    public void Header_MenuButton_CanBeLeftOut()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .Add(p => p.ShowMenuButton, false)
            .Add(p => p.Navigation, NavItem));

        Assert.Empty(cut.FindAll("button"));
    }

    #endregion

    #region Child Content Tests

    [Fact]
    public void Header_RendersChildContentInsideThePageHeader_AfterTheBrandBar()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .AddChildContent<GovUkServiceNavigation>(nav => nav.Add(p => p.ServiceName, "My service"))
            .AddChildContent<GovUkPhaseBanner>(banner => banner.Add(p => p.Tag, "Alpha")));

        var children = cut.Find("header").Children;
        Assert.Contains("app-masthead", children[0].ClassName);
        Assert.Contains("govuk-service-navigation", children[1].ClassName);
        Assert.Contains("govuk-phase-banner", children[2].ClassName);
    }

    #endregion

    #region Container Tests

    [Fact]
    public void Header_HasDefaultContainerClass()
    {
        var cut = Render<GovUkHeader>();

        var container = cut.Find(".app-masthead__row");
        Assert.Contains("govuk-width-container", container.ClassName);
    }

    [Fact]
    public void Header_CustomContainerClass()
    {
        var cut = Render<GovUkHeader>(parameters => parameters
            .Add(p => p.ContainerClass, "custom-container"));

        var container = cut.Find(".app-masthead__row");
        Assert.Contains("custom-container", container.ClassName);
    }

    #endregion
}
