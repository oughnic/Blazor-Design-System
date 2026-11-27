using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using static Blazor.DesignSystem.Components.Tests.StaticRendering.StaticRenderer;

namespace Blazor.DesignSystem.Components.Tests.StaticRendering;

/// <summary>
/// Each component rendered with no render mode (static server rendering): the markup must
/// be complete and correct on its own, and form controls must submit in a plain HTML form.
/// </summary>
public class StaticRenderingTests
{
    #region Page furniture

    [Fact]
    public async Task Header_RendersOnePageHeader_WithNoGovUkIdentityByDefault()
    {
        var html = await RenderHtmlAsync<GovUkHeader>(Parameters(
            ("OrganisationName", "My organisation"),
            ("ProductName", "My product")));
        var document = Parse(html);

        var header = Assert.Single(document.QuerySelectorAll("header"));
        Assert.Equal("govuk-template__header", header.ClassName);
        var link = document.QuerySelector("a.govuk-generic-header__homepage-link")!;
        Assert.Equal("/", link.GetAttribute("href"));
        Assert.Contains("My organisation", link.TextContent);
        Assert.Equal("My product", document.QuerySelector(".govuk-header__product-name")!.TextContent.Trim());

        Assert.DoesNotContain("GOV.UK", html);
        Assert.Empty(document.QuerySelectorAll("svg"));
        Assert.Empty(document.QuerySelectorAll(".govuk-header"));
        AssertNoInteractivity(html);
    }

    [Fact]
    public async Task Header_LegacyNavigation_RendersAsServiceNavigationInsideTheHeader()
    {
        var document = await RenderAsync<GovUkHeader>(Parameters(
            ("Navigation", Many(
                Component<GovUkHeaderNavItem>(("Href", "/"), ("Text", "Home")),
                Component<GovUkHeaderNavItem>(("Href", "/about"), ("Text", "About"), ("IsActive", true))))));

        var nav = document.QuerySelector("header .govuk-service-navigation nav")!;
        var links = nav.QuerySelectorAll("a.govuk-service-navigation__link");
        Assert.Equal(["/", "/about"], links.Select(a => a.GetAttribute("href")));
        Assert.Equal("true", links[1].GetAttribute("aria-current"));
        Assert.Empty(document.QuerySelectorAll("[class*='govuk-header__navigation']"));
    }

    [Fact]
    public async Task Footer_RendersOnePageFooter_WithNoCrownByDefault()
    {
        var html = await RenderHtmlAsync<GovUkFooter>(Parameters(
            ("LicenceText", "Licence statement"),
            ("MetaLinks", Many(
                Component<GovUkFooterMetaLink>(("Href", "/help"), ("Text", "Help")),
                Component<GovUkFooterMetaLink>(("Href", "/cookies"), ("Text", "Cookies"))))));
        var document = Parse(html);

        var footer = Assert.Single(document.QuerySelectorAll("footer"));
        Assert.Equal("govuk-template__footer", footer.ClassName);
        Assert.NotNull(footer.QuerySelector("div.govuk-footer > .govuk-width-container"));
        Assert.Equal(["/help", "/cookies"],
            document.QuerySelectorAll(".govuk-footer__inline-list a.govuk-footer__link").Select(a => a.GetAttribute("href")));
        Assert.Contains("Licence statement", document.QuerySelector(".govuk-footer__licence-description")!.TextContent);
        Assert.Empty(document.QuerySelectorAll("svg"));
        AssertNoInteractivity(html);
    }

    [Fact]
    public async Task SkipLink_IsAnOrdinaryLinkToTheMainContent()
    {
        var document = await RenderAsync<GovUkSkipLink>();

        var link = document.QuerySelector("a.govuk-skip-link")!;
        Assert.Equal("#main-content", link.GetAttribute("href"));
        Assert.Equal("govuk-skip-link", link.GetAttribute("data-module"));
        Assert.Equal("Skip to main content", link.TextContent);
    }

