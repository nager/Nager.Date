using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Macau HolidayProvider
    /// </summary>
    internal sealed class MacauHolidayProvider : AbstractHolidayProvider
    {
        private const int FirstSupportedYear = 2000;
        private const int LastSupportedYear = 2100;

        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Macau HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public MacauHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.MO)
        {
            this._catholicProvider = catholicProvider;
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            //The first full-year calendar under the Macau SAR was set for 2000.
            //The permanent holiday list has applied since 2001. The Chinese lunisolar
            //calendar and solar-term tables used here are supported through 2100.
            if (year is < FirstSupportedYear or > LastSupportedYear)
            {
                return [];
            }

            var holidaySpecifications = new List<HolidaySpecification>
            {
                new HolidaySpecification
                {
                    Id = "NEWYEARSDAY-01",
                    Date = new DateTime(year, 1, 1),
                    EnglishName = "New Year's Day",
                    LocalName = "元旦",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._catholicProvider.GoodFriday("耶穌受難日", year),
                this._catholicProvider.EasterSaturday("復活節前日", year),
                new HolidaySpecification
                {
                    Id = "CHINGMINGFESTIVAL-01",
                    Date = GetChingMingFestivalDate(year),
                    EnglishName = "Ching Ming Festival",
                    LocalName = "清明節",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour Day",
                    LocalName = "勞動節",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "NATIONALDAY-01",
                    Date = new DateTime(year, 10, 1),
                    EnglishName = "National Day",
                    LocalName = "中華人民共和國國慶日",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "NATIONALDAY-02",
                    Date = new DateTime(year, 10, 2),
                    EnglishName = "Day following National Day",
                    LocalName = "中華人民共和國國慶日翌日",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ALLSOULSDAY-01",
                    Date = new DateTime(year, 11, 2),
                    EnglishName = "All Souls' Day",
                    LocalName = "追思節",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "IMMACULATECONCEPTION-01",
                    Date = new DateTime(year, 12, 8),
                    EnglishName = "Feast of the Immaculate Conception",
                    LocalName = "聖母無原罪瞻禮",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "MACAOSARESTABLISHMENTDAY-01",
                    Date = new DateTime(year, 12, 20),
                    EnglishName = "Macao Special Administrative Region Establishment Day",
                    LocalName = "澳門特別行政區成立紀念日",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "WINTERSOLSTICE-01",
                    Date = new DateTime(year, 12, GetWinterSolsticeDay(year)),
                    EnglishName = "Winter Solstice",
                    LocalName = "冬至",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASEVE-01",
                    Date = new DateTime(year, 12, 24),
                    EnglishName = "Christmas Eve",
                    LocalName = "聖誕節前日",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "聖誕節",
                    HolidayTypes = HolidayTypes.Public,
                },
            };

            var chineseCalendar = new ChineseLunisolarCalendar();
            if (year > chineseCalendar.MinSupportedDateTime.Year &&
                year < chineseCalendar.MaxSupportedDateTime.Year)
            {
                //ChineseLunisolarCalendar supports the years 1901 through 2100.
                var lunarNewYearDay = chineseCalendar.ToGregorianDate(year, 1, 1);
                var secondLunarNewYearDay = chineseCalendar.ToGregorianDate(year, 1, 2);
                var thirdLunarNewYearDay = chineseCalendar.ToGregorianDate(year, 1, 3);
                var buddhasBirthdayDay = chineseCalendar.ToGregorianDate(year, 4, 8);
                var dragonBoatFestivalDay = chineseCalendar.ToGregorianDate(year, 5, 5);
                var followingTheMidAutumnFestivalDay = chineseCalendar.ToGregorianDate(year, 8, 16);
                var chungYeungFestivalDay = chineseCalendar.ToGregorianDate(year, 9, 9);

                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "LUNARNEWYEAR-01",
                    Date = lunarNewYearDay,
                    EnglishName = "Lunar New Year",
                    LocalName = "農曆正月初一",
                    HolidayTypes = HolidayTypes.Public,
                });
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "LUNARNEWYEAR-02",
                    Date = secondLunarNewYearDay,
                    EnglishName = "Second day of Lunar New Year",
                    LocalName = "農曆正月初二",
                    HolidayTypes = HolidayTypes.Public,
                });
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "LUNARNEWYEAR-03",
                    Date = thirdLunarNewYearDay,
                    EnglishName = "Third day of Lunar New Year",
                    LocalName = "農曆正月初三",
                    HolidayTypes = HolidayTypes.Public,
                });
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "BUDDHASBIRTHDAY-01",
                    Date = buddhasBirthdayDay,
                    EnglishName = "Buddha's Birthday",
                    LocalName = "佛誕節",
                    HolidayTypes = HolidayTypes.Public,
                });
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "DRAGONBOATFESTIVAL-01",
                    Date = dragonBoatFestivalDay,
                    EnglishName = "Dragon Boat Festival",
                    LocalName = "端午節",
                    HolidayTypes = HolidayTypes.Public,
                });
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "DAYAFTERMIDAUTUMNFESTIVAL-01",
                    Date = followingTheMidAutumnFestivalDay,
                    EnglishName = "Day following the Mid-Autumn Festival",
                    LocalName = "中秋節翌日",
                    HolidayTypes = HolidayTypes.Public,
                });
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "CHUNGYEUNGFESTIVAL-01",
                    Date = chungYeungFestivalDay,
                    EnglishName = "Chung Yeung Festival",
                    LocalName = "重陽節",
                    HolidayTypes = HolidayTypes.Public,
                });
            }

            //Executive Order No. 32/2015 designated 3 September 2015 as a one-off public holiday.
            if (year == 2015)
            {
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "SPECIALHOLIDAY-01",
                    Date = new DateTime(2015, 9, 3),
                    EnglishName = "70th Anniversary of the Victory of the Chinese People's War of Resistance against Japanese Aggression and the World Anti-Fascist War",
                    LocalName = "中國人民抗日戰爭暨世界反法西斯戰爭勝利七十周年紀念日",
                    HolidayTypes = HolidayTypes.Public,
                });
            }

            return holidaySpecifications;
        }

        /// <summary>
        /// The Ching Ming Festival is a solar term (sun at 15° longitude) and does not depend on the lunar calendar.
        /// The calculation matches the observatory tables for UTC+8 from 1901 through 2100.
        /// </summary>
        private static DateTime GetChingMingFestivalDate(int year)
        {
            return new DateTime(1900, 4, 5).AddDays(0.59 + 365.2422 * (year - 1900)).Date;
        }

        /// <summary>
        /// The Winter Solstice is the solar term at 270° longitude and falls on 21 or 22 December in UTC+8.
        /// </summary>
        private static int GetWinterSolsticeDay(int year)
        {
            //The regular threshold table covers 2000 through 2099; in 2100 the solstice
            //occurs shortly after midnight on 22 December in Macau (UTC+8).
            if (year == 2100)
            {
                return 22;
            }

            var firstYearForDecember21 = (year % 4) switch
            {
                0 => 1988,
                1 => 2021,
                2 => 2058,
                _ => 2091,
            };

            return year >= firstYearForDecember21 ? 21 : 22;
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://www.bo.dsaj.gov.mo/cn/bo/a/link/18347", // Administrative Regulation No. 4/1999, 2000 calendar
                "https://www.bo.dsaj.gov.mo/cn/bo/a/link/19044", // Executive Order No. 60/2000, permanent holiday list
                "https://www.bo.dsaj.gov.mo/cn/bo/a/link/36341", // Executive Order No. 32/2015, one-off public holiday
                "https://www.gov.mo/en/public-holidays/year-2027/", // Official annual calendar
            ];
        }
    }
}
