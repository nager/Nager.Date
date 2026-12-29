using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Portugal HolidayProvider
    /// </summary>
    internal sealed class PortugalHolidayProvider : AbstractHolidayProvider,
        ISubdivisionCodesProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Portugal HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public PortugalHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.PT)
        {
            this._catholicProvider = catholicProvider;
        }

        /// <inheritdoc/>
        public IDictionary<string, string> GetSubdivisionCodes()
        {
            return new Dictionary<string, string>
            {
                { "PT-01", "Aveiro" },
                { "PT-20", "Azoren" },
                { "PT-02", "Beja" },
                { "PT-03", "Braga" },
                { "PT-04", "Bragança" },
                { "PT-05", "Castelo Branco" },
                { "PT-06", "Coimbra" },
                { "PT-07", "Évora" },
                { "PT-08", "Faro" },
                { "PT-09", "Guarda" },
                { "PT-10", "Leiria" },
                { "PT-11", "Lissabon" },
                { "PT-30", "Madeira" },
                { "PT-12", "Portalegre" },
                { "PT-13", "Porto" },
                { "PT-14", "Santarém" },
                { "PT-15", "Setúbal" },
                { "PT-16", "Viana do Castelo" },
                { "PT-17", "Vila Real" },
                { "PT-18", "Viseu" },
            };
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
                    LocalName = "Ano Novo",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CARNIVAL-01",
                    Date = easterSunday.AddDays(-47),
                    EnglishName = "Carnival",
                    LocalName = "Carnaval",
                    HolidayTypes = HolidayTypes.Optional
                },
                new HolidaySpecification
                {
                    Id = "FREEDOMDAY-01",
                    Date = new DateTime(year, 4, 25),
                    EnglishName = "Freedom Day",
                    LocalName = "Dia da Liberdade",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour Day",
                    LocalName = "Dia do Trabalhador",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "AZORESDAY-01",
                    Date = new DateTime(year, 6, 1),
                    EnglishName = "Azores Day",
                    LocalName = "Dia dos Açores",
                    HolidayTypes = HolidayTypes.Public,
                    SubdivisionCodes = ["PT-20"]
                },
                new HolidaySpecification
                {
                    Id = "NATIONALDAY-01",
                    Date = new DateTime(year, 6, 10),
                    EnglishName = "National Day",
                    LocalName = "Dia de Portugal, de Camões e das Comunidades Portuguesas",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "MADEIRADAY-01",
                    Date = new DateTime(year, 7, 1),
                    EnglishName = "Madeira Day",
                    LocalName = "Dia da Madeira",
                    HolidayTypes = HolidayTypes.Public,
                    SubdivisionCodes = ["PT-30"]
                },
                new HolidaySpecification
                {
                    Id = "ASSUMPTIONDAY-01",
                    Date = new DateTime(year, 8, 15),
                    EnglishName = "Assumption Day",
                    LocalName = "Assunção de Nossa Senhora",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "IMMACULATECONCEPTION-01",
                    Date = new DateTime(year, 12, 8),
                    EnglishName = "Immaculate Conception",
                    LocalName = "Imaculada Conceição",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Natal",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "STSTEPHENSDAY-01",
                    Date = new DateTime(year, 12, 26),
                    EnglishName = "St. Stephen's Day",
                    LocalName = "Primeira Oitava",
                    HolidayTypes = HolidayTypes.Public,
                    SubdivisionCodes = ["PT-30"]
                },
                this._catholicProvider.GoodFriday("Sexta-feira Santa", year),
                this._catholicProvider.EasterSunday("Domingo de Páscoa", year)
            };

            holidaySpecifications.AddRangeIfNotNull(this.HolidaysSuspendedFrom2013To2015(year));

            return holidaySpecifications;
        }

        private HolidaySpecification[] HolidaysSuspendedFrom2013To2015(int year)
        {
            // Law No. 23/2012 removed these four holidays from 2013 on, and Law No. 8/2016 restored them
            if (year >= 2013 && year <= 2015)
            {
                return [];
            }

            return
            [
                new HolidaySpecification
                {
                    Id = "REPUBLICDAY-01",
                    Date = new DateTime(year, 10, 5),
                    EnglishName = "Republic Day",
                    LocalName = "Implantação da República",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "ALLSAINTSDAY-01",
                    Date = new DateTime(year, 11, 1),
                    EnglishName = "All Saints Day",
                    LocalName = "Dia de Todos-os-Santos",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "RESTORATIONINDEPENDENCE-01",
                    Date = new DateTime(year, 12, 1),
                    EnglishName = "Restoration of Independence",
                    LocalName = "Restauração da Independência",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._catholicProvider.CorpusChristi("Corpo de Deus", year)
            ];
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Portugal",
                "https://diariodarepublica.pt/dr/detalhe/lei/23-2012-178501",
                "https://diariodarepublica.pt/dr/detalhe/lei/8-2016-74007209",
                "https://de.wikipedia.org/wiki/ISO_3166-2:PT"
            ];
        }
    }
}
