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

    /// <summary>
    /// The first Monday in March until 2027, then the second. In a year with a State general election it is the third, because
    /// the election is on the second Saturday in March, every fourth year (2029, 2033).
    /// Reference: https://www.wa.gov.au/government/announcements/changes-was-public-holidays-commence-2028
    /// Reference: https://www.wa.gov.au/government/media-statements/Barnett%20Liberal%20National%20Government/Fixed-election-date-made-law-20111103
    /// </summary>
    static Date GetWaLabourDay(int year)
    {
        if (year < 2028)
        {
            return Extensions.GetFirstMonday(March, year);
        }

        var secondMonday = Extensions.GetSecondMonday(March, year);
        var isElectionYear = year % 4 == 1;
        return isElectionYear ? secondMonday.AddDays(7) : secondMonday;
    }

    static IEnumerable<(Date date, string name)> BuildWaHolidays(int year)
    {
        // From 2028 the Public and Bank Holiday Amendment Act 2026 moves Labour Day, the King's Birthday and Western Australia
        // Day, and adds Easter Saturday and Show Day. Until then Easter Saturday is not a public holiday: it is not in the
        // Second Schedule of the Public and Bank Holidays Act 1972.
        // Reference: https://www.wa.gov.au/government/announcements/changes-was-public-holidays-commence-2028
        var isAmended = year >= 2028;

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

        yield return (GetWaLabourDay(year), "Labour Day");

        var (easterFriday, easterSaturday, easterSunday, easterMonday) = EasterCalculator.ForYear(year);
        yield return (easterFriday, "Good Friday");
        if (isAmended)
        {
            yield return (easterSaturday, "Easter Saturday");
        }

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

        var westernAustraliaDay = isAmended
            ? Extensions.GetSecondMonday(November, year)
            : Extensions.GetFirstMonday(June, year);
        yield return (westernAustraliaDay, "Western Australia Day");

        yield return MonarchBirthdayCalculator.GetMonarchBirthdayWa(year);

        if (isAmended)
        {
            // Proclaimed each year, for the first Monday of the September/October school holidays. That was the King's
            // Birthday until 2027, and this gives the dates that wa.gov.au lists for 2028 and 2029.
            yield return (Extensions.GetFirstMondayFrom(new(year, September, 23)), "Show Day (Subject to proclamation)");
        }

        foreach (var date in ChristmasCalculator.Get(year))
        {
            yield return date;
        }
    }
}
