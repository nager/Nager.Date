using Nager.Date.Extensions;
using Nager.Date.Helpers;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Saint Vincent and the Grenadines HolidayProvider
    /// </summary>
    internal sealed class SaintVincentAndTheGrenadinesHolidayProvider : AbstractHolidayProvider,
        IObservedRuleSetHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Saint Vincent and the Grenadines HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public SaintVincentAndTheGrenadinesHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.VC)
        {
            this._catholicProvider = catholicProvider;
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            var carnivalMonday = this.CarnivalMonday(year);

            // When a public holiday falls on a Sunday, the following Monday shall be observed
            var observedRuleSet = new ObservedRuleSet
            {
                Sunday = date => date.AddDays(1),
            };

            // 2022: Christmas Day on Sunday and Boxing Day on Monday, the Cabinet declared Tuesday 27 December
            // a public holiday (Gazette No. 74 of 2022). No such declaration is known for other years.
            var christmasObservedRuleSet = year == 2022
                ? new ObservedRuleSet { Sunday = date => date.AddDays(2) }
                : observedRuleSet;

            var holidaySpecifications = new List<HolidaySpecification>
            {
                new HolidaySpecification
                {
                    Id = "NEWYEARSDAY-01",
                    Date = new DateTime(year, 1, 1),
                    EnglishName = "New Year's Day",
                    LocalName = "New Year's Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet,
                },
                new HolidaySpecification
                {
                    Id = "NATIONALHEROESDAY-01",
                    Date = new DateTime(year, 3, 14),
                    EnglishName = "National Heroes Day",
                    LocalName = "National Heroes Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet,
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour Day",
                    LocalName = "Labour Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet,
                },
                new HolidaySpecification
                {
                    Id = "CARNIVAL-01",
                    Date = carnivalMonday,
                    EnglishName = "Carnival Monday",
                    LocalName = "Carnival Monday",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CARNIVAL-02",
                    Date = carnivalMonday.AddDays(1),
                    EnglishName = "Carnival Tuesday",
                    LocalName = "Carnival Tuesday",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "EMANCIPATIONDAY-01",
                    Date = new DateTime(year, 8, 1),
                    EnglishName = "Emancipation Day",
                    LocalName = "Emancipation Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet,
                },
                new HolidaySpecification
                {
                    Id = "INDEPENDENCEDAY-01",
                    Date = new DateTime(year, 10, 27),
                    EnglishName = "Independence Day",
                    LocalName = "Independence Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Christmas Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = christmasObservedRuleSet,
                },
                new HolidaySpecification
                {
                    Id = "STSTEPHENSDAY-01",
                    Date = new DateTime(year, 12, 26),
                    EnglishName = "St. Stephen's Day",
                    LocalName = "Boxing Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet,
                },
                this._catholicProvider.GoodFriday("Good Friday", year),
                this._catholicProvider.EasterMonday("Easter Monday", year),
                this._catholicProvider.WhitMonday("Whit Monday", year),
            };

            holidaySpecifications.AddIfNotNull(this.SpiritualBaptistLiberationDay(year, observedRuleSet));
            holidaySpecifications.AddRangeIfNotNull(this.ProclaimedPublicHolidays(year));

            return holidaySpecifications;
        }

        private DateTime CarnivalMonday(int year)
        {
            // Until 1976 Carnival was held on the Monday and Tuesday before Ash Wednesday,
            // since 1977 it is held in June/July
            if (year < 1977)
            {
                return this._catholicProvider.EasterSunday(year).AddDays(-48);
            }

            // Carnival was cancelled because of COVID-19 and the holidays were moved
            switch (year)
            {
                case 2020:
                    return new DateTime(year, 8, 3); // S.R. & O. No. 21 of 2020
                case 2021:
                    return new DateTime(year, 9, 6); // S.R. & O. No. 21 of 2021
            }

            // Derived from the known dates, no official text for the rule was found.
            // Not always the first Monday in July: 8 July in 2019, 6 July in 2026
            return DateHelper.FindDay(year, Month.July, 4, DayOfWeek.Monday);
        }

        private HolidaySpecification? SpiritualBaptistLiberationDay(int year, ObservedRuleSet observedRuleSet)
        {
            // Introduced by the Public Holidays (Amendment) Act, 2024 (Act No. 14 of 2024), first observed in 2025
            if (year >= 2025)
            {
                return new HolidaySpecification
                {
                    Id = "SPIRITUALBAPTISTLIBERATIONDAY-01",
                    Date = new DateTime(year, 5, 21),
                    EnglishName = "Spiritual Baptist Liberation Day",
                    LocalName = "Spiritual Baptist Liberation Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet,
                };
            }

            return null;
        }

        private HolidaySpecification[] ProclaimedPublicHolidays(int year)
        {
            // One-off public holidays, proclaimed under section 4 of the Public Holidays Act (Cap. 274)
            DateTime[] dates = year switch
            {
                2017 => [new DateTime(2017, 2, 14)], // S.R. & O. No. 3 of 2017, opening of the Argyle International Airport
                2019 => [new DateTime(2019, 6, 11)], // S.R. & O. No. 14 of 2019, election to the UN Security Council
                2020 => [new DateTime(2020, 11, 6)], // S.R. & O. No. 32 of 2020, day after the general election
                2021 => [new DateTime(2021, 1, 22), new DateTime(2021, 1, 25)], // S.R. & O. No. 1 of 2021, COVID-19
                2025 => [new DateTime(2025, 11, 28)], // S.R. & O. No. 28 of 2025, day after the general election
                _ => [],
            };

            var holidaySpecifications = new HolidaySpecification[dates.Length];

            for (var i = 0; i < dates.Length; i++)
            {
                holidaySpecifications[i] = new HolidaySpecification
                {
                    Id = $"PUBLICHOLIDAY-{i + 1:00}",
                    Date = dates[i],
                    EnglishName = "Public Holiday",
                    LocalName = "Public Holiday",
                    HolidayTypes = HolidayTypes.Public,
                };
            }

            return holidaySpecifications;
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://pmoffice.gov.vc/pmoffice/index.php/public-holidays", // 2026, 2027 and the Sunday rule
                "https://www.gov.vc/images/pdf_documents/SVG-2019-Calendar.pdf", // 2019
                "https://tourism.gov.vc/tourism/index.php/history-of-carnival", // Carnival moved to June/July
                "https://www.searchlight.vc/r-rose-eye-of-the-needle/2024/05/31/new-frontiers-breached-1977", // Carnival moved in 1977
                "https://legal.gov.vc/legal/images/PDF/2020Gazettes/Gazette_No30_2020.pdf", // Carnival 2020
                "https://legal.gov.vc/legal/images/PDF/2021Gazettes/Gazette_No_45_2021.pdf", // Carnival 2021
                "https://legal.gov.vc/legal/images/PDF/2025Gazettes/Gazette_No33_2025.pdf", // Carnival 2025
                "https://legal.gov.vc/legal/images/PDF/2026Gazettes/Gazette_No_18_2026.pdf", // Carnival 2026
                "https://legal.gov.vc/legal/images/PDF/2024Gazettes/Gazette_No_49_2024.pdf", // Act No. 14 of 2024
                "https://www.gov.vc/images/pdf_documents/May_21_Public_Holiday.pdf", // Spiritual Baptist Liberation Day
                "https://legal.gov.vc/legal/images/PDF/2022Gazettes/Gazette_No_74_2022_Extra-Ordinary.pdf", // 27 December 2022
                "https://www.gov.vc/images/pdf_documents/Public_Holiday_Declaration_Dec27_2022.pdf", // 27 December 2022
                "https://legal.gov.vc/legal/images/PDF/2017Gazettes/Gazette_No5_2017_Extra-Ordinary.pdf", // 14 February 2017
                "https://legal.gov.vc/legal/images/PDF/2019Gazettes/Gazette_No32_2019_Extra-Ordinary.pdf", // 11 June 2019
                "https://legal.gov.vc/legal/images/PDF/2020Gazettes/Gazette_No61_2020_Extra-Ordinary.pdf", // 6 November 2020
                "https://legal.gov.vc/legal/images/PDF/2021Gazettes/Gazette_No_3_2021.pdf", // 22 and 25 January 2021
                "https://legal.gov.vc/legal/images/PDF/2025Gazettes/No_28_Proclamation_Public_Holiday_2025.pdf", // 28 November 2025
                "https://en.wikipedia.org/wiki/Public_holidays_in_Saint_Vincent_and_the_Grenadines",
            ];
        }
    }
}
