# 行商人の生活費と重い鉄製品（UP 回廊、1865–1871）：食料・宿と食事・賃金・通行料・鉄と機械

2026-12-03 作成。`up-corridor-1865-1870.md` と `outfits-and-town-character.md` の続編で、書式もそれに合わせる。数値には必ず出典（URL か書名）と信頼度（high / medium / low）を付ける。出典がないものは **UNKNOWN**（見つからない）か **ESTIMATE**（推定。導き方を書く）と明記する。**derived** は出典の数値から計算したもの。

想定するプレイヤー：自分の荷車を持ち、雇い人のいない一人旅の行商人。

## 方法と注意

- **ネットワークの制限:** 今回もページを直接取得できなかった。`www.nps.gov`、`en.wikipedia.org`、`web.stanford.edu`、`www.frontierlife.net`、`www.washington.edu` は名前解決に失敗し、`archive.org`、`www.gutenberg.org`、`fraser.stlouisfed.org`、`usgennet.org` も接続できなかった。下の数値はすべて**検索結果の抜粋**（ページ本文の引用か要約）から取っている。本文全体は読んでいないので、信頼度は 1 段下げてある。
- **年代のずれに注意:** 生活費の資料は 1850 年代（移民）と 1870–80 年代（鉄道の観光案内）に偏っていて、1865–70 年ちょうどの値は少ない。時代の外の値は「参考」と書いて年を明記した。
- **通貨:** 特に断りがなければグリーンバック（紙幣ドル）。金貨建てと明記された値だけ「金」と書く（1869 年の金のプレミアムは平均 +32.9%。前作 §1.1）。
- **除外した値:** 検索で出た「Omaha のチームスター $25/月と食事付き、日雇い $1.75–3/日」は **1888 年**の Omaha の新聞の値だったので使わない（https://history.nebraska.gov/plenty-of-work）。

---

## 0. 要約（ゲームに使う主要な数値）

| 項目 | 値 | 場所・年 | 信頼度 | 出典（詳細は各節） |
|---|---|---|---|---|
| 陸軍の 1 日の糧食（1 人） | 豚肉かベーコン 12 oz、小麦粉 18 oz（または堅パン 12 oz）、豆 2.4 oz、コーヒー豆（生）1.6 oz、砂糖 2.4 oz、塩 0.6 oz ほか | 1861 年の陸軍規則（戦後も基本は同じ） | medium-high | §1.1 |
| 旅の食料の重さ | 1 人 1 日 **約 2.3–2.6 lb**（週 16–18 lb） | derived | medium | §1.2 |
| 1 日の食費（ミズーリ川の値段） | **約 20–35¢/日**（中央値 25¢） | Omaha、1866–70 | ESTIMATE | §1.3 |
| 1 日の食費（Denver） | **約 50–70¢/日**（1864–65 年の封鎖時は $1 超） | Denver、1865–67 | ESTIMATE | §1.3 |
| 1 日の食費（Salt Lake、鉄道の前） | **約 70–90¢/日**（小麦粉は安いが、ベーコン 75¢/lb・コーヒー 80¢/lb） | Salt Lake、1860 年代 | ESTIMATE（元の値は low） | §1.3 |
| 宿場・駅の食事 1 回 | 駅馬車の駅で $1.50–2（1864）。UP の食堂で $1–1.50（1869） | Platte 街道 / UP 沿線 | medium | §2.1 |
| Denver の週ぎめの食事 | $25（**金**、寝床は別）| 1865 | low-medium | §2.1 |
| Salt Lake の Townsend House | 部屋 50¢–$1/日、食事 $8/週 | 1869 年以降（広告の年は不明） | low | §2.1 |
| 牛追い（bullwhacker）の賃金 | $65/月（往復）、片道で解雇なら $75（食事付き） | 1865 | medium | §2.2 |
| 人と自分のチームの日当（UP の整地） | 人だけ $3/日、**人とチームで $8–10/日** | ユタ、1868–69 | medium-high | §2.2 |
| 渡し船・有料橋 | 1 台 $1–6（Platte の橋）、$3–16（Green River の渡し。春は $20 も） | 1850s–60s | medium | §3.2 |
| 棒鉄（最上級、米国産） | $146/ton（1865 年のピーク）→ $75/ton（1870） | 東部 | medium | §4.1 |
| 平原越しの機械の運賃 | 10–40¢/lb | ミズーリ川 → コロラド、1860 年代 | medium | §4.3 |
| 10 スタンプの製錬機（stamp mill） | $8,000（サンフランシスコ渡し） | Salt Lake の新聞、1870-11 | medium | §4.3 |

**結論（先に）:**
1. 一人の行商人の生活費は、旅の途中で **1 日 25¢（東）〜 70¢（西）**、町に泊まると **1 日 $1.50–4** とするのが妥当（§1、§2）。
2. 行商人が出すべき純益の目安は、**月 $150–300（1 日 $5–10）**。人と自分のチームを UP の整地に貸せば 1 日 $8–10 稼げたので、それより大きく下回るなら行商をする理由がない（§2.3）。
3. 「鉄と機械」を 1 つの抽象的な交易品にするのは妥当。ただし買う町は限られ（鉱山の町が中心）、重さあたりの値段が低いので「運賃に負けやすい品物」として設計する（§4.5）。