    [Fact]
    public async Task PhaseBanner_RendersTagAndText()
    {
        var document = await RenderAsync<GovUkPhaseBanner>(Parameters(
            ("Tag", "Alpha"),
            ("CssClass", "govuk-width-container"),
            ("ChildContent", Text("This is a new service."))));

        var banner = document.QuerySelector("div.govuk-phase-banner")!;
        Assert.Contains("govuk-width-container", banner.ClassName);
        Assert.Equal("Alpha", banner.QuerySelector("strong.govuk-tag.govuk-phase-banner__content__tag")!.TextContent.Trim());
        Assert.Equal("This is a new service.", banner.QuerySelector(".govuk-phase-banner__text")!.TextContent.Trim());
    }

    [Fact]
    public async Task ServiceNavigation_WorksWithoutScript_MenuButtonHiddenAndLinksPresent()
    {
        var document = await RenderAsync<GovUkServiceNavigation>(Parameters(
            ("ServiceName", "My service"),
            ("ServiceUrl", "/"),
            ("ChildContent", Many(
                Component<GovUkServiceNavigationItem>(("Href", "/one"), ("Text", "One"), ("IsCurrent", true)),
                Component<GovUkServiceNavigationItem>(("Href", "/two"), ("Text", "Two"))))));

        var root = document.QuerySelector("section.govuk-service-navigation")!;
        Assert.Equal("govuk-service-navigation", root.GetAttribute("data-module"));
        var button = root.QuerySelector("button.govuk-js-service-navigation-toggle")!;
        Assert.True(button.HasAttribute("hidden"));
        var list = root.QuerySelector("ul.govuk-service-navigation__list")!;
        Assert.False(list.HasAttribute("hidden"));
        Assert.Equal(button.GetAttribute("aria-controls"), list.Id);
        Assert.Equal(["/one", "/two"], list.QuerySelectorAll("a").Select(a => a.GetAttribute("href")));
        Assert.Equal("page", list.QuerySelector("a")!.GetAttribute("aria-current"));
    }

    #endregion

    #region Form controls

    [Fact]
    public async Task Input_RendersValueAndSubmitsUnderItsName()
    {
        var parameters = Parameters(
            ("Id", "full-name"), ("Name", "FullName"), ("Label", "Full name"),
            ("Hint", "As on your passport"), ("Value", "Ada Lovelace"));

        var document = await RenderAsync<GovUkInput>(parameters);
        var input = (IHtmlInputElement)document.QuerySelector("input.govuk-input")!;
        Assert.Equal("full-name", input.Id);
        Assert.Equal("FullName", input.Name);
        Assert.Equal("Ada Lovelace", input.GetAttribute("value"));
        Assert.Equal("full-name-hint", input.GetAttribute("aria-describedby"));
        Assert.Equal("full-name", document.QuerySelector("label.govuk-label")!.GetAttribute("for"));

        var submitted = await SubmitAsync<GovUkInput>(parameters);
        Assert.Equal([new("FullName", "Ada Lovelace")], submitted);
    }

    [Fact]
    public async Task Input_WithNoName_SubmitsUnderItsId()
    {
        var submitted = await SubmitAsync<GovUkInput>(Parameters(("Id", "postcode"), ("Value", "LS1 4AP")));

        Assert.Equal([new("postcode", "LS1 4AP")], submitted);
    }

    [Fact]
    public async Task Input_WithError_LinksTheMessageToTheInput()
    {
        var document = await RenderAsync<GovUkInput>(Parameters(
            ("Id", "email"), ("Label", "Email"), ("HasError", true), ("ErrorMessage", "Enter an email address")));

        Assert.NotNull(document.QuerySelector(".govuk-form-group.govuk-form-group--error"));
        var input = document.QuerySelector("input.govuk-input--error")!;
        Assert.Equal("email-error", input.GetAttribute("aria-describedby"));
        Assert.Contains("Enter an email address", document.QuerySelector("#email-error")!.TextContent);
    }

    [Fact]
    public async Task Button_IsARealSubmitButton()
    {
        var parameters = Parameters(("Text", "Save and continue"), ("Name", "action"), ("Value", "save"), ("PreventDoubleClick", true));

        var document = await RenderAsync<GovUkButton>(parameters);
        var button = (IHtmlButtonElement)document.QuerySelector("button.govuk-button")!;
        Assert.Equal("submit", button.Type);
        Assert.Equal("govuk-button", button.GetAttribute("data-module"));
        Assert.Equal("true", button.GetAttribute("data-prevent-double-click"));
        Assert.Equal("Save and continue", button.TextContent.Trim());
        Assert.DoesNotContain("govuk-button--disabled", button.ClassName);
    }

