# Union Pacific Corridor, 1865–1870: Historical Reference Data for Game Economy

Compiled 2026-12-02. Every value has a source URL and a confidence level. Values marked **UNKNOWN** were not found. Values marked **ESTIMATE** are not sourced. Each one says how it was derived, and it should be replaced if a sourced value turns up.

## Method and caveats

- **Network limits:** This session could not fetch pages directly. Fetches to `en.wikipedia.org` and `utahrails.net` failed, so further fetching was stopped. Every value below comes from web-search result snippets of the cited pages. The snippets quote or paraphrase those pages, but the full pages were not read. Confidence levels have been lowered to reflect this. Before shipping, re-check the "high" items against the cited page.
- **Mileage bases differ:**
  - 1869–1880s "miles from Omaha" figures (Crofutt guides, UP station lists) come from the original line.
  - 20th-century UP timetable mileposts are smaller in Wyoming and Utah because the line was later relocated. For a game set in 1865–70, use the original-line figures.
- **Date conflicts:** Sources often disagree by a few days, for example on the day "end of track reached X" versus "first train ran to X". Where they conflict, both dates are given.
- **Coordinates:** Lat/lon values come from the model's general geographic knowledge of modern town and site centers. They were **not** verified in this session and are rounded to 0.01°. Confidence is medium. Check them against USGS GNIS before use.

Row format: **value | unit | date/period | source URL | confidence | note**

---

## 0. SUMMARY TABLE (most important numbers)

### 0.1 Railroad arrival dates and mileposts (Union Pacific, westbound from Omaha)

| Point | Track arrives | Miles from Omaha (original line) | Conf. | Main source |
|---|---|---|---|---|
| Omaha (first rail) | 1865-07-10 | 0 | high | https://www.lindahall.org/experience/digital-exhibitions/the-transcontinental-railroad/interactive-timeline/ |
| End of 1865 | 1865-12-31 | ~40 miles laid | medium | https://www.legendsofamerica.com/rr-progress/ |
| Fort Kearny area (Kearney) | 1866 (summer; the railroad passed the fort area "in 1866") | ESTIMATE ~191 | date medium / mile low | https://history.nebraska.gov/marker-monday-kearney-fort-kearny/ |
| 100th Meridian | 1866-10-05 (247 mi completed) | 247 | medium | https://www.legendsofamerica.com/rr-progress/ |
| North Platte | late 1866. One chronology gives 1866-12-03; the bridge was finished in Dec 1866. Terminus from fall 1866 to Jun 1867 | ESTIMATE ~291 (1948 milepost was 284.1) | medium | https://utahrails.net/up/up-timeline-1864-1880.html ; https://www.legendsofamerica.com/?p=26432 |
| End of 1866 | 1866-12-31 | 305 miles completed | medium | https://www.legendsofamerica.com/rr-progress/ |
| Julesburg (3rd town, north side of S. Platte) | June 1867 (1867-06-23 or 06-24) | ESTIMATE ~377 | date medium / mile low | https://www.up.com/goldenspike/community/julesburg-co.html ; https://sedgwickcounty.colorado.gov/historical-facts |
| Sidney | Aug 1867 | 414 | medium | https://www.legendsofamerica.com/rr-progress/ |
| Cheyenne | 1867-11-13 (first locomotive 11-14 per a WY marker) | 516 | high | https://www.legendsofamerica.com/rr-progress/ ; https://cdrhsites.unl.edu/westward_through_nebraska/CG1871w.html ; https://www.hmdb.org/m.asp?m=47178 |
| Sherman Summit (8,242–8,247 ft) | by 1868-04-15 | ESTIMATE ~549 | date medium / mile low | https://www.lindahall.org/experience/digital-exhibitions/the-transcontinental-railroad/interactive-timeline/ |
| Laramie | rails 1868-05-04; first regular train 1868-05-10 ("573 miles completed May 9th 1868") | 573 | medium-high | https://www.legendsofamerica.com/?p=26432 ; https://www.wyohistory.org/encyclopedia/brief-history-laramie-wyoming |
| Benton / Rawlins area | Benton existed Jul–Sep 1868. Rawlins exact date UNKNOWN (summer 1868) | ESTIMATE ~709 (1968 milepost 682.8) | low | https://carboncountymuseum.org/the-union-pacific-railroad |
| Green River | autumn 1868, exact date UNKNOWN | ESTIMATE ~845 (1968 milepost 817.0) | low | https://utahrails.net/up/up-chronology-howard.html |
| End of 1868 | 1868-12-31 | 745 miles completed (see note) | low | https://www.legendsofamerica.com/?p=26432 |
| Evanston | 1868-12-04 (utahrails) or 1868-12-16 (wyohistory) | 955–959 | medium | https://wyohistory.org/dates/december-16-1868-0 ; https://digital.lib.ku.edu/islandora/object/ku-kansascollection%3A510/datastream/OCR/download |
| Utah line | end of Dec 1868 | — | medium | https://utahrails.net/up/up-chronology-howard.html |
| Echo City | 1869-01-15 | ESTIMATE ~991 | date medium / mile low | https://utahrails.net/up/up-chronology-howard.html |
| Ogden | 1869-03-08 per most sources (also given as 03-03 and 03-07) | 1,032 (another source: 1,033) | high (mile) / medium (day) | https://utahrails.net/ogden/ogden-up-history.php ; https://www.up.com/cs/groups/public/documents/up_pdf_nativedocs/pdf_eot_historical_up_maps.pdf |
| Promontory Summit | UP track complete 1869-04-28 ("1086 miles"). Golden Spike 1869-05-10 | 1,086 (ASCE: ~1,085) | high | https://www.legendsofamerica.com/rr-progress/ ; https://www.asce.org/about-civil-engineering/history-and-heritage/historic-landmarks/union-pacific-railroad |

Note on the "745 miles by 1868-12-31" figure: it conflicts with Evanston (~955) being reached in Dec 1868. The 745 figure is probably a different count, such as miles accepted by government commissioners. **Use the station mileposts, not 745.**

### 0.2 Key connecting railroads

| Event | Date | Conf. | Source |
|---|---|---|---|
| Chicago & North Western reaches Council Bluffs | Jan 1867 (17th or 22nd) | high (month) | https://pubs.lib.uiowa.edu/palimpsest/article/25221/galley/133590/view/ ; https://forum.trains.com/t/1869-transcon-east-of-council-bluffs-iowa/207754 |
| Missouri River rail bridge Council Bluffs–Omaha opens (before this, ferry, or a winter ice/temporary trestle in 1867–68) | 1872-03-27 | high | https://wikipedia.com/wiki/Union_Pacific_Missouri_River_Bridge ; https://pubs.lib.uiowa.edu/palimpsest/article/21718/galley/130117/download |
| Utah Central (Ogden–Salt Lake City) complete | 1870-01-10 | high | https://historytogo.utah.gov/railroads-utah ; https://utahrails.net/reeder/reeder-chap3.html |
| Denver Pacific (Cheyenne–Denver) first train into Denver | 1870-06-24 (completion given variously as Jun 13, 24 or 26) | high (month) | https://utahrails.net/up/denver-pacific.php |
| Kansas Pacific rails meet at Comanche Crossing (Strasburg CO) | 1870-08-15. Kansas City–Denver service from 1870-09-01 | high | https://utahrails.net/up/kansas-pacific.php |

