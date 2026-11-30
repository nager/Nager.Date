using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nager.Date.Extensions;
using System;

namespace Nager.Date.UnitTest.Countries
{
    /// <summary>
    /// Expected dates are taken from the yearly holiday notices of the General Office of the State Council
    /// (国务院办公厅关于XXXX年部分节假日安排的通知, https://www.gov.cn, years 2008-2027, see the list below)
    /// and the regulation 全国年节及纪念日放假办法 (State Council Order No. 513, in force since 1 January 2008).
    /// The exact day of the lunar festivals is taken from the Gregorian-Lunar Calendar Conversion Tables
    /// of the Hong Kong Observatory (https://www.hko.gov.hk/en/gts/time/conversion1_text.htm), every such day
    /// lies within the days off of the State Council notice of that year.
    ///
    /// 2008: https://www.gov.cn/zwgk/2007-12/18/content_837184.htm
    /// 2009: https://www.gov.cn/zwgk/2008-12/10/content_1174014.htm
    /// 2010: https://www.gov.cn/zwgk/2009-12/08/content_1482691.htm
    /// 2011: https://www.gov.cn/zwgk/2010-12/10/content_1762643.htm
    /// 2012: https://www.gov.cn/zwgk/2011-12/06/content_2012097.htm
    /// 2013: https://www.gov.cn/zwgk/2012-12/10/content_2286598.htm
    /// 2014: https://www.gov.cn/zwgk/2013-12/11/content_2546204.htm
    /// 2015: https://www.gov.cn/zhengce/content/2014-12/16/content_9302.htm
    /// 2016: https://www.gov.cn/zhengce/content/2015-12/10/content_10394.htm
    /// 2017: https://www.gov.cn/zhengce/content/2016-12/01/content_5141603.htm
    /// 2018: https://www.gov.cn/zhengce/content/2017-11/30/content_5243579.htm
    /// 2019: https://www.gov.cn/zhengce/content/2018-12/06/content_5346276.htm
    /// 2020: https://www.gov.cn/zhengce/content/2019-11/21/content_5454164.htm
    /// 2021: https://www.gov.cn/zhengce/content/2020-11/25/content_5564127.htm
    /// 2022: https://www.gov.cn/zhengce/content/2021-10/25/content_5644835.htm
    /// 2023: https://www.gov.cn/zhengce/content/2022-12/08/content_5730844.htm
    /// 2024: https://www.gov.cn/zhengce/content/202310/content_6911527.htm
    /// 2025: https://www.gov.cn/zhengce/content/202411/content_6986382.htm
    /// 2026: https://www.gov.cn/zhengce/content/202511/content_7047090.htm
    /// 2027: https://www.gov.cn/zhengce/content/202611/content_7085101.htm
    /// </summary>
    [TestClass]
    public class ChinaTest() : BaseTest(CountryCode.CN)
    {
        #region Fixed public holidays

        [TestMethod]
        [DataRow(2008, 2008, 1, 1)]
        [DataRow(2009, 2009, 1, 1)]
        [DataRow(2010, 2010, 1, 1)]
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
        [DataRow(2008, 2008, 5, 1)]
        [DataRow(2009, 2009, 5, 1)]
        [DataRow(2010, 2010, 5, 1)]
        [DataRow(2011, 2011, 5, 1)]
        [DataRow(2012, 2012, 5, 1)]
        [DataRow(2013, 2013, 5, 1)]
        [DataRow(2014, 2014, 5, 1)]
        [DataRow(2015, 2015, 5, 1)]
        [DataRow(2016, 2016, 5, 1)]
        [DataRow(2017, 2017, 5, 1)]
        [DataRow(2018, 2018, 5, 1)]
        [DataRow(2019, 2019, 5, 1)]
        [DataRow(2020, 2020, 5, 1)]
        [DataRow(2021, 2021, 5, 1)]
        [DataRow(2022, 2022, 5, 1)]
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
        [DataRow(2008, 2008, 10, 1)]
        [DataRow(2009, 2009, 10, 1)]
        [DataRow(2010, 2010, 10, 1)]
        [DataRow(2011, 2011, 10, 1)]
        [DataRow(2012, 2012, 10, 1)]
        [DataRow(2013, 2013, 10, 1)]
        [DataRow(2014, 2014, 10, 1)]
        [DataRow(2015, 2015, 10, 1)]
        [DataRow(2016, 2016, 10, 1)]
        [DataRow(2017, 2017, 10, 1)]
        [DataRow(2018, 2018, 10, 1)]
        [DataRow(2019, 2019, 10, 1)]
        [DataRow(2020, 2020, 10, 1)]
        [DataRow(2021, 2021, 10, 1)]
        [DataRow(2022, 2022, 10, 1)]
        [DataRow(2023, 2023, 10, 1)]
        [DataRow(2024, 2024, 10, 1)]
        [DataRow(2025, 2025, 10, 1)]
        [DataRow(2026, 2026, 10, 1)]
        [DataRow(2027, 2027, 10, 1)]
        public void TestNationalDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NATIONALDAY-01", observedYear, month, day);
        }

