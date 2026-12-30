using Nager.Date.Extensions;
using Nager.Date.Helpers;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Sweden HolidayProvider
    /// </summary>
    internal sealed class SwedenHolidayProvider : AbstractHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Sweden HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public SwedenHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.SE)
        {
            this._catholicProvider = catholicProvider;
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            //Lag (1989:253) om allmänna helgdagar, in force since 1990-01-01 without material changes to the previous rules
            //(Prop. 1988/89:114). Midsummer Day and All Saints' Day are on Saturdays since 1953 (Lag 1952:48).

            //Midsummer Day is the Saturday between 20 and 26 June
            var midsummerDay = DateHelper.FindDay(year, Month.June, 20, DayOfWeek.Saturday);
            var midsummerEve = midsummerDay.AddDays(-1);
            //All Saints' Day is the Saturday between 31 October and 6 November
            var allSaintsDay = DateHelper.FindDay(year, Month.October, 31, DayOfWeek.Saturday);

            var holidaySpecifications = new List<HolidaySpecification>
            {
                new HolidaySpecification
                {
                    Id = "NEWYEARSDAY-01",
                    Date = new DateTime(year, 1, 1),
                    EnglishName = "New Year's Day",
                    LocalName = "Nyårsdagen",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "EPIPHANY-01",
                    Date = new DateTime(year, 1, 6),
                    EnglishName = "Epiphany",
                    LocalName = "Trettondedag jul",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "INTERNATIONALWORKERSDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "International Workers' Day",
                    LocalName = "Första maj",
                    HolidayTypes = HolidayTypes.Public,
                },
                // Midsummer Eve, Christmas Eve and New Year's Eve are not public holidays: they are not in the list of
                // allmänna helgdagar in Lag (1989:253) § 1. They are not bank days either (Sveriges riksbank, Villkor för RIX,
                // definition of Bankdagar) and are counted like a Sunday for vacation days (Semesterlag (1977:480) § 3 a).
                new HolidaySpecification
                {
                    Id = "MIDSUMMEREVE-01",
                    Date = midsummerEve,
                    EnglishName = "Midsummer Eve",
                    LocalName = "Midsommarafton",
                    HolidayTypes = HolidayTypes.Bank | HolidayTypes.Optional,
                },
                new HolidaySpecification
                {
                    Id = "MIDSUMMERDAY-01",
                    Date = midsummerDay,
                    EnglishName = "Midsummer Day",
                    LocalName = "Midsommardagen",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ALLSAINTSDAY-01",
                    Date = allSaintsDay,
                    EnglishName = "All Saints' Day",
                    LocalName = "Alla helgons dag",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASEVE-01",
                    Date = new DateTime(year, 12, 24),
                    EnglishName = "Christmas Eve",
                    LocalName = "Julafton",
                    HolidayTypes = HolidayTypes.Bank | HolidayTypes.Optional,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Juldagen",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "STSTEPHENSDAY-01",
                    Date = new DateTime(year, 12, 26),
                    EnglishName = "St. Stephen's Day",
                    LocalName = "Annandag jul",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "NEWYEARSEVE-01",
                    Date = new DateTime(year, 12, 31),
                    EnglishName = "New Year's Eve",
                    LocalName = "Nyårsafton",
                    HolidayTypes = HolidayTypes.Bank | HolidayTypes.Optional,
                },
                this._catholicProvider.GoodFriday("Långfredagen", year),
                this._catholicProvider.EasterSunday("Påskdagen", year),
                this._catholicProvider.EasterMonday("Annandag påsk", year),
                this._catholicProvider.AscensionDay("Kristi himmelsfärdsdag", year),
                this._catholicProvider.Pentecost("Pingstdagen", year)
            };

            holidaySpecifications.AddIfNotNull(this.WhitMonday(year));
            holidaySpecifications.AddIfNotNull(this.NationalDayOfSweden(year));

            return holidaySpecifications;
        }

        private HolidaySpecification? WhitMonday(int year)
        {
            //Whit Monday ceased to be a public holiday from 2005, Lag (2004:1320), in force 2005-04-01 (Prop. 2004/05:23)
            if (year < 2005)
            {
                return this._catholicProvider.WhitMonday("Annandag Pingst", year);
            }

            return null;
        }

        private HolidaySpecification? NationalDayOfSweden(int year)
        {
            //National Day is a public holiday from 2005, Lag (2004:1320), in force 2005-04-01 (Prop. 2004/05:23)
            if (year >= 2005)
            {
                return new HolidaySpecification
                {
                    Id = "NATIONALDAY-01",
                    Date = new DateTime(year, 6, 6),
                    EnglishName = "National Day of Sweden",
                    LocalName = "Sveriges nationaldag",
                    HolidayTypes = HolidayTypes.Public,
                };
            }

            return null;
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Sweden",
                "https://rkrattsbaser.gov.se/sfst?bet=1989:253", //Lag (1989:253) om allmänna helgdagar
                "https://rkrattsbaser.gov.se/sfsr?bet=1989:253", //Amendment register, Lag (2004:1320) in force 2005-04-01
                "https://data.riksdagen.se/dokument/GC03114", //Prop. 1988/89:114, 1990
                "https://data.riksdagen.se/dokument/GS0323", //Prop. 2004/05:23, 2005
                "https://www.riksdagen.se/sv/dokument-och-lagar/dokument/svensk-forfattningssamling/semesterlag-1977480_sfs-1977-480/", //Semesterlag (1977:480) 3 a §, Midsummer Eve, Christmas Eve and New Year's Eve are equated with Sunday
                "https://www.riksdagen.se/sv/dokument-och-lagar/dokument/svensk-forfattningssamling/lag-1930173-om-berakning-av-lagstadgad-tid_sfs-1930-173/", //Lag (1930:173) § 2, eves listed separately from allmän helgdag
                "https://www.riksbank.se/globalassets/media/rix/villkor-for-rix-och-penningpolitiska-instrument.pdf", //RIX terms November 2026 (in force 2026-11-16), definition of Bankdagar
                "https://www.financesweden.se/for-bankkunder/oevriga-fragor/bankfria-helgdagar-2026-och-2027/" //Svenska Bankföreningen, bank holidays 2026 and 2027
            ];
        }
    }
}
