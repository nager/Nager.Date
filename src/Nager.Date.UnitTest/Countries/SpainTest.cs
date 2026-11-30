using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nager.Date.Extensions;
using System;
using System.Linq;

namespace Nager.Date.UnitTest.Countries
{
    /// <summary>
    /// Expected dates and autonomous communities are taken from the official list of public holidays
    /// published every year in the Boletín Oficial del Estado (BOE) by the Dirección General de Trabajo:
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
            this.AssertObservedDate(2026, "DAYOFANDALUCIA-01", 2026, 2, 28);
            this.AssertSubdivisionCodes(2026, "DAYOFANDALUCIA-01", "ES-AN");

            this.AssertObservedDate(2027, "DAYOFANDALUCIA-01", 2027, 3, 1);
            this.AssertSubdivisionCodes(2027, "DAYOFANDALUCIA-01", "ES-AN");
        }

        [TestMethod]
        public void TestDayOfTheBalearicIslands()
        {
            this.AssertObservedDate(2026, "DAYOFTHEBALEARICISLANDS-01", 2026, 3, 2);
            this.AssertSubdivisionCodes(2026, "DAYOFTHEBALEARICISLANDS-01", "ES-IB");

            this.AssertObservedDate(2027, "DAYOFTHEBALEARICISLANDS-01", 2027, 3, 1);
            this.AssertSubdivisionCodes(2027, "DAYOFTHEBALEARICISLANDS-01", "ES-IB");
        }

        [TestMethod]
        public void TestSaintJosephsDay()
        {
            this.AssertObservedDate(2026, "SAINTJOSEPHSDAY-01", 2026, 3, 19);
            this.AssertSubdivisionCodes(2026, "SAINTJOSEPHSDAY-01", "ES-GA", "ES-MC", "ES-NC", "ES-PV", "ES-VC");

            this.AssertObservedDate(2027, "SAINTJOSEPHSDAY-01", 2027, 3, 19);
            this.AssertSubdivisionCodes(2027, "SAINTJOSEPHSDAY-01", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-VC");
        }

        [TestMethod]
        public void TestMaundyThursday()
        {
            this.AssertObservedDate(2026, "CMAUNDYTHURSDAY-01", 2026, 4, 2);
            this.AssertSubdivisionCodes(2026, "CMAUNDYTHURSDAY-01", "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CB", "ES-CM", "ES-CL", "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-RI");

            this.AssertObservedDate(2027, "CMAUNDYTHURSDAY-01", 2027, 3, 25);
            this.AssertSubdivisionCodes(2027, "CMAUNDYTHURSDAY-01", "ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CB", "ES-CM", "ES-CL", "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-RI");
        }

        [TestMethod]
        public void TestEasterMonday()
        {
            this.AssertObservedDate(2026, "CEASTERMONDAY-01", 2026, 4, 6);
            this.AssertSubdivisionCodes(2026, "CEASTERMONDAY-01", "ES-IB", "ES-CM", "ES-CT", "ES-NC", "ES-PV", "ES-RI", "ES-VC");

            this.AssertObservedDate(2027, "CEASTERMONDAY-01", 2027, 3, 29);
            this.AssertSubdivisionCodes(2027, "CEASTERMONDAY-01", "ES-IB", "ES-CT", "ES-NC", "ES-PV", "ES-RI", "ES-VC");
        }

        [TestMethod]
        public void TestDayOfAragon()
        {
            this.AssertObservedDate(2026, "DAYOFARAGON-01", 2026, 4, 23);
            this.AssertSubdivisionCodes(2026, "DAYOFARAGON-01", "ES-AR");

            this.AssertObservedDate(2027, "DAYOFARAGON-01", 2027, 4, 23);
            this.AssertSubdivisionCodes(2027, "DAYOFARAGON-01", "ES-AR");
        }

        [TestMethod]
        public void TestCastileAndLeonDay()
        {
            this.AssertObservedDate(2026, "CASTILEANDLEONDAY-01", 2026, 4, 23);
            this.AssertSubdivisionCodes(2026, "CASTILEANDLEONDAY-01", "ES-CL");

            this.AssertObservedDate(2027, "CASTILEANDLEONDAY-01", 2027, 4, 23);
            this.AssertSubdivisionCodes(2027, "CASTILEANDLEONDAY-01", "ES-CL");
        }

        [TestMethod]
        public void TestDayOfMadrid()
        {
            this.AssertObservedDate(2026, "DAYOFMADRID-01", 2026, 5, 2);
            this.AssertSubdivisionCodes(2026, "DAYOFMADRID-01", "ES-MD");
        }

        [TestMethod]
        public void TestGalicianLiteratureDay()
        {
            this.AssertObservedDate(2027, "GALICIANLITERATUREDAY-01", 2027, 5, 17);
            this.AssertSubdivisionCodes(2027, "GALICIANLITERATUREDAY-01", "ES-GA");
        }

        [TestMethod]
        public void TestDayOfTheCanaryIslands()
        {
            this.AssertObservedDate(2026, "DAYOFTHECANARYISLANDS-01", 2026, 5, 30);
            this.AssertSubdivisionCodes(2026, "DAYOFTHECANARYISLANDS-01", "ES-CN");
        }

        [TestMethod]
        public void TestDayOfCastillaLaMancha()
        {
            this.AssertObservedDate(2027, "DAYOFCASTILLALAMANCHA-01", 2027, 5, 31);
            this.AssertSubdivisionCodes(2027, "DAYOFCASTILLALAMANCHA-01", "ES-CM");
        }

        [TestMethod]
        public void TestCorpusChristi()
        {
            this.AssertObservedDate(2026, "CCORPUSCHRISTI-01", 2026, 6, 4);
            this.AssertSubdivisionCodes(2026, "CCORPUSCHRISTI-01", "ES-CM");

            this.AssertObservedDate(2027, "CCORPUSCHRISTI-01", 2027, 5, 27);
            this.AssertSubdivisionCodes(2027, "CCORPUSCHRISTI-01", "ES-CM");
        }

        [TestMethod]
        public void TestDayOfMurcia()
        {
            this.AssertObservedDate(2026, "DAYOFMURCIA-01", 2026, 6, 9);
            this.AssertSubdivisionCodes(2026, "DAYOFMURCIA-01", "ES-MC");

            this.AssertObservedDate(2027, "DAYOFMURCIA-01", 2027, 6, 9);
            this.AssertSubdivisionCodes(2027, "DAYOFMURCIA-01", "ES-MC");
        }

        [TestMethod]
        public void TestDayOfLaRioja()
        {
            this.AssertObservedDate(2026, "DAYOFLARIOJA-01", 2026, 6, 9);
            this.AssertSubdivisionCodes(2026, "DAYOFLARIOJA-01", "ES-RI");

            this.AssertObservedDate(2027, "DAYOFLARIOJA-01", 2027, 6, 9);
            this.AssertSubdivisionCodes(2027, "DAYOFLARIOJA-01", "ES-RI");
        }

        [TestMethod]
        public void TestStJohnsDay()
        {
            this.AssertObservedDate(2026, "STJOHNSDAY-01", 2026, 6, 24);
            this.AssertSubdivisionCodes(2026, "STJOHNSDAY-01", "ES-CT", "ES-GA", "ES-VC");

            this.AssertObservedDate(2027, "STJOHNSDAY-01", 2027, 6, 24);
            this.AssertSubdivisionCodes(2027, "STJOHNSDAY-01", "ES-CT");
        }

        [TestMethod]
        public void TestSantiagoApostol()
        {
            this.AssertObservedDate(2026, "SANTIAGOAPOSTOL-01", 2026, 7, 25);
            this.AssertSubdivisionCodes(2026, "SANTIAGOAPOSTOL-01", "ES-GA", "ES-PV");
        }

        [TestMethod]
        public void TestDayOfTheCantabrianInstitutions()
        {
            this.AssertObservedDate(2026, "DAYCANTABRIANINSTITUTIONS-01", 2026, 7, 28);
            this.AssertSubdivisionCodes(2026, "DAYCANTABRIANINSTITUTIONS-01", "ES-CB");

            this.AssertObservedDate(2027, "DAYCANTABRIANINSTITUTIONS-01", 2027, 7, 28);
            this.AssertSubdivisionCodes(2027, "DAYCANTABRIANINSTITUTIONS-01", "ES-CB");
        }

        [TestMethod]
        public void TestAssumptionSubstituteMonday()
        {
            this.AssertObservedDate(2027, "ASSUMPTION-02", 2027, 8, 16);
            this.AssertSubdivisionCodes(2027, "ASSUMPTION-02", "ES-AN", "ES-AR", "ES-AS", "ES-CN", "ES-CL", "ES-MD");
        }

        [TestMethod]
        public void TestDayOfAsturias()
        {
            this.AssertObservedDate(2026, "DAYOFASTURIAS-01", 2026, 9, 8);
            this.AssertSubdivisionCodes(2026, "DAYOFASTURIAS-01", "ES-AS");

            this.AssertObservedDate(2027, "DAYOFASTURIAS-01", 2027, 9, 8);
            this.AssertSubdivisionCodes(2027, "DAYOFASTURIAS-01", "ES-AS");
        }

        [TestMethod]
        public void TestDayOfExtremadura()
        {
            this.AssertObservedDate(2026, "DAYOFEXTREMADURA-01", 2026, 9, 8);
            this.AssertSubdivisionCodes(2026, "DAYOFEXTREMADURA-01", "ES-EX");

            this.AssertObservedDate(2027, "DAYOFEXTREMADURA-01", 2027, 9, 8);
            this.AssertSubdivisionCodes(2027, "DAYOFEXTREMADURA-01", "ES-EX");
        }

        [TestMethod]
        public void TestNationalDayOfCatalonia()
        {
            this.AssertObservedDate(2026, "NATIONALDAYOFCATALONIA-01", 2026, 9, 11);
            this.AssertSubdivisionCodes(2026, "NATIONALDAYOFCATALONIA-01", "ES-CT");

            this.AssertObservedDate(2027, "NATIONALDAYOFCATALONIA-01", 2027, 9, 11);
            this.AssertSubdivisionCodes(2027, "NATIONALDAYOFCATALONIA-01", "ES-CT");
        }

        [TestMethod]
        public void TestLaBienAparecida()
        {
            this.AssertObservedDate(2026, "FEASTLADYBIENAPARECIDA-01", 2026, 9, 15);
            this.AssertSubdivisionCodes(2026, "FEASTLADYBIENAPARECIDA-01", "ES-CB");

            this.AssertObservedDate(2027, "FEASTLADYBIENAPARECIDA-01", 2027, 9, 15);
            this.AssertSubdivisionCodes(2027, "FEASTLADYBIENAPARECIDA-01", "ES-CB");
        }

        [TestMethod]
        public void TestFirstBasqueGovernmentAnniversary()
        {
            this.AssertObservedDate(2027, "FIRSTBASQUEGOVERNMENTANNIVERSARY-01", 2027, 10, 7);
            this.AssertSubdivisionCodes(2027, "FIRSTBASQUEGOVERNMENTANNIVERSARY-01", "ES-PV");
        }

        [TestMethod]
        public void TestDayOfTheValencianCommunity()
        {
            this.AssertObservedDate(2026, "DAYOFTHEVALENCIANCOMMUNITY-01", 2026, 10, 9);
            this.AssertSubdivisionCodes(2026, "DAYOFTHEVALENCIANCOMMUNITY-01", "ES-VC");

            this.AssertObservedDate(2027, "DAYOFTHEVALENCIANCOMMUNITY-01", 2027, 10, 9);
            this.AssertSubdivisionCodes(2027, "DAYOFTHEVALENCIANCOMMUNITY-01", "ES-VC");
        }

        [TestMethod]
        public void TestAssumptionSubstituteExtremadura()
        {
            this.AssertObservedDate(2027, "ASSUMPTION-03", 2027, 10, 11);
            this.AssertSubdivisionCodes(2027, "ASSUMPTION-03", "ES-EX");
        }

        [TestMethod]
        public void TestAllSaintsDaySubstituteMonday()
        {
            this.AssertObservedDate(2026, "ALLSAINTSDAY-02", 2026, 11, 2);
            this.AssertSubdivisionCodes(2026, "ALLSAINTSDAY-02", "ES-AN", "ES-AR", "ES-AS", "ES-CN", "ES-CM", "ES-CL", "ES-EX", "ES-MD", "ES-NC");
        }

        [TestMethod]
        public void TestConstitutionDaySubstituteMonday()
        {
            this.AssertObservedDate(2026, "CONSTITUTIONDAY-02", 2026, 12, 7);
            this.AssertSubdivisionCodes(2026, "CONSTITUTIONDAY-02", "ES-AN", "ES-AR", "ES-AS", "ES-CB", "ES-CL", "ES-EX", "ES-MD", "ES-MC", "ES-RI");
        }

        [TestMethod]
        public void TestStStephensDay()
        {
            this.AssertObservedDate(2026, "STSTEPHENSDAY-01", 2026, 12, 26);
            this.AssertSubdivisionCodes(2026, "STSTEPHENSDAY-01", "ES-IB", "ES-CT");
        }

        #endregion

        #region Substitute days only in the published years

        [TestMethod]
        [DataRow(2025)]
        [DataRow(2027)]
        public void TestNoSubstituteMondaysFor2026InOtherYears(int year)
        {
            this.AssertNoHoliday(year, "ALLSAINTSDAY-02");
            this.AssertNoHoliday(year, "CONSTITUTIONDAY-02");
        }

        [TestMethod]
        [DataRow(2026)]
        [DataRow(2028)]
        public void TestNoSubstituteDaysFor2027InOtherYears(int year)
        {
            this.AssertNoHoliday(year, "ASSUMPTION-02");
            this.AssertNoHoliday(year, "ASSUMPTION-03");
            this.AssertNoHoliday(year, "FIRSTBASQUEGOVERNMENTANNIVERSARY-01");
        }

        [TestMethod]
        [DataRow(2025, 2025, 3, 1)]
        [DataRow(2028, 2028, 3, 1)]
        public void TestDayOfTheBalearicIslandsNotMovedInOtherYears(int year, int observedYear, int month, int day)
        {
            this.AssertObservedDate(year, "DAYOFTHEBALEARICISLANDS-01", observedYear, month, day);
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