---

## 1. 旅の食料

### 1.1 陸軍の糧食（基準）

1861 年の陸軍規則（Revised Army Regulations）の 1 人 1 日分。戦後（1865–70）も基本の量は同じだった。

| 品目 | 1 人 1 日 | 100 人分の規定 | 出典 | 信頼度 |
|---|---|---|---|---|
| 肉 | 豚肉かベーコン 12 oz、または塩漬けか生の牛肉 20 oz | — | https://www.nps.gov/fosc/forteachers/cookrations.htm ; https://essentialcivilwarcurriculum.com/federal-army-rations.html（検索抜粋） | medium-high |
| パン | 小麦粉かパン 18 oz、または堅パン 12 oz、またはトウモロコシ粉 18 oz | — | 同上 | medium（1861-08 の法律で戦時中は 22 oz に増やした、という記述もある。未確認） |
| 豆とえんどう | 約 2.4 oz | 15 lb | 同上 | medium |
| 米かホミニー | 約 1.6 oz | 10 lb | 同上 | medium |
| コーヒー | 生豆 1.6 oz（焙煎済みなら 1.3 oz） | 生 10 lb、焙煎 8 lb | 同上 | medium-high |
| 砂糖 | 2.4 oz | 15 lb | 同上 | medium-high |
| 塩 | 0.6 oz | 3.75 lb | 同上 | medium-high |
| 酢 | — | 4 qt | 同上 | medium |
| 行軍中の糧食 | 堅パン 1 lb、塩漬け豚 0.75 lb（または生肉 1.25 lb）、砂糖、コーヒー、塩 | — | 同上 | medium |

### 1.2 民間の旅（移民・貨物業者）

| 資料 | 内容 | 1 日あたり（derived） | 出典 | 信頼度 |
|---|---|---|---|---|
| Marcy『The Prairie Traveler』（1859） | 大人 1 人、ミズーリ川 → カリフォルニア 110 日分：小麦粉 150 lb（または同量の堅パン）、ベーコンか豚肉 25 lb（ほかに生きた牛を連れて行き肉を補う）、コーヒー 15 lb、砂糖 25 lb、ふくらし粉、塩、こしょう | 小麦粉 1.36 lb、ベーコン 0.23 lb（+牛肉）、コーヒー 0.14 lb、砂糖 0.23 lb | https://gutenberg.org/files/23066/23066-h/23066-h.htm（検索抜粋。小麦粉 150 lb と「25 lbs.」までは確認。残りは書名の通説） | medium |
| 別の旅の手引き（1 人 100 日分） | 小麦粉 50 lb、トウモロコシ粉 25 lb、クラッカーか堅パン 50 lb、ハム 50 lb、ベーコン 25 lb、ほかにコーヒー、砂糖、米、豆 | 穀物 1.25 lb、肉 0.75 lb | https://collections.lib.utah.edu/details?id=308962（出典の本と年は不明） | low |
| 牛追いの食事 | 昼と夜にベーコン、豆、ブラックコーヒー、重いパン | — | 検索要約（historynet ほか） | medium |
| UP 沿線の駅の食事 | 「堅パンとベーコン」を急いで食べる（Reed、1860 年代後半のネブラスカ南部） | — | https://www.gutenberg.org/ebooks/79941（検索抜粋） | medium |

**ゲーム用の 1 日の食料（ESTIMATE、陸軍の糧食と Marcy の中間）:** 小麦粉 1.25 lb、ベーコン 0.75 lb、豆 0.15 lb、コーヒー 0.1 lb、砂糖 0.15 lb、塩など少々。合計 **約 2.4 lb/日**。1 か月で約 72 lb。荷車の積載（6,000 lb）から見れば小さいが、「食料」を交易品と共有するなら 1 週間で 17 lb 減る、という計算にできる。

### 1.3 1 日の食費の見積もり（ESTIMATE）

1 日の量は上の「ゲーム用」を使った。値段の根拠は表の下に書く。

| 品目（1 日量） | ミズーリ川（Omaha、1866–70） | Denver（1865–67、平時） | Salt Lake（鉄道の前） |
|---|---|---|---|
| 小麦粉 1.25 lb | 4–5¢/lb → 5–6¢ | 15¢/lb → 19¢ | 6–10¢/lb → 8–12¢ |
| ベーコン 0.75 lb | 15–20¢/lb → 11–15¢ | 30–35¢/lb → 23–26¢ | 75¢/lb → 56¢ |
| 豆 0.15 lb | 4–6¢/lb → 1¢ | 約 20¢/lb → 3¢ | 約 10¢/lb → 1.5¢ |
| コーヒー 0.1 lb | 25–35¢/lb → 3¢ | 40–50¢/lb → 4–5¢ | 80¢/lb → 8¢ |
| 砂糖 0.15 lb | 12–20¢/lb → 2–3¢ | 30–35¢/lb → 5¢ | 50¢/lb → 7.5¢ |
| 塩など | → 0.5¢ | → 1¢ | → 0.5¢ |
| **合計** | **約 23–29¢/日** | **約 55–60¢/日** | **約 80–85¢/日** |

