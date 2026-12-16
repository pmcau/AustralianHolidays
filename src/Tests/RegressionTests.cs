public class RegressionTests
{
    // In 2038 Easter Sunday falls on 25 April, which is also Anzac Day. Building the year used to
    // throw a duplicate-key ArgumentException; via the static cache pre-population (current year
    // ± range) that would have bricked the whole library once the clock reached 2028. The two
    // holidays must now be merged onto the single date instead.
    [Test]
    public async Task EasterSundayOnAnzacDayMergesInsteadOfThrowing()
    {
        var date = new Date(2038, 4, 25);
        foreach (var state in Enum.GetValues<State>())
        {
            await Assert.That(date.IsHoliday(state, out var name)).IsTrue();
            await Assert.That(name).Contains("Anzac Day");
            await Assert.That(name).Contains("Easter Sunday");
        }

        await Assert.That(Holidays.ForNational(2038).TryGetValue(date, out var national)).IsTrue();
        await Assert.That(national).Contains("Anzac Day");
        await Assert.That(national).Contains("Easter Sunday");
    }

    // The secondary collision the merge also resolves: Easter Monday (26 April 2038) lands on the
    // substitute day NSW grants because Anzac Day fell on a Sunday.
    [Test]
    public async Task EasterMondayOnAnzacSubstituteMerges()
    {
        await Assert.That(new Date(2038, 4, 26).IsNswHoliday(out var name)).IsTrue();
        await Assert.That(name).Contains("Easter Monday");
        await Assert.That(name).Contains("Anzac Day (additional)");
    }

    // Dates in the January tail of a shutdown used to return false because the period was anchored
    // on the date's own year instead of the previous December.
    [Test]
    public async Task IsFederalGovernmentShutdownCoversJanuary()
    {
        // 2025 -> 2026 shutdown: 25 Dec 2025 .. 1 Jan 2026 (New Year's Day, a Thursday).
        await Assert.That(new Date(2025, 12, 25).IsFederalGovernmentShutdown()).IsTrue();
        await Assert.That(new Date(2025, 12, 31).IsFederalGovernmentShutdown()).IsTrue();
        await Assert.That(new Date(2026, 1, 1).IsFederalGovernmentShutdown()).IsTrue();
        await Assert.That(new Date(2026, 1, 2).IsFederalGovernmentShutdown()).IsFalse();

        // 2027 -> 2028 shutdown: New Year's Day 2028 is a Saturday, so the holiday shifts to Mon 3 Jan.
        await Assert.That(new Date(2028, 1, 1).IsFederalGovernmentShutdown()).IsTrue();
        await Assert.That(new Date(2028, 1, 3).IsFederalGovernmentShutdown()).IsTrue();
        await Assert.That(new Date(2028, 1, 4).IsFederalGovernmentShutdown()).IsFalse();

        // Well clear of any shutdown.
        await Assert.That(new Date(2026, 6, 15).IsFederalGovernmentShutdown()).IsFalse();
    }

    // The Is* check must agree with the boundaries reported by GetFederalGovernmentShutdown.
    [Test]
    public async Task IsFederalGovernmentShutdownMatchesReportedRange()
    {
        var (start, end) = Holidays.GetFederalGovernmentShutdown(2025);
        await Assert.That(start.IsFederalGovernmentShutdown()).IsTrue();
        await Assert.That(end.IsFederalGovernmentShutdown()).IsTrue();
    }

    // Single-state ICS export used to emit identical UIDs for repeated same-name holidays. NSW 2021
    // has Christmas Day on a Saturday plus Boxing Day on a Sunday, producing two
    // "Christmas (additional)" entries whose UIDs must still be distinct.
    [Test]
    public async Task SingleStateIcsUidsAreUnique()
    {
        var ics = await Holidays.ExportToIcs(State.NSW, 2021, 1);
        var uids = ics.Split('\n')
            .Where(_ => _.StartsWith("UID:", StringComparison.Ordinal))
            .Select(_ => _.Trim())
            .ToList();

        var christmasAdditional = uids.Count(_ => _.Contains("Christmas (additional)", StringComparison.Ordinal));
        await Assert.That(christmasAdditional).IsEqualTo(2);
        await Assert.That(uids.Distinct().Count()).IsEqualTo(uids.Count);
    }

    // Excel exports used to stamp every zip entry with the current time, so two identical exports
    // either side of a 2 second boundary (the resolution of a zip timestamp) differed. Every entry
    // must instead carry the fixed timestamp it has in the template.
    [Test]
    public async Task ExcelEntriesKeepTemplateTimestamps()
    {
        await using var template = typeof(Holidays).Assembly.GetManifestResourceStream("AustralianHolidays.Resources.HolidayTemplate.xlsx")!;
        using var templateArchive = new ZipArchive(template);
        var expected = templateArchive.Entries.ToDictionary(_ => _.FullName, _ => _.LastWriteTime);

        State[] states = [State.NSW, State.VIC];
        byte[][] exports =
        [
            await Holidays.ExportToExcel(State.NSW, 2025),
            await Holidays.ExportToExcel(states, 2025),
            await SchoolHolidays.ExportToExcel(State.NSW, 2025),
            await SchoolHolidays.ExportToExcel(states, 2025)
        ];

        foreach (var export in exports)
        {
            using var archive = new ZipArchive(new MemoryStream(export));
            foreach (var entry in archive.Entries)
            {
                await Assert.That(entry.LastWriteTime).IsEqualTo(expected[entry.FullName]);
            }
        }
    }

    // Queensland's Holidays Act 1983 has added an extra public holiday since Christmas Day 2011 when
    // New Year's Day falls on a weekend (https://www.qld.gov.au/recreation/travel/holidays/public
    // lists "Saturday 1 January and Monday 3 January" for 2028). The library only did this for NSW.
    [Test]
    public async Task QldNewYearsDayOnWeekendAddsMonday()
    {
        // Saturday: 2022 and 2028 add Monday 3 January.
        await Assert.That(new Date(2022, 1, 3).IsQldHoliday(out var name2022)).IsTrue();
        await Assert.That(name2022).IsEqualTo("New Year's Day (additional)");
        await Assert.That(new Date(2028, 1, 3).IsQldHoliday(out var name2028)).IsTrue();
        await Assert.That(name2028).IsEqualTo("New Year's Day (additional)");

        // Sunday: 2023 adds Monday 2 January.
        await Assert.That(new Date(2023, 1, 2).IsQldHoliday(out var name2023)).IsTrue();
        await Assert.That(name2023).IsEqualTo("New Year's Day (additional)");

        // New Year's Day itself stays a holiday, and a weekday New Year adds nothing.
        await Assert.That(new Date(2028, 1, 1).IsQldHoliday()).IsTrue();
        await Assert.That(new Date(2027, 1, 4).IsQldHoliday()).IsFalse();
    }

    // Victoria has added a Monday public holiday since 2008 when New Year's Day falls on a Saturday or
    // Sunday (https://business.vic.gov.au/business-information/public-holidays/victorian-public-holidays-2028:
    // "As New Year's Day falls on a Saturday, the legislation provides for an additional public holiday
    // on the following Monday").
    [Test]
    public async Task VicNewYearsDayOnWeekendAddsMonday()
    {
        await Assert.That(new Date(2028, 1, 3).IsVicHoliday(out var name2028)).IsTrue();
        await Assert.That(name2028).IsEqualTo("New Year's Day (additional)");
        await Assert.That(new Date(2022, 1, 3).IsVicHoliday()).IsTrue();
        await Assert.That(new Date(2023, 1, 2).IsVicHoliday(out var name2023)).IsTrue();
        await Assert.That(name2023).IsEqualTo("New Year's Day (additional)");
        await Assert.That(new Date(2027, 1, 4).IsVicHoliday()).IsFalse();
    }
}
