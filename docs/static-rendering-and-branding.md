# Static rendering, scripts and brands

This page covers four things that work together: using the library on a Blazor site with
**static server rendering** (no render mode, no Blazor connection), loading **GOV.UK
Frontend's own script**, choosing a **brand**, and the **embedded view**.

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

The brand rules are those of the iStandUK DITA plugin `org.istanduk.gov-uk`, which is their
source. The library follows it; where the two differ, the plugin is right.

| Setting value | `GovUkBrand` | What you get |
|---|---|---|
| `neutral` (default) | `Neutral` | System fonts (Arial), no crown, no "GOV.UK". A black masthead carrying your organisation or service name. The footer shows your own licence and copyright text. Safe for any service. |
| `istanduk` | `IStandUK` | Everything in neutral, plus the iStandUK logo on a white masthead with a brand-blue (`#003888`) rule, and brand blue wherever GOV.UK Frontend uses its brand colour. |
| `nhs` | `Nhs` | GOV.UK Design System components recoloured to the NHS palette, with the white NHS masthead, the blue NHS logo and an NHS footer. Frutiger is not bundled, so text is Arial unless Frutiger is installed on the reader's device. **Restricted.** |
| `official` | `Official` | The GOV.UK identity: the black `govuk-header` with the crown and wordmark, and a footer that always states the Open Government Licence and "© Crown copyright". GDS Transport is not bundled. **Restricted.** |

> **The GOV.UK crown, the GOV.UK wordmark and the GDS Transport typeface may only be used by
> genuine GOV.UK services. The NHS identity (the letters and the logo) may only be used by NHS
> organisations, or with permission from NHS England or the Department of Health and Social
> Care.** Choosing `official` or `nhs` asserts that you are entitled to that identity.

### No restricted file is shipped

The package contains no GDS Transport font file, no crown crest, no GOV.UK icon, favicon or
share image and no Frutiger, for any brand. A test fails the build if one appears.

- `neutral` and `istanduk` load `overlay-neutral.css`, which points the name "GDS Transport"
  at Arial, so no restricted font is requested or drawn.
- `official` loads the stock stylesheet, which asks the host for
  `/assets/fonts/light-94a07e06a1-v2.woff2` and its three siblings. A genuine GOV.UK service
  serves its licensed copy at that address and the font is used. Any other host answers 404
  (four failed requests per visit) and the text is Arial. The crown is drawn only in the
  header logo, inline; the footer's crest image is suppressed.
- `nhs` loads `govuk-frontend-nhs.min.css` in place of the stock stylesheet, with
  `overlay-nhs.css` and no neutral overlay. It names Frutiger and has no `@font-face` rule,
  so nothing is fetched.

### Setting the brand

Set it once at start-up:

```csharp
builder.Services.AddGovUkDesignSystem(options =>
    options.UseBrand(builder.Configuration["Brand"]));
```

`UseBrand` reads a setting value. A value it does not recognise gives `neutral`, so a typing
mistake cannot switch on a restricted identity, and the mistake is logged as a warning that
names the value (see below). An empty or missing value gives `neutral` silently. To set the
brand in code, assign `options.Brand = GovUkBrand.IStandUK`. Without `AddGovUkDesignSystem`
the brand is `neutral`.

`GovUkBrandExtensions.ParseBrand(value)` still works and still says nothing about an unknown
value. `ParseBrand(value, logger)` logs it, and `TryParseBrand(value, out brand)` tells you
whether the value was recognised.

