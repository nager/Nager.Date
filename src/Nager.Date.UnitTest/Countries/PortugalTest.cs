using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class PortugalTest
    {
        [TestMethod]
        [DataRow(2012, 6, 7, true)]
        [DataRow(2012, 10, 5, true)]
        [DataRow(2012, 11, 1, true)]
        [DataRow(2012, 12, 1, true)]
        [DataRow(2013, 5, 30, false)]
        [DataRow(2013, 10, 5, false)]
        [DataRow(2013, 11, 1, false)]
        [DataRow(2013, 12, 1, false)]
        [DataRow(2015, 6, 4, false)]
        [DataRow(2015, 10, 5, false)]
        [DataRow(2015, 11, 1, false)]
        [DataRow(2015, 12, 1, false)]
        [DataRow(2016, 5, 26, true)]
        [DataRow(2016, 10, 5, true)]
        [DataRow(2016, 11, 1, true)]
        [DataRow(2016, 12, 1, true)]
        public void HolidaysSuspendedFrom2013To2015(int year, int month, int day, bool expectedIsPublicHoliday)
        {
            var date = new DateTime(year, month, day);
            var isPublicHoliday = HolidaySystem.IsPublicHoliday(date, CountryCode.PT);
            Assert.AreEqual(expectedIsPublicHoliday, isPublicHoliday);
        }
    }
}
