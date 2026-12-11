# 引退の目標にかかるお金（西部、1865–1875 年ごろ）

2026-12-11 作成。`data/services.json` の `endings`（引退の結末）の金額のしきい値を、史実に近づけるための調査。書式は `price-events-and-seasons.md` などの前作に合わせる。主張には出典（URL か書名）と信頼度（**高 / 中 / 低**）を付ける。出典がない自分の見積もりは **推定**（導き方を書く）、見つからないものは **不明** と書く。

今のしきい値（調査の前）：東部へ帰る $0、農場を開く $1,000、雑貨店を開く $3,000、牧場を買う $8,000、運送会社を興す $20,000、悠々自適（Denver に屋敷、投資で暮らす）$50,000。シミュレーションのボットは 1871 年末に $55,000–63,000 に届く。

## 方法と注意

- **ページは 1 つも開けなかった。** WebFetch では `kancoll.org`、`history.nebraska.gov`、`www.ndstudies.gov`、`www.washington.edu`、`utahrails.net`、`cdrhsites.unl.edu`、`ldsgenealogy.com` がすべて名前解決に失敗した。curl では `distantreader.org`、`ahgp.org`、`www.gutenberg.org`、`archive.org`、`fraser.stlouisfed.org`、`chroniclingamerica.loc.gov`、`www.loc.gov` がプロキシに拒否された（このセッションのネットワーク設定で許されていない）。前作と同じ状況。
- **下の内容はすべて検索結果の抜粋か、検索ツールが作った要約から取っている。** 本文全体は読んでいない。要約は言い換えを含むので、どの項目も信頼度を 1 段下げてある。とくに「抜粋に年が書かれていない」ものは年の信頼度を **低** にした。
- **検索の回数の上限に達した。** このターンの検索の上限（エージェント全体で 200 回）を使い切ったので、ラバの値段（1866–67 年）など一部は調べ切れていない。続けるには、次のメッセージで続きを頼むか、上限を上げてもらう必要がある。
- **いちばん役に立った資料：** Union Pacific の 1870 年 10 月の入植者向け案内（UNL「Westward Through Nebraska」に収録。https://cdrhsites.unl.edu/westward_through_nebraska/UP1870w.5.html ほか）。役牛、馬、荷車、牛（Texas 牛と在来牛）、材木、家の建築費が同じ日付の表にそろっている。ただし鉄道会社の宣伝の冊子なので、安めに書いている可能性がある（推定）。本文は開けず、検索の抜粋で読んだ。
- **通貨：** 特に断りがなければグリーンバック（紙幣ドル）。1869 年の金のプレミアムは平均 +32.9%、1870 年は +15.2%（前作 `outfits-and-town-character.md`）。「金で $12,000」のように金と書いてある値は、紙幣ではもう少し高い。

---

## 1. 自営農地（Homestead）の農場を始める

### 1.1 手数料と土地

| 項目 | 内容 | 時期 | 出典 | 信頼度 |
|---|---|---|---|---|
| Homestead の手数料の合計 | $18。内訳は仮の申請 $10、土地事務所の手数料 $2、最後の権利証（patent）のときの $6 とする説明がある | 1862 年法 | https://www.history.com/topics/american-west/homestead-act ; https://www.nps.gov/articles/the-homestead-act.htm（抜粋） | 中（合計）、低（内訳。1864 年の改正で手数料の割り振りが変わった可能性がある：https://govinfo.gov/link/statute/13/35） |
| Dakota の手数料 | $14 とする州の教材もある | 年は不明 | https://www.ndstudies.gov/gr8/node/189（抜粋） | 低 |
| 鉄道の土地の中の Homestead | 鉄道の土地の割り当ての中（政府に残した区画）では、政府の土地は $2.50/エーカー、Homestead は 80 エーカーまで（1868-03-06 の法） | 1868– | https://collections.lib.utah.edu/details?id=1135458 ほか（抜粋） | 中 |
| 先買権（Preemption）の値段 | 160 エーカーまで、$1.25/エーカー（鉄道の土地の中の「倍額の土地」は $2.50）。160 エーカーで $200 または $400 | 1841 年法、1860–70 年代も有効 | https://history.nebraska.gov/wp-content/uploads/2024/06/7.-U.S.-Government-Land-Laws-in-Nebraska-1854-1904.pdf（抜粋） | 中 |
| UP の土地の値段 | $2.50–10.00/エーカー。例：80 エーカーを $5 で、1/5 を頭金に残りを 2–5 年で（利子 6%）。現金なら 1 割引き | 1870-10 | https://cdrhsites.unl.edu/westward_through_nebraska/UP1870w.5.html（抜粋） | 中 |

