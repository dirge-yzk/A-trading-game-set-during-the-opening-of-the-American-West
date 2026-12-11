# 季節ごとの道の状態（UP 回廊、1865-07〜1871-12）

2026-12-11 作成。`price-events-and-seasons.md` の続編で、書式もそれに合わせる。主張には出典（URL か書名）と信頼度（**高 / 中 / 低**）を付ける。出典がないものは **不明**（見つからない）か **推定**（導き方を書く）と明記する。

目的：プレイヤーの荷車の旅に、**暦で決まる（乱数でない）季節の条件**を入れるための値を集める。対象は、牛（ox）とラバ（mule）の荷車、急行の荷車（express wagon）。

対象の道：Platte 路（Omaha〜Fort Kearny〜North Platte〜Julesburg）、South Platte 路（Julesburg〜Denver）、Overland Trail（Denver/Laporte〜Laramie 平原〜Bridger 峠〜Bitter Creek〜Green River〜Fort Bridger）、Lodgepole Creek 路（Julesburg〜Cheyenne）、Denver〜Central City の山道、Fort Bridger〜Salt Lake（Echo Canyon 経由）、Smoky Hill 路（Kansas〜Denver）。

前作ですでに分かっていること（ここでは繰り返さず、引用だけする）：牛の大きな隊は 5 月〜11 月、ラバ隊は 4 月から。冬はほぼラバ・急行・陸軍の短い区間だけ。ミズーリ川の渡し船は冬に止まる（`price-events-and-seasons.md` §2.1、§2.2）。UP 線の雪の封鎖 3 回（同 §1.5）。

## 方法と注意

- **ページは 1 つも開けなかった:** `WebFetch` で `www.wyohistory.org`、`octa-trails.org`、`losthistory.net` を試したが、どれも名前解決に失敗した。`curl` で `www.kansashistory.gov`、`www.nps.gov`、`archive.org`、`www.gutenberg.org`、`en.wikipedia.org`、`civilwar.com`、`community.village.virginia.edu`、`historynet.com`、`usgennet.org`、`collections.lib.utah.edu`、`babel.hathitrust.org`、`books.google.com`、`www.loc.gov`、`chroniclingamerica.loc.gov`、`penelope.uchicago.edu`、`history.nebraska.gov` を試したが、すべてこの環境のネットワーク設定で拒否された（HTTP 403）。プロキシの指示に従い、それ以上ほかのサイトは試していない。
- **すべて検索結果の抜粋から:** 下の内容は、検索エンジンが返した抜粋（ページ本文の引用か要約）だけから取った。本文全体は読んでいないので、ふつうより信頼度を 1 段下げてある。抜粋がページを特定していない場合は、そう書いて信頼度を **低** にした。
- **検索の上限:** 作業の途中で、この回の検索の上限（全エージェントで 200 回）に達した。そのため、春のぬかるみで重い荷車がどれだけ遅れたか、Lodgepole Creek の夏の水、Central City の山道の閉鎖などは、それ以上調べられなかった（§7）。
- **期間の外の例:** 1865–1871 年の記録はとても少ない。1850 年代（Utah 遠征 1857–58、手押し車隊 1856、郵便 1850 年代）の例を「型」として使った。期間外のものは表に年を書いてある。
- **現代の気候の値:** 川の増水の月と Denver の雪の多い月は現代の観測値。1860 年代に当てはめるのは **推定**。
- **前作の補足:** 前作 §1.2 と §4-7 の「Fort Kearny に荷車 20 台・男 30 人」の命令の年について、検索要約に「陸軍省の命令が **1866 年 2 月末**に出され、荷車の隊は Fort Kearny に集まることになった」という一文があった（Morton & Watkins, *History of Nebraska* 由来とみられる。https://usgennet.org/usa/ne/topic/resources/OLLibrary/MWHNE/mwhne080.htm 付近、抜粋。中）。年は 1866 年でよさそう。

---

## 1. 冬（おおよそ 11 月〜3 月）

### 1.1 牛は冬に働けたか：枯れ草で冬を越させた

| 項目 | 内容 | 時期 | 出典 | 信頼度 |
|---|---|---|---|---|
| 枯れ草は干し草の代わりになる | Utah と New Mexico では秋の草が立ったまま干し草のように乾き、家畜は真冬でもそれを食べて太る。穀物をやることはまれ | 1859 年の手引き | R. B. Marcy, *The Prairie Traveler*（1859）第 4 章。https://www.kancoll.org/books/marcy/machap04.htm（抜粋） | 中 |
| 干ばつと晩秋は穀物が要る | 干ばつの年や晩秋には草が足りなくなり、穀物を持つか、1 日の行程を短くする必要がある | 1859 | 同上（Substack の要約経由。https://realfreenews.substack.com/p/the-prairie-traveler-a-hand-book） | 低-中 |
| 運送業者の牛は冬を野で越した | Alexander Majors は家畜の多くを Laramie 平原か Chugwater 川沿いで冬越しさせるのを常としていた。運送期の終わりに牛を草原に放すと、冬の間にただの草で太った | 1850 年代〜 | https://ponyexpressride.com/quick-facts-3/winter-range-for-oxen/（抜粋） | 中-低 |
| UP の医師 Latham の記録 | 秋にやせた牛は、草だけで春までに太る。春に牛肉として売れたものが 33½% にのぼったこともある。1857–58 年に約 15,000 頭の役牛が平原で冬を越した | 1871 年の小冊子 *Trans-Missouri Stock Raising* | https://wyominggenealogy.com/albany/dr-h-latham-u-p-surgeon-and-laramie-plains-booster.htm（抜粋） | 中 |
| Seth Ward の言い伝え | Fort Laramie の酒保商人が 1852–53 年の冬に Chugwater で牛を放し、春に元気な姿で見つけた。Majors も 1854 年に同じことをした。ただし「言い伝え」とされる | 1852–54 | https://www.wyohistory.org/encyclopedia/wyoming-cattle-boom-1868-1886（抜粋） | 中（言い伝えの部分は 低） |
| 雪で草が埋まると死ぬ | 運送業者の牛を Ruby Valley で冬越しさせたが、大雪で草が埋まり多くが死んだ | 年不明 | 前作 §2.1 | 中-低 |
| 1857 年の Utah 遠征 | 軍の家畜のほとんどが 11 月の最初の 3 週間、雪の中を野営地（Fort Bridger 付近）へ進む間に死んだ | 1857-11 | https://text-message.blogs.archives.gov/2017/11/14/captain-randolph-b-marcys-expedition-from-camp-scott-utah-territory-to-the-new-mexico-territory-and-return-november-1857-june-1858-part-1-of-2（抜粋） | 中-高 |
| 冬の運送の試み | 平原の運送はほとんど春・夏・秋に行われた。陸軍の砦の食料不足を救うため真冬に続けようとした試みはいくつかあったが、悲惨な結果になった | 年不明（1850–60 年代） | 検索要約。出典は https://www.kansashistory.gov/p/supplying-the-frontier-military-posts/12750 とみられるが確定できない | 低 |