    [Fact]
    public async Task Button_WithHref_IsALinkStyledAsAButton()
    {
        var document = await RenderAsync<GovUkButton>(Parameters(
            ("Href", "/start"), ("IsStart", true), ("ChildContent", Text("Start now"))));

        var link = document.QuerySelector("a.govuk-button.govuk-button--start")!;
        Assert.Equal("/start", link.GetAttribute("href"));
        Assert.Equal("button", link.GetAttribute("role"));
        // GOV.UK Frontend 6.4: the content of a start button is wrapped in a span.
        Assert.Equal("Start now", link.QuerySelector("span")!.TextContent);
        Assert.NotNull(link.QuerySelector("svg.govuk-button__start-icon"));
    }

    private static Dictionary<string, object?> CheckboxParameters() => Parameters(
        ("Name", "Audience"),
        ("Legend", "Who is it for?"),
        ("Hint", "Select all that apply"),
        ("SelectedValues", new List<string> { "adults", "carers" }),
        ("ChildContent", Many(
            Component<GovUkCheckboxItem>(("Value", "children"), ("Label", "Children")),
            Component<GovUkCheckboxItem>(("Value", "adults"), ("Label", "Adults")),
            Component<GovUkCheckboxItem>(("Value", "carers"), ("Label", "Carers"), ("HasConditional", true),
                ("ConditionalContent", Component<GovUkInput>(("Id", "cared-for"), ("Name", "CaredFor"), ("Value", "My mother")))))));

    [Fact]
    public async Task Checkboxes_RenderCheckedState_AndStableIds()
    {
        var document = await RenderAsync<GovUkCheckboxes>(CheckboxParameters());

        var inputs = document.QuerySelectorAll("input.govuk-checkboxes__input").Cast<IHtmlInputElement>().ToList();
        // The first id is the group's name, so an error summary can link to "#Audience".
        Assert.Equal(["Audience", "Audience-2", "Audience-3"], inputs.Select(i => i.Id));
        Assert.All(inputs, i => Assert.Equal("Audience", i.Name));
        Assert.Equal([false, true, true], inputs.Select(i => i.HasAttribute("checked")));
        Assert.Equal(["Audience", "Audience-2", "Audience-3"],
            document.QuerySelectorAll("label.govuk-checkboxes__label").Select(l => l.GetAttribute("for")));
        Assert.Equal("Audience-hint", document.QuerySelector("fieldset")!.GetAttribute("aria-describedby"));

        // Rendering twice gives the same ids: nothing depends on a process-wide counter.
        var again = await RenderAsync<GovUkCheckboxes>(CheckboxParameters());
        Assert.Equal(inputs.Select(i => i.Id), again.QuerySelectorAll("input.govuk-checkboxes__input").Select(i => i.Id));
    }

    [Fact]
    public async Task Checkboxes_ConditionalContent_IsInTheMarkupAndWiredForGovUkFrontend()
    {
        var document = await RenderAsync<GovUkCheckboxes>(CheckboxParameters());

        var input = document.QuerySelector("#Audience-3")!;
        Assert.Equal("conditional-Audience-3", input.GetAttribute("data-aria-controls"));
        var conditional = document.QuerySelector("#conditional-Audience-3")!;
        Assert.Contains("govuk-checkboxes__conditional", conditional.ClassName);
        // Checked, so not hidden. (An unchecked one carries the --hidden class, which the
        // stylesheet only applies once scripts are running.)
        Assert.DoesNotContain("govuk-checkboxes__conditional--hidden", conditional.ClassName);
        Assert.NotNull(conditional.QuerySelector("input#cared-for"));
        Assert.Equal("govuk-checkboxes", document.QuerySelector(".govuk-checkboxes")!.GetAttribute("data-module"));
    }

    [Fact]
    public async Task Checkboxes_SubmitEveryCheckedValue()
    {
        var submitted = await SubmitAsync<GovUkCheckboxes>(CheckboxParameters());

        Assert.Equal(
            [new("Audience", "adults"), new("Audience", "carers"), new("CaredFor", "My mother")],
            submitted);
    }