値段の根拠:
- **ミズーリ川:** 町の小売値は見つからなかった（**UNKNOWN**）。1870 年の全米の小売値の一覧（教材。砂糖 10¢、小麦粉 4¢/lb）と、Chicago の生きた豚の卸値（1867–68 年に $5.75–8.65/100 lb。FRED M04008US16980M275NNBR）からベーコン 15–20¢ を推した。**ESTIMATE**。
- **Denver:** 小麦粉は 1865 年春の $15–20/100 lb（前作 §6、Root）。ほかの品目は「ミズーリ川の値段＋運賃 12–16¢/lb」（前作 §4）で計算した。**ESTIMATE**。1864-10 の封鎖時は小麦粉 $24/100 lb（Central City は $40）で、1 日 $1 を超えたとみられる。
- **Salt Lake:** ベーコン 75¢、コーヒー 80¢、ハム $1/lb は旅行記『The Dead Sea of America』の抜粋（年は不明。おそらく 1860 年代）。砂糖 50¢ は https://historytogo.utah.gov/pioneers-cost-living/（年は不明）。ユタの小麦粉は地元産で安い（前作 §4.1）。元の値が low なので、合計も low。
- **鉄道の後（1869–70）:** 西の町の値段はミズーリ川の値段＋鉄道運賃に近づいたはずで、1 日 35–45¢ 程度とみる（**ESTIMATE**。鉄道運賃の具体値は未確認）。
- **陸軍の糧食の換算値（参考）:** 休暇中の兵士の糧食を現金で払う値は、1880 年代に 1 日 25¢（勤務中は 30¢）。https://law.counselstack.com/opinion/mckenna-v-united-states-cc-1888 。時代の外だが、東部の 1 日の食費 25¢ という見積もりと合う。1865 年の一般命令第 88 号にも換算値があるが、額は抜粋に出なかった（**UNKNOWN**）。

---

## 2. 町での暮らしと賃金

### 2.1 宿と食事

| 町 | 項目 | 値 | 年 | 出典 | 信頼度 |
|---|---|---|---|---|---|
| Omaha | ホテル・下宿の値段 | **UNKNOWN**。Herndon House（1858 年開業、のち International Hotel）の宿帳（1865-03〜1866-06）が Nebraska 州歴史協会にあるが、原本は所蔵外。1867 年に向かいに Cozzens House が 60 日ほどで建った | 1865–67 | https://history.nebraska.gov/collection_section/herndon-house-omaha-neb-rg3034am/ ; https://historicomaha.com/chap15.htm | — |
| Platte 街道の駅馬車の駅 | 食事 1 回 | $1.50–2（Denver の 60 mi 下流で $2、1864-10） | 1860 年代前半–1864 | https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0161.htm（Root、検索要約） | medium |
| Denver | 週ぎめの食事（board） | **$25（金）**。寝床は含まない。仕事がすぐ見つからないと貯えが消える、という話 | 1865 | Charles E. Young『Dangers of the Trail in 1865』第 4 章（https://gutenberg.org/files/27077/27077-h/27077-h.htm、検索要約） | low-medium（本文で未確認。回想録は 1912 年刊） |
| Denver | 卵 | $1.25–1.50/dozen（1861）。1867 年まで $1 を下らなかった（家計簿） | 1861、1867 | https://collections.lib.utah.edu/details?id=383487（検索抜粋） | low-medium |
| Central City | ホテル | Connor House（1865 年の広告）、St. Nicholas、Keystone House があった。値段は **UNKNOWN** | 1865–66 | https://digital.denverlibrary.org/nodes/view/1207684 | —（存在は medium） |
| コロラドの鉱山 | 労働者の食事 | $6/週（OCR が崩れていて、年も場所も不確か） | 不明 | https://collections.lib.utah.edu/details?id=308852 | low |
| コロラドの鉱山 | 4 人以上で自炊すると | 1 人 $3/週で十分に食べられる | 1859–60 年ごろ（National Wagon Road Guide） | 同上 | low（時代が早い） |
| Cheyenne | 宿と食事 | **UNKNOWN**。生活費の手がかりは、牛乳 20¢/qt、薪 $8.75/cord、製材 $60–100/1,000 ft（年は不明の写真説明） | 1867–69？ | https://wyomingtalesandtrails.com/chey69.html | low |
| Julesburg（1867 年の終点の町） | 宿と食事 | **UNKNOWN**。始まりは「男 40 人、女 1 人、テント 4 張り、建てかけの食堂 1 軒」 | 1867 | https://historicalmarkerproject.com/markers/HM1IOE_transcontinental-railroad_Julesburg-CO.html | — |
| Laramie、Benton ほか終点の町 | 宿と食事 | **UNKNOWN** | 1868 | — | — |
| UP 沿線の食堂（eating house） | 食事 1 回 | $1–1.50（New York Times、1869-06。記者は「法外」と書いた）。Crofutt の案内では主な駅で $1（年は不明）。CP 側は 75¢ | 1869– | https://www.uen.org/transcontinentalrailroad/downloads/G8FromStageRailroadTravel.pdf ; https://twain.lib.virginia.edu/roughingit/map/rrcrofut.html（検索抜粋） | medium |
| Salt Lake | Townsend House（1869-11 に新館を開いた） | 部屋 50¢–$1/日、食事 $8/週 | 広告の年は不明（1869 年以降） | https://collections.lib.utah.edu/ark:/87278/s62n5hn9（検索抜粋） | low |
| Salt Lake | 別の宿の広告 | 家具つきの部屋 $3.50–5/週（湯と風呂つき） | 年は不明（1870 年代か） | 同上の検索結果 | low |
| Salt Lake（参考、時代の外） | Walker House | $3/日（食事込み） | 1878 | Strahorn『To the Rockies and Beyond』（検索抜粋） | medium |
| Salt Lake（参考） | 1860 年代前半の印象 | 「何でも最低 25¢」（Mark Twain『Roughing It』） | 1861 | 検索要約 | low |