**読み方（推定）:** 牛は冬に「働かせない」のがふつうで、運送期の終わり（10–11 月）に Laramie 平原・Chugwater・Salt Lake 周辺などの冬の草地に放した。雪が浅いうちは枯れ草で生きられたが、雪が深いと死んだ。**冬に牛で長い道を運ぶのは例外**。

### 1.2 草がないときのえさの量（lb/日）

| 動物 | 量 | 出典 | 信頼度 |
|---|---|---|---|
| ラバ（陸軍の規定） | 干し草 14 lb ＋ 燕麦・トウモロコシ・大麦 9 lb（計 23 lb/日） | *Revised United States Army Regulations of 1861*「Forage」。https://quod.lib.umich.edu/m/moa/AGY4285.0001.001（抜粋） | 中 |
| 馬（同） | 干し草 14 lb ＋ 穀物 12 lb（計 26 lb/日）。14 lb は「最大」とする要約もある | 同上 ; https://www.civilwarencyclopedia.org/civil-war-encyclopedia-forcfort（抜粋） | 中 |
| ラバ（1863-11 の Meade の命令） | 最大で干し草 10 lb ＋ 穀物 11 lb。穀物しか手に入らないときは穀物 15 lb（馬 18 lb）。行軍中に荷車で運ぶのは 1 頭あたり平均約 10 lb | Meade 一般命令、1863-11-05。https://community.village.virginia.edu/nauletters/node/3050（抜粋） | 中 |
| 穀物を減らした例 | トウモロコシと小麦が高くなったので、動物の穀物を 1 日 6–7 lb に減らした（Fort Leavenworth 時代の報告） | 検索要約（出典の特定なし） | 低 |
| 牛（役牛） | **期間の記録は見つからなかった。** 現代の実演農場の値：1 頭が冬に干し草 3/4 梱と穀物 18 lb、夏はその半分（梱の重さは書かれていない） | https://plainfieldmahistory.org/oxen/（現代、抜粋） | 低 |
| 牛（ゲーム用） | ラバの規定（干し草 14 lb ＋ 穀物 9 lb）を当てはめる | 牛の記録がないため。牛はラバより重いので、これは少なめの値 | 推定 |
| 馬・ラバは穀物なしで働けない | 馬は何らかの穀物なしでは仕事ができず、その穀物はほとんどトウモロコシか大麦。秋と冬は穀物のあとに飼い葉・燕麦・干し草を与えた。牛の隊は草で生きた | https://www.frontiertimesmagazine.com/blog/in-days-frontier-freighting（抜粋） | 中-低 |

### 1.3 冬の速さ

| 項目 | 内容 | 時期 | 出典 | 信頼度 |
|---|---|---|---|---|
| 夏の基準：牛 | 積荷ありで 12–15 mi/日、空荷で約 20 | — | https://www.legendsofamerica.com/we-prairieschooner/（前作 `outfits-and-town-character.md` にもあり） | 中 |
| 夏の基準：牛（別の記録） | 朝と午後の 2 回に分けて走り、16–18 mi/日（Nebraska City の運送業者 Rolfe） | 1860 年代 | https://utahrails.net/freight-wagons-rolfe.html（抜粋） | 中-低 |
| 夏の基準：牛（別の記録） | Nebraska City〜Fort Laramie で約 12 mi/日。砂丘では牛を足した | 1862 | Herman Lyon の回想。https://history.nebraska.gov/publications_section/overland-freighting-by-herman-lyon（抜粋） | 中 |
| ラバと牛の比 | ラバの荷車は Salt Lake まで約 6 週間、牛は 65–70 日 | 年不明 | 検索要約（出典ページの特定なし。候補 https://ksgenweb-org.usgenwebsites.org/archives/1912/f/freighting_overland.html） | 低-中 |
| 夏の基準：ラバ | 軍のラバ 6 頭の荷車が良い乾いた道で 16 mi/日 | — | 前作 `outfits-and-town-character.md` | 中 |
| 駅馬車の郵便：冬は遅い契約 | 1861 年の毎日の郵便の契約：Missouri 川（St. Joseph か Atchison）〜Placerville を **8 か月は 20 日、残り 4 か月は 23 日**で運ぶ | 1861-07〜 | Morton & Watkins, *History of Nebraska*。https://usgennet.org/usa/ne/topic/resources/OLLibrary/MWHNE/mwhne080.htm ; https://utahrails.net/u-s-mail-in-utah-1850-1869.html（抜粋） | 中 |
| 冬の速さの比（急行） | 20 ÷ 23 = **約 0.87**。冬の 4 か月は夏の約 87% の速さを契約で認めていた | 上の行からの計算 | 推定（計算） |
| 深い雪の山越え（ラバ） | Marcy の隊が Fort Bridger 付近から Fort Massachusetts（New Mexico）まで、25 日の予定が **51 日**かかった。距離は 634 mi とする一般向けの本がある | 1857-11〜1858-01 | https://text-message.blogs.archives.gov/2017/11/14/... （§1.1 と同じ） ; 距離は historynet.com の記事（検索結果に 2 件あり、どちらかは確定できない。https://historynet.com/wild-west-settlers-guide/ か https://historynet.com/?p=13784466） | 中（日数）、低（距離） |
| 深い雪の速さの比 | 25 ÷ 51 = **約 0.49**。634 mi ÷ 51 日 = 約 12 mi/日 | 上の行からの計算 | 推定（計算） |
| 冬の陸軍の荷 | 冬の補給の隊はふつうラバの隊で、1 隊 20 台 | 1864–65 年冬 | G. M. Dodge の回想（検索要約。ページの特定なし） | 低-中 |
| 冬の運送の危険（Platte 路） | Plattsmouth から Denver へ向かった運送隊が寒さで馬 4 頭を失い、男 2 人が凍死しかけた | 1861-02 | J. E. Johnson, *Huntsman's Echo* 1861-02-21。https://history.nebraska.gov/publications_section/winter-travel-by-joseph-e-johnson/（抜粋） | 中 |
| Atchison 近くの吹雪 | Atchison を出て 2 晩目に吹雪。ところどころ雪の深さ 2–5 ft。Denver の干し草が $75/ton。多くの馬と牛が飢えた | 年不明 | Root, *The Overland Stage to California*。https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0316.htm（抜粋） | 低-中 |

