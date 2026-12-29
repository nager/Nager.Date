using Nager.Date.Extensions;
using Nager.Date.Helpers;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Philippines HolidayProvider
    /// </summary>
    internal sealed class PhilippinesHolidayProvider : AbstractHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Philippines HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public PhilippinesHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.PH)
        {
            this._catholicProvider = catholicProvider;
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            var lastMondayInAugust = DateHelper.FindLastDay(year, Month.August, DayOfWeek.Monday);

            var holidaySpecifications = new List<HolidaySpecification>
            {
                new HolidaySpecification
                {
                    Id = "NEWYEARSDAY-01",
                    Date = new DateTime(year, 1, 1),
                    EnglishName = "New Year's Day",
                    LocalName = "Bagong Taon",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "DAYOFVALOR-01",
                    Date = new DateTime(year, 4, 9),
                    EnglishName = "Day of Valor",
                    LocalName = "Araw ng Kagitingan",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour Day",
                    LocalName = "Araw ng Paggawa",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "INDEPENDENCEDAY-01",
                    Date = new DateTime(year, 6, 12),
                    EnglishName = "Independence Day",
                    LocalName = "Araw ng Kalayaan",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "NATIONALHEROESDAY-01",
                    Date = lastMondayInAugust,
                    EnglishName = "National Heroes Day",
                    LocalName = "Araw ng mga Bayani",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "BONIFACIODAY-01",
                    Date = new DateTime(year, 11, 30),
                    EnglishName = "Bonifacio Day",
                    LocalName = "Araw ni Gat Andres Bonifacio",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Araw ng Pasko",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "RIZALDAY-01",
                    Date = new DateTime(year, 12, 30),
                    EnglishName = "Rizal Day",
                    LocalName = "Araw ng Kamatayan ni Dr. Jose Rizal",
                    HolidayTypes = HolidayTypes.Public,
                },

                //special non-working holidays
                new HolidaySpecification
                {
                    Id = "NINOYAQUINODAY-01",
                    Date = new DateTime(year, 8, 21),
                    EnglishName = "Ninoy Aquino Day",
                    LocalName = "Araw ng Kamatayan ni Senador Benigno Simeon \"Ninoy\" Aquino Jr.",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ALLSAINTSDAY-01",
                    Date = new DateTime(year, 11, 1),
                    EnglishName = "All Saints' Day",
                    LocalName = "Araw ng mga Santo",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "IMMACULATECONCEPTIONMARY-01",
                    Date = new DateTime(year, 12, 8),
                    EnglishName = "Feast of the Immaculate Conception of Mary",
                    LocalName = "Kapistahan ng Immaculada Concepcion",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "LASTDAYOFTHEYEAR-01",
                    Date = new DateTime(year, 12, 31),
                    EnglishName = "Last Day of The Year",
                    LocalName = "Huling Araw ng Taon",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASEVE-01",
                    Date = new DateTime(year, 12, 24),
                    EnglishName = "Christmas Eve",
                    LocalName = "Christmas Eve",
                    HolidayTypes = HolidayTypes.Public,
                },

                this._catholicProvider.GoodFriday("Biyernes Santo", year),
                this._catholicProvider.EasterSaturday("Sabado de Gloria", year),
                this._catholicProvider.MaundyThursday("Huwebes Santo", year),
            };

            //Eid'l Fitr, Eid'l Adha, 31 October and 2 November are declared by proclamations of the President.
            //They are not calculated, only proclaimed dates are listed. Eid dates proclaimed before 2010 are not included.
            holidaySpecifications.AddIfNotNull(this.Ramadhan(year));
            holidaySpecifications.AddIfNotNull(this.Election2025(year));
            holidaySpecifications.AddIfNotNull(this.EidlAdha(year));
            holidaySpecifications.AddIfNotNull(this.IglesiaNiCristoAnniversary2025(year));
            holidaySpecifications.AddIfNotNull(this.AllSaintsDayEve(year));
            holidaySpecifications.AddIfNotNull(this.AllSoulsDay(year));
            holidaySpecifications.AddIfNotNull(this.ChineseNewYear(year));
            return holidaySpecifications;
        }

        private HolidaySpecification? Ramadhan(int year)
        {
            DateTime? date = year switch
            {
                2010 => new DateTime(2010, 9, 10), //proclamation no. 26
                2011 => new DateTime(2011, 8, 30), //proclamation no. 234
                2012 => new DateTime(2012, 8, 20), //proclamation no. 455
                2013 => new DateTime(2013, 8, 9), //proclamation no. 629
                2014 => new DateTime(2014, 7, 29), //proclamation no. 826
                2015 => new DateTime(2015, 7, 17), //proclamation no. 1070
                2016 => new DateTime(2016, 7, 6), //proclamation no. 6
                2017 => new DateTime(2017, 6, 26), //proclamation no. 235
                2018 => new DateTime(2018, 6, 15), //proclamation no. 514
                2019 => new DateTime(2019, 6, 5), //proclamation no. 729
                2020 => new DateTime(2020, 5, 25), //proclamation no. 944
                2021 => new DateTime(2021, 5, 13), //proclamation no. 1142
                2022 => new DateTime(2022, 5, 3), //proclamation no. 1356
                2023 => new DateTime(2023, 4, 21), //proclamation no. 201
                2024 => new DateTime(2024, 4, 10), //proclamation no. 514
                2025 => new DateTime(2025, 4, 1), //proclamation no. 839
                2026 => new DateTime(2026, 3, 20), //proclamation no. 1189
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "RAMADHAN-01",
                Date = date.Value,
                EnglishName = "Feast of Ramadhan",
                LocalName = "Eid’l Fitr",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        // proclamation no. 878
        private HolidaySpecification? Election2025(int year)
        {
            if (year == 2025)
            {
                return new HolidaySpecification
                {
                    Id = "MIDTERMELECTIONS-01",
                    Date = new DateTime(year, 5, 12),
                    EnglishName = "Midterm Elections",
                    LocalName = "Halalan 2025",
                    HolidayTypes = HolidayTypes.Public,
                };
            }

            return null;
        }

        private HolidaySpecification? EidlAdha(int year)
        {
            DateTime? date = year switch
            {
                2010 => new DateTime(2010, 11, 16), //proclamation no. 60
                2011 => new DateTime(2011, 11, 7), //proclamation no. 276
                2012 => new DateTime(2012, 10, 26), //proclamation no. 488
                2013 => new DateTime(2013, 10, 15), //proclamation no. 658
                2014 => new DateTime(2014, 10, 6), //proclamation no. 875
                2015 => new DateTime(2015, 9, 25), //proclamation no. 1128
                2016 => new DateTime(2016, 9, 12), //proclamation no. 56
                2017 => new DateTime(2017, 9, 1), //proclamation no. 297
                2018 => new DateTime(2018, 8, 21), //proclamation no. 556
                2019 => new DateTime(2019, 8, 12), //proclamation no. 789
                2020 => new DateTime(2020, 7, 31), //proclamation no. 985
                2021 => new DateTime(2021, 7, 20), //proclamation no. 1189
                2022 => new DateTime(2022, 7, 9), //proclamation no. 2
                2023 => new DateTime(2023, 6, 28), //proclamation no. 258
                2024 => new DateTime(2024, 6, 17), //proclamation no. 579
                2025 => new DateTime(2025, 6, 6), //proclamation no. 911
                2026 => new DateTime(2026, 5, 27), //proclamation no. 1264
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "FEASTOFSACRIFICE-01",
                Date = date.Value,
                EnglishName = "Feast of Sacrifice",
                LocalName = "Eid'l Adha",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        //proclamation no. 729, signed in 2024
        private HolidaySpecification? IglesiaNiCristoAnniversary2025(int year)
        {
            if (year == 2025)
            {
                return new HolidaySpecification
                {
                    Id = "IGLESIANICRISTOANNIVERSARY-01",
                    Date = new DateTime(year, 7, 27),
                    EnglishName = "Founding Anniversary of Iglesia ni Cristo",
                    LocalName = "Anibersaryo ng Pagkakatatag ng Iglesia ni Cristo",
                    HolidayTypes = HolidayTypes.Public,
                };
            }

            return null;
        }

        //the year in brackets is the year of the holiday, yearly lists are signed in the year before
        //proclamation no. 114 (1966), 1685 (1977), 1796 (1978), 2025 (1980), 2319 (1983), 39 (1986), 336 (1988),
        //485 (1994), 277 (2002), 839 (2005), 265 (2011), 1105 (2016), 50 (2017), 79 (2022) and 727 (2025)
        //not listed: 2001 (from noon only, proclamation no. 106) and 2003 (public sector only, proclamation no. 374)
        private HolidaySpecification? AllSaintsDayEve(int year)
        {
            if (year is 1966 or 1977 or 1978 or 1980 or 1983 or 1986 or 1988 or 1994 or 2002 or 2005 or 2011 or 2016 or 2017 or 2022 or 2025)
            {
                return new HolidaySpecification
                {
                    Id = "ALLSAINTSDAYEVE-01",
                    Date = new DateTime(year, 10, 31),
                    EnglishName = "All Saints' Day Eve",
                    LocalName = "All Saints' Day Eve",
                    HolidayTypes = HolidayTypes.Public,
                };
            }

            return null;
        }

        //the year in brackets is the year of the holiday, yearly lists are signed in the year before
        //proclamation no. 1918 (1979), 2130 (1981), 821 (1991), 77 (1992), 286 (1993), 910 (1996), 37 (1998),
        //202 (1999), 398 (2000), 106 (2001), 277 (2002), 1211 (2007), 1699 (2009), 295 (2012), 459 (2013),
        //269 (2018), 555 (2019), 845 (2020), 90 (2023), 368 (2024), 1006 (2026) and 1427 (2027)
        private HolidaySpecification? AllSoulsDay(int year)
        {
            if (year is 1979 or 1981 or (>= 1991 and <= 1993) or 1996 or (>= 1998 and <= 2002) or 2007 or 2009 or 2012 or 2013 or (>= 2018 and <= 2020) or 2023 or 2024 or 2026 or 2027)
            {
                return new HolidaySpecification
                {
                    Id = "ALLSOULSDAY-01",
                    Date = new DateTime(year, 11, 2),
                    EnglishName = "All Souls' Day",
                    LocalName = "Araw ng mga Kaluluwa",
                    HolidayTypes = HolidayTypes.Public,
                };
            }

            return null;
        }

        private HolidaySpecification? ChineseNewYear(int year)
        {
            var chineseCalendar = new ChineseLunisolarCalendar();
            if (year > chineseCalendar.MinSupportedDateTime.Year && year < chineseCalendar.MaxSupportedDateTime.Year)
            {
                var lunarNewYearDay = chineseCalendar.ToGregorianDate(year, 1, 1);

                return new HolidaySpecification
                {
                    Id = "CHINESENEWYEAR-01",
                    Date = lunarNewYearDay,
                    EnglishName = "Chinese New Year",
                    LocalName = "Chinese New Year",
                    HolidayTypes = HolidayTypes.Public,
                };
            }

            return null;
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                //pursuant to proclamation 727
                "https://www.officialgazette.gov.ph/downloads/2024/10oct/20241030-PROC-727-FRM.pdf",

                //pursuant to proclamation 878
                "https://www.officialgazette.gov.ph/downloads/2025/05may/20250506-PROC-878-FRM.pdf",

                //pursuant to proclamation 911
                "https://www.officialgazette.gov.ph/downloads/2025/05may/20250521-PROC-911-FRM.pdf",

                //pursuant to proclamation 1006
                "https://www.officialgazette.gov.ph/downloads/2025/09sep/20250903-PROC-1006-FRM.pdf",

                //pursuant to proclamation 1189
                "https://www.officialgazette.gov.ph/downloads/2026/03mar/20260312-PROC-1189-FRM_.pdf",

                //pursuant to proclamation 1264
                "https://www.officialgazette.gov.ph/downloads/2026/05may/20260521-PROC-1264-FRM.pdf",

                //pursuant to proclamation 1427
                "https://www.officialgazette.gov.ph/downloads/2026/09sep/20260908-PROC-1427-FRM.pdf",

                //all other proclamations, by year of signing
                "https://lawphil.net/executive/proc/proc.html"
            ];
        }
    }
}
