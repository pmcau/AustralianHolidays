namespace AustralianHolidays;

public static partial class SchoolHolidays
{
    /// <param name="date">The date to check.</param>
    extension(Date date)
    {
        /// <summary>
        ///  Determines whether the date is a government school holiday in Tasmania.
        ///  Reference: https://www.decyp.tas.gov.au/learning/term-dates/
        /// </summary>
        public bool IsTasSchoolHoliday() =>
            date.IsSchoolHoliday(TAS);

        /// <summary>
        ///  Determines whether the date is a government school holiday in Tasmania.
        ///  Reference: https://www.decyp.tas.gov.au/learning/term-dates/
        /// </summary>
        /// <param name="name">The name of the school holiday period.</param>
        public bool IsTasSchoolHoliday([NotNullWhen(true)] out string? name) =>
            date.IsSchoolHoliday(TAS, out name);
    }

    // Tasmanian government school term dates (student first/last days). A statewide K-10
    // professional learning day on a term boundary counts as holiday, as DECYP's own calendar
    // does (2027 Term 3 starts Tuesday 20 July; Monday 19 July is a K-10 professional learning day).
    // Coverage stops at 2028 because that is the furthest year DECYP has published (checked
    // December 2026). Its 2028 professional learning days are not published yet, so recheck the 2028
    // term boundaries once they are.
    // Source: https://www.decyp.tas.gov.au/learning/term-dates/
    static readonly IReadOnlyDictionary<int, (Date start, Date end)[]> tasTerms =
        new Dictionary<int, (Date start, Date end)[]>
        {
            [2025] = [(new(2025, 2, 6), new(2025, 4, 11)), (new(2025, 4, 28), new(2025, 7, 4)), (new(2025, 7, 21), new(2025, 9, 26)), (new(2025, 10, 13), new(2025, 12, 18))],
            [2026] = [(new(2026, 2, 5), new(2026, 4, 17)), (new(2026, 5, 4), new(2026, 7, 10)), (new(2026, 7, 27), new(2026, 10, 2)), (new(2026, 10, 19), new(2026, 12, 18))],
            [2027] = [(new(2027, 2, 4), new(2027, 4, 9)), (new(2027, 4, 26), new(2027, 7, 2)), (new(2027, 7, 20), new(2027, 9, 24)), (new(2027, 10, 11), new(2027, 12, 16))],
            [2028] = [(new(2028, 2, 10), new(2028, 4, 13)), (new(2028, 5, 3), new(2028, 7, 7)), (new(2028, 7, 24), new(2028, 9, 29)), (new(2028, 10, 16), new(2028, 12, 21))],
        };
}
