using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Hong Kong HolidayProvider
    /// </summary>
    internal sealed class HongKongHolidayProvider : AbstractHolidayProvider,
        IObservedRuleSetHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Hong Kong HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public HongKongHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.HK)
        {
            this._catholicProvider = catholicProvider;
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            var observedRuleSet = new ObservedRuleSet
            {
                Sunday = date => date.AddDays(1)
            };

            var easterSunday = this._catholicProvider.EasterSunday(year);

            var holidaySpecifications = new List<HolidaySpecification>
            {
                new HolidaySpecification
                {
                    Id = "NEWYEARSDAY-01",
                    Date = new DateTime(year, 1, 1),
                    EnglishName = "New Year's Day",
                    LocalName = "元旦新年",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour Day",
                    LocalName = "勞動節",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet
                },
                new HolidaySpecification
                {
                    Id = "SPECIALADMINISTRATIVEREGION-01",
                    Date = new DateTime(year, 7, 1),
                    EnglishName = "Hong Kong Special Administrative Region Establishment Day",
                    LocalName = "香港特別行政區成立紀念日",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet
                },
                new HolidaySpecification
                {
                    Id = "NATIONALDAY-01",
                    Date = new DateTime(year, 10, 1),
                    EnglishName = "National Day",
                    LocalName = "中華人民共和國國慶日",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "聖誕節",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet
                },
                new HolidaySpecification
                {
                    Id = "BOXINGDAY-01",
                    Date = new DateTime(year, 12, 26),
                    EnglishName = "Boxing Day",
                    LocalName = "聖誕節翌日",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet
                }
            };

            holidaySpecifications.AddRange(this.GetChineseLunisolarHolidaysAndCatholic(year));

            return holidaySpecifications;
        }

        private HolidaySpecification[] GetChineseLunisolarHolidaysAndCatholic(int year)
        {
            var goodFriday = this._catholicProvider.GoodFriday("耶穌受難節", year);
            var easterSaturday = this._catholicProvider.EasterSaturday("耶穌受難節翌日", year); //The day following Good Friday
            var easterMonday = this._catholicProvider.EasterMonday("復活節星期一", year);

            var holidaySpecifications = new List<HolidaySpecification>
            {
                goodFriday,
                easterSaturday
            };

            DateTime? chingMingFestivalDate = null;
            var chineseCalendar = new ChineseLunisolarCalendar();
            if (year > chineseCalendar.MinSupportedDateTime.Year && year < chineseCalendar.MaxSupportedDateTime.Year)
            {
                var observedRuleSet1 = new ObservedRuleSet
                {
                    Sunday = date => date.AddDays(1)
                };

                var observedRuleSet2 = new ObservedRuleSet
                {
                    Sunday = date => date.AddDays(1),
                    Monday = date => date.AddDays(1)
                };

                var observedRuleSet3 = new ObservedRuleSet
                {
                    Sunday = date => date.AddDays(1),
                    Monday = date => date.AddDays(1),
                    Tuesday = date => date.AddDays(1)
                };

                //LunisolarCalendar .net implementation only valid are between 1901 and 2100, inclusive.
                //https://github.com/dotnet/coreclr/blob/master/src/mscorlib/shared/System/Globalization/ChineseLunisolarCalendar.cs

                var lunarNewYearDay = chineseCalendar.ToGregorianDate(year, 1, 1);
                var secondLunarNewYearDay = chineseCalendar.ToGregorianDate(year, 1, 2);
                var thirdLunarNewYearDay = chineseCalendar.ToGregorianDate(year, 1, 3);
                var buddhasBirthdayDay = chineseCalendar.ToGregorianDate(year, 4, 8);
                var dragonBoatFestivalDay = chineseCalendar.ToGregorianDate(year, 5, 5);
                var followingTheMidAutumnFestivalDay = chineseCalendar.ToGregorianDate(year, 8, 16);
                var chungYeungFestivalDay = chineseCalendar.ToGregorianDate(year, 9, 9);

                chingMingFestivalDate = GetChingMingFestivalDate(year);

                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "LUNARNEWYEAR-01",
                    Date = lunarNewYearDay,
                    EnglishName = "Lunar New Year",
                    LocalName = "農曆年初一",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet1
                });
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "LUNARNEWYEAR-02",
                    Date = secondLunarNewYearDay,
                    EnglishName = "Second day of Lunar New Year",
                    LocalName = "農曆年初二",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet2
                });
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "LUNARNEWYEAR-03",
                    Date = thirdLunarNewYearDay,
                    EnglishName = "Third day of Lunar New Year",
                    LocalName = "農曆年初三",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet3
                });
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "BUDDHASBIRTHDAY-01",
                    Date = buddhasBirthdayDay,
                    EnglishName = "Buddha's Birthday",
                    LocalName = "佛誕",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet1
                });
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "DRAGONBOATFESTIVAL-01",
                    Date = dragonBoatFestivalDay,
                    EnglishName = "Dragon Boat Festival",
                    LocalName = "端午節",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet1
                });
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "DAYAFTERMIDAUTUMNFESTIVAL-01",
                    Date = followingTheMidAutumnFestivalDay,
                    EnglishName = "Day following the Mid-Autumn Festival",
                    LocalName = "中秋節翌日",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet1
                });
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "CHUNGYEUNGFESTIVAL-01",
                    Date = chungYeungFestivalDay,
                    EnglishName = "Chung Yeung Festival",
                    LocalName = "重陽節",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSet1
                });

                var observedRuleSetChingMingFestival = new ObservedRuleSet
                {
                    Sunday = date => date.AddDays(1),
                };

                // If the Ching Ming Festival falls on one of the Easter holidays,
                // it moves to the next day that is not itself a holiday.
                if (goodFriday.Date == chingMingFestivalDate)
                {
                    observedRuleSetChingMingFestival.Friday = date => date.AddDays(4);
                }
                else if (easterSaturday.Date == chingMingFestivalDate)
                {
                    observedRuleSetChingMingFestival.Saturday = date => date.AddDays(2);
                }
                else if (easterMonday.Date == chingMingFestivalDate)
                {
                    observedRuleSetChingMingFestival.Monday = date => date.AddDays(1);
                }

                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "CHINGMINGFESTIVAL-01",
                    Date = chingMingFestivalDate.Value,
                    EnglishName = "Ching Ming Festival",
                    LocalName = "清明節",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSetChingMingFestival
                });
            }

            // The Qingming Festival falls on a fairly fixed date,
            // but Easter Sunday shifts from year to year;
            // if the Qingming Festival takes place on the same weekend,
            // the holidays must be adjusted.
            if (chingMingFestivalDate.HasValue &&
                (
                    easterSaturday.Date == chingMingFestivalDate ||
                    chingMingFestivalDate.Value.DayOfWeek == DayOfWeek.Sunday && chingMingFestivalDate.Value.Date.AddDays(1) == easterMonday.Date)
                )
            {
                //The day following Easter Monday / 復活節星期一翌日
                easterMonday.ObservedRuleSet = new ObservedRuleSet { Monday = date => date.AddDays(1) };
            }

            holidaySpecifications.Add(easterMonday);

            return [.. holidaySpecifications];
        }

        /// <summary>
        /// The Ching Ming Festival is a solar term (sun at 15° longitude) and does not depend on the lunar calendar.
        /// It is calculated from its position in the year 1900 and the length of the tropical year,
        /// the result matches the tables of the Hong Kong Observatory for the years 1902-2100.
        /// </summary>
        private static DateTime GetChingMingFestivalDate(int year)
        {
            return new DateTime(1900, 4, 5).AddDays(0.59 + 365.2422 * (year - 1900)).Date;
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Hong_Kong",
                "https://www.gov.hk/en/about/abouthk/holiday/2026.htm",
                "https://www.hko.gov.hk/en/gts/time/conversion.htm",
            ];
        }
    }
}
