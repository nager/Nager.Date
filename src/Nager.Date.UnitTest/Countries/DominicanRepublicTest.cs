using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nager.Date.Extensions;
using System;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    /// <summary>
    /// Expected dates are taken from the annual holiday lists of the Ministerio de Trabajo
    /// (2020-2027 from mt.gob.do and presidencia.gob.do, 2011-2019 as published in the press),
    /// Law 139-97 (Gaceta Oficial No. 9957, in force since 27 June 1997)
    /// and the ruling of the Suprema Corte de Justicia of 20 February 2008 about 16 August.
    /// </summary>
    [TestClass]
    public class DominicanRepublicTest() : BaseTest(CountryCode.DO)
    {
        #region Fixed public holidays

        [TestMethod]
        [DataRow(2011, 2011, 1, 1)]
        [DataRow(2012, 2012, 1, 1)]
        [DataRow(2013, 2013, 1, 1)]
        [DataRow(2014, 2014, 1, 1)]
        [DataRow(2015, 2015, 1, 1)]
        [DataRow(2016, 2016, 1, 1)]
        [DataRow(2017, 2017, 1, 1)]
        [DataRow(2018, 2018, 1, 1)]
        [DataRow(2019, 2019, 1, 1)]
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
        [DataRow(2011, 2011, 1, 21)]
        [DataRow(2012, 2012, 1, 21)]
        [DataRow(2013, 2013, 1, 21)]
        [DataRow(2014, 2014, 1, 21)]
        [DataRow(2015, 2015, 1, 21)]
        [DataRow(2016, 2016, 1, 21)]
        [DataRow(2017, 2017, 1, 21)]
        [DataRow(2018, 2018, 1, 21)]
        [DataRow(2019, 2019, 1, 21)]
        [DataRow(2020, 2020, 1, 21)]
        [DataRow(2021, 2021, 1, 21)]
        [DataRow(2022, 2022, 1, 21)]
        [DataRow(2023, 2023, 1, 21)]
        [DataRow(2024, 2024, 1, 21)]
        [DataRow(2025, 2025, 1, 21)]
        [DataRow(2026, 2026, 1, 21)]
        [DataRow(2027, 2027, 1, 21)]
        public void TestOurLadyOfAltagracia(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "OURLADYOFALTAGRACIA-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2011, 2011, 2, 27)]
        [DataRow(2012, 2012, 2, 27)]
        [DataRow(2013, 2013, 2, 27)]
        [DataRow(2014, 2014, 2, 27)]
        [DataRow(2015, 2015, 2, 27)]
        [DataRow(2016, 2016, 2, 27)]
        [DataRow(2017, 2017, 2, 27)]
        [DataRow(2018, 2018, 2, 27)]
        [DataRow(2019, 2019, 2, 27)]
        [DataRow(2020, 2020, 2, 27)]
        [DataRow(2021, 2021, 2, 27)]
        [DataRow(2022, 2022, 2, 27)]
        [DataRow(2023, 2023, 2, 27)]
        [DataRow(2024, 2024, 2, 27)]
        [DataRow(2025, 2025, 2, 27)]
        [DataRow(2026, 2026, 2, 27)]
        [DataRow(2027, 2027, 2, 27)]
        public void TestIndependenceDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "INDEPENDENCEDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2011, 2011, 8, 16)]
        [DataRow(2012, 2012, 8, 16)]
        [DataRow(2013, 2013, 8, 16)]
        [DataRow(2014, 2014, 8, 16)]
        [DataRow(2015, 2015, 8, 16)]
        [DataRow(2016, 2016, 8, 16)]
        [DataRow(2017, 2017, 8, 16)]
        [DataRow(2018, 2018, 8, 16)]
        [DataRow(2019, 2019, 8, 16)]
        [DataRow(2020, 2020, 8, 16)]
        [DataRow(2021, 2021, 8, 16)]
        [DataRow(2022, 2022, 8, 16)]
        [DataRow(2023, 2023, 8, 16)]
        [DataRow(2024, 2024, 8, 16)]
        [DataRow(2025, 2025, 8, 16)]
        [DataRow(2026, 2026, 8, 16)]
        [DataRow(2027, 2027, 8, 16)]
        public void TestRestorationDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "RESTORATIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2011, 2011, 9, 24)]
        [DataRow(2012, 2012, 9, 24)]
        [DataRow(2013, 2013, 9, 24)]
        [DataRow(2014, 2014, 9, 24)]
        [DataRow(2015, 2015, 9, 24)]
        [DataRow(2016, 2016, 9, 24)]
        [DataRow(2017, 2017, 9, 24)]
        [DataRow(2018, 2018, 9, 24)]
        [DataRow(2019, 2019, 9, 24)]
        [DataRow(2020, 2020, 9, 24)]
        [DataRow(2021, 2021, 9, 24)]
        [DataRow(2022, 2022, 9, 24)]
        [DataRow(2023, 2023, 9, 24)]
        [DataRow(2024, 2024, 9, 24)]
        [DataRow(2025, 2025, 9, 24)]
        [DataRow(2026, 2026, 9, 24)]
        [DataRow(2027, 2027, 9, 24)]
        public void TestOurLadyOfMercy(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "OURLADYOFMERCY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2011, 2011, 12, 25)]
        [DataRow(2012, 2012, 12, 25)]
        [DataRow(2013, 2013, 12, 25)]
        [DataRow(2014, 2014, 12, 25)]
        [DataRow(2015, 2015, 12, 25)]
        [DataRow(2016, 2016, 12, 25)]
        [DataRow(2017, 2017, 12, 25)]
        [DataRow(2018, 2018, 12, 25)]
        [DataRow(2019, 2019, 12, 25)]
        [DataRow(2020, 2020, 12, 25)]
        [DataRow(2021, 2021, 12, 25)]
        [DataRow(2022, 2022, 12, 25)]
        [DataRow(2023, 2023, 12, 25)]
        [DataRow(2024, 2024, 12, 25)]
        [DataRow(2025, 2025, 12, 25)]
        [DataRow(2026, 2026, 12, 25)]
        [DataRow(2027, 2027, 12, 25)]
        public void TestChristmasDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHRISTMASDAY-01", observedYear, month, day);
        }

        #endregion

        #region Public holidays moved by Law 139-97

        [TestMethod]
        [DataRow(2011, 2011, 1, 10)] //Thursday, moved to the following Monday
        [DataRow(2012, 2012, 1, 9)] //Friday, moved to the following Monday
        [DataRow(2013, 2013, 1, 6)]
        [DataRow(2014, 2014, 1, 6)]
        [DataRow(2015, 2015, 1, 5)] //Tuesday, moved to the preceding Monday
        [DataRow(2016, 2016, 1, 4)] //Wednesday, moved to the preceding Monday
        [DataRow(2017, 2017, 1, 9)] //Friday, moved to the following Monday
        [DataRow(2018, 2018, 1, 6)]
        [DataRow(2019, 2019, 1, 6)]
        [DataRow(2020, 2020, 1, 6)]
        [DataRow(2021, 2021, 1, 4)] //Wednesday, moved to the preceding Monday
        [DataRow(2022, 2022, 1, 10)] //Thursday, moved to the following Monday
        [DataRow(2023, 2023, 1, 9)] //Friday, moved to the following Monday
        [DataRow(2024, 2024, 1, 6)]
        [DataRow(2025, 2025, 1, 6)]
        [DataRow(2026, 2026, 1, 5)] //Tuesday, moved to the preceding Monday
        [DataRow(2027, 2027, 1, 4)] //Wednesday, moved to the preceding Monday
        public void TestDayOfKings(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "DAYOFKINGS-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2011, 2011, 1, 24)] //Wednesday, moved to the preceding Monday
        [DataRow(2012, 2012, 1, 30)] //Thursday, moved to the following Monday
        [DataRow(2013, 2013, 1, 26)]
        [DataRow(2014, 2014, 1, 26)]
        [DataRow(2015, 2015, 1, 26)]
        [DataRow(2016, 2016, 1, 25)] //Tuesday, moved to the preceding Monday
        [DataRow(2017, 2017, 1, 30)] //Thursday, moved to the following Monday
        [DataRow(2018, 2018, 1, 29)] //Friday, moved to the following Monday
        [DataRow(2019, 2019, 1, 26)]
        [DataRow(2020, 2020, 1, 26)]
        [DataRow(2021, 2021, 1, 25)] //Tuesday, moved to the preceding Monday
        [DataRow(2022, 2022, 1, 24)] //Wednesday, moved to the preceding Monday
        [DataRow(2023, 2023, 1, 30)] //Thursday, moved to the following Monday
        [DataRow(2024, 2024, 1, 29)] //Friday, moved to the following Monday
        [DataRow(2025, 2025, 1, 26)]
        [DataRow(2026, 2026, 1, 26)]
        [DataRow(2027, 2027, 1, 25)] //Tuesday, moved to the preceding Monday
        public void TestDuartesBirthday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "DUARTESBIRTHDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2011, 2011, 5, 2)] //Sunday, moved to the following Monday
        [DataRow(2012, 2012, 4, 30)] //Tuesday, moved to the preceding Monday
        [DataRow(2013, 2013, 4, 29)] //Wednesday, moved to the preceding Monday
        [DataRow(2014, 2014, 5, 5)] //Thursday, moved to the following Monday
        [DataRow(2015, 2015, 5, 4)] //Friday, moved to the following Monday
        [DataRow(2016, 2016, 5, 2)] //Sunday, moved to the following Monday
        [DataRow(2017, 2017, 5, 1)]
        [DataRow(2018, 2018, 4, 30)] //Tuesday, moved to the preceding Monday
        [DataRow(2019, 2019, 4, 29)] //Wednesday, moved to the preceding Monday
        [DataRow(2020, 2020, 5, 4)] //Friday, moved to the following Monday
        [DataRow(2021, 2021, 5, 1)]
        [DataRow(2022, 2022, 5, 2)] //Sunday, moved to the following Monday
        [DataRow(2023, 2023, 5, 1)]
        [DataRow(2024, 2024, 4, 29)] //Wednesday, moved to the preceding Monday
        [DataRow(2025, 2025, 5, 5)] //Thursday, moved to the following Monday
        [DataRow(2026, 2026, 5, 4)] //Friday, moved to the following Monday
        [DataRow(2027, 2027, 5, 1)]
        public void TestLabourDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LABOURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2011, 2011, 11, 6)]
        [DataRow(2012, 2012, 11, 5)] //Tuesday, moved to the preceding Monday
        [DataRow(2013, 2013, 11, 4)] //Wednesday, moved to the preceding Monday
        [DataRow(2014, 2014, 11, 10)] //Thursday, moved to the following Monday
        [DataRow(2015, 2015, 11, 9)] //Friday, moved to the following Monday
        [DataRow(2016, 2016, 11, 6)]
        [DataRow(2017, 2017, 11, 6)]
        [DataRow(2018, 2018, 11, 5)] //Tuesday, moved to the preceding Monday
        [DataRow(2019, 2019, 11, 4)] //Wednesday, moved to the preceding Monday
        [DataRow(2020, 2020, 11, 9)] //Friday, moved to the following Monday
        [DataRow(2021, 2021, 11, 6)]
        [DataRow(2022, 2022, 11, 6)]
        [DataRow(2023, 2023, 11, 6)]
        [DataRow(2024, 2024, 11, 4)] //Wednesday, moved to the preceding Monday
        [DataRow(2025, 2025, 11, 10)] //Thursday, moved to the following Monday
        [DataRow(2026, 2026, 11, 9)] //Friday, moved to the following Monday
        [DataRow(2027, 2027, 11, 6)]
        public void TestConstitutionDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CONSTITUTIONDAY-01", observedYear, month, day);
        }

        #endregion

        #region Law 139-97 history

        [TestMethod]
        [DataRow(1981, 1981, 1, 6)] //Tuesday, Law 139-97 not yet in force
        [DataRow(1995, 1995, 1, 6)] //Friday, Law 139-97 not yet in force
        [DataRow(1998, 1998, 1, 5)] //Tuesday, moved to the preceding Monday
        public void TestDayOfKingsLaw13997(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "DAYOFKINGS-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1995, 1995, 1, 26)] //Thursday, Law 139-97 not yet in force
        [DataRow(1996, 1996, 1, 26)] //Friday, Law 139-97 not yet in force
        [DataRow(1999, 1999, 1, 25)] //Tuesday, moved to the preceding Monday
        public void TestDuartesBirthdayLaw13997(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "DUARTESBIRTHDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1994, 1994, 5, 1)] //Sunday, Law 139-97 not yet in force
        [DataRow(1996, 1996, 5, 1)] //Wednesday, Law 139-97 not yet in force
        [DataRow(1997, 1997, 5, 1)] //Thursday, Law 139-97 in force only since 27 June 1997
        [DataRow(1998, 1998, 5, 4)] //Friday, moved to the following Monday
        [DataRow(2005, 2005, 5, 2)] //Sunday, moved to the following Monday
        public void TestLabourDayLaw13997(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LABOURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1996, 1996, 11, 6)] //Wednesday, Law 139-97 not yet in force
        [DataRow(1997, 1997, 11, 10)] //Thursday, moved to the following Monday
        [DataRow(1998, 1998, 11, 9)] //Friday, moved to the following Monday
        public void TestConstitutionDayLaw13997(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CONSTITUTIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1996, 1996, 8, 16)] //Friday, Law 139-97 not yet in force
        [DataRow(2000, 2000, 8, 16)] //Wednesday, not moved because of the start of a constitutional period
        [DataRow(2001, 2001, 8, 20)] //Thursday, moved to the following Monday
        [DataRow(2002, 2002, 8, 19)] //Friday, moved to the following Monday
        [DataRow(2004, 2004, 8, 16)] //Monday, start of a constitutional period
        [DataRow(2005, 2005, 8, 15)] //Tuesday, moved to the preceding Monday
        [DataRow(2006, 2006, 8, 14)] //Wednesday, moved to the preceding Monday
        [DataRow(2007, 2007, 8, 20)] //Thursday, moved to the following Monday
        [DataRow(2011, 2011, 8, 16)] //Tuesday, not moved since the Supreme Court ruling of 20 February 2008
        [DataRow(2012, 2012, 8, 16)] //Thursday, not moved since the Supreme Court ruling of 20 February 2008
        public void TestRestorationDayLaw13997(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "RESTORATIONDAY-01", observedYear, month, day);
        }

        #endregion

        #region Easter based public holidays

        [TestMethod]
        [DataRow(2011, 2011, 4, 22)]
        [DataRow(2012, 2012, 4, 6)]
        [DataRow(2013, 2013, 3, 29)]
        [DataRow(2014, 2014, 4, 18)]
        [DataRow(2015, 2015, 4, 3)]
        [DataRow(2016, 2016, 3, 25)]
        [DataRow(2017, 2017, 4, 14)]
        [DataRow(2018, 2018, 3, 30)]
        [DataRow(2019, 2019, 4, 19)]
        [DataRow(2020, 2020, 4, 10)]
        [DataRow(2021, 2021, 4, 2)]
        [DataRow(2022, 2022, 4, 15)]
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
        [DataRow(2011, 2011, 6, 23)]
        [DataRow(2012, 2012, 6, 7)]
        [DataRow(2013, 2013, 5, 30)]
        [DataRow(2014, 2014, 6, 19)]
        [DataRow(2015, 2015, 6, 4)]
        [DataRow(2016, 2016, 5, 26)]
        [DataRow(2017, 2017, 6, 15)]
        [DataRow(2018, 2018, 5, 31)]
        [DataRow(2019, 2019, 6, 20)]
        [DataRow(2020, 2020, 6, 11)]
        [DataRow(2021, 2021, 6, 3)]
        [DataRow(2022, 2022, 6, 16)]
        [DataRow(2023, 2023, 6, 8)]
        [DataRow(2024, 2024, 5, 30)]
        [DataRow(2025, 2025, 6, 19)]
        [DataRow(2026, 2026, 6, 4)]
        [DataRow(2027, 2027, 5, 27)]
        public void TestCorpusChristi(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CCORPUSCHRISTI-01", observedYear, month, day);
        }

        #endregion

        #region Not a public holiday

        [TestMethod]
        [DataRow(2011)]
        [DataRow(2023)]
        [DataRow(2026)]
        [DataRow(2027)]
        public void TestMothersDayIsNotAPublicHoliday(int year)
        {
            //Mother's Day (last Sunday in May) is not part of the official holiday lists of the Ministerio de Trabajo
            this.AssertNoHoliday(year, "MOTHERSDAY-01");
        }

        #endregion

        #region Public holidays per year

        [TestMethod]
        [DataRow(2011)]
        [DataRow(2016)]
        [DataRow(2022)]
        [DataRow(2026)]
        [DataRow(2027)]
        public void TestPublicHolidayCount(int year)
        {
            //12 holidays according to the annual holiday lists of the Ministerio de Trabajo
            var publicHolidays = HolidaySystem.GetHolidays(year, CountryCode.DO)
                .Where(o => o.HolidayTypes.HasFlag(Models.HolidayTypes.Public) && o.NationalHoliday)
                .ToArray();

            Assert.HasCount(12, publicHolidays);
        }

        #endregion

        [TestMethod]
        [DataRow(2026, 11, 2, false)]
        [DataRow(2026, 11, 3, false)]
        [DataRow(2026, 11, 4, false)]
        [DataRow(2026, 11, 5, false)]
        [DataRow(2026, 11, 6, false)]
        [DataRow(2026, 11, 7, true)]
        [DataRow(2026, 11, 8, true)]
        public void ChecksThatUniversalWeekendIsUsed(int year, int month, int day, bool expectedIsWeekend)
        {
            var date = new DateTime(year, month, day);
            var isWeekend = date.IsWeekend(CountryCode.DO);
            Assert.AreEqual(expectedIsWeekend, isWeekend);
        }
    }
}