**ゲーム用のまとめ（ESTIMATE）:**

| 町の種類 | 食事 1 回 | 宿と食事 1 日 | 週ぎめ（下宿） |
|---|---|---|---|
| Omaha（東の基準） | 50¢ | $2 | $6–8 |
| 平原の駅・砦 | $1.50–2 | 泊まる宿はほぼなし（野営） | — |
| Denver・Salt Lake（1865–68） | $1–1.50 | $3–4 | $10–15（Denver の $25 金は寝床なしで最も高い時期） |
| Central City | $1.50 | $4 | $12–18 |
| 終点の町（Julesburg、Cheyenne、Laramie、Benton） | $1–2 | $3–5（テントの宿） | 泊まり続ける町ではない |
| 鉄道の後（1869–70） | $1（UP の食堂） | $2–3 | $8（Salt Lake の Townsend House） |

### 2.2 賃金

| 職 | 賃金 | 場所・年 | 出典 | 信頼度 |
|---|---|---|---|---|
| 牛追い（bullwhacker） | $65/月（往復）。向こうの端で解雇なら $75（食事付き）。「前にも後にもない」人手不足の年 | 1865 | George P. Marvin の回想（1900）、https://history.nebraska.gov/publications_section/overland-freighting-by-george-marvin/ | medium |
| 牛追い（一般） | $70–75/月。隊長（wagon master）は $150/月 | 1850s–60s | https://historynet.com/though-bullwhackers-often-swore-oxen-brawny-beasts-good-business/ | medium |
| 貨物の御者（Nebraska City → Denver） | $25/月と食事 | 約 1870（「30 年近く前」の回想） | Herman R. Lyon、https://history.nebraska.gov/publications_section/overland-freighting-by-herman-lyon | low-medium（年が曖昧。鉄道で仕事が減った末期の値とみられる） |
| UP の整地（ユタ、Brigham Young の請負） | 労働者 $3/日、チーム（人とチーム）$8/日で「満足させられる」 | 1869-04 | Brigham Young から Durant への手紙、https://brighamyoungcenter.org/s/byp/item/27165（検索要約） | medium-high |
| 同上（郡史） | 人 $3–6/日、人とチーム $10/日 | 1868–69 | 『History of a Valley: Cache Valley』（1956）、https://utahrails.net/pdf/History-of-a-Valley_Cache-Valley_1956.pdf | medium |
| UP の作業員のストライキ | $4/日を要求 | 1868 ごろ | Samuel Reed の手紙（railroads.unl.edu、検索要約） | medium |
| UP の作業員（平均） | 約 $1/日（つるはし、御者、鍛冶、石工、線路工を含む） | 1860s | https://www.up.com/about-us/history/overview/construction | low（ほかの値と合わない。食事込みの実質か） |
| CP のアイルランド系作業員 | $35/月と食事 | 1860s | https://www.pbs.org/wgbh/americanexperience/features/tcrr-workers-central-union-pacific-railroad | medium |
| コロラドの砂金掘り | $3.50 以上/日。多くは「$4–5」 | 1859–60 年ごろ | National Wagon Road Guide（https://collections.lib.utah.edu/details?id=308852、検索抜粋） | low-medium |
| コロラドの鉱山（年は不明） | 一般の労働者 $2.50/日（食事付き）か $30–40/月。坑内の手元（striker）$3–3.50/日、発破・掘削 $4.50/日（食事なし） | 1860s–70s | 同上 | low（OCR が崩れている） |
| Central City の中国系の鉱夫 | $35/月 | 年は不明 | 検索要約（unco.edu の教材） | low |
| Nebraska（UP 土地局の値段表） | 日雇い $1.50–2.50/日。農場の手伝い $20–35/月（食事付き） | 1870-10 | https://cdrhsites.unl.edu/westward_through_nebraska/UP1870w.5.html（検索要約） | medium |