The brand can also be set for part of a page with `<CascadingValue Value="@brand">` (the
value's type must be `GovUkBrand?`) or on one component with its `Brand` parameter. The
order is: parameter, then cascading value, then the registered options. `GovUkHead`,
`GovUkHeader` and `GovUkFooter` use it.

### Warnings in the log

The library logs through the app's `ILogger`, under the category
`Blazor.DesignSystem.Components.Branding`. It needs no extra package; an app with no logging
registered simply gets no warnings.

| When | Warning | How often |
|---|---|---|
| A component renders with `official` | `Brand 'official': the GOV.UK crown and GDS Transport font are legally restricted to genuine GOV.UK services. …` | Once per process |
| A component renders with `nhs` | `Brand 'nhs': the NHS identity ('NHS' letters and logo) is restricted to NHS organisations; …` | Once per process |
| `UseBrand` was given a value that is not a brand | `Brand value 'offical' is not recognised; using 'neutral'. …` | Once per process for each value |
| `AllowEmbeddedView` is on with `official` or `nhs` | `[GOVK014W]: AllowEmbeddedView is ignored with brand 'nhs': …` | Once per process for each brand |

The restricted-brand warning is logged whichever way the brand was set: options, cascading
value or parameter. The wording follows the plugin's build warnings.

### The header

`neutral`, `istanduk` and `nhs` share one masthead, the plugin's (`app-masthead`), so the
plugin's overlays apply unchanged:

| Brand | In the masthead |
|---|---|
| `neutral` | `OrganisationName`, then `ProductName`, as text on a black bar |
| `istanduk` | The iStandUK logo, then `ProductName` |
| `nhs` | The NHS logo, then `ProductName` |
| `official` | Not the masthead: GOV.UK Frontend's `govuk-header` with the GOV.UK logo, then `ProductName` |

`LogoContent` replaces the brand's logo. The neutral brand does **not** use GOV.UK
Frontend's generic header (`govuk-generic-header`); see the
[upgrade notes](upgrade-govuk-frontend-6.md#the-neutral-header-is-the-plugins-masthead) for
what that gives up.

### The footer

| Brand | Licence and copyright |
|---|---|
| `official` | Always the Open Government Licence logo and statement, and the "© Crown copyright" link. `LicenceText`, `CopyrightText` and `CopyrightUrl` are ignored. No crown in the footer, and no crest image. |
| Every other brand | Only what you pass: `LicenceText` (HTML allowed) and `CopyrightText`, a link when `CopyrightUrl` is set. Nothing by default. Never the crest class (`govuk-footer__copyright-logo`). |

```razor
<GovUkFooter LicenceText="© 2026 Example Council" />
```

### Where the brand files come from

The stylesheets, overlays, `embed.js` and the iStandUK logo are copied unchanged from the
plugin, which remains their source. The version and commit they were copied from, and a
checksum for each, are in
[`wwwroot/brand/README.md`](../Blazor.DesignSystem.Components/wwwroot/brand/README.md). A
test compares every copied file with its recorded checksum, so an edit made here by mistake,
or an upgrade that misses a file, fails the build.

Licences: the package is `MIT AND Apache-2.0`. The library's own code and GOV.UK Frontend are
MIT; the overlays and `embed.js` are Apache-2.0 (© iStandUK). See
[`THIRD-PARTY-NOTICES.md`](../Blazor.DesignSystem.Components/THIRD-PARTY-NOTICES.md), which
is packed with the licence texts.

## Embedded view

Some sites show their own pages inside a frame on another page they control: a kiosk, a
guided tour, a presentation screen. There the header and footer get in the way. The embedded
view mirrors the plugin's `govuk.embed`. It is **off by default**:

```csharp
builder.Services.AddGovUkDesignSystem(options =>
{
    options.UseBrand(builder.Configuration["Brand"]);
    options.AllowEmbeddedView = true;
});
```

```html
<iframe title="Find a local service" src="/search?embed=1"></iframe>
```

With the option on, a page that is **inside a frame** and opened with **`?embed=1`**:

- shows its content without the header (masthead, service navigation, phase banner) or the
  footer; the skip link stays;
- keeps `embed=1` on links to other pages of the same site, so the reader stays in the
  embedded view. A link opened in a new tab, and a link to another site, behave as usual;
- keeps `embed=1` when a form is submitted, GET or POST (this part is the library's own
  addition, `embed-forms.js`; the plugin's pages have no such forms);
- has the class `app-embed` on its `html` element, for your own styles, for example
  `.app-embed .govuk-breadcrumbs { display: none; }`.

Without the parameter, and with the option off, nothing changes and no page loads the scripts.

**The embedded view needs scripts.** The same address opened in a browser window, or with
scripts off, shows the full page. That is deliberate, and the same as the plugin: only a
script can tell that the page is framed, and a copied link must never lead to a page with no
way on. Nothing else about the page depends on it: with scripts off the framed page is the
ordinary static page, header and all, and works as such.

**Not with `official` or `nhs`.** Those identities' header and footer belong on every page.
The option is ignored for them and the log says so (`GOVK014W`).

**Allowing the framing is the host app's job.** The library sets no headers. A site that
sends `Content-Security-Policy: frame-ancestors 'none'` or `X-Frame-Options: DENY` cannot be
framed at all; to frame your own pages send `frame-ancestors 'self'` (or name the framing
site). This has to be a response header: a `<meta>` policy cannot set `frame-ancestors`. Give
the `iframe` a `title` that says what it holds.

`GovUkHead` emits the two scripts in the `<head>`, not deferred, so a framed page never shows
its header first. They are files, not inline scripts, so a strict policy's `'self'` covers
them.

## What works without scripts

Every component below renders complete markup with no render mode and no script.

| Component | Without scripts | What GOV.UK Frontend's script adds |
|---|---|---|
| Header (all four brands), footer, phase banner, breadcrumbs, back link, pagination, tag, summary list, inset text, warning text | Complete | Nothing |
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

Then open `/static-demo`. Add `?brand=istanduk`, `?brand=nhs` or `?brand=official` for the
other brands (a demo-site convenience, for one request), and open `/embed-demo` for the
embedded view.
