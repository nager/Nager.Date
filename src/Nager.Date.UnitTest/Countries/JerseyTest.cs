using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class JerseyTest() : BaseTest(CountryCode.JE)
    {
        [TestMethod]
        [DataRow(2021, 2021, 12, 27)]
        [DataRow(2022, 2022, 12, 27)]
        [DataRow(2023, 2023, 12, 25)]
        [DataRow(2025, 2025, 12, 25)]
        [DataRow(2026, 2026, 12, 25)]
        [DataRow(2027, 2027, 12, 27)]
        public void TestChristmasDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHRISTMASDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2021, 2021, 12, 28)]
        [DataRow(2022, 2022, 12, 26)]
        [DataRow(2023, 2023, 12, 26)]
        [DataRow(2025, 2025, 12, 26)]
        [DataRow(2026, 2026, 12, 28)]
        [DataRow(2027, 2027, 12, 28)]
        public void TestBoxingDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "BOXINGDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2025, 2025, 5, 9)]
        [DataRow(2026, 2026, 5, 9)]
        [DataRow(2027, 2027, 5, 9)]
        public void TestLiberationDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LIBERATIONDAY-01", observedYear, month, day);
        }
    }
}