### 0.3 Key distances

| Leg | Miles | Conf. | Source |
|---|---|---|---|
| Omaha–Fort Kearny (stage/road) | 197 (stage ~40 hours) | medium | https://collections.lib.utah.edu/details?id=308838 |
| Atchison–Fort Kearny (Overland stage) | 253 | high | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0063.htm |
| Atchison–Julesburg (Overland stage) | 456 | medium-high | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0210.htm |
| Fort Kearny–Julesburg | ~203 (derived: 456 − 253) | medium | derived from the two rows above |
| Julesburg–Denver (stage "Denver division") | ~200 | medium | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0210.htm |
| Atchison–Denver via Platte | ~653 (derived: Smoky Hill 592 + 61 saving) | medium | https://ksgenweb-org.usgenwebsites.org/archives/1912/b/butterfields_overland_desp.html |
| Atchison–Denver via Smoky Hill (BOD) | 592 (survey telegram Aug 1865: Leavenworth–Denver 585) | medium-high | same + https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0390.htm |
| Denver–Cheyenne (Denver Pacific rail) | 106 (106.09) | high | https://utahrails.net/up/denver-pacific.php |
| Cheyenne–Fort Laramie (stage road) | 88 (88.28) | high | https://www.hmdb.org/m.asp?m=95310 ; https://www.wyomingtalesandtrails.com/deadwooda.html |
| Fort Bridger–Salt Lake City | 116 (1847 Mormon route). 19th-c. travelled road: 124 | medium-high | https://www.deseret.com/2008/7/22/20265093/mormon-trail-facts/ ; https://collections.lib.utah.edu/details?id=383919 |
| Salt Lake City–Ogden (Utah Central rail) | 36.34 (often rounded to ~37–40) | high | https://utahrails.net/reeder/reeder-chap3.html |
| Julesburg–Fort Laramie | UNKNOWN. ESTIMATE ~150–170 | low | see §3 |
| Cheyenne/Laramie–Fort Bridger (Overland Trail) | UNKNOWN. ESTIMATE ~250–300 | low | see §3 |

### 0.4 Key transport rates

| Item | Value | Conf. | Source |
|---|---|---|---|
| Wagon freight Atchison→Denver, summer (mule teams) | 12–16 ¢/lb (= $12–16 per 100 lb) | medium | https://ksgenweb-org.usgenwebsites.org/archives/1912/f/freighting_overland.html |
| Same, winter | up to 25 ¢/lb | medium | same |
| Freight during 1864–65 Indian "embargo" | rose from 9 ¢ to 25 ¢/lb | medium | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0308.htm |
| Derived rate per 100 lb per 100 miles (Atchison–Denver ~620 mi) | ~$1.9–2.6 normal; ~$4 at crisis peak | derived | arithmetic on the rows above |
| Ox train speed (loaded) | 12–15 mi/day (≈20 empty) | medium | https://www.legendsofamerica.com/we-prairieschooner/ |
| Mule train speed | ~20 mi/day | low-medium | https://truewestmagazine.com/?p=42734 |
| Freight wagon load | ~3 tons (6,000 lb). 1858 average ~5,300 lb | medium | https://utahrails.net/freight-wagons.html |
| Stage fare Atchison–Denver | $75 (to 1863), $175 (Apr 1866) | high | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0048.htm |
| Stage fare Atchison–Salt Lake | $150 (to 1863), $250 (Apr 1866) | high | same |
| UP first-class fare Omaha–Ogden | $77.40 (~1869–71) | medium | https://utahrails.net/pass/pass-early-1869-1870.php |
| UP second-class fare Omaha–Ogden | $62.00 (June 1870) | medium | https://www.streamlinerschedules.com/concourse/track8/overland186906.html |
| UP average freight rate 1870 | "4.26" per ton-mile, almost certainly **cents** (CP 5.95) | medium | https://web.stanford.edu/group/spatialhistory/railroaded/footnotes/themes/technology_page=5.html |

---

## 1. RAILROAD TIMELINE (detail)

### 1.1 Union Pacific

| Item | Value | Unit | Date/period | Source URL | Conf. | Note |
|---|---|---|---|---|---|---|
| First rail laid, Omaha | — | date | 1865-07-10 | https://www.lindahall.org/experience/digital-exhibitions/the-transcontinental-railroad/interactive-timeline/ | high | Ground was broken in Dec 1863. The delay was caused by financing problems. |
| First 10 miles open | 10 | miles | ~1865-09-22 | https://utahrails.net/up/up-timeline-1864-1880.html | medium | Reported in a newspaper item. |
| Track laid in 1865 | 40 | miles | 1865 | https://www.legendsofamerica.com/rr-progress/ | medium | |
| Track laid in 1866 | 265 (NPS); ~240 (another source) | miles | 1866 | https://www.nps.gov/parkhistory/online_books/hh/40/hh40l.htm | medium | Sources disagree. |
| Track laid in 1867 | 245 | miles | 1867 | https://www.nps.gov/parkhistory/online_books/hh/40/hh40l.htm | medium | |
| Track laid in 1868 | 350 | miles | 1868 | https://www.nps.gov/parkhistory/online_books/hh/40/hh40l.htm | medium | NPS annual totals. They do not reconcile with the station mileposts. |
| 100th Meridian | 247 | mi from Omaha | 1866-10-05 | https://www.legendsofamerica.com/rr-progress/ | medium | Famous excursion of Oct 1866. |
| North Platte bridge (2,600 ft) | — | — | Dec 1866 | https://www.wikiwand.com/en/History_of_the_Union_Pacific_Railroad | medium | North Platte was the winter terminus 1866–67. About 2,000 workers and camp followers wintered there (True West). |
| Julesburg | — | — | 1867-06-23/24 | https://www.up.com/goldenspike/community/julesburg-co.html | medium | The town moved to the railroad. It was the notorious Hell-on-Wheels town of summer 1867. |
| Sidney | 414 | mi | Aug 1867 | https://www.legendsofamerica.com/rr-progress/ | medium | The source mislabels it "Sidney, Wyoming". Sidney is in Nebraska. |
| Cheyenne | 516 | mi | 1867-11-13 | https://www.legendsofamerica.com/rr-progress/ | high | The town was platted 1867-07-05, before the rails arrived. |
| Sherman Summit | 8,242–8,247 | ft elevation | by 1868-04-15 | https://www.lindahall.org/experience/digital-exhibitions/the-transcontinental-railroad/interactive-timeline/ | medium | Dale Creek trestle completed April 1868. |
| Laramie | 573 | mi | rails 1868-05-04; first train 1868-05-10 | https://www.legendsofamerica.com/?p=26432 | medium-high | |
| Benton (temporary railhead near later Rawlins/Fort Steele) | — | — | Jul–Sep 1868 | https://carboncountymuseum.org/the-union-pacific-railroad | medium | Population about 3,000 within two weeks. |
| Evanston | 955–959 | mi | 1868-12-04 or 12-16 | https://wyohistory.org/dates/december-16-1868-0 | medium | |
| Echo City | — | — | 1869-01-15 | https://utahrails.net/up/up-chronology-howard.html | medium | Reached via Echo Canyon. |
| Ogden | 1,032 | mi | 1869-03-08 (variants 03-03, 03-07) | https://utahrails.net/ogden/ogden-up-history.php | medium-high | |
| Promontory chosen as meeting point | — | — | 1869-04-09/10 | https://utahrails.net/up/up-chronology-howard.html | high | Agreed by Huntington, Durant and Dodge. Approved by Congress Apr 10. |
| UP at Promontory | 1,086 | mi | 1869-04-28 | https://www.legendsofamerica.com/rr-progress/ | high | ASCE gives ~1,085. |
| Golden Spike | — | — | 1869-05-10 | https://www.pbs.org/wgbh/americanexperience/features/tcrr-timeline/ | high | |

