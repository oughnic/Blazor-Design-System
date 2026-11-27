# Third-party notices

The package `GovUK.Blazor.DesignSystem.Components` is licensed **MIT AND Apache-2.0**: its
own code is MIT (`LICENSE.txt` at the root of the repository), and it carries the files
below under their own licences. Checksums and the exact source of each vendored file are
in `wwwroot/brand/README.md`.

## GOV.UK Frontend 6.6.0 (MIT)

- `wwwroot/css/govuk-frontend.min.css`, `wwwroot/js/govuk-frontend.min.js`: the compiled
  files of the [govuk-frontend](https://github.com/alphagov/govuk-frontend) 6.6.0 release,
  unmodified.
- `wwwroot/css/govuk-frontend-nhs.min.css`: the same release recompiled from its Sass
  against the NHS Design System palette by the iStandUK DITA plugin. A derivative work of
  govuk-frontend under the same licence and attribution; it carries colours and metrics only.
- The GOV.UK logo (crown and wordmark) and the Open Government Licence logo drawn by
  `GovUkHeader` and `GovUkFooter` for the `official` brand (`Branding/GovUkLogoMarkup.cs`).

Copyright (C) 2017 Crown Copyright (Government Digital Service). MIT licence:
`licenses/govuk-frontend-MIT.txt`.

Not included, for any brand: the GDS Transport typeface and the crown crest and GOV.UK icon
images. They are not MIT licensed and are reserved for official GOV.UK services.

## iStandUK DITA plugin `org.istanduk.gov-uk` 1.4.1 (Apache-2.0)

- `wwwroot/css/overlay-neutral.css`
- `wwwroot/css/overlay-istanduk.css`
- `wwwroot/css/overlay-nhs.css`
- `wwwroot/js/embed.js`

Copyright 2026 iStandUK. Licensed under the Apache License, Version 2.0:
`licenses/Apache-2.0.txt`. The files are unmodified copies and keep their own headers.
`wwwroot/css/blazor-design-system.css` and `wwwroot/css/brand-official.css` are this
library's own files (MIT) whose rules follow the plugin's `plugin.css` and
`overlay-official.css`.

## iStandUK logo

`wwwroot/brand/istanduk/istanduk-logo.svg`, copied unchanged from the same plugin, which
took it from the iStandUK [adoption-tracker](https://github.com/iStandUK/adoption-tracker)
repository. The artwork is outlined paths, so it needs and carries no font. The logo is
iStandUK's mark: the licences above grant no right to use it other than to identify
iStandUK.

## NHS logo (MIT)

The NHS logo drawn by `GovUkHeader` for the `nhs` brand (`Branding/GovUkLogoMarkup.cs`) is
the artwork of [nhsuk-frontend](https://github.com/nhsuk/nhsuk-frontend), MIT licence, taken
as drawn in the plugin's masthead (`xsl/furniture.xsl`). Copyright NHS England; see
nhsuk-frontend's `LICENCE.md` for its notice.

## Brands are not licensed by any of this

The MIT and Apache licences grant no right to the GOV.UK or NHS identities. The `official`
brand is for genuine GOV.UK services, and the `nhs` brand for NHS organisations or others
with permission from NHS England or the Department of Health and Social Care. The library
logs a warning when either is used.
