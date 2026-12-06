using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class UzbekistanTest() : BaseTest(CountryCode.UZ)
    {
        [TestMethod]
        [DataRow(2020, 2020, 1, 1)]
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
        [DataRow(2020, 2020, 3, 8)]
        [DataRow(2021, 2021, 3, 8)]
        [DataRow(2022, 2022, 3, 8)]
        [DataRow(2023, 2023, 3, 8)]
        [DataRow(2024, 2024, 3, 8)]
        [DataRow(2025, 2025, 3, 8)]
        [DataRow(2026, 2026, 3, 8)]
        [DataRow(2027, 2027, 3, 8)]
        public void TestInternationalWomensDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INTERNATIONALWOMENSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2020, 2020, 3, 21)]
        [DataRow(2021, 2021, 3, 21)]
        [DataRow(2022, 2022, 3, 21)]
        [DataRow(2023, 2023, 3, 21)]
        [DataRow(2024, 2024, 3, 21)]
        [DataRow(2025, 2025, 3, 21)]
        [DataRow(2026, 2026, 3, 21)]
        [DataRow(2027, 2027, 3, 21)]
        public void TestNowruz(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NOWRUZ-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2020, 2020, 5, 9)]
        [DataRow(2021, 2021, 5, 9)]
        [DataRow(2022, 2022, 5, 9)]
        [DataRow(2023, 2023, 5, 9)]
        [DataRow(2024, 2024, 5, 9)]
        [DataRow(2025, 2025, 5, 9)]
        [DataRow(2026, 2026, 5, 9)]
        [DataRow(2027, 2027, 5, 9)]
        public void TestDayOfRemembranceAndHonour(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "REMEMBRANCEANDHONOURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2020, 2020, 9, 1)]
        [DataRow(2021, 2021, 9, 1)]
        [DataRow(2022, 2022, 9, 1)]
        [DataRow(2023, 2023, 9, 1)]
        [DataRow(2024, 2024, 9, 1)]
        [DataRow(2025, 2025, 9, 1)]
        [DataRow(2026, 2026, 9, 1)]
        [DataRow(2027, 2027, 9, 1)]
        public void TestIndependenceDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INDEPENDENCEDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2020, 2020, 10, 1)]
        [DataRow(2021, 2021, 10, 1)]
        [DataRow(2022, 2022, 10, 1)]
        [DataRow(2023, 2023, 10, 1)]
        [DataRow(2024, 2024, 10, 1)]
        [DataRow(2025, 2025, 10, 1)]
        [DataRow(2026, 2026, 10, 1)]
        [DataRow(2027, 2027, 10, 1)]
        public void TestTeachersDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "TEACHERSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2020, 2020, 12, 8)]
        [DataRow(2021, 2021, 12, 8)]
        [DataRow(2022, 2022, 12, 8)]
        [DataRow(2023, 2023, 12, 8)]
        [DataRow(2024, 2024, 12, 8)]
        [DataRow(2025, 2025, 12, 8)]
        [DataRow(2026, 2026, 12, 8)]
        [DataRow(2027, 2027, 12, 8)]
        public void TestConstitutionDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CONSTITUTIONDAY-01", observedYear, month, day);
        }
    }
}