Unsourced mileposts. These are ESTIMATES from the model's memory of Crofutt-era station tables, not verified, low confidence: Kearney ~191, North Platte ~291, Julesburg ~377, Sherman ~549, Rawlins ~709, Green River ~845, Echo ~991. They fit the anchors that were verified (Sidney 414, Cheyenne 516, Laramie 573, Ogden 1,032, Promontory 1,086). **Check them against Crofutt's 1869/1872 guide.** That guide is online at https://data.nbmg.unr.edu/public/Geothermal/GreyLiterature/Crofutt_TouristsGuide_1872.pdf and https://cdrhsites.unl.edu/westward_through_nebraska/CG1871w.html.

### 1.2 Central Pacific

| Item | Value | Unit | Date | Source URL | Conf. | Note |
|---|---|---|---|---|---|---|
| Groundbreaking, Sacramento | — | — | 1863-01-08 | https://www.pbs.org/wgbh/americanexperience/features/tcrr-timeline/ | high | K Street ceremony led by Gov. Leland Stanford. |
| First rail / first section (waterfront–21st St) | — | — | 1863-10-26 | https://www.shmoop.com/study-guides/transcontinental-railroad/timeline.html | medium-high | |
| Summit Tunnel (No. 6) holed through or completed | 1,659 ft long, ~7,000 ft elevation | — | Aug 1867 (NPS) or Dec 1867 (utahrails) | https://www.nps.gov/parkhistory/online_books/hh/40/hh40k.htm | medium | The two sources disagree. Track over the summit is usually dated late 1867. |
| Track reaches Lake's Crossing, renamed Reno (Nevada) | — | — | 1868-05-04 (track); first passenger train 1868-06-18/19 | https://utahrails.net/up/up-chronology-howard.html ; https://www.pbs.org/wgbh/americanexperience/features/tcrr-timeline/ | medium-high | |
| Nevada state line crossing | — | — | UNKNOWN (between Dec 1867 and May 1868) | — | — | Not found. Reno is about 10 miles east of the line, so the crossing was shortly before May 1868. |
| Ten miles of track laid in one day | 10 mi 56 ft | — | 1869-04-28 | https://www.nps.gov/places/ten-miles-in-one-day.htm | high | |
| CP arrives at Promontory | — | — | ~1869-04-30 (ESTIMATE, not confirmed) | — | low | |
| CP length Sacramento–Promontory | UNKNOWN in this search. Commonly cited ~690 mi (not verified) | miles | 1869 | — | low | |

### 1.3 Other connections

See table 0.2. Additional detail:
- **C&NW:** It reached Council Bluffs via the Cedar Rapids & Missouri River RR. The first train into Omaha is said to have crossed on an ice bridge. Date conflict: Jan 17 vs Jan 22, 1867. Sources: https://pubs.lib.uiowa.edu/palimpsest/article/25221/galley/133590/view/ , https://www.wikipedia.org/wiki/Cedar_Rapids_and_Missouri_Railroad
- **Before the 1872 bridge:** Freight and passengers crossed the Missouri by ferry. A temporary trestle was built in winter 1867–68 and removed in spring. Source: https://pubs.lib.uiowa.edu/palimpsest/article/21718/galley/130117/download
- **Kansas Pacific:** Reached downtown Denver depot later, on 1870-10-03 per one source. https://time.graphics/event/4202806 (low)

---

## 2. TOWNS

Coordinates come from model knowledge (see Method). Population figures are from federal census counts unless noted otherwise.