    private static Dictionary<string, object?> RadioParameters(string? selected) => Parameters(
        ("Name", "Cost"),
        ("Legend", "Cost"),
        ("SelectedValue", selected),
        ("ChildContent", Many(
            Component<GovUkRadioItem>(("Value", "free"), ("Label", "Free")),
            Component<GovUkRadioItem>(("Value", "paid"), ("Label", "Paid"), ("HasConditional", true),
                ("ConditionalContent", Component<GovUkInput>(("Id", "max-cost"), ("Name", "MaxCost"), ("Value", "12")))))));

    [Fact]
    public async Task Radios_RenderSelectedState_AndStableIds()
    {
        var document = await RenderAsync<GovUkRadios>(RadioParameters("paid"));

        var inputs = document.QuerySelectorAll("input.govuk-radios__input").Cast<IHtmlInputElement>().ToList();
        Assert.Equal(["Cost", "Cost-2"], inputs.Select(i => i.Id));
        Assert.All(inputs, i => Assert.Equal("radio", i.Type));
        Assert.Equal([false, true], inputs.Select(i => i.HasAttribute("checked")));
        Assert.Equal("conditional-Cost-2", inputs[1].GetAttribute("data-aria-controls"));
        Assert.DoesNotContain("--hidden", document.QuerySelector("#conditional-Cost-2")!.ClassName);
        Assert.Equal("govuk-radios", document.QuerySelector(".govuk-radios")!.GetAttribute("data-module"));
    }

    [Fact]
    public async Task Radios_UnselectedConditional_IsMarkedHiddenForScriptsOnly()
    {
        var document = await RenderAsync<GovUkRadios>(RadioParameters("free"));

        var conditional = document.QuerySelector("#conditional-Cost-2")!;
        Assert.Contains("govuk-radios__conditional--hidden", conditional.ClassName);
        // Not the hidden attribute: with scripts off the content must stay reachable.
        Assert.False(conditional.HasAttribute("hidden"));
    }

    [Fact]
    public async Task Radios_SubmitTheSelectedValue()
    {
        var submitted = await SubmitAsync<GovUkRadios>(RadioParameters("free"));

        Assert.Equal([new("Cost", "free"), new("MaxCost", "12")], submitted);
    }

    private static Dictionary<string, object?> SelectParameters(string? value) => Parameters(
        ("Id", "distance"),
        ("Name", "Distance"),
        ("Label", "Distance"),
        ("Value", value),
        ("ChildContent", Many(
            Component<GovUkSelectItem>(("Value", ""), ("Text", "Any distance")),
            Component<GovUkSelectItem>(("Value", "1"), ("Text", "Within 1 mile")),
            Component<GovUkSelectItem>(("Value", "5"), ("Text", "Within 5 miles")))));

    [Fact]
    public async Task Select_RendersTheSelectedOptionInTheMarkup()
    {
        var document = await RenderAsync<GovUkSelect>(SelectParameters("5"));

        var select = (IHtmlSelectElement)document.QuerySelector("select.govuk-select")!;
        Assert.Equal("Distance", select.Name);
        Assert.Equal("distance", document.QuerySelector("label")!.GetAttribute("for"));
        var selected = Assert.Single(document.QuerySelectorAll("option[selected]"));
        Assert.Equal("5", selected.GetAttribute("value"));
        Assert.Equal("Within 5 miles", selected.TextContent);
        // "value" is not a valid attribute of <select>; the selection is on the option.
        Assert.False(select.HasAttribute("value"));
    }

    [Fact]
    public async Task Select_SubmitsTheSelectedValue()
    {
        Assert.Equal([new("Distance", "5")], await SubmitAsync<GovUkSelect>(SelectParameters("5")));
        Assert.Equal([new("Distance", "")], await SubmitAsync<GovUkSelect>(SelectParameters(null)));
    }

    #endregion

    #region Content