### 1.2 道具・家畜・家の値段（Nebraska、1870 年 10 月の UP の表がおもな出典）

| 項目 | 値段 | 時期・場所 | 出典 | 信頼度 |
|---|---|---|---|---|
| 役牛（work cattle） | $125–175/くびき（2 頭） | 1870-10、Nebraska | UP 1870 案内（cdrhsites.unl.edu UP1870w.5、抜粋） | 中 |
| 役牛（教材の値） | $150/くびき | 「1870 年の物価」 | https://www.nps.gov/common/uploads/teachers/lessonplans/1870CatalogueofGoods.pdf（抜粋） | 低-中 |
| 馬・ラバ | $200–400/2 頭（pair） | 1870-10、Nebraska | UP 1870 案内（抜粋） | 中 |
| 乗用の馬（driving horses） | $150–300/頭 | 1870-10、Nebraska | UP 1870 案内（抜粋） | 中 |
| 農家の荷車（farm wagon） | $100 | 1870-10、Nebraska | UP 1870 案内（抜粋） | 中 |
| 2 頭用の馬具 | $40 | 1870-10、Nebraska | UP 1870 案内（抜粋） | 中 |
| 鋤（John Deere の鋼の鋤） | $26–51 | 1869–70 | https://www.answers.com/social-issues/What_did_things_cost_in_1870（利用者投稿のサイト、抜粋） | 低 |
| 在来の牝牛（cows） | $30–50 | 1870-10、Nebraska | UP 1870 案内（抜粋） | 中 |
| 牝牛（教材の値） | $26 | 「1870 年」 | https://www.washington.edu/uwired/outreach/cspn/Website/Classroom%20Materials/Curriculum%20Packets/Homesteading/Documents/Price%20of%20Goods.html（抜粋） | 低 |
| 材木 | 普通の板 $25–30/千ボードフィート、下見板 $20–27、床板 $25–45 | 1870-10、Nebraska | UP 1870 案内（抜粋） | 中 |
| 大工の賃金 | $2.50–4.00/日。農場の雇い人 $20–35/月（食事つき） | 1870-10、Nebraska | UP 1870 案内（抜粋） | 中 |
| 小さな木造の家 | 2–4 部屋の平屋で $200–600 | 1870、Nebraska | UP 1870 案内（cdrhsites.unl.edu、抜粋） | 中 |
| 丸太小屋（cabin） | 約 $50 で家族が住める小屋ができる | 1870 ごろ | UP 1870 案内（UP1870w.2 とみられる、抜粋） | 中 |
| 芝土の家（sod house） | $15–30 | 1860 年代〜1870 年代初め、Iowa | https://pubs.lib.uiowa.edu/palimpsest/article/22306/galley/130702/download（抜粋） | 低-中（州が違う） |
| 草原を起こす（breaking） | $3/エーカーで 20 エーカーを $60 で起こしてもらった例 | 年は不明、Dakota | Gilbert Fite の論文（https://esirc.emporia.edu/bitstream/handle/123456789/702/Fite%20Vol%2010%20Vol%203.pdf、抜粋） | 低（年と州） |

### 1.3 「始めるのにいくらかかったか」

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| 歴史家の見積もり（約 $1,000） | 「実際の Homestead の費用は約 $1,000」。交通費、種、家畜、最初の収穫までの生活費を含む。歴史家の名前は書かれていない | https://www.ndstudies.gov/gr8/node/189（Dakota、抜粋） | 中-低 |
| 教科書の値（約 $1,000） | 「土地はほぼただだが、農場を始める道具に $1,000 近くかかった」 | OpenStax *U.S. History* 17.2。https://openstax.org/books/us-history/pages/17-2-homesteading-dreams-and-realities（抜粋） | 中 |
| UP の勧め（$200–300） | 「土地を手に入れたあと $200–300 の資本があると、とても有利」 | UP 1870 案内（cdrhsites.unl.edu、抜粋） | 中（宣伝なので少なめの可能性） |