| Town | Founding / role | Pop. 1860 | Pop. 1870 | Lat, Lon (≈) | Sources | Conf. | Notes |
|---|---|---|---|---|---|---|---|
| Omaha, NE | Founded 1854. UP eastern terminus. Missouri River crossing | 1,883 | 16,083 (one 19th-c. text says "<13,000") | 41.26, −95.94 | https://en.wikisource.org/wiki/The_American_Cyclop%C3%A6dia_(1879)/Omaha | high (1870: medium) | 1870 count included 6,320 foreign-born. |
| Fort Kearny, NE | Army post, est. spring 1848 on the Platte near the head of Grand Island (an earlier "old" Fort Kearny at Nebraska City dates from 1846). Abandonment ordered 1871-05-22 | n/a (military post) | n/a | 40.64, −99.00 | https://history.nebraska.gov/marker-monday-kearney-fort-kearny/ ; https://en.wikipedia.org/wiki/Fort_Kearny | high | The railroad passed on the north bank of the Platte in 1866. Kearney City / "Dobytown" was the civilian settlement. |
| North Platte, NE | UP construction town, 1866. Winter terminus 1866–67 | — (did not exist) | UNKNOWN | 41.12, −100.77 | https://trains.com/?p=18856 ; https://truewestmagazine.com/?p=37533 | medium | About 2,000 people in the winter 1866–67 boom (True West). |
| Julesburg, CO | Stage station (Jules Beni) on the S. Platte. Burned 1865-02-02. Rebuilt. Moved to the UP line Jun 1867. Occupied 4 sites in all | — | UNKNOWN | 40.99, −102.26 (modern) | https://www.nps.gov/places/overland-city-old-julesburg.htm ; https://sedgwickcounty.colorado.gov/historical-facts | medium | Fort Sedgwick (Camp/Fort Rankin), 1864–1871, stood 1 mi west of old Julesburg. |
| Sidney, NE | UP town, 1867 | — | UNKNOWN | 41.14, −102.98 | — | low | Founding not confirmed in this session. |
| Denver, CO | Founded 1858. Gold-rush supply city | UNKNOWN (split enumeration in 1860) | 4,759 | 39.74, −104.99 | https://stacker.com/colorado/biggest-cities-colorado-150-years-ago ; https://historycolorado.org/node/4214 | high (1870) | The commonly cited 1860 figure of 4,749 was not confirmed. Denver was enumerated partly under Kansas and partly under Nebraska territory. |
| Central City, CO | Gold mining. Gregory Lode found 1859-05-06 | 598 | 2,360 | 39.80, −105.51 | https://en.wikipedia.com/wiki/Central_City,_CO | medium | Central City, Black Hawk and Nevadaville together had about 4,000 in 1870. |
| Cheyenne, WY | Platted by UP/Dodge 1867-07-05. Incorporated 1867-08-08. Rails arrived 1867-11-13 | — | 1,450 | 41.14, −104.82 | https://en.wikipedia.org/wiki/Cheyenne,_Wyoming ; https://www.wyohistory.org/encyclopedia/cheyenne-magic-city-plains | high | About 4,000 people claimed at first-train time. 1869 territorial census: 2,305, plus 360 at Fort D.A. Russell/Camp Carlin. |
| Fort Laramie, WY | Fort William (fur post), 1834. Fort John (adobe), 1841. Bought by the Army 1849-06 for $4,000 | military | military | 42.21, −104.56 | https://www.nps.gov/places/fort-william-and-fort-john.htm ; https://www.Wikipedia.org/wiki/Ft._Laramie | high | Main trade and treaty site with the Lakota, Cheyenne and Arapaho. |
| Laramie, WY | UP town, spring 1868. First train 1868-05-10 | — | UNKNOWN (828 often cited; not confirmed) | 41.31, −105.59 | https://www.wyohistory.org/encyclopedia/brief-history-laramie-wyoming ; https://www.nps.gov/parkhistory/online_books/prospector/sited17.htm | medium | NPS: about 700 at first, about 4,000 by end of 1868. The 1870 census showed 153 men working for the UPRR. |
| Fort Bridger, WY | Trading post of Jim Bridger and Louis Vasquez, 1843. Later an Army post (Army abandoned it 1890) | — | — | 41.32, −110.39 | https://www.nps.gov/mopi/planyourvisit/fort-bridger.htm | high | Army takeover date of 1857–58 not confirmed. Site of the Shoshone treaty, 1868-07-03. |
| Green River, WY | UP town, 1868 | — | UNKNOWN | 41.53, −109.47 | — | low | Later a UP division point. |
| Salt Lake City, UT | Founded by Mormon settlers 1847-07-24 | UNKNOWN (8,236 commonly cited; not confirmed) | 12,854 | 40.76, −111.89 | https://stacker.com/stories/utah/biggest-cities-utah-150-years-ago | high (1870) | Utah Territory had 40,273 people in 1860. |
| Ogden, UT | Goodyear's Fort Buenaventura 1845/46. Bought by James Brown 1847 for $1,950. City charter 1851-02-06 | 1,164 | 3,127 | 41.22, −111.97 | https://historytogo.utah.gov/ogden/ ; https://stacker.com/stories/utah/biggest-cities-utah-150-years-ago | high | Mormon settlement. Became the rail junction in 1869. |
| Corinne, UT | Non-Mormon ("Gentile") railroad town. Site selected 1869-03-15, founded ~1869-03-25. Freight hub for the Montana and Idaho mines until ~1877–78 | — | UNKNOWN. ~1,000 permanent, up to ~1,500 in summer freighting season | 41.55, −112.11 | https://www.uen.org/utah_history_encyclopedia/c/CORRINNE.shtml ; https://issuu.com/utah10/docs/uhq_volume37_1969_number1/s/106267 | medium | |
| Wyoming Territory total | — | — | 9,118 | — | https://sos.wyo.gov/Services/docs/CensusFigures.pdf | high | |

---

## 3. DISTANCES (wagon road / trail / stage)

| Leg | Value | Unit | Period | Source URL | Conf. | Note |
|---|---|---|---|---|---|---|
| Omaha–Fort Kearny | 197 | miles | 1860s stage | https://collections.lib.utah.edu/details?id=308838 | medium | Stage time about 40 hours. Caution: a Nebraska marker also says the 1848 fort was "197 miles west of the old fort", so the number may have been carried over. The road followed the Platte (Omaha–Fort Kearny military road, funded 1855): https://history.nebraska.gov/publications/omaha-fort-kearny-road |
| Atchison–Fort Kearny | 253 | miles | 1860s Overland stage | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0063.htm | high | End of the 1st stage division. Leavenworth–Fort Kearny: 282. |
| Fort Kearny–Julesburg | ~203 | miles | 1860s | derived from 456 − 253 | medium | Same mileage base for both figures. |
| Atchison–Julesburg (old) | 456 | miles | 1860s | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0210.htm | medium-high | End of the 2nd division. Twain gives 470 from St. Joseph in 1861. |
| Julesburg–Denver | ~200 | miles | 1860s | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0210.htm | medium | Length of the stage "Denver division". After Oct 1864, stages left the S. Platte at Bijou and took a ~90-mile toll-road cut-off to Denver. |
| Atchison–Denver (Platte route) | ~653 | miles | 1865 | https://ksgenweb-org.usgenwebsites.org/archives/1912/b/butterfields_overland_desp.html | medium | Derived: Smoky Hill 592 + 61 saving. The Overland line had 49 stations between Atchison and Denver. |
| Atchison–Denver (Smoky Hill, BOD) | 592 | miles | 1865 | same | medium-high | Other claimed savings over the Platte: 75 or 116 miles (promotional). First BOD freight left 1865-06-24. First coach 1865-09-11. |
| Denver–Cheyenne | 106 | miles | 1870 rail (wagon road similar) | https://utahrails.net/up/denver-pacific.php | high | |
| Cheyenne–Fort Laramie | 88.28 | miles | 1870s stage road | https://www.hmdb.org/m.asp?m=95310 ; https://www.wyomingtalesandtrails.com/deadwooda.html | high | |
| Julesburg–Fort Laramie | UNKNOWN | miles | — | — | — | ESTIMATE ~150–170 mi along the North Platte via Mud Springs and Courthouse Rock. Not sourced. Great Platte River Road figures (Ft Kearny 469, Ft Laramie 788 from Independence) imply Kearny–Laramie ≈ 319, and Kearny–Julesburg ≈ 203 (see above). Subtracting gives ~115 for Julesburg–Laramie. That is too short, because Julesburg is on the South Platte off the direct trail, so treat the subtraction as a lower bound only. |
| Fort Kearny–Fort Laramie (Oregon Trail) | ~319 (derived) to ~370 | miles | emigrant era | https://Www.Wikipedia.org/wiki/Great_Platte_River_Road | medium | Ranges differ by source. |
| Fort Laramie–Cheyenne | see Cheyenne–Fort Laramie | | | | | |
| Cheyenne/Laramie–Fort Bridger (Overland Trail) | UNKNOWN | miles | — | — | — | ESTIMATE ~250–300 mi via Virginia Dale, Laramie Plains, Bridger's Pass and Bitter Creek. Not sourced. Stage stations were every 10–15 mi from Julesburg to Fort Bridger (https://Www.wikipedia.org/wiki/Overland_Trail). |
| Fort Bridger–Salt Lake City | 116 | miles | 1847 route | https://www.deseret.com/2008/7/22/20265093/mormon-trail-facts/ ; https://heritage.uen.org/companies/Wcb72227696d31.shtml | medium-high | A 19th-c. travelled road was given as 124. The 1847 pioneers took 14–16 days. |
| Salt Lake City–Ogden | 36.34 | miles | 1870 rail | https://utahrails.net/reeder/reeder-chap3.html | high | The wagon road was similar, about 35–40 mi. |
| Atchison–Salt Lake (stage) | UNKNOWN exact | miles | 1860s | — | — | Atchison–Placerville was 1,913 mi with 153 stations about 12.5 mi apart. https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0102.html |
| Cheyenne–Deadwood (later, 1876) | 266 (some say 290) | miles | 1876 | https://www.hmdb.org/m.asp?m=95310 | medium | Outside the period. For reference only. |

