using System;
using System.Globalization;

namespace Nager.Date.Extensions
{
    internal static class EastAsianLunisolarCalendarExtension
    {
        /// <summary>
        /// Converts a date of a regular (non-leap) lunar month to a gregorian date
        /// </summary>
        /// <param name="calendar">The lunisolar calendar</param>
        /// <param name="year">The lunar year</param>
        /// <param name="month">The regular lunar month (1 to 12), a leap month is never addressed</param>
        /// <param name="day">The day of the lunar month</param>
        public static DateTime ToGregorianDate(
            this EastAsianLunisolarCalendar calendar,
            int year,
            int month,
            int day)
        {
            // GetLeapMonth returns the position of the leap month in the year (2 to 13)
            // or 0 if the year has no leap month. ToDateTime expects that position based
            // index, so a regular month at that position or later is one further along.
            var leapMonth = calendar.GetLeapMonth(year);
            var monthIndex = leapMonth > 0 && leapMonth <= month ? month + 1 : month;

            return calendar.ToDateTime(year, monthIndex, day, 0, 0, 0, 0);
        }
    }
}
