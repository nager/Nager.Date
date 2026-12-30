using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nager.Date.Extensions;
using System;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    /// <summary>
    /// Expected dates and autonomous communities are taken from the official list of public holidays
    /// published every year in the Boletín Oficial del Estado (BOE) by the Dirección General de Trabajo:
    /// 2010: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2009-18477 (table only in the PDF)
    /// 2011: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2010-15722 (table only in the PDF)
    /// 2012: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2011-16116 (table only in the PDF)
    /// 2013: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2012-13644 (table only in the PDF)
    /// 2014: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2013-12147 (table only in the PDF)
    /// 2015: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2014-10823
    /// 2016: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2015-11348 (table only in the PDF)
    /// 2017: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2016-9244 (table only in the PDF)
    /// 2018: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2017-11639
    /// 2019: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2018-14369
    /// 2020: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2019-14552
    /// 2021: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2020-13343
    /// 2022: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2021-17113
    /// 2023: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2022-16755
    /// 2024: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2023-22014
    /// 2025: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2024-21316
    /// 2026: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2025-21667
    /// 2027: https://www.boe.es/diario_boe/txt.php?id=BOE-A-2026-21254
    /// Holidays falling on a Sunday are not listed in the BOE and are therefore not tested for that year.
    /// Ceuta and Melilla are not modelled as subdivisions.
    /// </summary>
    [TestClass]
    public class SpainTest() : BaseTest(CountryCode.ES)
    {
        #region National public holidays

        [TestMethod]
        [DataRow(2026, 2026, 1, 1)]
        [DataRow(2027, 2027, 1, 1)]
        public void TestNewYearsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NEWYEARSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2026, 2026, 1, 6)]
        [DataRow(2027, 2027, 1, 6)]
        public void TestEpiphany(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "EPIPHANY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2026, 2026, 4, 3)]
        [DataRow(2027, 2027, 3, 26)]
        public void TestGoodFriday(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CGOODFRIDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2026, 2026, 5, 1)]
        [DataRow(2027, 2027, 5, 1)]
        public void TestLabourDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "LABOURDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2026, 2026, 8, 15)]
        public void TestAssumption(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ASSUMPTION-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2026, 2026, 10, 12)]
        [DataRow(2027, 2027, 10, 12)]
        public void TestNationalDayOfSpain(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "NATIONALDAYOFSPAIN-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2027, 2027, 11, 1)]
        public void TestAllSaintsDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "ALLSAINTSDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2027, 2027, 12, 6)]
        public void TestConstitutionDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CONSTITUTIONDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2026, 2026, 12, 8)]
        [DataRow(2027, 2027, 12, 8)]
        public void TestImmaculateConception(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "IMMACULATECONCEPTION-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2026, 2026, 12, 25)]
        [DataRow(2027, 2027, 12, 25)]
        public void TestChristmasDay(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "CHRISTMASDAY-01", observedYear, month, day);
        }

        [TestMethod]
        [DataRow(2026)]
        [DataRow(2027)]
        public void TestNationalPublicHolidayCount(int year)
        {
            var publicHolidays = HolidaySystem.GetHolidays(year, CountryCode.ES)
                .Where(o => o.HolidayTypes.HasFlag(Models.HolidayTypes.Public) && o.NationalHoliday)
                .ToArray();

            Assert.HasCount(10, publicHolidays);
        }

        #endregion

        #region Regional public holidays (autonomous communities)

        [TestMethod]
        public void TestDayOfAndalucia()
        {
            const string HolidayId = "DAYOFANDALUCIA-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 3, 1);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-AN");

            this.AssertObservedDate(2011, HolidayId, 2011, 2, 28);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-AN");

            this.AssertObservedDate(2012, HolidayId, 2012, 2, 28);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-AN");

            this.AssertObservedDate(2013, HolidayId, 2013, 2, 28);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-AN");

            this.AssertObservedDate(2014, HolidayId, 2014, 2, 28);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-AN");

            this.AssertObservedDate(2016, HolidayId, 2016, 2, 29);
            this.AssertSubdivisionCodes(2016, HolidayId, "ES-AN");

            this.AssertObservedDate(2021, HolidayId, 2021, 3, 1);
            this.AssertSubdivisionCodes(2021, HolidayId, "ES-AN");

            this.AssertObservedDate(2026, HolidayId, 2026, 2, 28);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-AN");

            this.AssertObservedDate(2027, HolidayId, 2027, 3, 1);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-AN");
        }

        [TestMethod]
        public void TestDayOfTheBalearicIslands()
        {
            const string HolidayId = "DAYOFTHEBALEARICISLANDS-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 3, 1);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-IB");

            this.AssertObservedDate(2011, HolidayId, 2011, 3, 1);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-IB");

            this.AssertObservedDate(2012, HolidayId, 2012, 3, 1);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-IB");

            this.AssertObservedDate(2013, HolidayId, 2013, 3, 1);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-IB");

            this.AssertObservedDate(2014, HolidayId, 2014, 3, 1);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-IB");

            this.AssertObservedDate(2025, HolidayId, 2025, 3, 1);
            this.AssertSubdivisionCodes(2025, HolidayId, "ES-IB");

            this.AssertObservedDate(2026, HolidayId, 2026, 3, 2);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-IB");

            this.AssertObservedDate(2027, HolidayId, 2027, 3, 1);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-IB");

            this.AssertObservedDate(2028, HolidayId, 2028, 3, 1);
            this.AssertSubdivisionCodes(2028, HolidayId, "ES-IB");
        }

        [TestMethod]
        public void TestSaintJosephsDay()
        {
            const string HolidayId = "SAINTJOSEPHSDAY-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 3, 19);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-CM", "ES-CL", "ES-VC", "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-RI");

            this.AssertObservedDate(2011, HolidayId, 2011, 3, 19);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-CM", "ES-VC", "ES-GA", "ES-MC");

            this.AssertObservedDate(2012, HolidayId, 2012, 3, 19);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-CL", "ES-VC", "ES-MD", "ES-MC", "ES-NC", "ES-RI");

            this.AssertObservedDate(2013, HolidayId, 2013, 3, 19);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-VC", "ES-MC");

            this.AssertObservedDate(2014, HolidayId, 2014, 3, 19);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-VC", "ES-MC", "ES-NC");

            this.AssertObservedDate(2015, HolidayId, 2015, 3, 19);
            this.AssertSubdivisionCodes(2015, HolidayId, "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-VC");

            this.AssertObservedDate(2016, HolidayId, 2016, 3, 19);
            this.AssertSubdivisionCodes(2016, HolidayId, "ES-MC", "ES-VC");

            this.AssertObservedDate(2017, HolidayId, 2017, 3, 20);
            this.AssertSubdivisionCodes(2017, HolidayId, "ES-EX", "ES-MD");

            this.AssertObservedDate(2018, HolidayId, 2018, 3, 19);
            this.AssertSubdivisionCodes(2018, HolidayId, "ES-MC", "ES-VC");

            this.AssertObservedDate(2019, HolidayId, 2019, 3, 19);
            this.AssertSubdivisionCodes(2019, HolidayId, "ES-GA", "ES-MC", "ES-NC", "ES-PV", "ES-VC");

            this.AssertObservedDate(2020, HolidayId, 2020, 3, 19);
            this.AssertSubdivisionCodes(2020, HolidayId, "ES-CM", "ES-GA", "ES-MC", "ES-NC", "ES-PV", "ES-VC");

            this.AssertObservedDate(2021, HolidayId, 2021, 3, 19);
            this.AssertSubdivisionCodes(2021, HolidayId, "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-VC");

            this.AssertObservedDate(2022, HolidayId, 2022, 3, 19);
            this.AssertSubdivisionCodes(2022, HolidayId, "ES-VC");

            this.AssertObservedDate(2023, HolidayId, 2023, 3, 20);
            this.AssertSubdivisionCodes(2023, HolidayId, "ES-MD");

            this.AssertObservedDate(2024, HolidayId, 2024, 3, 19);
            this.AssertSubdivisionCodes(2024, HolidayId, "ES-MC", "ES-VC");

            this.AssertObservedDate(2025, HolidayId, 2025, 3, 19);
            this.AssertSubdivisionCodes(2025, HolidayId, "ES-MC", "ES-VC");

            this.AssertObservedDate(2026, HolidayId, 2026, 3, 19);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-GA", "ES-MC", "ES-NC", "ES-PV", "ES-VC");

            this.AssertObservedDate(2027, HolidayId, 2027, 3, 19);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-VC");
        }

        [TestMethod]
        public void TestDayAfterSaintJosephsDay()
        {
            const string HolidayId = "SAINTJOSEPHSDAY-02";

            this.AssertObservedDate(2015, HolidayId, 2015, 3, 20);
            this.AssertSubdivisionCodes(2015, HolidayId, "ES-GA");

            this.AssertNoHoliday(2014, HolidayId);
            this.AssertNoHoliday(2016, HolidayId);
        }

        [TestMethod]
        public void TestSaintJosephsDayMovedToMonday()
        {
            const string HolidayId = "SAINTJOSEPHSDAY-03";

            this.AssertObservedDate(2013, HolidayId, 2013, 3, 18);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-MD");

            this.AssertNoHoliday(2012, HolidayId);
            this.AssertNoHoliday(2014, HolidayId);
        }

        [TestMethod]
        public void TestFallasMonday()
        {
            const string HolidayId = "FALLASMONDAY-01";

            this.AssertObservedDate(2013, HolidayId, 2013, 3, 18);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-VC");

            this.AssertNoHoliday(2012, HolidayId);
            this.AssertNoHoliday(2014, HolidayId);
        }

        [TestMethod]
        public void TestCarnivalTuesday()
        {
            const string HolidayId = "CARNIVALTUESDAY-01";

            this.AssertObservedDate(2023, HolidayId, 2023, 2, 21);
            this.AssertSubdivisionCodes(2023, HolidayId, "ES-EX");

            this.AssertObservedDate(2024, HolidayId, 2024, 2, 13);
            this.AssertSubdivisionCodes(2024, HolidayId, "ES-EX");

            this.AssertNoHoliday(2022, HolidayId);
            this.AssertNoHoliday(2025, HolidayId);
        }

        [TestMethod]
        public void TestMaundyThursday()
        {
            const string HolidayId = "CMAUNDYTHURSDAY-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 4, 1);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CB", "ES-CM", "ES-CL", "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-RI");

            this.AssertObservedDate(2011, HolidayId, 2011, 4, 21);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CB", "ES-CM", "ES-CL", "ES-VC", "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-RI");

            this.AssertObservedDate(2012, HolidayId, 2012, 4, 5);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CB", "ES-CM", "ES-CL", "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-RI");

            this.AssertObservedDate(2013, HolidayId, 2013, 3, 28);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CB", "ES-CM", "ES-CL", "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-RI");

            this.AssertObservedDate(2014, HolidayId, 2014, 4, 17);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CB", "ES-CM", "ES-CL", "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-RI");

            this.AssertObservedDate(2016, HolidayId, 2016, 3, 24);
            this.AssertSubdivisionCodes(2016, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CB", "ES-CM", "ES-CL", "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-RI", "ES-VC");

            this.AssertObservedDate(2017, HolidayId, 2017, 4, 13);
            this.AssertSubdivisionCodes(2017, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CB", "ES-CM", "ES-CL", "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-RI", "ES-VC");

            this.AssertObservedDate(2018, HolidayId, 2018, 3, 29);
            this.AssertSubdivisionCodes(2018, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CM", "ES-CL", "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-RI");

            this.AssertObservedDate(2022, HolidayId, 2022, 4, 14);
            this.AssertSubdivisionCodes(2022, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CB", "ES-CM", "ES-CL", "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-RI", "ES-VC");

            this.AssertObservedDate(2026, HolidayId, 2026, 4, 2);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CB", "ES-CM", "ES-CL", "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-RI");

            this.AssertObservedDate(2027, HolidayId, 2027, 3, 25);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CB", "ES-CM", "ES-CL", "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-RI");
        }

        [TestMethod]
        public void TestEasterMonday()
        {
            const string HolidayId = "CEASTERMONDAY-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 4, 5);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-IB", "ES-CT", "ES-VC", "ES-NC", "ES-PV");

            this.AssertObservedDate(2011, HolidayId, 2011, 4, 25);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-IB", "ES-CT", "ES-VC", "ES-NC", "ES-PV", "ES-RI");

            this.AssertObservedDate(2012, HolidayId, 2012, 4, 9);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-IB", "ES-CT", "ES-VC", "ES-NC", "ES-PV");

            this.AssertObservedDate(2013, HolidayId, 2013, 4, 1);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-IB", "ES-CB", "ES-CT", "ES-VC", "ES-NC", "ES-PV", "ES-RI");

            this.AssertObservedDate(2014, HolidayId, 2014, 4, 21);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-CM", "ES-CT", "ES-VC", "ES-NC", "ES-PV", "ES-RI");

            this.AssertObservedDate(2015, HolidayId, 2015, 4, 6);
            this.AssertSubdivisionCodes(2015, HolidayId, "ES-IB", "ES-CB", "ES-CM", "ES-CT", "ES-NC", "ES-PV", "ES-RI", "ES-VC");

            this.AssertObservedDate(2018, HolidayId, 2018, 4, 2);
            this.AssertSubdivisionCodes(2018, HolidayId, "ES-IB", "ES-CT", "ES-NC", "ES-PV", "ES-VC");

            this.AssertObservedDate(2019, HolidayId, 2019, 4, 22);
            this.AssertSubdivisionCodes(2019, HolidayId, "ES-IB", "ES-CB", "ES-CM", "ES-CT", "ES-NC", "ES-PV", "ES-RI", "ES-VC");

            this.AssertObservedDate(2020, HolidayId, 2020, 4, 13);
            this.AssertSubdivisionCodes(2020, HolidayId, "ES-IB", "ES-CB", "ES-CM", "ES-CT", "ES-NC", "ES-PV", "ES-RI", "ES-VC");

            this.AssertObservedDate(2024, HolidayId, 2024, 4, 1);
            this.AssertSubdivisionCodes(2024, HolidayId, "ES-IB", "ES-CB", "ES-CT", "ES-NC", "ES-PV", "ES-RI", "ES-VC");

            this.AssertObservedDate(2025, HolidayId, 2025, 4, 21);
            this.AssertSubdivisionCodes(2025, HolidayId, "ES-CT", "ES-NC", "ES-PV", "ES-RI", "ES-VC");

            this.AssertObservedDate(2026, HolidayId, 2026, 4, 6);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-IB", "ES-CM", "ES-CT", "ES-NC", "ES-PV", "ES-RI", "ES-VC");

            this.AssertObservedDate(2027, HolidayId, 2027, 3, 29);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-IB", "ES-CT", "ES-NC", "ES-PV", "ES-RI", "ES-VC");
        }

        [TestMethod]
        public void TestDayOfAragon()
        {
            const string HolidayId = "DAYOFARAGON-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 4, 23);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-AR");

            this.AssertObservedDate(2011, HolidayId, 2011, 4, 23);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-AR");

            this.AssertObservedDate(2012, HolidayId, 2012, 4, 23);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-AR");

            this.AssertObservedDate(2013, HolidayId, 2013, 4, 23);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-AR");

            this.AssertObservedDate(2014, HolidayId, 2014, 4, 23);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-AR");

            this.AssertObservedDate(2017, HolidayId, 2017, 4, 24);
            this.AssertSubdivisionCodes(2017, HolidayId, "ES-AR");

            this.AssertObservedDate(2026, HolidayId, 2026, 4, 23);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-AR");

            this.AssertObservedDate(2027, HolidayId, 2027, 4, 23);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-AR");
        }

        [TestMethod]
        public void TestCastileAndLeonDay()
        {
            const string HolidayId = "CASTILEANDLEONDAY-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 4, 23);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-CL");

            this.AssertObservedDate(2011, HolidayId, 2011, 4, 23);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-CL");

            this.AssertObservedDate(2012, HolidayId, 2012, 4, 23);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-CL");

            this.AssertObservedDate(2013, HolidayId, 2013, 4, 23);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-CL");

            this.AssertObservedDate(2014, HolidayId, 2014, 4, 23);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-CL");

            this.AssertObservedDate(2017, HolidayId, 2017, 4, 24);
            this.AssertSubdivisionCodes(2017, HolidayId, "ES-CL");

            this.AssertObservedDate(2026, HolidayId, 2026, 4, 23);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-CL");

            this.AssertObservedDate(2027, HolidayId, 2027, 4, 23);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-CL");
        }

        [TestMethod]
        public void TestDayOfMadrid()
        {
            const string HolidayId = "DAYOFMADRID-01";

            this.AssertObservedDate(2011, HolidayId, 2011, 5, 2);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-MD");

            this.AssertObservedDate(2012, HolidayId, 2012, 5, 2);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-MD");

            this.AssertObservedDate(2013, HolidayId, 2013, 5, 2);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-MD");

            this.AssertObservedDate(2014, HolidayId, 2014, 5, 2);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-MD");

            this.AssertObservedDate(2026, HolidayId, 2026, 5, 2);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-MD");
        }

        [TestMethod]
        public void TestWhitMonday()
        {
            const string HolidayId = "CWHITMONDAY-01";

            this.AssertObservedDate(2011, HolidayId, 2011, 6, 13);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-CT");

            this.AssertObservedDate(2016, HolidayId, 2016, 5, 16);
            this.AssertSubdivisionCodes(2016, HolidayId, "ES-CT");

            this.AssertObservedDate(2022, HolidayId, 2022, 6, 6);
            this.AssertSubdivisionCodes(2022, HolidayId, "ES-CT");

            this.AssertNoHoliday(2010, HolidayId);
            this.AssertNoHoliday(2012, HolidayId);
            this.AssertNoHoliday(2015, HolidayId);
            this.AssertNoHoliday(2017, HolidayId);
            this.AssertNoHoliday(2021, HolidayId);
            this.AssertNoHoliday(2023, HolidayId);
        }

        [TestMethod]
        public void TestGalicianLiteratureDay()
        {
            const string HolidayId = "GALICIANLITERATUREDAY-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 5, 17);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-GA");

            this.AssertObservedDate(2011, HolidayId, 2011, 5, 17);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-GA");

            this.AssertObservedDate(2012, HolidayId, 2012, 5, 17);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-GA");

            this.AssertObservedDate(2013, HolidayId, 2013, 5, 17);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-GA");

            this.AssertObservedDate(2014, HolidayId, 2014, 5, 17);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-GA");

            this.AssertObservedDate(2027, HolidayId, 2027, 5, 17);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-GA");
        }

        [TestMethod]
        public void TestDayOfTheCanaryIslands()
        {
            const string HolidayId = "DAYOFTHECANARYISLANDS-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 5, 31);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-CN");

            this.AssertObservedDate(2011, HolidayId, 2011, 5, 30);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-CN");

            this.AssertObservedDate(2012, HolidayId, 2012, 5, 30);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-CN");

            this.AssertObservedDate(2013, HolidayId, 2013, 5, 30);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-CN");

            this.AssertObservedDate(2014, HolidayId, 2014, 5, 30);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-CN");

            this.AssertObservedDate(2026, HolidayId, 2026, 5, 30);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-CN");
        }

        [TestMethod]
        public void TestDayOfCastillaLaMancha()
        {
            const string HolidayId = "DAYOFCASTILLALAMANCHA-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 5, 31);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-CM");

            this.AssertObservedDate(2011, HolidayId, 2011, 5, 31);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-CM");

            this.AssertObservedDate(2012, HolidayId, 2012, 5, 31);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-CM");

            this.AssertObservedDate(2013, HolidayId, 2013, 5, 31);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-CM");

            this.AssertObservedDate(2027, HolidayId, 2027, 5, 31);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-CM");

            this.AssertNoHoliday(2014, HolidayId);
        }

        [TestMethod]
        public void TestCorpusChristi()
        {
            const string HolidayId = "CCORPUSCHRISTI-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 6, 3);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-MD");

            this.AssertObservedDate(2011, HolidayId, 2011, 6, 23);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-CM", "ES-MD");

            this.AssertObservedDate(2012, HolidayId, 2012, 6, 7);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-CM");

            this.AssertObservedDate(2013, HolidayId, 2013, 5, 30);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-CM");

            this.AssertObservedDate(2014, HolidayId, 2014, 6, 19);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-CM", "ES-MD");

            this.AssertObservedDate(2015, HolidayId, 2015, 6, 4);
            this.AssertSubdivisionCodes(2015, HolidayId, "ES-CM", "ES-MD");

            this.AssertObservedDate(2026, HolidayId, 2026, 6, 4);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-CM");

            this.AssertObservedDate(2027, HolidayId, 2027, 5, 27);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-CM");
        }

        [TestMethod]
        public void TestDayOfMurcia()
        {
            const string HolidayId = "DAYOFMURCIA-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 6, 9);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-MC");

            this.AssertObservedDate(2011, HolidayId, 2011, 6, 9);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-MC");

            this.AssertObservedDate(2012, HolidayId, 2012, 6, 9);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-MC");

            this.AssertObservedDate(2014, HolidayId, 2014, 6, 9);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-MC");

            this.AssertObservedDate(2019, HolidayId, 2019, 6, 10);
            this.AssertSubdivisionCodes(2019, HolidayId, "ES-MC");

            this.AssertObservedDate(2026, HolidayId, 2026, 6, 9);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-MC");

            this.AssertObservedDate(2027, HolidayId, 2027, 6, 9);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-MC");
        }

        [TestMethod]
        public void TestDayOfLaRioja()
        {
            const string HolidayId = "DAYOFLARIOJA-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 6, 9);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-RI");

            this.AssertObservedDate(2011, HolidayId, 2011, 6, 9);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-RI");

            this.AssertObservedDate(2012, HolidayId, 2012, 6, 9);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-RI");

            this.AssertObservedDate(2013, HolidayId, 2013, 6, 10);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-RI");

            this.AssertObservedDate(2014, HolidayId, 2014, 6, 9);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-RI");

            this.AssertObservedDate(2019, HolidayId, 2019, 6, 10);
            this.AssertSubdivisionCodes(2019, HolidayId, "ES-RI");

            this.AssertObservedDate(2024, HolidayId, 2024, 6, 10);
            this.AssertSubdivisionCodes(2024, HolidayId, "ES-RI");

            this.AssertObservedDate(2026, HolidayId, 2026, 6, 9);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-RI");

            this.AssertObservedDate(2027, HolidayId, 2027, 6, 9);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-RI");
        }

        [TestMethod]
        public void TestStJohnsDay()
        {
            const string HolidayId = "STJOHNSDAY-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 6, 24);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-CT");

            this.AssertObservedDate(2011, HolidayId, 2011, 6, 24);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-CT");

            this.AssertObservedDate(2013, HolidayId, 2013, 6, 24);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-CT", "ES-GA");

            this.AssertObservedDate(2014, HolidayId, 2014, 6, 24);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-CT");

            this.AssertObservedDate(2015, HolidayId, 2015, 6, 24);
            this.AssertSubdivisionCodes(2015, HolidayId, "ES-CT");

            this.AssertObservedDate(2016, HolidayId, 2016, 6, 24);
            this.AssertSubdivisionCodes(2016, HolidayId, "ES-CT", "ES-GA");

            this.AssertObservedDate(2017, HolidayId, 2017, 6, 24);
            this.AssertSubdivisionCodes(2017, HolidayId, "ES-CT");

            this.AssertObservedDate(2020, HolidayId, 2020, 6, 24);
            this.AssertSubdivisionCodes(2020, HolidayId, "ES-CT", "ES-GA", "ES-VC");

            this.AssertObservedDate(2022, HolidayId, 2022, 6, 24);
            this.AssertSubdivisionCodes(2022, HolidayId, "ES-CT", "ES-GA", "ES-VC");

            this.AssertObservedDate(2026, HolidayId, 2026, 6, 24);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-CT", "ES-GA", "ES-VC");

            this.AssertObservedDate(2027, HolidayId, 2027, 6, 24);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-CT");
        }

        [TestMethod]
        public void TestSantiagoApostol()
        {
            const string HolidayId = "SANTIAGOAPOSTOL-01";

            this.AssertObservedDate(2011, HolidayId, 2011, 7, 25);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-CL", "ES-GA", "ES-MD", "ES-NC", "ES-PV", "ES-RI");

            this.AssertObservedDate(2012, HolidayId, 2012, 7, 25);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-CB", "ES-GA");

            this.AssertObservedDate(2013, HolidayId, 2013, 7, 25);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-CB", "ES-GA", "ES-NC", "ES-PV");

            this.AssertObservedDate(2014, HolidayId, 2014, 7, 25);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-CB", "ES-GA");

            this.AssertObservedDate(2015, HolidayId, 2015, 7, 25);
            this.AssertSubdivisionCodes(2015, HolidayId, "ES-GA", "ES-NC", "ES-PV");

            this.AssertObservedDate(2016, HolidayId, 2016, 7, 25);
            this.AssertSubdivisionCodes(2016, HolidayId, "ES-GA", "ES-MD", "ES-NC", "ES-PV", "ES-RI");

            this.AssertObservedDate(2017, HolidayId, 2017, 7, 25);
            this.AssertSubdivisionCodes(2017, HolidayId, "ES-GA", "ES-NC", "ES-PV");

            this.AssertObservedDate(2019, HolidayId, 2019, 7, 25);
            this.AssertSubdivisionCodes(2019, HolidayId, "ES-CB", "ES-GA", "ES-PV");

            this.AssertObservedDate(2022, HolidayId, 2022, 7, 25);
            this.AssertSubdivisionCodes(2022, HolidayId, "ES-GA", "ES-MD", "ES-NC", "ES-PV");

            this.AssertObservedDate(2024, HolidayId, 2024, 7, 25);
            this.AssertSubdivisionCodes(2024, HolidayId, "ES-CB", "ES-GA", "ES-MD", "ES-NC", "ES-PV");

            this.AssertObservedDate(2025, HolidayId, 2025, 7, 25);
            this.AssertSubdivisionCodes(2025, HolidayId, "ES-GA", "ES-MD", "ES-NC", "ES-PV");

            this.AssertObservedDate(2026, HolidayId, 2026, 7, 25);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-GA", "ES-PV");
        }

        [TestMethod]
        public void TestDayOfTheCantabrianInstitutions()
        {
            const string HolidayId = "DAYCANTABRIANINSTITUTIONS-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 7, 28);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-CB");

            this.AssertObservedDate(2011, HolidayId, 2011, 7, 28);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-CB");

            this.AssertObservedDate(2026, HolidayId, 2026, 7, 28);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-CB");

            this.AssertObservedDate(2027, HolidayId, 2027, 7, 28);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-CB");

            this.AssertNoHoliday(2012, HolidayId);
            this.AssertNoHoliday(2014, HolidayId);
            this.AssertNoHoliday(2015, HolidayId);
        }

        [TestMethod]
        public void TestDayOfAsturias()
        {
            const string HolidayId = "DAYOFASTURIAS-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 9, 8);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-AS");

            this.AssertObservedDate(2011, HolidayId, 2011, 9, 8);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-AS");

            this.AssertObservedDate(2012, HolidayId, 2012, 9, 8);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-AS");

            this.AssertObservedDate(2013, HolidayId, 2013, 9, 9);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-AS");

            this.AssertObservedDate(2014, HolidayId, 2014, 9, 8);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-AS");

            this.AssertObservedDate(2019, HolidayId, 2019, 9, 9);
            this.AssertSubdivisionCodes(2019, HolidayId, "ES-AS");

            this.AssertObservedDate(2024, HolidayId, 2024, 9, 9);
            this.AssertSubdivisionCodes(2024, HolidayId, "ES-AS");

            this.AssertObservedDate(2026, HolidayId, 2026, 9, 8);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-AS");

            this.AssertObservedDate(2027, HolidayId, 2027, 9, 8);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-AS");
        }

        [TestMethod]
        public void TestDayOfExtremadura()
        {
            const string HolidayId = "DAYOFEXTREMADURA-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 9, 8);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-EX");

            this.AssertObservedDate(2011, HolidayId, 2011, 9, 8);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-EX");

            this.AssertObservedDate(2012, HolidayId, 2012, 9, 8);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-EX");

            this.AssertObservedDate(2013, HolidayId, 2013, 9, 9);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-EX");

            this.AssertObservedDate(2014, HolidayId, 2014, 9, 8);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-EX");

            this.AssertObservedDate(2019, HolidayId, 2019, 9, 9);
            this.AssertSubdivisionCodes(2019, HolidayId, "ES-EX");

            this.AssertObservedDate(2026, HolidayId, 2026, 9, 8);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-EX");

            this.AssertObservedDate(2027, HolidayId, 2027, 9, 8);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-EX");
        }

        [TestMethod]
        public void TestFirstCircumnavigationAnniversary()
        {
            const string HolidayId = "FIRSTCIRCUMNAVIGATIONANNIVERSARY-01";

            this.AssertObservedDate(2022, HolidayId, 2022, 9, 6);
            this.AssertSubdivisionCodes(2022, HolidayId, "ES-PV");

            this.AssertNoHoliday(2021, HolidayId);
            this.AssertNoHoliday(2023, HolidayId);
        }

        [TestMethod]
        public void TestNationalDayOfCatalonia()
        {
            const string HolidayId = "NATIONALDAYOFCATALONIA-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 9, 11);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-CT");

            this.AssertObservedDate(2012, HolidayId, 2012, 9, 11);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-CT");

            this.AssertObservedDate(2013, HolidayId, 2013, 9, 11);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-CT");

            this.AssertObservedDate(2014, HolidayId, 2014, 9, 11);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-CT");

            this.AssertObservedDate(2026, HolidayId, 2026, 9, 11);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-CT");

            this.AssertObservedDate(2027, HolidayId, 2027, 9, 11);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-CT");
        }

        [TestMethod]
        public void TestLaBienAparecida()
        {
            const string HolidayId = "FEASTLADYBIENAPARECIDA-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 9, 15);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-CB");

            this.AssertObservedDate(2011, HolidayId, 2011, 9, 15);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-CB");

            this.AssertObservedDate(2012, HolidayId, 2012, 9, 15);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-CB");

            this.AssertObservedDate(2014, HolidayId, 2014, 9, 15);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-CB");

            this.AssertObservedDate(2026, HolidayId, 2026, 9, 15);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-CB");

            this.AssertObservedDate(2027, HolidayId, 2027, 9, 15);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-CB");
        }

        [TestMethod]
        public void TestFirstBasqueGovernmentAnniversary()
        {
            const string HolidayId = "FIRSTBASQUEGOVERNMENTANNIVERSARY-01";

            this.AssertObservedDate(2016, HolidayId, 2016, 10, 7);
            this.AssertSubdivisionCodes(2016, HolidayId, "ES-PV");

            this.AssertObservedDate(2027, HolidayId, 2027, 10, 7);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-PV");

            this.AssertNoHoliday(2015, HolidayId);
            this.AssertNoHoliday(2017, HolidayId);
            this.AssertNoHoliday(2026, HolidayId);
            this.AssertNoHoliday(2028, HolidayId);
        }

        [TestMethod]
        public void TestBasqueCountryDay()
        {
            const string HolidayId = "BASQUECOUNTRYDAY-01";

            this.AssertObservedDate(2011, HolidayId, 2011, 10, 25);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-PV");

            this.AssertObservedDate(2012, HolidayId, 2012, 10, 25);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-PV");

            this.AssertObservedDate(2013, HolidayId, 2013, 10, 25);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-PV");

            this.AssertObservedDate(2014, HolidayId, 2014, 10, 25);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-PV");

            this.AssertNoHoliday(2010, HolidayId);
            this.AssertNoHoliday(2015, HolidayId);
        }

        [TestMethod]
        public void TestDayOfTheValencianCommunity()
        {
            const string HolidayId = "DAYOFTHEVALENCIANCOMMUNITY-01";

            this.AssertObservedDate(2010, HolidayId, 2010, 10, 9);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-VC");

            this.AssertObservedDate(2012, HolidayId, 2012, 10, 9);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-VC");

            this.AssertObservedDate(2013, HolidayId, 2013, 10, 9);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-VC");

            this.AssertObservedDate(2014, HolidayId, 2014, 10, 9);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-VC");

            this.AssertObservedDate(2026, HolidayId, 2026, 10, 9);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-VC");

            this.AssertObservedDate(2027, HolidayId, 2027, 10, 9);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-VC");
        }

        [TestMethod]
        public void TestStStephensDay()
        {
            const string HolidayId = "STSTEPHENSDAY-01";

            this.AssertObservedDate(2012, HolidayId, 2012, 12, 26);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-CT");

            this.AssertObservedDate(2013, HolidayId, 2013, 12, 26);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-IB", "ES-CT");

            this.AssertObservedDate(2014, HolidayId, 2014, 12, 26);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-IB", "ES-CT");

            this.AssertObservedDate(2019, HolidayId, 2019, 12, 26);
            this.AssertSubdivisionCodes(2019, HolidayId, "ES-IB", "ES-CT");

            this.AssertObservedDate(2020, HolidayId, 2020, 12, 26);
            this.AssertSubdivisionCodes(2020, HolidayId, "ES-IB", "ES-CT");

            this.AssertObservedDate(2025, HolidayId, 2025, 12, 26);
            this.AssertSubdivisionCodes(2025, HolidayId, "ES-IB", "ES-CT");

            this.AssertObservedDate(2026, HolidayId, 2026, 12, 26);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-IB", "ES-CT");
        }

        #endregion

        #region Substitute days of national public holidays

        [TestMethod]
        public void TestNewYearsDaySubstituteMonday()
        {
            const string HolidayId = "NEWYEARSDAY-02";

            this.AssertObservedDate(2012, HolidayId, 2012, 1, 2);
            this.AssertSubdivisionCodes(2012, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-EX");

            this.AssertObservedDate(2017, HolidayId, 2017, 1, 2);
            this.AssertSubdivisionCodes(2017, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CL", "ES-MC");

            this.AssertObservedDate(2023, HolidayId, 2023, 1, 2);
            this.AssertSubdivisionCodes(2023, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CL", "ES-MC");

            this.AssertNoHoliday(2011, HolidayId);
            this.AssertNoHoliday(2013, HolidayId);
            this.AssertNoHoliday(2016, HolidayId);
            this.AssertNoHoliday(2018, HolidayId);
            this.AssertNoHoliday(2022, HolidayId);
            this.AssertNoHoliday(2024, HolidayId);
        }

        [TestMethod]
        public void TestEpiphanySubstituteMonday()
        {
            const string HolidayId = "EPIPHANY-02";

            this.AssertObservedDate(2013, HolidayId, 2013, 1, 7);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CN", "ES-CB", "ES-CM", "ES-CL", "ES-EX", "ES-MD", "ES-MC", "ES-NC");

            this.AssertObservedDate(2019, HolidayId, 2019, 1, 7);
            this.AssertSubdivisionCodes(2019, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CN", "ES-CL", "ES-EX", "ES-MD", "ES-MC", "ES-NC");

            this.AssertNoHoliday(2012, HolidayId);
            this.AssertNoHoliday(2014, HolidayId);
            this.AssertNoHoliday(2018, HolidayId);
            this.AssertNoHoliday(2020, HolidayId);
        }

        [TestMethod]
        public void TestLabourDaySubstituteMonday()
        {
            const string HolidayId = "LABOURDAY-02";

            this.AssertObservedDate(2011, HolidayId, 2011, 5, 2);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CB", "ES-VC", "ES-EX", "ES-MC");

            this.AssertObservedDate(2016, HolidayId, 2016, 5, 2);
            this.AssertSubdivisionCodes(2016, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CN", "ES-CL", "ES-EX");

            this.AssertObservedDate(2022, HolidayId, 2022, 5, 2);
            this.AssertSubdivisionCodes(2022, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CL", "ES-EX", "ES-MC");

            this.AssertNoHoliday(2010, HolidayId);
            this.AssertNoHoliday(2012, HolidayId);
            this.AssertNoHoliday(2015, HolidayId);
            this.AssertNoHoliday(2017, HolidayId);
            this.AssertNoHoliday(2021, HolidayId);
            this.AssertNoHoliday(2023, HolidayId);
        }

        [TestMethod]
        public void TestAssumptionSubstituteMonday()
        {
            const string HolidayId = "ASSUMPTION-02";

            this.AssertObservedDate(2010, HolidayId, 2010, 8, 16);
            this.AssertSubdivisionCodes(2010, HolidayId, "ES-AN", "ES-AR", "ES-AS");

            this.AssertObservedDate(2021, HolidayId, 2021, 8, 16);
            this.AssertSubdivisionCodes(2021, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CN", "ES-CL");

            this.AssertObservedDate(2027, HolidayId, 2027, 8, 16);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CN", "ES-CL", "ES-MD");

            this.AssertNoHoliday(2009, HolidayId);
            this.AssertNoHoliday(2011, HolidayId);
            this.AssertNoHoliday(2020, HolidayId);
            this.AssertNoHoliday(2022, HolidayId);
            this.AssertNoHoliday(2026, HolidayId);
            this.AssertNoHoliday(2028, HolidayId);
        }

        [TestMethod]
        public void TestAssumptionSubstituteExtremadura()
        {
            const string HolidayId = "ASSUMPTION-03";

            this.AssertObservedDate(2027, HolidayId, 2027, 10, 11);
            this.AssertSubdivisionCodes(2027, HolidayId, "ES-EX");

            this.AssertNoHoliday(2021, HolidayId);
            this.AssertNoHoliday(2026, HolidayId);
            this.AssertNoHoliday(2028, HolidayId);
        }

        [TestMethod]
        public void TestNationalDayOfSpainSubstituteMonday()
        {
            const string HolidayId = "NATIONALDAYOFSPAIN-02";

            this.AssertObservedDate(2014, HolidayId, 2014, 10, 13);
            this.AssertSubdivisionCodes(2014, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CL", "ES-EX");

            this.AssertObservedDate(2025, HolidayId, 2025, 10, 13);
            this.AssertSubdivisionCodes(2025, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CL", "ES-EX");

            this.AssertNoHoliday(2013, HolidayId);
            this.AssertNoHoliday(2015, HolidayId);
            this.AssertNoHoliday(2024, HolidayId);
            this.AssertNoHoliday(2026, HolidayId);
        }

        [TestMethod]
        public void TestAllSaintsDaySubstituteMonday()
        {
            const string HolidayId = "ALLSAINTSDAY-02";

            this.AssertObservedDate(2015, HolidayId, 2015, 11, 2);
            this.AssertSubdivisionCodes(2015, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CB", "ES-CL", "ES-EX", "ES-GA");

            this.AssertObservedDate(2020, HolidayId, 2020, 11, 2);
            this.AssertSubdivisionCodes(2020, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CL", "ES-EX", "ES-MD");

            this.AssertObservedDate(2026, HolidayId, 2026, 11, 2);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CN", "ES-CM", "ES-CL", "ES-EX", "ES-MD", "ES-NC");

            this.AssertNoHoliday(2016, HolidayId);
            this.AssertNoHoliday(2021, HolidayId);
            this.AssertNoHoliday(2025, HolidayId);
            this.AssertNoHoliday(2027, HolidayId);
        }

        [TestMethod]
        public void TestConstitutionDaySubstituteMonday()
        {
            const string HolidayId = "CONSTITUTIONDAY-02";

            this.AssertObservedDate(2015, HolidayId, 2015, 12, 7);
            this.AssertSubdivisionCodes(2015, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CM", "ES-CL", "ES-EX", "ES-MC", "ES-RI", "ES-VC");

            this.AssertObservedDate(2020, HolidayId, 2020, 12, 7);
            this.AssertSubdivisionCodes(2020, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CL", "ES-EX", "ES-MD", "ES-MC", "ES-NC", "ES-RI");

            this.AssertObservedDate(2026, HolidayId, 2026, 12, 7);
            this.AssertSubdivisionCodes(2026, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CB", "ES-CL", "ES-EX", "ES-MD", "ES-MC", "ES-RI");

            this.AssertNoHoliday(2016, HolidayId);
            this.AssertNoHoliday(2021, HolidayId);
            this.AssertNoHoliday(2025, HolidayId);
            this.AssertNoHoliday(2027, HolidayId);
        }

        [TestMethod]
        public void TestImmaculateConceptionSubstituteMonday()
        {
            const string HolidayId = "IMMACULATECONCEPTION-02";

            this.AssertObservedDate(2013, HolidayId, 2013, 12, 9);
            this.AssertSubdivisionCodes(2013, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CL", "ES-EX", "ES-MC", "ES-RI");

            this.AssertObservedDate(2019, HolidayId, 2019, 12, 9);
            this.AssertSubdivisionCodes(2019, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CB", "ES-CL", "ES-EX", "ES-MD", "ES-RI");

            this.AssertObservedDate(2024, HolidayId, 2024, 12, 9);
            this.AssertSubdivisionCodes(2024, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-CL", "ES-EX", "ES-MC");

            this.AssertNoHoliday(2012, HolidayId);
            this.AssertNoHoliday(2014, HolidayId);
            this.AssertNoHoliday(2018, HolidayId);
            this.AssertNoHoliday(2020, HolidayId);
            this.AssertNoHoliday(2023, HolidayId);
            this.AssertNoHoliday(2025, HolidayId);
        }

        [TestMethod]
        public void TestChristmasDaySubstituteMonday()
        {
            const string HolidayId = "CHRISTMASDAY-02";

            this.AssertObservedDate(2011, HolidayId, 2011, 12, 26);
            this.AssertSubdivisionCodes(2011, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CL", "ES-EX", "ES-NC");

            this.AssertObservedDate(2016, HolidayId, 2016, 12, 26);
            this.AssertSubdivisionCodes(2016, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CB", "ES-CM", "ES-CL", "ES-EX", "ES-MD", "ES-MC", "ES-NC", "ES-VC");

            this.AssertObservedDate(2022, HolidayId, 2022, 12, 26);
            this.AssertSubdivisionCodes(2022, HolidayId, "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CB", "ES-CM", "ES-CL", "ES-EX", "ES-MD", "ES-MC", "ES-NC", "ES-RI");

            this.AssertNoHoliday(2010, HolidayId);
            this.AssertNoHoliday(2012, HolidayId);
            this.AssertNoHoliday(2015, HolidayId);
            this.AssertNoHoliday(2017, HolidayId);
            this.AssertNoHoliday(2021, HolidayId);
            this.AssertNoHoliday(2023, HolidayId);
        }

        [TestMethod]
        [DataRow(2011)]
        [DataRow(2016)]
        [DataRow(2022)]
        public void TestChristmasDayIsKeptWhenSubstituteMondayExists(int year)
        {
            this.AssertObservedDate(year, "CHRISTMASDAY-01", year, 12, 25);
        }

        #endregion

        [TestMethod]
        public void CheckDayOfMadridIsThirdMayIn2021()
        {
            this.AssertObservedDate(2021, "DAYOFMADRID-01", 2021, 5, 3);
        }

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
            var isWeekend = date.IsWeekend(CountryCode.ES);
            Assert.AreEqual(expectedIsWeekend, isWeekend);
        }
    }
}
