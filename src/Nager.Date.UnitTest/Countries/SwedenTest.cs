using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nager.Date.Models;
using System;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    /// <summary>
    /// Tests for the Sweden holiday provider.
    /// </summary>
    /// <remarks>
    /// <para>Sources used for the expected values:</para>
    /// <list type="bullet">
    /// <item><description>[A] Lag (1989:253) om allmänna helgdagar, § 1 and § 2: the list of public holidays does not contain
    /// Midsummer Eve, Christmas Eve or New Year's Eve; Midsummer Day is the Saturday between 20 and 26 June
    /// https://www.riksdagen.se/sv/dokument-och-lagar/dokument/svensk-forfattningssamling/lag-1989253-om-allmanna-helgdagar_sfs-1989-253/</description></item>
    /// <item><description>[B] Semesterlag (1977:480) § 3 a: "Med söndag jämställs allmän helgdag samt midsommarafton, julafton och nyårsafton."
    /// https://www.riksdagen.se/sv/dokument-och-lagar/dokument/svensk-forfattningssamling/semesterlag-1977480_sfs-1977-480/</description></item>
    /// <item><description>[C] Sveriges riksbank, Villkor för RIX och penningpolitiska instrument (in force since 16 November 2026), definition of Bankdagar:
    /// all days except Saturdays, Sundays, the public holidays and midsommarafton, julafton and nyårsafton
    /// https://www.riksbank.se/globalassets/media/rix/villkor-for-rix-och-penningpolitiska-instrument.pdf</description></item>
    /// <item><description>[D] Svenska Bankföreningen, Bankfria helgdagar 2026 och 2027 (published 30 November 2026)
    /// https://www.financesweden.se/for-bankkunder/oevriga-fragor/bankfria-helgdagar-2026-och-2027/</description></item>
    /// <item><description>[E] Lag (1930:173) om beräkning av lagstadgad tid, § 2: a deadline on a "lördag, midsommarafton, julafton eller nyårsafton"
    /// moves to the next weekday, listed separately from "annan allmän helgdag"
    /// https://www.riksdagen.se/sv/dokument-och-lagar/dokument/svensk-forfattningssamling/lag-1930173-om-berakning-av-lagstadgad-tid_sfs-1930-173/</description></item>
    /// </list>
    /// </remarks>
    [TestClass]
    public class SwedenTest() : BaseTest(CountryCode.SE)
    {
        [TestMethod]
        [DataRow(2000, false)]
        [DataRow(2004, false)]
        [DataRow(2005, true)]
        [DataRow(2020, true)]
        public void CheckThatNationalDayIsAddedAsPublicHolidayYear2005AndOnwards(int year, bool expectedIsPublicHoliday)
        {
            var date = new DateTime(year, 6, 6);
            var isPublicHoliday = HolidaySystem.IsPublicHoliday(date, CountryCode.SE);
            Assert.AreEqual(expectedIsPublicHoliday, isPublicHoliday, date.ToString());
        }

        [TestMethod]
        [DataRow(2000, 6, 12, true)]
        [DataRow(2004, 5, 31, true)]
        [DataRow(2005, 5, 16, false)]
        [DataRow(2020, 6, 01, false)]
        public void CheckThatPentecostMondayIsRemovedAsPublicHolidayAfterYear2004(int year, int month, int day, bool expectedIsPublicHoliday)
        {
            var date = new DateTime(year, month, day);
            var isPublicHoliday = HolidaySystem.IsPublicHoliday(date, CountryCode.SE);
            Assert.AreEqual(expectedIsPublicHoliday, isPublicHoliday);
        }

        //National Day is a public holiday from 2005, Lag (2004:1320), Prop. 2004/05:23
        [TestMethod]
        [DataRow(2005)]
        [DataRow(2026)]
        public void TestNationalDay(int year)
        {
            this.AssertObservedDate(year, "NATIONALDAY-01", year, 6, 6);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(2004)]
        public void TestNationalDayNotBefore2005(int year)
        {
            this.AssertNoHoliday(year, "NATIONALDAY-01");
        }

        //Whit Monday is a public holiday until 2004, Lag (2004:1320), Prop. 2004/05:23
        [TestMethod]
        [DataRow(1980, 1980, 5, 26)]
        [DataRow(1989, 1989, 5, 15)]
        [DataRow(1990, 1990, 6, 4)]
        [DataRow(2004, 2004, 5, 31)]
        public void TestWhitMonday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "WHITMONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2005)]
        [DataRow(2026)]
        public void TestWhitMondayNotAfter2004(int year)
        {
            this.AssertNoHoliday(year, "WHITMONDAY-01");
        }

        //Midsummer Day is the Saturday between 20 and 26 June, Lag (1989:253) § 2
        [TestMethod]
        [DataRow(1980, 1980, 6, 21)]
        [DataRow(2004, 2004, 6, 26)]
        [DataRow(2026, 2026, 6, 20)]
        [DataRow(2027, 2027, 6, 26)]
        public void TestMidsummerDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "MIDSUMMERDAY-01", observedYear, month, day);
        }

        //All Saints' Day is the Saturday between 31 October and 6 November, Lag (1989:253) § 2
        [TestMethod]
        [DataRow(1980, 1980, 11, 1)]
        [DataRow(2004, 2004, 11, 6)]
        [DataRow(2026, 2026, 10, 31)]
        [DataRow(2027, 2027, 11, 6)]
        public void TestAllSaintsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ALLSAINTSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980, 1980, 6, 20)]
        [DataRow(2025, 2025, 6, 20)]
        [DataRow(2026, 2026, 6, 19)]
        [DataRow(2027, 2027, 6, 25)]
        [DataRow(2028, 2028, 6, 23)]
        [DataRow(2029, 2029, 6, 22)]
        [DataRow(2030, 2030, 6, 21)]
        [DataRow(2031, 2031, 6, 20)]
        [DataRow(2032, 2032, 6, 25)]
        [DataRow(2033, 2033, 6, 24)]
        [DataRow(2034, 2034, 6, 23)]
        public void TestMidsummerEve(int year, int observedYear, int month, int day)
        {
            //Friday before Midsummer Day (Saturday between 20 and 26 June) [A], bank holiday [C][D], not a public holiday [A]
            this.AssertObservedDate(year, "MIDSUMMEREVE-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980, 1980, 12, 24)]
        [DataRow(2025, 2025, 12, 24)]
        [DataRow(2026, 2026, 12, 24)]
        [DataRow(2027, 2027, 12, 24)]
        [DataRow(2028, 2028, 12, 24)]
        [DataRow(2029, 2029, 12, 24)]
        [DataRow(2030, 2030, 12, 24)]
        [DataRow(2031, 2031, 12, 24)]
        [DataRow(2032, 2032, 12, 24)]
        [DataRow(2033, 2033, 12, 24)]
        [DataRow(2034, 2034, 12, 24)]
        public void TestChristmasEve(int year, int observedYear, int month, int day)
        {
            //Bank holiday [C][D], not a public holiday [A]
            this.AssertObservedDate(year, "CHRISTMASEVE-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980, 1980, 12, 31)]
        [DataRow(2025, 2025, 12, 31)]
        [DataRow(2026, 2026, 12, 31)]
        [DataRow(2027, 2027, 12, 31)]
        [DataRow(2028, 2028, 12, 31)]
        [DataRow(2029, 2029, 12, 31)]
        [DataRow(2030, 2030, 12, 31)]
        [DataRow(2031, 2031, 12, 31)]
        [DataRow(2032, 2032, 12, 31)]
        [DataRow(2033, 2033, 12, 31)]
        [DataRow(2034, 2034, 12, 31)]
        public void TestNewYearsEve(int year, int observedYear, int month, int day)
        {
            //Bank holiday [C][D], not a public holiday [A]
            this.AssertObservedDate(year, "NEWYEARSEVE-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow("MIDSUMMEREVE-01")]
        [DataRow("CHRISTMASEVE-01")]
        [DataRow("NEWYEARSEVE-01")]
        public void TestEvesAreBankHolidaysNotPublicHolidays(string holidayId)
        {
            //Not an allmän helgdag [A][E], not a bank day [C][D], equated with Sunday for vacation days [B]
            //The eves have never been allmänna helgdagar (Prop. 1988/89:114), so this applies to all years
            for (var year = 1980; year <= 2034; year++)
            {
                var holiday = HolidaySystem.GetHolidays(year, CountryCode.SE).Single(o => o.Id.EndsWith(holidayId));
                Assert.AreEqual(HolidayTypes.Bank | HolidayTypes.Optional, holiday.HolidayTypes, $"{holidayId} {year}");
            }
        }

        [TestMethod]
        [DataRow(1980, 6, 20, false)]
        [DataRow(1980, 12, 24, false)]
        [DataRow(1980, 12, 31, false)]
        [DataRow(2004, 6, 25, false)]
        [DataRow(2004, 6, 26, true)]
        [DataRow(2027, 6, 25, false)]
        [DataRow(2027, 6, 26, true)]
        [DataRow(2027, 12, 24, false)]
        [DataRow(2027, 12, 25, true)]
        [DataRow(2027, 12, 26, true)]
        [DataRow(2027, 12, 31, false)]
        [DataRow(2028, 1, 1, true)]
        [DataRow(2028, 6, 23, false)]
        [DataRow(2028, 12, 24, false)]
        [DataRow(2028, 12, 31, false)]
        [DataRow(2029, 6, 22, false)]
        [DataRow(2029, 12, 24, false)]
        [DataRow(2029, 12, 31, false)]
        [DataRow(2030, 6, 21, false)]
        [DataRow(2030, 12, 24, false)]
        [DataRow(2030, 12, 31, false)]
        [DataRow(2031, 6, 20, false)]
        [DataRow(2031, 12, 24, false)]
        [DataRow(2031, 12, 31, false)]
        public void ChecksIsPublicHoliday(int year, int month, int day, bool expectedIsPublicHoliday)
        {
            //Only the allmänna helgdagar [A] are public holidays
            var date = new DateTime(year, month, day);
            var isPublicHoliday = HolidaySystem.IsPublicHoliday(date, CountryCode.SE);
            Assert.AreEqual(expectedIsPublicHoliday, isPublicHoliday, date.ToString("yyyy-MM-dd"));
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(2004)]
        [DataRow(2005)]
        [DataRow(2025)]
        [DataRow(2026)]
        [DataRow(2027)]
        [DataRow(2028)]
        [DataRow(2029)]
        [DataRow(2030)]
        [DataRow(2031)]
        public void TestPublicHolidayCount(int year)
        {
            //13 allmänna helgdagar besides Sundays [A]: New Year's Day, Epiphany, Good Friday, Easter Sunday, Easter Monday,
            //1 May, Ascension Day, Whit Sunday, National Day, Midsummer Day, All Saints' Day, Christmas Day, St. Stephen's Day
            //Until 2004 Whit Monday instead of National Day, Lag (2004:1320)
            var publicHolidays = HolidaySystem.GetHolidays(year, CountryCode.SE)
                .Where(o => o.HolidayTypes.HasFlag(HolidayTypes.Public))
                .ToArray();

            Assert.HasCount(13, publicHolidays);
        }
    }
}
