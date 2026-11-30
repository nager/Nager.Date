using Nager.Date.Extensions;
using Nager.Date.Helpers;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Jamaica HolidayProvider
    /// </summary>
    internal sealed class JamaicaHolidayProvider : AbstractHolidayProvider,
        IObservedRuleSetHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Jamaica HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public JamaicaHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.JM)
        {
            this._catholicProvider = catholicProvider;
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            var easterSunday = this._catholicProvider.EasterSunday(year);
            var thirdMondayInOctober = DateHelper.FindDay(year, Month.October, DayOfWeek.Monday, Occurrence.Third);

            //Holidays (Public General) Act, Schedule: the holiday is moved to the following Monday if it falls on a Sunday
            var sundayObservedRuleSet = new ObservedRuleSet
            {
                Sunday = date => date.AddDays(1)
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
                    ObservedRuleSet = sundayObservedRuleSet
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 23),
                    EnglishName = "Labour Day",
                    LocalName = "Labour Day",
                    HolidayTypes = HolidayTypes.Public,
                    //Schedule item 4 (Act 38 of 1960), moved to the following Monday if 23 May falls on a Saturday or Sunday
                    ObservedRuleSet = new ObservedRuleSet
                    {
                        Saturday = date => date.AddDays(2),
                        Sunday = date => date.AddDays(1)
                    }
                },
                new HolidaySpecification
                {
                    Id = "INDEPENDENCEDAY-01",
                    Date = new DateTime(year, 8, 6),
                    EnglishName = "Independence Day",
                    LocalName = "Independence Day",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = sundayObservedRuleSet
                },
                new HolidaySpecification
                {
                    Id = "NATIONALHEROESDAY-01",
                    //Schedule item 6 (L.N. 329/1968), third Monday in October
                    Date = thirdMondayInOctober,
                    EnglishName = "National Heroes Day",
                    LocalName = "National Heroes Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Christmas Day",
                    HolidayTypes = HolidayTypes.Public,
                    //Schedule item 7, if Christmas Day falls on a Sunday, 26 and 27 December are public holidays.
                    //The Ministry of Labour observes Christmas Day on 26 December and Boxing Day on 27 December
                    ObservedRuleSet = sundayObservedRuleSet
                },
                new HolidaySpecification
                {
                    Id = "ASHWEDNESDAY-01",
                    Date = easterSunday.AddDays(-46),
                    EnglishName = "Ash Wednesday",
                    LocalName = "Ash Wednesday",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._catholicProvider.GoodFriday("Good Friday", year),
                this._catholicProvider.EasterMonday("Easter Monday", year)
            };

            holidaySpecifications.AddIfNotNull(this.EmancipationDay(year));
            holidaySpecifications.AddIfNotNull(this.BoxingDay(year));

            return holidaySpecifications;
        }

        private HolidaySpecification EmancipationDay(int year)
        {
            ObservedRuleSet? observedRuleSet = null;

            //Schedule item 5 (L.N. 19/1998), moved to the following Monday if 1 August falls on a Sunday
            if (year >= 1998)
            {
                observedRuleSet = new ObservedRuleSet
                {
                    Sunday = date => date.AddDays(1)
                };
            }

            return new HolidaySpecification
            {
                Id = "EMANCIPATIONDAY-01",
                Date = new DateTime(year, 8, 1),
                EnglishName = "Emancipation Day",
                LocalName = "Emancipation Day",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = observedRuleSet
            };
        }

        private HolidaySpecification BoxingDay(int year)
        {
            var observedRuleSet = new ObservedRuleSet
            {
                //Schedule item 7, Boxing Day falls on a Monday only if Christmas Day falls on a Sunday,
                //Christmas Day is then observed on Monday 26 December and Boxing Day on Tuesday 27 December
                Monday = date => date.AddDays(1)
            };

            //The Act has no rule for Boxing Day on a Sunday. In these years the Minister of Labour appointed
            //Monday 27 December as a public general holiday under section 7 of the Act
            if (year is 2010 or 2021)
            {
                observedRuleSet.Sunday = date => date.AddDays(1);
            }

            return new HolidaySpecification
            {
                Id = "STSTEPHENSDAY-01",
                Date = new DateTime(year, 12, 26),
                EnglishName = "St. Stephen's Day",
                LocalName = "Boxing Day",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = observedRuleSet
            };
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Jamaica",
                "https://www.mlss.gov.jm/wp-content/uploads/2017/11/The-Holidays-Public-General-Act.pdf", //Holidays (Public General) Act, Schedule
                "https://jis.gov.jm/emancipation-day-is-monday-august-2/", //2010
                "https://jis.gov.jm/monday-december-27-is-a-public-holiday-2/", //2010
                "https://jis.gov.jm/premium-rate-for-dec-26-27-and-jan-2/", //2011, 2012
                "https://jis.gov.jm/boxing-day-will-be-observed-on-saturday-december-26/", //2015
                "https://jis.gov.jm/information/get-the-facts/jamaican-public-holidays-2017/", //2017
                "https://jis.gov.jm/labour-at-home-on-may-25/", //2020
                "https://mlss.gov.jm/news/3237/", //2020
                "https://jis.gov.jm/calendar/boxing-day-observed-on-december-27/", //2021
                "https://jis.gov.jm/monday-august-8-2022-is-a-normal-working-day/", //2022
                "https://jis.gov.jm/christmas-day-to-be-celebrated-on-monday-december-26/", //2022
                "https://jis.gov.jm/workers-week-2026-being-observed-from-may-17-25/", //2026
            ];
        }
    }
}