### 2.3 行商人の純益の目安（ESTIMATE）

| 比較の基準 | 月あたり | 導き方 |
|---|---|---|
| 雇われの牛追い | 約 $80–90 | 賃金 $65–75 ＋ 食事（月 $8–15 相当、§1.3） |
| 人と自分のチームを整地に貸す | 約 $200–250 | $8–10/日 × 25 日（ユタ、1868–69。毎年ある仕事ではない） |
| 自分の荷車 1 台で運賃を取る | 1 往復（約 2.5–3 か月）で $600–800 → 月 $200–300 | 6,000 lb × ミズーリ → Denver 12–16¢/lb（前作 §4）。帰りは空荷が多い |

→ 行商人の純益は**平均で月 $150–300（1 日 $5–10）**が史実に合う。月 $90 を下回るなら雇われたほうがよく、月 $500 を超えるなら 1864–65 年の封鎖のような特別な年だけにするべき。生活費（§1、§2.1）は、旅の途中で月 $8–25、町に滞在すると月 $40–100 で、純益の 1–3 割になる。

---

## 3. そのほかの避けられない出費

### 3.1 服と靴

| 品目 | 値段 | 場所・年 | 出典 | 信頼度 |
|---|---|---|---|---|
| 注文の革のブーツ | $16–20（それ以上も） | コロラド、1860（日記を引いた 1924 年の本） | https://www.unco.edu/hewit/doing-history/colorado-miners/food-clothing-shelter/clothing.aspx（検索要約） | low-medium |
| 作業ズボン（Hercules Overalls） | $12/本 | 1868 | 同上 | low（高すぎる。銘柄や単位の誤りかもしれない） |
| シャツ、毛布、帽子 | **UNKNOWN** | — | — | — |

**ESTIMATE:** ブーツは 6 か月ほど、作業着は 3–4 か月でだめになるとして、服と靴の消耗は**月 $5–10**。これに道具の修理（蹄鉄、輪鉄の締め直し、車軸の油）が加わる。鍛冶の手間賃は **UNKNOWN**。

### 3.2 渡し船・有料橋・有料道路

| 場所 | 料金（荷車 1 台） | 年 | 出典 | 信頼度 | メモ |
|---|---|---|---|---|---|
| ミズーリ川（Council Bluffs ↔ Omaha、蒸気の渡し） | **UNKNOWN** | 1853–1872 | Council Bluffs & Nebraska Ferry Co.（20 年の特許）。https://northomahahistory.com/2026/01/19/a-history-of-the-missouri-river-ferry-in-omaha/ ; https://pubs.lib.uiowa.edu/palimpsest/article/21718/galley/130117/download | —（存在は high） | 1850 年代末–60 年代初めは「金のなる木」だった。1867–68 年の冬は仮の木橋。鉄道の橋は 1872-03 |
| （参考）ミズーリ川、Kansas 川の河口近く | 荷を積んだ荷車とチームで $2 | 1825 の許可 | https://www.kansashistory.gov/p/ferries-in-kansas-part-i-missouri-river/12571 | medium | 時代も場所も外 |
| North Platte 川、Guinard の橋（今の Casper） | $1–6（水位で変わる）。家畜と人は別料金 | 1859–67 | https://historicalmarkerproject.com/markers/HM1Q4M_guinard-bridge_Casper-WY.html ; https://wyohistory.org/encyclopedia/guinards-platte-river-post | medium | オレゴン街道側。UP の線と Overland Trail は通らない。1864 年ごろ John Richard が買った |
| North Platte 川、Reshaw（Richard）の橋 | 需要しだい | 1853–66 | https://wyohistory.org/encyclopedia/reshaws-bridge | medium | 同上 |
| Green River の渡し（移民の時代） | $3–16。水位で日ごとに変わった。1850 年は $5–7（馬 $1）。日記には $3（馬 25¢） | 1840s–60s | https://www.hmdb.org/m.asp?m=88473 ; https://www.wyohistory.org/encyclopedia/lombard-ferry-green-river | medium | |
| Green River の渡し（1862 年の綱の渡し） | $4（多くの移民が高すぎると感じた） | 1862 | 同上（wyohistory） | medium | New Fork の 10 mi 下流 |
| Green River Station（Overland Stage 社の渡し） | 春は $20 まで | 1860 年代前半 | https://wyohistory.org/encyclopedia/crossing-river-green-river-station ; https://www.greenriverstar.com/story/2020/10/14/city/exploring-green-rivers-origins-as-a-stagecoach-station/7778.html | low | 駅馬車会社の持ち物で、初夏はよく儲かった。橋は 1896 年まで無かった |
| Bijou の有料の近道（South Platte → Denver、約 90 mi） | **UNKNOWN** | 1864-10 以降 | 前作 §3（olsp0210） | — | |
| Golden 近くの峡谷の有料道路 | チームと荷車で 25¢、馬 10¢、羊・山羊・豚 5¢。歩きと教会・葬式は無料 | 年は不明 | https://www.jeffco.us/DocumentCenter/View/13559/Jefferson-County-Historic-Transportation-Brochure | low-medium | |
| Denver → Central City の山の有料道路（Mount Vernon、Golden Gate など）、Central ↔ Georgetown | **UNKNOWN**。料金所はあった。1860 年代は自治体に税収がなく、道は有料が普通だった | 1860s | https://www.nps.gov/parkhistory/online_books/blm/co/16/chap7.htm ; https://coahgp.genealogyvillage.com/rm-directory/wagon_roads_enterprise_wagon_road.html | medium（料金は不明） | |

