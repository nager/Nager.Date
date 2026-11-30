using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nager.Date.Extensions;
using System;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    /// <summary>
    /// Expected dates are taken from the Holidays (Public General) Act, Schedule
    /// (https://www.mlss.gov.jm/wp-content/uploads/2017/11/The-Holidays-Public-General-Act.pdf),
    /// the public holiday calendar of the Jamaica Information Service
    /// (https://jis.gov.jm/calendar/category/public-holidays/, years 2013-2022)
    /// and the yearly notices of the Ministry of Labour and Social Security published by JIS.
    /// </summary>
    [TestClass]
    public class JamaicaTest() : BaseTest(CountryCode.JM)
    {
        #region Public holidays with a weekend rule

        [TestMethod]
        [DataRow(2012, 2012, 1, 2)] //Sunday, observed on Monday (JIS 2011)
        [DataRow(2013, 2013, 1, 1)]
        [DataRow(2014, 2014, 1, 1)]
        [DataRow(2015, 2015, 1, 1)]
        [DataRow(2016, 2016, 1, 1)]
        [DataRow(2017, 2017, 1, 2)] //Sunday, observed on Monday (JIS 2017)
        [DataRow(2018, 2018, 1, 1)]
        [DataRow(2020, 2020, 1, 1)]
        [DataRow(2022, 2022, 1, 1)] //Saturday, no substitute day
        [DataRow(2023, 2023, 1, 2)] //Sunday, observed on Monday
        [DataRow(2034, 2034, 1, 2)] //Sunday, observed on Monday
        public void TestNewYearsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NEWYEARSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2013, 2013, 5, 23)]
        [DataRow(2014, 2014, 5, 23)]
        [DataRow(2015, 2015, 5, 25)] //Saturday, observed on Monday
        [DataRow(2016, 2016, 5, 23)]
        [DataRow(2017, 2017, 5, 23)]
        [DataRow(2018, 2018, 5, 23)]
        [DataRow(2019, 2019, 5, 23)]
        [DataRow(2020, 2020, 5, 25)] //Saturday, observed on Monday (JIS 2020)
        [DataRow(2021, 2021, 5, 24)] //Sunday, observed on Monday
        [DataRow(2022, 2022, 5, 23)]
        [DataRow(2025, 2025, 5, 23)]
        [DataRow(2026, 2026, 5, 25)] //Saturday, observed on Monday (JIS 2026)
        [DataRow(2027, 2027, 5, 24)] //Sunday, observed on Monday
        public void TestLabourDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LABOURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1999, 1999, 8, 2)] //Sunday, observed on Monday (L.N. 19/1998)
        [DataRow(2010, 2010, 8, 2)] //Sunday, observed on Monday (JIS 2010)
        [DataRow(2013, 2013, 8, 1)]
        [DataRow(2014, 2014, 8, 1)]
        [DataRow(2015, 2015, 8, 1)] //Saturday, no substitute day
        [DataRow(2016, 2016, 8, 1)]
        [DataRow(2017, 2017, 8, 1)]
        [DataRow(2018, 2018, 8, 1)]
        [DataRow(2019, 2019, 8, 1)]
        [DataRow(2020, 2020, 8, 1)] //Saturday, no substitute day (MLSS 2020)
        [DataRow(2021, 2021, 8, 2)] //Sunday, observed on Monday
        [DataRow(2022, 2022, 8, 1)]
        [DataRow(2027, 2027, 8, 2)] //Sunday, observed on Monday
        public void TestEmancipationDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "EMANCIPATIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2010, 2010, 8, 6)] //JIS 2010
        [DataRow(2013, 2013, 8, 6)]
        [DataRow(2014, 2014, 8, 6)]
        [DataRow(2015, 2015, 8, 6)]
        [DataRow(2016, 2016, 8, 6)] //Saturday, no substitute day
        [DataRow(2017, 2017, 8, 7)] //Sunday, observed on Monday (JIS 2017)
        [DataRow(2018, 2018, 8, 6)]
        [DataRow(2019, 2019, 8, 6)]
        [DataRow(2020, 2020, 8, 6)] //MLSS 2020
        [DataRow(2021, 2021, 8, 6)]
        [DataRow(2022, 2022, 8, 6)] //Saturday, no substitute day (JIS 2022)
        [DataRow(2023, 2023, 8, 7)] //Sunday, observed on Monday
        [DataRow(2028, 2028, 8, 7)] //Sunday, observed on Monday
        public void TestIndependenceDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INDEPENDENCEDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2011, 2011, 12, 26)] //Sunday, observed on Monday (JIS 2011)
        [DataRow(2013, 2013, 12, 25)]
        [DataRow(2014, 2014, 12, 25)]
        [DataRow(2015, 2015, 12, 25)]
        [DataRow(2016, 2016, 12, 26)] //Sunday, observed on Monday
        [DataRow(2017, 2017, 12, 25)]
        [DataRow(2018, 2018, 12, 25)]
        [DataRow(2019, 2019, 12, 25)]
        [DataRow(2020, 2020, 12, 25)]
        [DataRow(2021, 2021, 12, 25)] //Saturday, no substitute day
        [DataRow(2022, 2022, 12, 26)] //Sunday, observed on Monday (JIS 2022)
        [DataRow(2033, 2033, 12, 26)] //Sunday, observed on Monday
        public void TestChristmasDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHRISTMASDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2010, 2010, 12, 27)] //Sunday, Monday appointed under section 7 of the Act (JIS 2010)
        [DataRow(2011, 2011, 12, 27)] //Christmas Day on a Sunday, observed on Tuesday (JIS 2011)
        [DataRow(2013, 2013, 12, 26)]
        [DataRow(2014, 2014, 12, 26)]
        [DataRow(2015, 2015, 12, 26)] //Saturday, no substitute day (JIS 2015)
        [DataRow(2016, 2016, 12, 27)] //Christmas Day on a Sunday, observed on Tuesday
        [DataRow(2017, 2017, 12, 26)]
        [DataRow(2018, 2018, 12, 26)]
        [DataRow(2019, 2019, 12, 26)]
        [DataRow(2020, 2020, 12, 26)]
        [DataRow(2021, 2021, 12, 27)] //Sunday, Monday appointed under section 7 of the Act (JIS 2021)
        [DataRow(2022, 2022, 12, 27)] //Christmas Day on a Sunday, observed on Tuesday (JIS 2022)
        [DataRow(2033, 2033, 12, 27)] //Christmas Day on a Sunday, observed on Tuesday
        public void TestBoxingDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "STSTEPHENSDAY-01", observedYear, month, day);
        }

        #endregion

        #region National Heroes Day

        [TestMethod]
        [DataRow(1980, 1980, 10, 20)]
        [DataRow(1989, 1989, 10, 16)]
        [DataRow(2013, 2013, 10, 21)]
        [DataRow(2014, 2014, 10, 20)]
        [DataRow(2015, 2015, 10, 19)]
        [DataRow(2016, 2016, 10, 17)]
        [DataRow(2017, 2017, 10, 16)]
        [DataRow(2018, 2018, 10, 15)]
        [DataRow(2019, 2019, 10, 21)]
        [DataRow(2020, 2020, 10, 19)]
        [DataRow(2021, 2021, 10, 18)]
        [DataRow(2022, 2022, 10, 17)]
        [DataRow(2023, 2023, 10, 16)]
        [DataRow(2024, 2024, 10, 21)]
        [DataRow(2025, 2025, 10, 20)]
        [DataRow(2026, 2026, 10, 19)]
        [DataRow(2027, 2027, 10, 18)]
        public void TestNationalHeroesDay(int year, int observedYear, int month, int day)
        {
            //Third Monday in October (L.N. 329/1968)
            this.AssertObservedDate(year, "NATIONALHEROESDAY-01", observedYear, month, day);
        }

        #endregion

        #region Easter based public holidays

        [TestMethod]
        [DataRow(2013, 2013, 2, 13)]
        [DataRow(2014, 2014, 3, 5)]
        [DataRow(2015, 2015, 2, 18)]
        [DataRow(2016, 2016, 2, 10)]
        [DataRow(2017, 2017, 3, 1)]
        [DataRow(2018, 2018, 2, 14)]
        [DataRow(2020, 2020, 2, 26)]
        [DataRow(2022, 2022, 3, 2)]
        [DataRow(2026, 2026, 2, 18)]
        public void TestAshWednesday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ASHWEDNESDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2013, 2013, 3, 29)]
        [DataRow(2014, 2014, 4, 18)]
        [DataRow(2015, 2015, 4, 3)]
        [DataRow(2016, 2016, 3, 25)]
        [DataRow(2017, 2017, 4, 14)]
        [DataRow(2018, 2018, 3, 30)]
        [DataRow(2019, 2019, 4, 19)]
        [DataRow(2020, 2020, 4, 10)]
        [DataRow(2022, 2022, 4, 15)]
        [DataRow(2023, 2023, 4, 7)]
        [DataRow(2026, 2026, 4, 3)]
        public void TestGoodFriday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CGOODFRIDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2013, 2013, 4, 1)]
        [DataRow(2014, 2014, 4, 21)]
        [DataRow(2015, 2015, 4, 6)]
        [DataRow(2016, 2016, 3, 28)]
        [DataRow(2017, 2017, 4, 17)]
        [DataRow(2018, 2018, 4, 2)]
        [DataRow(2019, 2019, 4, 22)]
        [DataRow(2020, 2020, 4, 13)]
        [DataRow(2021, 2021, 4, 5)]
        [DataRow(2022, 2022, 4, 18)]
        [DataRow(2026, 2026, 4, 6)]
        public void TestEasterMonday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CEASTERMONDAY-01", observedYear, month, day);
        }

        #endregion

        #region Public holidays per year

        [TestMethod]
        [DataRow(2017)]
        [DataRow(2022)]
        [DataRow(2026)]
        public void TestNationwidePublicHolidayCount(int year)
        {
            //Ten public holidays per year (JIS 2017)
            var publicHolidays = HolidaySystem.GetHolidays(year, CountryCode.JM)
                .Where(o => o.HolidayTypes.HasFlag(Models.HolidayTypes.Public) && o.NationalHoliday)
                .ToArray();

            Assert.HasCount(10, publicHolidays);
        }

        #endregion

        [TestMethod]
        [DataRow(2026, 5, 18, false)]
        [DataRow(2026, 5, 19, false)]
        [DataRow(2026, 5, 20, false)]
        [DataRow(2026, 5, 21, false)]
        [DataRow(2026, 5, 22, false)]
        [DataRow(2026, 5, 23, true)]
        [DataRow(2026, 5, 24, true)]
        public void ChecksThatUniversalWeekendIsUsed(int year, int month, int day, bool expectedIsWeekend)
        {
            var date = new DateTime(year, month, day);
            var isWeekend = date.IsWeekend(CountryCode.JM);
            Assert.AreEqual(expectedIsWeekend, isWeekend);
        }
    }
}
