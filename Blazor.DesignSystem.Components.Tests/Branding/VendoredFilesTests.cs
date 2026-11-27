using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace Blazor.DesignSystem.Components.Tests.Branding;

/// <summary>
/// The files copied from the iStandUK DITA plugin must stay as they were copied, and the
/// package must carry no restricted asset. A silent edit, or an upgrade that misses a file
/// or its checksum in <c>wwwroot/brand/README.md</c>, fails here.
/// </summary>
public partial class VendoredFilesTests
{
    internal static string ComponentsDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && !File.Exists(Path.Combine(directory.FullName, "Blazor.DesignSystem.sln")))
        {
            directory = directory.Parent;
        }
        Assert.NotNull(directory);
        return Path.Combine(directory!.FullName, "Blazor.DesignSystem.Components");
    }

    internal static string WwwRoot() => Path.Combine(ComponentsDirectory(), "wwwroot");

    // | `css/overlay-neutral.css` | `resource/css/overlay-neutral.css` | `<64 hex digits>` |
    [GeneratedRegex(@"^\|\s*`(?<file>[^`]+)`\s*\|[^|]*\|\s*`(?<sha>[0-9a-f]{64})`\s*\|\s*$", RegexOptions.Multiline)]
    private static partial Regex ChecksumRow();

    public static TheoryData<string, string> RecordedChecksums()
    {
        var readme = File.ReadAllText(Path.Combine(WwwRoot(), "brand", "README.md")).Replace("\r\n", "\n");
        var data = new TheoryData<string, string>();
        foreach (Match row in ChecksumRow().Matches(readme))
        {
            data.Add(row.Groups["file"].Value, row.Groups["sha"].Value);
        }
        return data;
    }

    /// <summary>SHA-256 of the file with LF line endings, as both repositories store it.</summary>
    private static string Checksum(string path)
    {
        var bytes = File.ReadAllBytes(path).Where(b => b != (byte)'\r').ToArray();
        return Convert.ToHexStringLower(SHA256.HashData(bytes));
    }

    [Theory]
    [MemberData(nameof(RecordedChecksums))]
    public void VendoredFile_MatchesItsRecordedChecksum(string file, string expected)
    {
        var path = Path.Combine(WwwRoot(), file.Replace('/', Path.DirectorySeparatorChar));

        Assert.True(File.Exists(path), $"{file} is listed in wwwroot/brand/README.md but is not in wwwroot.");
        Assert.True(
            expected == Checksum(path),
            $"{file} does not match the checksum in wwwroot/brand/README.md. Vendored files are not edited here: " +
            "copy the file again from the plugin, or, after a deliberate upgrade, record its new checksum.");
    }

    [Fact]
    public void EveryVendoredFile_HasARecordedChecksum()
    {
        var recorded = RecordedChecksums().Select(row => (string)row[0]).ToHashSet();

        // Every file the library copies rather than writes.
        string[] vendored =
        [
            "css/govuk-frontend.min.css",
            "css/govuk-frontend-nhs.min.css",
            "js/govuk-frontend.min.js",
            "css/overlay-neutral.css",
            "css/overlay-istanduk.css",
            "css/overlay-nhs.css",
            "js/embed.js",
            "brand/istanduk/istanduk-logo.svg",
        ];
        Assert.Equal(vendored.Order(), recorded.Order());

        // ... and nothing else is in wwwroot except the library's own files.
        string[] own =
        [
            "brand/README.md",
            "css/blazor-design-system.css",
            "css/brand-official.css",
            "js/embed-forms.js",
            "js/govuk-accessibility.js",
            "js/govuk-init.js",
        ];
        var root = WwwRoot();
        var present = Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(root, path).Replace('\\', '/'));
        Assert.Equal(vendored.Concat(own).Order(), present.Order());
    }

    [Fact]
    public void Package_ShipsNoRestrictedAsset()
    {
        var root = WwwRoot();
        var files = Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(root, path).Replace('\\', '/').ToLowerInvariant())
            .ToList();

        // No font file of any kind: GDS Transport and Frutiger are licensed, not bundled.
        Assert.DoesNotContain(files, f => f.EndsWith(".woff") || f.EndsWith(".woff2") || f.EndsWith(".ttf") || f.EndsWith(".otf") || f.EndsWith(".eot"));
        // No crest, GOV.UK icon, favicon or share image.
        Assert.DoesNotContain(files, f => f.Contains("crest") || f.Contains("govuk-icon") || f.Contains("favicon") || f.Contains("opengraph") || f.Contains("crown"));
        Assert.False(Directory.Exists(Path.Combine(root, "fonts")));
        Assert.False(Directory.Exists(Path.Combine(root, "images")));
    }

    [Fact]
    public void OwnStylesheets_NeverFetchAFontOrImage_NorNameTheRestrictedTypeface()
    {
        foreach (var name in new[] { "blazor-design-system.css", "brand-official.css", "overlay-neutral.css", "overlay-istanduk.css", "overlay-nhs.css" })
        {
            var css = StripComments(File.ReadAllText(Path.Combine(WwwRoot(), "css", name)));
            Assert.DoesNotContain("url(", css);
            if (name != "overlay-neutral.css")
            {
                // overlay-neutral.css names it only to point it at Arial.
                Assert.DoesNotContain("GDS Transport", css);
            }
        }
    }

    [Fact]
    public void LicenceTexts_ArePackedWithThePackage()
    {
        var project = File.ReadAllText(Path.Combine(ComponentsDirectory(), "Blazor.DesignSystem.Components.csproj"));

        Assert.Contains("<PackageLicenseExpression>MIT AND Apache-2.0</PackageLicenseExpression>", project);
        Assert.Contains("THIRD-PARTY-NOTICES.md", project);
        Assert.StartsWith("Apache License", File.ReadAllText(Path.Combine(ComponentsDirectory(), "licenses", "Apache-2.0.txt")).TrimStart());
        Assert.Contains("Crown Copyright (Government Digital Service)", File.ReadAllText(Path.Combine(ComponentsDirectory(), "licenses", "govuk-frontend-MIT.txt")));
    }

    private static string StripComments(string css) => Regex.Replace(css, @"/\*.*?\*/", string.Empty, RegexOptions.Singleline);
}
