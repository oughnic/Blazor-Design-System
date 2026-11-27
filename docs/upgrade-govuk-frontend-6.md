# Upgrade notes: GOV.UK Frontend 5.13.0 to 6.6.0, static rendering and brands

Branch `feature/static-ssr-govuk-6`. Two pieces of work: the move to GOV.UK Frontend 6.6.0
with static rendering and brands, and then the alignment of the brands with the iStandUK
DITA plugin `org.istanduk.gov-uk` ([below](#alignment-with-the-istanduk-dita-plugin)).

## Result

- The solution builds. **574 tests pass** (409 before any of this work).
- `/static-demo` shows the 19 components with no render mode. It was checked in a browser
  in all four brands (`neutral`, `istanduk`, `nhs`, `official`), with scripts on and with
  scripts blocked, and in the embedded view (`/embed-demo`).
- The built package holds no GDS Transport font file, crest or GOV.UK icon.
- How to use it all: [Static rendering, scripts and brands](static-rendering-and-branding.md).

## Breaking changes in GOV.UK Frontend 6.0.0 to 6.6.0 that touch the 19 components

Source: the release notes for v6.0.0, v6.1.0, v6.2.0, v6.3.0, v6.4.0, v6.5.0, v6.5.1 and
v6.6.0, checked against the class names actually present in the 5.13.0 and 6.6.0
stylesheets. Only v6.0.0 is a breaking release. Sass-only changes do not apply: the library
ships the compiled files.

| Change (release) | Components | What was done |
|---|---|---|
| Service name and navigation removed from the header. `govuk-header__content`, `__navigation`, `__navigation-list`, `__navigation-item`, `__menu-button`, `__link`, `__service-name` no longer exist (6.0.0) | Header | Navigation moved to the new service navigation. The `Navigation` parameter and `GovUkHeaderNavItem` are kept and render as service navigation |
| Logo link class is `govuk-header__homepage-link`, not `govuk-header__link govuk-header__link--homepage` (6.0.0) | Header | Updated |
| One `<header class="govuk-template__header">` wraps the header, service navigation and phase banner (6.0.0) | Header, phase banner | `GovUkHeader` renders that element and takes child content. `role="banner"` and `data-module="govuk-header"` dropped: 6.x has no header script |
| One `<footer class="govuk-template__footer">` wraps `<div class="govuk-footer">` (6.0.0) | Footer | Updated. `role="contentinfo"` dropped |
| The previous logo and palette removed; the rebrand is the only GOV.UK look; crown shown in the footer (6.0.0) | Header, footer | The header logo is drawn only for the `official` brand. The footer crown is not drawn at all, following the plugin |
| Phase banner belongs inside `<header>` with `govuk-width-container` (6.0.0, recommended) | Phase banner | Documented and used in the demo; pass `CssClass="govuk-width-container"` |
| `govuk-tag--light-blue` removed. `turquoise` renamed `teal`, `pink` renamed `magenta` (old names deprecated). `govuk-tag--blue` is also gone from the stylesheet, which the notes do not mention (6.0.0) | Tag | Old names accepted and mapped: `turquoise` to `teal`, `pink` to `magenta`, `blue` and `light-blue` to the default blue tag |
| `govuk-pagination__item--ellipses` removed; use `--ellipsis` (6.0.0) | Pagination | Updated |
| Colour palette changed (green, red, purple, brown; functional colours are now CSS custom properties) (6.0.0) | Button, tag, notification banner, error summary, all | No markup change. Colours differ slightly from 5.13.0 |
| New type scale is the default; `govuk-body-xs` and `govuk-!-font-size-14` removed (6.0.0) | All text | No component used the removed classes. Text is larger on small screens |
| `--govuk-frontend-breakpoint-*` properties removed; use `--govuk-breakpoint-*` (6.0.0) | Service navigation script | Nothing to do: the 6.6.0 script reads the new names |
| HTML in a start button should be wrapped in a `<span>` (6.4.0, recommended) | Button | Done for start buttons with child content |

Not in the release notes but found while doing the work:

- `govuk-button--disabled` is not a GOV.UK Frontend class (the `disabled` attribute styles
  the button). The library was emitting it; it no longer does.
- A block-level pagination needs `govuk-pagination--block`; `IsBlockLevel` now adds it.

No breaking change touches: skip link, input, checkboxes, radios, select, details, summary
list, breadcrumbs, back link, inset text, warning text, notification banner, error summary.

## Changes that may affect code using the library

| Change | Effect |
|---|---|
| `css/govuk-frontend.css` is replaced by `css/govuk-frontend.min.css` | Replace the `<link>` with `<GovUkHead />` |
| `GovUkHeader.OrganisationName` no longer defaults to `"GOV.UK"` | Set it, or choose the `official` brand |
| Default brand is `neutral` | No crown or "GOV.UK" unless `official` is chosen. No GDS Transport file for any brand |
| `GovUkHeader` and `GovUkFooter` render `<header>` / `<footer>` wrappers; classes and attributes go on the inner brand bar / `div.govuk-footer` | CSS selectors such as `header.govuk-header` no longer match |
| The brand bar is `div.app-masthead` for every brand except `official` | Selectors on `.govuk-header` match only with `official` |
| `wwwroot/fonts/` and `wwwroot/images/` are gone from the package | Anything that linked to `_content/…/fonts/…` or `_content/…/images/…` (favicons, the crest, the share image) gets a 404. A GOV.UK service supplies its own |
| The footer follows the brand | `official` ignores `LicenceText`, `CopyrightText`, `CopyrightUrl`. Other brands no longer put the crest class on the copyright link, and show the copyright as plain text when there is no `CopyrightUrl` |
| Package licence expression is `MIT AND Apache-2.0` | Licence scanners report Apache-2.0 as well as MIT |
| Radio and checkbox item ids are `Name`, `Name-2`, ... instead of a process-wide counter | Ids are now the same on every request. Two groups with the same `Name` on one page share ids |
| Inputs and selects with no `Name` submit under their `Id` | They were not submitted at all before |
| `<body>` must not carry `govuk-frontend-supported` in the markup | `GovUkScripts` adds it |
| Skip link, back link and error summary links carry the page address before the fragment | `href` is `search#main-content` rather than `#main-content` on inner pages |

## New

- `GovUkServiceNavigation`, `GovUkServiceNavigationItem` ([docs](service-navigation.md), demo at `/components/service-navigation`).
- `GovUkSelectItem`: an option that is rendered as selected under static rendering.
- `GovUkHead`, `GovUkScripts`, `GovUkBrand` (`neutral`, `istanduk`, `nhs`, `official`), `AddGovUkDesignSystem`.
- `GovUkDesignSystemOptions.UseBrand`, `AllowEmbeddedView`; `GovUkBrandExtensions.TryParseBrand`,
  `ParseBrand(value, logger)`, `IsRestricted`.
- Warnings through `ILogger` for restricted brands, unknown brand values and an ignored embedded view.
- `THIRD-PARTY-NOTICES.md` and `licenses/`, packed with the package.
- `GovUkButton`: `Name`, `Value`, `PreventDoubleClick`. `GovUkDetails`: `Open`.
- `js/govuk-frontend.min.js` (6.6.0) and `js/govuk-init.js`.
- Demo site: `/static-demo`, `/embed-demo`, a `Brand` setting, `?brand=` for one request, `--BlockScripts true`.

## Found while testing, and fixed

- **Same-page links went to the home page with scripts off.** Blazor's `<base href="/">`
  makes `href="#keyword"` mean `/#keyword`. Scripts hide this by intercepting the click.
- **A select lost its selection after a form post.** Literal `<option>` elements are compiled
  to a block of markup that nothing can mark as selected; hence `GovUkSelectItem`.
- **Blazor's enhanced navigation undoes GOV.UK Frontend.** It removes the body class and the
  init markers but leaves event listeners attached. `govuk-init.js` repairs this after each
  navigation. Details in [Static rendering, scripts and brands](static-rendering-and-branding.md#enhanced-navigation).

## Reported, not fixed

1. **Package name mismatch.** `README.md` and `Blazor.DesignSystem.Components/README.md` say
   `dotnet add package Blazor.DesignSystem.Components` and
   `<PackageReference Include="Blazor.DesignSystem.Components" Version="1.0.0-alpha.1" />`.
   The project file's `PackageId` is `GovUK.Blazor.DesignSystem.Components`, version
   `1.0.0-alpha.2`. The `_content/GovUK.Blazor.DesignSystem.Components/...` paths in the same
   READMEs are right. The project file's description also says "32 components".
2. **Other components and the 6.x move.** No other component uses a class that 6.x removed
   (every `govuk-*` class in every component was checked against both stylesheets). What
   does change for them:
   - All components pick up the new palette and the larger small-screen type scale.
   - Cookie banner: colours follow the rebrand.
   - Character count: `data-maxwords` is deprecated in 6.6.0 in favour of `maxlength` with a
     count type. The component still emits it; harmless, because the library counts in Blazor.
   - File upload: 6.2.0 renamed the enhanced wrapper to `govuk-file-upload-wrapper`. The
     component does not use the enhanced markup, so nothing breaks.
   - Panel: 6.4.0 adds an interruption variant; not implemented.
   - Docs and demo pages still say "GOV.UK" in many examples (`OrganisationName="GOV.UK"`,
     page titles "… - GOV.UK Design System").
3. **Components that still need an interactive render mode.** Accordion, Tabs, Character
   count, Password input, File upload events and the cookie banner are driven by Blazor event
   handlers. Under static rendering they render but do not respond. Accordion, Tabs,
   Character count and Password input carry `data-module` attributes, so `govuk-init.js`
   deliberately does not hand them to GOV.UK Frontend. Converting them to GOV.UK Frontend's
   own markup would make them work statically.
4. **Tabs navigate away (already in 5.13.0).** On `/components/tabs`, clicking a tab goes to
   `/#past-week`, the home page. The same happens on the untouched baseline commit. The tab
   links are `href="#id"`, which the base address turns into a link to the home page, and
   Blazor's enhanced navigation follows it before the component's handler runs.
5. **Resolved: restricted files.** `wwwroot/fonts/` and `wwwroot/images/` are deleted; see
   [Alignment with the iStandUK DITA plugin](#alignment-with-the-istanduk-dita-plugin).
6. **Resolved: licence of the copied overlays.** The package is now `MIT AND Apache-2.0` and
   carries the notices and licence texts.
7. **Resolved: the neutral header.** It is now the plugin's masthead, not an inferred
   generic header.
8. **Source maps not copied.** Browser developer tools report a missing `.map` for the
   GOV.UK Frontend files.
9. `AngleSharp` 1.3.0 (a test-only dependency of bUnit) has a known moderate advisory,
   GHSA-pgww-w46g-26qg. This warning was there before the work.

## Alignment with the iStandUK DITA plugin

The plugin (`org.istanduk.gov-uk` 1.4.1, commit `3c50deb`) is the source of truth for the
brand rules. Eight changes brought the library into line with it.

| # | Change | What was done |
|---|---|---|
| 1 | No restricted assets | `wwwroot/fonts/` (GDS Transport) and `wwwroot/images/` (crest, GOV.UK icons, favicons, share image) deleted. `css/brand-official.css` now only hides the crest, as the plugin's `overlay-official.css` does. The footer crown is gone: the crown is in the header logo only |
| 2 | Warn on a restricted brand | `official` and `nhs` are logged through `ILogger`, once per process each, however the brand was set. No new package: `ILoggerFactory` is resolved if the app has one |
| 3 | Footer follows the brand | `official` always shows the Open Government Licence statement and "© Crown copyright". Other brands show only the caller's text and never the crest class |
| 4 | Unknown brand value | Still `neutral`, now logged by name. New `options.UseBrand(value)`, `TryParseBrand`, `ParseBrand(value, logger)`; `ParseBrand(value)` unchanged |
| 5 | `nhs` brand | `govuk-frontend-nhs.min.css` and `overlay-nhs.css` copied unchanged; the NHS logo taken from the plugin's masthead. `GovUkHead` loads the recoloured stylesheet in place of the stock one, with no neutral overlay. Frutiger is not bundled |
| 6 | Embedded view | `AllowEmbeddedView`, off by default; `embed.js` copied unchanged; ignored with warning `GOVK014W` for `official` and `nhs` |
| 7 | One neutral look | `neutral` renders the plugin's masthead. `istanduk` and `nhs` use the same structure, so the plugin's overlays apply unchanged. `official` stays on `govuk-header` |
| 8 | Licences | `PackageLicenseExpression` is `MIT AND Apache-2.0`; `THIRD-PARTY-NOTICES.md` and the licence texts are packed |

Also: a test (`VendoredFilesTests`) checks every copied file against the checksum in
`wwwroot/brand/README.md`, and fails if a font, crest or GOV.UK icon file appears in
`wwwroot`.

### Decisions made along the way

1. **`official` asks the host for GDS Transport.** The stock stylesheet, unmodified, requests
   `/assets/fonts/*.woff2` and `*.woff`. This is how "used only if installed on the host"
   works: a GOV.UK service serves the font there; every other host answers 404, four failed
   requests per visit, and the text is Arial. The plugin behaves the same way. The
   alternative, pointing the name at Arial as the neutral overlay does, would stop the 404s
   but also stop a genuine service's font from loading.
2. **`official` ignores `LicenceText`, `CopyrightText` and `CopyrightUrl`.** "Always shows"
   was read as "the caller cannot replace it". Meta links, navigation and custom content
   still render.
3. **The footer crown is removed, not just the crest.** GOV.UK Frontend 6 draws a crown above
   the footer; the plugin does not, and the instruction was to follow the plugin.
4. **Checksums are of the file with LF line endings.** Both repositories store these files
   with LF and Git checks them out with CRLF on this PC, so a checksum of the checked-out
   bytes would fail on any other platform. The checksums recorded after the first piece of
   work were of the CRLF bytes; they are replaced. The test strips carriage returns before
   hashing. The files themselves are unchanged.
5. **The unknown-value warning is logged at first render, not at start-up.** `UseBrand` runs
   while services are being registered, before a logger exists. It keeps the value
   (`UnrecognisedBrandValue`) and the first branded component to render logs it. The
   one-argument `ParseBrand` has no logger and stays silent; that is the reason for
   `UseBrand`. The demo site's `?brand=` override ignores unknown values without logging,
   because that value comes from the visitor.
6. **"Once per process" is held in a static.** Tests register their own instance to observe
   the warnings in isolation; this needed `InternalsVisibleTo` for the test project.
7. **The NHS and OGL logos are inline constants, not files**, because the overlay colours the
   NHS logo with `currentColor`. They are compared with the plugin's text when copied but are
   outside the checksum test, which covers files.
8. **`overlay-official.css` is not copied as a file.** It styles the plugin's masthead, and
   `official` here keeps `govuk-header`. Its one applicable rule is in `brand-official.css`.
9. **The embedded view also hides the service navigation, and does not hide pagination.** The
   plugin has no service navigation; its pagination is previous/next page furniture, whereas
   here pagination is part of a page's content (search results).
10. **`embed-forms.js` is an addition to the plugin's behaviour.** Browser testing showed that
    a submitted form dropped `embed=1` and brought the header back inside the frame. The
    plugin's `embed.js` handles links only, and is left unchanged; a small file of the
    library's own carries `embed=1` through GET and POST forms and restores the class after
    Blazor's enhanced navigation.
11. **For `istanduk` and `nhs` the masthead text is `ProductName`**; `OrganisationName` is
    ignored because the logo names the organisation. The plugin shows one name, the service
    name.
12. **Demo site only:** `AllowEmbeddedView` is on in its `appsettings.json`, so that
    `/embed-demo` has something to show. The library's default is off.

### The neutral header is the plugin's masthead

The neutral brand used GOV.UK Frontend 6.3.0's generic header (`govuk-generic-header`). It
now renders the plugin's masthead: a black bar carrying the name. What a site loses:

- **Upstream maintenance.** The generic header is a GOV.UK Frontend component: its markup,
  focus states, forced-colours behaviour and print styles are maintained and tested by GDS,
  and improve with each release. The masthead's rules are a few lines in
  `css/blazor-design-system.css`, following the plugin's `plugin.css`, and are this
  library's to maintain.
- **Theming by custom property.** The generic header takes its text colour from
  `--govuk-text-colour`, so it follows GOV.UK Frontend's theming. The masthead's colours are
  fixed values; a different look needs an overlay stylesheet, which is how `istanduk` and
  `nhs` do it.
- **GOV.UK Frontend's type scale in the header.** The generic header sets the name at 30px
  with GOV.UK Frontend's font stack and print size. The masthead sets it at 24px bold Arial.
- **The `--full-width` container variant** and the `govuk-header__product-name` span, which
  the neutral header used to render for `ProductName`. The masthead joins the two names as
  plain text.

What it gains: one header structure for `neutral`, `istanduk` and `nhs`, the same as the
plugin's pages, so the plugin's overlays apply byte for byte and a site and its published
manual look alike.

To reverse it: in `GovUkHeader.razor`, give `GovUkBrand.Neutral` its own `case` that renders
`govuk-generic-header` (the markup is in commit `4a977d5`), and restore the tests that look
for it. Nothing else depends on the choice.

### Could not be verified

- **The `official` brand with GDS Transport present.** No licensed copy was available, so the
  "host serves the font" path was not seen working; only the fallback to Arial and the four
  404 requests were.
- **The `nhs` brand with Frutiger installed.** Only the Arial fallback was seen.
- **The copyright line for the NHS logo.** `THIRD-PARTY-NOTICES.md` says the artwork is
  nhsuk-frontend's, MIT, "Copyright NHS England", on the plugin's word; nhsuk-frontend's own
  licence file was not read, because nothing was to be downloaded.
- **A checkout on Linux or macOS.** The checksum test is written to pass there (LF bytes),
  but was run only on this Windows PC.
- **A real cross-site frame.** The embedded view was checked with the demo site framing its
  own page. Framing from another origin, and a host that sends `frame-ancestors`, were not.

## How "scripts off" was checked

The browser used for the check cannot switch JavaScript off, so the demo site was run with
`--BlockScripts true`, which sends `Content-Security-Policy: script-src 'none'`. The browser
then runs no script, inline or external; the console confirmed every script was blocked, and
`Blazor` was undefined. This is the same as scripts off for everything on these pages. It
does not exercise `<noscript>` content, and the pages have none.