**推定（最低限の農場の内訳）：** 役牛 1 くびき $150 + 荷車 $100 + 鋤 約 $30 + 牝牛 $40 + 手数料 $18 + 小屋か芝土の家 $15–50 + 種と道具の小物（不明、$50 程度と置く）= **約 $400–450**。最初の収穫までの 1 年分の食料などを足すと、歴史家の **$1,000** に近づく。UP の「$200–300」は、すでに荷車と家畜を持って来た人を前提にしていると読める（推定）。

**結論：** 今の $1,000 は根拠がある。変えなくてよい。

---

## 2. 鉄道の町で雑貨店を開く

### 2.1 在庫と開店の資本

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| 在庫の額 | 「$2,000–5,000 分の在庫で足りた」。店主は行商人（peddler）から始めて資本をためてから店を開くことが多かった | Encyclopedia.com「Country Store」（*Dictionary of American History*）。https://www.encyclopedia.com/history/dictionaries-thesauruses-pictures-and-press-releases/country-store（抜粋） | 中-低（時代は 19 世紀前半の話で、1870 年代の値ではない） |
| Missouri の例 | $1,800 分の商品で組んだ共同の商売（Santa Fe 交易、1820–40 年代） | Lewis Atherton, "Business Techniques in the Santa Fe Trade"（https://www.npshistory.com/publications/safe/mhr-v34n3-1940.pdf、抜粋） | 低（時代と業種が違う） |
| Montgomery Ward（比較） | 1872-08 に Chicago で通信販売を始めた資本は $1,600（$2,400 とする説もある） | https://www.encyclopedia.com/education/economics-magazines/ward-aaron-montgomery ; https://www.britannica.com/topic/Montgomery-Ward-and-Co（抜粋） | 中（ただし通信販売で、西部の店ではない） |
| T. C. Power（Fort Benton） | 1867-06 に「つけ（on jawbone）で買った小さな在庫」で始め、借りたテントで店を開いた。額は **不明** | https://www.hmdb.org/m.asp?m=142248（抜粋） | 中 |
| North Platte の最初の店 | 1866-10-09 に雑貨（general stock of merchandise）の店を開き 1872 年秋まで続けた。資本は **不明** | Andreas, *History of the State of Nebraska*（1882）。https://kancoll.org/books/andreas_ne/lincoln/lincoln-p6.html（抜粋） | 中（資本は不明） |
| Laramie の Trabing 兄弟 | 1868-06 に来て、酒場だった建物を直して店を開き、運送も兼ねた。額は **不明** | https://www.wyohistory.org/encyclopedia/territorial-empire-trabings-and-their-freight（抜粋） | 中（額は不明） |

### 2.2 土地と建物

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| Cheyenne の町の区画 | 最初は $150/区画、約 1 か月で約 $1,000、1867 年末に $2,500 | https://wyomingtalesandtrails.com/photos7.html ; https://City-Data.com/us-cities/The-West/Cheyenne-History.html（抜粋） | 中-低（二次資料。順番は一致している） |
| 最初の週の売れ行き | 400 区画 | Kohlhagen のブログ（https://www.goodreads.com/author_blog_posts/8663411、抜粋） | 低 |
| 建物の値段 | 店の建物の値段は **不明**。参考に、UP の 2–4 部屋の木造の家が $200–600、材木 $25–30/千ボードフィート、大工 $2.50–4/日（§1.2） | UP 1870 案内（抜粋） | 中（家の値） |

**推定（開店の資本）：** 在庫 $2,000–5,000 + 区画 $150–2,500（ブームの町の天井の値。落ち着いた町なら安い）+ 木造の店の建物 $500–1,500（推定。UP の家 $200–600 の 2–3 倍と置いた）= **約 $3,000–9,000**。真ん中は在庫 $3,500 + 区画 $500 + 建物 $1,000 = **約 $5,000**。

**結論：** 今の $3,000 は「最低限」には届くが、区画と建物を入れると少し安い。**$5,000 を提案する**（推定）。行商人から店主になるという流れは史実の型そのもの（Encyclopedia.com）なので、物語の文はそのままでよい。

