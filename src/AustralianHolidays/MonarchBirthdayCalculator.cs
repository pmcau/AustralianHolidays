static class MonarchBirthdayCalculator
{
    public static (Date, string) GetMonarchBirthday(int year)
    {
        var date = Extensions.GetSecondMonday(June, year);
        if (year <= 2022)
        {
            return (date, "Queen's Birthday");
        }

        return (date, "King's Birthday");
    }

    public static (Date, string) GetMonarchBirthdayQld(int year)
    {
        var date = Extensions.GetFirstMonday(October, year);
        if (year <= 2022)
        {
            return (date, "Queen's Birthday");
        }

        return (date, "King's Birthday");
    }

    public static (Date, string) GetMonarchBirthdayWa(int year)
    {
        // The Public and Bank Holiday Amendment Act 2026 (WA) moves it to the second Monday in June, as in most states.
        // Reference: https://www.wa.gov.au/government/announcements/changes-was-public-holidays-commence-2028
        if (year >= 2028)
        {
            return GetMonarchBirthday(year);
        }

        var birthday = Extensions.GetFirstMondayFrom(new(year, September, 23));
        if (year > 2022)
        {
            return (birthday, "King's Birthday");
        }

        return (birthday, "Queen's Birthday");
    }
}