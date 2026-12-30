using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class HaitiTest() : BaseTest(CountryCode.HT)
    {
        //National holidays according to the Constitution of 1987, Art. 275-1

        [TestMethod]
        [DataRow(2024, 2024, 1, 1)]
        [DataRow(2025, 2025, 1, 1)]
        [DataRow(2026, 2026, 1, 1)]
        [DataRow(2027, 2027, 1, 1)]
        public void TestIndependenceDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NEWYEARSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 1, 2)]
        [DataRow(2025, 2025, 1, 2)]
        [DataRow(2026, 2026, 1, 2)]
        [DataRow(2027, 2027, 1, 2)]
        public void TestAncestryDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ANCESTRYDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 5, 1)]
        [DataRow(2025, 2025, 5, 1)]
        [DataRow(2026, 2026, 5, 1)]
        [DataRow(2027, 2027, 5, 1)]
        public void TestLabourAndAgricultureDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LABOURANDAGRICULTUREDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 5, 18)]
        [DataRow(2025, 2025, 5, 18)]
        [DataRow(2026, 2026, 5, 18)]
        [DataRow(2027, 2027, 5, 18)]
        public void TestFlagAndUniversitiesDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "FLAGANDUNIVERSITIESDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 11, 18)]
        [DataRow(2025, 2025, 11, 18)]
        [DataRow(2026, 2026, 11, 18)]
        [DataRow(2027, 2027, 11, 18)]
        public void TestBattleOfVertieresDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "BATTLEOFVERTIERESDAY-01", observedYear, month, day);
        }

        //Legal holidays according to the decree of 23 May 1989 (Primature communiqué of 29 May 2024)

        [TestMethod]
        public void TestCorpusChristi2024()
        {
            this.AssertObservedDate(2024, "CCORPUSCHRISTI-01", 2024, 5, 30);
        }

        //Jour de Dessalines according to the arrêté of 17 September 2020 (Primature communiqué of 15 September 2023)

        [TestMethod]
        [DataRow(2020, 2020, 9, 20)]
        [DataRow(2023, 2023, 9, 20)]
        [DataRow(2026, 2026, 9, 20)]
        public void TestDessalinesBirthday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "DESSALINESBIRTHDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1990)]
        [DataRow(2019)]
        public void TestDessalinesBirthdayNotBefore2020(int year)
        {
            this.AssertNoHoliday(year, "DESSALINESBIRTHDAY-01");
        }
    }
}
