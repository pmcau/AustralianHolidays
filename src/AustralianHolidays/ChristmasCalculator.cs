namespace AustralianHolidays;

public static class ChristmasCalculator
{
    public static Date ChristmasDay(int year) =>
        new(year, 12, 25);

    public static Date ChristmasEve(int year) =>
        new(year, 12, 24);

    public static Date BoxingDay(int year) =>
        new(year, 12, 26);

    /// <summary>
    /// Christmas Day, Boxing Day and the extra day that each adds when it falls on a weekend: the Monday after a Saturday, or the
    /// Tuesday after a Sunday.
    /// </summary>
    public static IEnumerable<(Date date, string name)> Get(int year) =>
        Get(year, sundayChristmasAddsMonday: false);

    /// <param name="year">The year to build.</param>
    /// <param name="sundayChristmasAddsMonday">
    /// True for the Northern Territory and Western Australia, where a Sunday Christmas Day adds the Monday. That is already Boxing
    /// Day, which then adds the Tuesday.
    /// </param>
    internal static IEnumerable<(Date date, string name)> Get(int year, bool sundayChristmasAddsMonday)
    {
        var christmasDay = ChristmasDay(year);
        var boxingDay = BoxingDay(year);

        yield return (christmasDay, "Christmas Day");
        yield return (boxingDay, "Boxing Day");

        // Before 2027 every extra day is named after Christmas Day. Those years are left as they were.
        const string christmasAdditional = "Christmas (additional)";
        var boxingDayAdditional = year >= 2027 ? "Boxing Day (additional)" : christmasAdditional;

        // 27 December is the Monday after a Saturday Christmas Day, or the Tuesday after a Sunday one.
        if (christmasDay.DayOfWeek == DayOfWeek.Saturday)
        {
            yield return (new(year, 12, 27), christmasAdditional);
        }
        else if (christmasDay.DayOfWeek == DayOfWeek.Sunday)
        {
            yield return (new(year, 12, 27), sundayChristmasAddsMonday ? boxingDayAdditional : christmasAdditional);
        }

        // 28 December is the Monday after a Saturday Boxing Day, or the Tuesday after a Sunday one.
        if (!boxingDay.IsWeekday())
        {
            yield return (new(year, 12, 28), boxingDayAdditional);
        }
    }
}