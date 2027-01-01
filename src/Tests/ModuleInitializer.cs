using Microsoft.Extensions.Time.Testing;

public static class ModuleInitializer
{
    [ModuleInitializer]
    public static void Init()
    {
        // The snapshots of a default range start at the current year, so without this they all fail each
        // January. The readme embeds some of them: to move its tables on, change the year and accept them.
        Clock.TimeProvider = new FakeTimeProvider(new(2026, 1, 15, 0, 0, 0, TimeSpan.Zero));

        VerifierSettings.AddExtraSettings(_ => _.OmitTrailingIndentSpace = true);
        VerifierSettings.Inline(maxLines: 10, applyMaxLinesToExisting: true);
        VerifierSettings.InitializePlugins();
    }
}
