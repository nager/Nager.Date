using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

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

            //Since 1999, Christmas Day on a Sunday is substituted by the second weekday after Christmas Day,
            //the first weekday after Christmas Day is itself a general holiday
            var christmasDayObservedRuleSet = new ObservedRuleSet
            {
                Sunday = date => date.AddDays(year >= 1999 ? 2 : 1)
            };

            //Since 1999, if two general holidays fall on the same day, the next following day
            //that is not itself a general holiday (every Sunday is one) is observed additionally
            var sameDayObservedRuleSet = new ObservedRuleSet
            {
                Monday = date => date.AddDays(1),
                Tuesday = date => date.AddDays(1),
                Wednesday = date => date.AddDays(1),
                Thursday = date => date.AddDays(1),
                Friday = date => date.AddDays(1),
                Saturday = date => date.AddDays(2),
                Sunday = date => date.AddDays(2)
            };

            var chineseLunisolarHolidaysAndCatholic = this.GetChineseLunisolarHolidaysAndCatholic(year);

            ObservedRuleSet GetObservedRuleSet(DateTime date)
            {
                var isSameDay = year >= 1999 && chineseLunisolarHolidaysAndCatholic.Any(holiday => holiday.Date == date);
                return isSameDay ? sameDayObservedRuleSet : observedRuleSet;
            }

            var labourDay = new DateTime(year, 5, 1);
            var nationalDay = new DateTime(year, 10, 1);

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
                    Date = labourDay,
                    EnglishName = "Labour Day",
                    LocalName = "勞動節",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = GetObservedRuleSet(labourDay)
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
                    Date = nationalDay,
                    EnglishName = "National Day",
                    LocalName = "中華人民共和國國慶日",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = GetObservedRuleSet(nationalDay)
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "聖誕節",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = christmasDayObservedRuleSet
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

            holidaySpecifications.AddIfNotNull(this.SpecialHoliday(year));
            holidaySpecifications.AddRange(chineseLunisolarHolidaysAndCatholic);

            return holidaySpecifications;
        }

        private HolidaySpecification? SpecialHoliday(int year)
        {
            switch (year)
            {
                //Appointed as a measure against year 2000 problems, L.N. 191 of 1999
                case 1999:
                    return new HolidaySpecification
                    {
                        Id = "SPECIALHOLIDAY-01",
                        Date = new DateTime(1999, 12, 31),
                        EnglishName = "Additional general holiday",
                        LocalName = "增補公眾假期",
                        HolidayTypes = HolidayTypes.Public
                    };

                //Special Holiday (3 September 2015) Ordinance, Ordinance No. 9 of 2015
                case 2015:
                    return new HolidaySpecification
                    {
                        Id = "SPECIALHOLIDAY-01",
                        Date = new DateTime(2015, 9, 3),
                        EnglishName = "The 70th anniversary day of the victory of the Chinese people's war of resistance against Japanese aggression",
                        LocalName = "中國人民抗日戰爭勝利70周年紀念日",
                        HolidayTypes = HolidayTypes.Public
                    };

                default:
                    return null;
            }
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

                var observedRuleSetLunarNewYear = observedRuleSet1;
                var observedRuleSetMidAutumnFestival = observedRuleSet1;

                //From 1999 to 2011, a Sunday was substituted by the day preceding Lunar New Year's Day
                //and by the day of the Mid-Autumn Festival. Ordinance No. 23 of 2011 changed this to
                //the fourth day of Lunar New Year and the second day following the Mid-Autumn Festival.
                if (year is >= 1999 and <= 2011)
                {
                    observedRuleSetLunarNewYear = new ObservedRuleSet { Sunday = date => lunarNewYearDay.AddDays(-1) };
                    observedRuleSet2 = observedRuleSetLunarNewYear;
                    observedRuleSet3 = observedRuleSetLunarNewYear;
                    observedRuleSetMidAutumnFestival = new ObservedRuleSet { Sunday = date => date.AddDays(-1) };
                }

                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "LUNARNEWYEAR-01",
                    Date = lunarNewYearDay,
                    EnglishName = "Lunar New Year",
                    LocalName = "農曆年初一",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = observedRuleSetLunarNewYear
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
                    ObservedRuleSet = observedRuleSetMidAutumnFestival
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

                // If two general holidays fall on the same day, the next following day that is not itself
                // a general holiday is observed as an additional general holiday. For Good Friday,
                // the day following Good Friday and Easter Monday this is always the Tuesday after Easter.
                // The rule was added by the Holidays (Amendment) Bill 1998 and is applied from 1999 onwards,
                // before that the general holidays were set by yearly orders (e.g. General Holidays Order 1980).
                if (year >= 1999)
                {
                    var tuesdayAfterEaster = easterMonday.Date.AddDays(1);

                    if (chingMingFestivalDate == goodFriday.Date)
                    {
                        observedRuleSetChingMingFestival.Friday = date => tuesdayAfterEaster;
                    }
                    else if (chingMingFestivalDate == easterSaturday.Date)
                    {
                        observedRuleSetChingMingFestival.Saturday = date => tuesdayAfterEaster;
                    }
                    else if (chingMingFestivalDate == easterMonday.Date)
                    {
                        observedRuleSetChingMingFestival.Monday = date => tuesdayAfterEaster;
                    }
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

            // If the Ching Ming Festival falls on Easter Sunday, the day following it is Easter Monday,
            // the day following Easter Monday is then observed as an additional general holiday.
            if (chingMingFestivalDate.HasValue && chingMingFestivalDate.Value.AddDays(1) == easterMonday.Date)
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
                "https://www.hko.gov.hk/en/gts/time/conversion.htm", //Date of the Ching Ming Festival 1901-2100
                "https://www.legco.gov.hk/yr98-99/english/bills/c044_e.htm", //Holidays (Amendment) Bill 1998, general holidays and substitution rules from 1999
                "https://www.legco.gov.hk/yr99-00/english/subleg/negative/ln191-e.pdf", //1999, additional general holiday on 31 December
                "https://www.legco.gov.hk/yr14-15/english/ord/ord009-2015-e.pdf", //2015, special holiday on 3 September
                "https://www.legco.gov.hk/yr11-12/english/ord/ord023-11-e.pdf", //Ordinance No. 23 of 2011, Lunar New Year and Mid-Autumn Festival on a Sunday
            ];
        }
    }
}
