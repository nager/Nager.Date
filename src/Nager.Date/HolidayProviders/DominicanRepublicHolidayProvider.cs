using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Dominican Republic HolidayProvider
    /// </summary>
    internal sealed class DominicanRepublicHolidayProvider : AbstractHolidayProvider,
        IObservedRuleSetHolidayProvider
    {
        /// <summary>
        /// Law 139-97 was published in the Gaceta Oficial No. 9957 of 25 June 1997 and came into force on 27 June 1997
        /// </summary>
        private static readonly DateTime _law13997EffectiveDate = new DateTime(1997, 6, 27);

        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Dominican Republic HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public DominicanRepublicHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.DO)
        {
            this._catholicProvider = catholicProvider;
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            // Law 139-97 Art. 1: holidays on Tuesday/Wednesday move to the preceding Monday,
            // holidays on Thursday/Friday move to the following Monday
            var law13997RuleSet = new ObservedRuleSet
            {
                Tuesday = date => date.AddDays(-1),
                Wednesday = date => date.AddDays(-2),
                Thursday = date => date.AddDays(4),
                Friday = date => date.AddDays(3),
            };

            // Law 139-97 Art. 4 Párrafo: Labour Day additionally moves to Monday if it falls on a Sunday
            var labourDayRuleSet = new ObservedRuleSet
            {
                Tuesday = date => date.AddDays(-1),
                Wednesday = date => date.AddDays(-2),
                Thursday = date => date.AddDays(4),
                Friday = date => date.AddDays(3),
                Sunday = date => date.AddDays(1),
            };

            var holidaySpecifications = new List<HolidaySpecification>
            {
                new HolidaySpecification
                {
                    Id = "NEWYEARSDAY-01",
                    Date = new DateTime(year, 1, 1),
                    EnglishName = "New Year's Day",
                    LocalName = "Día de Año Nuevo",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "DAYOFKINGS-01",
                    Date = new DateTime(year, 1, 6),
                    EnglishName = "Day of Kings",
                    LocalName = "Día de Reyes",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = GetLaw13997ObservedRuleSet(new DateTime(year, 1, 6), law13997RuleSet),
                },
                new HolidaySpecification
                {
                    Id = "OURLADYOFALTAGRACIA-01",
                    Date = new DateTime(year, 1, 21),
                    EnglishName = "Our Lady of Altagracia",
                    LocalName = "Día de Nuestra Señora de la Altagracia",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "DUARTESBIRTHDAY-01",
                    Date = new DateTime(year, 1, 26),
                    EnglishName = "Duarte's Birthday",
                    LocalName = "Día del Natalicio de Juan Pablo Duarte",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = GetLaw13997ObservedRuleSet(new DateTime(year, 1, 26), law13997RuleSet),
                },
                new HolidaySpecification
                {
                    Id = "INDEPENDENCEDAY-01",
                    Date = new DateTime(year, 2, 27),
                    EnglishName = "Independence Day",
                    LocalName = "Día de la Independencia de la República Dominicana",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "LABOURDAY-01",
                    Date = new DateTime(year, 5, 1),
                    EnglishName = "Labour Day",
                    LocalName = "Día del Trabajador",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = GetLaw13997ObservedRuleSet(new DateTime(year, 5, 1), labourDayRuleSet),
                },
                this.RestorationDay(year, law13997RuleSet),
                new HolidaySpecification
                {
                    Id = "OURLADYOFMERCY-01",
                    Date = new DateTime(year, 9, 24),
                    EnglishName = "Our Lady of Mercy",
                    LocalName = "Día de Nuestra Señora de las Mercedes",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "CONSTITUTIONDAY-01",
                    Date = new DateTime(year, 11, 6),
                    EnglishName = "Constitution Day",
                    LocalName = "Día de la Constitución",
                    HolidayTypes = HolidayTypes.Public,
                    ObservedRuleSet = GetLaw13997ObservedRuleSet(new DateTime(year, 11, 6), law13997RuleSet),
                },
                new HolidaySpecification
                {
                    Id = "CHRISTMASDAY-01",
                    Date = new DateTime(year, 12, 25),
                    EnglishName = "Christmas Day",
                    LocalName = "Navidad",
                    HolidayTypes = HolidayTypes.Public,
                },
                this._catholicProvider.GoodFriday("Viernes Santo", year),
                this._catholicProvider.CorpusChristi("Corpus Christi", year)
            };

            return holidaySpecifications;
        }

        private HolidaySpecification RestorationDay(int year, ObservedRuleSet law13997RuleSet)
        {
            var date = new DateTime(year, 8, 16);

            // Law 139-97 Art. 2 and 4 also moved 16 August, except when it coincides with the start of a
            // constitutional period (inauguration of the president in 2000 and 2004).
            // The Supreme Court (Suprema Corte de Justicia) declared the move of 16 August unconstitutional
            // on 20 February 2008, since then it is always observed on 16 August.
            ObservedRuleSet? observedRuleSet = null;
            if (year < 2008 && year is not (2000 or 2004))
            {
                observedRuleSet = GetLaw13997ObservedRuleSet(date, law13997RuleSet);
            }

            return new HolidaySpecification
            {
                Id = "RESTORATIONDAY-01",
                Date = date,
                EnglishName = "Restoration Day",
                LocalName = "Día de la Restauración Dominicana",
                HolidayTypes = HolidayTypes.Public,
                ObservedRuleSet = observedRuleSet,
            };
        }

        /// <summary>
        /// Holidays before Law 139-97 came into force were not moved
        /// </summary>
        /// <param name="date">The date of the holiday</param>
        /// <param name="observedRuleSet">The observed rule set of Law 139-97</param>
        /// <returns>The observed rule set, or null if the law was not yet in force</returns>
        private static ObservedRuleSet? GetLaw13997ObservedRuleSet(DateTime date, ObservedRuleSet observedRuleSet)
        {
            if (date < _law13997EffectiveDate)
            {
                return null;
            }

            return observedRuleSet;
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://www.mt.gob.do",
                "https://docs.republica-dominicana.justia.com/nacionales/leyes/ley-139-97.pdf", //Law 139-97
                "https://poderjudicial.gob.do/wp-content/uploads/2022/07/Principales-sentencias-2008-tomo-I.pdf", //Supreme Court ruling of 20 February 2008 about 16 August
                "https://mt.gob.do/ministerio-de-trabajo-informa-dias-feriados-correspondientes-al-ano-2027/",
                "https://mt.gob.do/ministerio-de-trabajo-informa-dias-feriados-correspondientes-al-ano-2026/",
                "https://mt.gob.do/ministerio-de-trabajo-informa-dias-feriados-correspondientes-al-ano-2025/",
                "https://presidencia.gob.do/noticias/ministerio-de-trabajo-informa-dias-feriados-correspondientes-al-ano-2024",
                "https://presidencia.gob.do/noticias/ministerio-de-trabajo-informa-dias-feriados-correspondientes-al-ano-2023",
                "https://presidencia.gob.do/noticias/ministerio-de-trabajo-da-conocer-los-dias-feriados-correspondientes-al-ano-2022",
                "https://mt.gob.do/ministerio-de-trabajo-informa-dias-feriados-correspondientes-ano-2021/",
                "https://en.wikipedia.org/wiki/Public_holidays_in_the_Dominican_Republic",
            ];
        }
    }
}