### 1.4 冬に閉じた（または通りにくかった）区間

全体として、**駅馬車と郵便は冬も通っていた**（Overland Trail の毎日の郵便、1861〜）。「閉じる」のは主に**牛の大きな隊**と**山の一部区間**。

| 区間 | 内容 | 時期 | 出典 | 信頼度 |
|---|---|---|---|---|
| Wasatch：Big Mountain（Fort Bridger〜Salt Lake の最後の峠） | 1860–61 年の冬、Pony Express は Big Mountain を越えられず、Echo Canyon の口から Weber 川〜Rockport〜Parleys Park〜Parleys Canyon を通った | 1860–61 年冬 | https://utahrails.net/echo-to-salt-lake-1847-1914.html ; https://overlandtrail.substack.com/p/chapter-27-through-echo-canyon-to（抜粋） | 中 |
| 同上 | 1860-01：Weber と市の間の大雪で東からの郵便が 1 日遅れた。Parley's Park 経由が冬の最良の道として選ばれた | 1860-01 | 同上（Journal History の引用） | 中 |
| 同上（駅馬車の道） | 駅馬車ははじめ Echo Canyon〜Weber 川〜Rockport を通り、1861 年には Silver Creek Canyon 経由になった | 1861〜 | 同上 | 中 |
| 同上（雪の深さ） | 遅れた隊が山で深い雪に捕まった。Big Mountain の東側で雪 7 ft、Echo Canyon にも吹きだまり | 年不明 | BYU 修士論文 *Freighting Between the Missouri River and Utah, 1847–1869*。https://scholarsarchive.byu.edu/context/etd/article/6146/viewcontent/Freighting_Between_the_Missouri_River_and_Utah___1847_1869.pdf（OCR の断片） | 中-低 |
| 同上（遅い隊の損失） | Hooper and Williams の貨物隊：Big Mountain に雪が降り、牛の損失が大きかった | 1855 | https://history.churchofjesuschrist.org/chd/organization/pioneer-company/hooper-and-williams-freight-train-1855（抜粋） | 中 |
| South Pass・Wasatch（参考） | 1850 年代、South Pass、Wasatch、Utah 北西部、Nevada 北東部、Sierra Nevada の冬の大雪が、郵便の荷車とラバ隊を何度も足止めし、何か月もの遅れになった | 1850 年代 | https://about.usps.com/who/profile/history/overland-mail.htm（抜粋） | 中 |
| Platte 路（参考） | 1852 年：平原の大雪で、郵便は Laramie を 11 月ではなく **1-12** に出て、2-04 に着いた | 1852–53 年冬 | https://utahrails.net/u-s-mail-in-utah-1850-1869.html（抜粋。ページの特定はやや不確か） | 中-低 |
| Salt Lake の郵便（参考） | ある契約（S. B. Miles、Utah 戦争の後）は「冬は毎月、荷馬で。4 月〜12 月は 4 頭立ての駅馬車で」運ぶとした | 1858 ごろ | https://utahrails.net/u-s-mail-in-utah-1850-1869.html（抜粋。どの区間の契約かは確認できず） | 中-低 |
| Laramie 平原・Bridger 峠 | Fort Halleck（Elk Mountain のふもと、標高約 8,000 ft）は「1 年のうち何か月も」冬の強風で荒れる。前の年の 7-04 に大雪 | 1860 年代 | https://www.wyohistory.org/encyclopedia/fort-halleck-and-overland-trail（抜粋） | 中 |
| 同上（春の雪） | 1864 年は春の吹雪が駅馬車と移民を遅らせた。1864-03-27 の日記「この季節で最悪の雪嵐の一つ」 | 1864-03 | 同上（Finfrock の日記） | 中 |
| 同上（冬の駅馬車） | 1867-02 の吹雪で駅馬車が道を見失い、LaClede 駅の納屋の屋根の上に乗り上げた（New York Times の記事、二次引用）。駅馬車は 1 年中走った | 1867-02 | https://www.wyohistory.org/encyclopedia/overland-trail-wyoming（抜粋） | 中-低 |
| 同上（UP 線） | 1869-02〜03 に Laramie〜Rawlins が約 3 週間、1871-12〜1872-04 に Wyoming 全体が雪で止まった | 1869、1871–72 | 前作 §1.5 | 中 |
| Denver〜Central City の山道 | 雪は 11 月〜5 月にときどき降るが、6 in を超えることはまれで、そりが使えるほど残ることも少ない。**荷車の運送は冬じゅう続き**、道はしばしば乾いてほこりっぽかった。高い所の北斜面の吹きだまりは春遅くまで残った | 19 世紀の郡史（年は 1870–80 年代とみられる） | http://genealogytrails.com/colo/gilpin/histories.htm（抜粋） | 中 |
| 同上（1859–60 年） | 1859 年、Denver から Central への山道は「ほとんど通れない」状態だったが、急行便は 1860 年春まで続いた | 1859–60 | https://history.denverlibrary.org/sites/history/files/RealPioneersColorado.pdf（抜粋） | 中-低 |
| Cheyenne〜Fort Fetterman（参考・別の道） | 冬と春、雪と増水した小川でしばしば閉じた | 1870 年代 | https://www.wyohistory.org/encyclopedia/territorial-empire-trabings-and-their-freight（抜粋） | 中-低 |
| Smoky Hill 路（参考） | 1859 年春、Blue 兄弟の隊が吹雪で道を失い、飢えた（「飢えの道」） | 1859 年春 | https://www.kancoll.org/khq/1959/59_2_gower.htm ; https://elbertcountymuseum.org/wp-content/uploads/2014/01/smokyhill2013s.pdf（抜粋） | 中 |
| Denver の雪の月（現代） | Denver で雪が最も多いのは **3 月**、次が **4 月**。3–4 月で年の雪の約 35% | 現代の観測（1882〜） | https://www.weather.gov/bou/SeasonalSnowfall ; https://www.weather.gov/media/bou/March2024Climate.pdf（抜粋） | 中（1860 年代に当てはめるのは 推定） |

