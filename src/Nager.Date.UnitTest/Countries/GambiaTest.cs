using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class GambiaTest() : BaseTest(CountryCode.GM)
    {
        //Sources: Office of the President (op.gov.gm) declarations and the 2021 Media Advisory on Public Holidays
        //(a holiday on Saturday or Sunday is followed by a public holiday on the next Monday)

        [TestMethod]
        [DataRow(2022, 2022, 1, 3)]
        [DataRow(2024, 2024, 1, 1)]
        [DataRow(2025, 2025, 1, 1)]
        [DataRow(2026, 2026, 1, 1)]
        [DataRow(2027, 2027, 1, 1)]
        public void TestNewYearsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NEWYEARSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 2, 19)]
        [DataRow(2025, 2025, 2, 18)]
        [DataRow(2026, 2026, 2, 18)]
        [DataRow(2027, 2027, 2, 18)]
        public void TestIndependenceDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INDEPENDENCEDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 3, 29)]
        [DataRow(2025, 2025, 4, 18)]
        [DataRow(2026, 2026, 4, 3)]
        [DataRow(2027, 2027, 3, 26)]
        public void TestGoodFriday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CGOODFRIDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 4, 1)]
        [DataRow(2025, 2025, 4, 21)]
        [DataRow(2026, 2026, 4, 6)]
        [DataRow(2027, 2027, 3, 29)]
        public void TestEasterMonday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CEASTERMONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 5, 1)]
        [DataRow(2025, 2025, 5, 1)]
        [DataRow(2026, 2026, 5, 1)]
        [DataRow(2027, 2027, 5, 3)]
        public void TestLabourDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LABOURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2019, 2019, 5, 25)]
        [DataRow(2024, 2024, 5, 27)]
        [DataRow(2025, 2025, 5, 26)]
        [DataRow(2026, 2026, 5, 25)]
        [DataRow(2027, 2027, 5, 25)]
        public void TestAfricaDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "AFRICADAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2021, 2021, 8, 16)]
        [DataRow(2024, 2024, 8, 15)]
        [DataRow(2025, 2025, 8, 15)]
        [DataRow(2027, 2027, 8, 16)]
        public void TestAssumptionDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ASSUMPTIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2021, 2021, 12, 27)]
        [DataRow(2024, 2024, 12, 25)]
        [DataRow(2025, 2025, 12, 25)]
        [DataRow(2026, 2026, 12, 25)]
        [DataRow(2027, 2027, 12, 27)]
        public void TestChristmasDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHRISTMASDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2016, 2016, 7, 22)]
        public void TestRevolutionDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "REVOLUTIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2017)]
        [DataRow(2021)]
        [DataRow(2023)]
        public void TestNoRevolutionDayAfter2016(int year)
        {
            this.AssertNoHoliday(year, "REVOLUTIONDAY-01");
        }

        [TestMethod]
        [DataRow(2018, 2018, 12, 26)]
        [DataRow(2021, 2021, 12, 27)]
        [DataRow(2024, 2024, 12, 26)]
        [DataRow(2025, 2025, 12, 26)]
        [DataRow(2026, 2026, 12, 28)]
        public void TestBoxingDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "STSTEPHENSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(2017)]
        public void TestBoxingDayNotBefore2018(int year)
        {
            this.AssertNoHoliday(year, "STSTEPHENSDAY-01");
        }
    }
}