---

## 3. 牧場を買う

### 3.1 牛の値段

| 項目 | 値段 | 時期・場所 | 出典 | 信頼度 |
|---|---|---|---|---|
| Texas の牛（Texas での値） | 戦後すぐは $2 以上では売れなかった／$4 で牝牛が買えた／$5 で、鉄道の駅では 10 倍 | 1865–67 ごろ、Texas | https://Www.Wikipedia.org/wiki/Cattle_drives_in_the_United_States ; https://www.nps.gov/parkhistory/online_books/blm/co/16/chap4.htm ; wyohistory.org（抜粋） | 中 |
| Texas 牛（Nebraska で） | 1 歳 $8、2 歳 $12–14、3 歳 $18–20、4 歳以上（約 1,000 lb）$25–35、**牝牛 $17–20** | 1870-10、Nebraska | UP 1870 案内（cdrhsites.unl.edu UP1870w.5、抜粋） | 中 |
| 在来牛（Nebraska で） | 1 歳 $12–15、2 歳 $20–35、3 歳 $35–45、**牝牛 $30–50**、子牛 $5–10 | 1870-10、Nebraska | UP 1870 案内（抜粋） | 中 |
| 肉牛の卸値 | $6.47/100 lb（1870-05）。850 lb の去勢牛で $55 | 1870-05 | https://wyohistory.org/essays/wyoming-cattle-boom（抜粋） | 中 |
| Abilene の値（Kansas、比較） | 1 頭 $11 の申し出、$6 で売った例（年は不明） | McCoy, *Historic Sketches of the Cattle Trade*（1874）。https://kancoll.org/books/mccoy/mcchap04.htm（抜粋） | 低（年が不明） |
| Goodnight と Loving | 1866 年、Fort Sumner で去勢牛を 8¢/lb、計 **金で約 $12,000**。残りの牝牛など 700–800 頭は Loving が Denver で Iliff に売った（値段は **不明**） | https://www.legendsofamerica.com/we-goodnight-lovingtrail/ ; https://en.wikipedia.org/wiki/Goodnight%E2%80%93Loving_Trail（抜粋） | 中 |
| Goodnight → Iliff | 1868 年、Cheyenne 渡しの契約。最初の年に **$40,000 分**の牛を売った | https://www.legendsofamerica.com/we-goodnight-lovingtrail/（抜粋） | 低-中（年の確認は 1 件） |
| Iliff の後年の買い値 | 「10 年以内に毎春 1–1.5 万頭の Texas 牛を $10…」（抜粋が途中で切れている） | https://muse.jhu.edu/books/9781607321453/9781607321453-14.pdf（抜粋） | 低 |

### 3.2 牧場の大きさ（1870–71 年の Wyoming）

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| 小さな群れ | Laramie 平原と Laramie 山地の東に「100–500 頭の牛の小さな群れが多数」あり、持ち主は調べ切れなかった | Silas Reed（Wyoming の初代測量総監）の 1871 年の年報。https://ahgp.org/wy/stock-raising-on-the-plains.html（抜粋） | 中 |
| 大きな群れ | E. Creighton & Co.（Laramie 平原）：牛 15,000、子牛 1,800、牝馬 1,000。Latham と Coates：4,000。L. Fillmore：300 と乳牛 100 | 同上（抜粋） | 中 |
| Wyoming の頭数 | 1870 年の課税台帳で 8,143 頭（Reed の表と数え方が違う） | https://wyohistory.org/essays/wyoming-cattle-boom（抜粋） | 中 |
| 土地と水 | 牧場主は水のある土地を先買権で取り、群れは公有地でただで草を食べさせた。最初に放牧した者がその範囲を「慣習で」自分の範囲とした | https://wyoshpo.wyo.gov/homestead/pdf/historic_context_study_011311.pdf ; https://www.nps.gov/parkhistory/online_books/grte2/hrs10.htm（抜粋） | 中 |
| 始めるのに要るもの | 「公有地でただで草を食べる群れを買う元手が要った。人件費は安く、土地は簡単に手に入った」 | 同上 Wyoming の研究（抜粋） | 中 |