**読み方（推定）:**

- **完全に閉じる区間は記録に見つからなかった。** 駅馬車・郵便・ラバは冬も通った。ゲームでは「閉鎖」は**牛の隊だけ**に適用し、ラバと急行には「遅くなる＋えさが要る」で表すのが史実に近い。
- **Wasatch（Fort Bridger〜Salt Lake）** は冬の雪が最も深い区間。Big Mountain は冬に避けられた。
- **Laramie 平原〜Bridger 峠** は標高が高く風が強い。雪の封鎖は 2–3 月に起きやすい（1869 年の UP、1864 年 3 月の吹雪）。
- **Central City の山道** は冬も荷車が通った。3–4 月の雪が一番の問題（Front Range の雪は 3–4 月が最多）。

---

## 2. 春（おおよそ 3 月〜5 月、川は 6 月まで）

### 2.1 ぬかるみ

| 項目 | 内容 | 時期 | 出典 | 信頼度 |
|---|---|---|---|---|
| 解氷のあとは通れない | 準州時代の Nebraska の道は「道」というより踏み跡で、春に地面がとけるとたいてい通れなくなった。わだちが深くなって荷車が通れず、新しい道をつけ直した。移民はほぼいつも早春に Nebraska を通ったので、ぬかるみに苦しんだ | 1850–60 年代 | https://history.nebraska.gov/muddy-nebraska/（抜粋） | 中 |
| 牛はぬかるみに強い | 1,500–2,000 mi の長旅や、砂・ぬかるみのひどい道では、若い牛のほうがラバより耐える。固い道で穀物が買える所ならラバがよい | 1859 | Marcy, *The Prairie Traveler* 第 1 章。http://www.kancoll.org/books/marcy/machap01.htm（抜粋） | 中-高 |
| 砂地で牛を足した | 砂丘の区間では牛を足して引かせた | 1862 | Herman Lyon（§1.3） | 中 |
| 草が青くなるのは 4 月半ば | 前作 §2.1（NPS） | — | 前作 | 高（移民） |
| 春の吹雪 | 1864-03 の Overland Trail の吹雪（§1.4）。Denver は 3 月が最も雪が多い（現代、§1.4） | — | §1.4 | 中 |
| ぬかるみで何割遅れたか | **数字は見つからなかった** | — | — | 不明 |
| 重い荷車ほど遅れたか | **直接の記録は見つからなかった。** Marcy の「ぬかるみでは牛」と Lyon の「砂地で牛を足した」は、重い荷ほど引く力が要ったことを示す | — | 上の行 | 推定 |

### 2.2 増水と川の渡り

