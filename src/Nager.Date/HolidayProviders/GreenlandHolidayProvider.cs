using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Greenland HolidayProvider
    /// </summary>
    internal sealed class GreenlandHolidayProvider : AbstractHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Greenland HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public GreenlandHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.GL)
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
                    LocalName = "Ukiortaaq",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "GENERALPRAYERDAY-01",
                    Date = easterSunday.AddDays(26),
                    EnglishName = "General Prayer Day",
                    LocalName = "Tussiarfik",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "BANKCLOSINGDAY-01",
                    Date = easterSunday.AddDays(40),
                    EnglishName = "Bank closing day",
                    LocalName = "Atuanngiffik",
                    HolidayTypes = HolidayTypes.Bank | HolidayTypes.School | HolidayTypes.Optional
                },
                new HolidaySpecification
                {
                    Id = "CONSTITUTIONDAY-01",
                    Date = new DateTime(year, 6, 5),
                    EnglishName = "Constitution Day",
                    LocalName = "Grundlovsdag",
                    HolidayTypes = HolidayTypes.Bank
                },
                new HolidaySpecification
                {
                    Id = "ULLORTUNEQ-01",
                    Date = new DateTime(year, 6, 21),
                    EnglishName = "Ullortuneq",
                    LocalName = "Ullortuneq",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASEVE-01",
                    Date = new DateTime(year, 12, 24),
                    EnglishName = "Christmas Eve",
                    LocalName = "Juulliaraq",
                    HolidayTypes = HolidayTypes.Bank | HolidayTypes.School | HolidayTypes.Optional
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Juullip ullua",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "STSTEPHENSDAY-01",
                    Date = new DateTime(year, 12, 26),
                    EnglishName = "St. Stephen's Day",
                    LocalName = "Juullip-aappaa",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "NEWYEARSEVE-01",
                    Date = new DateTime(year, 12, 31),
                    EnglishName = "New Year's Eve",
                    LocalName = "Ukiutoqaq",
                    HolidayTypes = HolidayTypes.Bank | HolidayTypes.School | HolidayTypes.Optional
                },
                this._catholicProvider.MaundyThursday("Sisamanngortoq illernartoq", year),
                this._catholicProvider.GoodFriday("Tallimanngorneq tannaartoq", year),
                this._catholicProvider.EasterSunday("Poorskip ullua", year),
                this._catholicProvider.EasterMonday("Poorskip-aappaa", year),
                this._catholicProvider.AscensionDay("Qilaliarfik", year),
                this._catholicProvider.Pentecost("Piinsi", year),
                this._catholicProvider.WhitMonday("Piinsip-aappaa", year)
            };

            holidaySpecifications.AddIfNotNull(this.Epiphany(year));
            holidaySpecifications.AddIfNotNull(this.LabourDay(year));

            return holidaySpecifications;
        }

        private HolidaySpecification Epiphany(int year)
        {
            // 6 January is an official flag day (Hjemmestyrets bekendtgørelse nr. 26 af 11.11.2008 om flagdage,
            // Selvstyrets bekendtgørelse nr. 55 af 11.07.2025 Annex 1) but not a church holiday and not a bank closing day.
            // Danish state employees in Greenland have half a day off (Medarbejder- og Kompetencestyrelsen, Medst.nr. 004-26)

            return new HolidaySpecification
            {
                Id = "EPIPHANY-01",
                Date = new DateTime(year, 1, 6),
                EnglishName = "Epiphany",
                LocalName = "Kunngit pingasut ulluat",
                HolidayTypes = HolidayTypes.Observance | HolidayTypes.Authorities
            };
        }

        private HolidaySpecification LabourDay(int year)
        {
            // 1 May (Arbejderdagen, anniversary of the introduction of Home Rule) is an official flag day
            // (Hjemmestyrets bekendtgørelse nr. 26 af 11.11.2008 om flagdage) but not a church holiday and not a bank closing day.
            // Home Rule and municipal staff get time off under Cirkulære nr. 3/92 (Naalakkersuisut, § 37-svar 202/2020),
            // state employees in Greenland from 12:00 (Medarbejder- og Kompetencestyrelsen, Medst.nr. 004-26).
            // In the private sector it depends on the collective agreement (e.g. paid as a full holiday).

            return new HolidaySpecification
            {
                Id = "LABOURDAY-01",
                Date = new DateTime(year, 5, 1),
                EnglishName = "Labour Day",
                LocalName = "Sulisartut ulluat",
                HolidayTypes = HolidayTypes.Authorities | HolidayTypes.Optional
            };
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Greenland",
                "https://www.norden.org/da/info-norden/helligdage-i-groenland",
                "https://nalunaarutit.gl/arkiv/gh.gl-love/dk/2008/bkg/bkg_nr_26-2008_dk.htm", // Flag days, 2008-2025
                "https://nalunaarutit.gl/Groenlandsk-lovgivning/2025/Selvstyrets-bekendtgoerelse-nr-55-af-11_07_2025", // Flag days, since 2025-08-01
                "https://cirkulaere.medst.dk/media/d4qjfqnj/004-26.pdf", // Special holidays for state employees in Greenland, 2026
                "https://ina.gl/media/fbqmf3c5/pkt57_fm2024_bf33_solhvervsdagen_sn_1beh_da.pdf", // Days off on church holidays via collective agreements, 2024
                "https://ina.gl/media/uj4ht2t2/202_2020_officiel_maerkedag_ppol_svar.pdf", // National Day as full day off (Cirkulære nr. 3/92), 2020
                "https://www.retsinformation.dk/eli/lta/2023/214", // Abolition of Store Bededag does not apply to Greenland (§ 8), 2023
                "https://www.banken.gl/da/kontakt/", // Bank closing days
                "https://www.banken.gl/media/ztudqmm1/almindelige-forretningsbetingelser-privat.pdf", // GrønlandsBANKEN terms, Grundlovsdag is not a banking day
                "https://www.bankivik.gl/-/media/banknordik/files/priser-og-vilkaar/gl/saerlige-betingelser-for-privatkunder/vilkarbetalingskonti_regler_privatkunder_gl.pdf", // Bankivik terms, Grundlovsdag is not a banking day
                "https://www.nationalbanken.dk/da/vores-arbejde/stabile-priser-pengepolitik-og-dansk-oekonomi/banklukkedage", // Danmarks Nationalbank closing days
                "https://www.kti.gl/media/ac39c129-e595-4700-95a3-28cfec736d87/wPAaJQ/Overenskomst/OVERENSKOMST%20L%C3%86RLINGE%202023%20Prod_Bygn_2023_2026_DK-1.pdf" // Private sector collective agreement, 1 May paid as a holiday, 2023-2026
            ];
        }
    }
}
