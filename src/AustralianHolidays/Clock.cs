/// <summary>
/// Gives the year a range starts at where the caller does not say. The static API has nowhere to take a
/// <see cref="System.TimeProvider"/>, so this holds one for it, which the tests replace to keep the year still.
/// </summary>
static class Clock
{
    public static TimeProvider TimeProvider { get; set; } = TimeProvider.System;

    public static int CurrentYear => TimeProvider.GetLocalNow().Year;
}
