using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    /// <summary>
    /// Expected dates are taken from the calendar data of the Korea Astronomy and Space Science Institute (KASI):
    /// the yearly list of national holidays and public holidays including substitute holidays
    /// (https://astro.kasi.re.kr/life/post/calendarData, years 2022-2028) and the lunar calendar conversion
    /// (https://astro.kasi.re.kr/life/pageView/8, years 2006-2028) for Seollal, Buddha's Birthday and Chuseok.
    /// The substitute holiday for Buddha's Birthday 2023 was added after the KASI data was created, see
    /// https://www.korea.kr/news/policyNewsView.do?newsId=148914528 (Ministry of Personnel Management, 2 May 2023).
    /// Years in which the provider differs from these sources are not listed here.
    /// </summary>
    [TestClass]
    public class SouthKoreaTest() : BaseTest(CountryCode.KR)
    {
        #region Fixed public holidays

        [TestMethod]
        [DataRow(2022, 2022, 1, 1)]
        [DataRow(2023, 2023, 1, 1)]
        [DataRow(2024, 2024, 1, 1)]
        [DataRow(2025, 2025, 1, 1)]
        [DataRow(2026, 2026, 1, 1)]
        [DataRow(2027, 2027, 1, 1)]
        [DataRow(2028, 2028, 1, 1)]
        public void TestNewYearsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NEWYEARSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2022, 2022, 3, 1)]
        [DataRow(2023, 2023, 3, 1)]
        [DataRow(2024, 2024, 3, 1)]
        [DataRow(2025, 2025, 3, 3)] //Substitute holiday
        [DataRow(2026, 2026, 3, 2)] //Substitute holiday
        [DataRow(2027, 2027, 3, 1)]
        [DataRow(2028, 2028, 3, 1)]
        public void TestIndependenceMovementDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INDEPENDENCEMOVEMENTDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2027, 2027, 5, 3)] //Substitute holiday
        [DataRow(2028, 2028, 5, 1)]
        public void TestLabourDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LABOURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2022, 2022, 5, 5)]
        [DataRow(2023, 2023, 5, 5)]
        [DataRow(2024, 2024, 5, 6)] //Substitute holiday
        [DataRow(2025, 2025, 5, 5)]
        [DataRow(2026, 2026, 5, 5)]
        [DataRow(2027, 2027, 5, 5)]
        [DataRow(2028, 2028, 5, 5)]
        public void TestChildrensDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHILDRENSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2022, 2022, 6, 6)]
        [DataRow(2023, 2023, 6, 6)]
        [DataRow(2024, 2024, 6, 6)]
        [DataRow(2025, 2025, 6, 6)]
        [DataRow(2026, 2026, 6, 6)]
        [DataRow(2027, 2027, 6, 6)]
        [DataRow(2028, 2028, 6, 6)]
        public void TestMemorialDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "MEMORIALDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2027, 2027, 7, 19)] //Substitute holiday
        [DataRow(2028, 2028, 7, 17)]
        public void TestConstitutionDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CONSTITUTIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2022, 2022, 8, 15)]
        [DataRow(2023, 2023, 8, 15)]
        [DataRow(2024, 2024, 8, 15)]
        [DataRow(2025, 2025, 8, 15)]
        [DataRow(2026, 2026, 8, 17)] //Substitute holiday
        [DataRow(2027, 2027, 8, 16)] //Substitute holiday
        [DataRow(2028, 2028, 8, 15)]
        public void TestLiberationDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LIBERATIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2022, 2022, 10, 3)]
        [DataRow(2023, 2023, 10, 3)]
        [DataRow(2024, 2024, 10, 3)]
        [DataRow(2025, 2025, 10, 3)]
        [DataRow(2026, 2026, 10, 5)] //Substitute holiday
        [DataRow(2027, 2027, 10, 4)] //Substitute holiday
        [DataRow(2028, 2028, 10, 3)]
        public void TestNationalFoundationDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NATIONALFOUNDATIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2022, 2022, 10, 10)] //Substitute holiday
        [DataRow(2023, 2023, 10, 9)]
        [DataRow(2024, 2024, 10, 9)]
        [DataRow(2025, 2025, 10, 9)]
        [DataRow(2026, 2026, 10, 9)]
        [DataRow(2027, 2027, 10, 11)] //Substitute holiday
        [DataRow(2028, 2028, 10, 9)]
        public void TestHangulDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "HANGULDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2022, 2022, 12, 25)]
        [DataRow(2023, 2023, 12, 25)]
        [DataRow(2024, 2024, 12, 25)]
        [DataRow(2025, 2025, 12, 25)]
        [DataRow(2026, 2026, 12, 25)]
        [DataRow(2028, 2028, 12, 25)]
        public void TestChristmasDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHRISTMASDAY-01", observedYear, month, day);
        }

        #endregion

        #region Lunar calendar based public holidays

        [TestMethod]
        [DataRow(2006, 2006, 1, 28)]
        [DataRow(2007, 2007, 2, 17)]
        [DataRow(2008, 2008, 2, 6)]
        [DataRow(2010, 2010, 2, 13)]
        [DataRow(2011, 2011, 2, 2)]
        [DataRow(2013, 2013, 2, 9)]
        [DataRow(2014, 2014, 1, 30)]
        [DataRow(2015, 2015, 2, 18)]
        [DataRow(2017, 2017, 1, 27)]
        [DataRow(2018, 2018, 2, 15)]
        [DataRow(2019, 2019, 2, 4)]
        [DataRow(2020, 2020, 1, 24)]
        [DataRow(2021, 2021, 2, 11)]
        [DataRow(2022, 2022, 1, 31)]
        [DataRow(2023, 2023, 1, 21)]
        [DataRow(2024, 2024, 2, 9)]
        [DataRow(2025, 2025, 1, 28)]
        [DataRow(2026, 2026, 2, 16)]
        [DataRow(2027, 2027, 2, 6)]
        [DataRow(2028, 2028, 1, 26)]
        public void TestDayBeforeSeollal(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LUNARNEWYEAR-03", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2008, 2008, 2, 7)]
        [DataRow(2009, 2009, 1, 26)]
        [DataRow(2011, 2011, 2, 3)]
        [DataRow(2012, 2012, 1, 23)]
        [DataRow(2014, 2014, 1, 31)]
        [DataRow(2015, 2015, 2, 19)]
        [DataRow(2016, 2016, 2, 8)]
        [DataRow(2017, 2017, 1, 28)]
        [DataRow(2018, 2018, 2, 16)]
        [DataRow(2019, 2019, 2, 5)]
        [DataRow(2020, 2020, 1, 25)]
        [DataRow(2021, 2021, 2, 12)]
        [DataRow(2022, 2022, 2, 1)]
        [DataRow(2024, 2024, 2, 10)]
        [DataRow(2025, 2025, 1, 29)]
        [DataRow(2026, 2026, 2, 17)]
        [DataRow(2028, 2028, 1, 27)]
        public void TestSeollal(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LUNARNEWYEAR-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2008, 2008, 2, 8)]
        [DataRow(2009, 2009, 1, 27)]
        [DataRow(2011, 2011, 2, 4)]
        [DataRow(2012, 2012, 1, 24)]
        [DataRow(2014, 2014, 2, 1)]
        [DataRow(2015, 2015, 2, 20)]
        [DataRow(2016, 2016, 2, 9)]
        [DataRow(2018, 2018, 2, 17)]
        [DataRow(2019, 2019, 2, 6)]
        [DataRow(2021, 2021, 2, 13)]
        [DataRow(2022, 2022, 2, 2)]
        [DataRow(2025, 2025, 1, 30)]
        [DataRow(2026, 2026, 2, 18)]
        [DataRow(2028, 2028, 1, 28)]
        public void TestDayAfterSeollal(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LUNARNEWYEAR-02", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1993, 1993, 5, 28)] //Leap 3rd month
        [DataRow(2006, 2006, 5, 5)]
        [DataRow(2007, 2007, 5, 24)]
        [DataRow(2008, 2008, 5, 12)]
        [DataRow(2009, 2009, 5, 2)]
        [DataRow(2010, 2010, 5, 21)]
        [DataRow(2011, 2011, 5, 10)]
        [DataRow(2012, 2012, 5, 28)] //Leap 3rd month
        [DataRow(2013, 2013, 5, 17)]
        [DataRow(2014, 2014, 5, 6)]
        [DataRow(2015, 2015, 5, 25)]
        [DataRow(2016, 2016, 5, 14)]
        [DataRow(2017, 2017, 5, 3)]
        [DataRow(2018, 2018, 5, 22)]
        [DataRow(2019, 2019, 5, 12)]
        [DataRow(2020, 2020, 4, 30)] //Leap 4th month, after the holiday
        [DataRow(2021, 2021, 5, 19)]
        [DataRow(2022, 2022, 5, 8)]
        [DataRow(2023, 2023, 5, 29)] //Substitute holiday
        [DataRow(2024, 2024, 5, 15)]
        [DataRow(2026, 2026, 5, 25)] //Substitute holiday
        [DataRow(2027, 2027, 5, 13)]
        [DataRow(2028, 2028, 5, 2)]
        public void TestBuddhasBirthday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "BUDDHASBIRTHDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2006, 2006, 10, 5)] //Leap 7th month
        [DataRow(2007, 2007, 9, 24)]
        [DataRow(2008, 2008, 9, 13)]
        [DataRow(2009, 2009, 10, 2)]
        [DataRow(2010, 2010, 9, 21)]
        [DataRow(2012, 2012, 9, 29)]
        [DataRow(2013, 2013, 9, 18)]
        [DataRow(2015, 2015, 9, 26)]
        [DataRow(2016, 2016, 9, 14)]
        [DataRow(2017, 2017, 10, 3)] //Leap 5th month
        [DataRow(2019, 2019, 9, 12)]
        [DataRow(2020, 2020, 9, 30)] //Leap 4th month
        [DataRow(2021, 2021, 9, 20)]
        [DataRow(2022, 2022, 9, 9)]
        [DataRow(2023, 2023, 9, 28)] //Leap 2nd month
        [DataRow(2024, 2024, 9, 16)]
        [DataRow(2026, 2026, 9, 24)]
        [DataRow(2027, 2027, 9, 14)]
        [DataRow(2028, 2028, 10, 2)] //Leap 5th month
        public void TestDayBeforeChuseok(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHUSEOK-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2006, 2006, 10, 6)]
        [DataRow(2007, 2007, 9, 25)]
        [DataRow(2009, 2009, 10, 3)]
        [DataRow(2010, 2010, 9, 22)]
        [DataRow(2013, 2013, 9, 19)]
        [DataRow(2016, 2016, 9, 15)]
        [DataRow(2017, 2017, 10, 4)]
        [DataRow(2019, 2019, 9, 13)]
        [DataRow(2020, 2020, 10, 1)]
        [DataRow(2021, 2021, 9, 21)]
        [DataRow(2022, 2022, 9, 10)]
        [DataRow(2023, 2023, 9, 29)]
        [DataRow(2024, 2024, 9, 17)]
        [DataRow(2026, 2026, 9, 25)]
        [DataRow(2027, 2027, 9, 15)]
        [DataRow(2028, 2028, 10, 3)]
        public void TestChuseok(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHUSEOK-02", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2006, 2006, 10, 7)]
        [DataRow(2007, 2007, 9, 26)]
        [DataRow(2010, 2010, 9, 23)]
        [DataRow(2013, 2013, 9, 20)]
        [DataRow(2016, 2016, 9, 16)]
        [DataRow(2017, 2017, 10, 5)]
        [DataRow(2019, 2019, 9, 14)]
        [DataRow(2020, 2020, 10, 2)]
        [DataRow(2021, 2021, 9, 22)]
        [DataRow(2023, 2023, 9, 30)]
        [DataRow(2024, 2024, 9, 18)]
        [DataRow(2026, 2026, 9, 26)]
        [DataRow(2027, 2027, 9, 16)]
        [DataRow(2028, 2028, 10, 4)]
        public void TestDayAfterChuseok(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHUSEOK-03", observedYear, month, day);
        }

        #endregion

        #region One-time public holidays

        [TestMethod]
        [DataRow(2026, 2026, 6, 3)]
        public void TestLocalElectionDay2026(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LOCALELECTIONDAY2026-01", observedYear, month, day);
        }

        #endregion

        #region Not a public holiday

        [TestMethod]
        [DataRow(2022)]
        [DataRow(2023)]
        [DataRow(2024)]
        [DataRow(2025)]
        public void TestConstitutionDayIsNotAPublicHoliday(int year)
        {
            //Listed by KASI as a national holiday that is not a public holiday ("국경일이지만 공휴일 아님")
            var holiday = HolidaySystem.GetHolidays(year, CountryCode.KR).Single(o => o.Id.EndsWith("CONSTITUTIONDAY-01"));

            Assert.IsFalse(holiday.HolidayTypes.HasFlag(Models.HolidayTypes.Public));
        }

        [TestMethod]
        [DataRow(2022)]
        [DataRow(2023)]
        [DataRow(2024)]
        [DataRow(2025)]
        public void TestLabourDayIsNotAPublicHoliday(int year)
        {
            //Listed by KASI only as a commemoration day ("근로자의 날"), not as a public holiday
            this.AssertNoHoliday(year, "LABOURDAY-01");
        }

        #endregion
    }
}
