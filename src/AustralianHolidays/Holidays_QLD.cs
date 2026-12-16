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
        // Before 2011 the Monday replaced a weekend New Year's Day. The Holidays Amendment Act 2010
        // kept both 1 and 3 January 2011, and since Christmas 2011 the Holidays Act 1983 adds the
        // Monday as an extra public holiday.
        var newYearsDays = year >= 2011
            ? NewYearsDayWithAdditionalMonday(year)
            : NewYearsDayWithSubstituteMonday(year);
        foreach (var holiday in newYearsDays)
        {
            yield return holiday;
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
