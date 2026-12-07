using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    [TestClass]
    public class IndonesiaTest() : BaseTest(CountryCode.ID)
    {
        //Sources: Keppres 19/2002 (Chinese New Year), Keppres 8/2024 (2024), SKB 3 Menteri 2007-2012 and 2014-2027 (see GetSources)

        [TestMethod]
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
        [DataRow(2023, 2023, 4, 7)]
        [DataRow(2024, 2024, 3, 29)]
        [DataRow(2025, 2025, 4, 18)]
        [DataRow(2026, 2026, 4, 3)]
        [DataRow(2027, 2027, 3, 26)]
        public void TestGoodFriday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CGOODFRIDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2024, 2024, 3, 31)]
        [DataRow(2025, 2025, 4, 20)]
        [DataRow(2026, 2026, 4, 5)]
        [DataRow(2027, 2027, 3, 28)]
        public void TestEasterSunday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CEASTERSUNDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(2023)]
        public void TestEasterSundayNotBefore2024(int year)
        {
            this.AssertNoHoliday(year, "CEASTERSUNDAY-01");
        }

        [TestMethod]
        [DataRow(2014, 2014, 5, 1)]
        [DataRow(2023, 2023, 5, 1)]
        [DataRow(2024, 2024, 5, 1)]
        [DataRow(2025, 2025, 5, 1)]
        [DataRow(2026, 2026, 5, 1)]
        [DataRow(2027, 2027, 5, 1)]
        public void TestLabourDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LABOURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(2013)]
        public void TestLabourDayNotBefore2014(int year)
        {
            this.AssertNoHoliday(year, "LABOURDAY-01");
        }

        [TestMethod]
        [DataRow(2023, 2023, 5, 18)]
        [DataRow(2024, 2024, 5, 9)]
        [DataRow(2025, 2025, 5, 29)]
        [DataRow(2026, 2026, 5, 14)]
        [DataRow(2027, 2027, 5, 6)]
        public void TestAscensionDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CASCENSIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2017, 2017, 6, 1)]
        [DataRow(2023, 2023, 6, 1)]
        [DataRow(2024, 2024, 6, 1)]
        [DataRow(2025, 2025, 6, 1)]
        [DataRow(2026, 2026, 6, 1)]
        [DataRow(2027, 2027, 6, 1)]
        public void TestPancasilaDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "PANCASILADAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(2016)]
        public void TestPancasilaDayNotBefore2017(int year)
        {
            this.AssertNoHoliday(year, "PANCASILADAY-01");
        }

        [TestMethod]
        [DataRow(2023, 2023, 8, 17)]
        [DataRow(2024, 2024, 8, 17)]
        [DataRow(2025, 2025, 8, 17)]
        [DataRow(2026, 2026, 8, 17)]
        [DataRow(2027, 2027, 8, 17)]
        public void TestIndependenceDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INDEPENDENCEDAY-01", observedYear, month, day);
        }

        [TestMethod]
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
        [DataRow(2016, 15)]
        [DataRow(2025, 17)]
        [DataRow(2026, 17)]
        [DataRow(2027, 18)]
        public void TestNumberOfNationalHolidays(int year, int expectedCount)
        {
            //The SKB 3 Menteri lists 15 national holidays for 2016, 17 for 2025 and 2026 and 18 for 2027
            var holidays = HolidaySystem.GetHolidays(year, CountryCode.ID);
            Assert.AreEqual(expectedCount, holidays.Count());
        }

        [TestMethod]
        [DataRow(2003, 2003, 2, 1)]
        [DataRow(2025, 2025, 1, 29)]
        [DataRow(2026, 2026, 2, 17)]
        [DataRow(2027, 2027, 2, 6)]
        public void TestChineseNewYear(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHINESENEWYEAR-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1980)]
        [DataRow(2002)]
        public void TestChineseNewYearNotBefore2003(int year)
        {
            this.AssertNoHoliday(year, "CHINESENEWYEAR-01");
        }

        [TestMethod]
        [DataRow(2007, 2007, 8, 11)]
        [DataRow(2012, 2012, 6, 17)]
        [DataRow(2014, 2014, 5, 27)]
        [DataRow(2016, 2016, 5, 6)]
        [DataRow(2020, 2020, 3, 22)]
        [DataRow(2024, 2024, 2, 8)]
        [DataRow(2025, 2025, 1, 27)]
        [DataRow(2026, 2026, 1, 16)]
        [DataRow(2027, 2027, 1, 5)]
        public void TestIsraMiraj(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ISRAMIRAJ-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2027, 2027, 12, 26)]
        public void TestIsraMirajSecondOccurrence(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ISRAMIRAJ-02", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2025)]
        [DataRow(2026)]
        public void TestIsraMirajNoSecondOccurrence(int year)
        {
            this.AssertNoHoliday(year, "ISRAMIRAJ-02");
        }

        [TestMethod]
        [DataRow(2007, 2007, 3, 19)]
        [DataRow(2012, 2012, 3, 23)]
        [DataRow(2014, 2014, 3, 31)]
        [DataRow(2016, 2016, 3, 9)]
        [DataRow(2020, 2020, 3, 25)]
        [DataRow(2024, 2024, 3, 11)]
        [DataRow(2025, 2025, 3, 29)]
        [DataRow(2026, 2026, 3, 19)]
        [DataRow(2027, 2027, 3, 8)]
        public void TestDayOfSilence(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "DAYOFSILENCE-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2007, 2007, 10, 13)]
        [DataRow(2009, 2009, 9, 21)]
        [DataRow(2011, 2011, 8, 30)]
        [DataRow(2012, 2012, 8, 19)]
        [DataRow(2014, 2014, 7, 28)]
        [DataRow(2020, 2020, 5, 24)]
        [DataRow(2024, 2024, 4, 10)]
        [DataRow(2025, 2025, 3, 31)]
        [DataRow(2026, 2026, 3, 21)]
        [DataRow(2027, 2027, 3, 10)]
        public void TestEidAlFitrFirstDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "EIDALFITR-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2007, 2007, 10, 14)]
        [DataRow(2009, 2009, 9, 22)]
        [DataRow(2011, 2011, 8, 31)]
        [DataRow(2012, 2012, 8, 20)]
        [DataRow(2014, 2014, 7, 29)]
        [DataRow(2020, 2020, 5, 25)]
        [DataRow(2024, 2024, 4, 11)]
        [DataRow(2025, 2025, 4, 1)]
        [DataRow(2026, 2026, 3, 22)]
        [DataRow(2027, 2027, 3, 11)]
        public void TestEidAlFitrSecondDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "EIDALFITR-02", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2007, 2007, 12, 20)]
        [DataRow(2012, 2012, 10, 26)]
        [DataRow(2014, 2014, 10, 5)]
        [DataRow(2022, 2022, 7, 10)]
        [DataRow(2024, 2024, 6, 17)]
        [DataRow(2025, 2025, 6, 6)]
        [DataRow(2026, 2026, 5, 27)]
        [DataRow(2027, 2027, 5, 17)]
        public void TestEidAlAdha(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "EIDALADHA-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2007, 2007, 6, 1)]
        [DataRow(2012, 2012, 5, 6)]
        [DataRow(2014, 2014, 5, 15)]
        [DataRow(2015, 2015, 6, 2)]
        [DataRow(2016, 2016, 5, 22)]
        [DataRow(2023, 2023, 6, 4)]
        [DataRow(2024, 2024, 5, 23)]
        [DataRow(2025, 2025, 5, 12)]
        [DataRow(2026, 2026, 5, 31)]
        [DataRow(2027, 2027, 5, 20)]
        public void TestVesakDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "VESAKDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2007, 2007, 1, 20)]
        [DataRow(2008, 2008, 1, 10)]
        [DataRow(2012, 2012, 11, 15)]
        [DataRow(2014, 2014, 10, 25)]
        [DataRow(2021, 2021, 8, 11)]
        [DataRow(2024, 2024, 7, 7)]
        [DataRow(2025, 2025, 6, 27)]
        [DataRow(2026, 2026, 6, 16)]
        [DataRow(2027, 2027, 6, 6)]
        public void TestIslamicNewYear(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ISLAMICNEWYEAR-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2007, 2007, 3, 31)]
        [DataRow(2012, 2012, 2, 5)]
        [DataRow(2014, 2014, 1, 14)]
        [DataRow(2015, 2015, 1, 3)]
        [DataRow(2021, 2021, 10, 20)]
        [DataRow(2024, 2024, 9, 16)]
        [DataRow(2025, 2025, 9, 5)]
        [DataRow(2026, 2026, 8, 25)]
        [DataRow(2027, 2027, 8, 15)]
        public void TestProphetMuhammadsBirthday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "PROPHETMUHAMMADSBIRTHDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2008, 2008, 12, 29)]
        public void TestIslamicNewYearSecondOccurrence(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ISLAMICNEWYEAR-02", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2009)]
        [DataRow(2015)]
        public void TestIslamicNewYearNoSecondOccurrence(int year)
        {
            this.AssertNoHoliday(year, "ISLAMICNEWYEAR-02");
        }

        [TestMethod]
        [DataRow(2015, 2015, 12, 24)]
        public void TestProphetMuhammadsBirthdaySecondOccurrence(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "PROPHETMUHAMMADSBIRTHDAY-02", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2014)]
        [DataRow(2016)]
        public void TestProphetMuhammadsBirthdayNoSecondOccurrence(int year)
        {
            this.AssertNoHoliday(year, "PROPHETMUHAMMADSBIRTHDAY-02");
        }
    }
}
