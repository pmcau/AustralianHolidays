namespace AustralianHolidays;

public static partial class Holidays
{
    static ConcurrentDictionary<int, FrozenDictionary<Date, string>> nswCache;

    /// <param name="date">The date to check.</param>
    extension(Date date)
    {
        /// <summary>
        ///  Determines if the date is a public holiday in the New South Wales.
        ///  Reference: https://www.nsw.gov.au/about-nsw/public-holidays
        /// </summary>
        public bool IsNswHoliday() =>
            ForNsw(date.Year)
                .ContainsKey(date);

        /// <summary>
        ///  Determines if the date is a public holiday in the New South Wales.
        ///  Reference: https://www.nsw.gov.au/about-nsw/public-holidays
        /// </summary>
        /// <param name="name">The name of the holiday.</param>
        public bool IsNswHoliday([NotNullWhen(true)] out string? name) =>
            ForNsw(date.Year)
                .TryGetValue(date, out name);
    }

    /// <summary>
    ///  Gets all public holidays for New South Wales for the specified year.
    /// </summary>
    public static IReadOnlyDictionary<Date, string> ForNsw(int year) =>
        nswCache.GetOrAdd(
            year,
            year =>
                BuildNswHolidays(year)
                    .ToHolidayDictionary());

    static IEnumerable<(Date date, string name)> BuildNswHolidays(int year)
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

        var anzacDate = AnzacDayCalculator.GetAnzacDay(year);
        yield return (anzacDate, "Anzac Day");

        // Public Holidays Act 2010 s 4(g) gives 25 April only, whatever the day. The Public Holidays Order 2011 cl 6 declares the
        // Monday in 2026 and 2027, and in no later year.
        // Reference: https://legislation.nsw.gov.au/view/whole/html/inforce/current/sl-2011-0081
        if (year is 2026 or 2027)
        {
            if (anzacDate.DayOfWeek == DayOfWeek.Saturday)
            {
                yield return (new(year, April, 27), "Anzac Day (additional)");
            }

            if (anzacDate.DayOfWeek == DayOfWeek.Sunday)
            {
                yield return (new(year, April, 26), "Anzac Day (additional)");
            }
        }

        var (easterFriday, easterSaturday, easterSunday, easterMonday) = EasterCalculator.ForYear(year);
        yield return (easterFriday, "Good Friday");
        yield return (easterSaturday, "Easter Saturday");
        yield return (easterSunday, "Easter Sunday");
        yield return (easterMonday, "Easter Monday");

        yield return MonarchBirthdayCalculator.GetMonarchBirthday(year);

        // Banks close on the first Monday in August, but "The Bank Holiday is not a declared public holiday" (note 1 to the NSW
        // Government's list), and it is not in the Public Holidays Act 2010 s 4. So it is not listed from 2027.
        // Reference: https://www.nsw.gov.au/about-nsw/public-holidays
        if (year < 2027)
        {
            yield return (Extensions.GetFirstMonday(August, year), "Bank Holiday");
        }

        yield return (Extensions.GetFirstMonday(October, year), "Labour Day");

        // Public Holidays Act 2010 s 4(j) and (k): Christmas Day and Boxing Day each add the Monday after a Saturday, or the Tuesday
        // after a Sunday.
        // Reference: https://legislation.nsw.gov.au/view/whole/html/inforce/current/act-2010-115
        foreach (var date in ChristmasCalculator.Get(year))
        {
            yield return date;
        }
    }
}
