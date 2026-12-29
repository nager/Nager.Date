using Nager.Date.Extensions;
using Nager.Date.Models;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Uzbekistan HolidayProvider
    /// </summary>
    internal sealed class UzbekistanHolidayProvider :
        AbstractHolidayProvider,
        IObservedRuleSetHolidayProvider
    {
        /// <summary>
        /// Uzbekistan HolidayProvider
        /// </summary>
        public UzbekistanHolidayProvider() : base(CountryCode.UZ)
        {
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            var holidaySpecifications = new List<HolidaySpecification>
            {
                new HolidaySpecification
                {
                    Id = "NEWYEARSDAY-01",
                    Date = new DateTime(year, 1, 1),
                    EnglishName = "New Year's Day",
                    LocalName = "Yangi yil",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = GetObservedRuleSet(new DateTime(year, 1, 1)),
                },
                new HolidaySpecification
                {
                    Id = "INTERNATIONALWOMENSDAY-01",
                    Date = new DateTime(year, 3, 8),
                    EnglishName = "International Women's Day",
                    LocalName = "Xotin-qizlar kuni",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = GetObservedRuleSet(new DateTime(year, 3, 8)),
                },
                this.DayOfRemembranceAndHonour(year),
            };

            holidaySpecifications.AddIfNotNull(this.Nowruz(year));
            holidaySpecifications.AddIfNotNull(this.IndependenceDay(year));
            holidaySpecifications.AddIfNotNull(this.TeachersDay(year));
            holidaySpecifications.AddIfNotNull(this.ConstitutionDay(year));
            holidaySpecifications.AddIfNotNull(this.EidAlFitr(year));
            holidaySpecifications.AddIfNotNull(this.EidAlAdha(year));

            return holidaySpecifications;
        }

        private static ObservedRuleSet? GetObservedRuleSet(DateTime holidayDate)
        {
            //Labour Code of 28.10.2022, Article 208 (in force since 30.04.2023): if a day off coincides with a
            //non-working holiday, the day off is moved to the working day following the holiday.
            //The Labour Code of 21.12.1995 (Article 131) had no such rule.
            //Saturday is a day off only for employees on a five-day working week.
            if (holidayDate < new DateTime(2023, 4, 30))
            {
                return null;
            }

            return new ObservedRuleSet
            {
                Saturday = date => date.AddDays(2),
                Sunday = date => date.AddDays(1),
            };
        }

        private HolidaySpecification? Nowruz(int year)
        {
            //Declared a day off by Decree No. PF-143 of 12.02.1991, first observed as a day off in 1991
            if (year < 1991)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "NOWRUZ-01",
                Date = new DateTime(year, 3, 21),
                EnglishName = "Nowruz",
                LocalName = "Navroʻz bayrami",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = GetObservedRuleSet(new DateTime(year, 3, 21)),
            };
        }

        private HolidaySpecification DayOfRemembranceAndHonour(int year)
        {
            //Until 1998 "Victory Day" (Law No. 669-XII of 03.07.1992),
            //renamed to "Day of Remembrance and Honour" by Law No. 772-I of 15.04.1999
            var englishName = year >= 1999 ? "Day of Remembrance and Honour" : "Victory Day";
            var localName = year >= 1999 ? "Xotira va qadrlash kuni" : "Gʻalaba kuni";

            return new HolidaySpecification
            {
                Id = "REMEMBRANCEANDHONOURDAY-01",
                Date = new DateTime(year, 5, 9),
                EnglishName = englishName,
                LocalName = localName,
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = GetObservedRuleSet(new DateTime(year, 5, 9)),
            };
        }

        private HolidaySpecification? IndependenceDay(int year)
        {
            //Independence was proclaimed on 31.08.1991 (Law No. 336-XII),
            //1 September is listed as a non-working holiday by Law No. 669-XII of 03.07.1992
            if (year < 1992)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "INDEPENDENCEDAY-01",
                Date = new DateTime(year, 9, 1),
                EnglishName = "Independence Day",
                LocalName = "Mustaqillik kuni",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = GetObservedRuleSet(new DateTime(year, 9, 1)),
            };
        }

        private HolidaySpecification? TeachersDay(int year)
        {
            //Added to Article 131 of the Labour Code by Law No. 367-I of 27.12.1996
            if (year < 1997)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "TEACHERSDAY-01",
                Date = new DateTime(year, 10, 1),
                EnglishName = "Teachers' Day",
                LocalName = "Oʻqituvchi va murabbiylar kuni",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = GetObservedRuleSet(new DateTime(year, 10, 1)),
            };
        }

        private HolidaySpecification? ConstitutionDay(int year)
        {
            //Law No. 724-XII of 08.12.1992, adopted on the day the Constitution was passed,
            //therefore first observed as a day off in 1993
            if (year < 1993)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "CONSTITUTIONDAY-01",
                Date = new DateTime(year, 12, 8),
                EnglishName = "Constitution Day",
                LocalName = "Oʻzbekiston Respublikasi Konstitutsiyasi kuni",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = GetObservedRuleSet(new DateTime(year, 12, 8)),
            };
        }

        private HolidaySpecification? EidAlFitr(int year)
        {
            //The first day of Eid al-Fitr is a non-working holiday (Labour Code, Article 208).
            //The date is announced each year by a resolution of the President,
            //years without a verified resolution are not calculated.
            DateTime? date = year switch
            {
                2006 => new DateTime(2006, 10, 23), //PQ-495
                2007 => new DateTime(2007, 10, 13), //PQ-707
                2008 => new DateTime(2008, 10, 1), //PQ-967
                2009 => new DateTime(2009, 9, 21), //PQ-1191
                2010 => new DateTime(2010, 9, 10), //PQ-1400
                2011 => new DateTime(2011, 8, 31), //Resolution of 25.08.2011, published by UzA
                2012 => new DateTime(2012, 8, 19), //Resolution of 16.08.2012, published by UzA, it also made 20.08.2012 a day off
                2013 => new DateTime(2013, 8, 9), //PQ-2021
                2014 => new DateTime(2014, 7, 28), //Resolution of 23.07.2014, published by UzA
                2015 => new DateTime(2015, 7, 18), //Resolution of 14.07.2015, published by UzA
                2016 => new DateTime(2016, 7, 6), //PQ-2556
                2017 => new DateTime(2017, 6, 26), //PQ-3073
                2018 => new DateTime(2018, 6, 15), //PQ-3781
                2019 => new DateTime(2019, 6, 5), //PQ-4349
                2020 => new DateTime(2020, 5, 24), //PQ-4721
                2021 => new DateTime(2021, 5, 13), //PQ-5110
                2022 => new DateTime(2022, 5, 2), //PQ-231
                2023 => new DateTime(2023, 4, 21), //PQ-125
                2024 => new DateTime(2024, 4, 10), //PQ-154
                2025 => new DateTime(2025, 3, 30), //PQ-124
                2026 => new DateTime(2026, 3, 20), //PQ-106
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "EIDALFITR-01",
                Date = date.Value,
                EnglishName = "Eid al-Fitr",
                LocalName = "Roʻza hayit",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = GetObservedRuleSet(date.Value),
            };
        }

        private HolidaySpecification? EidAlAdha(int year)
        {
            //The first day of Eid al-Adha is a non-working holiday (Labour Code, Article 208).
            //The date is announced each year by a resolution of the President,
            //years without a verified resolution are not calculated.
            DateTime? date = year switch
            {
                2006 => new DateTime(2006, 12, 30), //PQ-537
                2007 => new DateTime(2007, 12, 19), //PQ-745
                2008 => new DateTime(2008, 12, 8), //PQ-1011
                2009 => new DateTime(2009, 11, 27), //PQ-1230
                2010 => new DateTime(2010, 11, 16), //PQ-1431
                2011 => new DateTime(2011, 11, 6), //Resolution of 31.10.2011, published by UzA
                2012 => new DateTime(2012, 10, 26), //PQ-1834
                2013 => new DateTime(2013, 10, 15), //PQ-2046
                2014 => new DateTime(2014, 10, 4), //PQ-2238
                2015 => new DateTime(2015, 9, 24), //Resolution of 18.09.2015, published by UzA
                2016 => new DateTime(2016, 9, 12), //PQ-2582
                2017 => new DateTime(2017, 9, 1), //PQ-3241
                2018 => new DateTime(2018, 8, 21), //PF-5512
                2019 => new DateTime(2019, 8, 11), //PQ-4413
                2020 => new DateTime(2020, 7, 31), //PQ-4788
                2021 => new DateTime(2021, 7, 20), //PQ-5182
                2022 => new DateTime(2022, 7, 9), //PQ-304
                2023 => new DateTime(2023, 6, 28), //PQ-195
                2024 => new DateTime(2024, 6, 16), //PQ-216
                2025 => new DateTime(2025, 6, 6), //PQ-195
                2026 => new DateTime(2026, 5, 27), //PQ-194
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "EIDALADHA-01",
                Date = date.Value,
                EnglishName = "Eid al-Adha",
                LocalName = "Qurbon hayit",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = GetObservedRuleSet(date.Value),
            };
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://lex.uz/docs/6257288#6262819", //Labour Code of 28.10.2022, Article 208 (official text, Uzbek), in force since 30.04.2023
                "https://lex.uz/ru/docs/6257291#6262941", //Labour Code of 28.10.2022, Article 208 (Russian)
                "https://lex.uz/docs/-142859", //Labour Code of 21.12.1995, Article 131, in force until 29.04.2023
                "https://lex.uz/docs/102240", //Law No. 669-XII of 03.07.1992 on public holidays
                "https://lex.uz/ru/docs/20740", //Law No. 724-XII of 08.12.1992, Constitution Day
                "https://lex.uz/uz/docs/225326", //Decree No. PF-143 of 12.02.1991, Nowruz a day off
                "https://lex.uz/ru/docs/-6704048", //PF-213, moved days off 2024
                "https://lex.uz/ru/docs/-7938920", //PF-257, moved days off 2026
                "https://lex.uz/uz/docs/2349178", //PQ-495, Eid al-Fitr 2006
                "https://lex.uz/uz/docs/2349154", //PQ-537, Eid al-Adha 2006
                "https://lex.uz/uz/docs/2352731", //PQ-707, Eid al-Fitr 2007
                "https://lex.uz/uz/docs/2354725", //PQ-745, Eid al-Adha 2007
                "https://lex.uz/uz/docs/1445067", //PQ-967, Eid al-Fitr 2008
                "https://lex.uz/uz/docs/1411498", //PQ-1011, Eid al-Adha 2008
                "https://lex.uz/uz/docs/1535942", //PQ-1191, Eid al-Fitr 2009
                "https://lex.uz/uz/docs/1550227", //PQ-1230, Eid al-Adha 2009
                "https://lex.uz/uz/docs/1707969", //PQ-1400, Eid al-Fitr 2010
                "https://lex.uz/uz/docs/1723248", //PQ-1431, Eid al-Adha 2010
                "https://uza.uz/posts/110482", //Resolution of 25.08.2011, Eid al-Fitr 2011 (UzA)
                "https://uza.uz/posts/110490", //Resolution of 31.10.2011, Eid al-Adha 2011 (UzA)
                "https://uza.uz/posts/110535", //Resolution of 16.08.2012, Eid al-Fitr 2012 (UzA)
                "https://lex.uz/uz/docs/2357738", //PQ-1834, Eid al-Adha 2012
                "https://lex.uz/uz/docs/2219963", //PQ-2021, Eid al-Fitr 2013
                "https://lex.uz/uz/docs/2247919", //PQ-2046, Eid al-Adha 2013
                "https://uza.uz/posts/110615", //Resolution of 23.07.2014, Eid al-Fitr 2014 (UzA)
                "https://lex.uz/uz/docs/2525571", //PQ-2238, Eid al-Adha 2014
                "https://uza.uz/posts/110677", //Resolution of 14.07.2015, Eid al-Fitr 2015 (UzA)
                "https://uza.uz/posts/110685", //Resolution of 18.09.2015, Eid al-Adha 2015 (UzA)
                "https://lex.uz/uz/docs/3187801", //PQ-2556, Eid al-Fitr 2016
                "https://lex.uz/uz/docs/3132004", //PQ-2582, Eid al-Adha 2016
                "https://lex.uz/uz/docs/3238672", //PQ-3073, Eid al-Fitr 2017
                "https://lex.uz/uz/docs/3319108", //PQ-3241, Eid al-Adha 2017
                "https://lex.uz/uz/docs/3777357", //PQ-3781, Eid al-Fitr 2018
                "https://lex.uz/uz/docs/3865569", //PF-5512, Eid al-Adha 2018
                "https://lex.uz/uz/docs/4358658", //PQ-4349, Eid al-Fitr 2019
                "https://lex.uz/uz/docs/4460093", //PQ-4413, Eid al-Adha 2019
                "https://lex.uz/uz/docs/4819096", //PQ-4721, Eid al-Fitr 2020
                "https://lex.uz/uz/docs/4910250", //PQ-4788, Eid al-Adha 2020
                "https://lex.uz/uz/docs/5416179", //PQ-5110, Eid al-Fitr 2021
                "https://lex.uz/uz/docs/5509422", //PQ-5182, Eid al-Adha 2021
                "https://lex.uz/uz/docs/5990054", //PQ-231, Eid al-Fitr 2022
                "https://lex.uz/uz/docs/-6089595", //PQ-304, Eid al-Adha 2022
                "https://lex.uz/uz/docs/-6438129", //PQ-125, Eid al-Fitr 2023
                "https://lex.uz/uz/docs/-6505605", //PQ-195, Eid al-Adha 2023
                "https://lex.uz/uz/docs/-6873340", //PQ-154, Eid al-Fitr 2024
                "https://lex.uz/uz/docs/-6965698", //PQ-216, Eid al-Adha 2024
                "https://lex.uz/uz/docs/-7447449", //PQ-124, Eid al-Fitr 2025
                "https://lex.uz/uz/docs/-7549345", //PQ-195, Eid al-Adha 2025
                "https://lex.uz/uz/docs/-8090629", //PQ-106, Eid al-Fitr 2026
                "https://lex.uz/uz/docs/-8212928", //PQ-194, Eid al-Adha 2026
                "https://en.wikipedia.org/wiki/Public_holidays_in_Uzbekistan"
            ];
        }
    }
}
