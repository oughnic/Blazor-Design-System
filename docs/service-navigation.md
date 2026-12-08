# Service Navigation Component

Use service navigation to show users which service they are using and to let them move
around it. Since GOV.UK Frontend 6 it replaces the service name and navigation links that
used to sit in the header.

It works under static server rendering. The menu button for narrow screens is an
enhancement added by GOV.UK Frontend's script (see `GovUkScripts`); with scripts off the
links are always shown.

## Components

| Component | Description |
|-----------|-------------|
| `GovUkServiceNavigation` | The service name and the list of navigation links |
| `GovUkServiceNavigationItem` | One navigation link |

## Basic Usage

```razor
@using Blazor.DesignSystem.Components

<GovUkServiceNavigation ServiceName="Find a local service" ServiceUrl="/">
    <GovUkServiceNavigationItem Href="/" Text="Home" IsCurrent="true" />
    <GovUkServiceNavigationItem Href="/search" Text="Search" />
    <GovUkServiceNavigationItem Href="/about" Text="About" />
</GovUkServiceNavigation>
```

## GovUkServiceNavigation Parameters

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `ServiceName` | `string?` | `null` | The service name, shown before the links |
| `ServiceUrl` | `string?` | `null` | Where the service name links to; plain text if unset |
| `ChildContent` | `RenderFragment?` | `null` | The `GovUkServiceNavigationItem` components |
| `StartSlot` | `RenderFragment?` | `null` | Content before the service name and links |
| `EndSlot` | `RenderFragment?` | `null` | Content after the service name and links |
| `AriaLabel` | `string` | `"Service information"` | Label of the landmark, used when there is a service name |
| `NavigationLabel` | `string` | `"Menu"` | Label of the `<nav>` |
| `NavigationId` | `string` | `"navigation"` | Id of the list, which the menu button controls |
| `MenuButtonText` | `string` | `"Menu"` | Text of the menu button |
| `ShowMenuButton` | `bool` | `true` | Include the menu button for narrow screens |
| `IsInverse` | `bool` | `false` | Light text on the brand colour |
| `ContainerClass` | `string` | `"govuk-width-container"` | Class of the width container |
| `CssClass` | `string?` | `null` | Additional CSS classes |
| `AdditionalAttributes` | `Dictionary<string, object>?` | `null` | Additional HTML attributes |

## GovUkServiceNavigationItem Parameters

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Href` | `string?` | `null` | Link URL; the item is plain text if unset |
| `Text` | `string?` | `null` | Item text |
| `ChildContent` | `RenderFragment?` | `null` | Item content (takes precedence over `Text`) |
| `IsCurrent` | `bool` | `false` | This item is the page being viewed (`aria-current="page"`) |
| `IsActive` | `bool` | `false` | The user is within this section (`aria-current="true"`) |
| `CssClass` | `string?` | `null` | Additional CSS classes for the list item |
| `AdditionalAttributes` | `Dictionary<string, object>?` | `null` | Additional HTML attributes for the link |

## Examples

### In the header

GOV.UK Frontend 6 expects one `<header>` element wrapping the brand bar and the service
navigation. `GovUkHeader` renders that element, so put the service navigation in its child
content:

```razor
<GovUkHeader OrganisationName="My organisation">
    <GovUkServiceNavigation ServiceName="My service" ServiceUrl="/">
        <GovUkServiceNavigationItem Href="/" Text="Home" IsCurrent="true" />
        <GovUkServiceNavigationItem Href="/search" Text="Search" />
    </GovUkServiceNavigation>
    <GovUkPhaseBanner Tag="Beta" CssClass="govuk-width-container">
        This is a new service.
    </GovUkPhaseBanner>
</GovUkHeader>
```

### Service name only

```razor
<GovUkServiceNavigation ServiceName="My service" ServiceUrl="/" />
```

### Navigation only

Without a service name the component is not a landmark of its own; the `<nav>` inside it is.

```razor
<GovUkServiceNavigation>
    <GovUkServiceNavigationItem Href="/" Text="Home" />
    <GovUkServiceNavigationItem Href="/search" Text="Search" IsActive="true" />
</GovUkServiceNavigation>
```

### Current page or active section

- `IsCurrent`: the link is the page being viewed.
- `IsActive`: the user is somewhere inside that section, for example on a result page
  under "Search".

Both highlight the item.

### Two on one page

The menu button finds its list by id. If a page has two service navigations, give each a
different `NavigationId`.

## Without scripts

| | Scripts on | Scripts off |
|---|---|---|
| Wide screen | Links in a row | Links in a row |
| Narrow screen | Menu button; links shown when it is pressed | Links always shown, stacked |

## Upgrading from header navigation

`GovUkHeader`'s `Navigation` parameter and `GovUkHeaderNavItem` still work: the items are
now rendered in a service navigation below the brand bar, because GOV.UK Frontend 6 has no
header navigation styles. New pages should use `GovUkServiceNavigation` directly.