### 3.3 人件費

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| カウボーイ | $25–40/月と食事。Colorado の平均は約 $30、腕の良い者は $45 | https://www.kansashistory.gov/kansapedia/cowboys/15597 ; https://muse.jhu.edu/books/9781607321453/9781607321453-14.pdf（抜粋） | 中 |
| 隊長（trail boss） | $50–60/月（$100 とする説もある） | https://www.nps.gov/grko/learn/historyculture/traildrives.htm ; Wyoming の牧場史（goodreads の引用、抜粋） | 低-中 |

### 3.4 まとめ

**推定（小さな牧場、300–500 頭）：**

- 牛：Texas の牝牛と若い牛をまぜて平均 $15/頭（UP 1870 の Texas 牝牛 $17–20、2 歳 $12–14 から）。300 頭で $4,500、500 頭で $7,500。
- 馬：10 頭 × $100–150（UP の「2 頭で $200–400」から 1 頭 $100–200 と読んだ）= $1,000–1,500。
- 土地：水場の 160 エーカーを先買権で $200–400（§1.1）。
- 小屋と柵：$300–600（UP の家の値から推定）。
- 1 年目の人件費：2 人 × $30 × 12 = $720。
- **合計：300 頭で約 $7,000、500 頭で約 $10,000–11,000。**

**結論：** 今の $8,000 は 300–400 頭の牧場にあたり、筋は通る。Reed の「100–500 頭の小さな群れ」の上のほうを「牧場主」とするなら **$10,000 を提案する**（推定）。

---

## 4. 運送会社を興す

### 4.1 隊の大きさ

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| 標準の隊 | 荷車 26 台（荷 25 台 + 炊事 1 台）、隊長と助手 | https://history.nebraska.gov/publications/freighting ; utahrails.net（抜粋。前作 `up-corridor-1865-1870.md` §4.1 と同じ） | 中 |
| 牛と人 | 約 300 頭の牛、26 台、30 人で 60–75 トンを運ぶ | https://mag.outdoornebraska.gov/i/1539911/40（抜粋） | 中 |
| 1 台あたり | 牛 6 くびき（12 頭）、荷 5,000–6,000 lb。予備の牛が約 30 頭 | 同上 ; https://www.legendsofamerica.com/great-medicine-road/（抜粋） | 中 |
| 1865 年の Atchison | 荷車 4,480 台、ラバ 7,310 頭、牛 29,720 頭が西へ積み出した | https://www.kansashistory.gov/p/freighting-a-big-business-on-the-santa-fe-trail/12532（抜粋） | 中 |

### 4.2 値段と人件費

| 項目 | 値段 | 時期・場所 | 出典 | 信頼度 |
|---|---|---|---|---|
| 役牛 | $125–175/くびき | 1870-10、Nebraska | UP 1870 案内（抜粋） | 中 |
| ラバか馬 | $200–400/2 頭 | 1870-10、Nebraska | UP 1870 案内（抜粋） | 中 |
| 重い貨物用の荷車 | Russell, Majors & Waddell の荷車は 1 台 $150 以上（のちに $10 で売り払った） | 1850 年代 | https://kansasgenealogy.com/?p=185（抜粋） | 低-中 |
| 貨物用の荷車（別の値） | Murphy と Studebaker の注文の荷車は $500–1,000 | 年は不明 | https://wyoshpo.state.wy.us/btrail/provisionsandequipment.html（抜粋） | 低（移民用の荷車の値かもしれない。前作は $130–200 の例） |
| 農家の荷車 | $100 | 1870-10 | UP 1870 案内（抜粋） | 中 |
| 牛追い（bullwhacker） | $65/月（往復）、向こうで解雇なら $75 | 1865 | George Marvin の回想。https://history.nebraska.gov/publications_section/overland-freighting-by-george-marvin/（抜粋） | 中 |
| 隊長（wagon master） | $150/月 | 1850–60 年代 | https://historynet.com/though-bullwhackers-often-swore-oxen-brawny-beasts-good-business/（前作の出典） | 中 |
| 1 回の稼ぎ | Atchison → Denver で「持ち主に平均約 $400」（1 台あたりか隊全体かは抜粋では **不明**） | https://ksgenweb-org.usgenwebsites.org/archives/1912/f/freighting_overland.html（抜粋） | 低 |

