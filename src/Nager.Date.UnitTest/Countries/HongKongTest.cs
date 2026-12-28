using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    /// <summary>
    /// Expected dates are taken from the lists of general holidays published by the Hong Kong Government:
    /// the yearly press releases "General holidays for [year] published" (https://www.info.gov.hk, years 2000-2021)
    /// and the GovHK pages "General holidays for [year]" (https://www.gov.hk, years 2022-2027), see the list below.
    /// The lists name the day that is actually observed, the tests therefore check the observed date.
    /// The provider matches these lists from 1999 onwards. For 1998 only the Ching Ming Festival is checked.
    ///
    /// 1998: https://www.legco.gov.hk/yr98-99/english/bc/bc51/general/01_brf.pdf (Annex B)
    /// 1999: https://www.legco.gov.hk/yr98-99/english/bc/bc51/papers/p66e01.pdf
    /// 2000: https://www.info.gov.hk/gia/general/199905/07/0507070.htm
    /// 2001: https://www.info.gov.hk/gia/general/200005/05/0505100.htm
    /// 2002: https://www.info.gov.hk/gia/general/200104/20/0420135.htm
    /// 2003: https://www.info.gov.hk/gia/general/200204/12/0412102.htm
    /// 2004: https://www.info.gov.hk/gia/general/200304/04/0404132.htm
    /// 2005: https://www.info.gov.hk/gia/general/200404/02/0402109.htm
    /// 2006: https://www.info.gov.hk/gia/general/200504/15/04150111.htm
    /// 2007: https://www.info.gov.hk/gia/general/200604/07/P200604070116.htm
    /// 2008: https://www.info.gov.hk/gia/general/200704/13/P200704130119.htm
    /// 2009: https://www.info.gov.hk/gia/general/200804/11/P200804110164.htm
    /// 2010: https://www.info.gov.hk/gia/general/200904/24/P200904230161.htm
    /// 2011: https://www.info.gov.hk/gia/general/201005/07/P201005070112.htm
    /// 2012: https://www.info.gov.hk/gia/general/201105/06/P201105050099.htm
    /// 2013: https://www.info.gov.hk/gia/general/201204/27/P201204270212.htm
    /// 2014: https://www.info.gov.hk/gia/general/201304/19/P201304190191.htm
    /// 2015: https://www.info.gov.hk/gia/general/201404/25/P201404250258.htm
    /// 2016: https://www.info.gov.hk/gia/general/201505/08/P201505080394.htm
    /// 2017: https://www.info.gov.hk/gia/general/201604/29/P201604290297.htm
    /// 2018: https://www.info.gov.hk/gia/general/201705/05/P2017050500287.htm
    /// 2019: https://www.info.gov.hk/gia/general/201805/11/P2018050800722.htm
    /// 2020: https://www.info.gov.hk/gia/general/201905/17/P2019050800693.htm
    /// 2021: https://www.info.gov.hk/gia/general/202005/15/P2020051300631.htm
    /// 2022: https://www.gov.hk/en/about/abouthk/holiday/2022.htm
    /// 2023: https://www.gov.hk/en/about/abouthk/holiday/2023.htm
    /// 2024: https://www.gov.hk/en/about/abouthk/holiday/2024.htm
    /// 2025: https://www.gov.hk/en/about/abouthk/holiday/2025.htm
    /// 2026: https://www.gov.hk/en/about/abouthk/holiday/2026.htm
    /// 2027: https://www.gov.hk/en/about/abouthk/holiday/2027.htm
    /// </summary>
    [TestClass]
    public class HongKongTest() : BaseTest(CountryCode.HK)
    {
        #region Fixed public holidays

        [TestMethod]
        [DataRow(2006, 2006, 1, 2)] //The day following the first day of January
        [DataRow(2007, 2007, 1, 1)]
        [DataRow(2008, 2008, 1, 1)]
        [DataRow(2009, 2009, 1, 1)]
        [DataRow(2010, 2010, 1, 1)]
        [DataRow(2011, 2011, 1, 1)]
        [DataRow(2012, 2012, 1, 2)] //The day following the first day of January
        [DataRow(2013, 2013, 1, 1)]
        [DataRow(2014, 2014, 1, 1)]
        [DataRow(2015, 2015, 1, 1)]
        [DataRow(2016, 2016, 1, 1)]
        [DataRow(2017, 2017, 1, 2)] //The day following the first day of January
        [DataRow(2018, 2018, 1, 1)]
        [DataRow(2019, 2019, 1, 1)]
        [DataRow(2020, 2020, 1, 1)]
        [DataRow(2021, 2021, 1, 1)]
        [DataRow(2022, 2022, 1, 1)]
        [DataRow(2023, 2023, 1, 2)] //The day following the first day of January
        [DataRow(2024, 2024, 1, 1)]
        [DataRow(2025, 2025, 1, 1)]
        [DataRow(2026, 2026, 1, 1)]
        [DataRow(2027, 2027, 1, 1)]
        public void TestNewYearsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NEWYEARSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2006, 2006, 5, 1)]
        [DataRow(2007, 2007, 5, 1)]
        [DataRow(2008, 2008, 5, 1)]
        [DataRow(2009, 2009, 5, 1)]
        [DataRow(2010, 2010, 5, 1)]
        [DataRow(2011, 2011, 5, 2)] //The day following Labour Day
        [DataRow(2012, 2012, 5, 1)]
        [DataRow(2013, 2013, 5, 1)]
        [DataRow(2014, 2014, 5, 1)]
        [DataRow(2015, 2015, 5, 1)]
        [DataRow(2016, 2016, 5, 2)] //The day following the Labour Day
        [DataRow(2017, 2017, 5, 1)]
        [DataRow(2018, 2018, 5, 1)]
        [DataRow(2019, 2019, 5, 1)]
        [DataRow(2020, 2020, 5, 1)]
        [DataRow(2021, 2021, 5, 1)]
        [DataRow(2022, 2022, 5, 2)] //The day following Labour Day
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
        [DataRow(2006, 2006, 7, 1)]
        [DataRow(2007, 2007, 7, 2)] //The day following Hong Kong Special Administrative Region Establishment Day
        [DataRow(2008, 2008, 7, 1)]
        [DataRow(2009, 2009, 7, 1)]
        [DataRow(2010, 2010, 7, 1)]
        [DataRow(2011, 2011, 7, 1)]
        [DataRow(2012, 2012, 7, 2)] //The day following Hong Kong Special Administrative Region Establishment Day
        [DataRow(2013, 2013, 7, 1)]
        [DataRow(2014, 2014, 7, 1)]
        [DataRow(2015, 2015, 7, 1)]
        [DataRow(2016, 2016, 7, 1)]
        [DataRow(2017, 2017, 7, 1)]
        [DataRow(2018, 2018, 7, 2)] //The day following Hong Kong Special Administrative Region Establishment Day
        [DataRow(2019, 2019, 7, 1)]
        [DataRow(2020, 2020, 7, 1)]
        [DataRow(2021, 2021, 7, 1)]
        [DataRow(2022, 2022, 7, 1)]
        [DataRow(2023, 2023, 7, 1)]
        [DataRow(2024, 2024, 7, 1)]
        [DataRow(2025, 2025, 7, 1)]
        [DataRow(2026, 2026, 7, 1)]
        [DataRow(2027, 2027, 7, 1)]
        public void TestEstablishmentDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "SPECIALADMINISTRATIVEREGION-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2006, 2006, 10, 2)] //The day following National Day
        [DataRow(2007, 2007, 10, 1)]
        [DataRow(2008, 2008, 10, 1)]
        [DataRow(2009, 2009, 10, 1)]
        [DataRow(2010, 2010, 10, 1)]
        [DataRow(2011, 2011, 10, 1)]
        [DataRow(2012, 2012, 10, 2)] //The day following National Day, which falls on the day following the Mid-Autumn Festival
        [DataRow(2013, 2013, 10, 1)]
        [DataRow(2014, 2014, 10, 1)]
        [DataRow(2015, 2015, 10, 1)]
        [DataRow(2016, 2016, 10, 1)]
        [DataRow(2017, 2017, 10, 2)] //The day following National Day
        [DataRow(2018, 2018, 10, 1)]
        [DataRow(2019, 2019, 10, 1)]
        [DataRow(2020, 2020, 10, 1)]
        [DataRow(2021, 2021, 10, 1)]
        [DataRow(2022, 2022, 10, 1)]
        [DataRow(2023, 2023, 10, 2)] //The day following National Day
        [DataRow(2024, 2024, 10, 1)]
        [DataRow(2025, 2025, 10, 1)]
        [DataRow(2026, 2026, 10, 1)]
        [DataRow(2027, 2027, 10, 1)]
        public void TestNationalDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NATIONALDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2004, 25, 27)]
        [DataRow(2005, 26, 27)] //The first and the second weekday after Christmas Day
        [DataRow(2006, 25, 26)]
        [DataRow(2007, 25, 26)]
        [DataRow(2008, 25, 26)]
        [DataRow(2009, 25, 26)]
        [DataRow(2010, 25, 27)]
        [DataRow(2011, 26, 27)] //The first and the second weekday after Christmas Day
        [DataRow(2012, 25, 26)]
        [DataRow(2013, 25, 26)]
        [DataRow(2014, 25, 26)]
        [DataRow(2015, 25, 26)]
        [DataRow(2016, 26, 27)] //The first and the second weekday after Christmas Day
        [DataRow(2017, 25, 26)]
        [DataRow(2018, 25, 26)]
        [DataRow(2019, 25, 26)]
        [DataRow(2020, 25, 26)]
        [DataRow(2021, 25, 27)]
        [DataRow(2022, 26, 27)] //The first and the second weekday after Christmas Day
        [DataRow(2023, 25, 26)]
        [DataRow(2024, 25, 26)]
        [DataRow(2025, 25, 26)]
        [DataRow(2026, 25, 26)]
        [DataRow(2027, 25, 27)]
        public void TestChristmasHolidays(int year, int firstDay, int secondDay)
        {
            //Christmas Day and the first weekday after Christmas Day
            var expected = new[] { new DateTime(year, 12, firstDay), new DateTime(year, 12, secondDay) };

            this.AssertObservedDates(year, expected, "CHRISTMASDAY-01", "BOXINGDAY-01");
        }

        #endregion

        #region Lunar calendar based public holidays

        [TestMethod]
        [DataRow(2000, 2, 4, 2, 5, 2, 7)] //Includes the day preceding Lunar New Year's Day
        [DataRow(2003, 1, 31, 2, 1, 2, 3)] //Includes the day preceding Lunar New Year's Day
        [DataRow(2006, 1, 28, 1, 30, 1, 31)] //Includes the day preceding Lunar New Year's Day
        [DataRow(2007, 2, 17, 2, 19, 2, 20)] //Includes the day preceding Lunar New Year's Day
        [DataRow(2008, 2, 7, 2, 8, 2, 9)]
        [DataRow(2009, 1, 26, 1, 27, 1, 28)]
        [DataRow(2010, 2, 13, 2, 15, 2, 16)] //Includes the day preceding Lunar New Year's Day
        [DataRow(2011, 2, 3, 2, 4, 2, 5)]
        [DataRow(2012, 1, 23, 1, 24, 1, 25)]
        [DataRow(2013, 2, 11, 2, 12, 2, 13)] //Includes the fourth day of Lunar New Year
        [DataRow(2014, 1, 31, 2, 1, 2, 3)] //Includes the fourth day of Lunar New Year
        [DataRow(2015, 2, 19, 2, 20, 2, 21)]
        [DataRow(2016, 2, 8, 2, 9, 2, 10)]
        [DataRow(2017, 1, 28, 1, 30, 1, 31)] //Includes the fourth day of Lunar New Year
        [DataRow(2018, 2, 16, 2, 17, 2, 19)] //Includes the fourth day of Lunar New Year
        [DataRow(2019, 2, 5, 2, 6, 2, 7)]
        [DataRow(2020, 1, 25, 1, 27, 1, 28)] //Includes the fourth day of Lunar New Year
        [DataRow(2021, 2, 12, 2, 13, 2, 15)] //Includes the fourth day of Lunar New Year
        [DataRow(2022, 2, 1, 2, 2, 2, 3)]
        [DataRow(2023, 1, 23, 1, 24, 1, 25)] //Includes the fourth day of Lunar New Year
        [DataRow(2024, 2, 10, 2, 12, 2, 13)] //Includes the fourth day of Lunar New Year
        [DataRow(2025, 1, 29, 1, 30, 1, 31)]
        [DataRow(2026, 2, 17, 2, 18, 2, 19)]
        [DataRow(2027, 2, 6, 2, 8, 2, 9)] //Includes the fourth day of Lunar New Year
        public void TestLunarNewYear(int year, int month1, int day1, int month2, int day2, int month3, int day3)
        {
            //The three days of Lunar New Year are checked as a block,
            //the published list does not say which of them a substituted day belongs to
            var expected = new[] { new DateTime(year, month1, day1), new DateTime(year, month2, day2), new DateTime(year, month3, day3) };

            this.AssertObservedDates(year, expected, "LUNARNEWYEAR-01", "LUNARNEWYEAR-02", "LUNARNEWYEAR-03");
        }

        [TestMethod]
        [DataRow(2006, 2006, 5, 5)]
        [DataRow(2007, 2007, 5, 24)]
        [DataRow(2008, 2008, 5, 12)]
        [DataRow(2009, 2009, 5, 2)]
        [DataRow(2010, 2010, 5, 21)]
        [DataRow(2011, 2011, 5, 10)]
        [DataRow(2012, 2012, 4, 28)]
        [DataRow(2013, 2013, 5, 17)]
        [DataRow(2014, 2014, 5, 6)]
        [DataRow(2015, 2015, 5, 25)]
        [DataRow(2016, 2016, 5, 14)]
        [DataRow(2017, 2017, 5, 3)]
        [DataRow(2018, 2018, 5, 22)]
        [DataRow(2019, 2019, 5, 13)] //The day following the Birthday of the Buddha
        [DataRow(2020, 2020, 4, 30)]
        [DataRow(2021, 2021, 5, 19)]
        [DataRow(2022, 2022, 5, 9)] //The day following the Birthday of the Buddha
        [DataRow(2023, 2023, 5, 26)]
        [DataRow(2024, 2024, 5, 15)]
        [DataRow(2025, 2025, 5, 5)]
        [DataRow(2026, 2026, 5, 25)] //The day following the Birthday of the Buddha
        [DataRow(2027, 2027, 5, 13)]
        public void TestBuddhasBirthday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "BUDDHASBIRTHDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2006, 2006, 5, 31)]
        [DataRow(2007, 2007, 6, 19)]
        [DataRow(2008, 2008, 6, 9)] //The day following Tuen Ng Festival
        [DataRow(2009, 2009, 5, 28)]
        [DataRow(2010, 2010, 6, 16)]
        [DataRow(2011, 2011, 6, 6)]
        [DataRow(2012, 2012, 6, 23)]
        [DataRow(2013, 2013, 6, 12)]
        [DataRow(2014, 2014, 6, 2)]
        [DataRow(2015, 2015, 6, 20)]
        [DataRow(2016, 2016, 6, 9)]
        [DataRow(2017, 2017, 5, 30)]
        [DataRow(2018, 2018, 6, 18)]
        [DataRow(2019, 2019, 6, 7)]
        [DataRow(2020, 2020, 6, 25)]
        [DataRow(2021, 2021, 6, 14)]
        [DataRow(2022, 2022, 6, 3)]
        [DataRow(2023, 2023, 6, 22)]
        [DataRow(2024, 2024, 6, 10)]
        [DataRow(2025, 2025, 5, 31)]
        [DataRow(2026, 2026, 6, 19)]
        [DataRow(2027, 2027, 6, 9)]
        public void TestTuenNgFestival(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "DRAGONBOATFESTIVAL-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2002, 2002, 9, 21)] //The Chinese Mid-Autumn Festival
        [DataRow(2006, 2006, 10, 7)]
        [DataRow(2007, 2007, 9, 26)]
        [DataRow(2008, 2008, 9, 15)]
        [DataRow(2009, 2009, 10, 3)] //The Chinese Mid-Autumn Festival
        [DataRow(2010, 2010, 9, 23)]
        [DataRow(2011, 2011, 9, 13)]
        [DataRow(2012, 2012, 10, 1)]
        [DataRow(2013, 2013, 9, 20)]
        [DataRow(2014, 2014, 9, 9)]
        [DataRow(2015, 2015, 9, 28)]
        [DataRow(2016, 2016, 9, 16)]
        [DataRow(2017, 2017, 10, 5)]
        [DataRow(2018, 2018, 9, 25)]
        [DataRow(2019, 2019, 9, 14)]
        [DataRow(2020, 2020, 10, 2)]
        [DataRow(2021, 2021, 9, 22)]
        [DataRow(2022, 2022, 9, 12)] //The second day following the Chinese Mid-Autumn Festival
        [DataRow(2023, 2023, 9, 30)]
        [DataRow(2024, 2024, 9, 18)]
        [DataRow(2025, 2025, 10, 7)]
        [DataRow(2026, 2026, 9, 26)]
        [DataRow(2027, 2027, 9, 16)]
        public void TestDayFollowingMidAutumnFestival(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "DAYAFTERMIDAUTUMNFESTIVAL-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2006, 2006, 10, 30)]
        [DataRow(2007, 2007, 10, 19)]
        [DataRow(2008, 2008, 10, 7)]
        [DataRow(2009, 2009, 10, 26)]
        [DataRow(2010, 2010, 10, 16)]
        [DataRow(2011, 2011, 10, 5)]
        [DataRow(2012, 2012, 10, 23)]
        [DataRow(2013, 2013, 10, 14)] //The day following Chung Yeung Festival
        [DataRow(2014, 2014, 10, 2)]
        [DataRow(2015, 2015, 10, 21)]
        [DataRow(2016, 2016, 10, 10)] //The day following the Chung Yeung Festival
        [DataRow(2017, 2017, 10, 28)]
        [DataRow(2018, 2018, 10, 17)]
        [DataRow(2019, 2019, 10, 7)]
        [DataRow(2020, 2020, 10, 26)] //The day following Chung Yeung Festival
        [DataRow(2021, 2021, 10, 14)]
        [DataRow(2022, 2022, 10, 4)]
        [DataRow(2023, 2023, 10, 23)]
        [DataRow(2024, 2024, 10, 11)]
        [DataRow(2025, 2025, 10, 29)]
        [DataRow(2026, 2026, 10, 19)] //The day following Chung Yeung Festival
        [DataRow(2027, 2027, 10, 8)]
        public void TestChungYeungFestival(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHUNGYEUNGFESTIVAL-01", observedYear, month, day);
        }

        #endregion

        #region Solar term based public holidays

        [TestMethod]
        [DataRow(1998, 1998, 4, 6)] //The day following the Ching Ming Festival
        [DataRow(1999, 1999, 4, 6)] //The day following Ching Ming Festival, which falls on Easter Monday
        [DataRow(2000, 2000, 4, 4)]
        [DataRow(2001, 2001, 4, 5)]
        [DataRow(2002, 2002, 4, 5)]
        [DataRow(2003, 2003, 4, 5)]
        [DataRow(2004, 2004, 4, 5)] //The day following Ching Ming Festival
        [DataRow(2005, 2005, 4, 5)]
        [DataRow(2006, 2006, 4, 5)]
        [DataRow(2007, 2007, 4, 5)]
        [DataRow(2008, 2008, 4, 4)]
        [DataRow(2009, 2009, 4, 4)]
        [DataRow(2010, 2010, 4, 6)] //The day following Ching Ming Festival, which falls on Easter Monday
        [DataRow(2011, 2011, 4, 5)]
        [DataRow(2012, 2012, 4, 4)]
        [DataRow(2013, 2013, 4, 4)]
        [DataRow(2014, 2014, 4, 5)]
        [DataRow(2015, 2015, 4, 6)] //The day following Ching Ming Festival
        [DataRow(2016, 2016, 4, 4)]
        [DataRow(2017, 2017, 4, 4)]
        [DataRow(2018, 2018, 4, 5)]
        [DataRow(2019, 2019, 4, 5)]
        [DataRow(2020, 2020, 4, 4)]
        [DataRow(2021, 2021, 4, 5)] //The day following Ching Ming Festival
        [DataRow(2022, 2022, 4, 5)]
        [DataRow(2023, 2023, 4, 5)]
        [DataRow(2024, 2024, 4, 4)]
        [DataRow(2025, 2025, 4, 4)]
        [DataRow(2026, 2026, 4, 6)] //The day following Ching Ming Festival
        [DataRow(2027, 2027, 4, 5)]
        public void TestChingMingFestival(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHINGMINGFESTIVAL-01", observedYear, month, day);
        }

        //Dates from the Gregorian-Lunar Calendar Conversion Tables of the Hong Kong Observatory
        //https://www.hko.gov.hk/en/gts/time/conversion.htm
        [TestMethod]
        [DataRow(1902, 6)]
        [DataRow(1943, 6)] //Last year on 6 April
        [DataRow(1944, 5)]
        [DataRow(1975, 5)]
        [DataRow(1976, 4)] //First year on 4 April
        [DataRow(2015, 5)]
        [DataRow(2021, 4)]
        [DataRow(2026, 5)]
        [DataRow(2027, 5)]
        [DataRow(2028, 4)]
        [DataRow(2030, 5)]
        [DataRow(2071, 5)]
        [DataRow(2072, 4)]
        [DataRow(2099, 4)]
        [DataRow(2100, 5)] //Not a leap year
        public void TestChingMingFestivalDate(int year, int day)
        {
            var holiday = HolidaySystem.GetHolidays(year, CountryCode.HK).Single(o => o.Id.EndsWith("CHINGMINGFESTIVAL-01"));

            Assert.AreEqual(new DateTime(year, 4, day), holiday.Date);
        }

        [TestMethod]
        [DataRow(1999, 4, 6, 4, 5)] //Falls on Easter Monday
        [DataRow(2010, 4, 6, 4, 5)] //Falls on Easter Monday
        [DataRow(2026, 4, 6, 4, 7)] //Falls on Easter Sunday
        [DataRow(2037, 4, 7, 4, 6)] //Falls on the day following Good Friday
        [DataRow(2042, 4, 8, 4, 7)] //Falls on Good Friday
        public void TestChingMingFestivalAndEasterOnDifferentDays(int year, int month, int day, int easterMondayMonth, int easterMondayDay)
        {
            this.AssertObservedDate(year, "CHINGMINGFESTIVAL-01", year, month, day);
            this.AssertObservedDate(year, "EASTERMONDAY-01", year, easterMondayMonth, easterMondayDay);

            var observedDates = HolidaySystem.GetHolidays(year, CountryCode.HK)
                .Where(o => o.ObservedDate.Month is 3 or 4)
                .Select(o => o.ObservedDate)
                .ToArray();

            CollectionAssert.AllItemsAreUnique(observedDates);
        }

        [TestMethod]
        [DataRow(1980, 4)] //Falls on Good Friday
        [DataRow(1985, 5)] //Falls on Good Friday
        [DataRow(1988, 4)] //Falls on Easter Monday
        public void TestChingMingFestivalIsNotMovedByEasterBefore1999(int year, int day)
        {
            //There was no fixed substitution rule, the date set by the yearly order is not known
            this.AssertObservedDate(year, "CHINGMINGFESTIVAL-01", year, 4, day);
        }

        #endregion

        #region Easter based public holidays

        [TestMethod]
        [DataRow(2006, 2006, 4, 14)]
        [DataRow(2007, 2007, 4, 6)]
        [DataRow(2008, 2008, 3, 21)]
        [DataRow(2009, 2009, 4, 10)]
        [DataRow(2010, 2010, 4, 2)]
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
        [DataRow(2006, 2006, 4, 15)]
        [DataRow(2007, 2007, 4, 7)]
        [DataRow(2008, 2008, 3, 22)]
        [DataRow(2009, 2009, 4, 11)]
        [DataRow(2010, 2010, 4, 3)]
        [DataRow(2011, 2011, 4, 23)]
        [DataRow(2012, 2012, 4, 7)]
        [DataRow(2013, 2013, 3, 30)]
        [DataRow(2014, 2014, 4, 19)]
        [DataRow(2015, 2015, 4, 4)]
        [DataRow(2016, 2016, 3, 26)]
        [DataRow(2017, 2017, 4, 15)]
        [DataRow(2018, 2018, 3, 31)]
        [DataRow(2019, 2019, 4, 20)]
        [DataRow(2020, 2020, 4, 11)]
        [DataRow(2021, 2021, 4, 3)]
        [DataRow(2022, 2022, 4, 16)]
        [DataRow(2023, 2023, 4, 8)]
        [DataRow(2024, 2024, 3, 30)]
        [DataRow(2025, 2025, 4, 19)]
        [DataRow(2026, 2026, 4, 4)]
        [DataRow(2027, 2027, 3, 27)]
        public void TestDayFollowingGoodFriday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHOLYSATURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(1999, 1999, 4, 5)]
        [DataRow(2006, 2006, 4, 17)]
        [DataRow(2007, 2007, 4, 9)]
        [DataRow(2008, 2008, 3, 24)]
        [DataRow(2009, 2009, 4, 13)]
        [DataRow(2010, 2010, 4, 5)]
        [DataRow(2011, 2011, 4, 25)]
        [DataRow(2012, 2012, 4, 9)]
        [DataRow(2013, 2013, 4, 1)]
        [DataRow(2014, 2014, 4, 21)]
        [DataRow(2015, 2015, 4, 7)] //The day following Easter Monday
        [DataRow(2016, 2016, 3, 28)]
        [DataRow(2017, 2017, 4, 17)]
        [DataRow(2018, 2018, 4, 2)]
        [DataRow(2019, 2019, 4, 22)]
        [DataRow(2020, 2020, 4, 13)]
        [DataRow(2021, 2021, 4, 6)] //The day following Easter Monday
        [DataRow(2022, 2022, 4, 18)]
        [DataRow(2023, 2023, 4, 10)]
        [DataRow(2024, 2024, 4, 1)]
        [DataRow(2025, 2025, 4, 21)]
        [DataRow(2026, 2026, 4, 7)] //The day following Easter Monday
        [DataRow(2027, 2027, 3, 29)]
        public void TestEasterMonday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CEASTERMONDAY-01", observedYear, month, day);
        }

        #endregion

        #region Lunar dates in leap years

        [TestMethod]
        [DataRow(2006, "BUDDHASBIRTHDAY-01", 5, 5)] //Leap 7th month, after the holiday
        [DataRow(2006, "DRAGONBOATFESTIVAL-01", 5, 31)] //Leap 7th month, after the holiday
        [DataRow(2006, "DAYAFTERMIDAUTUMNFESTIVAL-01", 10, 7)] //Leap 7th month
        [DataRow(2006, "CHUNGYEUNGFESTIVAL-01", 10, 30)] //Leap 7th month
        [DataRow(2012, "BUDDHASBIRTHDAY-01", 4, 28)] //Leap 4th month, after the holiday
        [DataRow(2012, "DRAGONBOATFESTIVAL-01", 6, 23)] //Leap 4th month
        [DataRow(2020, "DRAGONBOATFESTIVAL-01", 6, 25)] //Leap 4th month
        [DataRow(2020, "CHUNGYEUNGFESTIVAL-01", 10, 25)] //Leap 4th month
        public void TestLunarDateInLeapYear(int year, string holidayId, int month, int day)
        {
            var holiday = HolidaySystem.GetHolidays(year, CountryCode.HK).Single(o => o.Id.EndsWith(holidayId));

            Assert.AreEqual(new DateTime(year, month, day), holiday.Date);
        }

        #endregion

        [TestMethod]
        public void TestGeneralHolidaysAreOnDifferentWeekdays()
        {
            //The General Holidays Ordinance (Cap. 149) provides 17 general holidays a year in addition to Sundays,
            //1999 and 2015 had one more
            for (var year = 1999; year <= 2100; year++)
            {
                var observedDates = HolidaySystem.GetHolidays(year, CountryCode.HK)
                    .Select(o => o.ObservedDate)
                    .Where(o => o.DayOfWeek != DayOfWeek.Sunday)
                    .Distinct();

                var expectedCount = year is 1999 or 2015 ? 18 : 17;

                Assert.AreEqual(expectedCount, observedDates.Count(), $"Year {year}");
            }
        }

        [TestMethod]
        [DataRow(1999, 12, 31)] //https://www.legco.gov.hk/yr99-00/english/subleg/negative/ln191-e.pdf
        [DataRow(2015, 9, 3)] //https://www.legco.gov.hk/yr14-15/english/ord/ord009-2015-e.pdf
        public void TestSpecialHoliday(int year, int month, int day)
        {
            this.AssertObservedDate(year, "SPECIALHOLIDAY-01", year, month, day);
        }

        [TestMethod]
        [DataRow(1998)]
        [DataRow(2000)]
        [DataRow(2014)]
        [DataRow(2016)]
        public void TestNoSpecialHoliday(int year)
        {
            this.AssertNoHoliday(year, "SPECIALHOLIDAY-01");
        }

        private void AssertObservedDates(int year, DateTime[] expectedObservedDates, params string[] holidayIds)
        {
            var observedDates = HolidaySystem.GetHolidays(year, CountryCode.HK)
                .Where(o => holidayIds.Any(holidayId => o.Id.EndsWith(holidayId)))
                .Select(o => o.ObservedDate)
                .OrderBy(o => o)
                .ToArray();

            CollectionAssert.AreEqual(expectedObservedDates, observedDates);
        }
    }
}