    [Fact]
    public async Task Details_IsANativeDisclosureElement()
    {
        var document = await RenderAsync<GovUkDetails>(Parameters(
            ("Summary", "Help with nationality"), ("ChildContent", Text("We need to know your nationality."))));

        var details = document.QuerySelector("details.govuk-details")!;
        Assert.False(details.HasAttribute("open"));
        Assert.False(details.HasAttribute("data-module"));
        Assert.Equal("Help with nationality", details.QuerySelector("summary .govuk-details__summary-text")!.TextContent.Trim());
        Assert.Equal("We need to know your nationality.", details.QuerySelector(".govuk-details__text")!.TextContent.Trim());

        var open = await RenderAsync<GovUkDetails>(Parameters(("Summary", "Help"), ("Open", true)));
        Assert.True(open.QuerySelector("details")!.HasAttribute("open"));
    }

    [Theory]
    [InlineData(null, "govuk-tag")]
    [InlineData("green", "govuk-tag govuk-tag--green")]
    [InlineData("teal", "govuk-tag govuk-tag--teal")]
    [InlineData("turquoise", "govuk-tag govuk-tag--teal")]
    [InlineData("magenta", "govuk-tag govuk-tag--magenta")]
    [InlineData("pink", "govuk-tag govuk-tag--magenta")]
    [InlineData("blue", "govuk-tag")]
    [InlineData("light-blue", "govuk-tag")]
    public async Task Tag_UsesGovUkFrontend6ColourClasses(string? colour, string expectedClass)
    {
        var document = await RenderAsync<GovUkTag>(Parameters(("Text", "Completed"), ("Color", colour)));

        var tag = document.QuerySelector("strong")!;
        Assert.Equal(expectedClass, tag.ClassName);
        Assert.Equal("Completed", tag.TextContent);
    }

    [Fact]
    public async Task SummaryList_RendersKeysValuesAndActionLinks()
    {
        var document = await RenderAsync<GovUkSummaryList>(Parameters(
            ("ChildContent", Many(
                Component<GovUkSummaryListRow>(
                    ("Key", Text("Name")), ("Value", Text("Ada Lovelace")),
                    ("Actions", (RenderFragment)(b => b.AddMarkupContent(0, "<a class=\"govuk-link\" href=\"/name\">Change</a>")))),
                Component<GovUkSummaryListRow>(("Key", Text("Date of birth")), ("Value", Text("10 December 1815")), ("NoActions", true))))));

        var rows = document.QuerySelectorAll("dl.govuk-summary-list > div.govuk-summary-list__row");
        Assert.Equal(2, rows.Length);
        Assert.Equal("Name", rows[0].QuerySelector("dt.govuk-summary-list__key")!.TextContent.Trim());
        Assert.Equal("Ada Lovelace", rows[0].QuerySelector("dd.govuk-summary-list__value")!.TextContent.Trim());
        Assert.Equal("/name", rows[0].QuerySelector("dd.govuk-summary-list__actions a")!.GetAttribute("href"));
        Assert.Contains("govuk-summary-list__row--no-actions", rows[1].ClassName);
        Assert.Null(rows[1].QuerySelector(".govuk-summary-list__actions"));
    }

    [Fact]
    public async Task Pagination_IsMadeOfOrdinaryLinks()
    {
        var document = await RenderAsync<GovUkPagination>(Parameters(
            ("PreviousHref", "/results?page=1"),
            ("NextHref", "/results?page=3"),
            ("PageItems", Many(
                Component<GovUkPaginationItem>(("Number", 1), ("Href", "/results?page=1")),
                Component<GovUkPaginationItem>(("Number", 2), ("Href", "/results?page=2"), ("IsCurrent", true)),
                Component<GovUkPaginationItem>(("IsEllipsis", true)),
                Component<GovUkPaginationItem>(("Number", 9), ("Href", "/results?page=9"))))));

        var nav = document.QuerySelector("nav.govuk-pagination")!;
        Assert.Equal("Pagination", nav.GetAttribute("aria-label"));
        Assert.Equal("/results?page=1", nav.QuerySelector(".govuk-pagination__prev a[rel='prev']")!.GetAttribute("href"));
        Assert.Equal("/results?page=3", nav.QuerySelector(".govuk-pagination__next a[rel='next']")!.GetAttribute("href"));
        Assert.Equal("page", nav.QuerySelector(".govuk-pagination__item--current [aria-current]")!.GetAttribute("aria-current"));
        // GOV.UK Frontend 6 removed the "--ellipses" spelling.
        Assert.NotNull(nav.QuerySelector("li.govuk-pagination__item--ellipsis"));
        Assert.Null(nav.QuerySelector(".govuk-pagination__item--ellipses"));
        Assert.DoesNotContain("govuk-pagination--block", nav.ClassName);
    }