### 4.3 有名な運送業者の規模

| 業者 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| Alexander Majors（始まり） | 1848-08 に荷車 6 台と牛を自分で買って始めた。Santa Fe まで往復 92 日で利益を出した（額は **不明**）。1850 年に 10 台 | https://missouriencyclopedia.org/people/majors-alexander ; https://wornallmajors.org/?p=1304（抜粋） | 中 |
| Russell, Majors & Waddell（設立） | 1854-12 に 3 人が資本を合わせて $60,000 | https://www.nps.gov/parkhistory/online_books/poex/hrs/hrs2b.htm（抜粋） | 中 |
| 同（1855 年の陸軍の契約のあと） | 男 1,700 人、牛 7,500 頭、荷車 500 台 | https://www.hmdb.org/m.asp?m=46713（抜粋） | 中 |
| 同（1858 年） | 荷車 3,500 台と牛 40,000 頭を買う必要があった。最盛期は荷車 6,250 台、牛 75,000 頭 | https://kansasgenealogy.com/?p=185（抜粋） | 低-中（1 件のみ） |

### 4.4 まとめ

**推定（標準の牛の隊 1 つ、荷車 25 台 + 炊事 1 台）：**

- 牛：25 台 × 6 くびき + 予備 15 くびき = 165 くびき × $125–175 = **$20,600–28,900**。
- 荷車：26 台 × $150–250（$150 は 1850 年代の値、$250 は推定の上限）= $3,900–6,500。くびき・鎖の値段は **不明**（含めていない）。
- 最初の 1 か月の人件費：牛追い 25 人 × $65–75 + 隊長 $150 + 助手など ≈ $2,000（推定）。
- **合計：約 $27,000–37,000。真ん中で約 $30,000。**
- 小さな隊（荷車 10 台）なら：10 台 × (6 くびき × $150 + $200) ≈ $11,000 + 人件費 ≈ **約 $12,000**（推定）。
- ラバの隊（荷車 1 台にラバ 6 頭 = 3 組 × $200–400 = $600–1,200）は、1 台あたりでは牛の隊（6 くびき $750–1,050）とあまり変わらない（推定）。

**結論：** 今の $20,000 は荷車 15–18 台ほどの隊にあたる。ゲームの文は「貨物馬車の隊を持ち、駅から鉱山町へ荷を運ぶ会社」なので、標準の 26 台の隊 1 つを基準にして **$30,000 を提案する**（推定）。比較として、Russell, Majors & Waddell が 1854 年に始めたときの資本が $60,000 だった（中）。

---

## 5. 悠々自適（Denver に屋敷、投資で暮らす）

### 5.1 屋敷の値段

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| Omaha の Lacey の屋敷 | 1867 年に建てた 3 階建て Italianate の屋敷（のちの Count Creighton の家）。「$14,000 と評価された」（評価の年は **不明**） | https://northomahahistory.com/2022/09/22/a-history-of-the-count-creighton-house-in-north-omaha/（抜粋） | 低-中（年が不明） |
| 17 部屋の屋敷を $18,000 で買った | ある検索の要約は Creighton が Lacey の屋敷を $18,000 で買ったとしたが、別の検索では確認できず、別の家（1884 年の 17 部屋の家）の話かもしれない | 同上（抜粋） | 低 |
| Denver の煉瓦と石の家 | 建築許可は $8,000、新聞は $10,000（Denver Republican）と $18,000（Rocky Mountain News）と報じた。**年は不明**（期間より後の可能性がある） | https://www.oldhouses.com/25516（抜粋） | 低 |
| Salt Lake の Gardo House（上限の参考、期間外） | Brigham Young の公邸。建築 $80,000、家具 $25,000。完成 1881 年 | https://ldswomenofgod.com/2011/01/10/amelia-folsom-young-and-the-gardo-house（個人ブログ、抜粋） | 低 |
| Byers–Evans House（Denver） | 1883 年。値段は **不明** | https://sah-archipedia.org/buildings/CO-01-DV006（抜粋） | 中（年） |
| 普通の家（比較） | 2–4 部屋の木造平屋 $200–600（Nebraska、1870） | UP 1870 案内（抜粋） | 中 |

