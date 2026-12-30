using Nager.Date.Extensions;
using Nager.Date.Helpers;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Honduras HolidayProvider
    /// </summary>
    internal sealed class HondurasHolidayProvider : AbstractHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Honduras HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public HondurasHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.HN)
        {
            this._catholicProvider = catholicProvider;
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            var easterSunday = this._catholicProvider.EasterSunday(year);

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
                    Id = "AMERICASDAY-01",
                    Date = new DateTime(year, 4, 14),
                    EnglishName = "America's Day",
                    LocalName = "America's Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour Day",
                    LocalName = "Labour Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "INDEPENDENCEDAY-01",
                    Date = new DateTime(year, 9, 15),
                    EnglishName = "Independence Day",
                    LocalName = "Independence Day",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Navidad",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._catholicProvider.MaundyThursday("Holy Thursday", year),
                this._catholicProvider.GoodFriday("Good Friday", year),
                this._catholicProvider.EasterSaturday("Holy Saturday", year)
            };

            holidaySpecifications.AddIfNotNull(this.FranciscoMorazansDay(year));
            holidaySpecifications.AddIfNotNull(this.ColumbusDay(year));
            holidaySpecifications.AddIfNotNull(this.ArmyDay(year));

            return holidaySpecifications;
        }

        private HolidaySpecification FranciscoMorazansDay(int year)
        {
            var date = year switch
            {
                < 2014 => new DateTime(year, 10, 3), //Labour Code Art. 339
                2014 => new DateTime(2014, 10, 29), //Decree 75-2014, Wednesday of the last week of October
                2020 => new DateTime(2020, 12, 24), //Only for 2020: Decree 126-2020 and 145-2020, PCM-135-2020 as amended by PCM-148-2020
                >= 2015 => DateHelper.FindDay(year, Month.October, DayOfWeek.Wednesday, Occurrence.First), //Decree 78-2015 "Semana Morazánica", first Wednesday of October
            };

            var isMorazanicWeek = year >= 2014;

            return new HolidaySpecification
            {
                Id = "FRANCISCOMORAZANSDAY-01",
                Date = date,
                EnglishName = isMorazanicWeek ? "Morazanic Week: Francisco Morazán's Day/Soldier's Day" : "Francisco Morazán's Day/Soldier's Day",
                LocalName = isMorazanicWeek ? "Semana Morazánica" : "Francisco Morazán's Day/Soldier's Day",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification ColumbusDay(int year)
        {
            var date = year switch
            {
                < 2014 => new DateTime(year, 10, 12), //Labour Code Art. 339
                2014 => new DateTime(2014, 10, 30), //Decree 75-2014, Thursday of the last week of October
                2020 => new DateTime(2020, 12, 30), //Only for 2020: Decree 126-2020 and 145-2020, PCM-135-2020 as amended by PCM-148-2020
                >= 2015 => DateHelper.FindDay(year, Month.October, DayOfWeek.Wednesday, Occurrence.First).AddDays(1), //Decree 78-2015 "Semana Morazánica", Thursday after the first Wednesday of October
            };

            var isMorazanicWeek = year >= 2014;

            return new HolidaySpecification
            {
                Id = "COLUMBUSDAY-01",
                Date = date,
                EnglishName = isMorazanicWeek ? "Morazanic Week: Columbus Day" : "Columbus Day",
                LocalName = isMorazanicWeek ? "Semana Morazánica" : "Columbus Day",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification ArmyDay(int year)
        {
            var date = year switch
            {
                < 2014 => new DateTime(year, 10, 21), //Labour Code Art. 339
                2014 => new DateTime(2014, 10, 31), //Decree 75-2014, Friday of the last week of October
                2020 => new DateTime(2020, 12, 31), //Only for 2020: Decree 126-2020 and 145-2020, PCM-135-2020 as amended by PCM-148-2020
                >= 2015 => DateHelper.FindDay(year, Month.October, DayOfWeek.Wednesday, Occurrence.First).AddDays(2), //Decree 78-2015 "Semana Morazánica", Friday after the first Wednesday of October
            };

            var isMorazanicWeek = year >= 2014;

            return new HolidaySpecification
            {
                Id = "ARMYDAY-01",
                Date = date,
                EnglishName = isMorazanicWeek ? "Morazanic Week: Army Day" : "Army Day",
                LocalName = isMorazanicWeek ? "Semana Morazánica" : "Army Day",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Honduras",
                "https://www.tsc.gob.hn/biblioteca/index.php/varios/581-unificar-y-trasladar-con-fines-turisticos-los-feriados-correspondientes-a-las-festividades-civicas-de-los-dias-3-12-y-21-de-octubre-a-las-fechas-correspondientes-de-los-dias-miercoles-jueves-y-viernes-de-la-ultima-semana-de-octubre", //Decree 75-2014 and Decree 78-2015
                "https://www.tsc.gob.hn/web/leyes/Decreto_78-2015_Traslado_de_Feriados_Octubre.pdf", //Decree 78-2015, since 2015
                "https://www.tsc.gob.hn/web/leyes/PCM-148-2020.pdf", //2020
            ];
        }
    }
}
