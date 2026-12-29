using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class ReunionTest() : BaseTest(CountryCode.RE)
    {
        [TestMethod]
        [DataRow(1983)]
        [DataRow(2025)]
        [DataRow(2026)] //Sunday, no substitute day
        public void TestAbolitionDay(int year)
        {
            this.AssertObservedDate(year, "ABOLITIONDAY-01", year, 12, 20);

            var holiday = HolidaySystem.GetHolidays(year, CountryCode.RE).Single(o => o.Date == new DateTime(year, 12, 20));

            Assert.AreEqual("Abolition Day", holiday.EnglishName);
            Assert.AreEqual("Abolition de l'Esclavage", holiday.LocalName);
            Assert.IsTrue(holiday.NationalHoliday);
        }

        [TestMethod]
        public void TestAbolitionDayNotBefore1983()
        {
            Assert.HasCount(11, HolidaySystem.GetHolidays(1982, CountryCode.RE));
            this.AssertNoHoliday(1982, "ABOLITIONDAY-01");
        }

        [TestMethod]
        public void TestHolidays2026()
        {
            var expectedDates = new[]
            {
                new DateTime(2026, 1, 1),
                new DateTime(2026, 4, 6), //Easter Monday
                new DateTime(2026, 5, 1),
                new DateTime(2026, 5, 8),
                new DateTime(2026, 5, 14), //Ascension Day
                new DateTime(2026, 5, 25), //Whit Monday
                new DateTime(2026, 7, 14),
                new DateTime(2026, 8, 15),
                new DateTime(2026, 11, 1),
                new DateTime(2026, 11, 11),
                new DateTime(2026, 12, 20),
                new DateTime(2026, 12, 25),
            };

            var holidays = HolidaySystem.GetHolidays(2026, CountryCode.RE);

            Assert.AreSequenceEqual(expectedDates, holidays.Select(o => o.Date).Order());
        }

        [TestMethod]
        public void TestAbolitionDayIsNotAHolidayInFrance()
        {
            var date = new DateTime(2025, 12, 20);

            Assert.IsTrue(HolidaySystem.IsPublicHoliday(date, CountryCode.RE));
            Assert.IsFalse(HolidaySystem.IsPublicHoliday(date, CountryCode.FR));
        }
    }
}
