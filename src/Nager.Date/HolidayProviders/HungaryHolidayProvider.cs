using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Hungary HolidayProvider
    /// </summary>
    internal sealed class HungaryHolidayProvider : AbstractHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Hungary HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public HungaryHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.HU)
        {
            this._catholicProvider = catholicProvider;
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
                    LocalName = "Újév",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "1848REVOLUTIONMEMORIALDAY-01",
                    Date = new DateTime(year, 3, 15),
                    EnglishName = "1848 Revolution Memorial Day",
                    LocalName = "Nemzeti ünnep",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour day",
                    LocalName = "A munka ünnepe",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "STATEFOUNDATIONDAY-01",
                    Date = new DateTime(year, 8, 20),
                    EnglishName = "State Foundation Day",
                    LocalName = "Az államalapítás ünnepe",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "REVOLUTIONMEMORIALDAY-01",
                    Date = new DateTime(year, 10, 23),
                    EnglishName = "1956 Revolution Memorial Day",
                    LocalName = "Nemzeti ünnep",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ALLSAINTSDAY-01",
                    Date = new DateTime(year, 11, 1),
                    EnglishName = "All Saints Day",
                    LocalName = "Mindenszentek",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Karácsony",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "STSTEPHENSDAY-01",
                    Date = new DateTime(year, 12, 26),
                    EnglishName = "St. Stephen's Day",
                    LocalName = "Karácsony másnapja",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._catholicProvider.EasterSunday("Húsvétvasárnap", year),
                this._catholicProvider.EasterMonday("Húsvéthétfő", year),
                this._catholicProvider.Pentecost("Pünkösdvasárnap", year),
                this._catholicProvider.WhitMonday("Pünkösdhétfő", year)
            };

            if (year >= 2017)
            {
                holidaySpecifications.AddIfNotNull(this._catholicProvider.GoodFriday("Nagypéntek", year));
            }

            holidaySpecifications.AddIfNotNull(this.ChristmasEve(year));

            return holidaySpecifications;
        }

        private HolidaySpecification? ChristmasEve(int year)
        {
            // 2026. évi LXXII. törvény (promulgated 2026-11-13, in force 2026-11-14) amends Mt. 102. § (1):
            // December 24 becomes a public holiday (munkaszüneti nap). Before, it was only a bridge rest day
            // that had to be worked off on another day.
            if (year < 2026)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "CHRISTMASEVE-01",
                Date = new DateTime(year, 12, 24),
                EnglishName = "Christmas Eve",
                LocalName = "Szenteste",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Hungary",
                "https://njt.jog.gov.hu/jogszabaly/2026-72-00-00", // 2026 Christmas Eve
                "https://njt.jog.gov.hu/jogszabaly/2012-1-00-00", // Mt. 102. § (1)
            ];
        }
    }
}
