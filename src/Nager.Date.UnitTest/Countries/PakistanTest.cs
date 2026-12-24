using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nager.Date.Models;
using System;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class PakistanTest() : BaseTest(CountryCode.PK)
    {
        [TestMethod]
        [DataRow(1990)]
        [DataRow(2025)]
        [DataRow(2027)]
        public void TestKashmirSolidarityDay(int year)
        {
            this.AssertObservedDate(year, "KASHMIRSOLIDARITYDAY-01", year, 2, 5);
        }

        [TestMethod]
        public void TestKashmirSolidarityDayNotBefore1990()
        {
            this.AssertNoHoliday(1989, "KASHMIRSOLIDARITYDAY-01");
        }

        [TestMethod]
        [DataRow(1956)]
        [DataRow(2026)]
        public void TestPakistanDay(int year)
        {
            this.AssertObservedDate(year, "PAKISTANDAY-01", year, 3, 23);
        }

        [TestMethod]
        public void TestPakistanDayNotBefore1956()
        {
            this.AssertNoHoliday(1955, "PAKISTANDAY-01");
        }

        [TestMethod]
        [DataRow(1972)]
        [DataRow(2026)]
        public void TestLabourDay(int year)
        {
            this.AssertObservedDate(year, "LABOURDAY-01", year, 5, 1);
        }

        [TestMethod]
        [DataRow(2024)]
        [DataRow(2025)]
        [DataRow(2027)]
        public void TestYoumETakbeer(int year)
        {
            this.AssertObservedDate(year, "YOUMETAKBEER-01", year, 5, 28);
        }

        [TestMethod]
        public void TestYoumETakbeerNotBefore2024()
        {
            this.AssertNoHoliday(2023, "YOUMETAKBEER-01");
        }

        [TestMethod]
        [DataRow(1948)]
        [DataRow(2026)]
        public void TestIndependenceDay(int year)
        {
            this.AssertObservedDate(year, "INDEPENDENCEDAY-01", year, 8, 14);
        }

        [TestMethod]
        [DataRow(2014)]
        [DataRow(2022)]
        [DataRow(2026)]
        public void TestIqbalDay(int year)
        {
            this.AssertObservedDate(year, "IQBALDAY-01", year, 11, 9);
        }

        [TestMethod]
        [DataRow(2015)]
        [DataRow(2021)]
        public void TestIqbalDayNotFrom2015To2021(int year)
        {
            this.AssertNoHoliday(year, "IQBALDAY-01");
        }

        [TestMethod]
        [DataRow(1948)]
        [DataRow(2026)]
        public void TestQuaidEAzamDay(int year)
        {
            this.AssertObservedDate(year, "QUAIDEAZAMDAY-01", year, 12, 25);
        }

        [TestMethod]
        public void TestDayAfterChristmasIsOptionalFrom2025()
        {
            this.AssertNoHoliday(2024, "DAYAFTERCHRISTMAS-01");

            var holiday = HolidaySystem.GetHolidays(2025, CountryCode.PK).Single(o => o.Id.EndsWith("DAYAFTERCHRISTMAS-01"));

            Assert.AreEqual(new DateTime(2025, 12, 26), holiday.Date);
            Assert.AreEqual(HolidayTypes.Optional, holiday.HolidayTypes);
        }

        [TestMethod]
        [DataRow(2020, 5, 24)]
        [DataRow(2021, 5, 13)]
        [DataRow(2022, 5, 3)]
        [DataRow(2023, 4, 22)]
        [DataRow(2024, 4, 10)]
        [DataRow(2025, 3, 31)]
        [DataRow(2026, 3, 20, 2)]
        public void TestEidUlFitr(int year, int month, int day, int days = 3)
        {
            AssertConsecutiveDays(year, "EIDALFITR-", new DateTime(year, month, day), days);
        }

        [TestMethod]
        [DataRow(2020, 7, 31)]
        [DataRow(2021, 7, 20)]
        [DataRow(2022, 7, 10)]
        [DataRow(2023, 6, 29)]
        [DataRow(2024, 6, 17)]
        [DataRow(2025, 6, 7)]
        [DataRow(2026, 5, 26)]
        public void TestEidUlAdha(int year, int month, int day)
        {
            AssertConsecutiveDays(year, "EIDALADHA-", new DateTime(year, month, day), 3);
        }

        [TestMethod]
        [DataRow(2020, 8, 29)]
        [DataRow(2023, 7, 28)]
        [DataRow(2024, 7, 16)]
        [DataRow(2025, 7, 5)]
        [DataRow(2026, 6, 25)]
        public void TestAshura(int year, int month, int day)
        {
            AssertConsecutiveDays(year, "ASHURA-", new DateTime(year, month, day), 2);
        }

        [TestMethod]
        [DataRow(2020, 10, 30)]
        [DataRow(2023, 9, 29)]
        [DataRow(2024, 9, 17)]
        [DataRow(2025, 9, 6)]
        [DataRow(2026, 8, 26)]
        public void TestEidMiladUnNabi(int year, int month, int day)
        {
            this.AssertObservedDate(year, "PROPHETMUHAMMADSBIRTHDAY-01", year, month, day);
        }

        [TestMethod]
        [DataRow(2019)]
        [DataRow(2027)]
        public void TestIslamicHolidaysWithoutAnnouncement(int year)
        {
            var holidays = HolidaySystem.GetHolidays(year, CountryCode.PK);

            Assert.DoesNotContain(o => o.Id.Contains("EIDALFITR-")
                || o.Id.Contains("EIDALADHA-")
                || o.Id.Contains("ASHURA-")
                || o.Id.Contains("PROPHETMUHAMMADSBIRTHDAY-"), holidays);
        }

        [TestMethod]
        public void TestYoumETakbeerAndEidUlAdhaOnTheSameDay2026()
        {
            var holidays = HolidaySystem.GetHolidays(2026, CountryCode.PK).Where(o => o.Date == new DateTime(2026, 5, 28)).ToArray();

            Assert.HasCount(2, holidays);
        }

        private static void AssertConsecutiveDays(int year, string idPrefix, DateTime firstDay, int days)
        {
            var dates = HolidaySystem.GetHolidays(year, CountryCode.PK)
                .Where(o => o.Id.Contains(idPrefix))
                .Select(o => o.Date)
                .OrderBy(o => o)
                .ToArray();

            var expected = Enumerable.Range(0, days).Select(o => firstDay.AddDays(o)).ToArray();

            Assert.AreSequenceEqual(expected, dates);
        }
    }
}