| 川・場所 | 内容 | 時期 | 出典 | 信頼度 |
|---|---|---|---|---|
| Platte 水系全体（現代の水文） | 雪どけで流れが増え、**5 月か 6 月**に最大になる。そのあと夏に向けて急に減り、年で最も少なくなる。雪どけと大雨のとき以外は、ひどい渇水や流れが止まる時期もある | 現代 | https://dnrweblink.state.co.us/CWCB/0/doc/170158/Page9.aspx ; https://pubs.usgs.gov/of/1981/1125/report.pdf（抜粋） | 中（1860 年代は 推定） |
| Platte（Fort Kearny） | 網の目のような流れと流砂で悪名高い。1866 年の地図に渡りやすい場所が示されている | 1866 | https://history.nebraska.gov/how-to-cross-the-platte-river-at-fort-kearny-1866/ ; https://history.nebraska.gov/crossing-the-platte-the-meanest-of-rivers（抜粋） | 中 |
| South Platte（Julesburg 付近） | 流砂の川底のため、渡りは「いつも問題」。7-24 付けの運送人の手紙：Julesburg の約 3 mi 上で川幅は半 mi 以上、岸から岸まで荷車の隊で埋まり、いくつもの隊が待っていた。春の増水で川があふれ、多くの移民が待っていた日記もある。牛を持つ男が 1 台 **$10** で渡すと申し出た | 1850–60 年代（年は不明） | BYU 修士論文（§1.4、OCR の断片） | 中-低 |
| South Platte（Upper California Crossing） | 幅 1 mi、深さは所により 2 ft。駅馬車・荷車・Pony Express が安全に渡れた | 1850 年代後半〜1860 年代 | https://twainsgeography.com/chapter/julesburg-wilderness/ ほか（抜粋） | 中-低 |
| North Platte（Casper 付近、参考） | 春〜初夏は雪どけで水が増え、冷たく速い流れで荷車・人・家畜が流された。予定どおりの移民は **6 月**、水が最も高いときに渡った。「この 11 日で 19 人がおぼれた」（Hardy の日記）。橋の通行料は 6 月が最も高く、夏に水が引いて浅瀬を渡る人が増えると下げた。Richard の橋は 1853 年 6 月末に 1 台 **$8** | 1850 年代 | https://wyohistory.org/encyclopedia/crossing-north-platte-river ; https://wyohistory.org/encyclopedia/reshaws-bridge（抜粋） | 中 |
| North Platte（Mormon の渡し、参考） | 増水のとき 1 台 **$3–5** | 1849 | https://www.nps.gov/places/mormon-ferry-1849-wyoming.htm（抜粋） | 中 |
| North Platte（Overland Trail の渡り） | Overland Trail が North Platte を渡る場所。増水のときは危険 | 1862–68 | Wyoming SHPO。https://wyoshpo.wyo.gov/index.php/programs/national-register/wyoming-listings/view-full-list/497-platte-river-crossing（抜粋） | 中 |
| Green River（Overland Trail の渡り） | 「浅瀬では渡れない。渡し船は**初夏の数か月**に Overland Stage 会社（持ち主）に大きな利益をもたらす」 | 年不明（1860 年代とみられる） | https://collections.lib.utah.edu/details?id=352330（抜粋） | 中-低 |
| Green River（移民の渡し、参考） | 5–7 月の最盛期は数日待つことがあった。渡し船 1 か所で 1 日約 **40 台**。Lombard の渡しでは 2–3 日待ち。料金は 1 台 **$3–16**（$3 と 1 頭 25¢ の例もある） | 1840–50 年代 | https://www.nps.gov/places/lombard-ferry-at-green-river.htm ; https://www.wyohistory.org/encyclopedia/lombard-ferry-green-river ; https://www.hmdb.org/m.asp?m=88473（抜粋） | 中 |
| Green River（低水期） | 浅瀬は季節によって、ある場所でだけ渡れた | — | https://www.hmdb.org/m.asp?m=90040（抜粋） | 中-低 |
| Loup Fork（Columbus） | 1858 年に陸軍のすすめで常設の渡し船。1860-01 の免許の料金表：馬か牛 2 頭の荷車 **$1.00**、馬 1 頭の荷車 75¢ | 1858–60 | https://www.nps.gov/places/columbus-loop-ferry.htm ; https://www.usgennet.org/usa/ne/topic/resources/OLLibrary/Platte/pages/hpcn0058.htm（抜粋） | 中 |
| Loup Fork の川底（参考） | 幅 13 rod、砂州が多く、岸も底も流砂 | 1847 | https://collections.lib.utah.edu/details?id=383812 付近（抜粋） | 中-低 |
| ミズーリ川 | 前作 §2.2 | — | 前作 | 中 |

**読み方（推定）:** 渡りの遅れが最も大きいのは **5 月下旬〜6 月**（雪どけの最大）。Green River と North Platte は渡し船しか使えず、数日待つことがある。South Platte は浅いが流砂で、増水期は隊がたまる。7 月後半からは水が引き、Green River も浅瀬で渡れる場所が出る。

---

## 3. 夏（7 月〜9 月）：乾いた区間

| 区間 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| Bitter Creek（Overland Trail、Bridger 峠の西〜Green River） | 川の水はアルカリが強く「人も家畜も害なしには飲めない」、駅の井戸も「ほとんど同じくらい悪い」（A. K. McClure、1869）。約 **60 mi** の「恐ろしい、どうにもならない砂漠」（*The Undeveloped West*）。牛追い人は「陸路の運送人の恐怖」と呼んだ。川の長さは約 80 mi | https://en.wikipedia.org/wiki/Bitter_Creek_(Wyoming) ; https://newamericandigest.org/overland-13/ ; https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0547.htm（抜粋） | 中 |
| 同上（駅ごとの水） | Black Butte 駅は水がアルカリで、料理人が味を隠すため燕麦を入れた。Salt Wells 駅は川の水が飲めず、手掘りの井戸 3 本。Point of Rocks 付近の泉は冷たくきれい | https://www.wyohistory.org/encyclopedia/overland-trail-wyoming（抜粋） | 中 |
| Red Desert の南縁（Bridger 峠〜Bitter Creek） | Dug Springs 駅は LaClede 駅の東 16 mi、Duck Lake 駅の西 13 mi。泉の下に穴を掘り樽を埋めて水をためた。Duck Lake は Washakie 駅の西 13 mi、Washakie は Sulphur Springs の西約 8 mi。駅の間はふつう 10–15 mi。陸軍は 1850 年代に、水・草・燃料がないので旅は難しいと見ていた | https://wyoshpo.wyo.gov/index.php/programs/national-register/wyoming-listings/view-full-list/813-dug-springs-station ; https://wyohistory.org/encyclopedia/rawlins-baggs-wagon-road（抜粋） | 中 |
| Smoky Hill 路（1865 年の宣伝） | 「5 mi ごとに流れる水がある。ただし Smoky Hill の源から Sand Creek までの **21 mi** を除く」。15 の駅に深さ 5–20 ft の大きな泉 | 1865（BOD 開業時の宣伝文。Kansas の新聞の再録あり） | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0390.htm 付近 ; https://ksgenweb-org.usgenwebsites.org/archives/1912/b/butterfields_overland_desp.html（抜粋） | 中-低（宣伝なので甘い可能性） |
| Smoky Hill 路（1859–60 年の調査） | Big Grove までは水が豊富。その先で水のない最長区間は **22 mi** だけ。木は少ないが野牛の糞が燃料になった | Gower, *Kansas Historical Quarterly* 1959。https://www.kancoll.org/khq/1959/59_2_gower.htm（抜粋） | 中 |
| Smoky Hill 路（1859 年夏の実際） | Colorado 東部の Republican 川は水たまりが少しあるだけ。Big Sandy Creek も一時的な川で、干上がった。Rocky Mountain News は「道がなく、木はほとんどなく、多くの場所で水がない」と書いた | USGS I-2639 パンフレット。https://pubs.usgs.gov/imap/i-2639/Pamphlet.pdf ; Gower（同上）（抜粋） | 中 |
| Platte（水は川底を掘る） | 1863 年、運送人は川底の砂に穴を掘らないと家畜に飲ませる水が取れなかった（川の名は抜粋になし） | https://digital.lib.ku.edu/islandora/object/ku-kansascollection%3A188/datastream/OCR/download（抜粋） | 中-低 |
| Platte（干上がる長さ） | 「川の 75 mi が干上がっていると聞いた。最も乾く季節には、ふつう約 125 mi が乾く」（Nebraska の Platte とみられる。年は 1864 年前後） | https://dnrweblink.state.co.us/CWCB/0/doc/170158/Page38.aspx（抜粋） | 中-低 |
| South Platte（Julesburg〜Denver） | 道はずっと川沿い。乾いた区間の mi 数の記録は**見つからなかった** | — | 不明 |
| Lodgepole Creek（Julesburg〜Cheyenne） | 半乾燥の高原を流れる「とても小さな川」。夏に干上がるかどうかの記録は**見つからなかった** | https://www.doc.surf/wiki/lodgepole-creek（Wikipedia 由来、抜粋） | 不明（地理は 中-低） |

