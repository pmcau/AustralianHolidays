namespace AustralianHolidays;

public static partial class Holidays
{
    static ConcurrentDictionary<int, FrozenDictionary<Date, string>> waCache;

    /// <param name="date">The date to check.</param>
    extension(Date date)
    {
        /// <summary>
        ///  Determines if the date is a public holiday in Western Australia.
        ///  Reference: https://www.wa.gov.au/service/employment/workplace-arrangements/public-holidays-western-australia
        /// </summary>
        public bool IsWaHoliday() =>
            ForWa(date.Year)
                .ContainsKey(date);

        /// <summary>
        ///  Gets all public holidays for  Western Australia.
        ///  Reference: https://www.wa.gov.au/service/employment/workplace-arrangements/public-holidays-western-australia
        /// </summary>
        public bool IsWaHoliday([NotNullWhen(true)] out string? name) =>
            ForWa(date.Year)
                .TryGetValue(date, out name);
    }

    /// <summary>
    /// Gets all public holidays for Western Australia for the specified year.
    /// </summary>
    public static IReadOnlyDictionary<Date, string> ForWa(int year) =>
        waCache.GetOrAdd(
            year,
            year =>
                BuildWaHolidays(year)
                    .ToHolidayDictionary());

    static IEnumerable<(Date date, string name)> BuildWaHolidays(int year)
    {
        foreach (var holiday in NewYearsDayWithAdditionalMonday(year))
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

        yield return (Extensions.GetFirstMonday(March, year), "Labour Day");

        var (easterFriday, easterSaturday, easterSunday, easterMonday) = EasterCalculator.ForYear(year);
        yield return (easterFriday, "Good Friday");
        yield return (easterSaturday, "Easter Saturday");
        yield return (easterSunday, "Easter Sunday");
        yield return (easterMonday, "Easter Monday");

        var anzacDate = AnzacDayCalculator.GetAnzacDay(year);
        yield return (anzacDate, "Anzac Day");
        if (anzacDate.DayOfWeek == DayOfWeek.Saturday)
        {
            yield return (new(year, April, 27), "Anzac Day (additional)");
        }

        if (anzacDate.DayOfWeek == DayOfWeek.Sunday)
        {
            yield return (new(year, April, 26), "Anzac Day (additional)");
        }

        yield return (Extensions.GetFirstMonday(June, year), "Western Australia Day");

        yield return MonarchBirthdayCalculator.GetMonarchBirthdayWa(year);

        foreach (var date in ChristmasCalculator.Get(year))
        {
            yield return date;
        }
    }
}
