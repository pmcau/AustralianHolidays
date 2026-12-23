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
        HtmlPrettyPrint.All();
    }
}
