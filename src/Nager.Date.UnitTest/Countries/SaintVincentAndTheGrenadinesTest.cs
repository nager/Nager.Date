using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class SaintVincentAndTheGrenadinesTest() : BaseTest(CountryCode.VC)
    {
        [TestMethod]
        [DataRow(2017, 7, 10)]
        [DataRow(2019, 7, 8)]
        [DataRow(2020, 8, 3)] // Carnival cancelled, holidays moved
        [DataRow(2021, 9, 6)] // Carnival cancelled, holidays moved
        [DataRow(2026, 7, 6)]
        [DataRow(2027, 7, 5)]
        public void TestCarnival(int year, int month, int day)
        {
            this.AssertObservedDate(year, "CARNIVAL-01", year, month, day);
            this.AssertObservedDate(year, "CARNIVAL-02", year, month, day + 1);
        }

        [TestMethod]
        [DataRow(2025, 8, 1)]
        [DataRow(2026, 8, 1)]
        [DataRow(2027, 8, 2)] // in lieu of Sunday 1st August
        public void TestEmancipationDay(int year, int month, int day)
        {
            this.AssertObservedDate(year, "EMANCIPATIONDAY-01", year, month, day);
        }

        [TestMethod]
        [DataRow(2025, 5, 21)]
        [DataRow(2026, 5, 21)]
        [DataRow(2027, 5, 21)]
        public void TestSpiritualBaptistLiberationDay(int year, int month, int day)
        {
            this.AssertObservedDate(year, "SPIRITUALBAPTISTLIBERATIONDAY-01", year, month, day);
        }

        [TestMethod]
        public void TestNoSpiritualBaptistLiberationDayBefore2025()
        {
            this.AssertNoHoliday(2024, "SPIRITUALBAPTISTLIBERATIONDAY-01");
        }

        [TestMethod]
        [DataRow(2026, 3, 14)]
        [DataRow(2027, 3, 15)] // in lieu of Sunday 14th March
        public void TestNationalHeroesDay(int year, int month, int day)
        {
            this.AssertObservedDate(year, "NATIONALHEROESDAY-01", year, month, day);
        }

        [TestMethod]
        [DataRow(2022, 12, 27)] // in lieu of Sunday 25th December, Monday is Boxing Day
        [DataRow(2026, 12, 25)]
        [DataRow(2027, 12, 25)]
        public void TestChristmasDay(int year, int month, int day)
        {
            this.AssertObservedDate(year, "CHRISTMASDAY-01", year, month, day);
        }

        [TestMethod]
        [DataRow(2022, 12, 26)]
        [DataRow(2026, 12, 26)]
        [DataRow(2027, 12, 27)] // in lieu of Sunday 26th December
        public void TestBoxingDay(int year, int month, int day)
        {
            this.AssertObservedDate(year, "STSTEPHENSDAY-01", year, month, day);
        }
    }
}
