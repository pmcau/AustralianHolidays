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
        // The Public and Bank Holidays Amendment Act 2026 (WA) s 5(4) makes it the second Monday in June, as in most states.
        // Reference: https://www.legislation.wa.gov.au/legislation/prod/filestore.nsf/FileURL/mrdoc_49945.pdf/$FILE/Public%20and%20Bank%20Holidays%20Amendment%20Act%202026%20-%20%5B00-00-00%5D.pdf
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