using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class SouthKoreaTest
    {
        [TestMethod]
        [DataRow(2012, 5, 28)] // leap 3rd month
        [DataRow(2020, 4, 30)] // leap 4th month, after the holiday
        [DataRow(2024, 5, 15)] // no leap month
        public void ChecksBuddhasBirthday(int year, int month, int day)
        {
            var publicHolidays = HolidaySystem.GetHolidays(year, CountryCode.KR).ToArray();
            var isHolidayAvailable = publicHolidays.Any(o => o.Date == new DateTime(year, month, day) && o.EnglishName == "Buddha's Birthday");

            Assert.IsTrue(isHolidayAvailable);
        }
    }
}
