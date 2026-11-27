using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Blazor.DesignSystem.Components;

/// <summary>
/// Makes same-page links (<c>#main-content</c>, <c>#field-id</c>) work without script.
/// </summary>
/// <remarks>
/// A Blazor app has <c>&lt;base href="/"&gt;</c>, and a browser resolves a fragment-only link
/// against the base, not the page: on <c>/search</c>, <c>href="#results"</c> goes to
/// <c>/#results</c>. Blazor's and GOV.UK Frontend's scripts hide this by intercepting the
/// click; with scripts off the user lands on the home page. So the link is written with the
/// current page's path and query in front of the fragment.
/// </remarks>
internal static class FragmentLinks
{
    /// <summary>
    /// Returns <paramref name="href"/> unchanged unless it is a fragment-only link and the
    /// current page is not the app's base address, in which case the page's path and query
    /// (relative to the base) are put in front of it.
    /// </summary>
    public static string? Resolve(IServiceProvider services, string? href)
    {
        if (string.IsNullOrEmpty(href) || href[0] != '#')
        {
            return href;
        }

        try
        {
            var navigation = services.GetService<NavigationManager>();
            if (navigation is null)
            {
                return href;
            }

            var page = new Uri(navigation.Uri).GetLeftPart(UriPartial.Query);
            return string.Equals(page, navigation.BaseUri, StringComparison.Ordinal)
                ? href
                : navigation.ToBaseRelativePath(page) + href;
        }
        catch (InvalidOperationException)
        {
            // No current address (the navigation manager has not been initialised).
            return href;
        }
    }
}
