using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Lesotho HolidayProvider
    /// </summary>
    internal sealed class LesothoHolidayProvider : AbstractHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Lesotho HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public LesothoHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.LS)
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
                    LocalName = "New Year's Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "MOSHOESHOEDAY-01",
                    Date = new DateTime(year, 3, 11),
                    EnglishName = "Moshoeshoe Day",
                    LocalName = "Moshoeshoe Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "WORKERSDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Workers' Day",
                    LocalName = "Workers' Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "AFRICADAY-01",
                    Date = new DateTime(year, 5, 25),
                    EnglishName = "Africa Day/ Heroes' Day",
                    LocalName = "Africa Day/ Heroes' Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "KINGLETSIE3BIRTHDAY-01",
                    Date = new DateTime(year, 7, 17),
                    EnglishName = "King Letsie III's Birthday",
                    LocalName = "King Letsie III's Birthday",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "INDEPENDENCEDAY-01",
                    Date = new DateTime(year, 10, 4),
                    EnglishName = "Independence Day",
                    LocalName = "Independence Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Christmas Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "BOXINGDAY-01",
                    Date = new DateTime(year, 12, 26),
                    EnglishName = "Boxing Day",
                    LocalName = "St. Stephen's Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._catholicProvider.GoodFriday("Good Friday", year),
                this._catholicProvider.EasterMonday("Easter Monday", year),
                this._catholicProvider.AscensionDay("Ascension Day", year)
            };

            holidaySpecifications.AddIfNotNull(this.GeneralElectionDay(year));
            holidaySpecifications.AddIfNotNull(this.LocalElectionDay(year));
            holidaySpecifications.AddIfNotNull(this.AppointedPublicHoliday(year));

            return holidaySpecifications;
        }

        private HolidaySpecification? GeneralElectionDay(int year)
        {
            //General election polling day, appointed by the King under section 3 of the Public Holidays Act, 1995
            DateTime? date = year switch
            {
                2022 => new DateTime(2022, 10, 7), //Legal Notice No. 90 of 2022
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "GENERALELECTIONDAY-01",
                Date = date.Value,
                EnglishName = "General Election Day",
                LocalName = "General Election Day",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? LocalElectionDay(int year)
        {
            //Local government election polling day, appointed by the King under section 3 of the Public Holidays Act, 1995
            DateTime? date = year switch
            {
                2023 => new DateTime(2023, 9, 29), //Lesotho Government Gazette No. 71 of 2023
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
                EnglishName = "Local Government Election Day",
                LocalName = "Local Government Election Day",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? AppointedPublicHoliday(int year)
        {
            //Additional public holidays appointed by the King under section 3 of the Public Holidays Act, 1995
            DateTime? date = year switch
            {
                2022 => new DateTime(2022, 12, 16), //Legal Notice No. 115 of 2022
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "PUBLICHOLIDAY-01",
                Date = date.Value,
                EnglishName = "Public Holiday",
                LocalName = "Public Holiday",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Lesotho",
                "https://www.gov.ls/download/7th-october-2022-is-a-public-holiday-home-affairs/", //2022, Legal Notice No. 90 of 2022
                "https://www.gov.ls/download/public-holiday-appointment-notice-2022/", //2022, Legal Notice No. 115 of 2022
                "https://www.lena.gov.ls/local-govt-day-appointed-public-holiday/", //2023
                "https://www.lena.gov.ls/business-as-usual-in-maseru-on-kings-birthday/" //King's Birthday 17 July
            ];
        }
    }
}
