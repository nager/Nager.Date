using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nager.Date.Extensions;
using System;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    /// <summary>
    /// Expected dates are taken from the list of public holidays (munkaszüneti nap) in the Hungarian
    /// Labour Code, Mt. 102. § (1) (2012. évi I. törvény, https://njt.jog.gov.hu/jogszabaly/2012-1-00-00):
    /// "január 1., március 15., nagypéntek, húsvéthétfő, május 1., pünkösdhétfő, augusztus 20.,
    /// október 23., november 1. és december 24–26."
    /// December 24 was added by 2026. évi LXXII. törvény (in force 2026-11-14,
    /// https://njt.jog.gov.hu/jogszabaly/2026-72-00-00), Good Friday in 2017.
    /// </summary>
    [TestClass]
    public class HungaryTest() : BaseTest(CountryCode.HU)
    {
        #region Fixed public holidays

        [TestMethod]
        [DataRow(2017, 2017, 1, 1)]
        [DataRow(2018, 2018, 1, 1)]
        [DataRow(2019, 2019, 1, 1)]
        [DataRow(2020, 2020, 1, 1)]
        [DataRow(2021, 2021, 1, 1)]
        [DataRow(2022, 2022, 1, 1)]
        [DataRow(2023, 2023, 1, 1)]
        [DataRow(2024, 2024, 1, 1)]
        [DataRow(2025, 2025, 1, 1)]
        [DataRow(2026, 2026, 1, 1)]
        [DataRow(2027, 2027, 1, 1)]
        [DataRow(2028, 2028, 1, 1)]
        [DataRow(2029, 2029, 1, 1)]
        [DataRow(2030, 2030, 1, 1)]
        [DataRow(2031, 2031, 1, 1)]
        [DataRow(2032, 2032, 1, 1)]
        [DataRow(2033, 2033, 1, 1)]
        [DataRow(2034, 2034, 1, 1)]
        public void TestNewYearsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NEWYEARSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2017, 2017, 3, 15)]
        [DataRow(2018, 2018, 3, 15)]
        [DataRow(2019, 2019, 3, 15)]
        [DataRow(2020, 2020, 3, 15)]
        [DataRow(2021, 2021, 3, 15)]
        [DataRow(2022, 2022, 3, 15)]
        [DataRow(2023, 2023, 3, 15)]
        [DataRow(2024, 2024, 3, 15)]
        [DataRow(2025, 2025, 3, 15)]
        [DataRow(2026, 2026, 3, 15)]
        [DataRow(2027, 2027, 3, 15)]
        [DataRow(2028, 2028, 3, 15)]
        [DataRow(2029, 2029, 3, 15)]
        [DataRow(2030, 2030, 3, 15)]
        [DataRow(2031, 2031, 3, 15)]
        [DataRow(2032, 2032, 3, 15)]
        [DataRow(2033, 2033, 3, 15)]
        [DataRow(2034, 2034, 3, 15)]
        public void Test1848RevolutionMemorialDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "1848REVOLUTIONMEMORIALDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2017, 2017, 5, 1)]
        [DataRow(2018, 2018, 5, 1)]
        [DataRow(2019, 2019, 5, 1)]
        [DataRow(2020, 2020, 5, 1)]
        [DataRow(2021, 2021, 5, 1)]
        [DataRow(2022, 2022, 5, 1)]
        [DataRow(2023, 2023, 5, 1)]
        [DataRow(2024, 2024, 5, 1)]
        [DataRow(2025, 2025, 5, 1)]
        [DataRow(2026, 2026, 5, 1)]
        [DataRow(2027, 2027, 5, 1)]
        [DataRow(2028, 2028, 5, 1)]
        [DataRow(2029, 2029, 5, 1)]
        [DataRow(2030, 2030, 5, 1)]
        [DataRow(2031, 2031, 5, 1)]
        [DataRow(2032, 2032, 5, 1)]
        [DataRow(2033, 2033, 5, 1)]
        [DataRow(2034, 2034, 5, 1)]
        public void TestLabourDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LABOURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2017, 2017, 8, 20)]
        [DataRow(2018, 2018, 8, 20)]
        [DataRow(2019, 2019, 8, 20)]
        [DataRow(2020, 2020, 8, 20)]
        [DataRow(2021, 2021, 8, 20)]
        [DataRow(2022, 2022, 8, 20)]
        [DataRow(2023, 2023, 8, 20)]
        [DataRow(2024, 2024, 8, 20)]
        [DataRow(2025, 2025, 8, 20)]
        [DataRow(2026, 2026, 8, 20)]
        [DataRow(2027, 2027, 8, 20)]
        [DataRow(2028, 2028, 8, 20)]
        [DataRow(2029, 2029, 8, 20)]
        [DataRow(2030, 2030, 8, 20)]
        [DataRow(2031, 2031, 8, 20)]
        [DataRow(2032, 2032, 8, 20)]
        [DataRow(2033, 2033, 8, 20)]
        [DataRow(2034, 2034, 8, 20)]
        public void TestStateFoundationDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "STATEFOUNDATIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2017, 2017, 10, 23)]
        [DataRow(2018, 2018, 10, 23)]
        [DataRow(2019, 2019, 10, 23)]
        [DataRow(2020, 2020, 10, 23)]
        [DataRow(2021, 2021, 10, 23)]
        [DataRow(2022, 2022, 10, 23)]
        [DataRow(2023, 2023, 10, 23)]
        [DataRow(2024, 2024, 10, 23)]
        [DataRow(2025, 2025, 10, 23)]
        [DataRow(2026, 2026, 10, 23)]
        [DataRow(2027, 2027, 10, 23)]
        [DataRow(2028, 2028, 10, 23)]
        [DataRow(2029, 2029, 10, 23)]
        [DataRow(2030, 2030, 10, 23)]
        [DataRow(2031, 2031, 10, 23)]
        [DataRow(2032, 2032, 10, 23)]
        [DataRow(2033, 2033, 10, 23)]
        [DataRow(2034, 2034, 10, 23)]
        public void Test1956RevolutionMemorialDay(int year, int observedYear, int month, int day)
        {
            //Full Id with country prefix, REVOLUTIONMEMORIALDAY-01 is also the suffix of 1848REVOLUTIONMEMORIALDAY-01
            this.AssertObservedDate(year, "HU-REVOLUTIONMEMORIALDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2017, 2017, 11, 1)]
        [DataRow(2018, 2018, 11, 1)]
        [DataRow(2019, 2019, 11, 1)]
        [DataRow(2020, 2020, 11, 1)]
        [DataRow(2021, 2021, 11, 1)]
        [DataRow(2022, 2022, 11, 1)]
        [DataRow(2023, 2023, 11, 1)]
        [DataRow(2024, 2024, 11, 1)]
        [DataRow(2025, 2025, 11, 1)]
        [DataRow(2026, 2026, 11, 1)]
        [DataRow(2027, 2027, 11, 1)]
        [DataRow(2028, 2028, 11, 1)]
        [DataRow(2029, 2029, 11, 1)]
        [DataRow(2030, 2030, 11, 1)]
        [DataRow(2031, 2031, 11, 1)]
        [DataRow(2032, 2032, 11, 1)]
        [DataRow(2033, 2033, 11, 1)]
        [DataRow(2034, 2034, 11, 1)]
        public void TestAllSaintsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ALLSAINTSDAY-01", observedYear, month, day);
        }

        [TestMethod]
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
            //Public holiday since 2026 (2026. évi LXXII. törvény)
            this.AssertObservedDate(year, "CHRISTMASEVE-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2017, 2017, 12, 25)]
        [DataRow(2018, 2018, 12, 25)]
        [DataRow(2019, 2019, 12, 25)]
        [DataRow(2020, 2020, 12, 25)]
        [DataRow(2021, 2021, 12, 25)]
        [DataRow(2022, 2022, 12, 25)]
        [DataRow(2023, 2023, 12, 25)]
        [DataRow(2024, 2024, 12, 25)]
        [DataRow(2025, 2025, 12, 25)]
        [DataRow(2026, 2026, 12, 25)]
        [DataRow(2027, 2027, 12, 25)]
        [DataRow(2028, 2028, 12, 25)]
        [DataRow(2029, 2029, 12, 25)]
        [DataRow(2030, 2030, 12, 25)]
        [DataRow(2031, 2031, 12, 25)]
        [DataRow(2032, 2032, 12, 25)]
        [DataRow(2033, 2033, 12, 25)]
        [DataRow(2034, 2034, 12, 25)]
        public void TestChristmasDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHRISTMASDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2017, 2017, 12, 26)]
        [DataRow(2018, 2018, 12, 26)]
        [DataRow(2019, 2019, 12, 26)]
        [DataRow(2020, 2020, 12, 26)]
        [DataRow(2021, 2021, 12, 26)]
        [DataRow(2022, 2022, 12, 26)]
        [DataRow(2023, 2023, 12, 26)]
        [DataRow(2024, 2024, 12, 26)]
        [DataRow(2025, 2025, 12, 26)]
        [DataRow(2026, 2026, 12, 26)]
        [DataRow(2027, 2027, 12, 26)]
        [DataRow(2028, 2028, 12, 26)]
        [DataRow(2029, 2029, 12, 26)]
        [DataRow(2030, 2030, 12, 26)]
        [DataRow(2031, 2031, 12, 26)]
        [DataRow(2032, 2032, 12, 26)]
        [DataRow(2033, 2033, 12, 26)]
        [DataRow(2034, 2034, 12, 26)]
        public void TestStStephensDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "STSTEPHENSDAY-01", observedYear, month, day);
        }

        #endregion

        #region Movable public holidays

        [TestMethod]
        [DataRow(2017, 2017, 4, 14)]
        [DataRow(2018, 2018, 3, 30)]
        [DataRow(2019, 2019, 4, 19)]
        [DataRow(2020, 2020, 4, 10)]
        [DataRow(2021, 2021, 4, 2)]
        [DataRow(2022, 2022, 4, 15)]
        [DataRow(2023, 2023, 4, 7)]
        [DataRow(2024, 2024, 3, 29)]
        [DataRow(2025, 2025, 4, 18)]
        [DataRow(2026, 2026, 4, 3)]
        [DataRow(2027, 2027, 3, 26)]
        [DataRow(2028, 2028, 4, 14)]
        [DataRow(2029, 2029, 3, 30)]
        [DataRow(2030, 2030, 4, 19)]
        [DataRow(2031, 2031, 4, 11)]
        [DataRow(2032, 2032, 3, 26)]
        [DataRow(2033, 2033, 4, 15)]
        [DataRow(2034, 2034, 4, 7)]
        public void TestGoodFriday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CGOODFRIDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2017, 2017, 4, 17)]
        [DataRow(2018, 2018, 4, 2)]
        [DataRow(2019, 2019, 4, 22)]
        [DataRow(2020, 2020, 4, 13)]
        [DataRow(2021, 2021, 4, 5)]
        [DataRow(2022, 2022, 4, 18)]
        [DataRow(2023, 2023, 4, 10)]
        [DataRow(2024, 2024, 4, 1)]
        [DataRow(2025, 2025, 4, 21)]
        [DataRow(2026, 2026, 4, 6)]
        [DataRow(2027, 2027, 3, 29)]
        [DataRow(2028, 2028, 4, 17)]
        [DataRow(2029, 2029, 4, 2)]
        [DataRow(2030, 2030, 4, 22)]
        [DataRow(2031, 2031, 4, 14)]
        [DataRow(2032, 2032, 3, 29)]
        [DataRow(2033, 2033, 4, 18)]
        [DataRow(2034, 2034, 4, 10)]
        public void TestEasterMonday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CEASTERMONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2017, 2017, 6, 5)]
        [DataRow(2018, 2018, 5, 21)]
        [DataRow(2019, 2019, 6, 10)]
        [DataRow(2020, 2020, 6, 1)]
        [DataRow(2021, 2021, 5, 24)]
        [DataRow(2022, 2022, 6, 6)]
        [DataRow(2023, 2023, 5, 29)]
        [DataRow(2024, 2024, 5, 20)]
        [DataRow(2025, 2025, 6, 9)]
        [DataRow(2026, 2026, 5, 25)]
        [DataRow(2027, 2027, 5, 17)]
        [DataRow(2028, 2028, 6, 5)]
        [DataRow(2029, 2029, 5, 21)]
        [DataRow(2030, 2030, 6, 10)]
        [DataRow(2031, 2031, 6, 2)]
        [DataRow(2032, 2032, 5, 17)]
        [DataRow(2033, 2033, 6, 6)]
        [DataRow(2034, 2034, 5, 29)]
        public void TestWhitMonday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CWHITMONDAY-01", observedYear, month, day);
        }

        #endregion

        #region Not a public holiday

        [TestMethod]
        [DataRow(2010)]
        [DataRow(2016)]
        public void TestGoodFridayBefore2017(int year)
        {
            //Nagypéntek is a public holiday since 2017
            this.AssertNoHoliday(year, "CGOODFRIDAY-01");
        }

        [TestMethod]
        [DataRow(2017)]
        [DataRow(2024)]
        [DataRow(2025)]
        public void TestChristmasEveBefore2026(int year)
        {
            //Until 2025 December 24 was only a bridge rest day that had to be worked off
            this.AssertNoHoliday(year, "CHRISTMASEVE-01");
        }

        #endregion

        #region Public holidays per year

        [TestMethod]
        [DataRow(2017, 13)]
        [DataRow(2025, 13)]
        [DataRow(2026, 14)]
        [DataRow(2034, 14)]
        public void TestPublicHolidayCount(int year, int expectedCount)
        {
            //Mt. 102. § (1): 11 holidays until 2025, 12 since 2026 (December 24),
            //plus Easter Sunday and Whit Sunday, which are not listed in Mt. 102. § (1)
            var publicHolidays = HolidaySystem.GetHolidays(year, CountryCode.HU)
                .Where(o => o.HolidayTypes.HasFlag(Models.HolidayTypes.Public))
                .ToArray();

            Assert.HasCount(expectedCount, publicHolidays);
        }

        #endregion

        [TestMethod]
        [DataRow(2018, 10, 8, false)]
        [DataRow(2018, 10, 9, false)]
        [DataRow(2018, 10, 10, false)]
        [DataRow(2018, 10, 11, false)]
        [DataRow(2018, 10, 12, false)]
        [DataRow(2018, 10, 13, true)]
        [DataRow(2018, 10, 14, true)]
        public void ChecksThatUniversalWeekendIsUsed(int year, int month, int day, bool expectedIsWeekend)
        {
            var date = new DateTime(year, month, day);
            var isWeekend = date.IsWeekend(CountryCode.HU);
            Assert.AreEqual(expectedIsWeekend, isWeekend);
        }
    }
}