---

## 4. TRANSPORT

### 4.1 Wagon freight

| Item | Value | Unit | Period | Source URL | Conf. | Note |
|---|---|---|---|---|---|---|
| Mule freight Atchison→Denver, summer | 12–16 | ¢/lb | 1860s (likely mid-1860s) | https://ksgenweb-org.usgenwebsites.org/archives/1912/f/freighting_overland.html | medium | From a 1912 Kansas cyclopedia (retrospective). |
| Same, winter | up to 25 | ¢/lb | same | same | medium | |
| Freight during Indian embargo | 9 → 25 | ¢/lb | 1864–65 | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0308.htm | medium | |
| Pre-1860 flour freight Atchison→Denver | 9 | ¢/lb | ~1859 | https://ksgenweb-org.usgenwebsites.org/archives/1912/f/freighting_overland.html | medium | |
| Freight shipped from Atchison | 21,500,000 | lb | 1865 | same | medium | Much of it went to Denver. |
| Overland Stage express freight to Salt Lake City | $1.00 | per lb | 1860s | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0308.htm | low-medium | Express rate, not a wagon rate. |
| Wagon freight Missouri River→Salt Lake per 100 lb | UNKNOWN | | 1865–68 | — | — | ESTIMATE: by distance (~1,100–1,200 mi from Atchison/Omaha) at the Denver per-mile rate, roughly $20–30 per 100 lb. Unsourced. |
| Wagon load | 3 tons (6,000 lb). 1858 average ~5,300 lb | lb | 1858–59 | https://utahrails.net/freight-wagons.html | medium | Russell, Majors & Waddell. |
| Team | 6 yoke (12 oxen) per wagon | — | 1850s–60s | https://kansasgenealogy.com/?p=185 | medium | |
| Train size | 25 freight wagons + 1 mess wagon | wagons | 1850s–60s | https://history.nebraska.gov/publications/freighting | medium | Crew: wagonmaster, assistant, herders, plus about one driver per wagon. |
| Ox train speed | 12–15 loaded; ~20 empty | mi/day | 1860s | https://www.legendsofamerica.com/we-prairieschooner/ | medium | Pace ~2 mph, ~1.5 mph averaged over the day. Trains started at daylight and camped about noon. |
| Mule train speed | ~20 | mi/day | general | https://truewestmagazine.com/?p=42734 ; https://www.notesfromthefrontier.com/amp/_oxen | low-medium | Mules needed more feed and water. Muleskinners were paid more than bullwhackers. |

### 4.2 Stagecoach

| Item | Value | Unit | Period | Source URL | Conf. | Note |
|---|---|---|---|---|---|---|
| Fare Atchison–Denver | $75 → $175 | USD | to 1863 → Apr 1866 | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0048.htm | high | |
| Fare Atchison–Salt Lake | $150 → $250 | USD | to 1863 → Apr 1866 | same | high | |
| Fare Atchison/Omaha–Virginia City MT | $330 | USD | Apr 1866 | same | high | |
| Fare Atchison–Placerville | $225 | USD | to 1863 | same | high | |
| Schedule Atchison–Salt Lake | 11 | days | 1860s | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0483.htm | medium-high | Six more days to Placerville. |
| Required average speed | ~112 | mi/day | 1860s | same | medium | Atchison–Placerville, running day and night. |
| Omaha–Fort Kearny | ~40 | hours for 197 mi | 1860s | https://collections.lib.utah.edu/details?id=308838 | medium | About 5 mph. |

### 4.3 Railroad (UP) rates 1869–70

| Item | Value | Unit | Period | Source URL | Conf. | Note |
|---|---|---|---|---|---|---|
| Local fare Omaha–Fremont | $13.60 | USD | ~1869–71 | https://utahrails.net/pass/pass-early-1869-1870.php | low | The figure looks high for 47 mi. It may be an OCR error. |
| Local fare Omaha–North Platte | $21.80 | USD | ~1869–71 | same | medium | |
| Local fare Omaha–Cheyenne | $38.76 | USD | ~1869–71 | same | medium | |
| Local fare Omaha–Ogden | $77.40 | USD | ~1869–71 | same | medium | |
| 2nd class Omaha–Cheyenne / Omaha–Ogden | $31.00 / $62.00 | USD | June 1870 | https://www.streamlinerschedules.com/concourse/track8/overland186906.html | medium | Emigrants rode freight trains, not expresses. |
| Through-rate split Omaha–Promontory (1st / emigrant) | $63.33 / $26.61 | USD | from an 1889 retrospective letter | https://utahrails.net/pass/pass-early-1869-1870.php | low | Promontory–San Francisco 1st class: $47.67. |
| UP average freight rate | 4.26 (CP 5.95). By 1885: 1.49 (CP 1.83) | per ton-mile; unit printed as "$" in the snippet but almost certainly **cents** | 1870 | https://web.stanford.edu/group/spatialhistory/railroaded/footnotes/themes/technology_page=5.html | medium | Cites Pacific Railway Commission vol. 5 p. 2585. At 4.26¢/ton-mi, 100 lb over 500 mi ≈ $1.07, about one tenth of the wagon rate. |
| Freight tariff Omaha→Salt Lake per 100 lb | UNKNOWN | | 1869–70 | — | — | Check the UP 1870 Annual Report: https://uphs.org/wp-content/uploads/2016/12/1870_Annual-Report_OCR.pdf |

