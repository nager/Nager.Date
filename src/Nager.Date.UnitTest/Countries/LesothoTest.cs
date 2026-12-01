using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class LesothoTest() : BaseTest(CountryCode.LS)
    {
        [TestMethod]
        [DataRow(2024, 2024, 7, 17)]
        [DataRow(2025, 2025, 7, 17)]
        [DataRow(2026, 2026, 7, 17)]
        [DataRow(2027, 2027, 7, 17)]
        public void TestKingsBirthday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LS-KINGLETSIE3BIRTHDAY-01", observedYear, month, day);
        }

        [TestMethod]
        public void TestGeneralElectionDay2022()
        {
            this.AssertObservedDate(2022, "LS-GENERALELECTIONDAY-01", 2022, 10, 7);
        }

        [TestMethod]
        [DataRow(2021)]
        [DataRow(2023)]
        [DataRow(2024)]
        [DataRow(2025)]
        [DataRow(2026)]
        [DataRow(2027)]
        public void TestNoGeneralElectionDay(int year)
        {
            this.AssertNoHoliday(year, "LS-GENERALELECTIONDAY-01");
        }

        [TestMethod]
        public void TestLocalElectionDay2023()
        {
            this.AssertObservedDate(2023, "LS-LOCALELECTIONDAY-01", 2023, 9, 29);
        }

        [TestMethod]
        [DataRow(2022)]
        [DataRow(2024)]
        [DataRow(2025)]
        [DataRow(2026)]
        [DataRow(2027)]
        public void TestNoLocalElectionDay(int year)
        {
            this.AssertNoHoliday(year, "LS-LOCALELECTIONDAY-01");
        }

        [TestMethod]
        public void TestAppointedPublicHoliday2022()
        {
            this.AssertObservedDate(2022, "LS-PUBLICHOLIDAY-01", 2022, 12, 16);
        }

        [TestMethod]
        [DataRow(2021)]
        [DataRow(2023)]
        [DataRow(2024)]
        [DataRow(2025)]
        [DataRow(2026)]
        [DataRow(2027)]
        public void TestNoAppointedPublicHoliday(int year)
        {
            this.AssertNoHoliday(year, "LS-PUBLICHOLIDAY-01");
        }
    }
}
