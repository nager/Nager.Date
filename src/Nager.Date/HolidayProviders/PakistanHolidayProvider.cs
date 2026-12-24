using Nager.Date.Extensions;
using Nager.Date.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Pakistan HolidayProvider
    /// </summary>
    internal sealed class PakistanHolidayProvider : AbstractHolidayProvider
    {
        /// <summary>
        /// Pakistan HolidayProvider
        /// </summary>
        public PakistanHolidayProvider() : base(CountryCode.PK)
        {
        }

        /// <inheritdoc/>
        protected override IEnumerable<HolidaySpecification> GetHolidaySpecifications(int year)
        {
            var holidaySpecifications = new List<HolidaySpecification>();

            //Observed as a public holiday since 1990
            holidaySpecifications.AddIfNotNull(FixedHoliday(
                isObserved: year >= 1990,
                id: "KASHMIRSOLIDARITYDAY-01",
                date: new DateTime(year, 2, 5),
                englishName: "Kashmir Solidarity Day",
                localName: "یوم یکجہتی کشمیر"));

            //Commemorates the Lahore Resolution of 1940, a public holiday since the first constitution of 1956
            holidaySpecifications.AddIfNotNull(FixedHoliday(
                isObserved: year >= 1956,
                id: "PAKISTANDAY-01",
                date: new DateTime(year, 3, 23),
                englishName: "Pakistan Day",
                localName: "یوم پاکستان"));

            //A public holiday since 1972
            holidaySpecifications.AddIfNotNull(FixedHoliday(
                isObserved: year >= 1972,
                id: "LABOURDAY-01",
                date: new DateTime(year, 5, 1),
                englishName: "Labour Day",
                localName: "یوم مزدور"));

            //Anniversary of the nuclear tests of 28 May 1998, a public holiday since 2024
            holidaySpecifications.AddIfNotNull(FixedHoliday(
                isObserved: year >= 2024,
                id: "YOUMETAKBEER-01",
                date: new DateTime(year, 5, 28),
                englishName: "Youm-e-Takbeer",
                localName: "یوم تکبیر"));

            holidaySpecifications.AddIfNotNull(FixedHoliday(
                isObserved: true,
                id: "INDEPENDENCEDAY-01",
                date: new DateTime(year, 8, 14),
                englishName: "Independence Day",
                localName: "یوم آزادی"));

            //Removed from the list of public holidays in 2015 and restored in 2022
            holidaySpecifications.AddIfNotNull(FixedHoliday(
                isObserved: year < 2015 || year > 2021,
                id: "IQBALDAY-01",
                date: new DateTime(year, 11, 9),
                englishName: "Iqbal Day",
                localName: "یوم اقبال"));

            holidaySpecifications.AddIfNotNull(FixedHoliday(
                isObserved: true,
                id: "QUAIDEAZAMDAY-01",
                date: new DateTime(year, 12, 25),
                englishName: "Quaid-e-Azam Day",
                localName: "یوم قائداعظم"));

            //A holiday for Christian employees only, listed since 2025
            holidaySpecifications.AddIfNotNull(FixedHoliday(
                isObserved: year >= 2025,
                id: "DAYAFTERCHRISTMAS-01",
                date: new DateTime(year, 12, 26),
                englishName: "Day after Christmas",
                localName: "کرسمس کے بعد کا دن",
                holidayTypes: HolidayTypes.Optional));

            holidaySpecifications.AddRange(EidAlFitr(year));
            holidaySpecifications.AddRange(EidAlAdha(year));
            holidaySpecifications.AddRange(Ashura(year));
            holidaySpecifications.AddRange(ProphetsBirthday(year));

            return holidaySpecifications;
        }

        private static HolidaySpecification? FixedHoliday(
            bool isObserved,
            string id,
            DateTime date,
            string englishName,
            string localName,
            HolidayTypes holidayTypes = HolidayTypes.Public)
        {
            if (!isObserved)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = id,
                Date = date,
                EnglishName = englishName,
                LocalName = localName,
                HolidayTypes = holidayTypes,
            };
        }

        private static HolidaySpecification[] AnnouncedHolidays(
            DateTime[] dates,
            string idPrefix,
            string englishName,
            string localName)
        {
            return dates.Select((date, index) => new HolidaySpecification
            {
                Id = $"{idPrefix}-{index + 1:00}",
                Date = date,
                EnglishName = englishName,
                LocalName = localName,
                HolidayTypes = HolidayTypes.Public,
            }).ToArray();
        }

        private static HolidaySpecification[] EidAlFitr(int year)
        {
            //Eid ul-Fitr starts on 1st Shawwal. The Federal Government announces the days off each year after the moon sighting,
            //usually three days. When the notification gave three days they are used as notified, sometimes starting
            //the day before Eid. Extra days given in some years are not included, and in 2026 Eid ul-Fitr had two days.
            //Years without a verified announcement are not calculated.
            DateTime[] holidayDates = year switch
            {
                2020 =>
                [
                    new DateTime(2020, 5, 24),
                    new DateTime(2020, 5, 25),
                    new DateTime(2020, 5, 26),
                ],
                2021 =>
                [
                    new DateTime(2021, 5, 13),
                    new DateTime(2021, 5, 14),
                    new DateTime(2021, 5, 15),
                ],
                2022 =>
                [
                    new DateTime(2022, 5, 3),
                    new DateTime(2022, 5, 4),
                    new DateTime(2022, 5, 5),
                ],
                2023 =>
                [
                    new DateTime(2023, 4, 22),
                    new DateTime(2023, 4, 23),
                    new DateTime(2023, 4, 24),
                ],
                2024 =>
                [
                    new DateTime(2024, 4, 10),
                    new DateTime(2024, 4, 11),
                    new DateTime(2024, 4, 12),
                ],
                2025 =>
                [
                    new DateTime(2025, 3, 31),
                    new DateTime(2025, 4, 1),
                    new DateTime(2025, 4, 2),
                ],
                2026 =>
                [
                    new DateTime(2026, 3, 20),
                    new DateTime(2026, 3, 21),
                ],
                _ => []
            };

            return AnnouncedHolidays(
                dates: holidayDates,
                idPrefix: "EIDALFITR",
                englishName: "Eid ul-Fitr",
                localName: "عید الفطر");
        }

        private static HolidaySpecification[] EidAlAdha(int year)
        {
            //Eid ul-Adha starts on 10th Dhu al-Hijjah. The Federal Government announces the days off each year after the moon sighting,
            //usually three days. When the notification gave three days they are used as notified, sometimes starting
            //the day before Eid. Extra days given in some years are not included, and in 2026 Eid ul-Fitr had two days.
            //Years without a verified announcement are not calculated.
            DateTime[] holidayDates = year switch
            {
                2020 =>
                [
                    new DateTime(2020, 7, 31),
                    new DateTime(2020, 8, 1),
                    new DateTime(2020, 8, 2),
                ],
                2021 =>
                [
                    new DateTime(2021, 7, 20),
                    new DateTime(2021, 7, 21),
                    new DateTime(2021, 7, 22),
                ],
                2022 =>
                [
                    new DateTime(2022, 7, 10),
                    new DateTime(2022, 7, 11),
                    new DateTime(2022, 7, 12),
                ],
                2023 =>
                [
                    new DateTime(2023, 6, 29),
                    new DateTime(2023, 6, 30),
                    new DateTime(2023, 7, 1),
                ],
                2024 =>
                [
                    new DateTime(2024, 6, 17),
                    new DateTime(2024, 6, 18),
                    new DateTime(2024, 6, 19),
                ],
                2025 =>
                [
                    new DateTime(2025, 6, 7),
                    new DateTime(2025, 6, 8),
                    new DateTime(2025, 6, 9),
                ],
                2026 =>
                [
                    new DateTime(2026, 5, 26),
                    new DateTime(2026, 5, 27),
                    new DateTime(2026, 5, 28),
                ],
                _ => []
            };

            return AnnouncedHolidays(
                dates: holidayDates,
                idPrefix: "EIDALADHA",
                englishName: "Eid ul-Adha",
                localName: "عید الاضحی");
        }

        private static HolidaySpecification[] Ashura(int year)
        {
            //9th and 10th Muharram, announced each year by the Federal Government after the moon sighting.
            //Years without a verified announcement are not calculated.
            DateTime[] holidayDates = year switch
            {
                2020 =>
                [
                    new DateTime(2020, 8, 29),
                    new DateTime(2020, 8, 30),
                ],
                2021 =>
                [
                    new DateTime(2021, 8, 18),
                    new DateTime(2021, 8, 19),
                ],
                2022 =>
                [
                    new DateTime(2022, 8, 8),
                    new DateTime(2022, 8, 9),
                ],
                2023 =>
                [
                    new DateTime(2023, 7, 28),
                    new DateTime(2023, 7, 29),
                ],
                2024 =>
                [
                    new DateTime(2024, 7, 16),
                    new DateTime(2024, 7, 17),
                ],
                2025 =>
                [
                    new DateTime(2025, 7, 5),
                    new DateTime(2025, 7, 6),
                ],
                2026 =>
                [
                    new DateTime(2026, 6, 25),
                    new DateTime(2026, 6, 26),
                ],
                _ => []
            };

            return AnnouncedHolidays(
                dates: holidayDates,
                idPrefix: "ASHURA",
                englishName: "Ashura",
                localName: "عاشورہ");
        }

        private static HolidaySpecification[] ProphetsBirthday(int year)
        {
            //12th Rabi ul-Awwal, announced each year by the Federal Government after the moon sighting.
            //Years without a verified announcement are not calculated.
            DateTime[] holidayDates = year switch
            {
                2020 => [new DateTime(2020, 10, 30)],
                2021 => [new DateTime(2021, 10, 19)],
                2022 => [new DateTime(2022, 10, 9)],
                2023 => [new DateTime(2023, 9, 29)],
                2024 => [new DateTime(2024, 9, 17)],
                2025 => [new DateTime(2025, 9, 6)],
                2026 => [new DateTime(2026, 8, 26)],
                _ => []
            };

            return AnnouncedHolidays(
                dates: holidayDates,
                idPrefix: "PROPHETMUHAMMADSBIRTHDAY",
                englishName: "Eid Milad-un-Nabi",
                localName: "عید میلاد النبی");
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://web.archive.org/web/20250118105814/https://cabinet.gov.pk/Detail/OTE2ODBiYmItZmI0MS00NDAwLWE5NGUtYmE1MGVjYzllMzAz", //Cabinet Division, public and optional holidays
                "https://web.archive.org/web/20241103080918/https://cabinet.gov.pk/SiteImage/Misc/files/Holidays/28-5-24.pdf", //Youm-e-Takbeer declared a public holiday, 2024
                "https://www.npo.gov.pk/uploaded/2025/Public-Holidays-2025.pdf", //Public and optional holidays 2025
                "https://tribune.com.pk/story/2587924/govt-announces-public-and-optional-holidays-for-2026", //Public and optional holidays 2026
                "https://web.archive.org/web/20260207202442/https://www.sbp.org.pk/bprd/2020/CL23.htm", //Eid ul-Fitr 2020
                "https://www.sbp.org.pk/bprd/2020/CL35.htm", //Eid ul-Adha 2020
                "https://web.archive.org/web/20250328235734/https://www.sbp.org.pk/bprd/2021/CL13.htm", //Eid ul-Fitr 2021
                "https://web.archive.org/web/20260208050427/https://www.sbp.org.pk/bprd/2021/CL25.htm", //Eid ul-Adha 2021
                "https://web.archive.org/web/20260207194649/https://www.sbp.org.pk/bprd/2022/CL14.htm", //Eid ul-Fitr 2022
                "https://web.archive.org/web/20260208112751/https://www.sbp.org.pk/bprd/2022/CL22.htm", //Eid ul-Adha 2022
                "https://web.archive.org/web/20230427164919/https://www.sbp.org.pk/bprd/2023/CL8.htm", //Eid ul-Fitr 2023
                "https://web.archive.org/web/20260208054309/https://www.sbp.org.pk/bprd/2023/CL12.htm", //Eid ul-Adha 2023
                "https://web.archive.org/web/20260208115606/https://www.sbp.org.pk/bprd/2023/CL14.htm", //Ashura 2023
                "https://web.archive.org/web/20260207195440/https://www.sbp.org.pk/bprd/2024/CL14.htm", //Ashura 2024
                "https://web.archive.org/web/20250602130728/https://cabinet.gov.pk/SiteImage/Misc/files/Press%20Release/Eid-ul-Azha-Holidays-02_06_25.pdf", //Eid ul-Adha 2025
                "https://web.archive.org/web/20261009182535/https://www.sbp.org.pk/circulars/bprd-circular-letter-no-19-of-2025", //Eid Milad-un-Nabi 2025
                "https://web.archive.org/web/20260318213743/https://www.sbp.org.pk/bprd/2026/CL6.htm", //Eid ul-Fitr 2026
                "https://web.archive.org/web/20260715114627/https://cabinet.gov.pk/SiteImage/Misc/files/Holidays/2026/Eid-ul-Azha-holidays-Notification-20_05_2026.pdf", //Eid ul-Adha 2026
                "https://web.archive.org/web/20261009165128/https://www.sbp.org.pk/assets/documents/press-release/Pr-23-Jun-2026.pdf", //Ashura 2026
                "https://web.archive.org/web/20261009165136/https://www.sbp.org.pk/assets/documents/press-release/PR-25-August-2026.pdf", //Eid Milad-un-Nabi 2026
                "https://en.wikipedia.org/wiki/Public_holidays_in_Pakistan"
            ];
        }
    }
}
