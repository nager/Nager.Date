using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class UzbekistanTest() : BaseTest(CountryCode.UZ)
    {
        [TestMethod]
        [DataRow(1992, 1992, 1, 1)]
        [DataRow(2020, 2020, 1, 1)]
        [DataRow(2021, 2021, 1, 1)]
        [DataRow(2022, 2022, 1, 1)] //Saturday, no substitute day before the Labour Code of 2022
        [DataRow(2023, 2023, 1, 1)] //Sunday, the Labour Code of 2022 entered into force on 30.04.2023
        [DataRow(2024, 2024, 1, 1)]
        [DataRow(2025, 2025, 1, 1)]
        [DataRow(2026, 2026, 1, 1)]
        [DataRow(2027, 2027, 1, 1)]
        [DataRow(2028, 2028, 1, 3)] //Saturday
        public void TestNewYearsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NEWYEARSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2020, 2020, 3, 8)] //Sunday, no substitute day before the Labour Code of 2022
        [DataRow(2021, 2021, 3, 8)]
        [DataRow(2022, 2022, 3, 8)]
        [DataRow(2023, 2023, 3, 8)]
        [DataRow(2024, 2024, 3, 8)]
        [DataRow(2025, 2025, 3, 10)] //Saturday
        [DataRow(2026, 2026, 3, 9)] //Sunday, PF-257
        [DataRow(2027, 2027, 3, 8)]
        public void TestInternationalWomensDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INTERNATIONALWOMENSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1991, 1991, 3, 21)] //First year as a day off, PF-143
        [DataRow(2020, 2020, 3, 21)] //Saturday, no substitute day before the Labour Code of 2022
        [DataRow(2021, 2021, 3, 21)] //Sunday, no substitute day before the Labour Code of 2022
        [DataRow(2022, 2022, 3, 21)]
        [DataRow(2023, 2023, 3, 21)]
        [DataRow(2024, 2024, 3, 21)]
        [DataRow(2025, 2025, 3, 21)]
        [DataRow(2026, 2026, 3, 23)] //Saturday, PF-257
        [DataRow(2027, 2027, 3, 22)] //Sunday
        public void TestNowruz(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NOWRUZ-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(1990)]
        public void TestNowruzNotBefore1991(int year)
        {
            this.AssertNoHoliday(year, "NOWRUZ-01");
        }

        [TestMethod]
        [DataRow(1998, 1998, 5, 9)] //Saturday, no substitute day before the Labour Code of 2022
        [DataRow(2020, 2020, 5, 9)] //Saturday, no substitute day before the Labour Code of 2022
        [DataRow(2021, 2021, 5, 9)] //Sunday, no substitute day before the Labour Code of 2022
        [DataRow(2022, 2022, 5, 9)]
        [DataRow(2023, 2023, 5, 9)]
        [DataRow(2024, 2024, 5, 9)]
        [DataRow(2025, 2025, 5, 9)]
        [DataRow(2026, 2026, 5, 11)] //Saturday, PF-257
        [DataRow(2027, 2027, 5, 10)] //Sunday
        public void TestDayOfRemembranceAndHonour(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "REMEMBRANCEANDHONOURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1998, "Victory Day")]
        [DataRow(1999, "Day of Remembrance and Honour")]
        public void TestDayOfRemembranceAndHonourName(int year, string expectedName)
        {
            var holidays = HolidaySystem.GetHolidays(year, CountryCode.UZ);
            var holiday = holidays.Single(o => o.Id.EndsWith("REMEMBRANCEANDHONOURDAY-01"));

            Assert.AreEqual(expectedName, holiday.EnglishName);
        }

        [TestMethod]
        [DataRow(1992, 1992, 9, 1)]
        [DataRow(2019, 2019, 9, 1)] //Sunday, no substitute day before the Labour Code of 2022
        [DataRow(2020, 2020, 9, 1)]
        [DataRow(2021, 2021, 9, 1)]
        [DataRow(2022, 2022, 9, 1)]
        [DataRow(2023, 2023, 9, 1)]
        [DataRow(2024, 2024, 9, 2)] //Sunday, PF-213
        [DataRow(2025, 2025, 9, 1)]
        [DataRow(2026, 2026, 9, 1)]
        [DataRow(2027, 2027, 9, 1)]
        public void TestIndependenceDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INDEPENDENCEDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(1991)]
        public void TestIndependenceDayNotBefore1992(int year)
        {
            this.AssertNoHoliday(year, "INDEPENDENCEDAY-01");
        }

        [TestMethod]
        [DataRow(1997, 1997, 10, 1)]
        [DataRow(2020, 2020, 10, 1)]
        [DataRow(2021, 2021, 10, 1)]
        [DataRow(2022, 2022, 10, 1)] //Saturday, no substitute day before the Labour Code of 2022
        [DataRow(2023, 2023, 10, 2)] //Sunday, first substitute day after 30.04.2023
        [DataRow(2024, 2024, 10, 1)]
        [DataRow(2025, 2025, 10, 1)]
        [DataRow(2026, 2026, 10, 1)]
        [DataRow(2027, 2027, 10, 1)]
        public void TestTeachersDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "TEACHERSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1992)]
        [DataRow(1996)]
        public void TestTeachersDayNotBefore1997(int year)
        {
            this.AssertNoHoliday(year, "TEACHERSDAY-01");
        }

        [TestMethod]
        [DataRow(1993, 1993, 12, 8)]
        [DataRow(2019, 2019, 12, 8)] //Sunday, no substitute day before the Labour Code of 2022
        [DataRow(2020, 2020, 12, 8)]
        [DataRow(2021, 2021, 12, 8)]
        [DataRow(2022, 2022, 12, 8)]
        [DataRow(2023, 2023, 12, 8)]
        [DataRow(2024, 2024, 12, 9)] //Sunday, PF-213
        [DataRow(2025, 2025, 12, 8)]
        [DataRow(2026, 2026, 12, 8)]
        [DataRow(2027, 2027, 12, 8)]
        public void TestConstitutionDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CONSTITUTIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1991)]
        [DataRow(1992)]
        public void TestConstitutionDayNotBefore1993(int year)
        {
            this.AssertNoHoliday(year, "CONSTITUTIONDAY-01");
        }

        [TestMethod]
        [DataRow(2006, 2006, 10, 23)]
        [DataRow(2007, 2007, 10, 13)] //Saturday, no substitute day before the Labour Code of 2022
        [DataRow(2008, 2008, 10, 1)] //The same day as Teachers' Day
        [DataRow(2009, 2009, 9, 21)]
        [DataRow(2010, 2010, 9, 10)]
        [DataRow(2011, 2011, 8, 31)]
        [DataRow(2012, 2012, 8, 19)] //Sunday, the resolution also made 20.08.2012 a day off
        [DataRow(2013, 2013, 8, 9)]
        [DataRow(2014, 2014, 7, 28)]
        [DataRow(2015, 2015, 7, 18)] //Saturday, no substitute day before the Labour Code of 2022
        [DataRow(2016, 2016, 7, 6)]
        [DataRow(2017, 2017, 6, 26)]
        [DataRow(2018, 2018, 6, 15)]
        [DataRow(2019, 2019, 6, 5)]
        [DataRow(2020, 2020, 5, 24)] //Sunday, no substitute day before the Labour Code of 2022
        [DataRow(2021, 2021, 5, 13)]
        [DataRow(2022, 2022, 5, 2)]
        [DataRow(2023, 2023, 4, 21)]
        [DataRow(2024, 2024, 4, 10)]
        [DataRow(2025, 2025, 3, 31)] //Sunday 30 March, PQ-124
        [DataRow(2026, 2026, 3, 20)]
        public void TestEidAlFitr(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "EIDALFITR-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2006, 2006, 12, 30)] //Saturday, no substitute day before the Labour Code of 2022
        [DataRow(2007, 2007, 12, 19)]
        [DataRow(2008, 2008, 12, 8)] //The same day as Constitution Day
        [DataRow(2009, 2009, 11, 27)]
        [DataRow(2010, 2010, 11, 16)]
        [DataRow(2011, 2011, 11, 6)] //Sunday, no substitute day before the Labour Code of 2022
        [DataRow(2012, 2012, 10, 26)]
        [DataRow(2013, 2013, 10, 15)]
        [DataRow(2014, 2014, 10, 4)] //Saturday, no substitute day before the Labour Code of 2022
        [DataRow(2015, 2015, 9, 24)]
        [DataRow(2016, 2016, 9, 12)]
        [DataRow(2017, 2017, 9, 1)] //The same day as Independence Day
        [DataRow(2018, 2018, 8, 21)]
        [DataRow(2019, 2019, 8, 11)] //Sunday, no substitute day before the Labour Code of 2022
        [DataRow(2020, 2020, 7, 31)]
        [DataRow(2021, 2021, 7, 20)]
        [DataRow(2022, 2022, 7, 9)] //Saturday, no substitute day before the Labour Code of 2022
        [DataRow(2023, 2023, 6, 28)]
        [DataRow(2024, 2024, 6, 17)] //Sunday 16 June, PQ-216
        [DataRow(2025, 2025, 6, 6)]
        [DataRow(2026, 2026, 5, 27)]
        public void TestEidAlAdha(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "EIDALADHA-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2008, "EIDALFITR-01", "TEACHERSDAY-01", 10, 1)]
        [DataRow(2008, "EIDALADHA-01", "CONSTITUTIONDAY-01", 12, 8)]
        [DataRow(2017, "EIDALADHA-01", "INDEPENDENCEDAY-01", 9, 1)]
        public void TestEidOnTheSameDayAsAnotherHoliday(int year, string eidId, string otherId, int month, int day)
        {
            this.AssertObservedDate(year, eidId, year, month, day);
            this.AssertObservedDate(year, otherId, year, month, day);
        }

        [TestMethod]
        [DataRow(2005)]
        [DataRow(2027)]
        public void TestEidWithoutPublishedDate(int year)
        {
            this.AssertNoHoliday(year, "EIDALFITR-01");
            this.AssertNoHoliday(year, "EIDALADHA-01");
        }
    }
}
