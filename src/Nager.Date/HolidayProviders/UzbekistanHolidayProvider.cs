using Nager.Date.Models;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Uzbekistan HolidayProvider
    /// </summary>
    internal sealed class UzbekistanHolidayProvider : AbstractHolidayProvider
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
            //TODO: First day of Eid al-Fitr (Roʻza hayit) and first day of Eid al-Adha (Qurbon hayit) -> Islamic calendar

            var holidaySpecifications = new List<HolidaySpecification>
            {
                new HolidaySpecification
                {
                    Id = "NEWYEARSDAY-01",
                    Date = new DateTime(year, 1, 1),
                    EnglishName = "New Year's Day",
                    LocalName = "Yangi yil",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "INTERNATIONALWOMENSDAY-01",
                    Date = new DateTime(year, 3, 8),
                    EnglishName = "International Women's Day",
                    LocalName = "Xotin-qizlar kuni",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "NOWRUZ-01",
                    Date = new DateTime(year, 3, 21),
                    EnglishName = "Nowruz",
                    LocalName = "Navroʻz bayrami",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "REMEMBRANCEANDHONOURDAY-01",
                    Date = new DateTime(year, 5, 9),
                    EnglishName = "Day of Remembrance and Honour",
                    LocalName = "Xotira va qadrlash kuni",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "INDEPENDENCEDAY-01",
                    Date = new DateTime(year, 9, 1),
                    EnglishName = "Independence Day",
                    LocalName = "Mustaqillik kuni",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "TEACHERSDAY-01",
                    Date = new DateTime(year, 10, 1),
                    EnglishName = "Teachers' Day",
                    LocalName = "Oʻqituvchi va murabbiylar kuni",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CONSTITUTIONDAY-01",
                    Date = new DateTime(year, 12, 8),
                    EnglishName = "Constitution Day",
                    LocalName = "Oʻzbekiston Respublikasi Konstitutsiyasi kuni",
                    HolidayTypes = HolidayTypes.Public,
                }
            };

            return holidaySpecifications;
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://lex.uz/docs/6257288#6262819", //Labour Code, Article 208 (official text, Uzbek)
                "https://lex.uz/ru/docs/6257291#6262941", //Labour Code, Article 208 (Russian)
                "https://en.wikipedia.org/wiki/Public_holidays_in_Uzbekistan"
            ];
        }
    }
}
