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

            // Christmas on Sunday -> Boxing Day stays on Monday, Christmas moves to Tuesday
            var christmasObservedRuleSet = new ObservedRuleSet
            {
                Sunday = date => date.AddDays(2),
            };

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

            holidaySpecifications.AddIfNotNull(this.SpiritualBaptistLiberationDay(year));

            return holidaySpecifications;
        }

        private DateTime CarnivalMonday(int year)
        {
            // Carnival was cancelled because of COVID-19 and the holidays were moved
            switch (year)
            {
                case 2020:
                    return new DateTime(year, 8, 3);
                case 2021:
                    return new DateTime(year, 9, 6);
            }

            // Not always the first Monday in July: 8 July in 2019, 6 July in 2026
            return DateHelper.FindDay(year, Month.July, 4, DayOfWeek.Monday);
        }

        private HolidaySpecification? SpiritualBaptistLiberationDay(int year)
        {
            if (year >= 2025)
            {
                return new HolidaySpecification
                {
                    Id = "SPIRITUALBAPTISTLIBERATIONDAY-01",
                    Date = new DateTime(year, 5, 21),
                    EnglishName = "Spiritual Baptist Liberation Day",
                    LocalName = "Spiritual Baptist Liberation Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = new ObservedRuleSet
                    {
                        Sunday = date => date.AddDays(1),
                    },
                };
            }

            return null;
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://pmoffice.gov.vc/pmoffice/index.php/public-holidays",
                "https://www.gov.vc/images/pdf_documents/SVG-2019-Calendar.pdf",
                "https://www.gov.vc/images/pdf_documents/May_21_Public_Holiday.pdf",
                "https://www.gov.vc/images/pdf_documents/Public_Holiday_Declaration_Dec27_2022.pdf",
                "https://www.searchlight.vc/news/2020/06/19/august-3-and-4-holidays-legally-formalized/",
                "https://searchlight.vc/front-page/2021/06/29/carnival-monday-and-tuesday-holidays-pushed-to-september",
                "https://en.wikipedia.org/wiki/Public_holidays_in_Saint_Vincent_and_the_Grenadines",
            ];
        }
    }
}