**推定：** 1867–75 年の西部の町の「屋敷」は $10,000–20,000 程度（Omaha の 1867 年の屋敷が $14,000 で評価された例と、Denver の許可と新聞の値の幅から）。Gardo House のような $80,000 級は期間外で、準州でいちばんの家の例外。

### 5.2 利子と投資の利回り

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| 1875 年の抵当（mortgage）の利率 | New York 7%、Chicago 8.5%、Iowa の農地 10%、**Denver 12%** | Peers Brewer, "Eastern Money and Western Mortgages in the 1870s", *Business History Review* 50(3), 1976, pp.356–380。https://www.cambridge.org/core/journals/business-history-review/article/eastern-money-and-western-mortgages-in-the-1870s/AFDBA2EE1B2448BBA7F5C3F39380184E（抜粋） | 中 |
| Colorado の法定利率 | 取り決めがなければ年 10%。手形に「月 10%」と書いた例があり、裁判所は書いてあれば有効とした | Clark v. Russell, 1 Colo. 52（1867-07-15）。https://law.counselstack.com/opinion/clark-v-russell-colo-1867（抜粋） | 中 |
| 後の例 | 書面で決めれば高い利率も有効。月 2% の手形を認めた | Browne v. Steck（1873）、Beckwith v. Beckwith（1888）。https://hallapproved.com/co/cases/supreme/1888/6682523/（抜粋） | 中 |
| 西部の上乗せ | 開拓地の利率は北東部より平均 2–3 ポイント高かった | https://web.mnstate.edu/stutes/Econ411/Readings/populism.htm（抜粋） | 中 |
| 国債・鉄道債 | 1868–70 年の国債の利回りは **不明**（検索で見つからなかった）。鉄道債に年 7% の紙幣建ての抵当債があったことだけ確認 | NBER の鉄道債の表（https://www.nber.org/system/files/chapters/c6350/c6350.pdf、抜粋） | 低 |

### 5.3 暮らしの費用と「金持ち」の目安

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| 労働者の年収 | 1870–1900 年の農業以外の労働者の平均年収は $500 を超えなかった。$500 は家族が暮らせる最低限とされた | ABC-CLIO の教科書（https://publisher.abc-clio.com/9781440863493/15、抜粋） | 中 |
| 中流以上の家族の生活費 | **不明**（見つからなかった） | — | — |
| Denver でいちばんの金持ち | 元準州知事 John Evans。1876 年の Arapahoe 郡の課税評価で **$167,580**。ほかに Cheesman、Moffat、Elbert、Byers が上位（額は不明） | 1876-10-11 の Denver Times の「高額納税者」の表を元にした States Newsroom の記事。https://www.newsfromthestates.com/node/431759（抜粋） | 中（1 件のみ） |
| 1870 年の国勢調査 | 一人ひとりの不動産と動産の額を聞いている。Denver の上位の額の一覧は **不明**（原本の調査票にしかない） | https://cogenweb.org/arapahoe/census/1870federal.html（抜粋） | 中 |
| Cheyenne の区画（参考） | 1867 年末に $2,500 | §2.2 | 中-低 |

### 5.4 まとめ

**推定（屋敷 + 利子で暮らす）：**

- 年にいくら使えば「悠々自適」か：出典がないので、労働者の年収（$500 未満）の 6–10 倍の **$3,000–5,000/年** と置く（推定）。
- Denver の抵当の利率 12%（1875 年）で回すと、$3,000 には $25,000、$5,000 には約 $42,000 が要る。東部の安全な貸し付け（7% 前後）なら $43,000–71,000 が要る（推定。利率は Brewer の 1875 年の値）。
- 屋敷 $10,000–20,000（§5.1 の推定）。
- **合計：西部の高い利率に頼れば約 $40,000–60,000、東部の安全な利率なら約 $55,000–90,000。** 1873 年の恐慌を考えると、西部の 12% は危うい（推定）。
- 比べると、Denver でいちばんの金持ち Evans が 1876 年に $167,580 と評価された。$50,000 は Denver の上流に入る額だが、最上位の 1/3 ほど（推定）。

