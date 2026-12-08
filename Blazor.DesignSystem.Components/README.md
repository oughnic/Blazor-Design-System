# Blazor GOV.UK Design System Components

> ⚠️ **ALPHA VERSION** - This project is in early development. APIs may change, and components may have bugs or incomplete features.

A Blazor component library that implements the [GOV.UK Design System](https://design-system.service.gov.uk/) for building government-style services using .NET Blazor.

## Installation

```bash
dotnet add package Blazor.DesignSystem.Components
```

Or via Package Manager:

```powershell
Install-Package Blazor.DesignSystem.Components
```

## Getting Started

### 1. Add the stylesheets and scripts

Add them to your `App.razor`:

```razor
<head>
    ...
    <GovUkHead />
</head>
<body class="govuk-template__body">
    <Routes />
    <GovUkScripts />
</body>
```

`GovUkHead` emits the bundled GOV.UK Frontend 6.6.0 stylesheet and the overlay for the brand in effect. `GovUkScripts` loads GOV.UK Frontend's own script, so that components work without a Blazor connection, and the JavaScript helper the interactive error summary and cookie banner use.

The default brand is `neutral`: system fonts, no crown and no "GOV.UK". The other brands are `istanduk`, `nhs` and `official`. The crown, the GOV.UK wordmark and GDS Transport may only be used by genuine GOV.UK services, and the NHS identity only by NHS organisations: choose `official` or `nhs` only if you are one, and expect a warning in the log when you do. The package ships no GDS Transport or Frutiger font file and no crest image, for any brand. To choose a brand:

```csharp
builder.Services.AddGovUkDesignSystem(options => options.Brand = GovUkBrand.IStandUK);
// or, from configuration (an unrecognised value gives neutral and is logged):
builder.Services.AddGovUkDesignSystem(options => options.UseBrand(builder.Configuration["Brand"]));
```

Licence: the package is `MIT AND Apache-2.0`. The library's own code and GOV.UK Frontend are MIT; the brand overlays copied from the iStandUK DITA plugin are Apache-2.0. `THIRD-PARTY-NOTICES.md` in the package lists them.

See [Static rendering, scripts and brands](https://github.com/oughnic/Blazor-Design-System/blob/main/docs/static-rendering-and-branding.md) for the brands, the embedded view, forms without scripts and Blazor's enhanced navigation.

### 2. Add the namespace

Add the namespace to your `_Imports.razor`:

```razor
@using Blazor.DesignSystem.Components
```

### 3. (Optional) Register Cookie Consent Service

If you want to use the `GovUkManagedCookieBanner` component, register the cookie consent service in `Program.cs`:

```csharp
using Blazor.DesignSystem.Components;

builder.Services.AddGovUkCookieConsent();
```

### 4. Use the components

```razor
@using Blazor.DesignSystem.Components

<GovUkButton Text="Save and continue" OnClick="HandleClick" />

<GovUkInput 
    Id="email" 
    Label="Email address" 
    Hint="We'll use this to contact you"
    @bind-Value="email" />

@code {
    private string email = "";
    
    private void HandleClick()
    {
        // Handle button click
    }
}
```

## Available Components

All 32 GOV.UK Design System components are implemented:

- **Form Components**: Button, Input, Textarea, Select, Checkboxes, Radios, Date Input, Character Count, File Upload, Password Input
- **Navigation**: Breadcrumbs, Pagination, Header, Back Link, Skip Link, Footer
- **Content**: Accordion, Tabs, Details, Table, Tag, Panel, Warning Text, Inset Text, Notification Banner, Phase Banner, Cookie Banner
- **Form Support**: Error Message, Error Summary, Fieldset, Hint, Label, Summary List, Task List

## Managed Cookie Banner

The `GovUkManagedCookieBanner` component provides a complete cookie consent solution with persistence. It requires the cookie consent service to be registered.

### Setup

1. Register the service in `Program.cs`:

```csharp
using Blazor.DesignSystem.Components;

builder.Services.AddGovUkCookieConsent();
```

2. Add the component to your layout (e.g., `MainLayout.razor`):

```razor
@using Blazor.DesignSystem.Components

<GovUkManagedCookieBanner 
    @rendermode="InteractiveServer"
    Heading="Cookies on My Service"
    ViewCookiesUrl="/cookies" />
```

### Customization

```razor
<GovUkManagedCookieBanner 
    Heading="Cookies on My Service"
    AcceptButtonText="Yes, accept"
    RejectButtonText="No, reject"
    OnConsentChanged="@(accepted => HandleConsent(accepted))">
    <ConsentContent>
        <p class="govuk-body">Custom consent message...</p>
    </ConsentContent>
</GovUkManagedCookieBanner>
```

## Render Modes

Components support Blazor's render modes:

- **Static SSR**: Components render server-side HTML
- **Interactive Server**: Components use SignalR for interactivity
- **Interactive WebAssembly**: Components run in the browser

These components work with no render mode, and with scripts off: header, footer, service navigation, skip link, phase banner, input, button, checkboxes, radios, select, details, tag, summary list, pagination, breadcrumbs, back link, inset text, warning text, notification banner and error summary. See [Static rendering, scripts and brands](https://github.com/oughnic/Blazor-Design-System/blob/main/docs/static-rendering-and-branding.md).

Accordion, Tabs, Character count, Password input and the cookie banner are driven by Blazor event handlers: add `@rendermode InteractiveServer` or `@rendermode InteractiveWebAssembly` to the page that uses them.

## Accessibility

All components follow GOV.UK Design System accessibility standards:

- Proper ARIA attributes and roles
- Keyboard navigation support
- Screen reader announcements for dynamic content
- Error states with proper labelling
- Focus management

## Two-Way Binding

Most input components support `@bind-Value`:

```razor
<GovUkInput @bind-Value="myValue" />
<GovUkTextarea @bind-Value="myText" />
<GovUkSelect @bind-Value="selectedOption">...</GovUkSelect>
```

## Attribution

This project is a derivative work based on the [GOV.UK Design System](https://design-system.service.gov.uk/) and [govuk-frontend](https://github.com/alphagov/govuk-frontend) created by the Government Digital Service (GDS).

## License

`MIT AND Apache-2.0`. The library's own code is MIT - see [LICENSE.txt](https://github.com/oughnic/Blazor-Design-System/blob/main/LICENSE.txt). The brand overlays and `embed.js`, copied unchanged from the iStandUK DITA plugin, are Apache-2.0. `THIRD-PARTY-NOTICES.md` and the `licenses` folder in the package list every third-party file and give the licence texts.

## Links

- [GitHub Repository](https://github.com/oughnic/Blazor-Design-System)
- [GOV.UK Design System](https://design-system.service.gov.uk/)
- [govuk-frontend GitHub](https://github.com/alphagov/govuk-frontend)
