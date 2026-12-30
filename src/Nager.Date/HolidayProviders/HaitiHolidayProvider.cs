using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Haiti HolidayProvider
    /// </summary>
    internal sealed class HaitiHolidayProvider : AbstractHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Haiti HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public HaitiHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.HT)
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
                    LocalName = "Jour de l'an",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ANCESTRYDAY-01",
                    Date = new DateTime(year, 1, 2),
                    EnglishName = "Ancestry Day",
                    LocalName = "Jour des Aieux",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "EPIPHANY-01",
                    Date = new DateTime(year, 1, 6),
                    EnglishName = "Epiphany",
                    LocalName = "Le Jour des Rois",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "LABOURANDAGRICULTUREDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour and Agriculture Day",
                    LocalName = "Fête du Travail / Fête des Travailleurs",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "FLAGANDUNIVERSITIESDAY-01",
                    Date = new DateTime(year, 5, 18),
                    EnglishName = "Flag and Universities Day",
                    LocalName = "Jour du Drapeau et de l'Université",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ASSUMPTIONOFMARY-01",
                    Date = new DateTime(year, 8, 15),
                    EnglishName = "Assumption of Mary",
                    LocalName = "L'Assomption de Marie",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "DESSALINESDAY-01",
                    Date = new DateTime(year, 10, 17),
                    EnglishName = "Dessalines Day",
                    LocalName = "Anniversaire de la mort de Dessalines",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ALLSAINTSDAY-01",
                    Date = new DateTime(year, 11, 1),
                    EnglishName = "All Saints Day",
                    LocalName = "La Toussaint",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ALLSOULSDAY-01",
                    Date = new DateTime(year, 11, 2),
                    EnglishName = "All Souls' Day",
                    LocalName = "Jour des Morts",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "BATTLEOFVERTIERESDAY-01",
                    Date = new DateTime(year, 11, 18),
                    EnglishName = "Battle of Vertières Day",
                    LocalName = "Vertières",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "DISCOVERYDAY-01",
                    Date = new DateTime(year, 12, 5),
                    EnglishName = "Discovery Day",
                    LocalName = "Découverte d'Haïti",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Noël",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CARNIVAL-01",
                    Date = easterSunday.AddDays(-48),
                    EnglishName = "Carnival",
                    LocalName = "Carnaval",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CARNIVAL-02",
                    Date = easterSunday.AddDays(-47),
                    EnglishName = "Carnival",
                    LocalName = "Carnaval",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ASHWEDNESDAY-01",
                    Date = easterSunday.AddDays(-46),
                    EnglishName = "Ash Wednesday",
                    LocalName = "Mercredi Des Cendres",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._catholicProvider.MaundyThursday("Jeudi saint", year),
                this._catholicProvider.GoodFriday("Vendredi saint", year),
                this._catholicProvider.EasterSunday("Pâques", year),
                this._catholicProvider.AscensionDay("Ascension", year),
                this._catholicProvider.CorpusChristi("Fête-Dieu", year)
            };

            holidaySpecifications.AddIfNotNull(this.DessalinesBirthday(year));

            return holidaySpecifications;
        }

        private HolidaySpecification? DessalinesBirthday(int year)
        {
            //Introduced by the arrêté of 17 September 2020 declaring 20 September "Jour de Dessalines"
            //(Primature communiqué of 15 September 2023)
            if (year < 2020)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "DESSALINESBIRTHDAY-01",
                Date = new DateTime(year, 9, 20),
                EnglishName = "Dessalines' Birthday",
                LocalName = "Jour de Dessalines",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Haiti",
                "https://www.wipo.int/wipolex/en/legislation/details/7837", //Constitution 1987, Art. 275-1 national holidays (copy of the text in WIPO Lex)
                "https://www.primature.gouv.ht/ladministration-publique-les-ecoles-le-commerce-et-lindustrie-chomeront-le-mercredi-20-septempre-2023/", //2023 Jour de Dessalines (20 September), arrêté of 17 September 2020
                "https://www.primature.gouv.ht/communique-4/", //2024 Corpus Christi, decree of 23 May 1989 on legal holidays
            ];
        }
    }
}