        #endregion

        #region Lunar calendar based public holidays

        [TestMethod]
        [DataRow(2008, 2008, 2, 7)]
        [DataRow(2009, 2009, 1, 26)]
        [DataRow(2010, 2010, 2, 14)]
        [DataRow(2011, 2011, 2, 3)]
        [DataRow(2012, 2012, 1, 23)]
        [DataRow(2013, 2013, 2, 10)]
        [DataRow(2014, 2014, 1, 31)]
        [DataRow(2015, 2015, 2, 19)]
        [DataRow(2016, 2016, 2, 8)]
        [DataRow(2017, 2017, 1, 28)]
        [DataRow(2018, 2018, 2, 16)]
        [DataRow(2019, 2019, 2, 5)]
        [DataRow(2020, 2020, 1, 25)]
        [DataRow(2021, 2021, 2, 12)]
        [DataRow(2022, 2022, 2, 1)]
        [DataRow(2023, 2023, 1, 22)]
        [DataRow(2024, 2024, 2, 10)]
        [DataRow(2025, 2025, 1, 29)]
        [DataRow(2026, 2026, 2, 17)]
        [DataRow(2027, 2027, 2, 6)]
        public void TestSpringFestival(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHINESENEWYEAR-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2008, 2008, 6, 8)]
        [DataRow(2009, 2009, 5, 28)]
        [DataRow(2010, 2010, 6, 16)]
        [DataRow(2011, 2011, 6, 6)]
        [DataRow(2012, 2012, 6, 23)] //Leap 4th month
        [DataRow(2013, 2013, 6, 12)]
        [DataRow(2014, 2014, 6, 2)]
        [DataRow(2015, 2015, 6, 20)]
        [DataRow(2016, 2016, 6, 9)]
        [DataRow(2017, 2017, 5, 30)]
        [DataRow(2018, 2018, 6, 18)]
        [DataRow(2019, 2019, 6, 7)]
        [DataRow(2020, 2020, 6, 25)] //Leap 4th month
        [DataRow(2021, 2021, 6, 14)]
        [DataRow(2022, 2022, 6, 3)]
        [DataRow(2023, 2023, 6, 22)]
        [DataRow(2024, 2024, 6, 10)]
        [DataRow(2025, 2025, 5, 31)]
        [DataRow(2026, 2026, 6, 19)]
        [DataRow(2027, 2027, 6, 9)]
        public void TestDragonBoatFestival(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "DRAGONBOATFESTIVAL-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2008, 2008, 9, 14)]
        [DataRow(2009, 2009, 10, 3)] //Leap 5th month
        [DataRow(2010, 2010, 9, 22)]
        [DataRow(2011, 2011, 9, 12)]
        [DataRow(2012, 2012, 9, 30)] //Leap 4th month
        [DataRow(2013, 2013, 9, 19)]
        [DataRow(2014, 2014, 9, 8)]
        [DataRow(2015, 2015, 9, 27)]
        [DataRow(2016, 2016, 9, 15)]
        [DataRow(2017, 2017, 10, 4)] //Leap 6th month
        [DataRow(2018, 2018, 9, 24)]
        [DataRow(2019, 2019, 9, 13)]
        [DataRow(2020, 2020, 10, 1)] //Leap 4th month, same day as National Day
        [DataRow(2021, 2021, 9, 21)]
        [DataRow(2022, 2022, 9, 10)]
        [DataRow(2023, 2023, 9, 29)] //Leap 2nd month
        [DataRow(2024, 2024, 9, 17)]
        [DataRow(2025, 2025, 10, 6)] //Leap 6th month
        [DataRow(2026, 2026, 9, 25)]
        [DataRow(2027, 2027, 9, 15)]
        public void TestMidAutumnFestival(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "MIDAUTUMNFESTIVAL-01", observedYear, month, day);
        }

        #endregion

        [TestMethod]
        [DataRow(2018, 10, 8, false)]
        [DataRow(2018, 10, 9, false)]
        [DataRow(2018, 10, 10, false)]
        [DataRow(2018, 10, 11, false)]
        [DataRow(2018, 10, 12, false)]
        [DataRow(2018, 10, 13, true)]
        [DataRow(2018, 10, 14, true)]
        public void ChecksThatUniversalWeekendIsUsed(int year, int month, int day, bool expectedIsWeekend)
        {
            var date = new DateTime(year, month, day);
            var isWeekend = date.IsWeekend(CountryCode.CN);
            Assert.AreEqual(expectedIsWeekend, isWeekend);
        }
    }
}
