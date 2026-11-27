using Bunit;
using Blazor.DesignSystem.Components;
using Xunit;

namespace Blazor.DesignSystem.Components.Tests.NavigationComponents;

/// <summary>
/// Unit tests for GovUkServiceNavigation and GovUkServiceNavigationItem.
/// </summary>
public class GovUkServiceNavigationTests : BunitContext
{
    private IRenderedComponent<GovUkServiceNavigation> RenderWithItems(Action<ComponentParameterCollectionBuilder<GovUkServiceNavigation>>? more = null) =>
        Render<GovUkServiceNavigation>(parameters =>
        {
            parameters
                .AddChildContent<GovUkServiceNavigationItem>(i => i.Add(p => p.Href, "/one").Add(p => p.Text, "One"))
                .AddChildContent<GovUkServiceNavigationItem>(i => i.Add(p => p.Href, "/two").Add(p => p.Text, "Two").Add(p => p.IsActive, true));
            more?.Invoke(parameters);
        });

    #region Root element

    [Fact]
    public void ServiceNavigation_HasDataModule()
    {
        var cut = RenderWithItems();

        Assert.Equal("govuk-service-navigation", cut.Find(".govuk-service-navigation").GetAttribute("data-module"));
    }

    [Fact]
    public void ServiceNavigation_WithServiceName_IsALabelledSection()
    {
        var cut = RenderWithItems(p => p.Add(x => x.ServiceName, "My service"));

        var root = cut.Find("section.govuk-service-navigation");
        Assert.Equal("Service information", root.GetAttribute("aria-label"));
    }

    [Fact]
    public void ServiceNavigation_WithoutServiceName_IsADivWithNoLabel()
    {
        var cut = RenderWithItems();

        var root = cut.Find("div.govuk-service-navigation");
        Assert.False(root.HasAttribute("aria-label"));
        Assert.Empty(cut.FindAll("section"));
    }

    [Fact]
    public void ServiceNavigation_CustomAriaLabel()
    {
        var cut = RenderWithItems(p => p.Add(x => x.ServiceName, "My service").Add(x => x.AriaLabel, "Gwybodaeth gwasanaeth"));

        Assert.Equal("Gwybodaeth gwasanaeth", cut.Find("section").GetAttribute("aria-label"));
    }

    [Fact]
    public void ServiceNavigation_HasWidthContainerAndInnerContainer()
    {
        var cut = RenderWithItems();

        Assert.NotNull(cut.Find(".govuk-service-navigation > .govuk-width-container > .govuk-service-navigation__container"));
    }

    [Fact]
    public void ServiceNavigation_CustomContainerClass()
    {
        var cut = RenderWithItems(p => p.Add(x => x.ContainerClass, "govuk-width-container govuk-service-navigation__inlining-container"));

        Assert.NotNull(cut.Find(".govuk-service-navigation > .govuk-service-navigation__inlining-container"));
    }

    [Fact]
    public void ServiceNavigation_AppliesCssClassInverseAndAttributes()
    {
        var cut = RenderWithItems(p => p
            .Add(x => x.CssClass, "app-nav")
            .Add(x => x.IsInverse, true)
            .AddUnmatched("data-test", "nav"));

        var root = cut.Find(".govuk-service-navigation");
        Assert.Contains("app-nav", root.ClassName);
        Assert.Contains("govuk-service-navigation--inverse", root.ClassName);
        Assert.Equal("nav", root.GetAttribute("data-test"));
    }

    #endregion

    #region Service name

    [Fact]
    public void ServiceName_WithUrl_IsALink()
    {
        var cut = Render<GovUkServiceNavigation>(p => p.Add(x => x.ServiceName, "My service").Add(x => x.ServiceUrl, "/home"));

        var link = cut.Find(".govuk-service-navigation__service-name a.govuk-service-navigation__link");
        Assert.Equal("/home", link.GetAttribute("href"));
        Assert.Equal("My service", link.TextContent);
    }

    [Fact]
    public void ServiceName_WithoutUrl_IsText()
    {
        var cut = Render<GovUkServiceNavigation>(p => p.Add(x => x.ServiceName, "My service"));

        Assert.Equal("My service", cut.Find(".govuk-service-navigation__service-name span.govuk-service-navigation__text").TextContent);
        Assert.Empty(cut.FindAll("a"));
    }