    [Fact]
    public async Task Pagination_BlockLevel_HasTheBlockClass()
    {
        var document = await RenderAsync<GovUkPagination>(Parameters(
            ("NextHref", "/guide/part-2"), ("NextLabel", "Part 2"), ("IsBlockLevel", true)));

        Assert.Contains("govuk-pagination--block", document.QuerySelector("nav.govuk-pagination")!.ClassName);
    }

    [Fact]
    public async Task Breadcrumbs_RenderLinksAndTheCurrentPage()
    {
        var document = await RenderAsync<GovUkBreadcrumbs>(Parameters(
            ("ChildContent", Many(
                Component<GovUkBreadcrumbsItem>(("Href", "/"), ("Text", "Home")),
                Component<GovUkBreadcrumbsItem>(("Href", "/section"), ("Text", "Section")),
                Component<GovUkBreadcrumbsItem>(("Text", "This page"), ("IsCurrentPage", true))))));

        var nav = document.QuerySelector("nav.govuk-breadcrumbs")!;
        Assert.Equal("Breadcrumb", nav.GetAttribute("aria-label"));
        Assert.Equal(["/", "/section"], nav.QuerySelectorAll("ol.govuk-breadcrumbs__list a.govuk-breadcrumbs__link").Select(a => a.GetAttribute("href")));
        Assert.Equal("This page", nav.QuerySelector("li[aria-current='page']")!.TextContent);
    }

    [Fact]
    public async Task BackLink_IsAnOrdinaryLink()
    {
        var document = await RenderAsync<GovUkBackLink>(Parameters(("Href", "/previous")));

        var link = document.QuerySelector("a.govuk-back-link")!;
        Assert.Equal("/previous", link.GetAttribute("href"));
        Assert.Equal("Back", link.TextContent);
    }

    [Fact]
    public async Task InsetText_RendersItsContent()
    {
        var document = await RenderAsync<GovUkInsetText>(Parameters(("ChildContent", Text("It can take up to 8 weeks."))));

        Assert.Equal("It can take up to 8 weeks.", document.QuerySelector("div.govuk-inset-text")!.TextContent.Trim());
    }

    [Fact]
    public async Task WarningText_RendersIconAndAssistiveText()
    {
        var document = await RenderAsync<GovUkWarningText>(Parameters(("ChildContent", Text("You can be fined."))));

        var warning = document.QuerySelector("div.govuk-warning-text")!;
        Assert.Equal("true", warning.QuerySelector(".govuk-warning-text__icon")!.GetAttribute("aria-hidden"));
        Assert.Equal("Warning", warning.QuerySelector("strong .govuk-visually-hidden")!.TextContent);
        Assert.Contains("You can be fined.", warning.QuerySelector("strong.govuk-warning-text__text")!.TextContent);
    }

    [Fact]
    public async Task NotificationBanner_IsLabelledByItsTitle()
    {
        var document = await RenderAsync<GovUkNotificationBanner>(Parameters(
            ("Type", "success"), ("Title", "Success"), ("TitleId", "saved-title"), ("ChildContent", Text("Saved."))));

        var banner = document.QuerySelector("div.govuk-notification-banner.govuk-notification-banner--success")!;
        Assert.Equal("alert", banner.GetAttribute("role"));
        Assert.Equal("saved-title", banner.GetAttribute("aria-labelledby"));
        Assert.Equal("Success", banner.QuerySelector("h2#saved-title")!.TextContent.Trim());
        Assert.Equal("Saved.", banner.QuerySelector(".govuk-notification-banner__content")!.TextContent.Trim());
        Assert.Equal("govuk-notification-banner", banner.GetAttribute("data-module"));
    }

