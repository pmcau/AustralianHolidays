using System.Text.RegularExpressions;
using AngleSharp.Dom;

static class ModuleInitializer
{
    [ModuleInitializer]
    public static void Initialize()
    {
        VerifierSettings.AddExtraSettings(_ => _.OmitTrailingIndentSpace = true);
        VerifyPlaywright.Initialize(installPlaywright: true);
        VerifierSettings.UseSsimForPng();
        VerifierSettings.Inline(maxLines: 10, applyMaxLinesToExisting: true);
        VerifierSettings.InitializePlugins();

        // Blazor's component markers are comments in the page, but one in the title reads back as text when the
        // pretty print parses the html, since a title cannot hold a comment. Verify runs this kind of scrubber
        // before the pretty print, so they are gone by then.
        VerifierSettings.ScrubReplace("html", "<!--!-->", "");
        HtmlPrettyPrint.All(ScrubBuildOutput);
    }

    static Regex fingerprint = new(@"\.[a-z0-9]{10}(?=(\.lib\.module)?\.js$)");

    /// <summary>
    /// The publish fills index.html's preload links, import map and blazor.webassembly script
    /// (OverrideHtmlAssetPlaceholders) with fingerprinted file names and their hashes, which change with
    /// every build of the app and differ between a Debug and a Release one. The map's entries are sorted
    /// by those names, so even their order varies: its content is pinned whole. boot.js adds a link of its
    /// own for BlazorBoot's module, at the test server's address, whose port is picked per run. The
    /// build's link for the same file stays, and that one is dropped.
    /// </summary>
    static void ScrubBuildOutput(INodeList nodes)
    {
        // materialized since removing a node mutates the tree being walked
        foreach (var link in nodes.QuerySelectorAll("link[rel=modulepreload][href^=http]").ToList())
        {
            link.Remove();
        }

        foreach (var map in nodes.QuerySelectorAll("script[type=importmap]"))
        {
            map.TextContent = map.TextContent.Length == 0 ? "" : "scrubbed";
        }

        foreach (var element in nodes.QuerySelectorAll("link[integrity], script[src]"))
        {
            if (element.HasAttribute("integrity"))
            {
                element.SetAttribute("integrity", "sha256-scrubbed");
            }

            var name = element.LocalName == "link" ? "href" : "src";
            element.SetAttribute(name, fingerprint.Replace(element.GetAttribute(name)!, ".{fingerprint}"));
        }
    }
}
