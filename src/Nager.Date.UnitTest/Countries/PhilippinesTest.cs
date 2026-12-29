using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class PhilippinesTest() : BaseTest(CountryCode.PH)
    {
        [TestMethod]
        [DataRow(2010, 9, 10)]
        [DataRow(2011, 8, 30)]
        [DataRow(2012, 8, 20)]
        [DataRow(2013, 8, 9)]
        [DataRow(2014, 7, 29)]
        [DataRow(2015, 7, 17)]
        [DataRow(2016, 7, 6)]
        [DataRow(2017, 6, 26)]
        [DataRow(2018, 6, 15)]
        [DataRow(2019, 6, 5)]
        [DataRow(2020, 5, 25)]
        [DataRow(2021, 5, 13)]
        [DataRow(2022, 5, 3)]
        [DataRow(2023, 4, 21)]
        [DataRow(2024, 4, 10)]
        [DataRow(2025, 4, 1)]
        [DataRow(2026, 3, 20)]
        public void TestEidAlFitr(int year, int month, int day)
        {
            this.AssertObservedDate(year, "RAMADHAN-01", year, month, day);
        }

        [TestMethod]
        [DataRow(2010, 11, 16)]
        [DataRow(2011, 11, 7)]
        [DataRow(2012, 10, 26)]
        [DataRow(2013, 10, 15)]
        [DataRow(2014, 10, 6)]
        [DataRow(2015, 9, 25)]
        [DataRow(2016, 9, 12)]
        [DataRow(2017, 9, 1)]
        [DataRow(2018, 8, 21)]
        [DataRow(2019, 8, 12)]
        [DataRow(2020, 7, 31)]
        [DataRow(2021, 7, 20)]
        [DataRow(2022, 7, 9)]
        [DataRow(2023, 6, 28)]
        [DataRow(2024, 6, 17)]
        [DataRow(2025, 6, 6)]
        [DataRow(2026, 5, 27)]
        public void TestEidAlAdha(int year, int month, int day)
        {
            this.AssertObservedDate(year, "FEASTOFSACRIFICE-01", year, month, day);
        }

        [TestMethod]
        [DataRow(1966, true)]
        [DataRow(1977, true)]
        [DataRow(1978, true)]
        [DataRow(1980, true)]
        [DataRow(1983, true)]
        [DataRow(1986, true)]
        [DataRow(1988, true)]
        [DataRow(1994, true)]
        [DataRow(2001, false)] //from noon only, proclamation no. 106
        [DataRow(2002, true)]
        [DataRow(2003, false)] //public sector only, proclamation no. 374
        [DataRow(2005, true)]
        [DataRow(2011, true)]
        [DataRow(2016, true)]
        [DataRow(2017, true)]
        [DataRow(2022, true)]
        [DataRow(2024, false)]
        [DataRow(2025, true)]
        [DataRow(2026, false)]
        [DataRow(2027, false)]
        public void TestAllSaintsDayEve(int year, bool isHoliday)
        {
            Assert.AreEqual(isHoliday, HolidaySystem.IsPublicHoliday(new DateTime(year, 10, 31), CountryCode.PH));
        }

        [TestMethod]
        [DataRow(1979, true)]
        [DataRow(1981, true)]
        [DataRow(1991, true)]
        [DataRow(1992, true)]
        [DataRow(1993, true)]
        [DataRow(1996, true)]
        [DataRow(1998, true)]
        [DataRow(1999, true)]
        [DataRow(2000, true)]
        [DataRow(2001, true)]
        [DataRow(2002, true)]
        [DataRow(2007, true)]
        [DataRow(2008, false)]
        [DataRow(2009, true)]
        [DataRow(2012, true)]
        [DataRow(2013, true)]
        [DataRow(2018, true)]
        [DataRow(2019, true)]
        [DataRow(2020, true)]
        [DataRow(2021, false)] //special working day, proclamation no. 1107
        [DataRow(2022, false)] //special working day, proclamation no. 1236
        [DataRow(2023, true)]
        [DataRow(2024, true)]
        [DataRow(2025, false)]
        [DataRow(2026, true)]
        [DataRow(2027, true)]
        public void TestAllSoulsDay(int year, bool isHoliday)
        {
            Assert.AreEqual(isHoliday, HolidaySystem.IsPublicHoliday(new DateTime(year, 11, 2), CountryCode.PH));
        }

        [TestMethod]
        public void TestIglesiaNiCristoAnniversary2025()
        {
            this.AssertObservedDate(2025, "IGLESIANICRISTOANNIVERSARY-01", 2025, 7, 27);
            this.AssertNoHoliday(2026, "IGLESIANICRISTOANNIVERSARY-01");
        }

        [TestMethod]
        public void TestPublicHolidays2026()
        {
            var publicHolidays = HolidaySystem.GetHolidays(2026, CountryCode.PH)
                .Select(o => o.Date)
                .OrderBy(o => o)
                .ToArray();

            //proclamation no. 1006, 1189 and 1264
            var expected = new[]
            {
                new DateTime(2026, 1, 1),
                new DateTime(2026, 2, 17),
                new DateTime(2026, 3, 20),
                new DateTime(2026, 4, 2),
                new DateTime(2026, 4, 3),
                new DateTime(2026, 4, 4),
                new DateTime(2026, 4, 9),
                new DateTime(2026, 5, 1),
                new DateTime(2026, 5, 27),
                new DateTime(2026, 6, 12),
                new DateTime(2026, 8, 21),
                new DateTime(2026, 8, 31),
                new DateTime(2026, 11, 1),
                new DateTime(2026, 11, 2),
                new DateTime(2026, 11, 30),
                new DateTime(2026, 12, 8),
                new DateTime(2026, 12, 24),
                new DateTime(2026, 12, 25),
                new DateTime(2026, 12, 30),
                new DateTime(2026, 12, 31),
            };

            CollectionAssert.AreEqual(expected, publicHolidays);
        }
    }
}
