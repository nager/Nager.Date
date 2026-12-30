# Country Maintenance Overview

Status: 2026-12-28

This overview lists every country supported by Nager.Date, when it was added, when its holiday provider was last changed
in substance, and whether its data has to be maintained manually year by year.

## Summary

| Maintenance | Countries | Meaning |
|---|---|---|
| **Yes** | 11 | Provider contains year-specific date tables that must be extended every year |
| Verify | 5 | Dates are pre-calculated for future years, but the official dates are confirmed yearly |
| Events | 6 | Elections or special holidays are added individually when they are decreed |
| No | 190 | Holidays are fully rule-based |
| ⚠ | 35 | Known gap: Islamic and/or lunar calendar holidays are not implemented (see `TODO` in the provider) |

Countries where data is already missing:
- **Philippines** – Eid'l Fitr and Eid'l Adha only exist for 2025 (2026 and 2027 missing)
- **Egypt** – Eid al-Adha and Prophet Muhammad's Birthday only until 2026
- **Cayman Islands** – King's Birthday only until 2026
- **Australia** – Friday before the AFL Grand Final (VIC) only until 2026
- **Uzbekistan** – Ramazon Hayit and Qurbon Hayit only until 2026

## Methodology

- **Added**: first commit that introduced the country. For the earliest countries the data still lived in the central
  `DateSystem.cs` / `Data/DataXX.cs` files before dedicated provider classes existed.
- **Last substantive change**: latest commit touching the provider file, ignoring bulk refactorings that changed more
  than 15 providers at once. Linked numbers are the related pull requests in the upstream repository `nager/Nager.Date`.
- **(audit)** Verified against official sources on 2026-11-30, the resulting changes were merged with the linked pull request.
- **¹** No country-specific change since the Version 2 restructuring (March 2024), only bulk refactorings.
- **²** Verified against official sources on 2026-11-30, the resulting changes are not merged yet. The maintenance column
  already reflects the official sources.
- **Maintenance**: derived from the source code (year-specific `switch`/`case` tables), not yet validated against
  official sources.

## Countries

