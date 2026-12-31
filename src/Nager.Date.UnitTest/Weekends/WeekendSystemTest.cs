using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Nager.Date.UnitTest.Weekends
{
    [TestClass]
    public class WeekendSystemTest
    {
        [TestMethod]
        public void CheckIsWeekend()
        {
            var isPublicHoliday = WeekendSystem.IsWeekend(new DateTime(2021, 10, 20), CountryCode.AT);
            Assert.IsFalse(isPublicHoliday);

            isPublicHoliday = WeekendSystem.IsWeekend(new DateTime(2021, 10, 20), "AT");
            Assert.IsFalse(isPublicHoliday);

            isPublicHoliday = WeekendSystem.IsWeekend(new DateTime(2021, 10, 24), CountryCode.AT);
            Assert.IsTrue(isPublicHoliday);

            isPublicHoliday = WeekendSystem.IsWeekend(new DateTime(2021, 10, 24), "AT");
            Assert.IsTrue(isPublicHoliday);
        }

        [TestMethod]
        public void CheckIsWeekendUnitedArabEmirates()
        {
            // Saturday and Sunday since 2022-01-01
            Assert.IsFalse(WeekendSystem.IsWeekend(new DateTime(2026, 12, 11), CountryCode.AE)); // Friday
            Assert.IsTrue(WeekendSystem.IsWeekend(new DateTime(2026, 12, 12), CountryCode.AE)); // Saturday
            Assert.IsTrue(WeekendSystem.IsWeekend(new DateTime(2026, 12, 13), CountryCode.AE)); // Sunday
            Assert.IsFalse(WeekendSystem.IsWeekend(new DateTime(2026, 12, 14), CountryCode.AE)); // Monday
        }
    }
}
