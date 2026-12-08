using Blazor.DesignSystem.Components;
using Blazor.DesignSystem.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddGovUkCookieConsent();

// Brand: neutral (default) | istanduk | nhs | official. Set "Brand" in appsettings.json,
// or the Brand environment variable, or --Brand on the command line. An unrecognised value
// gives neutral and is logged as a warning.
// AllowEmbeddedView: on for this demo site so that /embed-demo has something to show;
// the library's own default is off.
builder.Services.AddGovUkDesignSystem(options =>
{
    options.UseBrand(builder.Configuration["Brand"]);
    options.AllowEmbeddedView = builder.Configuration.GetValue("AllowEmbeddedView", true);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
// Demo-site switch for checking pages with scripts off: with BlockScripts=true every
// response tells the browser to run no script at all, which is what a browser with
// JavaScript disabled does.
if (builder.Configuration.GetValue<bool>("BlockScripts"))
{
    app.Use(async (context, next) =>
    {
        context.Response.Headers.ContentSecurityPolicy = "script-src 'none'";
        await next();
    });
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