**ゲーム用（ESTIMATE）:** ミズーリ川の渡し $2–3、Platte の有料の近道・橋 $1–3、Green River の渡し $3–8（春は ×2）、コロラドの山の有料道路 $1–2（片道）。1868 年以降、鉄道で運ぶなら渡しは不要になる。

---

## 4. 重い鉄製品と機械

### 4.1 東部の値段

| 品目 | 値段 | 年 | 出典 | 信頼度 |
|---|---|---|---|---|
| 棒鉄（米国産の最上級） | $146/ton（ピーク）→ $75/ton | 1865 → 1870 | Stanford「Railroaded」の注（https://web.stanford.edu/group/spatialhistory/railroaded/footnotes/themes/capitalfinance_page=32.html、検索要約。元の市場と単位は不明） | medium |
| 銑鉄 | $60 弱 → $40 弱/ton | 1865 → 1870 | 同上 | medium |
| 鉄のレール（CP の計画値） | $75/ton。1 mi あたり鉄 88 ton | 1868 | Stanford「Railroaded」（node/744、検索要約） | medium |
| 鉄のレール（New York） | $50–80/ton。大部分は英国製で、質が劣る | 年は不明（19 世紀） | 検索要約（出典の新聞は不明） | low |
| 鉄のレールの年平均（Pennsylvania の工場） | 1865–70 年で約 $100 → $72/ton（Swank の表として広く引かれる） | 1865–70 | 1911 年版『ブリタニカ』14 巻の表（Swank、米国鉄鋼協会）にあることは確認。年ごとの値は抜粋に出なかった | low（数値は未確認） |
| 鉄のレールの輸入関税 | $12 か $14/ton | 1860s | https://mises.org/online-book/tariff-history-united-states/appendix-tables | medium |
| 鋼のレール | 鉄のレールよりずっと高い新製品。1870 年代初めでも $100 前後/ton | 1867– | 同上（Taussig の表。年の列は未確認） | low |
| UP のレール | 錬鉄、主に 50 lb/yd。ピッツバーグから川で運んだ（1867-01 に C&NW が Council Bluffs に着くまで） | 1865–67 | 検索要約（Wikipedia「History of the Union Pacific Railroad」ほか） | medium |
| 石炭（参考） | Omaha で貨車積み $11.50/ton | 1866 | Reed から Ames への手紙（railroads.unl.edu、検索要約） | medium |
| 釘（参考、時代の外） | ユタに入った輸入品で 25–35¢/lb（1852）。ユタでは 1860 年代半ばまで釘が足りなかった | 1852–1860s | https://utahrails.net/industries/nail-making.html | medium |

**derived:** 棒鉄 $75–146/ton（大トン 2,240 lb）は **約 3.5–6.5¢/lb**。ミズーリ → Denver の運賃 12–16¢/lb（前作 §4）の半分以下。つまり Denver では、鉄の値段の **2/3 以上が運賃**になる。

### 4.2 シカゴとピッツバーグ

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| North Chicago Rolling Mill | 1857 年に Eber B. Ward が設立。初めは使い古しの鉄のレールを圧延し直した（re-rolling）。1860 年には約 200 人で、鉄のレール約 $700,000 分を作り、シカゴ地域で最大級の工場だった | http://encyclopedia.chicagohistory.org/pages/2793.html（検索要約） | medium-high |
| 米国初の鋼のレール | **1865-05-24**、North Chicago Rolling Mill で圧延。鋼塊は同じ Ward の Wyandotte（ミシガン）の工場で作ったベッセマー鋼（W. F. Durfee の監督）。5 月 25 日とする資料もある | 米国鉄鋼協会 1892 年の記述（https://todayinsci.com/Events/Railways/SteelRailsFirstBessemer.htm、検索要約） ; Encyclopedia of Chicago | high |
| ピッツバーグ | 鋳物、鍛造、圧延の生産量から「Iron City」と呼ばれた。1866 年には Pennsylvania 州が全米の鉄の半分を作った | https://npgallery.nps.gov/NRHP/GetAsset/NRHP/64500532_text ; https://explorepahistory.com/story.php?storyId=1-9-17（検索要約） | medium |
| シカゴの鉱山機械 | P. W. Gates の Eagle Works（のち Gates Iron Works）がエンジン、ボイラー、鉱山機械を広告（広告の年は不明）。Fraser & Chalmers は **1872 年**設立で、この時代には無い | https://wikipedia.org/wiki/Gates_Iron_Works ; https://collections.lib.utah.edu/details?id=308849（検索要約） | medium（Eagle Works の 1860 年代の活動は low） |

