using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class EcuadorTest() : BaseTest(CountryCode.EC)
    {
        [TestMethod]
        [DataRow(2021, 2021, 1, 1)]
        [DataRow(2022, 2022, 1, 1)]
        [DataRow(2023, 2023, 1, 1)]
        [DataRow(2024, 2024, 1, 1)]
        [DataRow(2025, 2025, 1, 1)]
        [DataRow(2026, 2026, 1, 1)]
        [DataRow(2027, 2027, 1, 1)]
        public void TestNewYearsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NEWYEARSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2021, 2021, 12, 25)]
        [DataRow(2022, 2022, 12, 25)]
        [DataRow(2023, 2023, 12, 25)]
        [DataRow(2024, 2024, 12, 25)]
        [DataRow(2025, 2025, 12, 25)]
        [DataRow(2026, 2026, 12, 25)]
        [DataRow(2027, 2027, 12, 25)]
        public void TestChristmasDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHRISTMASDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2022, "ALLSOULSDAY-01", 4)]
        [DataRow(2022, "INDEPENDENCECUENCA-01", 3)]
        [DataRow(2023, "ALLSOULSDAY-01", 2)]
        [DataRow(2023, "INDEPENDENCECUENCA-01", 3)]
        [DataRow(2025, "ALLSOULSDAY-01", 4)]
        [DataRow(2025, "INDEPENDENCECUENCA-01", 3)]
        [DataRow(2026, "ALLSOULSDAY-01", 2)]
        [DataRow(2026, "INDEPENDENCECUENCA-01", 3)]
        [DataRow(2027, "ALLSOULSDAY-01", 2)]
        [DataRow(2027, "INDEPENDENCECUENCA-01", 1)]
        [DataRow(2029, "ALLSOULSDAY-01", 2)]
        [DataRow(2029, "INDEPENDENCECUENCA-01", 1)]
        public void TestNovemberHolidays(int year, string id, int observedDay)
        {
            this.AssertObservedDate(year, id, year, 11, observedDay);
        }
    }
}
