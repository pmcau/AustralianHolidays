namespace AustralianHolidays;

public static partial class Holidays
{
    static ConcurrentDictionary<int, FrozenDictionary<Date, string>> actCache;

    /// <param name="date">The date to check.</param>
    extension(Date date)
    {
        /// <summary>
        ///  Determines if the date is a public holiday in the Australian Capital Territory.
        ///  Reference: https://www.act.gov.au/living-in-the-act/public-holidays-school-terms-and-daylight-saving
        /// </summary>
        public bool IsActHoliday() =>
            ForAct(date.Year)
                .ContainsKey(date);

        /// <summary>
        ///  Determines if the date is a public holiday in the Australian Capital Territory.
        ///  Reference: https://www.act.gov.au/living-in-the-act/public-holidays-school-terms-and-daylight-saving
        /// </summary>
        /// <param name="name">The name of the holiday.</param>
        public bool IsActHoliday([NotNullWhen(true)] out string? name) =>
            ForAct(date.Year)
                .TryGetValue(date, out name);
    }

    /// <summary>
    /// Gets all public holidays for the Australian Capital Territory for the specified year.
    /// </summary>
    public static IReadOnlyDictionary<Date, string> ForAct(int year) =>
        actCache.GetOrAdd(
            year,
            year => BuildActHolidays(year)
                .ToHolidayDictionary());

    static IEnumerable<(Date date, string name)> BuildActHolidays(int year)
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
            // Holidays Act 1958 s 3(1)(a)(ii): "26 January (Australia Day), or, if that day falls on a Saturday or Sunday, the
            // following Monday". The weekend day is not a public holiday, so it is not listed from 2027.
            // Reference: https://www.legislation.act.gov.au/DownloadFile/a/1958-19/current/PDF/1958-19.PDF
            if (year < 2027)
            {
                yield return (australiaDay, "Australia Day (not holiday)");
            }

            if (australiaDay.DayOfWeek == DayOfWeek.Saturday)
            {
                yield return (new(year, January, 28), "Australia Day (observed)");
            }
            else if (australiaDay.DayOfWeek == DayOfWeek.Sunday)
            {
                yield return (new(year, January, 27), "Australia Day (observed)");
            }
        }

        yield return (Extensions.GetSecondMonday(March, year), "Canberra Day");

        yield return (GetReconciliationDay(year), "Reconciliation Day");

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

        var (easterFriday, easterSaturday, easterSunday, easterMonday) = EasterCalculator.ForYear(year);
        yield return (easterFriday, "Good Friday");
        yield return (easterSaturday, "Easter Saturday");
        yield return (easterSunday, "Easter Sunday");
        yield return (easterMonday, "Easter Monday");

        yield return MonarchBirthdayCalculator.GetMonarchBirthday(year);

        yield return (Extensions.GetFirstMonday(October, year), "Labour Day");

        // Holidays Act 1958 s 3(1)(a)(xii) and (xiii): Christmas Day and Boxing Day each add the Monday after a Saturday, or the
        // Tuesday after a Sunday.
        // Reference: https://www.legislation.act.gov.au/DownloadFile/a/1958-19/current/PDF/1958-19.PDF
        foreach (var date in ChristmasCalculator.Get(year))
        {
            yield return date;
        }

        static Date GetReconciliationDay(int year)
        {
            var startDate = new Date(year, May, 27);
            var dayOfWeek = (int)startDate.DayOfWeek;
            var daysUntilMonday = (8 - dayOfWeek) % 7;
            return startDate.AddDays(daysUntilMonday);
        }
    }
}
