using Nager.Date.Models;
using System;
using System.Collections.Concurrent;

namespace Nager.Date.ReligiousProviders
{
    /// <summary>
    /// Orthodox Provider
    /// </summary>
    public class OrthodoxProvider : IOrthodoxProvider
    {
        private static readonly ConcurrentDictionary<int, DateTime> _cache = new ConcurrentDictionary<int, DateTime>();

        /// <inheritdoc/>
        public DateTime EasterSunday(int year)
        {
            return _cache.GetOrAdd(year, static y =>
            {
                var julianEasterSunday = CalculateJulianEasterSunday(y);
                return julianEasterSunday.AddDays(GetJulianToGregorianOffset(y));
            });
        }

        /// <summary>
        /// Calculates Easter Sunday in the Julian calendar (Meeus' Julian algorithm)
        /// </summary>
        /// <remarks>The returned date holds the Julian day and month, not a Gregorian date</remarks>
        private static DateTime CalculateJulianEasterSunday(int year)
        {
            var goldenNumberIndex = year % 19;
            var dayOfWeekIndex = year % 7;
            var leapYearIndex = year % 4;

            var daysToPaschalFullMoon = (19 * goldenNumberIndex + 15) % 30;
            var daysToNextSunday = (2 * leapYearIndex + 4 * dayOfWeekIndex - daysToPaschalFullMoon + 34) % 7;

            var dayOffset = daysToPaschalFullMoon + daysToNextSunday + 114;
            var month = dayOffset / 31;
            var day = dayOffset % 31 + 1;

            return new DateTime(year, month, day);
        }

        /// <summary>
        /// Number of days the Julian calendar is behind the Gregorian calendar
        /// </summary>
        /// <remarks>12 days in 1800-1899, 13 days in 1900-2099, 14 days in 2100-2199, ...</remarks>
        private static int GetJulianToGregorianOffset(int year)
        {
            return year / 100 - year / 400 - 2;
        }

        /// <inheritdoc />
        public HolidaySpecification GoodFriday(
            string localName,
            int year,
            ObservedRuleSet? observedRuleSet = null)
        {
            var easterSunday = this.EasterSunday(year);

            return new HolidaySpecification
            {
                Id = "OGOODFRIDAY-01",
                Date = easterSunday.AddDays(-2),
                EnglishName = "Good Friday",
                LocalName = localName,
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = observedRuleSet
            };
        }

        /// <inheritdoc/>
        public HolidaySpecification HolySaturday(
            string localName,
            int year,
            ObservedRuleSet? observedRuleSet = null)
        {
            var easterSunday = this.EasterSunday(year);

            return new HolidaySpecification
            {
                Id = "OHOLYSATURDAY-01",
                Date = easterSunday.AddDays(-1),
                EnglishName = "Holy Saturday",
                LocalName = localName,
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = observedRuleSet
            };
        }

        /// <inheritdoc/>
        public HolidaySpecification EasterSunday(
            string localName,
            int year,
            ObservedRuleSet? observedRuleSet = null)
        {
            var easterSunday = this.EasterSunday(year);

            return new HolidaySpecification
            {
                Id = "OEASTERSUNDAY-01",
                Date = easterSunday,
                EnglishName = "Easter Sunday",
                LocalName = localName,
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = observedRuleSet
            };
        }

        /// <inheritdoc/>
        public HolidaySpecification EasterMonday(
            string localName,
            int year,
            ObservedRuleSet? observedRuleSet = null)
        {
            var easterSunday = this.EasterSunday(year);

            return new HolidaySpecification
            {
                Id = "OEASTERMONDAY-01",
                Date = easterSunday.AddDays(1),
                EnglishName = "Easter Monday",
                LocalName = localName,
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = observedRuleSet
            };
        }

        /// <inheritdoc/>
        public HolidaySpecification Pentecost(
            string localName,
            int year,
            ObservedRuleSet? observedRuleSet = null)
        {
            var easterSunday = this.EasterSunday(year);

            return new HolidaySpecification
            {
                Id = "OPENTECOST-01",
                Date = easterSunday.AddDays(49),
                EnglishName = "Pentecost",
                LocalName = localName,
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = observedRuleSet
            };
        }

        /// <inheritdoc/>
        public HolidaySpecification WhitMonday(
            string localName,
            int year,
            ObservedRuleSet? observedRuleSet = null)
        {
            var easterSunday = this.EasterSunday(year);

            return new HolidaySpecification
            {
                Id = "OWHITMONDAY-01",
                Date = easterSunday.AddDays(50),
                EnglishName = "Whit Monday",
                LocalName = localName,
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = observedRuleSet
            };
        }
    }
}
