using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class SaintVincentAndTheGrenadinesTest() : BaseTest(CountryCode.VC)
    {
        [TestMethod]
        [DataRow(1975, 2, 10)] // before Ash Wednesday
        [DataRow(1976, 3, 1)] // before Ash Wednesday, last time
        [DataRow(1977, 7, 4)] // first Carnival in June/July
        [DataRow(2017, 7, 10)]
        [DataRow(2019, 7, 8)]
        [DataRow(2020, 8, 3)] // Carnival cancelled, holidays moved
        [DataRow(2021, 9, 6)] // Carnival cancelled, holidays moved
        [DataRow(2025, 7, 7)]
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
        [DataRow(2016, 12, 26)] // Sunday 25th December, no extra holiday declared
        [DataRow(2022, 12, 27)] // in lieu of Sunday 25th December, declared by the Cabinet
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

        [TestMethod]
        [DataRow(2017, "PUBLICHOLIDAY-01", 2, 14)] // S.R. & O. No. 3 of 2017
        [DataRow(2019, "PUBLICHOLIDAY-01", 6, 11)] // S.R. & O. No. 14 of 2019
        [DataRow(2020, "PUBLICHOLIDAY-01", 11, 6)] // S.R. & O. No. 32 of 2020
        [DataRow(2021, "PUBLICHOLIDAY-01", 1, 22)] // S.R. & O. No. 1 of 2021
        [DataRow(2021, "PUBLICHOLIDAY-02", 1, 25)] // S.R. & O. No. 1 of 2021
        [DataRow(2025, "PUBLICHOLIDAY-01", 11, 28)] // S.R. & O. No. 28 of 2025
        public void TestProclaimedPublicHolidays(int year, string holidayId, int month, int day)
        {
            this.AssertObservedDate(year, holidayId, year, month, day);
        }

        [TestMethod]
        [DataRow(2016)]
        [DataRow(2018)]
        [DataRow(2022)]
        [DataRow(2026)]
        public void TestNoProclaimedPublicHoliday(int year)
        {
            this.AssertNoHoliday(year, "PUBLICHOLIDAY-01");
        }
    }
}
