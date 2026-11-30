using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Spain HolidayProvider
    /// </summary>
    internal sealed class SpainHolidayProvider : AbstractHolidayProvider,
        ISubdivisionCodesProvider,
        IObservedRuleSetHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Spain HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public SpainHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.ES)
        {
            this._catholicProvider = catholicProvider;
        }

        /// <inheritdoc/>
        public IDictionary<string, string> GetSubdivisionCodes()
        {
            //https://en.wikipedia.org/wiki/ISO_3166-2:ES

            return new Dictionary<string, string>
            {
                { "ES-AN", "Andalusia" },
                { "ES-AR", "Aragon" },
                { "ES-AS", "Principality of Asturias" },
                { "ES-CN", "Canary Islands" },
                { "ES-CB", "Cantabria" },
                { "ES-CL", "Castile and León" },
                { "ES-CM", "Castile-La Mancha" },
                { "ES-CT", "Catalonia" },
                { "ES-EX", "Extremadura" },
                { "ES-GA", "Galicia" },
                { "ES-IB", "Balearic Islands" },
                { "ES-RI", "La Rioja" },
                { "ES-MD", "Community of Madrid" },
                { "ES-MC", "Region of Murcia" },
                { "ES-NC", "Chartered Community of Navarre" },
                { "ES-PV", "Basque Country" },
                { "ES-VC", "Valencian Community" },
                //{ "ES-CE", "Ceuta" },   //Not a community
                //{ "ES-ML", "Melilla" }, //Not a community
            };
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            var holidaySpecifications = new List<HolidaySpecification>
            {
                new HolidaySpecification
                {
                    Id = "EPIPHANY-01",
                    Date = new DateTime(year, 1, 6),
                    EnglishName = "Epiphany",
                    LocalName = "Día de Reyes / Epifanía del Señor",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour Day",
                    LocalName = "Fiesta del trabajo",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "NATIONALDAYOFSPAIN-01",
                    Date = new DateTime(year, 10, 12),
                    EnglishName = "National Day of Spain",
                    LocalName = "Fiesta Nacional de España",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ALLSAINTSDAY-01",
                    Date = new DateTime(year, 11, 1),
                    EnglishName = "All Saints Day",
                    LocalName = "Día de todos los Santos",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CONSTITUTIONDAY-01",
                    Date = new DateTime(year, 12, 6),
                    EnglishName = "Constitution Day",
                    LocalName = "Día de la Constitución",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "IMMACULATECONCEPTION-01",
                    Date = new DateTime(year, 12, 8),
                    EnglishName = "Immaculate Conception",
                    LocalName = "Inmaculada Concepción",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._catholicProvider.GoodFriday("Viernes Santo", year)
            };

            holidaySpecifications.AddIfNotNull(this.ChristmasDay(year));
            holidaySpecifications.AddIfNotNull(this.ChristmasDaySubstituteMonday(year));
            holidaySpecifications.AddIfNotNull(this.CorpusChristi(year));
            holidaySpecifications.AddIfNotNull(this.EasterMonday(year));
            holidaySpecifications.AddIfNotNull(this.MaundyThursday(year));
            holidaySpecifications.AddIfNotNull(this.Assumption(year));
            holidaySpecifications.AddIfNotNull(this.CarnivalTuesday(year));
            holidaySpecifications.AddIfNotNull(this.CastileAndLeonDay(year));
            holidaySpecifications.AddIfNotNull(this.DayOfAndalucia(year));
            holidaySpecifications.AddIfNotNull(this.DayOfAragon(year));
            holidaySpecifications.AddIfNotNull(this.DayOfAsturias(year));
            holidaySpecifications.AddIfNotNull(this.DayOfCastillaLaMancha(year));
            holidaySpecifications.AddIfNotNull(this.DayOfExtremadura(year));
            holidaySpecifications.AddIfNotNull(this.DayOfLaRioja(year));
            holidaySpecifications.AddIfNotNull(this.DayOfMadrid(year));
            holidaySpecifications.AddIfNotNull(this.DayOfMurcia(year));
            holidaySpecifications.AddIfNotNull(this.DayOfTheBalearicIslands(year));
            holidaySpecifications.AddIfNotNull(this.DayOfTheCanaryIslands(year));
            holidaySpecifications.AddIfNotNull(this.DayOfTheCantabrianInstitutions(year));
            holidaySpecifications.AddIfNotNull(this.DayOfTheValencianCommunity(year));
            holidaySpecifications.AddIfNotNull(this.GalicianLiteratureDay(year));
            holidaySpecifications.AddIfNotNull(this.LaBienAparecida(year));
            holidaySpecifications.AddIfNotNull(this.NationalDayOfCatalonia(year));
            holidaySpecifications.AddRangeIfNotNull(this.NewYearsDay(year));
            holidaySpecifications.AddIfNotNull(this.SantiagoApostol(year));
            holidaySpecifications.AddIfNotNull(this.StJohnsDay(year));
            holidaySpecifications.AddIfNotNull(this.StJosephsDay(year));
            holidaySpecifications.AddIfNotNull(this.StStephensDay(year));
            holidaySpecifications.AddIfNotNull(this.WhitMonday(year));
            holidaySpecifications.AddIfNotNull(this.AssumptionSubstituteMonday(year));
            holidaySpecifications.AddIfNotNull(this.AssumptionSubstituteOtherDay(year));
            holidaySpecifications.AddIfNotNull(this.AllSaintsDaySubstituteMonday(year));
            holidaySpecifications.AddIfNotNull(this.ConstitutionDaySubstituteMonday(year));
            holidaySpecifications.AddIfNotNull(this.FirstBasqueGovernmentAnniversary(year));
            holidaySpecifications.AddIfNotNull(this.EpiphanySubstituteMonday(year));
            holidaySpecifications.AddIfNotNull(this.StJosephsDayFollowingDay(year));
            holidaySpecifications.AddIfNotNull(this.StJosephsDayMovedToMonday(year));
            holidaySpecifications.AddIfNotNull(this.FallasMonday(year));
            holidaySpecifications.AddIfNotNull(this.BasqueCountryDay(year));
            holidaySpecifications.AddIfNotNull(this.LabourDaySubstituteMonday(year));
            holidaySpecifications.AddIfNotNull(this.NationalDayOfSpainSubstituteMonday(year));
            holidaySpecifications.AddIfNotNull(this.ImmaculateConceptionSubstituteMonday(year));
            holidaySpecifications.AddIfNotNull(this.FirstCircumnavigationAnniversary(year));

            return holidaySpecifications;
        }

        private HolidaySpecification[] NewYearsDay(int year)
        {
            var newYearsDay1 = new HolidaySpecification
            {
                Id = "NEWYEARSDAY-01",
                Date = new DateTime(year, 1, 1),
                EnglishName = "New Year's Day",
                LocalName = "Año Nuevo",
                HolidayTypes = HolidayTypes.Public,
            };

            switch (year)
            {
                case 2012:
                case 2017:
                case 2023:
                    //1 January is a Sunday, the substitute day is Monday 2 January (BOE-A-2011-16116, BOE-A-2016-9244, BOE-A-2022-16755)
                    var newYearsDay2 = new HolidaySpecification
                    {
                        Id = "NEWYEARSDAY-02",
                        Date = new DateTime(year, 1, 2),
                        EnglishName = "New Year's Day",
                        LocalName = "Lunes siguiente a Año Nuevo",
                        HolidayTypes = HolidayTypes.Public,
                        SubdivisionCodes = year == 2012
                            ? ["ES-AN", "ES-AR", "ES-AS", "ES-EX"]
                            : ["ES-AN", "ES-AR", "ES-AS", "ES-CL", "ES-MC"]
                    };

                    return
                    [
                        newYearsDay1,
                        newYearsDay2
                    ];
                default:
                    break;
            }

            return
            [
                newYearsDay1
            ];
        }

        private HolidaySpecification EasterMonday(int year)
        {
            //The autonomous communities decide every year, the lists are taken from the yearly BOE publication
            string[] subdivisionCodes = year switch
            {
                //BOE-A-2009-18477, BOE-A-2011-16116, BOE-A-2017-11639
                2010 or 2012 or 2018 => ["ES-CT", "ES-IB", "ES-NC", "ES-PV", "ES-VC"],
                //BOE-A-2012-13644, BOE-A-2023-22014
                2013 or 2024 => ["ES-CB", "ES-CT", "ES-IB", "ES-RI", "ES-NC", "ES-PV", "ES-VC"],
                //BOE-A-2013-12147
                2014 => ["ES-CM", "ES-CT", "ES-RI", "ES-NC", "ES-PV", "ES-VC"],
                //BOE-A-2014-10823, BOE-A-2018-14369, BOE-A-2019-14552
                2015 or 2019 or 2020 => ["ES-CB", "ES-CM", "ES-CT", "ES-IB", "ES-RI", "ES-NC", "ES-PV", "ES-VC"],
                //BOE-A-2024-21316
                2025 => ["ES-CT", "ES-RI", "ES-NC", "ES-PV", "ES-VC"],
                //BOE-A-2025-21667
                2026 => ["ES-CM", "ES-CT", "ES-IB", "ES-RI", "ES-NC", "ES-PV", "ES-VC"],
                _ => ["ES-CT", "ES-IB", "ES-RI", "ES-NC", "ES-PV", "ES-VC"]
            };

            return this._catholicProvider.EasterMonday("Lunes de Pascua", year).SetSubdivisionCodes(subdivisionCodes);
        }

        private HolidaySpecification CorpusChristi(int year)
        {
            string[] subdivisionCodes = year switch
            {
                //BOE-A-2009-18477, Castilla-La Mancha is not listed
                2010 => ["ES-MD"],
                //BOE-A-2010-15722, BOE-A-2013-12147, BOE-A-2014-10823
                2011 or 2014 or 2015 => ["ES-CM", "ES-MD"],
                _ => ["ES-CM"]
            };

            return this._catholicProvider.CorpusChristi("Corpus Christi", year).SetSubdivisionCodes(subdivisionCodes);
        }

        private HolidaySpecification MaundyThursday(int year)
        {
            string[] subdivisionCodes = year switch
            {
                //BOE-A-2017-11639, Cantabria is not listed
                2018 => ["ES-AN", "ES-AR", "ES-CL", "ES-CM", "ES-CN", "ES-EX", "ES-GA", "ES-IB", "ES-RI", "ES-MD", "ES-MC", "ES-NC", "ES-AS", "ES-PV"],
                //BOE-A-2010-15722, BOE-A-2015-11348, BOE-A-2016-9244, BOE-A-2021-17113, the Valencian Community is also listed
                2011 or 2016 or 2017 or 2022 => ["ES-AN", "ES-AR", "ES-CL", "ES-CM", "ES-CN", "ES-EX", "ES-GA", "ES-IB", "ES-RI", "ES-MD", "ES-MC", "ES-NC", "ES-AS", "ES-PV", "ES-CB", "ES-VC"],
                _ => ["ES-AN", "ES-AR", "ES-CL", "ES-CM", "ES-CN", "ES-EX", "ES-GA", "ES-IB", "ES-RI", "ES-MD", "ES-MC", "ES-NC", "ES-AS", "ES-PV", "ES-CB"]
            };

            return this._catholicProvider.MaundyThursday("Jueves Santo", year).SetSubdivisionCodes(subdivisionCodes);
        }

        private HolidaySpecification ChristmasDay(int year)
        {
            return new HolidaySpecification
            {
                Id = "CHRISTMASDAY-01",
                Date = new DateTime(year, 12, 25),
                EnglishName = "Christmas Day",
                LocalName = "Navidad",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? ChristmasDaySubstituteMonday(int year)
        {
            string[] subdivisionCodes;

            switch (year)
            {
                case 2011:
                    //25 December 2011 is a Sunday (BOE-A-2010-15722)
                    //Catalonia is also listed in this row, it is already covered by STSTEPHENSDAY-01 on the same day
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CL", "ES-EX", "ES-NC"];
                    break;
                case 2016:
                    //25 December 2016 is a Sunday (BOE-A-2015-11348)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CB", "ES-CL", "ES-CM", "ES-EX", "ES-IB", "ES-MD", "ES-MC", "ES-NC", "ES-VC"];
                    break;
                case 2022:
                    //25 December 2022 is a Sunday (BOE-A-2021-17113), Galicia is not listed
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CN", "ES-CB", "ES-CL", "ES-CM", "ES-EX", "ES-IB", "ES-RI", "ES-MD", "ES-MC", "ES-NC"];
                    break;
                default:
                    return null;
            }

            return new HolidaySpecification
            {
                Id = "CHRISTMASDAY-02",
                Date = new DateTime(year, 12, 26),
                EnglishName = "Christmas Day",
                LocalName = "Lunes siguiente a la Natividad del Señor",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = subdivisionCodes
            };
        }

        private HolidaySpecification? WhitMonday(int year)
        {
            //BOE-A-2010-15722, BOE-A-2015-11348, BOE-A-2021-17113
            if (year is 2011 or 2016 or 2022)
            {
                return this._catholicProvider.WhitMonday("Lunes de Pascua Granada", year).SetSubdivisionCodes("ES-CT");
            }

            return null;
        }

        private HolidaySpecification Assumption(int year)
        {
            return new HolidaySpecification
            {
                Id = "ASSUMPTION-01",
                Date = new DateTime(year, 8, 15),
                EnglishName = "Assumption",
                LocalName = "Asunción",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification DayOfMadrid(int year)
        {
            var date = year switch
            {
                2004 => new DateTime(year, 5, 3),
                2005 => new DateTime(year, 5, 3),
                2021 => new DateTime(year, 5, 3),
                _ => new DateTime(year, 5, 2),
            };

            return new HolidaySpecification
            {
                Id = "DAYOFMADRID-01",
                Date = date,
                EnglishName = "Day of Madrid",
                LocalName = "Fiesta de la Comunidad de Madrid",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-MD"]
            };
        }

        private HolidaySpecification? StJosephsDay(int year)
        {
            if (year < 2000)
            {
                return null;
            }

            string[] subdivisionCodes;

            switch (year)
            {
                case 2000:
                case 2001:
                case 2002:
                case 2003:
                case 2004:
                case 2005:
                case 2006:
                case 2007:
                case 2008:
                case 2009:
                    subdivisionCodes = ["ES-AR", "ES-CL", "ES-CM", "ES-EX", "ES-GA", "ES-MD", "ES-PV", "ES-VC"];
                    break;
                case 2010:
                    //BOE-A-2009-18477
                    subdivisionCodes = ["ES-CL", "ES-CM", "ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-RI", "ES-VC"];
                    break;
                case 2011:
                    //BOE-A-2010-15722
                    subdivisionCodes = ["ES-CM", "ES-GA", "ES-MC", "ES-VC"];
                    break;
                case 2012:
                    //BOE-A-2011-16116
                    subdivisionCodes = ["ES-CL", "ES-MD", "ES-MC", "ES-NC", "ES-RI", "ES-VC"];
                    break;
                case 2013:
                    //BOE-A-2012-13644, Madrid moves it to Monday 18 March
                    subdivisionCodes = ["ES-MC", "ES-VC"];
                    break;
                case 2014:
                    //BOE-A-2013-12147
                    subdivisionCodes = ["ES-MC", "ES-NC", "ES-VC"];
                    break;
                case 2015:
                    //BOE-A-2014-10823
                    subdivisionCodes = ["ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-VC"];
                    break;
                case 2016:
                    //BOE-A-2015-11348
                    subdivisionCodes = ["ES-MC", "ES-VC"];
                    break;
                case 2017:
                    //19 March 2017 is a Sunday, observed on Monday 20 March (BOE-A-2016-9244)
                    subdivisionCodes = ["ES-EX", "ES-MD"];
                    break;
                case 2018:
                    //BOE-A-2017-11639
                    subdivisionCodes = ["ES-MC", "ES-VC"];
                    break;
                case 2019:
                    //BOE-A-2018-14369
                    subdivisionCodes = ["ES-GA", "ES-MC", "ES-NC", "ES-PV", "ES-VC"];
                    break;
                case 2020:
                    //BOE-A-2019-14552
                    subdivisionCodes = ["ES-CM", "ES-GA", "ES-MC", "ES-NC", "ES-PV", "ES-VC"];
                    break;
                case 2021:
                    //BOE-A-2020-13343
                    subdivisionCodes = ["ES-EX", "ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-PV", "ES-VC"];
                    break;
                case 2022:
                    subdivisionCodes = ["ES-VC"];
                    break;
                case 2023:
                    //19 March 2023 is a Sunday, Madrid observes it on Monday 20 March (BOE-A-2022-16755)
                    subdivisionCodes = ["ES-MD"];
                    break;
                case 2024:
                case 2025:
                    //BOE-A-2023-22014, BOE-A-2024-21316
                    subdivisionCodes = ["ES-MC", "ES-VC"];
                    break;
                case 2026:
                    //BOE-A-2025-21667
                    subdivisionCodes = ["ES-GA", "ES-MC", "ES-NC", "ES-PV", "ES-VC"];
                    break;
                case 2027:
                    //BOE-A-2026-21254
                    subdivisionCodes = ["ES-GA", "ES-MD", "ES-MC", "ES-NC", "ES-VC"];
                    break;
                default:
                    //Not a Holiday in this year
                    return null;
            }

            return new HolidaySpecification
            {
                Id = "SAINTJOSEPHSDAY-01",
                Date = new DateTime(year, 3, 19),
                EnglishName = "Saint Joseph's Day",
                LocalName = "San José",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = subdivisionCodes,
                ObservedRuleSet = SundayToMonday(year is 2017 or 2023)
            };
        }

        private HolidaySpecification? StJosephsDayFollowingDay(int year)
        {
            //2015: Galicia has Friday 20 March instead of 19 March (BOE-A-2014-10823)
            if (year != 2015)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "SAINTJOSEPHSDAY-02",
                Date = new DateTime(year, 3, 20),
                EnglishName = "Day after Saint Joseph's Day",
                LocalName = "Día siguiente a San José",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-GA"]
            };
        }

        private HolidaySpecification? StJosephsDayMovedToMonday(int year)
        {
            //2013: Madrid moves Saint Joseph's Day from Tuesday 19 March to Monday 18 March (BOE-A-2012-13644)
            if (year != 2013)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "SAINTJOSEPHSDAY-03",
                Date = new DateTime(year, 3, 18),
                EnglishName = "Saint Joseph's Day",
                LocalName = "Traslado de San José",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-MD"]
            };
        }

        private HolidaySpecification? FallasMonday(int year)
        {
            //Regional holiday of the Valencian Community, listed for 2013 (BOE-A-2012-13644)
            if (year != 2013)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "FALLASMONDAY-01",
                Date = new DateTime(year, 3, 18),
                EnglishName = "Fallas Monday",
                LocalName = "Lunes de Fallas",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-VC"]
            };
        }

        private HolidaySpecification? SantiagoApostol(int year)
        {
            string[] subdivisionCodes;

            switch (year)
            {
                case 2011:
                    //BOE-A-2010-15722
                    subdivisionCodes = ["ES-CL", "ES-GA", "ES-MD", "ES-NC", "ES-PV", "ES-RI"];
                    break;
                case 2012:
                case 2014:
                    //BOE-A-2011-16116, BOE-A-2013-12147, Galicia is listed as "Día Nacional de Galicia"
                    subdivisionCodes = ["ES-CB", "ES-GA"];
                    break;
                case 2013:
                    //BOE-A-2012-13644, Galicia is listed as "Día Nacional de Galicia"
                    subdivisionCodes = ["ES-CB", "ES-GA", "ES-NC", "ES-PV"];
                    break;
                case 2015:
                    //BOE-A-2014-10823
                    subdivisionCodes = ["ES-GA", "ES-NC", "ES-PV"];
                    break;
                case 2016:
                    //BOE-A-2015-11348
                    subdivisionCodes = ["ES-GA", "ES-MD", "ES-NC", "ES-PV", "ES-RI"];
                    break;
                case 2017:
                    //BOE-A-2016-9244
                    subdivisionCodes = ["ES-GA", "ES-NC", "ES-PV"];
                    break;
                case 2018:
                    subdivisionCodes = ["ES-GA"];
                    break;
                case 2019:
                    //BOE-A-2018-14369
                    subdivisionCodes = ["ES-CB", "ES-GA", "ES-PV"];
                    break;
                case 2020:
                    subdivisionCodes = ["ES-GA", "ES-PV"];
                    break;
                case 2022:
                    //BOE-A-2021-17113
                    subdivisionCodes = ["ES-GA", "ES-MD", "ES-NC", "ES-PV"];
                    break;
                case 2023:
                    subdivisionCodes = ["ES-CL", "ES-GA", "ES-NC", "ES-PV"];
                    break;
                case 2024:
                    //BOE-A-2023-22014
                    subdivisionCodes = ["ES-CB", "ES-GA", "ES-MD", "ES-NC", "ES-PV"];
                    break;
                case 2025:
                    //BOE-A-2024-21316
                    subdivisionCodes = ["ES-GA", "ES-MD", "ES-NC", "ES-PV"];
                    break;
                case 2026:
                case 2027:
                    subdivisionCodes = ["ES-GA", "ES-PV"];
                    break;
                default:
                    return null;
            }

            return new HolidaySpecification
            {
                Id = "SANTIAGOAPOSTOL-01",
                Date = new DateTime(year, 7, 25),
                EnglishName = "Santiago Apóstol",
                LocalName = "Santiago Apóstol",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = subdivisionCodes
            };
        }

        private HolidaySpecification StStephensDay(int year)
        {
            string[] subdivisionCodes = year switch
            {
                //BOE-A-2012-13644, BOE-A-2013-12147, BOE-A-2018-14369, BOE-A-2019-14552, BOE-A-2024-21316, BOE-A-2025-21667
                2013 or 2014 or 2019 or 2020 or 2025 or 2026 => ["ES-CT", "ES-IB"],
                _ => ["ES-CT"]
            };

            return new HolidaySpecification
            {
                Id = "STSTEPHENSDAY-01",
                Date = new DateTime(year, 12, 26),
                EnglishName = "St. Stephen's Day",
                LocalName = "Feast of Saint Stephen",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = subdivisionCodes
            };
        }

        private HolidaySpecification DayOfTheValencianCommunity(int year)
        {
            return new HolidaySpecification
            {
                Id = "DAYOFTHEVALENCIANCOMMUNITY-01",
                Date = new DateTime(year, 10, 9),
                EnglishName = "Day of the Valencian Community",
                LocalName = "Dia de la Comunitat Valenciana",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-VC"]
            };
        }

        private HolidaySpecification LaBienAparecida(int year)
        {
            return new HolidaySpecification
            {
                Id = "FEASTLADYBIENAPARECIDA-01",
                Date = new DateTime(year, 9, 15),
                EnglishName = "Feast of Our Lady of Bien Aparecida",
                LocalName = "Festividad de la Bien Aparecida",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-CB"]
            };
        }

        private HolidaySpecification NationalDayOfCatalonia(int year)
        {
            return new HolidaySpecification
            {
                Id = "NATIONALDAYOFCATALONIA-01",
                Date = new DateTime(year, 9, 11),
                EnglishName = "National Day of Catalonia",
                LocalName = "Diada Nacional de Catalunya",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-CT"]
            };
        }

        private HolidaySpecification DayOfExtremadura(int year)
        {
            return new HolidaySpecification
            {
                Id = "DAYOFEXTREMADURA-01",
                Date = new DateTime(year, 9, 8),
                EnglishName = "Day of Extremadura",
                LocalName = "Día de Extremadura",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-EX"],
                //8 September is a Sunday, observed on Monday 9 September (BOE-A-2012-13644, BOE-A-2018-14369)
                ObservedRuleSet = SundayToMonday(year is 2013 or 2019)
            };
        }

        private HolidaySpecification DayOfAsturias(int year)
        {
            return new HolidaySpecification
            {
                Id = "DAYOFASTURIAS-01",
                Date = new DateTime(year, 9, 8),
                EnglishName = "Day of Asturias",
                LocalName = "Día de Asturias",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-AS"],
                //8 September is a Sunday, observed on Monday 9 September (BOE-A-2012-13644, BOE-A-2018-14369, BOE-A-2023-22014)
                ObservedRuleSet = SundayToMonday(year is 2013 or 2019 or 2024)
            };
        }

        private HolidaySpecification? DayOfTheCantabrianInstitutions(int year)
        {
            //Not in the list of public holidays for 2012, 2014 and 2015, Cantabria has Santiago Apóstol instead in 2012 and 2014
            //(BOE-A-2011-16116, BOE-A-2013-12147, BOE-A-2014-10823)
            if (year is 2012 or 2014 or 2015)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "DAYCANTABRIANINSTITUTIONS-01",
                Date = new DateTime(year, 7, 28),
                EnglishName = "Day of the Cantabrian Institutions",
                LocalName = "Día de las Instituciones de Cantabria",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-CB"]
            };
        }

        private HolidaySpecification StJohnsDay(int year)
        {
            string[] subdivisionCodes = year switch
            {
                //BOE-A-2012-13644, BOE-A-2015-11348
                2013 or 2016 => ["ES-CT", "ES-GA"],
                //BOE-A-2019-14552, BOE-A-2021-17113, BOE-A-2025-21667
                2020 or 2022 or 2026 => ["ES-CT", "ES-GA", "ES-VC"],
                //BOE-A-2009-18477, BOE-A-2010-15722, BOE-A-2013-12147, BOE-A-2014-10823, BOE-A-2016-9244, BOE-A-2026-21254
                2010 or 2011 or 2014 or 2015 or 2017 or 2027 => ["ES-CT"],
                _ => ["ES-CT", "ES-VC"]
            };

            return new HolidaySpecification
            {
                Id = "STJOHNSDAY-01",
                Date = new DateTime(year, 6, 24),
                EnglishName = "St. John's Day",
                LocalName = "Sant Joan",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = subdivisionCodes
            };
        }

        private HolidaySpecification DayOfLaRioja(int year)
        {
            return new HolidaySpecification
            {
                Id = "DAYOFLARIOJA-01",
                Date = new DateTime(year, 6, 9),
                EnglishName = "Day of La Rioja",
                LocalName = "Día de La Rioja",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-RI"],
                //9 June is a Sunday, observed on Monday 10 June (BOE-A-2012-13644, BOE-A-2018-14369, BOE-A-2023-22014)
                ObservedRuleSet = SundayToMonday(year is 2013 or 2019 or 2024)
            };
        }

        private HolidaySpecification DayOfMurcia(int year)
        {
            return new HolidaySpecification
            {
                Id = "DAYOFMURCIA-01",
                Date = new DateTime(year, 6, 9),
                EnglishName = "Day of Murcia",
                LocalName = "Día de la Región de Murcia",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-MC"],
                //9 June 2019 is a Sunday, observed on Monday 10 June (BOE-A-2018-14369)
                ObservedRuleSet = SundayToMonday(year == 2019)
            };
        }

        private HolidaySpecification? DayOfCastillaLaMancha(int year)
        {
            //Not in the list of public holidays for 2014 (BOE-A-2013-12147)
            if (year == 2014)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "DAYOFCASTILLALAMANCHA-01",
                Date = new DateTime(year, 5, 31),
                EnglishName = "Day of Castilla-La Mancha",
                LocalName = "Día de la Región Castilla-La Mancha",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-CM"]
            };
        }

        private HolidaySpecification? CastileAndLeonDay(int year)
        {
            switch (year)
            {
                case 2023:
                    return null;
                default:
                    break;
            }

            return new HolidaySpecification
            {
                Id = "CASTILEANDLEONDAY-01",
                Date = new DateTime(year, 4, 23),
                EnglishName = "Castile and León Day",
                LocalName = "Día de Castilla y León",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-CL"],
                //23 April 2017 is a Sunday, observed on Monday 24 April (BOE-A-2016-9244)
                ObservedRuleSet = SundayToMonday(year == 2017)
            };
        }

        private HolidaySpecification GalicianLiteratureDay(int year)
        {
            return new HolidaySpecification
            {
                Id = "GALICIANLITERATUREDAY-01",
                Date = new DateTime(year, 5, 17),
                EnglishName = "Galician Literature Day",
                LocalName = "Día das Letras Galegas",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-GA"]
            };
        }

        private HolidaySpecification DayOfAragon(int year)
        {
            var observedRuleSet = new ObservedRuleSet
            {
                Sunday = date => date.AddDays(1)
            };

            return new HolidaySpecification
            {
                Id = "DAYOFARAGON-01",
                Date = new DateTime(year, 4, 23),
                EnglishName = "Day of Aragón",
                LocalName = "San Jorge (Día de Aragón)",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-AR"],
                ObservedRuleSet = observedRuleSet
            };
        }

        private HolidaySpecification DayOfTheBalearicIslands(int year)
        {
            ObservedRuleSet? observedRuleSet = null;

            //Spain has no general rule for holidays falling on a Sunday, each region decides every year.
            //2026: 1 March is a Sunday, the Balearic Islands observe it on Monday 2 March (BOE-A-2025-21667)
            if (year == 2026)
            {
                observedRuleSet = new ObservedRuleSet
                {
                    Sunday = date => date.AddDays(1)
                };
            }

            return new HolidaySpecification
            {
                Id = "DAYOFTHEBALEARICISLANDS-01",
                Date = new DateTime(year, 3, 1),
                EnglishName = "Day of the Balearic Islands",
                LocalName = "Dia de les Illes Balears",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-IB"],
                ObservedRuleSet = observedRuleSet
            };
        }

        private HolidaySpecification? AssumptionSubstituteMonday(int year)
        {
            //A national holiday falling on a Sunday is not moved automatically,
            //each autonomous community decides every year whether it observes it on the following Monday.
            string[] subdivisionCodes;

            switch (year)
            {
                case 2010:
                    //15 August 2010 is a Sunday (BOE-A-2009-18477)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS"];
                    break;
                case 2021:
                    //15 August 2021 is a Sunday (BOE-A-2020-13343)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CN", "ES-CL"];
                    break;
                case 2027:
                    //15 August 2027 is a Sunday (BOE-A-2026-21254)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CN", "ES-CL", "ES-MD"];
                    break;
                default:
                    return null;
            }

            return new HolidaySpecification
            {
                Id = "ASSUMPTION-02",
                Date = new DateTime(year, 8, 16),
                EnglishName = "Assumption",
                LocalName = "Lunes siguiente a la Asunción de la Virgen",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = subdivisionCodes
            };
        }

        private HolidaySpecification? AssumptionSubstituteOtherDay(int year)
        {
            switch (year)
            {
                case 2027:
                    //15 August 2027 is a Sunday, Extremadura replaces it with Monday 11 October (BOE-A-2026-21254)
                    return new HolidaySpecification
                    {
                        Id = "ASSUMPTION-03",
                        Date = new DateTime(year, 10, 11),
                        EnglishName = "Assumption",
                        LocalName = "Sustitución 15 de agosto",
                        HolidayTypes = HolidayTypes.Public,
                        SubdivisionCodes = ["ES-EX"]
                    };
                default:
                    return null;
            }
        }

        private HolidaySpecification? BasqueCountryDay(int year)
        {
            //Regional holiday of the Basque Country, listed for 2011 to 2014 (BOE-A-2010-15722, BOE-A-2011-16116, BOE-A-2012-13644, BOE-A-2013-12147)
            if (year is < 2011 or > 2014)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "BASQUECOUNTRYDAY-01",
                Date = new DateTime(year, 10, 25),
                EnglishName = "Basque Country Day",
                LocalName = "Día del País Vasco-Euskadiko Eguna",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-PV"]
            };
        }

        private HolidaySpecification? FirstBasqueGovernmentAnniversary(int year)
        {
            //Regional holiday of the Basque Country, listed for 2016 and 2027 (BOE-A-2015-11348, BOE-A-2026-21254)
            if (year is not (2016 or 2027))
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "FIRSTBASQUEGOVERNMENTANNIVERSARY-01",
                Date = new DateTime(year, 10, 7),
                EnglishName = "Anniversary of the first Basque Government",
                LocalName = "Aniversario del primer Gobierno Vasco",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-PV"]
            };
        }

        private HolidaySpecification? AllSaintsDaySubstituteMonday(int year)
        {
            string[] subdivisionCodes;

            switch (year)
            {
                case 2015:
                    //1 November 2015 is a Sunday (BOE-A-2014-10823)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CB", "ES-CL", "ES-EX", "ES-GA"];
                    break;
                case 2020:
                    //1 November 2020 is a Sunday (BOE-A-2019-14552)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CL", "ES-EX", "ES-MD"];
                    break;
                case 2026:
                    //1 November 2026 is a Sunday (BOE-A-2025-21667)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CN", "ES-CM", "ES-CL", "ES-EX", "ES-MD", "ES-NC"];
                    break;
                default:
                    return null;
            }

            return new HolidaySpecification
            {
                Id = "ALLSAINTSDAY-02",
                Date = new DateTime(year, 11, 2),
                EnglishName = "All Saints Day",
                LocalName = "Día siguiente a Todos los Santos",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = subdivisionCodes
            };
        }

        private HolidaySpecification? ConstitutionDaySubstituteMonday(int year)
        {
            string[] subdivisionCodes;

            switch (year)
            {
                case 2015:
                    //6 December 2015 is a Sunday (BOE-A-2014-10823), Ceuta and Melilla are also listed but not modelled
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CM", "ES-CL", "ES-EX", "ES-MC", "ES-RI", "ES-VC"];
                    break;
                case 2020:
                    //6 December 2020 is a Sunday (BOE-A-2019-14552), Ceuta and Melilla are also listed but not modelled
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-IB", "ES-CN", "ES-CL", "ES-EX", "ES-MD", "ES-MC", "ES-NC", "ES-RI"];
                    break;
                case 2026:
                    //6 December 2026 is a Sunday (BOE-A-2025-21667), Melilla (ES-ML) is also listed but not modelled
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CB", "ES-CL", "ES-EX", "ES-MD", "ES-MC", "ES-RI"];
                    break;
                default:
                    return null;
            }

            return new HolidaySpecification
            {
                Id = "CONSTITUTIONDAY-02",
                Date = new DateTime(year, 12, 7),
                EnglishName = "Constitution Day",
                LocalName = "Lunes siguiente al Día de la Constitución Española",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = subdivisionCodes
            };
        }

        private HolidaySpecification? EpiphanySubstituteMonday(int year)
        {
            string[] subdivisionCodes;

            switch (year)
            {
                case 2013:
                    //6 January 2013 is a Sunday (BOE-A-2012-13644)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CN", "ES-CB", "ES-CM", "ES-CL", "ES-EX", "ES-MD", "ES-MC", "ES-NC"];
                    break;
                case 2019:
                    //6 January 2019 is a Sunday (BOE-A-2018-14369)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CN", "ES-CL", "ES-EX", "ES-MD", "ES-MC", "ES-NC"];
                    break;
                default:
                    return null;
            }

            return new HolidaySpecification
            {
                Id = "EPIPHANY-02",
                Date = new DateTime(year, 1, 7),
                EnglishName = "Epiphany",
                LocalName = "Lunes siguiente a la Epifanía del Señor",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = subdivisionCodes
            };
        }

        private HolidaySpecification? LabourDaySubstituteMonday(int year)
        {
            string[] subdivisionCodes;

            switch (year)
            {
                case 2011:
                    //1 May 2011 is a Sunday (BOE-A-2010-15722)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CB", "ES-VC", "ES-EX", "ES-MC"];
                    break;
                case 2016:
                    //1 May 2016 is a Sunday (BOE-A-2015-11348)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CN", "ES-CL", "ES-EX"];
                    break;
                case 2022:
                    //1 May 2022 is a Sunday (BOE-A-2021-17113)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CL", "ES-EX", "ES-MC"];
                    break;
                default:
                    return null;
            }

            return new HolidaySpecification
            {
                Id = "LABOURDAY-02",
                Date = new DateTime(year, 5, 2),
                EnglishName = "Labour Day",
                LocalName = "Lunes siguiente a la Fiesta del Trabajo",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = subdivisionCodes
            };
        }

        private HolidaySpecification? NationalDayOfSpainSubstituteMonday(int year)
        {
            string[] subdivisionCodes;

            switch (year)
            {
                case 2014:
                    //12 October 2014 is a Sunday (BOE-A-2013-12147)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CL", "ES-EX"];
                    break;
                case 2025:
                    //12 October 2025 is a Sunday (BOE-A-2024-21316)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CL", "ES-EX"];
                    break;
                default:
                    return null;
            }

            return new HolidaySpecification
            {
                Id = "NATIONALDAYOFSPAIN-02",
                Date = new DateTime(year, 10, 13),
                EnglishName = "National Day of Spain",
                LocalName = "Lunes siguiente a la Fiesta Nacional de España",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = subdivisionCodes
            };
        }

        private HolidaySpecification? ImmaculateConceptionSubstituteMonday(int year)
        {
            string[] subdivisionCodes;

            switch (year)
            {
                case 2013:
                    //8 December 2013 is a Sunday (BOE-A-2012-13644)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CL", "ES-EX", "ES-MC", "ES-RI"];
                    break;
                case 2019:
                    //8 December 2019 is a Sunday (BOE-A-2018-14369)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CB", "ES-CL", "ES-EX", "ES-MD", "ES-RI"];
                    break;
                case 2024:
                    //8 December 2024 is a Sunday (BOE-A-2023-22014)
                    subdivisionCodes = ["ES-AN", "ES-AR", "ES-AS", "ES-CL", "ES-EX", "ES-MC"];
                    break;
                default:
                    return null;
            }

            return new HolidaySpecification
            {
                Id = "IMMACULATECONCEPTION-02",
                Date = new DateTime(year, 12, 9),
                EnglishName = "Immaculate Conception",
                LocalName = "Lunes siguiente a la Inmaculada Concepción",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = subdivisionCodes
            };
        }

        private HolidaySpecification? FirstCircumnavigationAnniversary(int year)
        {
            //One-time regional holiday of the Basque Country, 500 years after the return of Juan Sebastián Elcano (BOE-A-2021-17113)
            if (year != 2022)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "FIRSTCIRCUMNAVIGATIONANNIVERSARY-01",
                Date = new DateTime(year, 9, 6),
                EnglishName = "500th anniversary of the first circumnavigation of the world",
                LocalName = "V Centenario Vuelta al Mundo",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-PV"]
            };
        }

        private static ObservedRuleSet? SundayToMonday(bool isMoved)
        {
            //Spain has no general rule for holidays falling on a Sunday, each region decides every year.
            if (!isMoved)
            {
                return null;
            }

            return new ObservedRuleSet
            {
                Sunday = date => date.AddDays(1)
            };
        }

        private HolidaySpecification DayOfAndalucia(int year)
        {
            ObservedRuleSet? observedRuleSet = null;

            //2010, 2016, 2021 and 2027: 28 February is a Sunday, Andalusia observes it on the following Monday
            //(BOE-A-2009-18477, BOE-A-2015-11348, BOE-A-2020-13343, BOE-A-2026-21254)
            if (year is 2010 or 2016 or 2021 or 2027)
            {
                observedRuleSet = new ObservedRuleSet
                {
                    Sunday = date => date.AddDays(1)
                };
            }

            return new HolidaySpecification
            {
                Id = "DAYOFANDALUCIA-01",
                Date = new DateTime(year, 2, 28),
                EnglishName = "Day of Andalucía",
                LocalName = "Día de Andalucía",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-AN"],
                ObservedRuleSet = observedRuleSet
            };
        }

        private HolidaySpecification DayOfTheCanaryIslands(int year)
        {
            return new HolidaySpecification
            {
                Id = "DAYOFTHECANARYISLANDS-01",
                Date = new DateTime(year, 5, 30),
                EnglishName = "Day of the Canary Islands",
                LocalName = "Día de Canarias",
                HolidayTypes = HolidayTypes.Public,
                SubdivisionCodes = ["ES-CN"],
                //30 May 2010 is a Sunday, observed on Monday 31 May (BOE-A-2009-18477)
                ObservedRuleSet = SundayToMonday(year == 2010)
            };
        }

        private HolidaySpecification? CarnivalTuesday(int year)
        {
            switch (year)
            {
                case 2024:
                    //BOE-A-2023-22014
                    return new HolidaySpecification
                    {
                        Id = "CARNIVALTUESDAY-01",
                        Date = new DateTime(year, 2, 13),
                        EnglishName = "Carnival Tuesday",
                        LocalName = "Martes de Carnaval",
                        HolidayTypes = HolidayTypes.Public,
                        SubdivisionCodes = ["ES-EX"]
                    };
                case 2023:
                    return new HolidaySpecification
                    {
                        Id = "CARNIVALTUESDAY-01",
                        Date = new DateTime(year, 2, 21),
                        EnglishName = "Carnival Tuesday",
                        LocalName = "Martes de Carnaval",
                        HolidayTypes = HolidayTypes.Public,
                        SubdivisionCodes = ["ES-EX"]
                    };
                default:
                    break;
            }

            return null;
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Spain",
                "https://www.boe.es/boe/dias/2020/11/02/pdfs/BOE-A-2020-13343.pdf",
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2009-18477", //2010
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2010-15722", //2011
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2011-16116", //2012
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2012-13644", //2013
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2013-12147", //2014
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2014-10823", //2015
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2015-11348", //2016
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2016-9244", //2017
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2017-11639", //2018
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2018-14369", //2019
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2019-14552", //2020
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2021-17113", //2022
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2022-16755", //2023
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2023-22014", //2024
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2024-21316", //2025
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2025-21667", //2026
                "https://www.boe.es/diario_boe/txt.php?id=BOE-A-2026-21254", //2027
            ];
        }
    }
}