---

## 5. COMMODITY PRICES 1864–1870

| Item | Place | Value | Unit | Date | Source URL | Conf. | Note |
|---|---|---|---|---|---|---|---|
| Flour | Denver | $5–6 | per 100 lb | summer 1861 | https://issuu.com/utah10/docs/volume_4_1931/s/59669 | medium | Pre-crisis baseline. Flour from Utah farmers. |
| Flour | Denver (region) | $6 | per 100 lb | 1864 ("last year") | https://search.library.wisc.edu/digital/ASGEQXGU45CAP383/text/APJNQDIPC7AFHU9E | low-medium | 1865 Army letter. |
| Flour | Denver | $24 | per 100 lb | Oct 1864 | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0161.htm (search summary) | medium | Raids along the Platte in Aug 1864 cut the supply road. |
| Flour | Denver | $15–20 | per 100 lb | spring 1865 | https://losthistory.net/over-land/costs.html (from Frank Root, *The Overland Stage to California*, 1901) | medium | Root: "almost fabulous prices". |
| Flour | Denver | $20 | per sack | "at one time", c. 1865 | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0161.htm | low-medium | Sack size not stated (often 50 or 100 lb). |
| Flour | La Porte, CO | $25–28 | per sack | 1864 (letter dated 1864-08-30; earlier listed as 1865, corrected per price-events-and-seasons.md) | https://search.library.wisc.edu/digital/ASGEQXGU45CAP383/text/APJNQDIPC7AFHU9E | medium | Colorado Superintendency letter, not Army. Before the game window. |
| Flour, the famous "$45/100 lb" peak | Denver | UNKNOWN | | 1865 | — | — | Not confirmed. Do not use without a source. |
| Potatoes | Denver | $15 | per bushel | spring 1865 | https://losthistory.net/over-land/costs.html | medium | |
| Corn | Denver | $10 | per bushel | spring 1865 | same | medium | |
| Salt | Denver | $100 | per barrel | spring 1865 | same (Root) | medium | |
| Coffee / tea / bacon | Utah (Telegraph newspaper report) | 80¢ / $3–5 / 75¢ | per lb | undated, probably mid-to-late 1860s | https://collections.lib.utah.edu/details?id=352318 | low | Date not established. |
| Flour / sugar | Utah (general) | $2 per 100 lb / 50¢ per lb | | undated | https://historytogo.utah.gov/pioneers-cost-living/ | low | General overview. Not tied to a year. |
| Deseret News retail price list (flour, meal, coffee, tea, sugar, coal oil) | Salt Lake City | values unreadable (OCR) | | 1865-03-07 | https://newspapers.lib.utah.edu/ark:/87278/s6qmszeq/31006516 | — | **Best primary source to read manually.** |
| US retail price index (1860=100) | US | 1866: 167 / 169 / 194 / 138 / 152 / 146. 1867: 157 / 163 / 166 / 135 / 140 / 144 | index | 1866–67 | https://www.nber.org/chapters/c2476.pdf | low | Column labels not seen. Use only as an inflation-context multiplier of ~1.4–1.9x over 1860. |
| Chicago wheat | Chicago | ~125 (Jan 1866) → ~287.5 (May 1867) → ~123.5 (Dec 1868) | probably ¢/bushel (unit not stated) | 1866–68 | https://fred.stlouisfed.org/data/M04F1AUS16980M260NNBR.txt | low-medium | NBER series. |
| Chicago hogs | Chicago | ~9.30 (Jan 1866) → ~5.85 (Dec 1866) → ~8–9 (spring 1868) | probably $/100 lb live | 1866–68 | https://fred.stlouisfed.org/data/M04008US16980M275NNBR | low-medium | |
| Bacon, sugar, coffee, whiskey, nails, calico, tools (wholesale) | Omaha / Chicago / Denver | UNKNOWN | | 1865–70 | — | — | Not found. Next sources to try: the Aldrich Report (*Wholesale Prices*, 1893; archive.org "movementofprices00unit") and Chicago Board of Trade annual reports 1865–70. |

---

## 6. BUFFALO (BISON)

| Item | Value | Unit | Period | Source URL | Conf. | Note |
|---|---|---|---|---|---|---|
| Robes handled annually by two St. Louis firms (P. Chouteau Jr. & Co.; R.&W. Campbell) | 98,000 | robes/yr | 1840s–50s (per NPS) | https://home.nps.gov/articles/000/beol_impacts-of-bison-trade.htm | medium | |
| Robes traded | 80,000 | robes | 1860 season | same | medium | NPS reckons ~800,000 bison killed in total that season (most for food and subsistence, not trade). |
| Robes received from the Missouri region | 40,000–100,000 | robes/yr | 1860s–70s | https://twain.lib.virginia.edu/roughingit/map/bufmarcy.html | low-medium | |
| Robe price, East Coast (American Fur Co.) | $4.00–4.75 | per robe | 1835–39 | https://www.nps.gov/articles/000/beol_business-of-bison.htm | medium | |
| Robe credit to Bent, St. Vrain & Co. | $2.70 | per robe | 1842 | same | medium | |
| Robe price 1860s (St. Louis or posts) | UNKNOWN | | 1860s | — | — | ESTIMATE: of the same order as the 1830s–40s figures ($3–6), with wartime inflation. Unsourced. |
| Pre-contact bison population | 30–60 million (WWF). USFWS: 30–75 million. Carrying-capacity models: 21–88 million. Seton 1910: 65 million | head | pre-1800 | https://www.worldwildlife.org/species/plains-bison/ ; https://digitalcommons.unl.edu/usfwspubs/166 ; https://giscenter.isu.edu/Research/Projects/BisonPaper.pdf | medium (as a range) | All methods have serious shortcomings. Treat any single figure as uncertain. |
| Population in 1871 → 1880 | >12 million → <400,000 | head | 1871–1880 | https://www.historynet.com/skin-bones-plains-buffalo-trades-flourished/ | low-medium | "By one estimate." |
| Hides exported 1871–1883 (implying a kill of ~9 million) | ~6 million hides | — | 1871–1883 | https://www.nber.org/system/files/working_papers/w12969/w12969.pdf | medium-high | M. Scott Taylor, NBER WP 12969. He argues a European (mainly British and German) tanning innovation and European demand drove the slaughter. |
| 1871 tanning trigger | An order for 500 hides for experimental leather-making by a firm in England (via the Leavenworth buyer Lobenstein, through Rath & Myers to hunters including J. Wright Mooar). Mooar's 57 surplus hides were sold to a Pennsylvania tanner in New York. US tanners then placed large orders | — | 1871–72 | https://truewestmagazine.com/?p=39607 ; https://www.americanheritage.com/how-they-killed-buffalo | medium | Hide leather was valued especially for machinery belting. John Wesley Mooar came to Dodge City in Nov 1872. |
| Rath & Wright hide yard, Dodge City | 40,000 | hides in one photo | 1878 | https://dp.la/item/664f0b7e63e3964b7fc3298f59d5bcdf | high | |
| Bison killed in Kansas | >6 million | head | 1872–74 | https://www.kansashistory.gov/kansapedia/buffalo-in-kansas/15602 (search summary) | low | Seems high compared with the Taylor estimate. Verify. |
| Southern herd collapse | ~1872–1878 (commonly cited) | — | — | Hornaday 1889, "destruction of the southern herd" chapter: https://dn721504.ca.archive.org/0/items/exterminationam00horn/exterminationam00horn.pdf | low | Exact dates not confirmed in this session. |
| Northern herd collapse | ~1880–1883 (commonly cited) | — | — | same | low | Not confirmed in this session. |
| Hornaday's count of surviving bison | 1,091 | head | 1889 | https://www.nbcnews.com/news/amp/wbna20181774 | medium | |
| Bone price, Kansas | $4–6 | per ton | 1870s | https://www.kansashistory.gov/kansapedia/buffalo-in-kansas/15602 | medium | |
| Bone price, Dakota | ~$6–8 | per ton | 1880s | https://www.history.nd.gov/publications/buffalo-bones.pdf | medium | Offer at Devils Lake: $6. |
| Bone price, general / Texas | $8–12. Texas: $3–4 early, $22–23 in the 1880s | per ton | 1870s–80s | https://texasescapes.com/ClayCoppedge/Bone-Haulers.htm | low-medium | Used for fertilizer and bone char (sugar refining). |