    [Fact]
    public void ServiceNameOnly_RendersNoNavigation()
    {
        var cut = Render<GovUkServiceNavigation>(p => p.Add(x => x.ServiceName, "My service"));

        Assert.Empty(cut.FindAll("nav"));
        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public void NoServiceName_RendersNoServiceNameElement()
    {
        var cut = RenderWithItems();

        Assert.Empty(cut.FindAll(".govuk-service-navigation__service-name"));
    }

    #endregion

    #region Navigation and menu button

    [Fact]
    public void Navigation_HasLabelAndList()
    {
        var cut = RenderWithItems();

        var nav = cut.Find("nav.govuk-service-navigation__wrapper");
        Assert.Equal("Menu", nav.GetAttribute("aria-label"));
        Assert.Equal("navigation", cut.Find("ul.govuk-service-navigation__list").Id);
    }

    [Fact]
    public void Navigation_CustomLabelAndId()
    {
        var cut = RenderWithItems(p => p.Add(x => x.NavigationLabel, "Sections").Add(x => x.NavigationId, "sections"));

        Assert.Equal("Sections", cut.Find("nav").GetAttribute("aria-label"));
        Assert.Equal("sections", cut.Find("ul").Id);
        Assert.Equal("sections", cut.Find("button").GetAttribute("aria-controls"));
    }

    [Fact]
    public void MenuButton_IsHiddenUntilGovUkFrontendShowsIt()
    {
        var cut = RenderWithItems();

        var button = cut.Find("button.govuk-service-navigation__toggle.govuk-js-service-navigation-toggle");
        Assert.Equal("button", button.GetAttribute("type"));
        Assert.True(button.HasAttribute("hidden"));
        Assert.Equal("true", button.GetAttribute("aria-hidden"));
        Assert.Equal("navigation", button.GetAttribute("aria-controls"));
        Assert.Equal("Menu", button.TextContent.Trim());
    }

    [Fact]
    public void MenuButton_ComesBeforeTheList()
    {
        var cut = RenderWithItems();

        var nav = cut.Find("nav");
        Assert.Equal("BUTTON", nav.Children[0].TagName);
        Assert.Equal("UL", nav.Children[1].TagName);
    }

    [Fact]
    public void MenuButton_CustomText()
    {
        var cut = RenderWithItems(p => p.Add(x => x.MenuButtonText, "Dewislen"));

        Assert.Equal("Dewislen", cut.Find("button").TextContent.Trim());
    }

    [Fact]
    public void MenuButton_CanBeLeftOut()
    {
        var cut = RenderWithItems(p => p.Add(x => x.ShowMenuButton, false));

        Assert.Empty(cut.FindAll("button"));
        Assert.NotNull(cut.Find("ul.govuk-service-navigation__list"));
    }

    #endregion

    #region Slots

    [Fact]
    public void Slots_RenderAroundTheContainer()
    {
        var cut = RenderWithItems(p => p
            .Add(x => x.StartSlot, "<span id=\"start\">Start</span>")
            .Add(x => x.EndSlot, "<span id=\"end\">End</span>"));

        var children = cut.Find(".govuk-width-container").Children;
        Assert.Equal("start", children[0].Id);
        Assert.Contains("govuk-service-navigation__container", children[1].ClassName);
        Assert.Equal("end", children[2].Id);
    }

    #endregion

    #region Items

    [Fact]
    public void Item_RendersLink()
    {
        var cut = Render<GovUkServiceNavigationItem>(p => p.Add(x => x.Href, "/one").Add(x => x.Text, "One"));

        var item = cut.Find("li.govuk-service-navigation__item");
        Assert.DoesNotContain("govuk-service-navigation__item--active", item.ClassName);
        var link = cut.Find("a.govuk-service-navigation__link");
        Assert.Equal("/one", link.GetAttribute("href"));
        Assert.Equal("One", link.TextContent.Trim());
        Assert.False(link.HasAttribute("aria-current"));
        Assert.Empty(cut.FindAll("strong"));
    }

    [Fact]
    public void Item_Active_IsHighlightedWithAriaCurrentTrue()
    {
        var cut = Render<GovUkServiceNavigationItem>(p => p.Add(x => x.Href, "/one").Add(x => x.Text, "One").Add(x => x.IsActive, true));

        Assert.Contains("govuk-service-navigation__item--active", cut.Find("li").ClassName);
        Assert.Equal("true", cut.Find("a").GetAttribute("aria-current"));
        Assert.Equal("One", cut.Find("a > strong.govuk-service-navigation__active-fallback").TextContent);
    }

    [Fact]
    public void Item_Current_HasAriaCurrentPage()
    {
        var cut = Render<GovUkServiceNavigationItem>(p => p.Add(x => x.Href, "/one").Add(x => x.Text, "One").Add(x => x.IsCurrent, true));

        Assert.Contains("govuk-service-navigation__item--active", cut.Find("li").ClassName);
        Assert.Equal("page", cut.Find("a").GetAttribute("aria-current"));
    }

    [Fact]
    public void Item_WithoutHref_IsText()
    {
        var cut = Render<GovUkServiceNavigationItem>(p => p.Add(x => x.Text, "Signed in as Ada"));

        Assert.Empty(cut.FindAll("a"));
        Assert.Equal("Signed in as Ada", cut.Find("span.govuk-service-navigation__text").TextContent.Trim());
    }

    [Fact]
    public void Item_ChildContentTakesPrecedenceOverText()
    {
        var cut = Render<GovUkServiceNavigationItem>(p => p
            .Add(x => x.Href, "/one")
            .Add(x => x.Text, "Text")
            .AddChildContent("<span id=\"custom\">Custom</span>"));

        Assert.Equal("Custom", cut.Find("a #custom").TextContent);
        Assert.DoesNotContain("Text", cut.Find("a").TextContent);
    }

    [Fact]
    public void Item_AppliesCssClassAndLinkAttributes()
    {
        var cut = Render<GovUkServiceNavigationItem>(p => p
            .Add(x => x.Href, "/one")
            .Add(x => x.Text, "One")
            .Add(x => x.CssClass, "app-item")
            .AddUnmatched("data-test", "link"));

        Assert.Contains("app-item", cut.Find("li").ClassName);
        Assert.Equal("link", cut.Find("a").GetAttribute("data-test"));
    }

    [Fact]
    public void Items_RenderInOrderInsideTheList()
    {
        var cut = RenderWithItems();

        var links = cut.FindAll("ul.govuk-service-navigation__list > li > a");
        Assert.Equal(["/one", "/two"], links.Select(l => l.GetAttribute("href")));
    }

    #endregion
}
