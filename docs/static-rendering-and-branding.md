# Static rendering, scripts and brands

This page covers three things that work together: using the library on a Blazor site with
**static server rendering** (no render mode, no Blazor connection), loading **GOV.UK
Frontend's own script**, and choosing a **brand**.

The library bundles GOV.UK Frontend **6.6.0**.

## Page setup

```razor
@* App.razor *@
@using Blazor.DesignSystem.Components
<!DOCTYPE html>
<html lang="en" class="govuk-template">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <base href="/" />
    <GovUkHead />
    <HeadOutlet />
</head>
<body class="govuk-template__body">
    <Routes />
    <GovUkScripts />
    <script src="@Assets["_framework/blazor.web.js"]"></script>
</body>
</html>
```

- `GovUkHead` emits the stylesheets for the brand in effect.
- `GovUkScripts` loads GOV.UK Frontend's script as a module and initialises it.
- Do **not** put `govuk-frontend-supported` on `<body>` yourself. `GovUkScripts` adds it
  when scripts run. Hard-coding it breaks pages for people with scripts off: conditional
  reveals would be hidden with nothing to open them.
- `blazor.web.js` is optional on a fully static site. Include it if you want enhanced
  navigation; leave it out and every link is an ordinary page load.

```razor
@* A layout *@
<GovUkSkipLink />
<GovUkHeader OrganisationName="My organisation">
    <GovUkServiceNavigation ServiceName="My service" ServiceUrl="/">
        <GovUkServiceNavigationItem Href="/" Text="Home" IsCurrent="true" />
    </GovUkServiceNavigation>
</GovUkHeader>
<div class="govuk-width-container">
    <main class="govuk-main-wrapper" id="main-content">@Body</main>
</div>
<GovUkFooter />
```

## Brands

| Setting value | `GovUkBrand` | What you get |
|---|---|---|
| `neutral` (default) | `Neutral` | System fonts (Arial), no crown, no "GOV.UK". GOV.UK Frontend's generic header. Safe for any service. |
| `istanduk` | `IStandUK` | Everything in neutral, plus the iStandUK logo on a white masthead with a brand-blue (`#003888`) rule, and brand blue wherever GOV.UK Frontend uses its brand colour. |
| `official` | `Official` | The GOV.UK identity: crown and wordmark, GDS Transport, the crest. |

> **The crown, the GOV.UK wordmark and the GDS Transport typeface may only be used by
> genuine GOV.UK services.** They are never requested or drawn unless the brand is
> `official`.

Set it once at start-up:

```csharp
builder.Services.AddGovUkDesignSystem(options =>
    options.Brand = GovUkBrandExtensions.ParseBrand(builder.Configuration["Brand"]));
```

`ParseBrand` turns any unknown or missing value into `neutral`, so a typing mistake cannot
switch on a restricted identity. Without `AddGovUkDesignSystem` the brand is `neutral`.

