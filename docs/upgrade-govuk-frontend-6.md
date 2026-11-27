# Upgrade notes: GOV.UK Frontend 5.13.0 to 6.6.0, static rendering and brands

Branch `feature/static-ssr-govuk-6`. Nothing is committed, pushed or published.

## Result

- The solution builds. **514 tests pass** (409 before this work; none were removed, and the
  header, tag and button tests were updated to the 6.x markup).
- `/static-demo` shows the 19 components with no render mode. It was checked in a browser
  in the `neutral` and `istanduk` brands, with scripts on and with scripts blocked.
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
| The previous logo and palette removed; the rebrand is the only GOV.UK look; crown shown in the footer (6.0.0) | Header, footer | Drawn only for the `official` brand |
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
| Default brand is `neutral` | No GDS Transport, crown or "GOV.UK" unless `official` is chosen |
| `GovUkHeader` and `GovUkFooter` render `<header>` / `<footer>` wrappers; classes and attributes go on the inner brand bar / `div.govuk-footer` | CSS selectors such as `header.govuk-header` no longer match |
| Radio and checkbox item ids are `Name`, `Name-2`, ... instead of a process-wide counter | Ids are now the same on every request. Two groups with the same `Name` on one page share ids |
| Inputs and selects with no `Name` submit under their `Id` | They were not submitted at all before |
| `<body>` must not carry `govuk-frontend-supported` in the markup | `GovUkScripts` adds it |
| Skip link, back link and error summary links carry the page address before the fragment | `href` is `search#main-content` rather than `#main-content` on inner pages |

## New

- `GovUkServiceNavigation`, `GovUkServiceNavigationItem` ([docs](service-navigation.md), demo at `/components/service-navigation`).
- `GovUkSelectItem`: an option that is rendered as selected under static rendering.
- `GovUkHead`, `GovUkScripts`, `GovUkBrand`, `AddGovUkDesignSystem`.
- `GovUkButton`: `Name`, `Value`, `PreventDoubleClick`. `GovUkDetails`: `Open`.
- `js/govuk-frontend.min.js` (6.6.0) and `js/govuk-init.js`.
- Demo site: `/static-demo`, a `Brand` setting, `?brand=` for one request, `--BlockScripts true`.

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
5. **Restricted files are still in the package.** `wwwroot/fonts/` (GDS Transport) and
   `wwwroot/images/` (crest, GOV.UK icons) remain, used only by `css/brand-official.css`.
   The iStandUK plugin takes the stricter line of not redistributing them at all. Decide
   whether a public MIT package should carry them.
6. **Licence of the copied overlays.** `overlay-neutral.css` and `overlay-istanduk.css` keep
   their header: © 2026 iStandUK, Apache License 2.0. The package is MIT.
7. **Neutral header markup is inferred.** GOV.UK Frontend 6.3.0's generic header was built
   from the class names in the 6.6.0 stylesheet (`govuk-generic-header`, `__container`,
   `__logo`, `__homepage-link`), not from its Nunjucks template, which was not to hand.
8. **Source maps not copied.** Browser developer tools report a missing `.map` for the
   GOV.UK Frontend files.
9. `AngleSharp` 1.3.0 (a test-only dependency of bUnit) has a known moderate advisory,
   GHSA-pgww-w46g-26qg. This warning was there before the work.

## How "scripts off" was checked

The browser used for the check cannot switch JavaScript off, so the demo site was run with
`--BlockScripts true`, which sends `Content-Security-Policy: script-src 'none'`. The browser
then runs no script, inline or external; the console confirmed every script was blocked, and
`Blazor` was undefined. This is the same as scripts off for everything on these pages. It
does not exercise `<noscript>` content, and the pages have none.
