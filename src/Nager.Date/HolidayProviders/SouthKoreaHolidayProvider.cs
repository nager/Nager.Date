using Nager.Date.Extensions;
using Nager.Date.Models;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// South Korea HolidayProvider
    /// </summary>
    internal sealed class SouthKoreaHolidayProvider : AbstractHolidayProvider,
        ISubdivisionCodesProvider,
        IObservedRuleSetHolidayProvider
    {
        /// <summary>
        /// South Korea HolidayProvider
        /// </summary>
        public SouthKoreaHolidayProvider() : base(CountryCode.KR)
        {
        }

        /// <inheritdoc/>
        public IDictionary<string, string> GetSubdivisionCodes()
        {
            return new Dictionary<string, string>
            {
                { "KR-11", "Seoul-teukbyeolsi" },
                { "KR-26", "Busan-gwangyeoksi" },
                { "KR-27", "Daegu-gwangyeoksi" },
                { "KR-28", "Incheon-gwangyeoksi" },
                { "KR-29", "Gwangju-gwangyeoksi" },
                { "KR-30", "Daejeon-gwangyeoksi" },
                { "KR-31", "Ulsan-gwangyeoksi" },
                { "KR-41", "Gyeonggi-do" },
                { "KR-43", "Chungcheongbuk-do" },
                { "KR-44", "Chungcheongnam-do" },
                { "KR-46", "Jeollanam-do" },
                { "KR-47", "Gyeongsangbuk-do" },
                { "KR-48", "Gyeongsangnam-do" },
                { "KR-49", "Jeju-teukbyeoljachido" },
                { "KR-50", "Sejong" },
                { "KR-51", "Gangwon-teukbyeoljachido" },
                { "KR-52", "Jeonbuk-teukbyeoljachido" },
            };
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            var holidaySpecifications = this.GetSolarCalendarHolidays(year);

            //The substitute holidays of the lunisolar holidays depend on the dates of the solar calendar holidays.
            //Election days and temporary public holidays are not considered.
            var solarPublicHolidayDates = this.GetPublicHolidayDates(holidaySpecifications);
            holidaySpecifications.AddRangeIfNotNull(this.GetKoreanLunisolarHolidays(year, solarPublicHolidayDates));

            holidaySpecifications.AddIfNotNull(this.PresidentialElectionDay(year));
            holidaySpecifications.AddIfNotNull(this.NationalAssemblyElectionDay(year));
            holidaySpecifications.AddIfNotNull(this.LocalElectionDay(year));
            holidaySpecifications.AddRangeIfNotNull(this.TemporaryPublicHolidays(year));

            return holidaySpecifications;
        }

        /// <summary>
        /// Public holidays on a fixed date of the solar calendar
        /// </summary>
        private List<HolidaySpecification> GetSolarCalendarHolidays(int year)
        {
            var holidaySpecifications = new List<HolidaySpecification>
            {
                new HolidaySpecification
                {
                    Id = "NEWYEARSDAY-01",
                    Date = new DateTime(year, 1, 1),
                    EnglishName = "New Year's Day",
                    LocalName = "새해",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = this.GetNextDayObservedRuleSet(year, isHolidayPeriod: true),
                },
            };

            holidaySpecifications.AddRangeIfNotNull(this.NewYearHolidays(year));
            holidaySpecifications.AddIfNotNull(this.ArborDay(year));
            holidaySpecifications.AddIfNotNull(this.ChildrensDay(year));
            holidaySpecifications.AddIfNotNull(this.MemorialDay(year));
            holidaySpecifications.AddIfNotNull(this.ArmedForcesDay(year));
            holidaySpecifications.AddIfNotNull(this.UnitedNationsDay(year));
            holidaySpecifications.AddIfNotNull(this.LabourDay(year));
            holidaySpecifications.AddIfNotNull(this.ConstitutionDay(year));
            holidaySpecifications.AddIfNotNull(this.IndependenceMovementDay(year));
            holidaySpecifications.AddIfNotNull(this.LiberationDay(year));
            holidaySpecifications.AddIfNotNull(this.NationalFoundationDay(year));
            holidaySpecifications.AddIfNotNull(this.HangulDay(year));
            holidaySpecifications.AddIfNotNull(this.ChristmasDay(year));

            return holidaySpecifications;
        }

        /// <summary>
        /// Temporary public holidays (임시공휴일), designated individually by the government
        /// </summary>
        private HolidaySpecification[] TemporaryPublicHolidays(int year)
        {
            //Every entry has its own Id, the Id must not change when an entry is added to a year
            (string Id, DateTime Date, string EnglishName, string[]? SubdivisionCodes)[] items = year switch
            {
                //Cabinet decision 1980-10-10 (National Archives of Korea)
                1980 => [("TEMPORARYPUBLICHOLIDAY-01", new DateTime(1980, 10, 22), "Constitutional Referendum Day", null)],
                //Cabinet decision 1988-08-11 (National Archives of Korea)
                1988 => [("TEMPORARYPUBLICHOLIDAY-01", new DateTime(1988, 9, 17), "Seoul Olympics Opening Day", null)],
                //행정자치부공고 제2002-62호
                2002 => [("TEMPORARYPUBLICHOLIDAY-01", new DateTime(2002, 7, 1), "FIFA World Cup Celebration Day", null)],
                //Regional temporary public holidays, 행정자치부공고 제2005-122호 and 제2005-17호
                //The referendum on the radioactive waste disposal site on 2005-11-02 is not included,
                //it was a temporary public holiday only in four municipalities (no ISO 3166-2 subdivision)
                2005 => [
                    ("TEMPORARYPUBLICHOLIDAY-01", new DateTime(2005, 7, 27), "Residents' Referendum Day", ["KR-49"]),
                    ("TEMPORARYPUBLICHOLIDAY-02", new DateTime(2005, 11, 18), "APEC Summit Day", ["KR-26"])
                ],
                //인사혁신처공고 제2015-358호
                2015 => [("TEMPORARYPUBLICHOLIDAY-01", new DateTime(2015, 8, 14), "Temporary Public Holiday", null)],
                //인사혁신처공고 제2016-218호
                2016 => [("TEMPORARYPUBLICHOLIDAY-01", new DateTime(2016, 5, 6), "Temporary Public Holiday", null)],
                //인사혁신처공고 제2017-299호
                2017 => [("TEMPORARYPUBLICHOLIDAY-01", new DateTime(2017, 10, 2), "Temporary Public Holiday", null)],
                //인사혁신처공고 제2020-378호
                2020 => [("TEMPORARYPUBLICHOLIDAY-01", new DateTime(2020, 8, 17), "Temporary Public Holiday", null)],
                //인사혁신처공고 제2023-400호
                2023 => [("TEMPORARYPUBLICHOLIDAY-01", new DateTime(2023, 10, 2), "Temporary Public Holiday", null)],
                //인사혁신처공고 제2024-309호
                2024 => [("TEMPORARYPUBLICHOLIDAY-01", new DateTime(2024, 10, 1), "Armed Forces Day", null)],
                //인사혁신처공고 제2025-28호
                2025 => [("TEMPORARYPUBLICHOLIDAY-01", new DateTime(2025, 1, 27), "Temporary Public Holiday", null)],
                _ => []
            };

            var holidaySpecifications = new List<HolidaySpecification>();

            foreach (var item in items)
            {
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = item.Id,
                    Date = item.Date,
                    EnglishName = item.EnglishName,
                    LocalName = "임시공휴일",
                    HolidayTypes = HolidayTypes.Public,
                    SubdivisionCodes = item.SubdivisionCodes,
                });
            }

            return [.. holidaySpecifications];
        }

        // Election days
        // Until 2006 the election day of every term-expiration public election was designated individually as a
        // temporary public holiday by the cabinet (reason of the amendment by Presidential Decree No. 19674),
        // since 2006-09-06 the election day of a term-expiration election is a public holiday by the
        // Regulation on Holidays of Government Offices, Art. 2 No. 10-2 (Presidential Decree No. 19674).
        // Special elections (e.g. 2017, 2025) are still designated individually as temporary public holidays.
        // Included are the term-expiration elections under the Public Official Election Act of 1994 (since 1995).
        // Election days and referendums before 1995 are not included, no official source per election has been found yet.

        private HolidaySpecification? PresidentialElectionDay(int year)
        {
            DateTime? date = year switch
            {
                1997 => new DateTime(1997, 12, 18), //Temporary public holiday, term-expiration election
                2002 => new DateTime(2002, 12, 19), //Temporary public holiday, 행정자치부공고 제2002-150호
                2007 => new DateTime(2007, 12, 19),
                2012 => new DateTime(2012, 12, 19),
                2017 => new DateTime(2017, 5, 9), //Special election, temporary public holiday, 인사혁신처공고 제2017-90호
                2022 => new DateTime(2022, 3, 9),
                2025 => new DateTime(2025, 6, 3), //Special election, temporary public holiday, 인사혁신처공고 제2025-133호
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "PRESIDENTIALELECTIONDAY-01",
                Date = date.Value,
                EnglishName = "Presidential Election Day",
                LocalName = "대통령 선거일",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? NationalAssemblyElectionDay(int year)
        {
            DateTime? date = year switch
            {
                1996 => new DateTime(1996, 4, 11), //Temporary public holiday, term-expiration election
                2000 => new DateTime(2000, 4, 13), //Temporary public holiday, term-expiration election
                2004 => new DateTime(2004, 4, 15), //Temporary public holiday, 행정자치부공고 제2004-47호
                2008 => new DateTime(2008, 4, 9),
                2012 => new DateTime(2012, 4, 11),
                2016 => new DateTime(2016, 4, 13),
                2020 => new DateTime(2020, 4, 15),
                2024 => new DateTime(2024, 4, 10),
                2028 => new DateTime(2028, 4, 12), //KASI calendar data 2028
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "NATIONALASSEMBLYELECTIONDAY-01",
                Date = date.Value,
                EnglishName = "National Assembly Election Day",
                LocalName = "국회의원 선거일",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? LocalElectionDay(int year)
        {
            DateTime? date = year switch
            {
                1995 => new DateTime(1995, 6, 27), //Temporary public holiday, term-expiration election
                1998 => new DateTime(1998, 6, 4), //Temporary public holiday, term-expiration election
                2002 => new DateTime(2002, 6, 13), //Temporary public holiday, 행정자치부공고 제2002-46호
                2006 => new DateTime(2006, 5, 31), //Temporary public holiday, 행정자치부공고 제2006-68호
                2010 => new DateTime(2010, 6, 2),
                2014 => new DateTime(2014, 6, 4),
                2018 => new DateTime(2018, 6, 13),
                2022 => new DateTime(2022, 6, 1),
                2026 => new DateTime(2026, 6, 3),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "LOCALELECTIONDAY-01",
                Date = date.Value,
                EnglishName = "Local Election Day",
                LocalName = "지방 선거일",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        /// <summary>
        /// Next-day rule (익일휴무제): if a public holiday falls on a Sunday, the next day is a public holiday as well
        /// <list type="bullet">
        /// <item>Presidential Decree No. 1461 (in force from 1959-03-27) until State Council Decree No. 152 (in force from 1961-01-01),
        /// for every public holiday</item>
        /// <item>Presidential Decree No. 12616 (in force from 1989-02-01) until Presidential Decree No. 13155 (in force from 1991-01-01),
        /// only for the public holidays outside of the holiday periods (연휴외의 공휴일)</item>
        /// </list>
        /// </summary>
        /// <param name="year">The year</param>
        /// <param name="isHolidayPeriod">The holiday is part of a holiday period (New Year, Seollal, Chuseok)</param>
        private ObservedRuleSet? GetNextDayObservedRuleSet(int year, bool isHolidayPeriod = false)
        {
            if (year == 1959 || year == 1960)
            {
                var startDate = new DateTime(1959, 3, 27);

                return new ObservedRuleSet
                {
                    Sunday = date => date < startDate ? date : date.AddDays(1),
                };
            }

            //Not modeled: in 1990 Chuseok fell on National Foundation Day (October 3), no official source has been found
            //whether October 5, 1990 was a public holiday by the next-day rule
            if ((year == 1989 || year == 1990) && !isHolidayPeriod)
            {
                return new ObservedRuleSet
                {
                    Sunday = date => date.AddDays(1),
                };
            }

            return null;
        }

        /// <summary>
        /// Substitute holiday rule of a public holiday on a fixed date of the solar calendar
        /// </summary>
        /// <param name="year">The year</param>
        /// <param name="substituteHolidayStartYear">
        /// The first year in which the holiday has a substitute holiday if it falls on a Saturday or a Sunday
        /// (Regulation on Holidays of Government Offices, Art. 3)
        /// </param>
        private ObservedRuleSet? GetSolarHolidayObservedRuleSet(int year, int substituteHolidayStartYear)
        {
            if (year >= substituteHolidayStartYear)
            {
                return new ObservedRuleSet
                {
                    Saturday = date => date.AddDays(2),
                    Sunday = date => date.AddDays(1),
                };
            }

            return this.GetNextDayObservedRuleSet(year);
        }

        /// <summary>
        /// January 2 and January 3, public holidays since the first regulation of 1949.
        /// January 3 was removed by Presidential Decree No. 12616 (1989-02-01),
        /// January 2 by Presidential Decree No. 15939 (1999-01-01)
        /// </summary>
        private HolidaySpecification[] NewYearHolidays(int year)
        {
            var holidaySpecifications = new List<HolidaySpecification>();

            if (year >= 1950 && year <= 1998)
            {
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "NEWYEARSDAY-02",
                    Date = new DateTime(year, 1, 2),
                    EnglishName = "New Year's Day",
                    LocalName = "새해",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = this.GetNextDayObservedRuleSet(year, isHolidayPeriod: true),
                });
            }

            if (year >= 1950 && year <= 1989)
            {
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "NEWYEARSDAY-03",
                    Date = new DateTime(year, 1, 3),
                    EnglishName = "New Year's Day",
                    LocalName = "새해",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = this.GetNextDayObservedRuleSet(year, isHolidayPeriod: true),
                });
            }

            return [.. holidaySpecifications];
        }

        private HolidaySpecification? ArborDay(int year)
        {
            //Public holiday since the first regulation of 1949 (enacted on 1949-06-04),
            //removed from 2006 by Presidential Decree No. 18893 (2005-06-30)
            if (year < 1950 || year > 2005)
            {
                return null;
            }

            //In 1960 Arbor Day was replaced by the Erosion Control Day on March 15 (Presidential Decree No. 1568, in force from 1960-03-16),
            //Arbor Day was restored before March 15, 1961 (State Council Decree No. 210, in force from 1961-02-27)
            if (year == 1960)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "ARBORDAY-01",
                Date = new DateTime(year, 4, 5),
                EnglishName = "Arbor Day",
                LocalName = "식목일",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = this.GetNextDayObservedRuleSet(year),
            };
        }

        private HolidaySpecification? ArmedForcesDay(int year)
        {
            //Public holiday since Presidential Decree No. 8235 (1976-09-03),
            //removed by Presidential Decree No. 13155 (1991-01-01)
            if (year < 1976 || year > 1990)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "ARMEDFORCESDAY-01",
                Date = new DateTime(year, 10, 1),
                EnglishName = "Armed Forces Day",
                LocalName = "국군의 날",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = this.GetNextDayObservedRuleSet(year),
            };
        }

        private HolidaySpecification? ChildrensDay(int year)
        {
            //Public holiday since Presidential Decree No. 7538 (1975-01-27)
            if (year < 1975)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "CHILDRENSDAY-01",
                Date = new DateTime(year, 5, 5),
                EnglishName = "Children's Day",
                LocalName = "어린이날",
                HolidayTypes = HolidayTypes.Public,
                //Substitute holiday since the amendment of November 2013 (Presidential Decree No. 24828, first applied in 2014)
                ObservedRuleSet = this.GetSolarHolidayObservedRuleSet(year, 2014),
            };
        }

        private HolidaySpecification? MemorialDay(int year)
        {
            //Public holiday since the amendment of 1956-04-19
            if (year < 1956)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "MEMORIALDAY-01",
                Date = new DateTime(year, 6, 6),
                EnglishName = "Memorial Day",
                LocalName = "현충일",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = this.GetNextDayObservedRuleSet(year),
            };
        }

        private HolidaySpecification? UnitedNationsDay(int year)
        {
            //Public holiday since the amendment of 1950-09-18,
            //removed by Presidential Decree No. 8235 (1976-09-03)
            if (year < 1950 || year > 1975)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "UNITEDNATIONSDAY-01",
                Date = new DateTime(year, 10, 24),
                EnglishName = "United Nations Day",
                LocalName = "국제연합일",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = this.GetNextDayObservedRuleSet(year),
            };
        }

        private HolidaySpecification IndependenceMovementDay(int year)
        {
            return new HolidaySpecification
            {
                Id = "INDEPENDENCEMOVEMENTDAY-01",
                Date = new DateTime(year, 3, 1),
                EnglishName = "Independence Movement Day",
                LocalName = "3·1절",
                HolidayTypes = HolidayTypes.Public,
                //Substitute holiday since the amendment of August 2021 (Presidential Decree No. 31930), first applied in 2022
                ObservedRuleSet = this.GetSolarHolidayObservedRuleSet(year, 2022),
            };
        }

        private HolidaySpecification LiberationDay(int year)
        {
            return new HolidaySpecification
            {
                Id = "LIBERATIONDAY-01",
                Date = new DateTime(year, 8, 15),
                EnglishName = "Liberation Day",
                LocalName = "광복절",
                HolidayTypes = HolidayTypes.Public,
                //Substitute holiday since the amendment of August 2021 (Presidential Decree No. 31930), first on 2021-08-16
                ObservedRuleSet = this.GetSolarHolidayObservedRuleSet(year, 2021),
            };
        }

        private HolidaySpecification NationalFoundationDay(int year)
        {
            return new HolidaySpecification
            {
                Id = "NATIONALFOUNDATIONDAY-01",
                Date = new DateTime(year, 10, 3),
                EnglishName = "National Foundation Day",
                LocalName = "개천절",
                HolidayTypes = HolidayTypes.Public,
                //Substitute holiday since the amendment of August 2021 (Presidential Decree No. 31930), first on 2021-10-04
                ObservedRuleSet = this.GetSolarHolidayObservedRuleSet(year, 2021),
            };
        }

        private HolidaySpecification HangulDay(int year)
        {
            var holidayTypes = HolidayTypes.Public;

            //Removed from the public holidays by Presidential Decree No. 13155 (1991-01-01),
            //public holiday again since Presidential Decree No. 24273 (2012-12-28)
            if (year >= 1991 && year <= 2012)
            {
                holidayTypes = HolidayTypes.Observance;
            }

            return new HolidaySpecification
            {
                Id = "HANGULDAY-01",
                Date = new DateTime(year, 10, 9),
                EnglishName = "Hangul Day",
                LocalName = "한글날",
                HolidayTypes = holidayTypes,
                //Substitute holiday since the amendment of August 2021 (Presidential Decree No. 31930), first on 2021-10-11
                ObservedRuleSet = this.GetSolarHolidayObservedRuleSet(year, 2021),
            };
        }

        private HolidaySpecification ChristmasDay(int year)
        {
            return new HolidaySpecification
            {
                Id = "CHRISTMASDAY-01",
                Date = new DateTime(year, 12, 25),
                EnglishName = "Christmas Day",
                LocalName = "크리스마스",
                HolidayTypes = HolidayTypes.Public,
                //Substitute holiday since the amendment of May 2023 (Presidential Decree No. 33448)
                ObservedRuleSet = this.GetSolarHolidayObservedRuleSet(year, 2023),
            };
        }

        private HolidaySpecification? LabourDay(int year)
        {
            if (year < 2026)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "LABOURDAY-01",
                Date = new DateTime(year, 5, 1),
                EnglishName = "Labour Day",
                LocalName = "노동절",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = this.GetSolarHolidayObservedRuleSet(year, 2026),
            };
        }

        private HolidaySpecification ConstitutionDay(int year)
        {
            var holidayTypes = HolidayTypes.Public;

            if (year >= 2008 && year < 2026)
            {
                holidayTypes = HolidayTypes.Observance;
            }

            return new HolidaySpecification
            {
                Id = "CONSTITUTIONDAY-01",
                Date = new DateTime(year, 7, 17),
                EnglishName = "Constitution Day",
                LocalName = "제헌절",
                HolidayTypes = holidayTypes,
                //Substitute holiday since the amendment of April 2026 (Presidential Decree No. 36290)
                ObservedRuleSet = this.GetSolarHolidayObservedRuleSet(year, 2026),
            };
        }

        /// <summary>
        /// Collects the dates (including substitute dates) of the given public holidays
        /// </summary>
        private HashSet<DateTime> GetPublicHolidayDates(IEnumerable<HolidaySpecification> holidaySpecifications)
        {
            var holidayDates = new HashSet<DateTime>();

            foreach (var holidaySpecification in holidaySpecifications)
            {
                if (!holidaySpecification.HolidayTypes.HasFlag(HolidayTypes.Public))
                {
                    continue;
                }

                holidayDates.Add(holidaySpecification.Date);

                var observedDate = holidaySpecification.ObservedRuleSet?.GetObservedDate(holidaySpecification.Date);
                if (observedDate.HasValue)
                {
                    holidayDates.Add(observedDate.Value);
                }
            }

            return holidayDates;
        }

        /// <summary>
        /// Gets the first day on or after the given date that is neither a Saturday, a Sunday nor one of the given holidays
        /// </summary>
        private DateTime GetNextNonHoliday(DateTime date, HashSet<DateTime> holidayDates)
        {
            while (date.DayOfWeek == DayOfWeek.Saturday ||
                date.DayOfWeek == DayOfWeek.Sunday ||
                holidayDates.Contains(date))
            {
                date = date.AddDays(1);
            }

            return date;
        }

        /// <summary>
        /// Creates a rule set that applies the same rule on every day of the week
        /// </summary>
        private ObservedRuleSet GetObservedRuleSet(Func<DateTime, DateTime> getObservedDate)
        {
            return new ObservedRuleSet
            {
                Monday = getObservedDate,
                Tuesday = getObservedDate,
                Wednesday = getObservedDate,
                Thursday = getObservedDate,
                Friday = getObservedDate,
                Saturday = getObservedDate,
                Sunday = getObservedDate,
            };
        }

        /// <summary>
        /// Substitute holiday: if the holiday falls on a Saturday, a Sunday or another public holiday,
        /// the first following day that is neither a weekend day nor a public holiday is a holiday
        /// </summary>
        private ObservedRuleSet GetSubstituteHolidayObservedRuleSet(HashSet<DateTime> otherHolidayDates)
        {
            return this.GetObservedRuleSet(date => this.GetNextNonHoliday(date, otherHolidayDates));
        }

        /// <summary>
        /// Substitute holidays of a holiday period of consecutive days (Seollal, Chuseok): every day that falls on a Sunday
        /// or another public holiday is substituted by the first day after it that is neither a weekend day,
        /// a public holiday, a day of the holiday period nor an already assigned substitute holiday
        /// </summary>
        /// <returns>The rule set for each given date, <see langword="null"/> if the day has no substitute holiday</returns>
        private ObservedRuleSet?[] GetHolidayPeriodObservedRuleSets(DateTime[] dates, HashSet<DateTime> otherHolidayDates)
        {
            var holidayDates = new HashSet<DateTime>(otherHolidayDates);
            holidayDates.UnionWith(dates);

            var observedRuleSets = new ObservedRuleSet?[dates.Length];

            for (var i = 0; i < dates.Length; i++)
            {
                var date = dates[i];
                if (date.DayOfWeek != DayOfWeek.Sunday && !otherHolidayDates.Contains(date))
                {
                    continue;
                }

                var substituteDate = this.GetNextNonHoliday(date.AddDays(1), holidayDates);
                holidayDates.Add(substituteDate);

                observedRuleSets[i] = this.GetObservedRuleSet(_ => substituteDate);
            }

            return observedRuleSets;
        }

        private HolidaySpecification[] GetKoreanLunisolarHolidays(int year, HashSet<DateTime> solarPublicHolidayDates)
        {
            var holidaySpecifications = new List<HolidaySpecification>();

            var koreanCalendar = new KoreanLunisolarCalendar();
            if (year >= koreanCalendar.MinSupportedDateTime.Year && year < koreanCalendar.MaxSupportedDateTime.Year)
            {
                var lunarNewYear1 = koreanCalendar.ToGregorianDate(year, 1, 1);
                var lunarNewYear2 = lunarNewYear1.AddDays(+1); //The day after Seollal
                var lunarNewYear3 = lunarNewYear1.AddDays(-1); //The day before Seollal

                var buddhaBday = koreanCalendar.ToGregorianDate(year, 4, 8);

                var chuseok1 = koreanCalendar.ToGregorianDate(year, 8, 14);
                var chuseok2 = chuseok1.AddDays(+1);
                var chuseok3 = chuseok2.AddDays(+1);

                //The dates stay on the days of the lunisolar calendar, a substitute holiday only changes the observed date.
                //Regulation on Holidays of Government Offices, Art. 3 (added by Presidential Decree No. 24828 of
                //November 2013, first applied in 2014): a Seollal or Chuseok day on a Sunday or another public holiday
                //is substituted by the next non-holiday (e.g. 2016, the day before Seollal on Sunday Feb 7 ->
                //substitute holiday on Feb 10, 2017 and 2028, Chuseok on National Foundation Day).
                //Before 2014 there was no substitute holiday for Seollal and Chuseok, only the next-day rule of 1959 and 1960
                //applied to them, the next-day rule of 1989 and 1990 did not apply to the holiday periods (연휴외의 공휴일).
                ObservedRuleSet?[] lunarNewYearObservedRuleSets;
                ObservedRuleSet?[] chuseokObservedRuleSets;

                if (year >= 2014)
                {
                    lunarNewYearObservedRuleSets = this.GetHolidayPeriodObservedRuleSets(
                        [lunarNewYear3, lunarNewYear1, lunarNewYear2],
                        solarPublicHolidayDates);

                    chuseokObservedRuleSets = this.GetHolidayPeriodObservedRuleSets(
                        [chuseok1, chuseok2, chuseok3],
                        solarPublicHolidayDates);
                }
                else
                {
                    var nextDayObservedRuleSet = this.GetNextDayObservedRuleSet(year, isHolidayPeriod: true);

                    lunarNewYearObservedRuleSets = [nextDayObservedRuleSet, nextDayObservedRuleSet, nextDayObservedRuleSet];
                    chuseokObservedRuleSets = [nextDayObservedRuleSet, nextDayObservedRuleSet, nextDayObservedRuleSet];
                }

                //Presidential Decree No. 11615 (1985-01-21): the first day of the lunisolar year becomes a public holiday (민속의 날)
                //Presidential Decree No. 12616 (1989-02-01): renamed to Seollal (설날), the day before and the day after are added
                if (year >= 1985)
                {
                    holidaySpecifications.Add(new HolidaySpecification
                    {
                        Id = "LUNARNEWYEAR-01",
                        Date = lunarNewYear1,
                        EnglishName = year >= 1989 ? "Lunar New Year" : "Folklore Day",
                        LocalName = year >= 1989 ? "설날" : "민속의 날",
                        HolidayTypes = HolidayTypes.Public,
                        ObservedRuleSet = lunarNewYearObservedRuleSets[1],
                    });
                }

                if (year >= 1989)
                {
                    holidaySpecifications.Add(new HolidaySpecification
                    {
                        Id = "LUNARNEWYEAR-02",
                        Date = lunarNewYear2,
                        EnglishName = "Lunar New Year",
                        LocalName = "설날",
                        HolidayTypes = HolidayTypes.Public,
                        ObservedRuleSet = lunarNewYearObservedRuleSets[2],
                    });
                    holidaySpecifications.Add(new HolidaySpecification
                    {
                        Id = "LUNARNEWYEAR-03",
                        Date = lunarNewYear3,
                        EnglishName = "Lunar New Year",
                        LocalName = "설날",
                        HolidayTypes = HolidayTypes.Public,
                        ObservedRuleSet = lunarNewYearObservedRuleSets[0],
                    });
                }

                //Presidential Decree No. 7538 (1975-01-27): Buddha's Birthday becomes a public holiday (석가탄신일)
                //Presidential Decree No. 28394 (2017-10-17): renamed to 부처님오신날
                if (year >= 1975)
                {
                    holidaySpecifications.Add(new HolidaySpecification
                    {
                        Id = "BUDDHASBIRTHDAY-01",
                        Date = buddhaBday,
                        EnglishName = "Buddha's Birthday",
                        LocalName = year >= 2018 ? "부처님 오신 날" : "석가탄신일",
                        HolidayTypes = HolidayTypes.Public,
                        //Regulation on Holidays of Government Offices, amendment of May 2023 (Presidential Decree No. 33448):
                        //substitute holiday also if Buddha's Birthday falls on a weekend or another public holiday
                        //(e.g. 2025, Buddha's Birthday and Children's Day on May 5 -> substitute holiday on May 6)
                        ObservedRuleSet = year >= 2023
                            ? this.GetSubstituteHolidayObservedRuleSet(solarPublicHolidayDates)
                            : this.GetNextDayObservedRuleSet(year)
                    });
                }

                //Presidential Decree No. 11962 (1986-09-11): the day after Chuseok is added
                //Presidential Decree No. 12616 (1989-02-01): the day before Chuseok is added
                if (year >= 1989)
                {
                    holidaySpecifications.Add(new HolidaySpecification
                    {
                        Id = "CHUSEOK-01",
                        Date = chuseok1,
                        EnglishName = "Chuseok",
                        LocalName = "추석",
                        HolidayTypes = HolidayTypes.Public,
                        ObservedRuleSet = chuseokObservedRuleSets[0],
                    });
                }

                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "CHUSEOK-02",
                    Date = chuseok2,
                    EnglishName = "Chuseok",
                    LocalName = "추석",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = chuseokObservedRuleSets[1],
                });

                if (year >= 1986)
                {
                    holidaySpecifications.Add(new HolidaySpecification
                    {
                        Id = "CHUSEOK-03",
                        Date = chuseok3,
                        EnglishName = "Chuseok",
                        LocalName = "추석",
                        HolidayTypes = HolidayTypes.Public,
                        ObservedRuleSet = chuseokObservedRuleSets[2],
                    });
                }
            }

            return [.. holidaySpecifications];
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_South_Korea", //South Korea's public holidays
                "https://www.law.go.kr/lsInfoP.do?lsiSeq=233829#0000",
                "https://m.korea.kr/news/policyNewsView.do?newsId=148912746", //Substitute holiday for Buddha's Birthday and Christmas Day (2023)
                "https://astro.kasi.re.kr/life/post/calendarData?year=2025", //Substitute holiday for Buddha's Birthday on May 6 (2025)
                "https://news.seoul.go.kr/gov/?p=61716", //Substitute holiday for Seollal, Chuseok and Children's Day (2013)
                "https://m.korea.kr/news/issueQAView.do?newsId=148842064", //Chuseok holidays from September 30 to October 9 (2017)
                "https://astro.kasi.re.kr/life/post/calendarData?year=2028", //Substitute holiday for Chuseok on October 5 and National Assembly Election Day (2028)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=145846", //Substitute holiday for Seollal and Chuseok on a Sunday or another public holiday, Art. 3 (2013)
                "https://www.law.go.kr/LSW/lsRvsRsnListP.do?lsId=002404&chrClsCd=010102", //Reasons of all amendments of the Regulation on Holidays of Government Offices (1985-2026)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=10289", //First regulation with January 1 to 3, Arbor Day and Hangul Day (1949)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=10397", //Arbor Day replaced, United Nations Day (1950), Memorial Day (1956) and next-day rule (1959) (1960)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=10398", //Next-day rule abolished (1961)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=10399", //Arbor Day restored (1961)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=10401", //Public holidays without Buddha's Birthday and Children's Day (1970)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=10402", //Buddha's Birthday and Children's Day become public holidays (1975)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=10403", //Armed Forces Day becomes a public holiday, United Nations Day removed (1976)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=10404", //Lunar New Year becomes a public holiday (1985)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=10405", //The day after Chuseok becomes a public holiday (1986)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=10406", //Seollal and Chuseok with three days each, January 3 removed, next-day rule only for holidays outside of the holiday periods (1989-1990)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=10407", //Armed Forces Day and Hangul Day removed, next-day rule abolished (1991)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=10408", //January 2 removed (1999)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=70966", //Arbor Day removed from 2006, Constitution Day from 2008 (2005)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=131164", //Hangul Day is a public holiday again (2012)
                "https://www.law.go.kr/LSW/lsInfoP.do?lsiSeq=234501", //Substitute holiday for Independence Movement Day, Liberation Day, National Foundation Day and Hangul Day (2021)
                "https://www.korea.kr/news/policyNewsView.do?newsId=148890227", //Substitute holidays on August 16, October 4 and October 11 (2021)
                "https://www.kasi.re.kr/kor/publication/post/newsMaterial/2536", //Seollal holidays from February 7 to 10 including the substitute holiday (2016)
                "https://astro.kasi.re.kr/life/post/calendarData?year=2027", //Substitute holiday for Seollal on February 9 (2027)
                "https://www.law.go.kr/LSW/lsInfoR.do?lsiSeq=75972&efYd=20060906&chrClsCd=010202", //Election days of term-expiration elections are public holidays, before designated individually as temporary public holidays (2006)
                "https://info.nec.go.kr/main/main_previous_load.xhtml", //Election dates (1995-2026)
                "https://www.korea.kr/news/policyNewsView.do?newsId=148830297", //Presidential Election Day, temporary public holiday (2017)
                "https://www.korea.kr/news/policyNewsView.do?newsId=148941443", //Presidential Election Day, temporary public holiday (2025)
                "https://theme.archives.go.kr/viewer/common/archWebViewer.do?singleData=Y&archiveEventId=0028757373", //Temporary public holiday, constitutional referendum (1980)
                "https://theme.archives.go.kr/viewer/common/archWebViewer.do?singleData=Y&archiveEventId=0028780272", //Temporary public holiday, Seoul Olympics opening (1988)
                "https://theme.archives.go.kr/next/chronology/yearRecord.do?year=2002&month=7&day=1", //Temporary public holiday, FIFA World Cup (2002)
                "https://www.korea.kr/news/policyNewsView.do?newsId=148798912", //Temporary public holiday (2015)
                "https://www.korea.kr/news/policyNewsView.do?newsId=148813106", //Temporary public holiday (2016)
                "https://www.korea.kr/news/policyNewsView.do?newsId=148874895", //Temporary public holiday (2020)
                "https://www.korea.kr/briefing/pressReleaseView.do?newsId=156588468", //Temporary public holiday (2023)
                "https://www.korea.kr/briefing/pressReleaseView.do?newsId=156648653", //Temporary public holiday, Armed Forces Day (2024)
                "https://www.korea.kr/briefing/pressReleaseView.do?newsId=156670135", //Temporary public holiday (2025)
            ];
        }
    }
}
