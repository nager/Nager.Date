# Agent Instructions for Nager.Date

These rules apply to every change to holiday data in this repository (`src/Nager.Date/HolidayProviders`, the country
tests in `src/Nager.Date.UnitTest/Countries` and pull requests that change holidays). Code conventions are in
[.github/CONTRIBUTING.md](.github/CONTRIBUTING.md).

## Legal sources are mandatory

Every change to holiday data must be backed by an official legal source, for example a law, a decree, an official
gazette or an announcement published by the government or a public authority.

- Add the link to `GetSources()` of the provider.
- Name the source (law, decree or gazette) in a comment above the code it justifies.
- List the source for every change in the pull request description.

If no official legal source is found, do not change the code; mention the open point in the pull request instead.

## Holiday portals are not a source

Websites, apps and services that collect and publish holidays of one or more countries are not accepted as a source.
They must not be cited as evidence and must not be added to `GetSources()`. This also applies to other holiday
libraries and APIs, and to the output of Nager.Date itself.

Such sites may only be used to find the official document. Cite the official document, not the site where it was found.

## Unit tests based on official sources

Every change to holiday data must come with unit tests in `src/Nager.Date.UnitTest/Countries/<Country>Test.cs`.

- The expected dates are taken from the official source, not from the current code.
- Test the years the official source covers, and for a rule that changes in a certain year, the years before and after
  the change.

## One method per holiday with special logic

A holiday that has an `if`/`else` condition, a `switch` or any other special logic (year limits, moved dates,
calculated dates) must be implemented in its own private method, e.g. `private HolidaySpecification ArmyDay(int year)`.
Only holidays without any logic stay inline in the list of `GetHolidaySpecifications`.

Use a `year switch` expression with relational patterns for rules that depend on the year. A single year must come
before the range that contains it:

```cs
var date = year switch
{
    < 2014 => new DateTime(year, 10, 21), //Labour Code Art. 339
    2014 => new DateTime(2014, 10, 31), //Decree 75-2014
    2020 => new DateTime(2020, 12, 31), //Only for 2020: PCM-148-2020
    >= 2015 => DateHelper.FindDay(year, Month.October, DayOfWeek.Wednesday, Occurrence.First).AddDays(2), //Decree 78-2015
};
```

## The last valid legal act counts

If a date was moved several times, the last valid legal act decides. Superseded acts are only named in the comment,
e.g. a decree that moved a holiday to November, later replaced by an executive decree that set it in December.

## Read the official document

Official gazettes are often published as scanned PDFs without a text layer. This is no reason to fall back on other
sources: read the document, if necessary as an image.

## No guessed future dates

Dates that cannot be calculated (set by decree, elections, proclaimed holidays) are only listed up to the last year
that has been officially published. Unknown years return `null`, never a guessed rule.

## One country per pull request

Each pull request changes the holidays of one country only, so that it can be reviewed and merged on its own.

## Keep the maintenance overview up to date

When a provider is changed in substance, update its row in [doc/CountryMaintenance.md](doc/CountryMaintenance.md):
the date of the last substantive change with the pull request link, and the yearly maintenance column. A new country
gets a new row, and the summary counts are updated.
