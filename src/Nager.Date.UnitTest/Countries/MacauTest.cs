using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nager.Date.Models;
using System;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    /// <summary>
    /// General public holidays for Macau are defined by Administrative Regulation No. 4/1999
    /// (the 2000 calendar) and Executive Order No. 60/2000 (from 2001 onward):
    /// https://www.bo.dsaj.gov.mo/cn/bo/a/link/18347
    /// https://www.bo.dsaj.gov.mo/cn/bo/a/link/19044
    /// Executive Order No. 32/2015 added one additional public holiday on 3 September 2015:
    /// https://www.bo.dsaj.gov.mo/cn/bo/a/link/36341
    /// Dates are cross-checked against the Macao SAR annual holiday pages, for example:
    /// https://www.gov.mo/en/public-holidays/year-2027/
    /// Compensatory rest days granted only to public administration employees are not general
    /// public holidays and are deliberately not included.
    /// </summary>
    [TestClass]
    public class MacauTest() : BaseTest(CountryCode.MO)
    {
        [TestMethod]
        public void TestOfficialPublicHolidays2027()
        {
            var expected = new[]
            {
                ("MO-NEWYEARSDAY-01", new DateTime(2027, 1, 1), "New Year's Day", "元旦"),
                ("MO-LUNARNEWYEAR-01", new DateTime(2027, 2, 6), "Lunar New Year", "農曆正月初一"),
                ("MO-LUNARNEWYEAR-02", new DateTime(2027, 2, 7), "Second day of Lunar New Year", "農曆正月初二"),
                ("MO-LUNARNEWYEAR-03", new DateTime(2027, 2, 8), "Third day of Lunar New Year", "農曆正月初三"),
                ("MO-CGOODFRIDAY-01", new DateTime(2027, 3, 26), "Good Friday", "耶穌受難日"),
                ("MO-CHOLYSATURDAY-01", new DateTime(2027, 3, 27), "Holy Saturday", "復活節前日"),
                ("MO-CHINGMINGFESTIVAL-01", new DateTime(2027, 4, 5), "Ching Ming Festival", "清明節"),
                ("MO-LABOURDAY-01", new DateTime(2027, 5, 1), "Labour Day", "勞動節"),
                ("MO-BUDDHASBIRTHDAY-01", new DateTime(2027, 5, 13), "Buddha's Birthday", "佛誕節"),
                ("MO-DRAGONBOATFESTIVAL-01", new DateTime(2027, 6, 9), "Dragon Boat Festival", "端午節"),
                ("MO-DAYAFTERMIDAUTUMNFESTIVAL-01", new DateTime(2027, 9, 16), "Day following the Mid-Autumn Festival", "中秋節翌日"),
                ("MO-NATIONALDAY-01", new DateTime(2027, 10, 1), "National Day", "中華人民共和國國慶日"),
                ("MO-NATIONALDAY-02", new DateTime(2027, 10, 2), "Day following National Day", "中華人民共和國國慶日翌日"),
                ("MO-CHUNGYEUNGFESTIVAL-01", new DateTime(2027, 10, 8), "Chung Yeung Festival", "重陽節"),
                ("MO-ALLSOULSDAY-01", new DateTime(2027, 11, 2), "All Souls' Day", "追思節"),
                ("MO-IMMACULATECONCEPTION-01", new DateTime(2027, 12, 8), "Feast of the Immaculate Conception", "聖母無原罪瞻禮"),
                ("MO-MACAOSARESTABLISHMENTDAY-01", new DateTime(2027, 12, 20), "Macao Special Administrative Region Establishment Day", "澳門特別行政區成立紀念日"),
                ("MO-WINTERSOLSTICE-01", new DateTime(2027, 12, 22), "Winter Solstice", "冬至"),
                ("MO-CHRISTMASEVE-01", new DateTime(2027, 12, 24), "Christmas Eve", "聖誕節前日"),
                ("MO-CHRISTMASDAY-01", new DateTime(2027, 12, 25), "Christmas Day", "聖誕節"),
            };

            var actual = HolidaySystem.GetHolidays(2027, CountryCode.MO)
                .Select(holiday => (holiday.Id, holiday.Date, holiday.EnglishName, holiday.LocalName))
                .ToArray();

            CollectionAssert.AreEqual(expected, actual);
        }

        [TestMethod]
        [DataRow(2000, 2, 5)]
        [DataRow(2024, 2, 10)]
        [DataRow(2025, 1, 29)]
        [DataRow(2026, 2, 17)]
        [DataRow(2027, 2, 6)]
        public void TestLunarNewYear(int year, int month, int day)
        {
            var holiday = HolidaySystem.GetHolidays(year, CountryCode.MO)
                .Single(o => o.Id == "MO-LUNARNEWYEAR-01");

            Assert.AreEqual(new DateTime(year, month, day), holiday.Date);
        }

        [TestMethod]
        [DataRow(2000, 5, 11)]
        [DataRow(2024, 5, 15)]
        [DataRow(2025, 5, 5)]
        [DataRow(2026, 5, 24)]
        [DataRow(2027, 5, 13)]
        public void TestBuddhasBirthday(int year, int month, int day)
        {
            var holiday = HolidaySystem.GetHolidays(year, CountryCode.MO)
                .Single(o => o.Id == "MO-BUDDHASBIRTHDAY-01");

            Assert.AreEqual(new DateTime(year, month, day), holiday.Date);
        }

        [TestMethod]
        [DataRow(2000, 6, 6)]
        [DataRow(2024, 6, 10)]
        [DataRow(2025, 5, 31)]
        [DataRow(2026, 6, 19)]
        [DataRow(2027, 6, 9)]
        public void TestDragonBoatFestival(int year, int month, int day)
        {
            var holiday = HolidaySystem.GetHolidays(year, CountryCode.MO)
                .Single(o => o.Id == "MO-DRAGONBOATFESTIVAL-01");

            Assert.AreEqual(new DateTime(year, month, day), holiday.Date);
        }

        [TestMethod]
        [DataRow(2000, 9, 13)]
        [DataRow(2012, 10, 1)]
        [DataRow(2024, 9, 18)]
        [DataRow(2025, 10, 7)]
        [DataRow(2026, 9, 26)]
        [DataRow(2027, 9, 16)]
        public void TestDayFollowingMidAutumnFestival(int year, int month, int day)
        {
            var holiday = HolidaySystem.GetHolidays(year, CountryCode.MO)
                .Single(o => o.Id == "MO-DAYAFTERMIDAUTUMNFESTIVAL-01");

            Assert.AreEqual(new DateTime(year, month, day), holiday.Date);
        }

        [TestMethod]
        [DataRow(2000, 10, 6)]
        [DataRow(2024, 10, 11)]
        [DataRow(2025, 10, 29)]
        [DataRow(2026, 10, 18)]
        [DataRow(2027, 10, 8)]
        public void TestChungYeungFestival(int year, int month, int day)
        {
            var holiday = HolidaySystem.GetHolidays(year, CountryCode.MO)
                .Single(o => o.Id == "MO-CHUNGYEUNGFESTIVAL-01");

            Assert.AreEqual(new DateTime(year, month, day), holiday.Date);
        }

        [TestMethod]
        [DataRow(2000, 4, 21, 4, 22)]
        [DataRow(2024, 3, 29, 3, 30)]
        [DataRow(2025, 4, 18, 4, 19)]
        [DataRow(2026, 4, 3, 4, 4)]
        [DataRow(2027, 3, 26, 3, 27)]
        public void TestEasterHolidays(int year, int goodFridayMonth, int goodFridayDay, int holySaturdayMonth, int holySaturdayDay)
        {
            var holidays = HolidaySystem.GetHolidays(year, CountryCode.MO);

            var goodFriday = holidays.Single(o => o.Id == "MO-CGOODFRIDAY-01");
            var holySaturday = holidays.Single(o => o.Id == "MO-CHOLYSATURDAY-01");

            Assert.AreEqual(new DateTime(year, goodFridayMonth, goodFridayDay), goodFriday.Date);
            Assert.AreEqual(new DateTime(year, holySaturdayMonth, holySaturdayDay), holySaturday.Date);
        }

        [TestMethod]
        [DataRow(2000, 4, 4)]
        [DataRow(2001, 4, 5)]
        [DataRow(2021, 4, 4)]
        [DataRow(2024, 4, 4)]
        [DataRow(2025, 4, 4)]
        [DataRow(2026, 4, 5)]
        [DataRow(2027, 4, 5)]
        public void TestChingMingFestival(int year, int month, int day)
        {
            var holiday = HolidaySystem.GetHolidays(year, CountryCode.MO)
                .Single(o => o.Id == "MO-CHINGMINGFESTIVAL-01");

            Assert.AreEqual(new DateTime(year, month, day), holiday.Date);
        }

        [TestMethod]
        [DataRow(2000, 12, 21)]
        [DataRow(2001, 12, 22)]
        [DataRow(2021, 12, 21)]
        [DataRow(2024, 12, 21)]
        [DataRow(2025, 12, 21)]
        [DataRow(2026, 12, 22)]
        [DataRow(2027, 12, 22)]
        [DataRow(2100, 12, 22)]
        public void TestWinterSolstice(int year, int month, int day)
        {
            var holiday = HolidaySystem.GetHolidays(year, CountryCode.MO)
                .Single(o => o.Id == "MO-WINTERSOLSTICE-01");

            Assert.AreEqual(new DateTime(year, month, day), holiday.Date);
        }

        [TestMethod]
        public void TestOneOffHoliday2015()
        {
            var holidays = HolidaySystem.GetHolidays(2015, CountryCode.MO);
            var holiday = holidays.Single(o => o.Id == "MO-SPECIALHOLIDAY-01");

            Assert.HasCount(21, holidays);
            Assert.AreEqual(new DateTime(2015, 9, 3), holiday.Date);
            Assert.AreEqual("70th Anniversary of the Victory of the Chinese People's War of Resistance against Japanese Aggression and the World Anti-Fascist War", holiday.EnglishName);
            Assert.AreEqual("中國人民抗日戰爭暨世界反法西斯戰爭勝利七十周年紀念日", holiday.LocalName);
            Assert.AreEqual(HolidayTypes.Public, holiday.HolidayTypes);
            this.AssertNoHoliday(2014, "SPECIALHOLIDAY-01");
            this.AssertNoHoliday(2016, "SPECIALHOLIDAY-01");
        }

        [TestMethod]
        public void TestHolidayCountFrom2000Through2100()
        {
            for (var year = 2000; year <= 2100; year++)
            {
                var holidays = HolidaySystem.GetHolidays(year, CountryCode.MO);
                Assert.HasCount(year == 2015 ? 21 : 20, holidays, $"Unexpected holiday count for {year}");
            }
        }

        [TestMethod]
        public void TestNoPublicHolidaysOutsideSupportedRange()
        {
            Assert.HasCount(0, HolidaySystem.GetHolidays(1999, CountryCode.MO));
            Assert.HasCount(0, HolidaySystem.GetHolidays(2101, CountryCode.MO));
        }

        [TestMethod]
        public void TestGeneralPublicHolidaysAreNotShifted()
        {
            var holidays = HolidaySystem.GetHolidays(2027, CountryCode.MO);

            Assert.IsTrue(holidays.All(o => o.ObservedDate == o.Date));
            Assert.IsTrue(holidays.All(o => o.HolidayTypes == HolidayTypes.Public));
        }

        [TestMethod]
        [DataRow(2012, 10, 1, "MO-NATIONALDAY-01", "MO-DAYAFTERMIDAUTUMNFESTIVAL-01")]
        [DataRow(2014, 10, 2, "MO-NATIONALDAY-02", "MO-CHUNGYEUNGFESTIVAL-01")]
        [DataRow(2020, 10, 2, "MO-NATIONALDAY-02", "MO-DAYAFTERMIDAUTUMNFESTIVAL-01")]
        public void TestOverlappingPublicHolidaysAreBothKept(
            int year,
            int month,
            int day,
            string firstExpectedId,
            string secondExpectedId)
        {
            var holidayIds = HolidaySystem.GetHolidays(year, CountryCode.MO)
                .Where(o => o.Date == new DateTime(year, month, day))
                .Select(o => o.Id)
                .ToArray();

            CollectionAssert.AreEquivalent(new[] { firstExpectedId, secondExpectedId }, holidayIds);
        }

        [TestMethod]
        [DataRow(2008, 12, 22)]
        [DataRow(2012, 10, 3)]
        [DataRow(2012, 12, 31)]
        [DataRow(2014, 10, 3)]
        [DataRow(2020, 10, 5)]
        [DataRow(2026, 4, 6)]
        [DataRow(2027, 2, 9)]
        public void TestPublicEmployeeRestDaysAreNotPublicHolidays(int year, int month, int day)
        {
            Assert.DoesNotContain(
                holiday => holiday.Date == new DateTime(year, month, day),
                HolidaySystem.GetHolidays(year, CountryCode.MO));
        }
    }
}
