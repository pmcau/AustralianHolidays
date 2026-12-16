namespace AustralianHolidays;

public static partial class Holidays
{
    static ConcurrentDictionary<int, FrozenDictionary<Date, string>> qldCache;

    /// <param name="date">The date to check.</param>
    extension(Date date)
    {
        /// <summary>
        ///  Determines if the date is a public holiday in Queensland.
        ///  Reference: https://www.qld.gov.au/recreation/travel/holidays/public
        /// </summary>
        public bool IsQldHoliday() =>
            ForQld(date.Year)
                .ContainsKey(date);

        /// <summary>
        ///  Determines if the date is a public holiday in Queensland.
        ///  Reference: https://www.qld.gov.au/recreation/travel/holidays/public
        /// </summary>
        /// <param name="name">The name of the holiday.</param>
        public bool IsQldHoliday([NotNullWhen(true)] out string? name) =>
            ForQld(date.Year)
                .TryGetValue(date, out name);
    }

    /// <summary>
    ///  Gets all public holidays for Queensland for the specified year.
    /// </summary>
    public static IReadOnlyDictionary<Date, string> ForQld(int year) =>
        qldCache.GetOrAdd(
            year,
            year =>
                BuildQldHolidays(year)
                    .ToHolidayDictionary());

    static IEnumerable<(Date date, string name)> BuildQldHolidays(int year)
    {
        var newYears = new Date(year, January, 1);
        yield return (newYears, "New Year's Day");

        // Since Christmas Day 2011 the Holidays Act 1983 adds an extra public holiday when
        // New Year's Day falls on a weekend.
        if (year >= 2012)
        {
            if (newYears.DayOfWeek == DayOfWeek.Saturday)
            {
                yield return (new(year, January, 3), "New Year's Day (additional)");
            }

            if (newYears.DayOfWeek == DayOfWeek.Sunday)
            {
                yield return (new(year, January, 2), "New Year's Day (additional)");
            }
        }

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

        var (easterFriday, easterSaturday, easterSunday, easterMonday) = EasterCalculator.ForYear(year);
        yield return (easterFriday, "Good Friday");
        yield return (easterSaturday, "Easter Saturday");
        yield return (easterSunday, "Easter Sunday");
        yield return (easterMonday, "Easter Monday");

        var anzacDate = AnzacDayCalculator.GetAnzacDay(year);
        yield return (anzacDate, "Anzac Day");
        if (anzacDate.DayOfWeek == DayOfWeek.Sunday)
        {
            yield return (new(year, April, 26), "Anzac Day (additional)");
        }

        yield return (Extensions.GetFirstMonday(May, year), "Labour Day");

        yield return MonarchBirthdayCalculator.GetMonarchBirthdayQld(year);

        yield return (ChristmasCalculator.ChristmasEve(year), "Christmas Eve (partial day)");

        foreach (var date in ChristmasCalculator.Get(year))
        {
            yield return date;
        }
    }
}
