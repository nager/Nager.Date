using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class ArgentinaTest() : BaseTest(CountryCode.AR)
    {
        [TestMethod]
        [DataRow(2022, 10)] // Wednesday to the preceding Monday (Law 27,399, Art. 6)
        [DataRow(2023, 16)] // Thursday to the following Monday
        [DataRow(2024, 12)] // Saturday
        [DataRow(2025, 10)] // Sunday to Friday (Resolution 139/2025, Art. 1)
        [DataRow(2026, 12)] // Monday
        public void TestDayOfRespectForCulturalDiversity(int year, int observedDay)
        {
            var holiday = HolidaySystem.GetHolidays(year, CountryCode.AR)
                .Single(o => o.Id == "AR-RESPECTFORCULTURALDIVERSITY-01");

            Assert.AreEqual(new DateTime(year, 10, 12), holiday.Date);
            Assert.AreEqual(new DateTime(year, 10, observedDay), holiday.ObservedDate);
        }
    }
}