**読み方（推定）:**

- **Bitter Creek（約 60 mi）** は季節を問わず水が悪い。ゲームでは「1 年中アルカリ区間」とし、夏（7–9 月）は家畜の消耗を増やす。
- **Smoky Hill 路** の乾いた区間は「最長 21–22 mi」が記録の値。ただし 1859 年夏は Big Sandy も干上がった。夏の後半（8–9 月）は乾いた区間が長くなるとするのは 推定（どれだけ長くなるかは 不明）。
- **Platte と South Platte** は夏に流れが切れても、川底を掘れば水が出た。乾いた区間の罰は小さくてよい（推定）。

---

## 4. 秋：雪の前に山を越える期限

| 項目 | 内容 | 時期 | 出典 | 信頼度 |
|---|---|---|---|---|
| 手押し車隊の惨事 | Willie 隊と Martin 隊は 8 月中旬〜下旬に Florence（Omaha）を出て、**10-19** の吹雪で Wyoming 中部（Sweetwater）に閉じ込められた。「安全に越えられる出発の期日はすでに過ぎていた」 | 1856 | https://en.wikipedia.org/wiki/Willie_and_Martin_handcart_companies ; https://saintsbysea.byu.edu/static/articles/WeatherDisasterAndResponsibility.pdf（抜粋） | 高（出来事）、中（解釈） |
| Utah 遠征 | 11 月の最初の 3 週間、Ham's Fork〜Fort Bridger の雪の中で家畜のほとんどが死んだ | 1857 | §1.1 | 中-高 |
| 教会の隊（往復隊）の予定 | 1868 年の Brigham Young の手紙：隊は鉄道の終点に **7 月半ば**に着くよう Utah を出る | 1868 | https://heritage.uen.org/companies/Wc4c194dd1f0ef.shtml 付近（抜粋） | 中 |
| 教会の隊が Salt Lake に着いた最後の日 | 1866 年 **10-22**（Abner Lowry 隊。Jenson の表）、1868 年 **9-25** | 1866、1868 | https://history.churchofjesuschrist.org/chd/organization/pioneer-company/abner-lowry-company-1866 ; https://heritage.uen.org/companies/1848.shtml（抜粋） | 中 |
| 遅い貨物隊の例 | Soren Christoffersen の貨物隊：牛の多くが平原で死に、荷車 2 台を Fort Bridger に残した。Salt Lake 着 **10-13** | 1864 | https://history.churchofjesuschrist.org/chd/organization/pioneer-company/soren-christoffersen-freight-train-1864（抜粋） | 中 |
| 着いた日の例（前作） | McCann の貨物隊 1865-10-16、Wright-Godbe 1861-10-17 に Salt Lake 着 | — | 前作 §2.1 | 中 |
| 雪で全滅した例 | Montana へ小麦粉を運ぶ牛の隊が大雪に捕まり、牛がすべて飢えと寒さで死んだ（月は不明） | 1865–70 ごろ | https://mendonutah.org/history/cv/early-his/63.htm（抜粋） | 中-低 |
| South Pass の夏の雪（参考） | ほとんどの人が真夏でも South Pass で地面の雪を見た | — | https://www.britannica.com/topic/Oregon-Trail/The-journey（抜粋） | 中 |
| Majors の営業期の終わり | 1860 年は 10-13 まで（前作 §2.1） | 1860 | 前作 | 中-低 |

**読み方（推定）:**

- 山の区間（Bridger 峠〜Green River〜Fort Bridger〜Salt Lake）は **10 月半ばまでに越え終える**のが目安。10 月後半から雪の危険があり（1856 年は 10-19）、**11 月は牛の隊には危険**（1857 年）。
- 平原（Platte 路、South Platte 路）は 11 月まで牛の隊が動いた（前作 §2.1「5 月〜11 月」）。

---

## 5. 季節の運賃の差（冬の割増）

| 項目 | 内容 | 時期 | 出典 | 信頼度 |
|---|---|---|---|---|
| 冬の Denver 行きの運賃 | 冬の Denver までの運賃は **10–12¢/lb**。牛の運送のふつうの運賃は 100 mi ごとに 100 lb あたり約 $1 | 1860 年代（年は特定されていない） | D. P. Rolfe の回想（1900）。https://utahrails.net/freight-wagons-rolfe.html（抜粋） | 中-低 |
| ふつうの運賃（比べる値） | ふつうの運賃 9¢/lb（1864 年の封鎖で 25¢ に上がる前） | 1864 | 前作 §1.0（Root） | 中 |
| 割増の比 | 10–12 ÷ 9 = **約 1.1–1.35 倍** | 上の 2 行からの計算（年と出発地がそろっていない） | 推定 |
| 冬の干し草 | 厳しい冬に Denver で干し草 $75/ton（Root、年不明）。1864 年 12 月末、Denver の東で運送人に $100/ton。駅馬車時代の干し草はふだん $15–40/ton | 1860 年代 | Root。https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0316.htm ; 前作 §1.0 ; ふだんの値は Root の別の章（ページの特定なし） | 低-中 |
| 冬と夏の運賃（参考・期間外） | Denver から Leadville への荷車の運賃は夏ふつう $50/ton、冬はそれより「ずっと高い」 | 1878–80 ごろ | https://pubs.usgs.gov/sim/2004/2820/pdf/LeadvilleMapPrint.pdf（抜粋） | 低（期間外） |

