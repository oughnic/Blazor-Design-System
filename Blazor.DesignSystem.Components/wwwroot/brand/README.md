# Vendored assets and where they came from

These files are copies. Do not edit them here; change them at the source and copy again.

## GOV.UK Frontend 6.6.0

| File here | Source |
|---|---|
| `css/govuk-frontend.min.css` | `govuk-frontend-6.6.0.min.css` |
| `js/govuk-frontend.min.js` | `govuk-frontend-6.6.0.min.js` |

The compiled files of the [govuk-frontend 6.6.0 release](https://github.com/alphagov/govuk-frontend/releases/tag/v6.6.0),
unmodified (© Crown copyright, MIT licence). They were copied from the copy vendored in the
iStandUK DITA plugin (below). The source maps were not copied, so browser developer tools
report a missing `.map` file; nothing else is affected.

## iStandUK brand files

Copied unchanged from the iStandUK DITA plugin `org.istanduk.gov-uk`, **version 1.4.1**
(`plugin.xml`), at commit `3c50deb` of its repository, on 2026-11-26. The plugin remains the
source of these files.

| File here | Source in the plugin | SHA-256 |
|---|---|---|
| `css/overlay-neutral.css` | `resource/css/overlay-neutral.css` | `436a2c508f361aec98cec675e324b14e1cb76076fb46b83988ec4a5a736e1036` |
| `css/overlay-istanduk.css` | `resource/css/overlay-istanduk.css` | `905ef8fe0018bf56e3d1467ae0824888efebe0e6d8c64754399e736864a7f213` |
| `brand/istanduk/istanduk-logo.svg` | `resource/brand/istanduk/istanduk-logo.svg` | `dc202c313d7a6f9e1d446b6c544fd78e19563157702a0f07407240bbf3132ffd` |

The two overlays carry their own header: © 2026 iStandUK, Apache License 2.0. The rest of
this package is MIT.

The plugin's `overlay-official.css` was **not** copied. It styles the plugin's own masthead
and hides the crest because the plugin does not ship it. This package has its own
`css/brand-official.css` instead.

## Restricted assets

`fonts/` (GDS Transport) and `images/` (crown crest, GOV.UK icons) may only be used by
genuine GOV.UK services. They are referenced only by `css/brand-official.css`, which is
loaded only when the brand is `official`.
