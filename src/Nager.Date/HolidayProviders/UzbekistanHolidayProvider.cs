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
                new HolidaySpecification
                {
                    Id = "NOWRUZ-01",
                    Date = new DateTime(year, 3, 21),
                    EnglishName = "Nowruz",
                    LocalName = "Navroʻz bayrami",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = GetObservedRuleSet(new DateTime(year, 3, 21)),
                },
                this.DayOfRemembranceAndHonour(year),
            };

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
                "https://lex.uz/ru/docs/-6704048", //PF-213, moved days off 2024
                "https://lex.uz/ru/docs/-7938920", //PF-257, moved days off 2026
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