**結論：** $50,000 は「西部の高い利率で、少し小さな屋敷」ならぎりぎり成り立つ。ゲームの文は「Denver に屋敷を建て、投資で暮らす」なので、安全な利回りでも成り立つ **$75,000 を提案する**（推定）。こうすると、ボットの $55,000–63,000 では届かず、上手な遊び方でようやく届く目標になる。ボットにも届かせたいなら $60,000 が下限の目安。

---

## 提案のまとめ

| 結末 | 今 | 提案 | おもな根拠 | 信頼度 |
|---|---|---|---|---|
| 東部へ帰る | $0 | $0 | — | — |
| 農場を開く | $1,000 | **$1,000**（そのまま） | 歴史家と教科書の「約 $1,000」。UP 1870 の値（役牛 $125–175/くびき、荷車 $100、牝牛 $30–50）で積むと最低 $400–450 + 1 年の生活費 | 中 |
| 雑貨店を開く | $3,000 | **$5,000** | 在庫 $2,000–5,000（Encyclopedia.com、19 世紀前半）+ 区画（Cheyenne 1867 年 $150–2,500）+ 建物（推定 $500–1,500） | 低-中（推定が多い） |
| 牧場を買う | $8,000 | **$10,000** | UP 1870 の Texas 牝牛 $17–20、若い牛 $8–14。Reed 1871 の「100–500 頭の小さな群れ」。500 頭 + 馬 + 160 エーカー + 人件費で $10,000–11,000 | 中 |
| 運送会社を興す | $20,000 | **$30,000** | 標準の隊（荷車 26 台、牛約 300 頭）。役牛 $125–175/くびき（UP 1870）、荷車 $150 以上（1850 年代）、牛追い $65–75/月（1865） | 中-低 |
| 悠々自適 | $50,000 | **$75,000**（ボットにも届かせるなら $60,000） | Denver の抵当 12%、NY 7%（1875 年）。Colorado の法定利率 10%。屋敷 $10,000–20,000（Omaha 1867 年の屋敷 $14,000）。Denver 最上位の Evans が 1876 年に $167,580 | 低-中（生活費は推定） |

並び（$1,000 < $5,000 < $10,000 < $30,000 < $75,000）は、それぞれの前の段の 2–3 倍ずつになっている。

## 見つからなかったもの

1. **西部の雑貨店の開店資本の実例**（1865–75 年、Cheyenne・Laramie・Denver・Omaha）。Andreas の Nebraska 史や Denver 史の伝記（「capital of $…」）、R. G. Dun の信用調査の台帳（Harvard Baker 図書館）に載っているはずだが、開けなかった。
2. **店の建物の建築費**（鉄道の町の木造の店）。
3. **1866–71 年の重い貨物用荷車の値段**と、**くびき・鎖・馬具の値段**。Majors, *Seventy Years on the Frontier*、D. P. Rolfe の回想（Nebraska 州歴史協会 1902 年）、Walker, *The Wagonmasters*。
4. **1866–67 年の役牛とラバの値段**（戦争直後。1870 年の UP の値より高かった可能性がある）。検索の上限で調べ切れなかった。
5. **Colorado・Wyoming での Texas 牛の買い値（1866–71 年）**。Iliff の買い値は抜粋が「$10…」で切れていた。Haley, *Charles Goodnight*。
6. **Brisbin, *The Beef Bonanza*（1881）の牧場の元手の見積もり**。期間より後だが、「いくらで牧場を始められるか」の典型の値。本文（distantreader.org の Cornell 本）は開けなかった。
7. **1865–75 年の Denver の屋敷の建築費**。Rocky Mountain News の「Building activities」「Prices of city lots; costs of building」の索引カードは見つかったが、本文の額は読めなかった（digital.denverlibrary.org）。
8. **中流以上の家族の年間の生活費**（1870 年ごろ）と、**1868–71 年の国債の利回り**。Homer & Sylla, *A History of Interest Rates*（1991）、*Historical Statistics of the United States* の Cj1192 系列。
9. **1870 年の国勢調査での Denver の上位の財産額**（不動産と動産）。原本の調査票（Ancestry、FamilySearch）を見る必要がある。
10. Homestead の手数料の正確な内訳（$10 + 手数料 + 最後の $6）。1864 年の改正（13 Stat. 35）の本文で確かめる。