| Country | Code | Added | Last substantive change | Yearly maintenance |
|---|---|---|---|---|
| Aland | AX | 2017-11-27 | 2026-10-19 ([#1170](https://github.com/nager/Nager.Date/pull/1170)) | No |
| Albania | AL | 2018-12-19 | 2024-03-15 ([#613](https://github.com/nager/Nager.Date/pull/613)) | No ⚠ |
| Algeria | DZ | 2026-06-26 | 2026-06-26 ([#1055](https://github.com/nager/Nager.Date/pull/1055)) | No ⚠ |
| Andorra | AD | 2017-10-09 | before 2024-03 ¹ | No |
| Angola | AO | 2018-03-02 | 2026-05-27 ([#995](https://github.com/nager/Nager.Date/pull/995)) | No |
| Anguilla | AI | 2026-06-15 | 2026-07-08 | No |
| Antarctica | AQ | 2024-10-18 | 2026-06-23 | No |
| Antigua And Barbuda | AG | 2026-06-21 | 2026-07-08 | No |
| Argentina | AR | 2017-09-11 | 2025-04-16 ([#788](https://github.com/nager/Nager.Date/pull/788)) | No |
| Armenia | AM | 2024-03-17 | 2024-03-17 ([#616](https://github.com/nager/Nager.Date/pull/616)) | No |
| Aruba | AW | 2026-06-16 | 2026-06-16 ([#1012](https://github.com/nager/Nager.Date/pull/1012)) | No |
| Australia | AU | 2017-05-18 | 2026-07-08 | **Yes** – AFL Grand Final Friday (VIC) only until 2026 → **2027 missing** |
| Austria | AT | 2014-08-15 | 2026-11-24 ([#1217](https://github.com/nager/Nager.Date/pull/1217)) | No |
| Bahamas | BS | 2017-05-18 | before 2024-03 ¹ | No |
| Bahrain | BH | 2026-07-07 | 2026-07-07 ([#1070](https://github.com/nager/Nager.Date/pull/1070)) | No ⚠ |
| Bangladesh | BD | 2026-04-03 | 2026-04-03 ([#952](https://github.com/nager/Nager.Date/pull/952)) | No ⚠ |
| Barbados | BB | 2018-08-06 | before 2024-03 ¹ | No |
| Belarus | BY | 2017-02-27 | before 2024-03 ¹ | No |
| Belgium | BE | 2016-05-14 | 2024-03-13 | No |
| Belize | BZ | 2018-01-22 | 2026-10-20 ([#1172](https://github.com/nager/Nager.Date/pull/1172)) | No |
| Benin | BJ | 2019-01-12 | 2026-10-27 ([#1175](https://github.com/nager/Nager.Date/pull/1175)) | No ⚠ |
| Bermuda | BM | 2026-06-17 | 2026-07-08 | No |
| Bolivia | BO | 2017-03-19 | before 2024-03 ¹ ² | Events – one-off holidays by supreme decree |
| Bosnia And Herzegovina | BA | 2021-08-11 | 2026-06-29 | No |
| Botswana | BW | 2017-03-19 | before 2024-03 ¹ | No |
| Bouvet Island | BV | 2024-10-18 | 2026-06-23 | No |
| Brazil | BR | 2017-03-09 | 2024-08-20 ([#670](https://github.com/nager/Nager.Date/pull/670)) | No |
| British Virgin Islands | VG | 2026-06-20 | 2026-07-08 | No |
| Bulgaria | BG | 2016-12-31 | 2026-07-10 | No |
| Burkina Faso | BF | 2026-07-03 | 2026-07-03 ([#1062](https://github.com/nager/Nager.Date/pull/1062)) | No ⚠ |
| Burundi | BI | 2026-07-13 | 2026-07-13 ([#1097](https://github.com/nager/Nager.Date/pull/1097)) | No ⚠ |
| Cabo Verde | CV | 2026-07-08 | 2026-07-08 ([#1079](https://github.com/nager/Nager.Date/pull/1079)) | No |
| Cambodia | KH | 2026-06-24 | 2026-06-26 ([#1050](https://github.com/nager/Nager.Date/pull/1050)) | Verify – Lunar table until 2049; officially set by annual sub-decree |
| Cameroon | CM | 2026-06-26 | 2026-06-26 ([#1053](https://github.com/nager/Nager.Date/pull/1053)) | No |
| Canada | CA | 2017-01-16 | before 2024-03 ¹ | No |
| Caribbean Netherlands | BQ | 2026-06-21 | 2026-10-14 ([#1169](https://github.com/nager/Nager.Date/pull/1169)) | No |
| Cayman Islands | KY | 2026-06-16 | 2026-10-30 ([#1188](https://github.com/nager/Nager.Date/pull/1188)) | **Yes** – King's Birthday only until 2026 → **2027 missing** |
| Central African Republic | CF | 2026-07-09 | 2026-07-09 ([#1081](https://github.com/nager/Nager.Date/pull/1081)) | No |
| Chad | TD | 2026-07-08 | 2026-07-08 ([#1073](https://github.com/nager/Nager.Date/pull/1073)) | No |
| Chile | CL | 2017-11-05 | 2026-10-27 ([#1176](https://github.com/nager/Nager.Date/pull/1176)) | Verify – Día de los Pueblos Indígenas until 2030; election days individually |
| China | CN | 2017-05-19 | 2026-11-30 ([#1222](https://github.com/nager/Nager.Date/pull/1222)) | No ⚠ |
| Christmas Island | CX | 2026-07-19 | 2026-07-19 ([#1117](https://github.com/nager/Nager.Date/pull/1117)) | No ⚠ |
| Cocos Islands | CC | 2026-07-14 | 2026-10-28 ([#1183](https://github.com/nager/Nager.Date/pull/1183)) | No ⚠ |
| Colombia | CO | 2017-10-09 | 2026-06-08 ([#998](https://github.com/nager/Nager.Date/pull/998)) | No |
| Comoros | KM | 2026-07-08 | 2026-07-08 ([#1076](https://github.com/nager/Nager.Date/pull/1076)) | No ⚠ |
| Cook Islands | CK | 2026-07-21 | 2026-07-21 ([#1120](https://github.com/nager/Nager.Date/pull/1120)) | No |
| Costa Rica | CR | 2017-10-04 | before 2024-03 ¹ | No |
| Croatia | HR | 2017-01-05 | 2024-03-13 | No |
| Cuba | CU | 2017-11-04 | 2024-07-07 ([#659](https://github.com/nager/Nager.Date/pull/659)) | No |
| Curacao | CW | 2026-06-17 | 2026-06-17 ([#1018](https://github.com/nager/Nager.Date/pull/1018)) | No |
| Cyprus | CY | 2017-02-05 | 2024-04-15 ([#638](https://github.com/nager/Nager.Date/pull/638)) | No |
| Czech Republic | CZ | 2017-01-04 | before 2024-03 ¹ | No |
| Democratic Republic Of Congo | CD | 2025-05-09 | 2025-05-09 ([#798](https://github.com/nager/Nager.Date/pull/798)) | No |
| Denmark | DK | 2016-12-31 | before 2024-03 ¹ | No |
| Djibouti | DJ | 2026-07-08 | 2026-07-08 ([#1078](https://github.com/nager/Nager.Date/pull/1078)) | No ⚠ |
| Dominica | DM | 2026-06-16 | 2026-11-03 ([#1200](https://github.com/nager/Nager.Date/pull/1200)) | No |
| Dominican Republic | DO | 2017-11-04 | 2026-11-30 ([#1229](https://github.com/nager/Nager.Date/pull/1229)) | No |
| Ecuador | EC | 2017-11-04 | 2026-10-14 ([#1168](https://github.com/nager/Nager.Date/pull/1168)) | No |
| Egypt | EG | 2018-08-06 | 2026-07-27 ([#1121](https://github.com/nager/Nager.Date/pull/1121)) | **Yes** – Eid al-Adha / Mawlid only until 2026 → **2027 missing** |
| El Salvador | SV | 2018-03-07 | 2026-10-27 ([#1178](https://github.com/nager/Nager.Date/pull/1178)) | No |
| Equatorial Guinea | GQ | 2026-07-10 | 2026-07-10 ([#1088](https://github.com/nager/Nager.Date/pull/1088)) | No |
| Eritrea | ER | 2026-07-13 | 2026-07-13 ([#1092](https://github.com/nager/Nager.Date/pull/1092)) | No |
| Estonia | EE | 2017-01-05 | before 2024-03 ¹ | No |
| Eswatini | SZ | 2026-07-13 | 2026-07-13 ([#1091](https://github.com/nager/Nager.Date/pull/1091)) | No |
| Ethiopia | ET | 2026-07-19 | 2026-10-12 ([#1159](https://github.com/nager/Nager.Date/pull/1159)) | No ⚠ |
| Falkland Islands | FK | 2026-06-21 | 2026-06-21 ([#1031](https://github.com/nager/Nager.Date/pull/1031)) | No |
| Faroe Islands | FO | 2018-08-14 | 2026-06-29 | No |
| Finland | FI | 2017-01-04 | 2026-10-19 | No |
| France | FR | 2016-05-14 | 2025-03-16 ([#773](https://github.com/nager/Nager.Date/pull/773)) | No |
| French Guiana | GF | 2026-06-20 | 2026-06-20 ([#1023](https://github.com/nager/Nager.Date/pull/1023)) | No |
| French Polynesia | PF | 2026-07-21 | 2026-07-21 ([#1119](https://github.com/nager/Nager.Date/pull/1119)) | No |
| French Southern And Antarctic Lands | TF | 2024-10-18 | 2026-06-23 | No |
| Gabon | GA | 2018-06-08 | 2026-10-21 ([#1174](https://github.com/nager/Nager.Date/pull/1174)) | No |
| Gambia | GM | 2019-01-12 | 2026-12-07 ([#1230](https://github.com/nager/Nager.Date/pull/1230)) (audit) | No ⚠ |
| Georgia | GE | 2024-03-17 | 2026-10-27 ([#1179](https://github.com/nager/Nager.Date/pull/1179)) | No |
| Germany | DE | 2014-08-15 | 2026-09-28 ([#1152](https://github.com/nager/Nager.Date/pull/1152)) | No |
| Ghana | GH | 2025-11-12 | 2025-11-12 ([#900](https://github.com/nager/Nager.Date/pull/900)) | No |
| Gibraltar | GI | 2021-02-08 | 2026-11-02 ([#1197](https://github.com/nager/Nager.Date/pull/1197)) | No |
| Greece | GR | 2017-01-14 | 2024-04-28 ([#642](https://github.com/nager/Nager.Date/pull/642)) | No |
| Greenland | GL | 2017-02-28 | 2026-12-11 ([#1236](https://github.com/nager/Nager.Date/pull/1236)) | No |
| Grenada | GD | 2018-08-06 | 2026-11-02 ([#1198](https://github.com/nager/Nager.Date/pull/1198)) | No |
| Guadeloupe | GP | 2026-06-16 | 2026-06-16 ([#1010](https://github.com/nager/Nager.Date/pull/1010)) | No |
| Guatemala | GT | 2017-05-14 | before 2024-03 ¹ ² | No |
| Guernsey | GG | 2021-02-08 | 2026-10-14 ([#1167](https://github.com/nager/Nager.Date/pull/1167)) | No |
| Guinea | GN | 2026-07-06 | 2026-07-06 ([#1069](https://github.com/nager/Nager.Date/pull/1069)) | No ⚠ |
| Guinea Bissau | GW | 2026-07-08 | 2026-07-08 ([#1072](https://github.com/nager/Nager.Date/pull/1072)) | No ⚠ |
| Guyana | GY | 2017-11-19 | before 2024-03 ¹ | No |
| Haiti | HT | 2017-11-06 | 2026-12-11 ([#1237](https://github.com/nager/Nager.Date/pull/1237)) (audit) | No |
| Heard Island And Mc Donald Islands | HM | 2024-10-18 | 2026-06-23 | No |
| Honduras | HN | 2017-03-26 | 2026-12-11 ([#1238](https://github.com/nager/Nager.Date/pull/1238)) (audit) | No |
| Hong Kong | HK | 2024-03-13 | 2026-12-28 ([#1252](https://github.com/nager/Nager.Date/pull/1252)) | No |
| Hungary | HU | 2017-01-14 | 2026-11-30 ([#1203](https://github.com/nager/Nager.Date/pull/1203)) | No |
| Iceland | IS | 2017-03-26 | before 2024-03 ¹ | No |
| Indonesia | ID | 2019-01-05 | 2026-12-07 ([#1231](https://github.com/nager/Nager.Date/pull/1231)) (audit) | **Yes** – Islamic, Saka and Buddhist holidays set by annual joint ministerial decree (SKB), until 2027 |
| Iraq | IQ | 2026-07-14 | 2026-07-14 ([#1100](https://github.com/nager/Nager.Date/pull/1100)) | No ⚠ |
| Ireland | IE | 2017-01-04 | before 2024-03 ¹ | No |
| Isle Of Man | IM | 2017-10-09 | before 2024-03 ¹ | No |
| Italy | IT | 2016-04-18 | 2026-06-22 ([#1034](https://github.com/nager/Nager.Date/pull/1034)) | No |
| Ivory Coast | CI | 2026-07-06 | 2026-07-06 ([#1068](https://github.com/nager/Nager.Date/pull/1068)) | No ⚠ |
| Jamaica | JM | 2017-11-04 | 2026-11-30 ([#1228](https://github.com/nager/Nager.Date/pull/1228)) | No |
| Japan | JP | 2018-03-05 | 2026-04-22 ([#965](https://github.com/nager/Nager.Date/pull/965)) | Verify – Equinoxes calculated until 2099, officially announced yearly |
| Jersey | JE | 2017-10-09 | 2025-03-05 ([#772](https://github.com/nager/Nager.Date/pull/772)) | No |
| Kazakhstan | KZ | 2024-03-17 | 2024-03-19 | No ⚠ |
| Kenya | KE | 2025-10-15 | 2025-10-15 ([#893](https://github.com/nager/Nager.Date/pull/893)) | No |
| Kiribati | KI | 2026-07-13 | 2026-07-13 | No |
| Latvia | LV | 2017-01-05 | 2026-07-13 ([#1090](https://github.com/nager/Nager.Date/pull/1090)) | Events – Song and Dance Festival day (until 2028) |
| Lesotho | LS | 2018-09-08 | 2026-12-07 ([#1232](https://github.com/nager/Nager.Date/pull/1232)) (audit) | Events – one-off holidays appointed by legal notice |
| Liberia | LR | 2026-07-06 | 2026-07-06 ([#1066](https://github.com/nager/Nager.Date/pull/1066)) | No |
| Libya | LY | 2026-07-08 | 2026-07-08 ([#1074](https://github.com/nager/Nager.Date/pull/1074)) | No |
| Liechtenstein | LI | 2014-08-15 | 2024-03-19 | No |
| Lithuania | LT | 2017-02-05 | before 2024-03 ¹ | No |
| Luxembourg | LU | 2017-01-08 | 2025-05-28 ([#810](https://github.com/nager/Nager.Date/pull/810)) | No |
| Macedonia | MK | 2018-06-08 | before 2024-03 ¹ | No |
| Madagascar | MG | 2017-03-04 | before 2024-03 ¹ ² | **Yes** – annual government decree lists holidays and one-off days off; Eid dates not set since 2020 |
| Malawi | MW | 2026-06-29 | 2026-07-08 | No ⚠ |
| Mali | ML | 2026-07-03 | 2026-07-03 ([#1056](https://github.com/nager/Nager.Date/pull/1056)) | No ⚠ |
| Malta | MT | 2016-12-31 | 2026-05-25 ([#990](https://github.com/nager/Nager.Date/pull/990)) | No |
| Marshall Islands | MH | 2026-07-14 | 2026-07-14 ([#1108](https://github.com/nager/Nager.Date/pull/1108)) | No |
| Martinique | MQ | 2026-06-16 | 2026-06-16 ([#1011](https://github.com/nager/Nager.Date/pull/1011)) | No |
| Mauritania | MR | 2026-07-06 | 2026-07-06 ([#1064](https://github.com/nager/Nager.Date/pull/1064)) | No ⚠ |
| Mexico | MX | 2018-01-02 | 2024-04-12 ([#633](https://github.com/nager/Nager.Date/pull/633)) | No |
| Micronesia | FM | 2026-07-28 | 2026-07-28 ([#1125](https://github.com/nager/Nager.Date/pull/1125)) | No |
| Moldova | MD | 2018-08-06 | before 2024-03 ¹ ² | No |
| Monaco | MC | 2017-10-09 | 2026-06-29 | No |
| Mongolia | MN | 2019-01-05 | 2026-10-29 ([#1184](https://github.com/nager/Nager.Date/pull/1184)) | **Yes** – Tsagaan Sar etc. until 2027 (provisional) |
| Montenegro | ME | 2021-02-21 | before 2024-03 ¹ | No |
| Montserrat | MS | 2021-02-08 | 2026-11-02 ([#1192](https://github.com/nager/Nager.Date/pull/1192)) | No |
| Morocco | MA | 2018-04-23 | 2026-10-09 ([#1155](https://github.com/nager/Nager.Date/pull/1155)) | No ⚠ |
| Mozambique | MZ | 2018-03-02 | before 2024-03 ¹ | No |
| Namibia | NA | 2017-03-23 | 2025-08-20 ([#845](https://github.com/nager/Nager.Date/pull/845)) | No |
| Nauru | NR | 2026-07-13 | 2026-07-13 ([#1099](https://github.com/nager/Nager.Date/pull/1099)) | No |
| Netherlands | NL | 2016-05-14 | 2025-04-16 ([#787](https://github.com/nager/Nager.Date/pull/787)) | No |
| New Caledonia | NC | 2026-07-14 | 2026-07-14 ([#1102](https://github.com/nager/Nager.Date/pull/1102)) | No |
| New Zealand | NZ | 2017-03-04 | 2025-09-12 ([#863](https://github.com/nager/Nager.Date/pull/863)) | Verify – Matariki table until 2052 |
| Nicaragua | NI | 2017-12-30 | 2026-10-27 ([#1177](https://github.com/nager/Nager.Date/pull/1177)) | No |
| Niger | NE | 2019-01-12 | before 2024-03 ¹ | No ⚠ |
| Nigeria | NG | 2021-05-04 | 2026-10-13 ([#1161](https://github.com/nager/Nager.Date/pull/1161)) | No ⚠ |
| Niue | NU | 2026-06-23 | 2026-06-23 ([#1042](https://github.com/nager/Nager.Date/pull/1042)) | No |
| Norfolk Island | NF | 2026-07-20 | 2026-07-20 ([#1118](https://github.com/nager/Nager.Date/pull/1118)) | No |
| Northern Mariana Islands | MP | 2026-07-28 | 2026-10-13 ([#1164](https://github.com/nager/Nager.Date/pull/1164)) | No |
| Norway | NO | 2017-02-23 | 2026-09-24 ([#1150](https://github.com/nager/Nager.Date/pull/1150)) | No |
| Palau | PW | 2026-06-23 | 2026-06-23 ([#1041](https://github.com/nager/Nager.Date/pull/1041)) | No |
| Panama | PA | 2017-09-17 | 2026-10-21 ([#1173](https://github.com/nager/Nager.Date/pull/1173)) | No |
| Papua New Guinea | PG | 2021-02-03 | 2026-10-30 ([#1189](https://github.com/nager/Nager.Date/pull/1189)) | No |
| Paraguay | PY | 2017-03-26 | before 2024-03 ¹ ² | **Yes** – movable holidays shifted by annual decree; additional holidays by decree |
| Peru | PE | 2017-03-09 | 2026-10-19 ([#1171](https://github.com/nager/Nager.Date/pull/1171)) | No |
| Philippines | PH | 2025-02-07 | 2026-11-30 ([#1222](https://github.com/nager/Nager.Date/pull/1222)) | **Yes** – Islamic holidays only for 2025 → **2026/2027 missing** |
| Pitcairn Islands | PN | 2026-06-24 | 2026-06-24 ([#1046](https://github.com/nager/Nager.Date/pull/1046)) | No |
| Poland | PL | 2016-12-29 | 2026-05-26 ([#993](https://github.com/nager/Nager.Date/pull/993)) | No |
| Portugal | PT | 2016-12-29 | before 2024-03 ¹ | No |
| Puerto Rico | PR | 2017-10-03 | 2024-11-05 ([#712](https://github.com/nager/Nager.Date/pull/712)) | No |
| Republic Of Congo | CG | 2025-05-09 | 2025-05-09 ([#797](https://github.com/nager/Nager.Date/pull/797)) | No |
| Romania | RO | 2017-01-04 | 2026-09-24 ([#1140](https://github.com/nager/Nager.Date/pull/1140)) | No |
| Russia | RU | 2017-02-28 | 2024-03-19 | No |
| Rwanda | RW | 2026-07-08 | 2026-07-08 ([#1077](https://github.com/nager/Nager.Date/pull/1077)) | No ⚠ |
| Saint Barthelemy | BL | 2026-06-17 | 2026-06-17 ([#1019](https://github.com/nager/Nager.Date/pull/1019)) | No |
| Saint Helena Ascension Tristan Da Cunha | SH | 2026-07-14 | 2026-07-14 ([#1104](https://github.com/nager/Nager.Date/pull/1104)) | No |
| Saint Kitts And Nevis | KN | 2026-06-22 | 2026-06-22 ([#1032](https://github.com/nager/Nager.Date/pull/1032)) | No |
| Saint Lucia | LC | 2026-06-15 | 2026-06-15 ([#1009](https://github.com/nager/Nager.Date/pull/1009)) | No |
| Saint Martin | MF | 2026-06-18 | 2026-06-18 ([#1021](https://github.com/nager/Nager.Date/pull/1021)) | No |
| Saint Pierre And Miquelon | PM | 2026-06-22 | 2026-06-22 ([#1036](https://github.com/nager/Nager.Date/pull/1036)) | No |
| Saint Vincent And The Grenadines | VC | 2026-06-20 | 2026-12-28 ([#1253](https://github.com/nager/Nager.Date/pull/1253)) | Events – proclaimed public holidays (S.R. & O.) |
| Samoa | WS | 2026-06-23 | 2026-06-23 ([#1040](https://github.com/nager/Nager.Date/pull/1040)) | No |
| San Marino | SM | 2018-08-06 | before 2024-03 ¹ | No |
| Sao Tome And Principe | ST | 2026-07-13 | 2026-07-13 ([#1093](https://github.com/nager/Nager.Date/pull/1093)) | No |
| Senegal | SN | 2026-07-07 | 2026-07-07 ([#1071](https://github.com/nager/Nager.Date/pull/1071)) | No ⚠ |
| Serbia | RS | 2018-08-06 | before 2024-03 ¹ | No |
| Seychelles | SC | 2026-01-16 | 2026-01-16 ([#925](https://github.com/nager/Nager.Date/pull/925)) | No |
| Sierra Leone | SL | 2026-07-06 | 2026-07-06 ([#1065](https://github.com/nager/Nager.Date/pull/1065)) | No ⚠ |
| Singapore | SG | 2021-08-15 | 2026-06-29 ([#1057](https://github.com/nager/Nager.Date/pull/1057)) | **Yes** – Hari Raya, Vesak, Deepavali until 2027 |
| Sint Maarten | SX | 2026-06-18 | 2026-10-13 ([#1166](https://github.com/nager/Nager.Date/pull/1166)) | No |
| Slovakia | SK | 2017-02-04 | 2025-10-13 ([#886](https://github.com/nager/Nager.Date/pull/886)) | No |
| Slovenia | SI | 2017-01-08 | 2025-04-15 ([#783](https://github.com/nager/Nager.Date/pull/783)) | No |
| Solomon Islands | SB | 2026-07-16 | 2026-07-16 ([#1114](https://github.com/nager/Nager.Date/pull/1114)) | No |
| Somalia | SO | 2026-07-09 | 2026-07-09 ([#1080](https://github.com/nager/Nager.Date/pull/1080)) | No |
| South Africa | ZA | 2017-03-04 | 2026-09-14 ([#1142](https://github.com/nager/Nager.Date/pull/1142)) | Events – Election days |
| South Georgia | GS | 2024-10-18 | 2026-06-23 | No |
| South Korea | KR | 2021-02-01 | 2026-11-30 ([#1227](https://github.com/nager/Nager.Date/pull/1227)) | Events – Elections / temporary public holidays |
| South Sudan | SS | 2026-07-10 | 2026-07-10 ([#1087](https://github.com/nager/Nager.Date/pull/1087)) | No |
| Spain | ES | 2016-04-17 | 2026-11-30 ([#1225](https://github.com/nager/Nager.Date/pull/1225)) | **Yes** – Regional substitute days via BOE (2027 maintained) |
| Sudan | SD | 2026-07-14 | 2026-07-14 ([#1107](https://github.com/nager/Nager.Date/pull/1107)) | No ⚠ |
| Suriname | SR | 2017-11-19 | 2026-10-13 ([#1162](https://github.com/nager/Nager.Date/pull/1162)) | No |
| Svalbard And Jan Mayen | SJ | 2018-08-08 | before 2024-03 ¹ | No |
| Sweden | SE | 2017-01-05 | 2026-12-11 ([#1235](https://github.com/nager/Nager.Date/pull/1235)) | No |
| Switzerland | CH | 2014-08-15 | 2024-12-09 ([#732](https://github.com/nager/Nager.Date/pull/732)) | No |
| Syria | SY | 2026-07-15 | 2026-07-15 ([#1109](https://github.com/nager/Nager.Date/pull/1109)) | No ⚠ |
| Taiwan | TW | 2026-12-30 | 2026-12-30 ([#1218](https://github.com/nager/Nager.Date/pull/1218)) | No |
| Tanzania | TZ | 2026-07-10 | 2026-07-10 ([#1086](https://github.com/nager/Nager.Date/pull/1086)) | No |
| Togo | TG | 2026-07-03 | 2026-07-03 ([#1063](https://github.com/nager/Nager.Date/pull/1063)) | No ⚠ |
| Tokelau | TK | 2026-07-16 | 2026-07-16 ([#1113](https://github.com/nager/Nager.Date/pull/1113)) | No |
| Tonga | TO | 2026-07-14 | 2026-10-12 ([#1160](https://github.com/nager/Nager.Date/pull/1160)) | No |
| Trinidad And Tobago | TT | 2026-06-23 | 2026-06-23 ([#1038](https://github.com/nager/Nager.Date/pull/1038)) | No |
| Tuerkiye | TR | 2017-05-07 | 2026-07-27 ([#1124](https://github.com/nager/Nager.Date/pull/1124)) | Verify – Hijri offsets until 2030, unverified from 2027 |
| Tunisia | TN | 2018-08-06 | 2025-04-15 ([#779](https://github.com/nager/Nager.Date/pull/779)) | No ⚠ |
| Turks And Caicos Islands | TC | 2026-06-20 | 2026-06-20 ([#1027](https://github.com/nager/Nager.Date/pull/1027)) | No |
| Tuvalu | TV | 2026-06-24 | 2026-06-24 ([#1045](https://github.com/nager/Nager.Date/pull/1045)) | No |
| Uganda | UG | 2026-03-09 | 2026-06-29 | No ⚠ |
| Ukraine | UA | 2018-08-08 | 2024-09-17 | No |
| United Kingdom | GB | 2017-01-04 | 2026-02-09 ([#937](https://github.com/nager/Nager.Date/pull/937)) | No |
| United States | US | 2017-01-12 | 2026-04-28 | No |
| United States Minor Outlying Islands | UM | 2026-06-17 | 2026-06-17 ([#1016](https://github.com/nager/Nager.Date/pull/1016)) | No |
| United States Virgin Islands | VI | 2026-06-26 | 2026-06-26 ([#1051](https://github.com/nager/Nager.Date/pull/1051)) | No |
| Uruguay | UY | 2017-08-28 | before 2024-03 ¹ | No |
| Uzbekistan | UZ | 2026-12-09 | 2026-12-09 ([#1233](https://github.com/nager/Nager.Date/pull/1233)) | **Yes** – Ramazon Hayit / Qurbon Hayit by presidential resolution only until 2026 → **2027 missing** |
| Vanuatu | VU | 2026-07-15 | 2026-07-15 ([#1110](https://github.com/nager/Nager.Date/pull/1110)) | No |
| Vatican City | VA | 2018-08-06 | 2026-06-29 | No |
| Venezuela | VE | 2017-09-30 | 2024-10-12 ([#706](https://github.com/nager/Nager.Date/pull/706)) | No |
| Vietnam | VN | 2019-01-05 | before 2024-03 ¹ | No ⚠ |
| Wallis And Futuna | WF | 2026-07-15 | 2026-07-15 | No |
| Yemen | YE | 2026-07-14 | 2026-07-14 ([#1105](https://github.com/nager/Nager.Date/pull/1105)) | No ⚠ |
| Zambia | ZM | 2026-06-26 | 2026-06-26 ([#1054](https://github.com/nager/Nager.Date/pull/1054)) | No |
| Zimbabwe | ZW | 2019-08-04 | before 2024-03 ¹ | No |
