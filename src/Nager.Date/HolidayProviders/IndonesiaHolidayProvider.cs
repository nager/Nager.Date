using Nager.Date.Extensions;
using Nager.Date.Models;
using Nager.Date.ReligiousProviders;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Nager.Date.HolidayProviders
{
    /// <summary>
    /// Indonesia HolidayProvider
    /// </summary>
    internal sealed class IndonesiaHolidayProvider : AbstractHolidayProvider
    {
        private readonly ICatholicProvider _catholicProvider;

        /// <summary>
        /// Indonesia HolidayProvider
        /// </summary>
        /// <param name="catholicProvider"></param>
        public IndonesiaHolidayProvider(
            ICatholicProvider catholicProvider) : base(CountryCode.ID)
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
                    LocalName = "Tahun Baru Masehi",
                    HolidayTypes = HolidayTypes.Public,
                },
                new HolidaySpecification
                {
                    Id = "INDEPENDENCEDAY-01",
                    Date = new DateTime(year, 8, 17),
                    EnglishName = "Independence Day",
                    LocalName = "Hari Ulang Tahun Kemerdekaan Republik Indonesia",
                    HolidayTypes = HolidayTypes.Public,
                },
                this.ChristmasDay(year),
                this.GoodFriday(year),
                this.AscensionDay(year)
            };

            holidaySpecifications.AddIfNotNull(this.LabourDay(year));
            holidaySpecifications.AddIfNotNull(this.PancasilaDay(year));
            holidaySpecifications.AddIfNotNull(this.EasterSunday(year));
            holidaySpecifications.AddIfNotNull(this.ChineseNewYear(year));

            //The dates of the Islamic, Balinese Saka and Buddhist holidays are set every year by the joint decree
            //of the Ministers of Religious Affairs, Manpower and Administrative Reform (SKB 3 Menteri).
            //They are not calculated, only the years with a published decree are listed.
            //No official list was found for 2013 and for the years before 2007.
            holidaySpecifications.AddIfNotNull(this.IsraMiraj(year));
            holidaySpecifications.AddIfNotNull(this.IsraMirajSecondOccurrence(year));
            holidaySpecifications.AddIfNotNull(this.DayOfSilence(year));
            holidaySpecifications.AddIfNotNull(this.EidAlFitrFirstDay(year));
            holidaySpecifications.AddIfNotNull(this.EidAlFitrSecondDay(year));
            holidaySpecifications.AddIfNotNull(this.EidAlAdha(year));
            holidaySpecifications.AddIfNotNull(this.VesakDay(year));
            holidaySpecifications.AddIfNotNull(this.IslamicNewYear(year));
            holidaySpecifications.AddIfNotNull(this.IslamicNewYearSecondOccurrence(year));
            holidaySpecifications.AddIfNotNull(this.ProphetMuhammadsBirthday(year));
            holidaySpecifications.AddIfNotNull(this.ProphetMuhammadsBirthdaySecondOccurrence(year));

            return holidaySpecifications;
        }

        private HolidaySpecification ChristmasDay(int year)
        {
            //Keppres 8/2024 (29 January 2024) renamed "Hari Raya Natal" to "Kelahiran Yesus Kristus"
            var localName = year >= 2024
                ? "Kelahiran Yesus Kristus"
                : "Hari Raya Natal";

            return new HolidaySpecification
            {
                Id = "CHRISTMASDAY-01",
                Date = new DateTime(year, 12, 25),
                EnglishName = "Christmas Day",
                LocalName = localName,
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification GoodFriday(int year)
        {
            //Keppres 8/2024 (29 January 2024) renamed "Wafat Isa Almasih" to "Wafat Yesus Kristus"
            var localName = year >= 2024
                ? "Wafat Yesus Kristus"
                : "Wafat Isa Almasih";

            return this._catholicProvider.GoodFriday(localName, year);
        }

        private HolidaySpecification AscensionDay(int year)
        {
            //Keppres 8/2024 (29 January 2024) renamed "Kenaikan Isa Almasih" to "Kenaikan Yesus Kristus"
            var localName = year >= 2024
                ? "Kenaikan Yesus Kristus"
                : "Kenaikan Isa Almasih";

            return this._catholicProvider.AscensionDay(localName, year);
        }

        private HolidaySpecification? LabourDay(int year)
        {
            //Keppres 24/2013 (29 July 2013) set 1 May as a national holiday, first observed in 2014
            //(it had been removed as a holiday by Keppres 148/1968)
            if (year < 2014)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "LABOURDAY-01",
                Date = new DateTime(year, 5, 1),
                EnglishName = "Labour Day",
                LocalName = "Hari Buruh Internasional",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? PancasilaDay(int year)
        {
            //Keppres 24/2016 (1 June 2016) set 1 June as a national holiday, valid from 2017
            if (year < 2017)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "PANCASILADAY-01",
                Date = new DateTime(year, 6, 1),
                EnglishName = "Pancasila Day",
                LocalName = "Hari Lahir Pancasila",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? EasterSunday(int year)
        {
            //Easter Sunday (Kebangkitan Yesus Kristus) was added as a national holiday by Keppres 8/2024,
            //the SKB 3 Menteri list for 2023 does not contain it
            if (year < 2024)
            {
                return null;
            }

            return this._catholicProvider.EasterSunday("Kebangkitan Yesus Kristus (Paskah)", year);
        }

        private HolidaySpecification? ChineseNewYear(int year)
        {
            //Keppres 19/2002 (9 April 2002) made Chinese New Year (Tahun Baru Imlek) a national holiday, first observed in 2003
            if (year < 2003)
            {
                return null;
            }

            var chineseCalendar = new ChineseLunisolarCalendar();
            if (year >= chineseCalendar.MaxSupportedDateTime.Year)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "CHINESENEWYEAR-01",
                Date = chineseCalendar.ToGregorianDate(year, 1, 1),
                EnglishName = "Chinese New Year",
                LocalName = "Tahun Baru Imlek",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? IsraMiraj(int year)
        {
            DateTime? date = year switch
            {
                2007 => new DateTime(2007, 8, 11),
                2008 => new DateTime(2008, 7, 30),
                2009 => new DateTime(2009, 7, 20),
                2010 => new DateTime(2010, 7, 10),
                2011 => new DateTime(2011, 6, 29),
                2012 => new DateTime(2012, 6, 17),
                2014 => new DateTime(2014, 5, 27),
                2015 => new DateTime(2015, 5, 16),
                2016 => new DateTime(2016, 5, 6),
                2017 => new DateTime(2017, 4, 24),
                2018 => new DateTime(2018, 4, 14),
                2019 => new DateTime(2019, 4, 3),
                2020 => new DateTime(2020, 3, 22),
                2021 => new DateTime(2021, 3, 11),
                2022 => new DateTime(2022, 2, 28),
                2023 => new DateTime(2023, 2, 18),
                2024 => new DateTime(2024, 2, 8),
                2025 => new DateTime(2025, 1, 27),
                2026 => new DateTime(2026, 1, 16),
                2027 => new DateTime(2027, 1, 5),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "ISRAMIRAJ-01",
                Date = date.Value,
                EnglishName = "Isra and Mi'raj",
                LocalName = "Isra Mikraj Nabi Muhammad SAW",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? IsraMirajSecondOccurrence(int year)
        {
            //The Islamic year is shorter than the Gregorian year, so the same Islamic date can fall twice in one year.
            //In 2027 27 Rajab falls on 5 January (1448 H) and 26 December (1449 H), the SKB for 2027 lists both dates
            DateTime? date = year switch
            {
                2027 => new DateTime(2027, 12, 26),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "ISRAMIRAJ-02",
                Date = date.Value,
                EnglishName = "Isra and Mi'raj",
                LocalName = "Isra Mikraj Nabi Muhammad SAW",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? DayOfSilence(int year)
        {
            DateTime? date = year switch
            {
                2007 => new DateTime(2007, 3, 19),
                2008 => new DateTime(2008, 3, 7),
                2009 => new DateTime(2009, 3, 26),
                2010 => new DateTime(2010, 3, 16),
                2011 => new DateTime(2011, 3, 5),
                2012 => new DateTime(2012, 3, 23),
                2014 => new DateTime(2014, 3, 31),
                2015 => new DateTime(2015, 3, 21),
                2016 => new DateTime(2016, 3, 9),
                2017 => new DateTime(2017, 3, 28),
                2018 => new DateTime(2018, 3, 17),
                2019 => new DateTime(2019, 3, 7),
                2020 => new DateTime(2020, 3, 25),
                2021 => new DateTime(2021, 3, 14),
                2022 => new DateTime(2022, 3, 3),
                2023 => new DateTime(2023, 3, 22),
                2024 => new DateTime(2024, 3, 11),
                2025 => new DateTime(2025, 3, 29),
                2026 => new DateTime(2026, 3, 19),
                2027 => new DateTime(2027, 3, 8),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "DAYOFSILENCE-01",
                Date = date.Value,
                EnglishName = "Day of Silence",
                LocalName = "Hari Suci Nyepi",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private static DateTime? GetEidAlFitrFirstDay(int year)
        {
            return year switch
            {
                2007 => new DateTime(2007, 10, 13),
                2008 => new DateTime(2008, 10, 1),
                //The SKB set the holidays on 21 and 22 September, the isbat later set 1 Syawal on 20 September,
                //the holidays were not changed
                2009 => new DateTime(2009, 9, 21),
                2010 => new DateTime(2010, 9, 10),
                //The SKB set the holidays on 30 and 31 August, the isbat later set 1 Syawal on 31 August,
                //the holidays were not changed
                2011 => new DateTime(2011, 8, 30),
                2012 => new DateTime(2012, 8, 19),
                2014 => new DateTime(2014, 7, 28),
                2015 => new DateTime(2015, 7, 17),
                2016 => new DateTime(2016, 7, 6),
                2017 => new DateTime(2017, 6, 25),
                2018 => new DateTime(2018, 6, 15),
                2019 => new DateTime(2019, 6, 5),
                2020 => new DateTime(2020, 5, 24),
                2021 => new DateTime(2021, 5, 13),
                2022 => new DateTime(2022, 5, 2),
                2023 => new DateTime(2023, 4, 22),
                2024 => new DateTime(2024, 4, 10),
                2025 => new DateTime(2025, 3, 31),
                2026 => new DateTime(2026, 3, 21),
                2027 => new DateTime(2027, 3, 10),
                _ => null
            };
        }

        private HolidaySpecification? EidAlFitrFirstDay(int year)
        {
            var firstDay = GetEidAlFitrFirstDay(year);
            if (firstDay is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "EIDALFITR-01",
                Date = firstDay.Value,
                EnglishName = "Eid al-Fitr",
                LocalName = "Idulfitri",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? EidAlFitrSecondDay(int year)
        {
            //Idulfitri is a national holiday on two consecutive days
            var firstDay = GetEidAlFitrFirstDay(year);
            if (firstDay is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "EIDALFITR-02",
                Date = firstDay.Value.AddDays(1),
                EnglishName = "Eid al-Fitr",
                LocalName = "Idulfitri",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? EidAlAdha(int year)
        {
            DateTime? date = year switch
            {
                2007 => new DateTime(2007, 12, 20),
                2008 => new DateTime(2008, 12, 8),
                2009 => new DateTime(2009, 11, 27),
                2010 => new DateTime(2010, 11, 17),
                2011 => new DateTime(2011, 11, 6),
                2012 => new DateTime(2012, 10, 26),
                2014 => new DateTime(2014, 10, 5),
                2015 => new DateTime(2015, 9, 24),
                2016 => new DateTime(2016, 9, 12),
                2017 => new DateTime(2017, 9, 1),
                2018 => new DateTime(2018, 8, 22),
                2019 => new DateTime(2019, 8, 11),
                2020 => new DateTime(2020, 7, 31),
                2021 => new DateTime(2021, 7, 20),
                //Moved from 9 to 10 July by the SKB amendment of 7 July 2022 (678/2/2 Tahun 2022)
                2022 => new DateTime(2022, 7, 10),
                2023 => new DateTime(2023, 6, 29),
                2024 => new DateTime(2024, 6, 17),
                2025 => new DateTime(2025, 6, 6),
                2026 => new DateTime(2026, 5, 27),
                2027 => new DateTime(2027, 5, 17),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "EIDALADHA-01",
                Date = date.Value,
                EnglishName = "Eid al-Adha",
                LocalName = "Iduladha",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? VesakDay(int year)
        {
            DateTime? date = year switch
            {
                2007 => new DateTime(2007, 6, 1),
                2008 => new DateTime(2008, 5, 20),
                2009 => new DateTime(2009, 5, 9),
                2010 => new DateTime(2010, 5, 28),
                2011 => new DateTime(2011, 5, 17),
                2012 => new DateTime(2012, 5, 6),
                2014 => new DateTime(2014, 5, 15),
                2015 => new DateTime(2015, 6, 2),
                2016 => new DateTime(2016, 5, 22),
                2017 => new DateTime(2017, 5, 11),
                2018 => new DateTime(2018, 5, 29),
                2019 => new DateTime(2019, 5, 19),
                2020 => new DateTime(2020, 5, 7),
                2021 => new DateTime(2021, 5, 26),
                2022 => new DateTime(2022, 5, 16),
                2023 => new DateTime(2023, 6, 4),
                2024 => new DateTime(2024, 5, 23),
                2025 => new DateTime(2025, 5, 12),
                2026 => new DateTime(2026, 5, 31),
                2027 => new DateTime(2027, 5, 20),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "VESAKDAY-01",
                Date = date.Value,
                EnglishName = "Vesak Day",
                LocalName = "Hari Raya Waisak",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? IslamicNewYear(int year)
        {
            DateTime? date = year switch
            {
                2007 => new DateTime(2007, 1, 20),
                2008 => new DateTime(2008, 1, 10),
                2009 => new DateTime(2009, 12, 18),
                2010 => new DateTime(2010, 12, 7),
                2011 => new DateTime(2011, 11, 27),
                2012 => new DateTime(2012, 11, 15),
                2014 => new DateTime(2014, 10, 25),
                2015 => new DateTime(2015, 10, 14),
                2016 => new DateTime(2016, 10, 2),
                2017 => new DateTime(2017, 9, 21),
                2018 => new DateTime(2018, 9, 11),
                2019 => new DateTime(2019, 9, 1),
                2020 => new DateTime(2020, 8, 20),
                //Moved from 10 to 11 August by the SKB amendment of 18 June 2021 (712/1/3 Tahun 2021)
                2021 => new DateTime(2021, 8, 11),
                2022 => new DateTime(2022, 7, 30),
                2023 => new DateTime(2023, 7, 19),
                2024 => new DateTime(2024, 7, 7),
                2025 => new DateTime(2025, 6, 27),
                2026 => new DateTime(2026, 6, 16),
                2027 => new DateTime(2027, 6, 6),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "ISLAMICNEWYEAR-01",
                Date = date.Value,
                EnglishName = "Islamic New Year",
                LocalName = "1 Muharam Tahun Baru Islam",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? IslamicNewYearSecondOccurrence(int year)
        {
            //The Islamic year is shorter than the Gregorian year, so the same Islamic date can fall twice in one year.
            //In 2008 1 Muharam falls on 10 January (1429 H) and 29 December (1430 H), the SKB for 2008 lists both dates
            DateTime? date = year switch
            {
                2008 => new DateTime(2008, 12, 29),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "ISLAMICNEWYEAR-02",
                Date = date.Value,
                EnglishName = "Islamic New Year",
                LocalName = "1 Muharam Tahun Baru Islam",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? ProphetMuhammadsBirthday(int year)
        {
            DateTime? date = year switch
            {
                2007 => new DateTime(2007, 3, 31),
                2008 => new DateTime(2008, 3, 20),
                2009 => new DateTime(2009, 3, 9),
                2010 => new DateTime(2010, 2, 26),
                2011 => new DateTime(2011, 2, 15),
                2012 => new DateTime(2012, 2, 5),
                2014 => new DateTime(2014, 1, 14),
                2015 => new DateTime(2015, 1, 3),
                2016 => new DateTime(2016, 12, 12),
                2017 => new DateTime(2017, 12, 1),
                2018 => new DateTime(2018, 11, 20),
                2019 => new DateTime(2019, 11, 9),
                2020 => new DateTime(2020, 10, 29),
                //Moved from 19 to 20 October by the SKB amendment of 18 June 2021 (712/1/3 Tahun 2021)
                2021 => new DateTime(2021, 10, 20),
                2022 => new DateTime(2022, 10, 8),
                2023 => new DateTime(2023, 9, 28),
                2024 => new DateTime(2024, 9, 16),
                2025 => new DateTime(2025, 9, 5),
                2026 => new DateTime(2026, 8, 25),
                2027 => new DateTime(2027, 8, 15),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "PROPHETMUHAMMADSBIRTHDAY-01",
                Date = date.Value,
                EnglishName = "Prophet Muhammad's Birthday",
                LocalName = "Maulid Nabi Muhammad SAW",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        private HolidaySpecification? ProphetMuhammadsBirthdaySecondOccurrence(int year)
        {
            //The Islamic year is shorter than the Gregorian year, so the same Islamic date can fall twice in one year.
            //In 2015 12 Rabiulawal falls on 3 January (1436 H) and 24 December (1437 H),
            //the second date was added by the SKB amendment of September 2014 (16/310/07 Tahun 2014)
            DateTime? date = year switch
            {
                2015 => new DateTime(2015, 12, 24),
                _ => null
            };

            if (date is null)
            {
                return null;
            }

            return new HolidaySpecification
            {
                Id = "PROPHETMUHAMMADSBIRTHDAY-02",
                Date = date.Value,
                EnglishName = "Prophet Muhammad's Birthday",
                LocalName = "Maulid Nabi Muhammad SAW",
                HolidayTypes = HolidayTypes.Public,
            };
        }

        /// <inheritdoc/>
        public override IEnumerable<string> GetSources()
        {
            return
            [
                "https://en.wikipedia.org/wiki/Public_holidays_in_Indonesia",
                "https://peraturan.bpk.go.id/Details/56514/keppres-no-19-tahun-2002", //Keppres 19/2002, Chinese New Year since 2003
                "https://peraturan.go.id/files/13kp024.pdf", //Keppres 24/2013, Labour Day since 2014
                "https://peraturan.bpk.go.id/Details/54321/keppres-no-24-tahun-2016", //Keppres 24/2016, Pancasila Day since 2017
                "https://setkab.go.id/berlaku-mulai-2017-presiden-jokowi-tetapkan-1-juni-sebagai-hari-libur-nasional/", //2017
                "https://peraturan.bpk.go.id/Details/276688/keppres-no-8-tahun-2024", //Keppres 8/2024, Easter Sunday, new nomenclature
                "https://setkab.go.id/inilah-isi-keppres-nomor-8-tahun-2024-tentang-hari-hari-libur/", //2024
                "https://papua.go.id/view-detail-berita-717/index.html", //2007
                "https://esdm.go.id/id/media-center/pengumuman/hari-libur-cuti-bersama-tahun-2008", //2008
                "https://www.djkn.kemenkeu.go.id/berita/baca/2201/Libur-Nasional-dan-Cuti-Bersama-2009.html", //2009
                "https://kemenag.go.id/nasional/skb-3-menteri-ditandatangani-tentang-hari-libur-nasional-cuti-bersama-2010-dikurangi-qxyh4w", //2010
                "https://kemenag.go.id/nasional/pemerintah-tetapkan-libur-nasional-dan-cuti-bersama-2011-q5on3d", //2011
                "https://kemenag.go.id/nasional/skb-3-menteri-tentang-hari-libur-nasional-dan-cuti-bersama-2012-ditandatangani-72z93v", //2012
                "https://www.ojk.go.id/en/berita-dan-kegiatan/info-terkini/Pages/decision-on-ojks-2014-national-holidays-and-joint-leave.aspx", //2014
                "https://jdih.kemnaker.go.id/peraturan/detail/532", //2015
                "https://jdih.kemnaker.go.id/peraturan/detail/549", //2015 amendment
                "https://jdih.kemnaker.go.id/peraturan/detail/619", //2016
                "https://jdih.kemnaker.go.id/peraturan/detail/1360", //2017 amendment
                "https://jdih.kemnaker.go.id/peraturan/detail/1545", //2018 amendment
                "https://jdih.kemnaker.go.id/peraturan/detail/1570", //2019
                "https://jdih.kemnaker.go.id/peraturan/detail/1702", //2020 amendment
                "https://jdih.kemnaker.go.id/peraturan/detail/1843", //2021 amendment
                "https://jdih.kemnaker.go.id/peraturan/detail/2200", //2022 amendment
                "https://kemenkopmk.go.id/sites/default/files/pengumuman/2022-10/SKB%20LibNas%20dan%20CuBer%202023_0.pdf", //2023
                "https://jdih.kemnaker.go.id/peraturan/detail/2329", //2023 amendment
                "https://jdih.kemnaker.go.id/peraturan/detail/2460", //2024 amendment
                "https://setkab.go.id/pemerintah-tetapkan-hari-libur-nasional-dan-cuti-bersama-tahun-2025/", //2025
                "https://setneg.go.id/baca/index/inilah_skb_3_menteri_libur_nasional_dan_cuti_bersama_2026", //2026
                "https://setneg.go.id/baca/index/inilah_skb_3_menteri_libur_nasional_dan_cuti_bersama_2027", //2027
            ];
        }
    }
}
