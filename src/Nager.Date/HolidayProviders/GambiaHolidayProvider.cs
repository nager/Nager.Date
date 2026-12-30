using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Gambia HolidayProvider
    /// </summary>
    internal sealed class GambiaHolidayProvider : AbstractHolidayProvider,
        IObservedRuleSetHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Gambia HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public GambiaHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.GM)
        {
            this._catholicProvider = catholicProvider;
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            //TODO: Add islamic public holidays

            //Media Advisory on Public Holidays (Office of the President, 2021):
            //if a public holiday falls on a Saturday or Sunday, the following Monday is declared a public holiday
            ObservedRuleSet? weekendObservedRuleSet = null;
            ObservedRuleSet? christmasObservedRuleSet = null;
            if (year >= 2021)
            {
                weekendObservedRuleSet = new ObservedRuleSet
                {
                    Saturday = date => date.AddDays(2),
                    Sunday = date => date.AddDays(1),
                };

                //Christmas on a Sunday is followed by Boxing Day on Monday, only the Saturday case is shifted
                //(2021: Monday 27 December declared in observance of Christmas)
                christmasObservedRuleSet = new ObservedRuleSet
                {
                    Saturday = date => date.AddDays(2),
                };
            }

            var holidaySpecifications = new List<HolidaySpecification>
            {
                new HolidaySpecification
                {
                    Id = "NEWYEARSDAY-01",
                    Date = new DateTime(year, 1, 1),
                    EnglishName = "New Year's Day",
                    LocalName = "New Year's Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = weekendObservedRuleSet,
                },
                new HolidaySpecification
                {
                    Id = "INDEPENDENCEDAY-01",
                    Date = new DateTime(year, 2, 18),
                    EnglishName = "Independence Day",
                    LocalName = "Independence Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = weekendObservedRuleSet,
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour Day",
                    LocalName = "Labour Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = weekendObservedRuleSet,
                },
                new HolidaySpecification
                {
                    Id = "AFRICADAY-01",
                    Date = new DateTime(year, 5, 25),
                    EnglishName = "Africa Day",
                    LocalName = "Africa Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = weekendObservedRuleSet,
                },
                new HolidaySpecification
                {
                    Id = "ASSUMPTIONDAY-01",
                    Date = new DateTime(year, 8, 15),
                    EnglishName = "Assumption Day",
                    LocalName = "Assumption Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = weekendObservedRuleSet,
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
                this._catholicProvider.GoodFriday("Good Friday", year),
                this._catholicProvider.EasterMonday("Easter Monday", year)
            };

            holidaySpecifications.AddIfNotNull(this.RevolutionDay(year));
            holidaySpecifications.AddIfNotNull(this.BoxingDay(year, weekendObservedRuleSet));

            return holidaySpecifications;
        }

        private HolidaySpecification? RevolutionDay(int year)
        {
            //Revolution Day (22 July, coup of 1994) is no longer observed since the change of government in 2017.
            //It is missing in the Office of the President Media Advisory on Public Holidays (2021)
            //and has not been declared since 2017.
            if (year > 2016)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "REVOLUTIONDAY-01",
                Date = new DateTime(year, 7, 22),
                EnglishName = "Revolution Day",
                LocalName = "Revolution Day",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? BoxingDay(int year, ObservedRuleSet? observedRuleSet)
        {
            //Boxing Day was declared together with Christmas Day by State House in 2018 and is listed in the
            //Office of the President Media Advisory on Public Holidays (2021).
            //The year of introduction is unknown, 2018 is the earliest official evidence.
            if (year < 2018)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "STSTEPHENSDAY-01",
                Date = new DateTime(year, 12, 26),
                EnglishName = "St. Stephen's Day",
                LocalName = "Boxing Day",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = observedRuleSet,
            };
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_the_Gambia",
                "https://www.archive.statehouse.gm/node/917", //2018 (Christmas and Boxing Day)
                "https://op.gov.gm/media-advisory-public-holidays", //2021, weekend rule
                "https://op.gov.gm/christmas-and-new-year-public-holidays", //2021 (Monday 27 December 2021 and Monday 3 January 2022)
                "https://op.gov.gm/office-president-announces-christmas-and-new-year-public-holidays", //2024 (Christmas and Boxing Day)
                "https://op.gov.gm/office-president-announces-christmas-and-new-year-public-holidays-0", //2025 (Christmas and Boxing Day)
                "https://op.gov.gm/declaration-friday-29th-march-and-1st-april-2024-public-holidays", //2024
                "https://op.gov.gm/declaration-wednesday-1st-may-2024-public-holiday", //2024
                "https://op.gov.gm/declaration-tuesday-18th-february-2025-public-holiday", //2025
                "https://op.gov.gm/monday-26th-may-2025-declared-public-holiday", //2025
                "https://op.gov.gm/president-barrow-declares-assumption-day-public-holiday", //2022
            ];
        }
    }
}