**読み方:** 「鉄といえばピッツバーグ」は 1860 年代にも正しい（州で全米の半分）。ただしシカゴも、**西部の鉄道向けのレール（とくに古いレールの再圧延）と、米国初の鋼のレール（1865）**で知られていた。1867-01 以降、Omaha に入る東部の製品はシカゴ経由の鉄道で来る（前作 §0.2）ので、ゲームで「鉄と機械の東の仕入れ先はシカゴ」とするのは問題ない。「シカゴは鉄の町」という言い方は誇張で、「西部の鉄道の鉄の拠点」が正確。

### 4.3 鉱山機械と運賃

| 項目 | 値 | 年 | 出典 | 信頼度 |
|---|---|---|---|---|
| 平原越しの重い機械の運賃 | 10–40¢/lb（ミズーリ川の東に供給元があり、鉄道がなかったため） | 1860s | コロラド州の文書（https://spl.cde.state.co.us/artemis/nrserials/nr71internet/nr71188182internet.pdf、検索要約） | medium |
| 重い荷（機械、ストーブ）の運び方 | 牛の隊で運び、100 lb 単位ではなく 1 lb 単位で運賃を取った | 1860s | Root『Overland Stage』（https://usgennet.org/usa/ne/topic/resources/OLLibrary/OLStage/olsp0301.htm、検索要約） | medium |
| 東部 → Denver の運賃（参考） | New York → Leavenworth $15/100 lb、そこから Denver まで最大 $100/100 lb | 1861 | https://www.nps.gov/parkhistory/online_books/blm/co/16/chap6.htm（検索要約） | medium |
| コロラドの製錬機の出どころ | 「東部」で作り、荷車で平原を運んだ。基本の設計は 1850 年代のカリフォルニアとヨーロッパ | 1860– | 同上 | medium |
| 6 スタンプの製錬機 | Georgetown–Central City の有料道路で最初に運ばれた大荷物の 1 つ | 1860s | https://hermes.cde.state.co.us/islandora/object/co:37855/datastream/OBJ/view（検索要約） | medium |
| 10 スタンプの製錬機 | **$8,000**（サンフランシスコから入手可。ユタに製錬機と精錬所がないことを嘆く社説） | 1870-11 | Salt Lake Weekly Tribune（https://utahrails.net/mining/smelters-early.html、検索要約） | medium |
| 10 スタンプの製錬機（Cañon City 近く） | $25,000。Stetefeldt 炉つきで $40,000。鉄道からの運賃 5¢/lb | 年は不明（おそらく 1870 年代） | https://collections.lib.utah.edu/details?id=355654（検索要約） | low |
| 1 スタンプあたりの値段（コロラド、1860 年代） | **UNKNOWN** | — | — | — |

**ESTIMATE（製錬機 1 基の重さと運賃）:** 10 スタンプの製錬機は、スタンプ、臼（mortar）、カム軸、蒸気機関とボイラーで 20–40 t（40,000–80,000 lb）と見る。運賃 12–15¢/lb なら $5,000–12,000 で、**機械そのものの値段（$8,000 前後）と同じかそれ以上**。荷車 1 台（6,000 lb）では 7–14 台分になる。

### 4.4 回廊のどの町が鉄と機械を買ったか