---

## 6. ゲーム用の値の提案（まとめ）

**前提:** 夏の基準の速さは、牛 12–15 mi/日、ラバ約 16 mi/日（§1.3）。下の「速さ係数」はその倍率。特に書いていない限り、**係数の値そのものはすべて推定**で、根拠の欄に元になった記録を書いた。

### 6.1 月ごとの速さ係数とえさ（平原の道：Platte 路、South Platte 路、Lodgepole Creek、Smoky Hill 路）

| 月 | 牛の係数 | ラバの係数 | 急行の係数 | 草（放牧） | 根拠 | 信頼度 |
|---|---|---|---|---|---|---|
| 1 月 | 0.5（長距離は勧めない） | 0.75 | 0.87 | なし（雪の下）→ えさが要る | 急行 0.87 は郵便の契約（20/23 日）。深い雪の 0.49（Marcy）と急行 0.87 の間をラバ、下側を牛とした | 急行 中、他は 推定 |
| 2 月 | 0.5 | 0.75 | 0.87 | なし → えさ | 同上。1861-02 の Platte 路の凍死（Johnson） | 推定 |
| 3 月 | 0.6 | 0.8 | 0.9 | なし（古い草は尽き、新しい草はまだ）→ えさ | 解氷のぬかるみ（Nebraska）、3 月の雪（Denver・1864 年 Overland） | 推定 |
| 4 月 | 0.75 | 0.9 | 1.0 | 4 月半ばから少し（前作）→ 前半はえさ | 草は 4 月半ば。ラバ隊は 4 月出発（前作） | 中（草の時期）、係数は 推定 |
| 5 月 | 0.9 | 1.0 | 1.0 | あり | 牛の隊の出発（前作）。ぬかるみが残る | 推定 |
| 6 月 | 1.0 | 1.0 | 1.0 | あり | 道は乾くが、川の渡りが最も遅れる（§6.3） | 推定 |
| 7 月 | 1.0 | 1.0 | 1.0 | あり | — | 推定 |
| 8 月 | 1.0 | 1.0 | 1.0 | あり（乾いた区間は少ない、§6.4） | — | 推定 |
| 9 月 | 1.0 | 1.0 | 1.0 | あり（同） | — | 推定 |
| 10 月 | 1.0 | 1.0 | 1.0 | 枯れ草（立ったまま乾いた草）で足りる | Marcy、Latham（枯れ草で太る） | 中（草）、係数は 推定 |
| 11 月 | 0.8 | 0.9 | 0.9 | 枯れ草。雪の日はえさ | 牛の運送期の終わり（前作）。急行は 23 日契約の月（どの 4 か月かは書かれていないので 11–2 月と推定） | 推定 |
| 12 月 | 0.5（長距離は勧めない） | 0.75 | 0.87 | なし（雪の下）→ えさ | 1 月と同じ | 推定 |

**草がないときのえさ（1 頭 1 日）:**

| 動物 | 干し草 | 穀物（トウモロコシ・燕麦・大麦） | 根拠 | 信頼度 |
|---|---|---|---|---|
| ラバ | 14 lb | 9 lb | 1861 年の陸軍の規定 | 中 |
| 馬（急行・駅馬車） | 14 lb | 12 lb | 同上 | 中 |
| ラバ・馬（干し草がなく穀物だけ） | 0 | ラバ 15 lb、馬 18 lb | 1863 年の Meade の命令 | 中 |
| 牛 | 14 lb | 9 lb | 牛の記録がないので、ラバの規定を当てはめた（少なめの値） | 推定 |
| 荷車で運ぶ分（行軍） | — | 約 10 lb/頭（平均） | Meade の命令（行軍中に運んだ量） | 中 |

### 6.2 閉じる区間・遅くなる区間（山の道）

| 区間 | 牛 | ラバ・急行 | 月 | 根拠 | 信頼度 |
|---|---|---|---|---|---|
| Fort Bridger〜Salt Lake（Echo Canyon・Wasatch） | **閉じる**（12–3 月） | 係数 0.5、えさが要る | 12 月〜3 月。10 月後半〜11 月は「危険」（係数 0.8、雪の日は止まる） | Big Mountain は冬に通れず（1860–61）、7 ft の雪、1855 年・1857 年の損失。係数 0.5 は Marcy の深い雪の値 | 中（冬に難しいこと）、月と係数は 推定 |
| Overland Trail（Laramie 平原〜Bridger 峠〜Green River） | **閉じる**（12–3 月） | 係数 0.6、えさが要る | 12 月〜3 月（雪の封鎖は 2–3 月に多い） | Fort Halleck の冬の風、1864-03 の吹雪、1867-02 の吹雪、1869-02〜03 の UP の封鎖。駅馬車は冬も走った | 中（出来事）、月と係数は 推定 |
| Denver〜Central City の山道 | 開いている。係数 0.7（3–4 月）、0.8（12–2 月） | 開いている。係数 0.8（3–4 月）、0.9（12–2 月） | 1 年中通れる | 荷車の運送は冬じゅう続き、雪は 6 in を超えることがまれ（郡史）。Front Range の雪は 3–4 月が最多（現代） | 中（通れること）、係数は 推定 |
| Platte 路・South Platte 路・Lodgepole Creek・Smoky Hill 路 | §6.1 の係数（1–2 月・12 月は長距離を勧めない） | §6.1 の係数 | — | 平原では閉鎖の記録は見つからない。冬の運送は危険だが行われた | 推定 |

