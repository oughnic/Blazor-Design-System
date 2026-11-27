using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using AngleSharp.Html.Parser;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.JSInterop;

namespace Blazor.DesignSystem.Components.Tests.StaticRendering;

/// <summary>
/// Renders components the way static server rendering does: once, to an HTML string, with
/// ASP.NET Core's own <see cref="HtmlRenderer"/>. There is no render mode, no event handling
/// and no JavaScript; any JS interop call fails the test.
/// </summary>
internal static class StaticRenderer
{
    /// <summary>Renders a component to HTML with no render mode.</summary>
    public static async Task<string> RenderHtmlAsync<TComponent>(
        Dictionary<string, object?>? parameters = null,
        Action<IServiceCollection>? configureServices = null)
        where TComponent : IComponent
    {
        var services = new ServiceCollection();
        services.AddSingleton<IJSRuntime, NoJavaScriptRuntime>();
        configureServices?.Invoke(services);

        await using var provider = services.BuildServiceProvider();
        await using var renderer = new HtmlRenderer(provider, NullLoggerFactory.Instance);

        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var view = parameters is null ? ParameterView.Empty : ParameterView.FromDictionary(parameters);
            var output = await renderer.RenderComponentAsync<TComponent>(view);
            return output.ToHtmlString();
        });
    }

    /// <summary>Renders a component with no render mode and parses the result.</summary>
    public static async Task<IHtmlDocument> RenderAsync<TComponent>(
        Dictionary<string, object?>? parameters = null,
        Action<IServiceCollection>? configureServices = null)
        where TComponent : IComponent
    {
        var html = await RenderHtmlAsync<TComponent>(parameters, configureServices);
        AssertNoInteractivity(html);
        return Parse(html);
    }

    /// <summary>
    /// Renders a component inside a plain HTML form and returns the form data
    /// a browser would send when it is submitted, as name and value pairs in order.
    /// </summary>
    public static async Task<List<KeyValuePair<string, string>>> SubmitAsync<TComponent>(
        Dictionary<string, object?>? parameters = null)
        where TComponent : IComponent
    {
        var html = await RenderHtmlAsync<TComponent>(parameters);
        AssertNoInteractivity(html);
        // A GET form, so the form data set can be read from the URL the browser would request.
        // The data set (names, values, order) is the same one a POST would send as its body.
        var document = Parse($"<form method=\"get\" action=\"/submit\">{html}</form>");
        var form = (IHtmlFormElement)document.QuerySelector("form")!;

        var request = form.GetSubmission();
        Assert.NotNull(request);
        var body = request!.Target.Search.TrimStart('?');

        return body
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(pair => pair.Split('=', 2))
            .Select(parts => new KeyValuePair<string, string>(
                Uri.UnescapeDataString(parts[0].Replace('+', ' ')),
                parts.Length > 1 ? Uri.UnescapeDataString(parts[1].Replace('+', ' ')) : string.Empty))
            .ToList();
    }

    public static IHtmlDocument Parse(string html) =>
        new HtmlParser().ParseDocument($"<!DOCTYPE html><html><body>{html}</body></html>");

    /// <summary>
    /// Static output must carry no trace of Blazor event handling or component markers.
    /// </summary>
    public static void AssertNoInteractivity(string html)
    {
        Assert.DoesNotContain("blazor:", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<!--Blazor:", html, StringComparison.Ordinal);
        Assert.DoesNotContain("_bl_", html, StringComparison.Ordinal);
    }

    /// <summary>A child-content fragment holding one component.</summary>
    public static RenderFragment Component<TComponent>(params (string Name, object? Value)[] attributes)
        where TComponent : IComponent => builder =>
    {
        builder.OpenComponent<TComponent>(0);
        var sequence = 1;
        foreach (var (name, value) in attributes)
        {
            builder.AddComponentParameter(sequence++, name, value);
        }
        builder.CloseComponent();
    };

    /// <summary>A fragment made of several fragments, in order.</summary>
    public static RenderFragment Many(params RenderFragment[] fragments) => builder =>
    {
        var sequence = 0;
        foreach (var fragment in fragments)
        {
            builder.OpenRegion(sequence++);
            fragment(builder);
            builder.CloseRegion();
        }
    };

    /// <summary>A fragment of plain text.</summary>
    public static RenderFragment Text(string text) => builder => builder.AddContent(0, text);

    public static Dictionary<string, object?> Parameters(params (string Name, object? Value)[] values) =>
        values.ToDictionary(v => v.Name, v => v.Value);

    /// <summary>Fails any attempt to call JavaScript, as static server rendering does.</summary>
    private sealed class NoJavaScriptRuntime : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) =>
            throw new InvalidOperationException($"JavaScript interop ('{identifier}') was called during static rendering.");

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) =>
            throw new InvalidOperationException($"JavaScript interop ('{identifier}') was called during static rendering.");
    }
}
