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
    /// The first Monday in March until 2027, then "the 2nd Monday in March or, when that day falls on the next Monday following
    /// a 2nd Saturday in March that is a date fixed for polling under the Electoral Act 1907 section 71(5)(a), the 3rd Monday in
    /// March" (Public and Bank Holidays Amendment Act 2026 s 5(1)).
    /// Reference: https://www.legislation.wa.gov.au/legislation/prod/filestore.nsf/FileURL/mrdoc_49945.pdf/$FILE/Public%20and%20Bank%20Holidays%20Amendment%20Act%202026%20-%20%5B00-00-00%5D.pdf
    /// Polling is every four years: Legislative Council seats are vacated 4 years from the 22 May after an election
    /// (Constitution Acts Amendment Act 1899 s 8(2)), and an early Legislative Assembly election does not change that.
    /// Reference: https://www.legislation.wa.gov.au/legislation/statutes.nsf/law_a242.html
    /// </summary>
    static Date GetWaLabourDay(int year)
    {
        if (year < 2028)
        {
            return Extensions.GetFirstMonday(March, year);
        }

        // Polling is every fourth year (2029, 2033). The second Monday comes straight after the second Saturday only when it is
        // the 10th or later. In 2037 it is the 9th, before polling on the 14th, so Labour Day stays there.
        var secondMonday = Extensions.GetSecondMonday(March, year);
        var isElectionYear = year % 4 == 1;
        if (isElectionYear && secondMonday.Day >= 10)
        {
            return secondMonday.AddDays(7);
        }

        return secondMonday;
    }

    /// <summary>
    /// Proclaimed each year, to coincide with the first Monday of the September/October school holidays.
    /// Reference: https://www.wa.gov.au/government/announcements/changes-was-public-holidays-commence-2028
    /// </summary>
    static Date GetWaShowDay(int year)
    {
        if (SchoolHolidays.CoveredYears(WA).Contains(year))
        {
            var (_, _, termThreeEnd) = SchoolHolidays.GetTerms(WA, year)[2];
            return Extensions.GetFirstMondayFrom(termThreeEnd.AddDays(1));
        }

        // Right for most years, but a week early in one like 2030, when Term 3 ends on 27 September.
        return Extensions.GetFirstMondayFrom(new(year, September, 23));
    }

    static IEnumerable<(Date date, string name)> BuildWaHolidays(int year)
    {
        // From 2028 the Public and Bank Holidays Amendment Act 2026 s 5 moves Labour Day, the King's Birthday and Western
        // Australia Day, and adds Easter Saturday and Show Day. Until then Easter Saturday is not a public holiday: it is not in
        // the Second Schedule of the Public and Bank Holidays Act 1972.
        // Reference: https://www.legislation.wa.gov.au/legislation/prod/filestore.nsf/FileURL/mrdoc_49945.pdf/$FILE/Public%20and%20Bank%20Holidays%20Amendment%20Act%202026%20-%20%5B00-00-00%5D.pdf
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
            yield return (GetWaShowDay(year), "Show Day (Subject to proclamation)");
        }

        // Public and Bank Holidays Act 1972 Second Schedule: a weekend Christmas Day adds the following Monday. Boxing Day adds the
        // Monday after a Saturday, and the Tuesday after a Sunday or a Monday.
        // Reference: https://www.legislation.wa.gov.au/legislation/prod/filestore.nsf/FileURL/mrdoc_49950.pdf/$FILE/Public%20and%20Bank%20Holidays%20Act%201972%20-%20%5B02-h0-00%5D.pdf
        foreach (var date in ChristmasCalculator.Get(year, sundayChristmasAddsMonday: true))
        {
            yield return date;
        }
    }
}