| 町 | 買い手 | 時期 | 根拠 | 信頼度 |
|---|---|---|---|---|
| **central_city**（Black Hawk を含む） | 製錬機、ボイラー、ポンプ、鉱山の道具、鍛冶の棒鉄。最大の買い手 | 1860–71。ただし 1864–67 年は「処理法ブーム（process mania）」の失敗で投資が冷え、金の産出は 1866–67 年に $1.8M 弱まで落ちた。1868 年に Hill の Boston & Colorado 精錬所が Black Hawk に開き、持ち直す | https://www.nps.gov/parkhistory/online_books/blm/co/16/chap6.htm ; Gilpin County 史（https://foothillsgenealogy44.wildapricot.org/resources/Documents/Gilpin%20County/Gilpin%20County%20History.pdf、検索要約）; Hill の精錬所は通説（今回は未確認） | medium |
| **denver** | 山への中継（機械の多くは Denver を通る）。鍛冶、荷車作り、建築金物 | 1860–71 | 同上 | medium |
| **salt_lake** | 鉱山が始まるのは 1869–71（最初の鉱石の出荷は 1869-07、精錬所は 1870 年夏から）。それまでは釘、農具、鍛冶の鉄が中心。機械はサンフランシスコから来ることも多かった | 1869–71 で急増 | https://utahrails.net/mining/smelters-early.html ; https://utahrails.net/mining/first-ore-shipment.html（検索要約） | medium |
| ogden（と Corinne） | 鉄道の後、Montana の鉱山へ向かう機械の積み替え | 1869– | 前作 §4.1 ; 通説 | low-medium |
| cheyenne、laramie、north_platte | UP の機関庫と工場。ただし鉄道の鉄（レール、車両の部品）は**会社が東部の契約で買い、自社の線路で運んだ**ので、荷車の行商人から買う品物ではない。行商人が売れるのは町の鍛冶や建築用の金物 | 1867– | Cheyenne の大工場は「後に」建てられた（https://www.hmdb.org/m.asp?m=47178）。Laramie の圧延所（古いレールの再圧延）は **1875 年**で時代の外（https://www.wyominghistoryday.org/theme-topics/collections/items/union-pacific-railroad-rolling-mill-laramie）。North Platte の 1867 年の工場の資料は見つからなかった（**UNKNOWN**） | medium |
| 農業地帯（Omaha 周辺、Denver 近くの South Platte と Boulder、ユタ） | すき、荷車の金物、釘 | 1865– | 通説。ユタの釘不足（§4.1） | low-medium |
| 平原の砦（Kearny、Laramie、Bridger） | 軍が自前で調達。行商人の出番は少ない | — | 前作 §4.1 | low-medium |

### 4.5 「鉄と機械」を 1 つの交易品にしてよいか

**結論: 妥当。** ただし次の 4 点を守ると史実に合う。

1. **買う町は少ない（日用品ではない）。** 確実な買い手は Central City（＋Denver）。Salt Lake は 1869 年以降に買い手になる。鉄道の町は「会社が自分で運ぶ」ので弱い買い手にとどめる。
2. **重さあたりの値段が低い。** 東部で 3.5–6.5¢/lb の品物に、運賃 12–16¢/lb（危機の年は 25–40¢）が乗る。Denver や Central City での値段は東の 3–5 倍になってよいが、1 lb あたりの利幅は運賃と同じくらいにしかならない。ゲームでは「値上がり率は大きいが、荷台を食う」品物にする。
3. **時代で需要が変わる。** コロラドは 1860–64 年が強く、1865–67 年は弱く（処理法ブームの失敗）、1868 年から持ち直す。ユタは 1869–71 年に急に強くなる。鉄道の開通（Cheyenne 1867-11、Denver Pacific 1870-06、Ogden 1869）の後は、荷車で運ぶ利点が消えていく。
4. **大きな機械は一人の荷車には重すぎる。** 製錬機 1 基は荷車 7–14 台分（§4.3）。一人の行商人が運ぶのは、棒鉄、鍛冶の材料、道具、ストーブ、ボイラーの部品のような**小分けにできる鉄製品**とするのが自然。抽象的な「鉄と機械」の 1 単位は、その寄せ集めと考える。

---

## 5. 見つからなかったもの・次に調べるもの

1. **町ごとの宿と食事の値段**（Omaha、Denver、Central City、Cheyenne、Laramie、1865–70）。Rocky Mountain News、Omaha Herald、Cheyenne Leader、Frontier Index、Deseret News の広告を読む。Bowles『Across the Continent』（1865）、Bayard Taylor『Colorado: A Summer Trip』（1867）、Rusling『Across America』の本文に値段があるはず。
2. **ミズーリ川の町の食料の卸値と小売値**（ベーコン、コーヒー、砂糖、豆、1865–70）。Aldrich Report（1893、archive.org "movementofprices00unit"）と Weeks Report（1880 年国勢調査）、シカゴ商品取引所の年報（1867–68）。
3. **陸軍の糧食の換算値**（1865 年一般命令第 88 号）と、補給局長官の年報の「1 糧食あたりの費用」（砦ごと）。
4. **鉄のレールと棒鉄の年平均値**（Swank『Statistics of the Iron and Steel Production of the United States』1881、https://darwin-online.org.uk/converted/pdf/1881_Swank_Statistics_iron_steel_USA_DlibD_A6052.pdf）。
5. **1860 年代のコロラドの製錬機の値段（1 スタンプあたり）**。Hollister『The Mines of Colorado』（1867）、Fossett『Colorado』（1876、archive.org "coloradohistorical00foss"）。
6. **ミズーリ川の渡しの料金**（Council Bluffs & Nebraska Ferry Co.）と、Bijou の近道、Denver → Central City の有料道路の料金表。
7. このセッションのネットワーク設定で `archive.org`、`www.gutenberg.org`、`www.nps.gov`、`usgennet.org`、`history.nebraska.gov`、`fraser.stlouisfed.org` を許可すれば、上の多くを本文で確かめられる。