    [Fact]
    public async Task ErrorSummary_LinksToFields_WithoutCallingJavaScript()
    {
        // The static renderer's JS runtime throws if called, so this also proves that the
        // component's focus handling stays out of the way when there is no interactivity.
        var document = await RenderAsync<GovUkErrorSummary>(Parameters(
            ("Errors", new List<GovUkErrorSummary.ErrorItem>
            {
                new() { FieldId = "full-name", Message = "Enter your full name" },
                new() { Message = "Something else went wrong" }
            })));

        var summary = document.QuerySelector("div.govuk-error-summary")!;
        Assert.Equal("govuk-error-summary", summary.GetAttribute("data-module"));
        Assert.Equal("There is a problem", summary.QuerySelector("[role='alert'] h2.govuk-error-summary__title")!.TextContent.Trim());
        var items = summary.QuerySelectorAll("ul.govuk-error-summary__list li");
        Assert.Equal(2, items.Length);
        Assert.Equal("#full-name", items[0].QuerySelector("a")!.GetAttribute("href"));
        Assert.Equal("Enter your full name", items[0].TextContent.Trim());
        Assert.Null(items[1].QuerySelector("a"));
    }

    #endregion

    #region Same-page links without script

    // A Blazor app has <base href="/">, so a bare "#id" link on /search points at /#id.
    // Scripts normally intercept the click; with scripts off the link itself must be right.

    private sealed class PageAt : NavigationManager
    {
        public PageAt(string uri) => Initialize("http://localhost/", uri);
    }

    private static Action<IServiceCollection> OnPage(string uri) =>
        services => services.AddSingleton<NavigationManager>(new PageAt(uri));

    [Fact]
    public async Task SkipLink_OnAnInnerPage_LinksToThatPage()
    {
        var document = await RenderAsync<GovUkSkipLink>(null, OnPage("http://localhost/search?page=2"));

        Assert.Equal("search?page=2#main-content", document.QuerySelector("a.govuk-skip-link")!.GetAttribute("href"));
    }

    [Fact]
    public async Task SkipLink_OnTheHomePage_StaysAFragment()
    {
        var document = await RenderAsync<GovUkSkipLink>(null, OnPage("http://localhost/"));

        Assert.Equal("#main-content", document.QuerySelector("a.govuk-skip-link")!.GetAttribute("href"));
    }

    [Fact]
    public async Task ErrorSummary_OnAnInnerPage_LinksToFieldsOnThatPage()
    {
        var document = await RenderAsync<GovUkErrorSummary>(
            Parameters(("Errors", new List<GovUkErrorSummary.ErrorItem> { new() { FieldId = "keyword", Message = "Enter a keyword" } })),
            OnPage("http://localhost/search?brand=istanduk#old-fragment"));

        Assert.Equal("search?brand=istanduk#keyword", document.QuerySelector(".govuk-error-summary a")!.GetAttribute("href"));
    }

    [Fact]
    public async Task BackLink_WithARealAddress_IsLeftAlone()
    {
        var document = await RenderAsync<GovUkBackLink>(Parameters(("Href", "/previous")), OnPage("http://localhost/search"));

        Assert.Equal("/previous", document.QuerySelector("a.govuk-back-link")!.GetAttribute("href"));
    }

    #endregion

    #region A whole form

    [Fact]
    public async Task WholeForm_SubmitsAsAPlainHtmlForm()
    {
        var html = string.Concat(
            await RenderHtmlAsync<GovUkInput>(Parameters(("Id", "keyword"), ("Name", "Keyword"), ("Value", "debt advice"))),
            await RenderHtmlAsync<GovUkSelect>(SelectParameters("1")),
            await RenderHtmlAsync<GovUkRadios>(RadioParameters("paid")),
            await RenderHtmlAsync<GovUkCheckboxes>(CheckboxParameters()),
            await RenderHtmlAsync<GovUkButton>(Parameters(("Text", "Search"))));
        AssertNoInteractivity(html);

        var document = Parse($"<form method=\"get\" action=\"/search\">{html}</form>");
        var form = (IHtmlFormElement)document.QuerySelector("form")!;
        var submitter = (IHtmlElement)form.QuerySelector("button[type='submit']")!;
        var request = form.GetSubmission(submitter);

        Assert.NotNull(request);
        Assert.Equal(
            "/search?Keyword=debt+advice&Distance=1&Cost=paid&MaxCost=12&Audience=adults&Audience=carers&CaredFor=My+mother",
            request!.Target.PathName + request.Target.Search);
    }

    #endregion
}
