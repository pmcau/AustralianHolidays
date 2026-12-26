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

    // Every state except Tasmania keeps a weekend New Year's Day and adds the following Monday. Each
    // official 2028 list shows "Saturday 1 January and Monday 3 January" (e.g. wa.gov.au, act.gov.au,
    // safework.sa.gov.au, qld.gov.au, business.vic.gov.au). The library used to do this for NSW only.
    [Test]
    [Arguments(State.ACT)]
    [Arguments(State.NSW)]
    [Arguments(State.NT)]
    [Arguments(State.QLD)]
    [Arguments(State.SA)]
    [Arguments(State.VIC)]
    [Arguments(State.WA)]
    public async Task NewYearsDayOnWeekendAddsMonday(State state)
    {
        // Saturday: 2028 keeps 1 January and adds Monday 3 January.
        await Assert.That(new Date(2028, 1, 1).IsHoliday(state, out var saturdayName)).IsTrue();
        await Assert.That(saturdayName).IsEqualTo("New Year's Day");
        await Assert.That(new Date(2028, 1, 3).IsHoliday(state, out var mondayName)).IsTrue();
        await Assert.That(mondayName).IsEqualTo("New Year's Day (additional)");

        // Sunday: 2023 keeps 1 January and adds Monday 2 January.
        await Assert.That(new Date(2023, 1, 1).IsHoliday(state)).IsTrue();
        await Assert.That(new Date(2023, 1, 2).IsHoliday(state, out var sundayName)).IsTrue();
        await Assert.That(sundayName).IsEqualTo("New Year's Day (additional)");

        // A weekday New Year's Day adds nothing.
        await Assert.That(new Date(2027, 1, 4).IsHoliday(state)).IsFalse();
    }

    // Statutory Holidays Act 2000 (Tas) s 4(a): New Year's Day is 1 January "unless that day falls on a
    // Saturday or Sunday, in which case the Monday following New Year's Day". The weekend day is not a holiday.
    [Test]
    public async Task TasNewYearsDayOnWeekendMovesToMonday()
    {
        await Assert.That(new Date(2028, 1, 1).IsTasHoliday()).IsFalse();
        await Assert.That(new Date(2028, 1, 3).IsTasHoliday(out var saturdayName)).IsTrue();
        await Assert.That(saturdayName).IsEqualTo("New Year's Day (observed)");

        await Assert.That(new Date(2023, 1, 1).IsTasHoliday()).IsFalse();
        await Assert.That(new Date(2023, 1, 2).IsTasHoliday(out var sundayName)).IsTrue();
        await Assert.That(sundayName).IsEqualTo("New Year's Day (observed)");

        await Assert.That(new Date(2027, 1, 1).IsTasHoliday()).IsTrue();
    }

    // Statutory Holidays Act 2000 (Tas) s 4(i)-(j): Christmas Day stays on 25 December and a weekend one adds the
    // following Monday or Tuesday. A weekend Boxing Day moves to the following Monday or Tuesday instead.
    [Test]
    public async Task TasWeekendBoxingDayMovesAndWeekendChristmasAddsDay()
    {
        // 2026: Christmas Friday, Boxing Day Saturday.
        await Assert.That(new Date(2026, 12, 25).IsTasHoliday()).IsTrue();
        await Assert.That(new Date(2026, 12, 26).IsTasHoliday()).IsFalse();
        await Assert.That(new Date(2026, 12, 28).IsTasHoliday(out var name2026)).IsTrue();
        await Assert.That(name2026).IsEqualTo("Boxing Day (observed)");

        // 2027: Christmas Saturday, Boxing Day Sunday.
        await Assert.That(new Date(2027, 12, 25).IsTasHoliday(out var christmas2027)).IsTrue();
        await Assert.That(christmas2027).IsEqualTo("Christmas Day");
        await Assert.That(new Date(2027, 12, 26).IsTasHoliday()).IsFalse();
        await Assert.That(new Date(2027, 12, 27).IsTasHoliday(out var additional2027)).IsTrue();
        await Assert.That(additional2027).IsEqualTo("Christmas (additional)");
        await Assert.That(new Date(2027, 12, 28).IsTasHoliday(out var boxing2027)).IsTrue();
        await Assert.That(boxing2027).IsEqualTo("Boxing Day (observed)");

        // 2022: Christmas Sunday, Boxing Day Monday.
        await Assert.That(new Date(2022, 12, 25).IsTasHoliday()).IsTrue();
        await Assert.That(new Date(2022, 12, 26).IsTasHoliday(out var boxing2022)).IsTrue();
        await Assert.That(boxing2022).IsEqualTo("Boxing Day");
        await Assert.That(new Date(2022, 12, 27).IsTasHoliday(out var additional2022)).IsTrue();
        await Assert.That(additional2022).IsEqualTo("Christmas (additional)");
    }

    // The Statutory Holidays Amendment Act 2026 (Tas) added Easter Sunday from 9 October 2026, after Easter 2026.
    [Test]
    public async Task TasEasterSundayFrom2027()
    {
        await Assert.That(new Date(2025, 4, 20).IsTasHoliday()).IsFalse();
        await Assert.That(new Date(2026, 4, 5).IsTasHoliday()).IsFalse();
        await Assert.That(new Date(2027, 3, 28).IsTasHoliday(out var name)).IsTrue();
        await Assert.That(name).IsEqualTo("Easter Sunday");
    }

    // Before the Statutory Holidays Amendment Act 2010 (applied 3 December 2010) a weekend Christmas Day moved to
    // the following Monday or Tuesday too.
    [Test]
    public async Task TasWeekendChristmasDayMovedBefore2010()
    {
        // 2004: Christmas Saturday, Boxing Day Sunday.
        await Assert.That(new Date(2004, 12, 25).IsTasHoliday()).IsFalse();
        await Assert.That(new Date(2004, 12, 26).IsTasHoliday()).IsFalse();
        await Assert.That(new Date(2004, 12, 27).IsTasHoliday(out var christmas2004)).IsTrue();
        await Assert.That(christmas2004).IsEqualTo("Christmas Day (observed)");
        await Assert.That(new Date(2004, 12, 28).IsTasHoliday(out var boxing2004)).IsTrue();
        await Assert.That(boxing2004).IsEqualTo("Boxing Day (observed)");

        // 2005: Christmas Sunday, Boxing Day Monday.
        await Assert.That(new Date(2005, 12, 25).IsTasHoliday()).IsFalse();
        await Assert.That(new Date(2005, 12, 26).IsTasHoliday()).IsTrue();
        await Assert.That(new Date(2005, 12, 27).IsTasHoliday(out var christmas2005)).IsTrue();
        await Assert.That(christmas2005).IsEqualTo("Christmas Day (observed)");

        // 2010 is under the amended Act: Saturday 25 December stays a holiday.
        await Assert.That(new Date(2010, 12, 25).IsTasHoliday()).IsTrue();
        await Assert.That(new Date(2010, 12, 27).IsTasHoliday()).IsTrue();
        await Assert.That(new Date(2010, 12, 28).IsTasHoliday()).IsTrue();
    }

    // Public Holidays Act 2023 (SA) s 3(2) and (3): a weekend Christmas Day adds the following Monday. 26 December adds the
    // Monday after a Saturday, and the Tuesday after a Sunday or a Monday. SafeWork SA lists both days for 2027:
    // https://www.safework.sa.gov.au/resources/public-holidays
    [Test]
    public async Task SaProclamationDayOnSundayOrMondayAddsTuesday()
    {
        // 2026: Christmas Friday, 26 December Saturday.
        await Assert.That(new Date(2026, 12, 28).IsSaHoliday(out var monday2026)).IsTrue();
        await Assert.That(monday2026).IsEqualTo("Proclamation Day (additional)");
        await Assert.That(new Date(2026, 12, 29).IsSaHoliday()).IsFalse();

        // 2027: Christmas Saturday, 26 December Sunday.
        await Assert.That(new Date(2027, 12, 27).IsSaHoliday(out var monday2027)).IsTrue();
        await Assert.That(monday2027).IsEqualTo("Christmas (additional)");
        await Assert.That(new Date(2027, 12, 28).IsSaHoliday(out var tuesday2027)).IsTrue();
        await Assert.That(tuesday2027).IsEqualTo("Proclamation Day (additional)");

        // 2033: Christmas Sunday, 26 December Monday.
        await Assert.That(new Date(2033, 12, 26).IsSaHoliday(out var monday2033)).IsTrue();
        await Assert.That(monday2033).IsEqualTo("Proclamation and Boxing Day");
        await Assert.That(new Date(2033, 12, 27).IsSaHoliday(out var tuesday2033)).IsTrue();
        await Assert.That(tuesday2033).IsEqualTo("Proclamation Day (additional)");

        // 2028: 26 December is a Tuesday, so nothing is added.
        await Assert.That(new Date(2028, 12, 27).IsSaHoliday()).IsFalse();
    }

    // The Public and Bank Holidays Amendment Act 2026 (WA) changes five holidays from 2028. Each list is the whole year
    // on https://www.wa.gov.au/service/employment/workplace-arrangements/public-holidays-western-australia
    [Test]
    public async Task WaHolidaysChangeIn2028()
    {
        await Assert.That(Dates(2027)).IsEqualTo("0101 0126 0301 0326 0328 0329 0425 0426 0607 0927 1225 1226 1227 1228");
        await Assert.That(Dates(2028)).IsEqualTo("0101 0103 0126 0313 0414 0415 0416 0417 0425 0612 0925 1113 1225 1226");
        // Polling on Saturday 10 March moves Labour Day from Monday 12 March to Monday 19 March 2029.
        await Assert.That(Dates(2029)).IsEqualTo("0101 0126 0319 0330 0331 0401 0402 0425 0611 0924 1112 1225 1226");

        await Assert.That(new Date(2028, 3, 13).IsWaHoliday(out var march)).IsTrue();
        await Assert.That(march).IsEqualTo("Labour Day");
        await Assert.That(new Date(2028, 6, 12).IsWaHoliday(out var june)).IsTrue();
        await Assert.That(june).IsEqualTo("King's Birthday");
        await Assert.That(new Date(2028, 9, 25).IsWaHoliday(out var september)).IsTrue();
        await Assert.That(september).IsEqualTo("Show Day (Subject to proclamation)");
        await Assert.That(new Date(2028, 11, 13).IsWaHoliday(out var november)).IsTrue();
        await Assert.That(november).IsEqualTo("Western Australia Day");

        static string Dates(int year) =>
            string.Join(' ', Holidays.ForWa(year).Keys.Order().Select(_ => _.ToString("MMdd", CultureInfo.InvariantCulture)));
    }

    // Public and Bank Holidays Amendment Act 2026 (WA) s 5(1): the third Monday in March only when the second comes straight
    // after polling day, the second Saturday in March of every fourth year.
    [Test]
    [Arguments(2030, 11)] // no election
    [Arguments(2033, 21)] // polling on the 12th, and the second Monday is the 14th
    [Arguments(2037, 9)] // the second Monday is before polling on the 14th
    [Arguments(2049, 8)] // the second Monday is before polling on the 13th
    public async Task WaLabourDayMovesOnlyWhenItFollowsPollingDay(int year, int day)
    {
        var labourDay = Holidays.ForWa(year).Single(_ => _.Value == "Labour Day").Key;
        await Assert.That(labourDay).IsEqualTo(new Date(year, 3, day));
    }

    // Show Day is the first Monday of the September/October school holidays. 23 September 2030 is a Monday, but Term 3 runs to
    // Friday 27 September: https://www.education.wa.edu.au/future-term-dates
    [Test]
    public async Task WaShowDayFollowsTermThree()
    {
        await Assert.That(new Date(2030, 9, 23).IsWaHoliday()).IsFalse();
        await Assert.That(new Date(2030, 9, 30).IsWaHoliday(out var name)).IsTrue();
        await Assert.That(name).IsEqualTo("Show Day (Subject to proclamation)");
    }

    // Queensland moved a weekend New Year's Day to the Monday until 2010. The Holidays Amendment Act 2010
    // made both 1 and 3 January 2011 holidays, and from Christmas 2011 the Holidays Act 1983 adds the Monday.
    [Test]
    public async Task QldNewYearsDayCutoverIn2011()
    {
        // 2005 (Saturday) and 2006 (Sunday): only the Monday.
        await Assert.That(new Date(2005, 1, 1).IsQldHoliday()).IsFalse();
        await Assert.That(new Date(2005, 1, 3).IsQldHoliday(out var name2005)).IsTrue();
        await Assert.That(name2005).IsEqualTo("New Year's Day (observed)");
        await Assert.That(new Date(2006, 1, 1).IsQldHoliday()).IsFalse();
        await Assert.That(new Date(2006, 1, 2).IsQldHoliday(out var name2006)).IsTrue();
        await Assert.That(name2006).IsEqualTo("New Year's Day (observed)");

        // 2011 (Saturday) and 2012 (Sunday): both days.
        await Assert.That(new Date(2011, 1, 1).IsQldHoliday()).IsTrue();
        await Assert.That(new Date(2011, 1, 3).IsQldHoliday(out var name2011)).IsTrue();
        await Assert.That(name2011).IsEqualTo("New Year's Day (additional)");
        await Assert.That(new Date(2012, 1, 1).IsQldHoliday()).IsTrue();
        await Assert.That(new Date(2012, 1, 2).IsQldHoliday(out var name2012)).IsTrue();
        await Assert.That(name2012).IsEqualTo("New Year's Day (additional)");
    }

    // Victoria had both days before the Public Holidays Act 1993 s 6(b) provision too: Victoria Government
    // Gazette S 233 (12 November 2004) appointed Monday 3 January 2005 and Sunday 1 January 2006, and the
    // Act already gave Monday 2 January 2006.
    [Test]
    public async Task VicNewYearsDayAddsMondayBefore2008()
    {
        await Assert.That(new Date(2005, 1, 1).IsVicHoliday()).IsTrue();
        await Assert.That(new Date(2005, 1, 3).IsVicHoliday()).IsTrue();
        await Assert.That(new Date(2006, 1, 1).IsVicHoliday()).IsTrue();
        await Assert.That(new Date(2006, 1, 2).IsVicHoliday()).IsTrue();
    }

    // A multi-state ICS event's UID used to include the states sharing that holiday, so when a state
    // started observing it (as QLD and VIC did for 3 January 2028) the UID changed and calendar apps
    // showed a second event. The UID now depends only on the states requested.
    [Test]
    public async Task MultiStateIcsUidDoesNotDependOnStatesSharingHoliday()
    {
        var ics = await Holidays.ExportToIcs([State.NSW, State.VIC], 2028, 1);

        // Bank Holiday is NSW only, Melbourne Cup Day is VIC only, and Christmas Day is both.
        await Assert.That(ics).Contains("UID:20280807_Bank Holiday_NSW, VIC@AustralianHolidays");
        await Assert.That(ics).Contains("UID:20281107_Melbourne Cup Day_NSW, VIC@AustralianHolidays");
        await Assert.That(ics).Contains("UID:20281225_Christmas Day_NSW, VIC@AustralianHolidays");

        var allStates = await Holidays.ExportToIcs([], 2028, 1);
        await Assert.That(allStates).Contains("UID:20280103_New Year's Day (additional)@AustralianHolidays");
        await Assert.That(allStates).Contains("SUMMARY:New Year's Day (additional) (ACT, NSW, NT, QLD, SA, VIC, WA)");
    }
}
