namespace AustralianHolidays;

public static partial class Holidays
{
    static ConcurrentDictionary<int, FrozenDictionary<Date, string>> tasCache;

    /// <param name="date">The date to check.</param>
    extension(Date date)
    {
        /// <summary>
        ///  Determines if the date is a public holiday in Tasmania.
        ///  Reference: https://worksafe.tas.gov.au/topics/laws-and-compliance/public-holidays
        /// </summary>
        public bool IsTasHoliday() =>
            ForTas(date.Year)
                .ContainsKey(date);

        /// <summary>
        ///  Determines if the date is a public holiday in Tasmania.
        ///  Reference: https://worksafe.tas.gov.au/topics/laws-and-compliance/public-holidays
        /// </summary>
        /// <param name="name">The name of the holiday.</param>
        public bool IsTasHoliday([NotNullWhen(true)] out string? name) =>
            ForTas(date.Year)
                .TryGetValue(date, out name);
    }

    /// <summary>
    ///  Gets all public holidays for Tasmania for the specified year.
    /// </summary>
    public static IReadOnlyDictionary<Date, string> ForTas(int year) =>
        tasCache.GetOrAdd(
            year,
            year =>
                BuildTasHolidays(year)
                    .ToHolidayDictionary());

    static IEnumerable<(Date date, string name)> BuildTasHolidays(int year)
    {
        // Statutory Holidays Act 2000 s 4(a): a weekend New Year's Day moves to the following Monday,
        // and the weekend day is not a public holiday.
        foreach (var holiday in NewYearsDayWithSubstituteMonday(year))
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

        yield return (Extensions.GetSecondMonday(March, year), "Eight Hours Day");

        var (easterFriday, _, easterSunday, easterMonday) = EasterCalculator.ForYear(year);
        yield return (easterFriday, "Good Friday");

        // Statutory Holidays Amendment Act 2026 inserted s 4(da) Easter Sunday, applied 9 October 2026, so the
        // first one is 28 March 2027
        if (year >= 2027)
        {
            yield return (easterSunday, "Easter Sunday");
        }

        yield return (easterMonday, "Easter Monday");

        yield return (easterMonday.AddDays(1), "Easter Tuesday (Government employees only)");

        yield return (AnzacDayCalculator.GetAnzacDay(year), "Anzac Day");

        yield return MonarchBirthdayCalculator.GetMonarchBirthday(year);

        foreach (var holiday in TasChristmasAndBoxingDay(year))
        {
            yield return holiday;
        }
    }

    // Statutory Holidays Act 2000 s 4(i)-(j). A weekend Christmas Day or Boxing Day carries to the following
    // Monday (from a Saturday) or Tuesday (from a Sunday), which is always 27 or 28 December.
    // Boxing Day is moved: the weekend day is not a public holiday.
    // Christmas Day was moved the same way until the Statutory Holidays Amendment Act 2010 (applied
    // 3 December 2010), which keeps 25 December and adds the Monday or Tuesday.
    static IEnumerable<(Date date, string name)> TasChristmasAndBoxingDay(int year)
    {
        var christmasDay = ChristmasCalculator.ChristmasDay(year);
        if (christmasDay.IsWeekday())
        {
            yield return (christmasDay, "Christmas Day");
        }
        else if (year >= 2010)
        {
            yield return (christmasDay, "Christmas Day");
            yield return (new(year, December, 27), "Christmas (additional)");
        }
        else
        {
            yield return (new(year, December, 27), "Christmas Day (observed)");
        }

        var boxingDay = ChristmasCalculator.BoxingDay(year);
        if (boxingDay.IsWeekday())
        {
            yield return (boxingDay, "Boxing Day");
        }
        else
        {
            yield return (new(year, December, 28), "Boxing Day (observed)");
        }
    }
}