The brand can also be set for part of a page with `<CascadingValue Value="@brand">` (the
value's type must be `GovUkBrand?`) or on one component with its `Brand` parameter. The
order is: parameter, then cascading value, then the registered options. `GovUkHead`,
`GovUkHeader` and `GovUkFooter` use it.

### Where the brand files come from

`overlay-neutral.css`, `overlay-istanduk.css` and `istanduk-logo.svg` are copied unchanged
from the iStandUK DITA plugin `org.istanduk.gov-uk`, which remains their source. The
version they were copied from, and checksums, are in
[`wwwroot/brand/README.md`](../Blazor.DesignSystem.Components/wwwroot/brand/README.md).

## What works without scripts

Every component below renders complete markup with no render mode and no script.

| Component | Without scripts | What GOV.UK Frontend's script adds |
|---|---|---|
| Header, footer, phase banner, breadcrumbs, back link, pagination, tag, summary list, inset text, warning text | Complete | Nothing |
| Details | Opens and closes (native `<details>`) | Nothing |
| Skip link | Jumps to the main content | Moves focus to it |
| Service navigation | Links always shown | Menu button on narrow screens |
| Input, select, button | Submit in a plain form | Button: optional double-click protection |
| Radios, checkboxes | Submit in a plain form; conditional content always shown | Conditional content shown only when its option is chosen |
| Notification banner | Complete | Success banners take focus on load |
| Error summary | Links jump to the fields | Takes focus on load; links focus the field |

### Forms

Form controls submit like any HTML form control:

```razor
<form method="post" @formname="search" @onsubmit="Submit">
    <AntiforgeryToken />
    <GovUkInput Id="keyword" Name="Keyword" Label="Keyword" Value="@Keyword" />
    <GovUkSelect Id="distance" Name="Distance" Label="Distance" Value="@Distance">
        <GovUkSelectItem Value="" Text="Any distance" />
        <GovUkSelectItem Value="5" Text="Within 5 miles" />
    </GovUkSelect>
    <GovUkRadios Name="Cost" Legend="Cost" SelectedValue="@Cost">
        <GovUkRadioItem Value="free" Label="Free" />
        <GovUkRadioItem Value="paid" Label="Paid" />
    </GovUkRadios>
    <GovUkCheckboxes Name="Audience" Legend="Who is it for?" SelectedValues="@(Audience?.ToList())">
        <GovUkCheckboxItem Value="adults" Label="Adults" />
        <GovUkCheckboxItem Value="carers" Label="Carers" />
    </GovUkCheckboxes>
    <GovUkButton Text="Search" />
</form>

@code {
    [SupplyParameterFromForm(FormName = "search")] private string? Keyword { get; set; }
    [SupplyParameterFromForm(FormName = "search")] private string? Distance { get; set; }
    [SupplyParameterFromForm(FormName = "search")] private string? Cost { get; set; }
    [SupplyParameterFromForm(FormName = "search")] private string[]? Audience { get; set; }
}
```

Things to know:

- **Give controls a `Name`.** An input or select with no `Name` submits under its `Id`.
- **Use `GovUkSelectItem` for options.** The selected option has to be in the HTML. A literal
  `<option>` cannot be marked as selected by the component, so `Value` has no effect on it.
- **Ids are stable.** In a radio or checkbox group the first item's id is the group's `Name`,
  then `Name-2`, `Name-3`. Link an error summary entry to the group with `FieldId="Name"`.
  Two groups with the same `Name` on one page would share ids: give them different names.
- **Same-page links work without script.** Blazor sets `<base href="/">`, which makes a bare
  `#id` link point at the home page. The skip link, back link and error summary write the
  current page's address in front of the fragment. Do the same in your own markup.
- Event callbacks (`ValueChanged`, `OnClick` and so on) are ignored under static rendering.
  They still work when the page has an interactive render mode.

## GOV.UK Frontend's script and Blazor

`GovUkScripts` loads `js/govuk-init.js`, a small module that imports the bundled
`js/govuk-frontend.min.js`. It is a file rather than an inline script, so it works under a
strict Content-Security-Policy.

It initialises **only** these GOV.UK Frontend components: Button, Checkboxes, Error summary,
Notification banner, Radios, Service navigation and Skip link. It deliberately does not call
`initAll()`: this library's Accordion, Tabs, Character count and Password input are driven by
Blazor event handlers, and GOV.UK Frontend would rebuild their markup underneath Blazor.
Those four still need an interactive render mode.

### Enhanced navigation

With `blazor.web.js` on the page, following a link fetches the next page and patches the
existing document instead of loading a new one. Checked against GOV.UK Frontend 6.6.0:

1. The module runs once, so components on the next page would never be initialised.
2. The patch removes `govuk-frontend-supported` from `<body>`, because the server's HTML
   does not have it. That un-hides conditional content and stops GOV.UK Frontend working.
3. The patch keeps elements it can match and resets their attributes to the server's. A kept
   component loses what GOV.UK Frontend added (its `data-govuk-*-init` marker,
   `aria-expanded`, `hidden`) but keeps its event listeners. Initialising it again would
   attach a second set, so a menu button would open and close in one click.

`govuk-init.js` handles all three: on Blazor's `enhancedload` event it puts the body class
back, swaps each kept component for a clean copy of itself, and initialises again. Nothing
needs doing in your pages.

Limits:

- Swapping a component for a copy drops listeners that *your own* script attached inside it.
- Enhanced form posts (`data-enhance` on a form) go through the same path; an error summary
  on the response takes focus as it would on a full page load.

## Checking a page with scripts off

The demo site has a switch that tells the browser to run no script at all:

```powershell
dotnet run --project Blazor.DesignSystem.Web --launch-profile http -- --BlockScripts true
```

Then open `/static-demo`, and `/static-demo?brand=istanduk` for the other brand.
