# <img src="/src/icon.png" height="30px"> AustralianHolidays

[![Build status](https://github.com/pmcau/AustralianHolidays/actions/workflows/build.yml/badge.svg)](https://github.com/pmcau/AustralianHolidays/actions/workflows/build.yml)
[![NuGet Status](https://img.shields.io/nuget/v/AustralianHolidays.svg?label=AustralianHolidays)](https://www.nuget.org/packages/AustralianHolidays/)

.net library retrieving public holiday dates in Australia.

**See [Milestones](../../milestones?state=closed) for release notes.**


## NuGet package

 * https://nuget.org/packages/AustralianHolidays/


## Website

 * https://pmcau.github.io/AustralianHolidays/


<!-- include: holiday-logic. path: /holiday-logic.include.md -->
## Disclaimer

**The holiday dates provided are based on best efforts to ensure accuracy. However, dates are not guaranteed to be correct or up-to-date. Consumers should verify the holiday dates with official sources before relying on them for any critical purposes. The authors and contributors of this project are not responsible for any inaccuracies or any consequences arising from the use of this information.**


## Official sources

 * [Australian Capital Territory](https://www.act.gov.au/living-in-the-act/public-holidays-school-terms-and-daylight-saving)
 * [New South Wales](https://www.nsw.gov.au/about-nsw/public-holidays)
 * [Northern Territory](https://nt.gov.au/nt-public-holidays)
 * [Queensland](https://www.qld.gov.au/recreation/travel/holidays/public)
 * [South Australia](https://www.safework.sa.gov.au/resources/public-holidays)
 * [Tasmania](https://worksafe.tas.gov.au/topics/laws-and-compliance/public-holidays)
 * [Victoria](https://business.vic.gov.au/business-information/public-holidays/victorian-public-holidays-2027)
 * [Western Australia](https://www.wa.gov.au/service/employment/workplace-arrangements/public-holidays-western-australia)


## Public Holiday Substitution Rules

When public holidays fall on weekends, Australian states and territories have different rules about whether a substitute weekday holiday is provided. This section documents these substitution rules for all major public holidays.


### New Year's Day (1st January)

**All States and Territories except Tasmania** (NSW, VIC, QLD, WA, SA, NT, ACT) - Additional day when on weekend

- When 1st January falls on a weekday → observed on 1st January
- When 1st January falls on Saturday → **Both** Saturday (1st January) **and** Monday (3rd January) are public holidays
- When 1st January falls on Sunday → **Both** Sunday (1st January) **and** Monday (2nd January) are public holidays
- The Monday is labeled "New Year's Day (additional)"
- **Important**: This is **additional**, not substitution - both the actual 1st January date AND the Monday are public holidays
- **Queensland**: before 2011 the Monday replaced the weekend day (as in Tasmania). The Holidays Amendment Act 2010 kept both 1st and 3rd January 2011, and the Holidays Act 1983 has added the Monday since Christmas Day 2011
- **Victoria**: Public Holidays Act 1993, s 6(b). Before that provision both days were appointed by gazette (1st and 3rd January 2005, 1st and 2nd January 2006)

**Tasmania** - Substitution (Monday replaces weekend day)

- When 1st January falls on a weekday → observed on 1st January
- When 1st January falls on Saturday → **Only** Monday (3rd January) is a public holiday, labeled "New Year's Day (observed)"
- When 1st January falls on Sunday → **Only** Monday (2nd January) is a public holiday, labeled "New Year's Day (observed)"
- **Established**: Statutory Holidays Act 2000, s 4(a)


### Australia Day (26th January)

**All States and Territories** - Substitution (Monday replaces weekend day)

- When 26th January falls on a weekday → observed on 26th January
- When 26th January falls on Saturday → **Only** Monday (28th January) is a public holiday, labeled "Australia Day (observed)"
- When 26th January falls on Sunday → **Only** Monday (27th January) is a public holiday, labeled "Australia Day (observed)"
- **Important**: This is **substitution**, not additional - the actual 26 January date is NOT a public holiday when it falls on a weekend, only the Monday substitute counts
- This is consistent across all Australian states and territories
- Before 2027 the Australian Capital Territory also lists the weekend day, labeled "Australia Day (not holiday)". The [Holidays Act 1958](https://www.legislation.act.gov.au/DownloadFile/a/1958-19/current/PDF/1958-19.PDF), s 3(1)(a)(ii), makes only the Monday a public holiday


### ANZAC Day (25th April)

ANZAC Day is observed on 25th April each year. When 25th April falls on a weekend (Saturday or Sunday), some Australian states and territories have a public holiday on the following Monday. In some it is **additional**, so both days are public holidays. In others it is a **substitution**, so only the Monday is.


#### States with Additional Day Off

**Western Australia** - Both Saturday and Sunday

- When ANZAC Day falls on Saturday (25th April) → Monday (27th April) is "Anzac Day (additional)"
- When ANZAC Day falls on Sunday (25th April) → Monday (26th April) is "Anzac Day (additional)"
- **Established**: 1972 via Public and Bank Holidays Act 1972


**New South Wales** - 2026 and 2027 only

- In 2026, Monday (27th April) is "Anzac Day (additional)"
- In 2027, Monday (26th April) is "Anzac Day (additional)"
- In every other year only 25th April is a public holiday, regardless of the day of the week
- **Established**: [Public Holidays Act 2010](https://legislation.nsw.gov.au/view/whole/html/inforce/current/act-2010-115), s 4(g), for 25th April. [Public Holidays Order 2011](https://legislation.nsw.gov.au/view/whole/html/inforce/current/sl-2011-0081), cl 6, for the two Mondays


**Australian Capital Territory** - Both Saturday and Sunday

- When ANZAC Day falls on Saturday (25th April) → Monday (27th April) is "Anzac Day (additional)"
- When ANZAC Day falls on Sunday (25th April) → Monday (26th April) is "Anzac Day (additional)"
- **Established**: declared for 2020, 2021, 2026 and [2027](https://www.legislation.act.gov.au/ni/2026-387/). On its own the [Holidays Act 1958](https://www.legislation.act.gov.au/DownloadFile/a/1958-19/current/PDF/1958-19.PDF), s 3(1)(a)(viii), gives only the Saturday, or only the Monday after a Sunday
- Years after 2027 assume that the [Holidays (Anzac Day) Amendment Bill 2026](https://www.legislation.act.gov.au/b/db_75174/), which makes both days permanent, becomes law


#### States with a Substitute Day

**Queensland and Northern Territory** - Sunday only

- When ANZAC Day falls on Sunday (25th April) → **Only** Monday (26th April) is a public holiday, labeled "Anzac Day (observed)"
- No substitute when ANZAC Day falls on Saturday
- Before 2027 the Sunday is listed as well, and the Monday is labeled "Anzac Day (additional)"
- **Established**: [Holidays Act 1983](https://www.legislation.qld.gov.au/view/pdf/inforce/current/act-1983-018), Schedule (Queensland). [Public Holidays Act 1981](https://legislation.nt.gov.au/en/Legislation/PUBLIC-HOLIDAYS-ACT-1981), Schedule 2 (Northern Territory)


#### States Without Additional Day

ANZAC Day is always observed on 25th April, regardless of the day of the week. No additional Monday holiday is provided when 25th April falls on a weekend.

 * Victoria
 * Tasmania
 * South Australia


### Christmas Day (25th December) and Boxing Day (26 December)

**Most States** (NSW, VIC, WA, ACT, QLD, NT)

- Christmas Day (25 December) and Boxing Day (26th December) are always observed on their actual dates
- When either or both fall on a weekend, additional weekday holidays are provided:
  - If Christmas Day falls on Saturday → Monday 27th December is "Christmas (additional)"
  - If Christmas Day falls on Sunday → Tuesday 27th December is "Christmas (additional)". In Western Australia and the Northern Territory it is "Boxing Day (additional)", because there Christmas Day adds the Monday, which is already Boxing Day
  - If Boxing Day falls on Saturday → Monday 28th December is "Boxing Day (additional)"
  - If Boxing Day falls on Sunday → Tuesday 28th December is "Boxing Day (additional)"
- Before 2027 all of these additional days are labeled "Christmas (additional)"
- Examples:
  - **2026**: Christmas Friday, Boxing Day Saturday → Monday 28th December is "Christmas (additional)"
  - **2027**: Christmas Saturday, Boxing Day Sunday → Monday 27th December is "Christmas (additional)" and Tuesday 28th December is "Boxing Day (additional)"
- **Established**:
  - NSW: [Public Holidays Act 2010](https://legislation.nsw.gov.au/view/whole/html/inforce/current/act-2010-115), s 4(j) and (k)
  - VIC: [Public Holidays Act 1993](https://content.legislation.vic.gov.au/sites/default/files/2020-04/93-119aa027%20authorised.pdf), s 6(k) to (m)
  - WA: [Public and Bank Holidays Act 1972](https://www.legislation.wa.gov.au/legislation/prod/filestore.nsf/FileURL/mrdoc_49950.pdf/$FILE/Public%20and%20Bank%20Holidays%20Act%201972%20-%20%5B02-h0-00%5D.pdf), Second Schedule
  - ACT: [Holidays Act 1958](https://www.legislation.act.gov.au/DownloadFile/a/1958-19/current/PDF/1958-19.PDF), s 3(1)(a)(xii) and (xiii)
  - QLD: [Holidays Act 1983](https://www.legislation.qld.gov.au/view/pdf/inforce/current/act-1983-018), Schedule
  - NT: [Public Holidays Act 1981](https://legislation.nt.gov.au/en/Legislation/PUBLIC-HOLIDAYS-ACT-1981), Schedule 2

**Tasmania** - Additional day for Christmas, substitution for Boxing Day

- 25th December is always "Christmas Day"
  - If it falls on Saturday → Monday 27th December is "Christmas (additional)"
  - If it falls on Sunday → Tuesday 27th December is "Christmas (additional)"
- 26th December is "Boxing Day" when it is a weekday
  - If it falls on Saturday → Monday 28th December is "Boxing Day (observed)" and the Saturday is not a holiday
  - If it falls on Sunday → Tuesday 28th December is "Boxing Day (observed)" and the Sunday is not a holiday
- Examples:
  - **2026**: Christmas Friday, Boxing Day Saturday → Friday 25th and Monday 28th December
  - **2027**: Christmas Saturday, Boxing Day Sunday → Saturday 25th, Monday 27th and Tuesday 28th December
- Before the Statutory Holidays Amendment Act 2010 a weekend Christmas Day also moved to the 27th, as "Christmas Day (observed)"

**South Australia** - Special "Proclamation Day" rules

- 25th December is always "Christmas Day"
- 26th December is called "Proclamation Day" (instead of Boxing Day)
- Additional days:
  - If 26th December is Tuesday to Friday → "Proclamation and Boxing Day" only
  - If 26th December is Monday → "Proclamation and Boxing Day" + Tuesday 27th December "Proclamation Day (additional)"
  - If 26th December is Saturday → "Proclamation Day" + Monday 28th December "Proclamation Day (additional)"
  - If 26th December is Sunday → "Proclamation Day" + Monday 27th December "Christmas (additional)" + Tuesday 28th December "Proclamation Day (additional)"
- **Established**: Public Holidays Act 2023, s 3(2) and (3). The Holidays Act 1910, which it replaced, gave the same weekdays


### Friday before the AFL Grand Final, Victoria

- [Public Holidays Act 1993](https://content.legislation.vic.gov.au/sites/default/files/2020-04/93-119aa027%20authorised.pdf), s 6(ia). The AFL sets the date of the match
- The 2027 match is on [Saturday 2nd October](https://www.afl.com.au/news/1636515/afl-2027-fixture-statement), so the holiday is Friday 1st October
- Years the AFL has not set use the last Friday in September, labeled "Friday before AFL Final (Subject to AFL schedule)"


### Bank Holiday, New South Wales

- Banks close on the first Monday in August, but it is ["not a declared public holiday"](https://www.nsw.gov.au/about-nsw/public-holidays). It is not listed from 2027
- Before 2027 it is listed as "Bank Holiday"


### National holidays

`ForNational` and `IsNationalHoliday` give the days that are a public holiday in every state and territory. From 2027 they are worked out from the states' own holidays:

- **Not included**: Easter Saturday, and New Year's Day or Boxing Day on a weekend. Tasmania's [Statutory Holidays Act 2000](https://www.legislation.tas.gov.au/view/pdf/inforce/current/act-2000-096), s 4, does not have the first, and moves the other two to a weekday
- **Not included**: ANZAC Day on a Sunday, which Queensland and the Northern Territory move to the Monday
- **Included**: the Monday after a weekend New Year's Day, such as 3rd January 2028
- When states name a day differently, it takes the commonest name
- Years before 2027 keep the list they had


### Western Australia, changes from 2028

The [Public and Bank Holidays Amendment Act 2026](https://www.legislation.wa.gov.au/legislation/prod/filestore.nsf/FileURL/mrdoc_49945.pdf/$FILE/Public%20and%20Bank%20Holidays%20Amendment%20Act%202026%20-%20%5B00-00-00%5D.pdf) changes these from 2028. The other holidays stay as they are.

- **Labour Day**: moves from the first Monday in March to the second. It is the third when the second comes straight after polling day in a State general election, as in 2029 and 2033
- **Easter Saturday**: becomes a public holiday. It is not one before 2028
- **King's Birthday**: moves from late September to the second Monday in June
- **Show Day**: a new holiday, for the first Monday of the September/October school holidays. It is proclaimed each year, so it is labeled "Show Day (Subject to proclamation)". Years without published term dates use the first Monday from 23 September
- **Western Australia Day**: moves from the first Monday in June to the second Monday in November<!-- endInclude -->


## Usage

The main entry point is `AustralianHolidays.Holidays`


### IsHoliday

Determines if a given date is a public holiday in a specified Australian state.

<!-- snippet: IsHoliday -->
<a id='snippet-IsHoliday'></a>
```cs
var date = new Date(2026, 12, 25);

await Assert.That(date.IsHoliday(State.NSW)).IsTrue();
```
<sup><a href='/src/Tests/Tests.cs#L335-L341' title='Snippet source file'>snippet source</a> | <a href='#snippet-IsHoliday' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


#### With name

Determines if a specific date is a recognized public holiday in a specified state and retrieving the name of the holiday if it is.

<!-- snippet: IsHolidayNamed -->
<a id='snippet-IsHolidayNamed'></a>
```cs
var date = new Date(2026, 12, 25);

await Assert.That(date.IsHoliday(State.NSW, out var name)).IsTrue();

await Assert.That(name).IsEqualTo("Christmas Day");
```
<sup><a href='/src/Tests/Tests.cs#L372-L380' title='Snippet source file'>snippet source</a> | <a href='#snippet-IsHolidayNamed' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### Is`state`holiday

The same as [IsHoliday](#isholiday) but a convenience wrapper named method is provided for each state.

<!-- snippet: IsHolidayForState -->
<a id='snippet-IsHolidayForState'></a>
```cs
var date = new Date(2026, 12, 25);

await Assert.That(date.IsNswHoliday()).IsTrue();
```
<sup><a href='/src/Tests/Tests.cs#L360-L366' title='Snippet source file'>snippet source</a> | <a href='#snippet-IsHolidayForState' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


#### With name

The same as [IsHoliday with name](#is-state-holiday) but a convenience wrapper named method is provided for each state.

<!-- snippet: IsHolidayForStateNamed -->
<a id='snippet-IsHolidayForStateNamed'></a>
```cs
var date = new Date(2026, 12, 25);

await Assert.That(date.IsNswHoliday(out var name)).IsTrue();
await Assert.That(name).IsEqualTo("Christmas Day");
```
<sup><a href='/src/Tests/Tests.cs#L347-L354' title='Snippet source file'>snippet source</a> | <a href='#snippet-IsHolidayForStateNamed' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### ForYears

Retrieves public holidays for all states over a specified range of years.

<!-- snippet: ForYears -->
<a id='snippet-ForYears'></a>
```cs
var holidays = Holidays.ForYears(startYear: 2026, yearCount: 2);
foreach (var (date, state, name) in holidays)
{
    Console.WriteLine($"date: {date}, state: {state}, name: {name}");
}
```
<sup><a href='/src/Tests/Tests.cs#L254-L262' title='Snippet source file'>snippet source</a> | <a href='#snippet-ForYears' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


#### For single state

Retrieves public holidays for a specified state over a given range of years.

<!-- snippet: ForYearsState -->
<a id='snippet-ForYearsState'></a>
```cs
var holidays = Holidays.ForYears(State.NSW, startYear: 2026, yearCount: 2);
foreach (var (date, name) in holidays)
{
    Console.WriteLine($"date: {date}, name: {name}");
}
```
<sup><a href='/src/Tests/Tests.cs#L268-L276' title='Snippet source file'>snippet source</a> | <a href='#snippet-ForYearsState' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### NationalForYears

Gets federal holidays that are common for all states.

<!-- snippet: ForNational -->
<a id='snippet-ForNational'></a>
```cs
var holidays = Holidays.ForNational(2026);
foreach (var (date, name) in holidays)
{
    Console.WriteLine($"date: {date}, name: {name}");
}
```
<sup><a href='/src/Tests/Tests.cs#L282-L290' title='Snippet source file'>snippet source</a> | <a href='#snippet-ForNational' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### Holidays For State

<!-- snippet: ForState -->
<a id='snippet-ForState'></a>
```cs
var holidays = Holidays.ForNsw(2026);
foreach (var (date, name) in holidays)
{
    Console.WriteLine($"date: {date}, name: {name}");
}
```
<sup><a href='/src/Tests/Tests.cs#L296-L304' title='Snippet source file'>snippet source</a> | <a href='#snippet-ForState' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### Federal government shutdown


#### IsFederalGovernmentShutdown

<!-- snippet: IsFederalGovernmentShutdown -->
<a id='snippet-IsFederalGovernmentShutdown'></a>
```cs
var date = new Date(2026, 12, 30);
var result = date.IsFederalGovernmentShutdown();

await Assert.That(result).IsTrue();
```
<sup><a href='/src/Tests/Tests.cs#L386-L393' title='Snippet source file'>snippet source</a> | <a href='#snippet-IsFederalGovernmentShutdown' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


#### GetFederalGovernmentShutdown

<!-- snippet: GetFederalGovernmentShutdown -->
<a id='snippet-GetFederalGovernmentShutdown'></a>
```cs
var (start, end) = Holidays.GetFederalGovernmentShutdown(startYear: 2024);

await Assert.That(start).IsEqualTo(new(2024, 12, 25));
await Assert.That(end).IsEqualTo(new(2025, 1, 1));
```
<sup><a href='/src/Tests/Tests.cs#L322-L329' title='Snippet source file'>snippet source</a> | <a href='#snippet-GetFederalGovernmentShutdown' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


## School Holidays

School term and holiday dates for Australian **government** schools.

Unlike public holidays, school term dates cannot be calculated. They are set administratively by each state and territory education department and published year by year, so they are stored as data sourced from official calendars and are only available for a bounded range of years (currently 2025 onwards, extending to 2027–2030 depending on the state).

Each year has four terms; the school holidays are the vacation periods between them (`Autumn`, `Winter`, `Spring`) plus the `Summer` break that spans the new year into Term 1.

**Notes:**

- Dates are for government (public) schools. Non-government (Catholic/independent) schools can differ.
- Term start is the first day students attend; preceding staff/curriculum/pupil-free days count as part of the break.
- New South Wales uses the Eastern Division calendar. Western Division "late-start" schools begin Term 1 about a week later.
- A `Date` inside a school term (including term-time weekends) is not a school holiday. Years outside the available data return `false` from `IsSchoolHoliday`, and throw from `GetTerms`/`GetHolidays`.


### IsSchoolHoliday

Determines if a date falls within a government school holiday period for a state.

<!-- snippet: IsSchoolHoliday -->
<a id='snippet-IsSchoolHoliday'></a>
```cs
var date = new Date(2026, 4, 10);

await Assert.That(date.IsSchoolHoliday(State.NSW)).IsTrue();
```
<sup><a href='/src/Tests/SchoolHolidaysTests.cs#L106-L112' title='Snippet source file'>snippet source</a> | <a href='#snippet-IsSchoolHoliday' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


#### With name

Also gets the name of the holiday period (`Summer`, `Autumn`, `Winter` or `Spring`).

<!-- snippet: IsSchoolHolidayNamed -->
<a id='snippet-IsSchoolHolidayNamed'></a>
```cs
var date = new Date(2026, 4, 10);

await Assert.That(date.IsSchoolHoliday(State.NSW, out var name)).IsTrue();

await Assert.That(name).IsEqualTo("Autumn");
```
<sup><a href='/src/Tests/SchoolHolidaysTests.cs#L118-L126' title='Snippet source file'>snippet source</a> | <a href='#snippet-IsSchoolHolidayNamed' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


#### For a state

A convenience wrapper named method is provided for each state.

<!-- snippet: IsSchoolHolidayForState -->
<a id='snippet-IsSchoolHolidayForState'></a>
```cs
var date = new Date(2026, 4, 10);

await Assert.That(date.IsNswSchoolHoliday()).IsTrue();
```
<sup><a href='/src/Tests/SchoolHolidaysTests.cs#L132-L138' title='Snippet source file'>snippet source</a> | <a href='#snippet-IsSchoolHolidayForState' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### GetTerms

Gets the four school terms (number, start and end) for a state and year.

<!-- snippet: GetSchoolTerms -->
<a id='snippet-GetSchoolTerms'></a>
```cs
var terms = SchoolHolidays.GetTerms(State.NSW, 2026);
foreach (var (number, start, end) in terms)
{
    Console.WriteLine($"Term {number}: {start} - {end}");
}
```
<sup><a href='/src/Tests/SchoolHolidaysTests.cs#L144-L152' title='Snippet source file'>snippet source</a> | <a href='#snippet-GetSchoolTerms' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### GetHolidays

Gets the school holiday (vacation) periods for a state and year.

<!-- snippet: GetSchoolHolidays -->
<a id='snippet-GetSchoolHolidays'></a>
```cs
var holidays = SchoolHolidays.GetHolidays(State.NSW, 2026);
foreach (var (start, end, name) in holidays)
{
    Console.WriteLine($"{name}: {start} - {end}");
}
```
<sup><a href='/src/Tests/SchoolHolidaysTests.cs#L160-L168' title='Snippet source file'>snippet source</a> | <a href='#snippet-GetSchoolHolidays' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### Export

School holidays can be exported to the same formats as public holidays: Markdown, CSV, JSON, XML, iCalendar (ICS), and Excel. Because school calendars are set per state, an export takes a single state or a set of states; passing no state exports all states combined. Each period is exported as a date range (start and end) named for its season. The requested year range is clamped to the years for which data is available, so a range that extends past the available data returns only the covered years rather than throwing.

Export the New South Wales school holidays to an iCalendar (`.ics`) file, where each break is a multi-day event that can be subscribed to:

<!-- snippet: SchoolExportToIcs -->
<a id='snippet-SchoolExportToIcs'></a>
```cs
var ics = await SchoolHolidays.ExportToIcs(State.NSW, startYear: 2025);
```
<sup><a href='/src/Tests/SchoolHolidaysExportTests.cs#L48-L52' title='Snippet source file'>snippet source</a> | <a href='#snippet-SchoolExportToIcs' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Export to CSV:

<!-- snippet: SchoolExportToCsv -->
<a id='snippet-SchoolExportToCsv'></a>
```cs
var csv = await SchoolHolidays.ExportToCsv(State.NSW, startYear: 2025);
```
<sup><a href='/src/Tests/SchoolHolidaysExportTests.cs#L74-L78' title='Snippet source file'>snippet source</a> | <a href='#snippet-SchoolExportToCsv' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Export to a Markdown table (a row per season, a column per year):

<!-- snippet: SchoolExportToMarkdown -->
<a id='snippet-SchoolExportToMarkdown'></a>
```cs
var markdown = await SchoolHolidays.ExportToMarkdown(State.NSW, startYear: 2025);
```
<sup><a href='/src/Tests/SchoolHolidaysExportTests.cs#L12-L16' title='Snippet source file'>snippet source</a> | <a href='#snippet-SchoolExportToMarkdown' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### School term official sources

 * [Australian Capital Territory](https://www.act.gov.au/living-in-the-act/public-holidays-school-terms-and-daylight-saving)
 * [New South Wales](https://education.nsw.gov.au/schooling/calendars)
 * [Northern Territory](https://nt.gov.au/learning/primary-and-secondary-students/school-term-dates-in-nt)
 * [Queensland](https://education.qld.gov.au/about-us/calendar/future-dates)
 * [South Australia](https://www.education.sa.gov.au/students/term-dates-south-australian-state-schools)
 * [Tasmania](https://www.decyp.tas.gov.au/learning/term-dates/)
 * [Victoria](https://www.vic.gov.au/school-term-dates-and-holidays-victoria)
 * [Western Australia](https://www.education.wa.edu.au/future-term-dates)


## Parliamentary Sittings

Sitting days for the federal Parliament of Australia, for the `House` of Representatives and the `Senate`.

Like school terms, sitting dates cannot be calculated. They are agreed to by each House and published a year at a time by the Department of the Prime Minister and Cabinet, so they are stored as data and are only available for a bounded range of years (currently 2026).

Each year is divided into the `Autumn`, `Winter` and `Spring` sitting blocks. Within a block, sittings run in short bursts of consecutive weekdays (typically Monday to Thursday). Sittings that happen outside the published calendar are named `Recall`; 19 to 20 January 2026 is one, when Parliament was recalled after the December 2025 Bondi attack.

**Notes:**

- The published calendar is indicative. Extra sittings can be added (see `Recall` above), scheduled ones cancelled, and the whole calendar is displaced when Parliament is dissolved for an election.
- The two chambers do not always sit together. In 2026 the House sits alone during the three Senate estimates rounds, and the Senate sits alone from 16 to 19 November.
- Senate estimates are committee hearings rather than sittings, so `IsSenateSittingDay` returns `false` during an estimates round. Use `IsSenateEstimatesDay` to detect one.
- Years outside the available data return `false` from `IsSittingDay`, and throw from `GetSittingPeriods`/`GetSittingDays`/`GetSenateEstimates`.


### IsSittingDay

Determines if a date is a sitting day for a chamber.

<!-- snippet: IsSittingDay -->
<a id='snippet-IsSittingDay'></a>
```cs
var date = new Date(2026, 3, 2);

await Assert.That(date.IsSittingDay(Chamber.House)).IsTrue();
```
<sup><a href='/src/Tests/ParliamentTests.cs#L119-L125' title='Snippet source file'>snippet source</a> | <a href='#snippet-IsSittingDay' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


#### With name

Also gets the name of the sitting block (`Autumn`, `Winter` or `Spring`).

<!-- snippet: IsSittingDayNamed -->
<a id='snippet-IsSittingDayNamed'></a>
```cs
var date = new Date(2026, 3, 2);

await Assert.That(date.IsSittingDay(Chamber.House, out var name)).IsTrue();

await Assert.That(name).IsEqualTo("Autumn");
```
<sup><a href='/src/Tests/ParliamentTests.cs#L131-L139' title='Snippet source file'>snippet source</a> | <a href='#snippet-IsSittingDayNamed' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


#### For a chamber

A convenience wrapper named method is provided for each chamber.

<!-- snippet: IsChamberSittingDay -->
<a id='snippet-IsChamberSittingDay'></a>
```cs
var date = new Date(2026, 3, 2);

await Assert.That(date.IsHouseSittingDay()).IsTrue();
await Assert.That(date.IsSenateSittingDay()).IsTrue();
```
<sup><a href='/src/Tests/ParliamentTests.cs#L145-L152' title='Snippet source file'>snippet source</a> | <a href='#snippet-IsChamberSittingDay' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


#### Both chambers

Determines if both chambers sit on a date. These are the dates marked with an asterisk on the published calendar. This is not a joint sitting in the sense of section 57 of the Constitution; it only means both chambers are scheduled to sit that day.

<!-- snippet: IsBothChambersSittingDay -->
<a id='snippet-IsBothChambersSittingDay'></a>
```cs
// 9 to 12 February 2026 is a House sitting week, but the Senate is in estimates.
await Assert.That(new Date(2026, 2, 9).IsBothChambersSittingDay()).IsFalse();

await Assert.That(new Date(2026, 3, 2).IsBothChambersSittingDay()).IsTrue();
```
<sup><a href='/src/Tests/ParliamentTests.cs#L158-L165' title='Snippet source file'>snippet source</a> | <a href='#snippet-IsBothChambersSittingDay' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### IsSenateEstimatesDay

Determines if a date falls within a Senate estimates hearing round, and gets the name of that round (`Additional`, `Budget` or `Supplementary Budget`).

<!-- snippet: IsSenateEstimatesDay -->
<a id='snippet-IsSenateEstimatesDay'></a>
```cs
var date = new Date(2026, 2, 9);

await Assert.That(date.IsSenateEstimatesDay(out var name)).IsTrue();

await Assert.That(name).IsEqualTo("Additional");
```
<sup><a href='/src/Tests/ParliamentTests.cs#L171-L179' title='Snippet source file'>snippet source</a> | <a href='#snippet-IsSenateEstimatesDay' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### GetSittingPeriods

Gets the sitting periods for a chamber and year. Each period is one run of consecutive sitting days.

<!-- snippet: GetSittingPeriods -->
<a id='snippet-GetSittingPeriods'></a>
```cs
var periods = Parliament.GetSittingPeriods(Chamber.House, 2026);
foreach (var (start, end, name) in periods)
{
    Console.WriteLine($"{name}: {start} - {end}");
}
```
<sup><a href='/src/Tests/ParliamentTests.cs#L185-L193' title='Snippet source file'>snippet source</a> | <a href='#snippet-GetSittingPeriods' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### GetSittingDays

Gets every individual sitting day for a chamber and year.

<!-- snippet: GetSittingDays -->
<a id='snippet-GetSittingDays'></a>
```cs
var days = Parliament.GetSittingDays(Chamber.Senate, 2026);
foreach (var day in days)
{
    Console.WriteLine(day);
}
```
<sup><a href='/src/Tests/ParliamentTests.cs#L201-L209' title='Snippet source file'>snippet source</a> | <a href='#snippet-GetSittingDays' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### Parliamentary sitting official sources

 * [Parliamentary sittings](https://www.pmc.gov.au/resources/parliamentary-sittings) (Department of the Prime Minister and Cabinet) — the calendar for the year ahead, published around November for the following year.
 * [Sitting calendars](https://handbook.aph.gov.au/resources/sitting-calendars) (Parliamentary Handbook) — the record of days Parliament actually sat, filled in as the year goes.

`ParliamentSourceTests` checks the stored dates against the Parliamentary Handbook record and fails listing any date that disagrees. It hits the network, so it is excluded from the default test run and has to be asked for:

```
dotnet test src/Tests --filter "FullyQualifiedName~ParliamentSourceTests"
```

It can only confirm dates that have already happened, because the Handbook records sittings rather than publishing them ahead of time. Adding a new year still means transcribing the PM&C calendar by hand: pmc.gov.au sits behind a bot check that returns a stub to any plain HTTP client, so it has to be read in a browser.


## ExportToMarkdown


### Federal

<!-- snippet: ExportToMarkdown -->
<a id='snippet-ExportToMarkdown'></a>
```cs
var md = await Holidays.ExportToMarkdown();
```
<sup><a href='/src/Tests/Tests.cs#L24-L28' title='Snippet source file'>snippet source</a> | <a href='#snippet-ExportToMarkdown' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->

Common holidays for all states

<!-- include: Tests.ExportToMarkdown.verified.md -->
|                                   | 2026         | 2027         | 2028         | 2029         | 2030         |
|-----------------------------------|--------------|--------------|--------------|--------------|--------------|
| New Year's Day                    | `Thu 01 Jan` | `Fri 01 Jan` |              | `Mon 01 Jan` | `Tue 01 Jan` | 
| New Year's Day<br>(additional)    |              |              | `Mon 03 Jan` |              |              | 
| Australia Day                     | `Mon 26 Jan` | `Tue 26 Jan` | `Wed 26 Jan` | `Fri 26 Jan` |              | 
| Australia Day<br>(observed)       |              |              |              |              | `Mon 28 Jan` | 
| Good Friday                       | `Fri 03 Apr` | `Fri 26 Mar` | `Fri 14 Apr` | `Fri 30 Mar` | `Fri 19 Apr` | 
| Easter Saturday                   | `Sat 04 Apr` |              |              |              |              | 
| Easter Sunday                     | `Sun 05 Apr` | `Sun 28 Mar` | `Sun 16 Apr` | `Sun 01 Apr` | `Sun 21 Apr` | 
| Easter Monday                     | `Mon 06 Apr` | `Mon 29 Mar` | `Mon 17 Apr` | `Mon 02 Apr` | `Mon 22 Apr` | 
| Anzac Day                         | `Sat 25 Apr` |              | `Tue 25 Apr` | `Wed 25 Apr` | `Thu 25 Apr` | 
| Anzac Day<br>(additional)         | `Mon 27 Apr` |              |              |              |              | 
| Christmas Day                     | `Fri 25 Dec` | `Sat 25 Dec` | `Mon 25 Dec` | `Tue 25 Dec` | `Wed 25 Dec` | 
| Boxing Day                        | `Sat 26 Dec` |              | `Tue 26 Dec` | `Wed 26 Dec` | `Thu 26 Dec` | 
| Christmas<br>(additional)         | `Mon 28 Dec` | `Mon 27 Dec` |              |              |              | 
| Boxing Day<br>(additional)        |              | `Tue 28 Dec` |              |              |              | 
<!-- endInclude -->


### State

<!-- snippet: ExportToMarkdownState -->
<a id='snippet-ExportToMarkdownState'></a>
```cs
var md = await Holidays.ExportToMarkdown(state);
```
<sup><a href='/src/Tests/Tests.cs#L37-L41' title='Snippet source file'>snippet source</a> | <a href='#snippet-ExportToMarkdownState' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


#### Australian Capital Territory ([Reference](https://www.act.gov.au/living-in-the-act/public-holidays-school-terms-and-daylight-saving))

<!-- include: Tests.ExportToMarkdown_state=ACT.verified.md -->
|                                   | 2026         | 2027         | 2028         | 2029         | 2030         |
|-----------------------------------|--------------|--------------|--------------|--------------|--------------|
| New Year's Day                    | `Thu 01 Jan` | `Fri 01 Jan` | `Sat 01 Jan` | `Mon 01 Jan` | `Tue 01 Jan` | 
| New Year's Day<br>(additional)    |              |              | `Mon 03 Jan` |              |              | 
| Australia Day                     | `Mon 26 Jan` | `Tue 26 Jan` | `Wed 26 Jan` | `Fri 26 Jan` |              | 
| Australia Day<br>(observed)       |              |              |              |              | `Mon 28 Jan` | 
| Canberra Day                      | `Mon 09 Mar` | `Mon 08 Mar` | `Mon 13 Mar` | `Mon 12 Mar` | `Mon 11 Mar` | 
| Good Friday                       | `Fri 03 Apr` | `Fri 26 Mar` | `Fri 14 Apr` | `Fri 30 Mar` | `Fri 19 Apr` | 
| Easter Saturday                   | `Sat 04 Apr` | `Sat 27 Mar` | `Sat 15 Apr` | `Sat 31 Mar` | `Sat 20 Apr` | 
| Easter Sunday                     | `Sun 05 Apr` | `Sun 28 Mar` | `Sun 16 Apr` | `Sun 01 Apr` | `Sun 21 Apr` | 
| Easter Monday                     | `Mon 06 Apr` | `Mon 29 Mar` | `Mon 17 Apr` | `Mon 02 Apr` | `Mon 22 Apr` | 
| Anzac Day                         | `Sat 25 Apr` | `Sun 25 Apr` | `Tue 25 Apr` | `Wed 25 Apr` | `Thu 25 Apr` | 
| Anzac Day<br>(additional)         | `Mon 27 Apr` | `Mon 26 Apr` |              |              |              | 
| Reconciliation Day                | `Mon 01 Jun` | `Mon 31 May` | `Mon 29 May` | `Mon 28 May` | `Mon 27 May` | 
| King's Birthday                   | `Mon 08 Jun` | `Mon 14 Jun` | `Mon 12 Jun` | `Mon 11 Jun` | `Mon 10 Jun` | 
| Labour Day                        | `Mon 05 Oct` | `Mon 04 Oct` | `Mon 02 Oct` | `Mon 01 Oct` | `Mon 07 Oct` | 
| Christmas Day                     | `Fri 25 Dec` | `Sat 25 Dec` | `Mon 25 Dec` | `Tue 25 Dec` | `Wed 25 Dec` | 
| Boxing Day                        | `Sat 26 Dec` | `Sun 26 Dec` | `Tue 26 Dec` | `Wed 26 Dec` | `Thu 26 Dec` | 
| Christmas<br>(additional)         | `Mon 28 Dec` | `Mon 27 Dec` |              |              |              | 
| Boxing Day<br>(additional)        |              | `Tue 28 Dec` |              |              |              | 
<!-- endInclude -->


#### New South Wales ([Reference](https://www.nsw.gov.au/about-nsw/public-holidays))

<!-- include: Tests.ExportToMarkdown_state=NSW.verified.md -->
|                                   | 2026         | 2027         | 2028         | 2029         | 2030         |
|-----------------------------------|--------------|--------------|--------------|--------------|--------------|
| New Year's Day                    | `Thu 01 Jan` | `Fri 01 Jan` | `Sat 01 Jan` | `Mon 01 Jan` | `Tue 01 Jan` | 
| New Year's Day<br>(additional)    |              |              | `Mon 03 Jan` |              |              | 
| Australia Day                     | `Mon 26 Jan` | `Tue 26 Jan` | `Wed 26 Jan` | `Fri 26 Jan` |              | 
| Australia Day<br>(observed)       |              |              |              |              | `Mon 28 Jan` | 
| Good Friday                       | `Fri 03 Apr` | `Fri 26 Mar` | `Fri 14 Apr` | `Fri 30 Mar` | `Fri 19 Apr` | 
| Easter Saturday                   | `Sat 04 Apr` | `Sat 27 Mar` | `Sat 15 Apr` | `Sat 31 Mar` | `Sat 20 Apr` | 
| Easter Sunday                     | `Sun 05 Apr` | `Sun 28 Mar` | `Sun 16 Apr` | `Sun 01 Apr` | `Sun 21 Apr` | 
| Easter Monday                     | `Mon 06 Apr` | `Mon 29 Mar` | `Mon 17 Apr` | `Mon 02 Apr` | `Mon 22 Apr` | 
| Anzac Day                         | `Sat 25 Apr` | `Sun 25 Apr` | `Tue 25 Apr` | `Wed 25 Apr` | `Thu 25 Apr` | 
| Anzac Day<br>(additional)         | `Mon 27 Apr` | `Mon 26 Apr` |              |              |              | 
| King's Birthday                   | `Mon 08 Jun` | `Mon 14 Jun` | `Mon 12 Jun` | `Mon 11 Jun` | `Mon 10 Jun` | 
| Bank Holiday                      | `Mon 03 Aug` |              |              |              |              | 
| Labour Day                        | `Mon 05 Oct` | `Mon 04 Oct` | `Mon 02 Oct` | `Mon 01 Oct` | `Mon 07 Oct` | 
| Christmas Day                     | `Fri 25 Dec` | `Sat 25 Dec` | `Mon 25 Dec` | `Tue 25 Dec` | `Wed 25 Dec` | 
| Boxing Day                        | `Sat 26 Dec` | `Sun 26 Dec` | `Tue 26 Dec` | `Wed 26 Dec` | `Thu 26 Dec` | 
| Christmas<br>(additional)         | `Mon 28 Dec` | `Mon 27 Dec` |              |              |              | 
| Boxing Day<br>(additional)        |              | `Tue 28 Dec` |              |              |              | 
<!-- endInclude -->


#### Northern Territory ([Reference](https://nt.gov.au/nt-public-holidays))

<!-- include: Tests.ExportToMarkdown_state=NT.verified.md -->
|                                   | 2026         | 2027         | 2028         | 2029         | 2030         |
|-----------------------------------|--------------|--------------|--------------|--------------|--------------|
| New Year's Day                    | `Thu 01 Jan` | `Fri 01 Jan` | `Sat 01 Jan` | `Mon 01 Jan` | `Tue 01 Jan` | 
| New Year's Day<br>(additional)    |              |              | `Mon 03 Jan` |              |              | 
| Australia Day                     | `Mon 26 Jan` | `Tue 26 Jan` | `Wed 26 Jan` | `Fri 26 Jan` |              | 
| Australia Day<br>(observed)       |              |              |              |              | `Mon 28 Jan` | 
| Good Friday                       | `Fri 03 Apr` | `Fri 26 Mar` | `Fri 14 Apr` | `Fri 30 Mar` | `Fri 19 Apr` | 
| Easter Saturday                   | `Sat 04 Apr` | `Sat 27 Mar` | `Sat 15 Apr` | `Sat 31 Mar` | `Sat 20 Apr` | 
| Easter Sunday                     | `Sun 05 Apr` | `Sun 28 Mar` | `Sun 16 Apr` | `Sun 01 Apr` | `Sun 21 Apr` | 
| Easter Monday                     | `Mon 06 Apr` | `Mon 29 Mar` | `Mon 17 Apr` | `Mon 02 Apr` | `Mon 22 Apr` | 
| Anzac Day                         | `Sat 25 Apr` |              | `Tue 25 Apr` | `Wed 25 Apr` | `Thu 25 Apr` | 
| Anzac Day<br>(observed)           |              | `Mon 26 Apr` |              |              |              | 
| May Day                           | `Mon 04 May` | `Mon 03 May` | `Mon 01 May` | `Mon 07 May` | `Mon 06 May` | 
| King's Birthday                   | `Mon 08 Jun` | `Mon 14 Jun` | `Mon 12 Jun` | `Mon 11 Jun` | `Mon 10 Jun` | 
| Picnic Day                        | `Mon 03 Aug` | `Mon 02 Aug` | `Mon 07 Aug` | `Mon 06 Aug` | `Mon 05 Aug` | 
| Christmas Eve<br>(partial day)    | `Thu 24 Dec` | `Fri 24 Dec` | `Sun 24 Dec` | `Mon 24 Dec` | `Tue 24 Dec` | 
| Christmas Day                     | `Fri 25 Dec` | `Sat 25 Dec` | `Mon 25 Dec` | `Tue 25 Dec` | `Wed 25 Dec` | 
| Boxing Day                        | `Sat 26 Dec` | `Sun 26 Dec` | `Tue 26 Dec` | `Wed 26 Dec` | `Thu 26 Dec` | 
| Christmas<br>(additional)         | `Mon 28 Dec` | `Mon 27 Dec` |              |              |              | 
| Boxing Day<br>(additional)        |              | `Tue 28 Dec` |              |              |              | 
| New Year's Eve<br>(partial day)   | `Thu 31 Dec` | `Fri 31 Dec` | `Sun 31 Dec` | `Mon 31 Dec` | `Tue 31 Dec` | 
<!-- endInclude -->


#### Queensland ([Reference](https://www.qld.gov.au/recreation/travel/holidays/public))

<!-- include: Tests.ExportToMarkdown_state=QLD.verified.md -->
|                                   | 2026         | 2027         | 2028         | 2029         | 2030         |
|-----------------------------------|--------------|--------------|--------------|--------------|--------------|
| New Year's Day                    | `Thu 01 Jan` | `Fri 01 Jan` | `Sat 01 Jan` | `Mon 01 Jan` | `Tue 01 Jan` | 
| New Year's Day<br>(additional)    |              |              | `Mon 03 Jan` |              |              | 
| Australia Day                     | `Mon 26 Jan` | `Tue 26 Jan` | `Wed 26 Jan` | `Fri 26 Jan` |              | 
| Australia Day<br>(observed)       |              |              |              |              | `Mon 28 Jan` | 
| Good Friday                       | `Fri 03 Apr` | `Fri 26 Mar` | `Fri 14 Apr` | `Fri 30 Mar` | `Fri 19 Apr` | 
| Easter Saturday                   | `Sat 04 Apr` | `Sat 27 Mar` | `Sat 15 Apr` | `Sat 31 Mar` | `Sat 20 Apr` | 
| Easter Sunday                     | `Sun 05 Apr` | `Sun 28 Mar` | `Sun 16 Apr` | `Sun 01 Apr` | `Sun 21 Apr` | 
| Easter Monday                     | `Mon 06 Apr` | `Mon 29 Mar` | `Mon 17 Apr` | `Mon 02 Apr` | `Mon 22 Apr` | 
| Anzac Day                         | `Sat 25 Apr` |              | `Tue 25 Apr` | `Wed 25 Apr` | `Thu 25 Apr` | 
| Anzac Day<br>(observed)           |              | `Mon 26 Apr` |              |              |              | 
| Labour Day                        | `Mon 04 May` | `Mon 03 May` | `Mon 01 May` | `Mon 07 May` | `Mon 06 May` | 
| King's Birthday                   | `Mon 05 Oct` | `Mon 04 Oct` | `Mon 02 Oct` | `Mon 01 Oct` | `Mon 07 Oct` | 
| Christmas Eve<br>(partial day)    | `Thu 24 Dec` | `Fri 24 Dec` | `Sun 24 Dec` | `Mon 24 Dec` | `Tue 24 Dec` | 
| Christmas Day                     | `Fri 25 Dec` | `Sat 25 Dec` | `Mon 25 Dec` | `Tue 25 Dec` | `Wed 25 Dec` | 
| Boxing Day                        | `Sat 26 Dec` | `Sun 26 Dec` | `Tue 26 Dec` | `Wed 26 Dec` | `Thu 26 Dec` | 
| Christmas<br>(additional)         | `Mon 28 Dec` | `Mon 27 Dec` |              |              |              | 
| Boxing Day<br>(additional)        |              | `Tue 28 Dec` |              |              |              | 
<!-- endInclude -->


#### South Australia ([Reference](https://www.safework.sa.gov.au/resources/public-holidays))

<!-- include: Tests.ExportToMarkdown_state=SA.verified.md -->
|                                   | 2026         | 2027         | 2028         | 2029         | 2030         |
|-----------------------------------|--------------|--------------|--------------|--------------|--------------|
| New Year's Day                    | `Thu 01 Jan` | `Fri 01 Jan` | `Sat 01 Jan` | `Mon 01 Jan` | `Tue 01 Jan` | 
| New Year's Day<br>(additional)    |              |              | `Mon 03 Jan` |              |              | 
| Australia Day                     | `Mon 26 Jan` | `Tue 26 Jan` | `Wed 26 Jan` | `Fri 26 Jan` |              | 
| Australia Day<br>(observed)       |              |              |              |              | `Mon 28 Jan` | 
| Adelaide Cup Day                  | `Mon 09 Mar` | `Mon 08 Mar` | `Mon 13 Mar` | `Mon 12 Mar` | `Mon 11 Mar` | 
| Good Friday                       | `Fri 03 Apr` | `Fri 26 Mar` | `Fri 14 Apr` | `Fri 30 Mar` | `Fri 19 Apr` | 
| Easter Saturday                   | `Sat 04 Apr` | `Sat 27 Mar` | `Sat 15 Apr` | `Sat 31 Mar` | `Sat 20 Apr` | 
| Easter Sunday                     | `Sun 05 Apr` | `Sun 28 Mar` | `Sun 16 Apr` | `Sun 01 Apr` | `Sun 21 Apr` | 
| Easter Monday                     | `Mon 06 Apr` | `Mon 29 Mar` | `Mon 17 Apr` | `Mon 02 Apr` | `Mon 22 Apr` | 
| Anzac Day                         | `Sat 25 Apr` | `Sun 25 Apr` | `Tue 25 Apr` | `Wed 25 Apr` | `Thu 25 Apr` | 
| King's Birthday                   | `Mon 08 Jun` | `Mon 14 Jun` | `Mon 12 Jun` | `Mon 11 Jun` | `Mon 10 Jun` | 
| Labour Day                        | `Mon 05 Oct` | `Mon 04 Oct` | `Mon 02 Oct` | `Mon 01 Oct` | `Mon 07 Oct` | 
| Christmas Eve<br>(partial day)    | `Thu 24 Dec` | `Fri 24 Dec` | `Sun 24 Dec` | `Mon 24 Dec` | `Tue 24 Dec` | 
| Christmas Day                     | `Fri 25 Dec` | `Sat 25 Dec` | `Mon 25 Dec` | `Tue 25 Dec` | `Wed 25 Dec` | 
| Proclamation Day                  | `Sat 26 Dec` | `Sun 26 Dec` |              |              |              | 
| Proclamation and Boxing Day       |              |              | `Tue 26 Dec` | `Wed 26 Dec` | `Thu 26 Dec` | 
| Christmas<br>(additional)         |              | `Mon 27 Dec` |              |              |              | 
| Proclamation Day<br>(additional)  | `Mon 28 Dec` | `Tue 28 Dec` |              |              |              | 
| New Year's Eve<br>(partial day)   | `Thu 31 Dec` | `Fri 31 Dec` | `Sun 31 Dec` | `Mon 31 Dec` | `Tue 31 Dec` | 
<!-- endInclude -->


#### Tasmania ([Reference](https://worksafe.tas.gov.au/topics/laws-and-compliance/public-holidays))

<!-- include: Tests.ExportToMarkdown_state=TAS.verified.md -->
|                                   | 2026         | 2027         | 2028         | 2029         | 2030         |
|-----------------------------------|--------------|--------------|--------------|--------------|--------------|
| New Year's Day                    | `Thu 01 Jan` | `Fri 01 Jan` |              | `Mon 01 Jan` | `Tue 01 Jan` | 
| New Year's Day<br>(observed)      |              |              | `Mon 03 Jan` |              |              | 
| Australia Day                     | `Mon 26 Jan` | `Tue 26 Jan` | `Wed 26 Jan` | `Fri 26 Jan` |              | 
| Australia Day<br>(observed)       |              |              |              |              | `Mon 28 Jan` | 
| Eight Hours Day                   | `Mon 09 Mar` | `Mon 08 Mar` | `Mon 13 Mar` | `Mon 12 Mar` | `Mon 11 Mar` | 
| Easter Sunday                     |              | `Sun 28 Mar` | `Sun 16 Apr` | `Sun 01 Apr` | `Sun 21 Apr` | 
| Good Friday                       | `Fri 03 Apr` | `Fri 26 Mar` | `Fri 14 Apr` | `Fri 30 Mar` | `Fri 19 Apr` | 
| Easter Monday                     | `Mon 06 Apr` | `Mon 29 Mar` | `Mon 17 Apr` | `Mon 02 Apr` | `Mon 22 Apr` | 
| Easter Tuesday<br>(Government employees only) | `Tue 07 Apr` | `Tue 30 Mar` | `Tue 18 Apr` | `Tue 03 Apr` | `Tue 23 Apr` | 
| Anzac Day                         | `Sat 25 Apr` | `Sun 25 Apr` | `Tue 25 Apr` | `Wed 25 Apr` | `Thu 25 Apr` | 
| King's Birthday                   | `Mon 08 Jun` | `Mon 14 Jun` | `Mon 12 Jun` | `Mon 11 Jun` | `Mon 10 Jun` | 
| Christmas Day                     | `Fri 25 Dec` | `Sat 25 Dec` | `Mon 25 Dec` | `Tue 25 Dec` | `Wed 25 Dec` | 
| Boxing Day                        |              |              | `Tue 26 Dec` | `Wed 26 Dec` | `Thu 26 Dec` | 
| Christmas<br>(additional)         |              | `Mon 27 Dec` |              |              |              | 
| Boxing Day<br>(observed)          | `Mon 28 Dec` | `Tue 28 Dec` |              |              |              | 
<!-- endInclude -->


#### Victorian ([Reference](https://business.vic.gov.au/business-information/public-holidays/victorian-public-holidays-2026))

<!-- include: Tests.ExportToMarkdown_state=VIC.verified.md -->
|                                   | 2026         | 2027         | 2028         | 2029         | 2030         |
|-----------------------------------|--------------|--------------|--------------|--------------|--------------|
| New Year's Day                    | `Thu 01 Jan` | `Fri 01 Jan` | `Sat 01 Jan` | `Mon 01 Jan` | `Tue 01 Jan` | 
| New Year's Day<br>(additional)    |              |              | `Mon 03 Jan` |              |              | 
| Australia Day                     | `Mon 26 Jan` | `Tue 26 Jan` | `Wed 26 Jan` | `Fri 26 Jan` |              | 
| Australia Day<br>(observed)       |              |              |              |              | `Mon 28 Jan` | 
| Labour Day                        | `Mon 09 Mar` | `Mon 08 Mar` | `Mon 13 Mar` | `Mon 12 Mar` | `Mon 11 Mar` | 
| Good Friday                       | `Fri 03 Apr` | `Fri 26 Mar` | `Fri 14 Apr` | `Fri 30 Mar` | `Fri 19 Apr` | 
| Easter Saturday                   | `Sat 04 Apr` | `Sat 27 Mar` | `Sat 15 Apr` | `Sat 31 Mar` | `Sat 20 Apr` | 
| Easter Sunday                     | `Sun 05 Apr` | `Sun 28 Mar` | `Sun 16 Apr` | `Sun 01 Apr` | `Sun 21 Apr` | 
| Easter Monday                     | `Mon 06 Apr` | `Mon 29 Mar` | `Mon 17 Apr` | `Mon 02 Apr` | `Mon 22 Apr` | 
| Anzac Day                         | `Sat 25 Apr` | `Sun 25 Apr` | `Tue 25 Apr` | `Wed 25 Apr` | `Thu 25 Apr` | 
| King's Birthday                   | `Mon 08 Jun` | `Mon 14 Jun` | `Mon 12 Jun` | `Mon 11 Jun` | `Mon 10 Jun` | 
| Friday before AFL Final<br>(Subject to AFL schedule) | `Fri 25 Sep` |              | `Fri 29 Sep` | `Fri 28 Sep` | `Fri 27 Sep` | 
| Friday before AFL Final           |              | `Fri 01 Oct` |              |              |              | 
| Melbourne Cup Day                 | `Tue 03 Nov` | `Tue 02 Nov` | `Tue 07 Nov` | `Tue 06 Nov` | `Tue 05 Nov` | 
| Christmas Day                     | `Fri 25 Dec` | `Sat 25 Dec` | `Mon 25 Dec` | `Tue 25 Dec` | `Wed 25 Dec` | 
| Boxing Day                        | `Sat 26 Dec` | `Sun 26 Dec` | `Tue 26 Dec` | `Wed 26 Dec` | `Thu 26 Dec` | 
| Christmas<br>(additional)         | `Mon 28 Dec` | `Mon 27 Dec` |              |              |              | 
| Boxing Day<br>(additional)        |              | `Tue 28 Dec` |              |              |              | 
<!-- endInclude -->


#### Western Australia ([Reference](https://www.wa.gov.au/service/employment/workplace-arrangements/public-holidays-western-australia))

<!-- include: Tests.ExportToMarkdown_state=WA.verified.md -->
|                                   | 2026         | 2027         | 2028         | 2029         | 2030         |
|-----------------------------------|--------------|--------------|--------------|--------------|--------------|
| New Year's Day                    | `Thu 01 Jan` | `Fri 01 Jan` | `Sat 01 Jan` | `Mon 01 Jan` | `Tue 01 Jan` | 
| New Year's Day<br>(additional)    |              |              | `Mon 03 Jan` |              |              | 
| Australia Day                     | `Mon 26 Jan` | `Tue 26 Jan` | `Wed 26 Jan` | `Fri 26 Jan` |              | 
| Australia Day<br>(observed)       |              |              |              |              | `Mon 28 Jan` | 
| Labour Day                        | `Mon 02 Mar` | `Mon 01 Mar` | `Mon 13 Mar` | `Mon 19 Mar` | `Mon 11 Mar` | 
| Good Friday                       | `Fri 03 Apr` | `Fri 26 Mar` | `Fri 14 Apr` | `Fri 30 Mar` | `Fri 19 Apr` | 
| Easter Sunday                     | `Sun 05 Apr` | `Sun 28 Mar` | `Sun 16 Apr` | `Sun 01 Apr` | `Sun 21 Apr` | 
| Easter Monday                     | `Mon 06 Apr` | `Mon 29 Mar` | `Mon 17 Apr` | `Mon 02 Apr` | `Mon 22 Apr` | 
| Easter Saturday                   |              |              | `Sat 15 Apr` | `Sat 31 Mar` | `Sat 20 Apr` | 
| Anzac Day                         | `Sat 25 Apr` | `Sun 25 Apr` | `Tue 25 Apr` | `Wed 25 Apr` | `Thu 25 Apr` | 
| Anzac Day<br>(additional)         | `Mon 27 Apr` | `Mon 26 Apr` |              |              |              | 
| Western Australia Day             | `Mon 01 Jun` | `Mon 07 Jun` | `Mon 13 Nov` | `Mon 12 Nov` | `Mon 11 Nov` | 
| Show Day<br>(Subject to proclamation) |              |              | `Mon 25 Sep` | `Mon 24 Sep` | `Mon 30 Sep` | 
| King's Birthday                   | `Mon 28 Sep` | `Mon 27 Sep` | `Mon 12 Jun` | `Mon 11 Jun` | `Mon 10 Jun` | 
| Christmas Day                     | `Fri 25 Dec` | `Sat 25 Dec` | `Mon 25 Dec` | `Tue 25 Dec` | `Wed 25 Dec` | 
| Boxing Day                        | `Sat 26 Dec` | `Sun 26 Dec` | `Tue 26 Dec` | `Wed 26 Dec` | `Thu 26 Dec` | 
| Christmas<br>(additional)         | `Mon 28 Dec` | `Mon 27 Dec` |              |              |              | 
| Boxing Day<br>(additional)        |              | `Tue 28 Dec` |              |              |              | 
<!-- endInclude -->


## ExportToIcs

Export holidays to ICS (iCalendar) format for importing into calendar applications.


### National

<!-- snippet: ExportToIcs -->
<a id='snippet-ExportToIcs'></a>
```cs
var ics = await Holidays.ExportToIcs();
```
<sup><a href='/src/Tests/Tests.cs#L49-L53' title='Snippet source file'>snippet source</a> | <a href='#snippet-ExportToIcs' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### State

<!-- snippet: ExportToIcsState -->
<a id='snippet-ExportToIcsState'></a>
```cs
var ics = await Holidays.ExportToIcs(state);
```
<sup><a href='/src/Tests/Tests.cs#L62-L66' title='Snippet source file'>snippet source</a> | <a href='#snippet-ExportToIcsState' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


## ExportToJson

Export holidays to JSON format.


### National

<!-- snippet: ExportToJson -->
<a id='snippet-ExportToJson'></a>
```cs
var json = await Holidays.ExportToJson();
```
<sup><a href='/src/Tests/Tests.cs#L74-L78' title='Snippet source file'>snippet source</a> | <a href='#snippet-ExportToJson' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### State

<!-- snippet: ExportToJsonState -->
<a id='snippet-ExportToJsonState'></a>
```cs
var json = await Holidays.ExportToJson(state);
```
<sup><a href='/src/Tests/Tests.cs#L87-L91' title='Snippet source file'>snippet source</a> | <a href='#snippet-ExportToJsonState' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


## ExportToXml

Export holidays to XML format.


### National

<!-- snippet: ExportToXml -->
<a id='snippet-ExportToXml'></a>
```cs
var xml = await Holidays.ExportToXml();
```
<sup><a href='/src/Tests/Tests.cs#L99-L103' title='Snippet source file'>snippet source</a> | <a href='#snippet-ExportToXml' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### State

<!-- snippet: ExportToXmlState -->
<a id='snippet-ExportToXmlState'></a>
```cs
var xml = await Holidays.ExportToXml(state);
```
<sup><a href='/src/Tests/Tests.cs#L112-L116' title='Snippet source file'>snippet source</a> | <a href='#snippet-ExportToXmlState' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


## ExportToCsv

Export holidays to CSV format.


### National

<!-- snippet: ExportToCsv -->
<a id='snippet-ExportToCsv'></a>
```cs
var csv = await Holidays.ExportToCsv();
```
<sup><a href='/src/Tests/Tests.cs#L124-L128' title='Snippet source file'>snippet source</a> | <a href='#snippet-ExportToCsv' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### State

<!-- snippet: ExportToCsvState -->
<a id='snippet-ExportToCsvState'></a>
```cs
var csv = await Holidays.ExportToCsv(state);
```
<sup><a href='/src/Tests/Tests.cs#L137-L141' title='Snippet source file'>snippet source</a> | <a href='#snippet-ExportToCsvState' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


## ExportToExcel

Export holidays to Excel format (.xlsx).


### National

<!-- snippet: ExportToExcel -->
<a id='snippet-ExportToExcel'></a>
```cs
var bytes = await Holidays.ExportToExcel();
```
<sup><a href='/src/Tests/Tests.cs#L149-L153' title='Snippet source file'>snippet source</a> | <a href='#snippet-ExportToExcel' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### State

<!-- snippet: ExportToExcelState -->
<a id='snippet-ExportToExcelState'></a>
```cs
var bytes = await Holidays.ExportToExcel(state);
```
<sup><a href='/src/Tests/Tests.cs#L163-L167' title='Snippet source file'>snippet source</a> | <a href='#snippet-ExportToExcelState' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


## Dependency Injection API

The above APIs are all static. This means they are not Dependency Injection or test friendly.

`HolidayService` is an instance based wrapper for the above APIs that can be used in Dependency Injection and is test friendly.

All members are virtual so it can be mocked.


### Usage 

<!-- snippet: HolidayServiceUsage -->
<a id='snippet-HolidayServiceUsage'></a>
```cs
[Test]
public void Usage()
{
    var holidayService = new HolidayService(TimeProvider.System);
    var holidays = holidayService.ForYears(startYear: 2026, yearCount: 2);
    foreach (var (date, state, name) in holidays)
    {
        Console.WriteLine($"date: {date}, state: {state}, name: {name}");
    }
}
```
<sup><a href='/src/Tests/HolidayServiceTests.cs#L6-L19' title='Snippet source file'>snippet source</a> | <a href='#snippet-HolidayServiceUsage' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### Dependency Injection Usage

<!-- snippet: DependencyInjectionUsage -->
<a id='snippet-DependencyInjectionUsage'></a>
```cs
[Test]
public void DependencyInjectionUsage()
{
    var services = new ServiceCollection();
    services.AddSingleton<HolidayService>();
    services.AddSingleton(TimeProvider.System);
    services.AddTransient<ClassUsingHolidays>();

    using var provider = services.BuildServiceProvider();
    var service = provider.GetRequiredService<ClassUsingHolidays>();
    service.WriteHolidays();
}

public class ClassUsingHolidays(HolidayService holidayService)
{
    public void WriteHolidays()
    {
        var holidays = holidayService.ForYears(startYear: 2026, yearCount: 2);
        foreach (var (date, state, name) in holidays)
        {
            Console.WriteLine($"date: {date}, state: {state}, name: {name}");
        }
    }
}
```
<sup><a href='/src/Tests/HolidayServiceTests.cs#L21-L48' title='Snippet source file'>snippet source</a> | <a href='#snippet-DependencyInjectionUsage' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


### Testing


#### AlwaysHolidayService

`AlwaysHolidayService` treats every day as a holiday

<!-- snippet: AlwaysHolidayServiceUsage -->
<a id='snippet-AlwaysHolidayServiceUsage'></a>
```cs
[Test]
public async Task AlwaysHolidayServiceUsage()
{
    var service = new AlwaysHolidayService();
    var result = service.ForYears(2023, 1).ToList();

    await Assert.That(result.Count).IsEqualTo(8 * 365); // 8 states * 365 days
    await Assert.That(result.All(_ => _.name == "Holiday")).IsTrue();
}
```
<sup><a href='/src/Tests/AlwaysHolidayServiceTests.cs#L4-L16' title='Snippet source file'>snippet source</a> | <a href='#snippet-AlwaysHolidayServiceUsage' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


#### NeverHolidayService

`NeverHolidayService` treats every day as not a holiday

<!-- snippet: NeverHolidayServiceUsage -->
<a id='snippet-NeverHolidayServiceUsage'></a>
```cs
[Test]
public async Task NeverHolidayServiceUsage()
{
    var service = new NeverHolidayService();
    var result = service.ForYears(2023, 1).ToList();

    await Assert.That(result).IsEmpty();

    var date = new Date(2020, 1, 2);
    await Assert.That(service.IsNswHoliday(date)).IsFalse();
}
```
<sup><a href='/src/Tests/NeverHolidayServiceTests.cs#L4-L18' title='Snippet source file'>snippet source</a> | <a href='#snippet-NeverHolidayServiceUsage' title='Start of snippet'>anchor</a></sup>
<!-- endSnippet -->


## Icon

[Australia](https://thenounproject.com/term/australia/1053571/) designed by [Atterratio Aeternus](https://thenounproject.com/Atterratio/) from [The Noun Project](https://thenounproject.com).