---

## 7. DANGER ON THE ROUTES, 1864–1869

### 7.1 (a) Plains wars: Native American warfare, raids and military conflict

These events belong to the armed conflict between the US and Plains nations. They are separate from criminal banditry (§7.2).

| Event | Date | Place | Source URL | Conf. | Note |
|---|---|---|---|---|---|
| Sand Creek Massacre: Colorado volunteers attack Cheyenne and Arapaho camp | 1864-11-29 | SE Colorado | https://home.nps.gov/sand/learn/timeline.htm | high | The direct cause of the 1865 retaliation raids. |
| Earlier raids close the Platte road; flour price spike in Denver | Aug–Oct 1864 | Platte valley | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0308.htm | medium | |
| Cheyenne, Lakota and Arapaho council on Cherry Creek plans retaliation | 1865-01-01 | near St. Francis KS | https://en.wikipedia.org/wiki/Battle_of_Julesburg | medium | |
| Battle of Julesburg: ~1,000 warriors vs ~60 soldiers and 40–50 civilians at Fort Rankin/Sedgwick | 1865-01-07 | Julesburg CO | https://en.wikipedia.org/wiki/Battle_of_Julesburg | high | |
| Raids along ~150 mi of the South Platte valley | Jan 1865 | S. Platte, CO | same | medium | |
| Second attack: Julesburg burned | 1865-02-02 | Julesburg | https://www.legendsofamerica.com/battle-of-julesburg-colorado/ | high | The warriors then moved north. |
| Battle of Mud Springs | 1865-02-04 to 02-06 | Nebraska panhandle | https://www.Wikipedia.com/wiki/Battle_of_Mud_Springs | high | |
| Powder River Expedition (US Army) | 1865 | Powder River country | https://www.wikipedia.org/wiki/Powder_River_War | medium | |
| Bozeman Trail / Red Cloud's War begins | 1866 | Powder River country (north of the corridor) | https://www.worldhistory.org/Red_Cloud's_War/ | high | Fought over the Bozeman Trail forts and Lakota, Cheyenne and Arapaho territory. |
| Fetterman Fight: 80 soldiers under Capt. Fetterman killed | 1866-12-21 | near Fort Phil Kearny, WY | same | high | |
| Medicine Lodge Treaties (Southern Cheyenne, Arapaho, Kiowa, Comanche) | 1867-10-21 and 10-28 | Kansas | https://Www.Wikipedia.org/wiki/Medicine_Lodge_Treaty | high | Assigned reduced reservations. Never ratified by tribal vote as the treaty required. |
| UP survey party under Hills attacked by ~75 Lakota | June 1867 | Crow Creek, east of Cheyenne | https://www.legendsofamerica.com/rr-indiantroubles/ | medium | |
| UP survey chief Percy Browne fatally wounded | 1867-07-23 (NPS: June 1867) | Great Divide Basin, WY | https://utahrails.net/up/up-chronology-howard.html | medium | |
| Plum Creek: Cheyenne (Turkey Leg's band) derail a handcar and freight train | 1867-08-06 (marker: 08-07) | near Lexington NE | https://www.hmdb.org/m.asp?m=120893 ; https://www.nps.gov/parkhistory/online_books/hh/40/hh40l.htm | high (event) | Handcar crew killed. William Thompson survived scalping. |
| Grant orders Bozeman forts abandoned | Mar 1868 | — | https://www.nps.gov/bica/learn/historyculture/bozeman-trail.htm | medium | |
| Fort Laramie Treaty (Lakota bands, Yanktonai, Arapaho) | signed from 1868-04-29. Red Cloud signed 1868-11-06/07 | Fort Laramie | https://www.archives.gov/milestone-documents/fort-laramie-treaty | high | Great Sioux Reservation (South Dakota west of the Missouri, including the Black Hills). Annuities promised. Unceded hunting lands. |
| Fort Bridger Treaty (Eastern Shoshone & Bannock; Washakie) | 1868-07-03 | Fort Bridger | https://easternshoshone.org/?p=1758 | high | Created the Wind River reservation (~3 million acres) and Fort Hall. The Shoshone were generally at peace with the US along the corridor. |

### 7.2 (b) Outlaws, road agents and Hell-on-Wheels lawlessness

These were criminal acts, not part of the Plains wars.

| Event | Date | Place | Source URL | Conf. | Note |
|---|---|---|---|---|---|
| Portneuf Canyon stage robbery (gold coach from Virginia City MT) | 1865-07-13 or 07-26 (dates differ) | S. of Pocatello, Idaho, on the Montana–Salt Lake road | https://www.legendsofamerica.com/portneuf-canyon-robbery/ | medium | Off-corridor, but on the Salt Lake/Corinne–Montana freight route. |
| Bitter Creek stage holdup by 5 road agents ("Broncho Jack") | undated (1860s) | Bitter Creek, WY (Overland Trail) | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0557.htm | low (date) | |
| Julesburg Hell on Wheels: Casement and ~200 workers move against gamblers | summer 1867 | Julesburg | https://www.pbs.org/wgbh/americanexperience/features/tcrr-hell-wheels/ | medium | "A homicide every day for 63 days" is anecdotal. |
| Cheyenne lawlessness. Dodge calls in reinforcements | Nov 1867 | Cheyenne | https://www.wyomingpublicmedia.org/post/archives-air-6-hell-wheels | medium | Vigilante activity in 1868 is likely but was not confirmed in this session. |
| Benton: "100 murders in 3 months" (claim disputed by historians) | Jul–Sep 1868 | Benton WY | https://cowboystatedaily.com/2026/07/05/as-a-railroad-hell-on-wheels-tawdry-benton-was-gone-as-quickly-as-it-came/ | low (count) | ~3,000 people, 25 saloons, 5 dance halls. |
| Bear River City riot: vigilantes hang 3 "roughs", then the town is attacked | Nov 1868 | Bear River City WY | https://www.Wikipedia.org/wiki/Hell_on_Wheels | medium | The town was soon deserted. |
| UP workers murdered vs killed in accidents | ~4:1 | ratio | 1866–69 | https://railroad.lindahall.org/essays/cultural-impacts.html | low-medium | |

---

## 8. NATIVE NATIONS IN THE CORRIDOR, 1865–1870

| Nation | Where (1865–70) | Trade and posts | Relations / treaties by year | Sources | Conf. |
|---|---|---|---|---|---|
| Lakota (Oglala, Brulé, Miniconjou and others) | North Platte, Powder River and Black Hills country. Platte road near Fort Laramie | Traded at Fort Laramie: buffalo robes for tools, blankets, coffee, sugar, flour, lead, powder, and (illicitly) alcohol (1860 account). Later received treaty annuities at the fort | 1865: retaliation raids after Sand Creek (with Cheyenne and Arapaho). 1866–68: Red Cloud's War. 1868: Fort Laramie Treaty (Great Sioux Reservation, Black Hills, unceded hunting lands, annuities) | https://www.wyohistory.org/encyclopedia/frontier-census-fort-laramie-1860 ; https://www.nps.gov/parkhistory/online_books/fola/high_plains.pdf ; https://www.archives.gov/milestone-documents/fort-laramie-treaty | high |
| Cheyenne (Northern and Southern) | Southern: Republican/Smoky Hill/Arkansas. Northern: Powder River / Platte | Robe trade at Fort Laramie and other posts | 1864 Sand Creek. 1865 Julesburg raids. 1867 Plum Creek. Southern Cheyenne signed Medicine Lodge 1867-10-28. Northern Cheyenne in the 1868 Fort Laramie agreements | https://en.wikipedia.org/wiki/Battle_of_Julesburg ; https://Www.Wikipedia.org/wiki/Medicine_Lodge_Treaty | high |
| Arapaho (Northern and Southern) | As for the Cheyenne | Robe trade at Fort Laramie | Victims at Sand Creek 1864. 1865 raids. Southern Arapaho at Medicine Lodge 1867. Arapaho party to the 1868 Fort Laramie Treaty | same | high |
| Pawnee | Reservation on the Loup River, agency at Genoa NE (removed to Indian Territory in 1875) | Agency trade. Frank North was once a clerk at the reservation trading post | Allied with the US. Pawnee Scouts (4 companies of 50 men, authorized Mar 1867) guarded UP construction 1867–68. Long-standing enemies of the Lakota and Cheyenne | https://history.nebraska.gov/pawnee-scouts/ ; https://www.uprrmuseum.org/uprrm/exhibits/curators-corner/pawnee-scouts/index.htm ; https://pawneenation.org/historical-marker-north-brothers/ | medium-high |
| Eastern Shoshone (Washakie) and Bannock | Green River, Wind River and Fort Bridger region | Trade at Fort Bridger | Generally peaceful with the US. Fort Bridger Treaty 1868-07-03 (Wind River, Fort Hall). Ratified 1869 | https://easternshoshone.org/?p=1758 ; https://www.Wikipedia.org/wiki/Fort_Bridger_Treaty_Council_of_1868 | high |
| Ute | Colorado and Utah mountains, west of Denver | UNKNOWN (not researched in detail) | Ute treaty of 1868-03-02 commonly cited. Not confirmed in this session | — | low |

Neutral-framing note for game design: Most of the danger to travellers in 1864–65 and 1867 came from a war fought in retaliation for Sand Creek and over Lakota, Cheyenne and Arapaho territory. It was not random "raiding". The Pawnee and Shoshone were US allies or at peace. Trade at posts such as Fort Laramie continued for long periods alongside the conflict.

---

## 9. NOT FOUND / NEEDS FOLLOW-UP

1. **Mileposts from Omaha** (original line) for Kearney, North Platte, Julesburg, Sherman, Rawlins, Green River and Echo are given only as unverified estimates. Read Crofutt 1869/1872 directly (links in §1.1).
2. **Exact track-arrival dates** for Fort Kearny/Kearney, North Platte (day), Sherman (day), Rawlins and Green River.
3. **Central Pacific:** Nevada state-line crossing date. Exact CP arrival at Promontory (~Apr 30, 1869?). CP length Sacramento–Promontory (~690 mi, unverified).
4. **1860 population** of Denver (4,749?) and Salt Lake City (8,236?). **1870 population** of Laramie (828?), Corinne, North Platte, Julesburg, Sidney and Green River.
5. **Distances:** Julesburg–Fort Laramie. Cheyenne/Laramie–Fort Bridger via the Overland Trail. Exact Atchison–Salt Lake stage mileage. The 1863 Holladay "Table of Distances" (https://archive.org/download/tableofdistances00holl/tableofdistances00holl.pdf) should settle all of these.
6. **Wagon freight rate Missouri River→Salt Lake City** per 100 lb, 1865–68.
7. **UP freight tariff** per 100 lb (Omaha→Cheyenne/Ogden), 1869–70.
8. **Wholesale prices** of bacon, sugar, coffee, whiskey, nails, calico, tools and buffalo robes in Omaha, Chicago, Denver or Salt Lake City, 1865–70. The famous Denver flour peak (sometimes quoted as $45/100 lb) is not confirmed. Best leads: the Aldrich Report, Chicago Board of Trade annual reports, the 1865-03-07 Deseret News retail list, and the Rocky Mountain News 1865 issues.
9. **Buffalo robe prices in the 1860s.** Exact dates for the southern and northern herd collapse (Hornaday 1889).
10. **Ute relations and treaty details 1865–70.** Fort Laramie trade volumes in the 1860s.
11. **Coordinates** are unverified model knowledge (rounded). Validate against GNIS.
12. **Network:** Wikipedia and utahrails.net could not be fetched from this session. Enabling them would let most "medium" items be upgraded and several UNKNOWNs be filled in.
