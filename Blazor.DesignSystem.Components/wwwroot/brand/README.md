# Vendored assets and where they came from

These files are copies. Do not edit them here; change them at the source and copy again.
A test (`VendoredFilesTests`) fails the build when a file listed below does not match its
checksum, when a listed file is missing, or when a restricted file appears in `wwwroot`.

Everything was copied from the iStandUK DITA plugin `org.istanduk.gov-uk`, **version 1.4.1**
(`plugin.xml`), at commit `3c50deb` of its repository, on 2026-11-27. The plugin is the
source of truth for the brand rules and remains the source of these files.

**Checksums are SHA-256 of the file with LF line endings**, which is how both repositories
store them. Git may check a file out with CRLF line endings on Windows; the test removes
carriage returns before hashing, so the same checksum holds on every platform.

## GOV.UK Frontend 6.6.0

The compiled files of the [govuk-frontend 6.6.0 release](https://github.com/alphagov/govuk-frontend/releases/tag/v6.6.0)
(© Crown copyright, MIT licence), as vendored in the plugin.

| File here | Source in the plugin | SHA-256 |
|---|---|---|
| `css/govuk-frontend.min.css` | `resource/govuk-frontend/govuk-frontend-6.6.0.min.css` | `c0bcea48a2c9bc7429b5419dbe28a3314355f89df20e2e8fb4e56cc90e64479e` |
| `js/govuk-frontend.min.js` | `resource/govuk-frontend/govuk-frontend-6.6.0.min.js` | `0df90d9ba11d2daeb415b0fbaed10234c892c9c7a0f97213e772047da0fea027` |
| `css/govuk-frontend-nhs.min.css` | `resource/govuk-frontend/govuk-frontend-6.6.0-nhs.min.css` | `82a1678c51a3aae30ca284fb0d5e182ae562b975691b4e4e9256c240b563f576` |

The first two are the release's files, unmodified. The third is the same release recompiled
from its Sass against the NHS Design System palette by the plugin's `tools/branding`; it is
a derivative of govuk-frontend under the same licence. The source maps were not copied, so
browser developer tools report a missing `.map` file; nothing else is affected.

## Brand files

| File here | Source in the plugin | SHA-256 |
|---|---|---|
| `css/overlay-neutral.css` | `resource/css/overlay-neutral.css` | `50af2846ffcfa5df0755e27f1f2bc30d9b1b02b5698d7638a6fb652207a28f10` |
| `css/overlay-istanduk.css` | `resource/css/overlay-istanduk.css` | `5ed62c59b0627e6fb4104b19097fc32fc032c99fea5847d0ef26c5c587f0a320` |
| `css/overlay-nhs.css` | `resource/css/overlay-nhs.css` | `78e269f9a5ef6827ef0a44a31ce38508c6aedde3271937c679b438e3099f9e71` |
| `js/embed.js` | `resource/js/embed.js` | `314437c9ee4354df39f0e13bc6ec8fdba3261d040ce0859e5a1ceb064c6c4685` |
| `brand/istanduk/istanduk-logo.svg` | `resource/brand/istanduk/istanduk-logo.svg` | `0adf17c24d471b3da8b28563147ed3ff158ee6b79222de0da9feae635b9fe03c` |

The overlays and `embed.js` carry their own header: © 2026 iStandUK, Apache License 2.0.
The package's licence expression is `MIT AND Apache-2.0`; see `THIRD-PARTY-NOTICES.md`.

## Taken from the plugin but not as files

| What | Where it is here | Source in the plugin |
|---|---|---|
| NHS logo (nhsuk-frontend, MIT) | `Branding/GovUkLogoMarkup.cs`, `NhsLogoPath` | the `nhs` branch of the masthead in `xsl/furniture.xsl` |
| Open Government Licence logo (govuk-frontend, MIT) | `Branding/GovUkLogoMarkup.cs`, `OglLogoPath` | the `official` branch of the footer in `xsl/furniture.xsl` |
| Masthead base rules and the embedded-view rules | `css/blazor-design-system.css` | `resource/css/plugin.css` |
| The `official` rules | `css/brand-official.css` | `resource/css/overlay-official.css` |

The plugin's `overlay-official.css` is not copied as a file because it styles the plugin's
masthead, and this library keeps GOV.UK Frontend's own `govuk-header` for the `official`
brand. Its one rule that applies here, hiding the crest, is in `css/brand-official.css`.

## Restricted assets: none

The package ships **no** GDS Transport font file, no crown crest, no GOV.UK icon, favicon or
share image, and no Frutiger, for any brand, as the plugin does not.

- `official`: GDS Transport is used only if the host serves it (the stock stylesheet asks
  for `/assets/fonts/…`); otherwise text is Arial. The crown appears only in the header logo.
- `nhs`: Frutiger is used only if it is installed on the reader's device; otherwise Arial.

## Upgrading

Copy the files again from the plugin, then replace the version, commit, date and checksums
above. To print a checksum the way the test computes it:

```sh
tr -d '\r' < css/overlay-neutral.css | sha256sum
```
