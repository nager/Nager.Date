using Nager.Date.Extensions;
using Nager.Date.Models;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// China HolidayProvider
    /// </summary>
    internal sealed class ChinaHolidayProvider : AbstractHolidayProvider
    {
        /// <summary>
        /// China HolidayProvider
        /// </summary>
        public ChinaHolidayProvider() : base(CountryCode.CN)
        {
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            //TODO: Provider incomplete
            //Tomb-Sweeping-Day is invalid (5th solar term)
            //new HolidaySpecification
            //{
            //    Date = new DateTime(year, 4, 5),
            //    EnglishName = "Qingming Festival (Tomb-Sweeping Day)",
            //    LocalName = "清明节",
            //    HolidayTypes = HolidayTypes.Public,
            //},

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
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour Day",
                    LocalName = "劳动节",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "NATIONALDAY-01",
                    Date = new DateTime(year, 10, 1),
                    EnglishName = "National Day",
                    LocalName = "国庆节",
                    HolidayTypes = HolidayTypes.Public,
                },
            };

            var chineseCalendar = new ChineseLunisolarCalendar();
            if (year > chineseCalendar.MinSupportedDateTime.Year && year < chineseCalendar.MaxSupportedDateTime.Year)
            {
                //LunisolarCalendar .net implementation only valid are between 1901 and 2100, inclusive.
                //https://github.com/dotnet/coreclr/blob/master/src/mscorlib/shared/System/Globalization/ChineseLunisolarCalendar.cs

                var springFestival = chineseCalendar.ToGregorianDate(year, 1, 1);
                var dragonBoatFestival = chineseCalendar.ToGregorianDate(year, 5, 5);
                var midAutumnFestival = chineseCalendar.ToGregorianDate(year, 8, 15);

                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "CHINESENEWYEAR-01",
                    Date = springFestival,
                    EnglishName = "Chinese New Year (Spring Festival)",
                    LocalName = "春节",
                    HolidayTypes = HolidayTypes.Public,
                });
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "DRAGONBOATFESTIVAL-01",
                    Date = dragonBoatFestival,
                    EnglishName = "Dragon Boat Festival",
                    LocalName = "端午节",
                    HolidayTypes = HolidayTypes.Public,
                });
                holidaySpecifications.Add(new HolidaySpecification
                {
                    Id = "MIDAUTUMNFESTIVAL-01",
                    Date = midAutumnFestival,
                    EnglishName = "Mid-Autumn Festival",
                    LocalName = "中秋节",
                    HolidayTypes = HolidayTypes.Public,
                });
            }

            return holidaySpecifications;
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_China",
            ];
        }
    }
}