### 6.3 川の渡りの遅れ

| 渡り | 増水期（5 月下旬〜6 月） | 7 月後半〜10 月 | 冬 | 根拠 | 信頼度 |
|---|---|---|---|---|---|
| Green River（Overland Trail） | 渡し船のみ。待ち 2–3 日（最大「数日」）。料金 $3–16/台 | 浅瀬を探せば渡れる（待ち 0–1 日） | 不明（氷の上を渡ったという記録は見つからなかった） | 移民の渡し（40 台/日、2–3 日待ち）、「初夏は浅瀬で渡れない」 | 中（待ちと料金）、月の区切りは 推定 |
| North Platte（Overland Trail の渡り） | 待ち 1–2 日（推定）。渡し料金 $3–8/台（1850 年代の他の渡しの値） | 浅瀬で渡れる | 不明 | 6 月が最も危険で料金も最高（Casper 付近） | 中（6 月が最悪）、日数は 推定 |
| South Platte（Julesburg） | 待ち 0.5–1 日（推定）。手助けに $10/台の例 | 流砂だけ（待ち 0） | 不明 | 「岸から岸まで荷車で埋まり、いくつもの隊が待った」 | 中-低 |
| Platte（Fort Kearny 付近） | 待ち 0.5 日（推定） | 待ち 0 | 不明 | 流砂と網の目の流れ | 推定 |
| Loup Fork（Omaha〜Columbus） | 渡し船 $1/台（2 頭立て）。待ちは 不明 | 同じ | 不明 | 1860 年の料金表 | 中（料金） |
| ミズーリ川（Omaha） | 前作 §2.2 | — | 渡し船は止まり氷の上を渡る | 前作 | 中 |
| 重い荷車の追加の遅れ | 待ち時間 ×1.5（推定。記録なし） | 同じ | — | Marcy（ぬかるみ・砂では牛）、Lyon（砂地で牛を足した）から方向だけ | 推定 |

### 6.4 乾いた区間

| 区間 | 長さ | 月ごとの変化 | 根拠 | 信頼度 |
|---|---|---|---|---|
| Bitter Creek（Bridger 峠の西〜Green River） | 約 60 mi（水はあるがアルカリ） | 1 年中。7–9 月は家畜の消耗を増やす（推定） | McClure 1869、*The Undeveloped West* | 中（長さと水質）、季節の差は 推定 |
| Red Desert の南縁（Sulphur Springs〜LaClede） | 駅の間 8–16 mi。泉と掘った井戸 | 夏の差は 不明 | Wyoming SHPO | 中 |
| Smoky Hill 路（Smoky Hill の源〜Sand Creek/Big Sandy） | 最長 21–22 mi | 8–9 月はもっと長い（推定。Big Sandy が干上がった 1859 年の例。長さは 不明） | 1865 年の宣伝、Gower 1959、USGS | 中-低 |
| Platte 路・South Platte 路 | 乾いた区間なし（川底を掘れば水） | 8–9 月は水を得るのに少し時間がかかる（推定） | 1863 年の「川底に穴」、「75–125 mi が乾く」 | 中-低 |
| Lodgepole Creek | 不明 | 不明 | — | 不明 |

### 6.5 冬の運賃

| 項目 | 値 | 根拠 | 信頼度 |
|---|---|---|---|
| 冬（12 月〜3 月）の運賃の倍率 | 約 1.1–1.35 倍 | Rolfe の冬の運賃 10–12¢/lb と、ふつうの 9¢/lb（Root）の比 | 推定（元の値は 中-低） |
| 冬の干し草の値段 | ふだん $15–40/ton → 厳しい冬に $75–100/ton | Root、前作 §1.0 | 低-中 |

---

## 7. 見つからなかったもの・次に見るべき資料

1. **役牛の 1 日のえさの量**（期間の資料）。陸軍の規定は馬とラバだけ。牛の量は Quartermaster の報告か、Majors, *Seventy Years on the Frontier*、Walker, *The Wagonmasters* を見る必要がある。
2. **冬の荷車の速さの直接の記録**（ラバの隊が冬に Platte 路を何日で走ったか）。今回の係数は駅馬車の郵便の契約（0.87）と Marcy の山越え（0.49）から作った推定。
3. **Echo Canyon、Bridger 峠、Central City の山道が閉じた正確な月**。見つかったのは「冬に Big Mountain を避けた」「冬も荷車が通った」という記録だけで、何月から何月まで閉じたかの記録はない。Deseret News、Rocky Mountain News、Central City の新聞を直接読む必要がある（どれもこの環境からは開けなかった）。
4. **春のぬかるみでどれだけ遅れたか、重い荷車がどれだけ余計に遅れたか**。検索の上限に達して、それ以上探せなかった。
5. **South Platte・Green River・North Platte の渡りの、期間内（1865–71）の待ち時間と料金**。Green River については Adrian Reynolds, "The Green River Ferry, Ford, and Stage Station," *Annals of Wyoming* 34-2（1962）が最有力。
6. **Lodgepole Creek と South Platte 路の夏の水**（乾いた区間が何 mi あったか）。
7. **冬の運賃の割増の、期間内で年と区間がはっきりした値**。Rolfe の 10–12¢/lb は年が書かれていない。BYU の修士論文（*Freighting Between the Missouri River and Utah, 1847–1869*）の本文で Utah 行きの値を探すとよい。
8. **ページを開けなかったサイト**（もし許可されれば読むべきもの）：`wyohistory.org`（Overland Trail、Fort Halleck、Green River の渡り）、`usgennet.org`（Root の本の全文）、`scholarsarchive.byu.edu`（上の修士論文）、`kancoll.org`（Marcy の本、Gower の論文）、`quod.lib.umich.edu`（1861 年の陸軍の規定の全文）。
