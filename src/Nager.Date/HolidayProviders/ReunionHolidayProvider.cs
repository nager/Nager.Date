using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Réunion HolidayProvider
    /// </summary>
    internal sealed class ReunionHolidayProvider : AbstractHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Réunion HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public ReunionHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.RE)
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
                    LocalName = "Jour de l'an",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour Day",
                    LocalName = "Fête du Travail",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "VICTORYINEUROPEDAY-01",
                    Date = new DateTime(year, 5, 8),
                    EnglishName = "Victory in Europe Day",
                    LocalName = "Victoire 1945",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "BASTILLEDAY-01",
                    Date = new DateTime(year, 7, 14),
                    EnglishName = "Bastille Day",
                    LocalName = "Fête nationale",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ASSUMPTIONDAY-01",
                    Date = new DateTime(year, 8, 15),
                    EnglishName = "Assumption Day",
                    LocalName = "Assomption",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ALLSAINTSDAY-01",
                    Date = new DateTime(year, 11, 1),
                    EnglishName = "All Saints' Day",
                    LocalName = "Toussaint",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ARMISTICEDAY-01",
                    Date = new DateTime(year, 11, 11),
                    EnglishName = "Armistice Day",
                    LocalName = "Armistice 1918",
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
                this._catholicProvider.EasterMonday("Lundi de Pâques", year),
                this._catholicProvider.AscensionDay("Ascension", year),
                this._catholicProvider.WhitMonday("Lundi de Pentecôte", year)
            };

            holidaySpecifications.AddIfNotNull(this.AbolitionDay(year));

            return holidaySpecifications;
        }

        private HolidaySpecification? AbolitionDay(int year)
        {
            // Public holiday by Loi n° 83-550 of 30 June 1983,
            // the date was set by Décret n° 83-1003 of 23 November 1983
            if (year >= 1983)
            {
                return new HolidaySpecification
                {
                    Id = "ABOLITIONDAY-01",
                    Date = new DateTime(year, 12, 20),
                    EnglishName = "Abolition Day",
                    LocalName = "Abolition de l'Esclavage",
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
                "https://calendrier.api.gouv.fr/jours-feries/la-reunion.json",
                "https://www.service-public.fr/particuliers/vosdroits/F2405"
            ];
        }
    }
}
