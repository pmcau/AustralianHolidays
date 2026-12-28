namespace AustralianHolidays;

public static partial class Holidays
{
    static ConcurrentDictionary<int, FrozenDictionary<Date, string>> cache;

    /// <param name="date">The date to check.</param>
    extension(Date date)
    {
        /// <summary>
        ///  Determines if the date is a public holiday in Australian for all states.
        /// </summary>
        public bool IsNationalHoliday() =>
            ForNational(date.Year)
                .ContainsKey(date);

        /// <summary>
        ///  Determines if the date is a public holiday in Australian for all states.
        /// </summary>
        /// <param name="name">The name of the holiday.</param>
        public bool IsNationalHoliday([NotNullWhen(true)] out string? name) =>
            ForNational(date.Year)
                .TryGetValue(date, out name);
    }

    /// <summary>
    /// Gets all public holidays that exist in all states.
    /// </summary>
    public static IReadOnlyDictionary<Date, string> ForNational(int year) =>
        cache.GetOrAdd(
            year,
            year =>
                BuildHolidays(year)
                    .ToHolidayDictionary());

    // Before 2027 the list has some days that not every state has, and lacks some that every state has. Those years are left as
    // they were.
    static IEnumerable<(Date date, string name)> BuildHolidays(int year) =>
        year >= 2027
            ? BuildHolidaysInEveryState(year)
            : BuildHolidaysBefore2027(year);

    /// <summary>
    /// The days that are a public holiday in every state. States can name the same day differently, such as Boxing Day and
    /// Proclamation Day, so each takes the commonest name.
    /// </summary>
    static IEnumerable<(Date date, string name)> BuildHolidaysInEveryState(int year) =>
        states
            .SelectMany(_ => DeriveGetHolidaysAction(_)(year))
            .GroupBy(_ => _.Key, _ => _.Value)
            .Where(_ => _.Count() == states.Length)
            .Select(_ => (_.Key, _.GroupBy(_ => _).MaxBy(_ => _.Count())!.Key));

    static IEnumerable<(Date date, string name)> BuildHolidaysBefore2027(int year)
    {
        yield return (new(year, January, 1), "New Year's Day");

        var australiaDay = GetAustraliaDay(year);
        if (australiaDay.IsWeekday())
        {
            yield return (australiaDay, "Australia Day");
        }
        else
        {
            if (australiaDay.DayOfWeek == DayOfWeek.Saturday)
            {
                yield return (new(year, January, 28), "Australia Day (observed)");
            }
            else if (australiaDay.DayOfWeek == DayOfWeek.Sunday)
            {
                yield return (new(year, January, 27), "Australia Day (observed)");
            }
        }

        var anzacDate = AnzacDayCalculator.GetAnzacDay(year);
        yield return (anzacDate, "Anzac Day");
        if (anzacDate.DayOfWeek == DayOfWeek.Saturday)
        {
            yield return (new(year, April, 27), "Anzac Day (additional)");
        }

        var (easterFriday, easterSaturday, easterSunday, easterMonday) = EasterCalculator.ForYear(year);
        yield return (easterFriday, "Good Friday");
        yield return (easterSaturday, "Easter Saturday");
        yield return (easterSunday, "Easter Sunday");
        yield return (easterMonday, "Easter Monday");

        foreach (var date in ChristmasCalculator.Get(year))
        {
            yield return date;
        }
    }
}
