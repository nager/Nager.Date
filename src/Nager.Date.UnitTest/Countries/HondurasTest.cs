using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class HondurasTest() : BaseTest(CountryCode.HN)
    {
        [TestMethod]
        [DataRow(2013, 2013, 10, 3)] //Labour Code Art. 339
        [DataRow(2014, 2014, 10, 29)] //Decree 75-2014, last week of October
        [DataRow(2015, 2015, 10, 7)] //Decree 78-2015, first Wednesday of October
        [DataRow(2019, 2019, 10, 2)]
        [DataRow(2020, 2020, 12, 24)] //PCM-135-2020 / PCM-148-2020
        [DataRow(2021, 2021, 10, 6)]
        [DataRow(2024, 2024, 10, 2)]
        [DataRow(2025, 2025, 10, 1)]
        [DataRow(2026, 2026, 10, 7)]
        [DataRow(2027, 2027, 10, 6)]
        public void TestFranciscoMorazansDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "FRANCISCOMORAZANSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2013, 2013, 10, 12)]
        [DataRow(2014, 2014, 10, 30)]
        [DataRow(2015, 2015, 10, 8)]
        [DataRow(2019, 2019, 10, 3)]
        [DataRow(2020, 2020, 12, 30)]
        [DataRow(2021, 2021, 10, 7)]
        [DataRow(2024, 2024, 10, 3)]
        [DataRow(2025, 2025, 10, 2)]
        [DataRow(2026, 2026, 10, 8)]
        [DataRow(2027, 2027, 10, 7)]
        public void TestColumbusDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "COLUMBUSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2013, 2013, 10, 21)]
        [DataRow(2014, 2014, 10, 31)]
        [DataRow(2015, 2015, 10, 9)]
        [DataRow(2019, 2019, 10, 4)]
        [DataRow(2020, 2020, 12, 31)]
        [DataRow(2021, 2021, 10, 8)]
        [DataRow(2024, 2024, 10, 4)]
        [DataRow(2025, 2025, 10, 3)]
        [DataRow(2026, 2026, 10, 9)]
        [DataRow(2027, 2027, 10, 8)]
        public void TestArmyDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ARMYDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 1, 1)]
        [DataRow(2025, 2025, 1, 1)]
        [DataRow(2026, 2026, 1, 1)]
        [DataRow(2027, 2027, 1, 1)]
        public void TestNewYearsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NEWYEARSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 4, 14)]
        [DataRow(2025, 2025, 4, 14)]
        [DataRow(2027, 2027, 4, 14)]
        public void TestAmericasDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "AMERICASDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 9, 15)]
        [DataRow(2025, 2025, 9, 15)]
        [DataRow(2026, 2026, 9, 15)]
        [DataRow(2027, 2027, 9, 15)]
        public void TestIndependenceDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INDEPENDENCEDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 3, 30)]
        [DataRow(2025, 2025, 4, 19)]
        [DataRow(2026, 2026, 4, 4)]
        [DataRow(2027, 2027, 3, 27)]
        public void TestHolySaturday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "HOLYSATURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 12, 25)]
        [DataRow(2025, 2025, 12, 25)]
        [DataRow(2026, 2026, 12, 25)]
        [DataRow(2027, 2027, 12, 25)]
        public void TestChristmasDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHRISTMASDAY-01", observedYear, month, day);
        }
    }
}
