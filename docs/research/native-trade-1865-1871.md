# 先住民との交易（UP 回廊、1865-07〜1871-12）

2026-12-11 作成。`up-corridor-1865-1870.md`、`outfits-and-town-character.md`、`living-costs-and-iron.md`、`mining-1865-1871.md`、`price-events-and-seasons.md` の続編で、書式もそれに合わせる。主張には出典（URL か書名）と信頼度（**高 / 中 / 低**）を付ける。出典がないものは **不明**（見つからない）か **推定**（導き方を書く）と明記する。

目的：先住民の人々を「敵」ではなく、**自分たちの経済を持つ交易相手**としてゲームに入れられるかを判断するための、出典つきの歴史資料。設計案はここでは作らない。

対象の町：Omaha、Fort Kearny、North Platte、Julesburg、Denver、Central City、Cheyenne、Fort Laramie、Laramie、Green River、Fort Bridger、Salt Lake City、Ogden。

## 方法と注意

- **ページは 1 つも開けなかった:** 次のサイトを直接取得しようとしたが、すべて名前解決に失敗した（このセッションのネットワーク設定で許可されていない）。`www.nps.gov`、`en.wikipedia.org`、`archive.org`、`avalon.law.yale.edu`（1868 年 Fort Laramie 条約の全文）、`www.govinfo.gov`（法律の原文）、`search.library.wisc.edu`（インディアン局長官の年次報告）、`uphs.org`（UP の 1870 年の年次報告）。前作でも `nps.gov`、`wikipedia`、`archive.org`、`gutenberg.org`、`collections.lib.utah.edu` などが開けなかった。プロキシから「同じ情報を別のサイトで探さないこと」と言われたので、それ以上ホストを試すのはやめた。
- **すべて検索結果の抜粋から取った:** 下の内容は、検索エンジンが返した抜粋（ページ本文の引用か要約）だけに基づく。本文全体は読んでいない。そのため信頼度は 1 段下げてある。法律や条約の**正確な文言は、原文で確かめるまで「中」より上にしていない**。
- **検索の上限に達した:** このターンの検索回数の上限（200 回。ほかのエージェントと共有）に途中で達した。予定していた次の調査はできなかった：交易品の 1860 年代の一覧、robe をなめす女性の労働、Omaha 族・Otoe 族と Omaha の町の関係、Ogden 近くの北西 Shoshone、Cheyenne と Laramie の町での交易、1868 年の Sioux 条約の第 10 条の金額。続けるには、ユーザーが次のメッセージで続きを頼むか、上限（`CLAUDE_CODE_MAX_WEB_SEARCHES_PER_SESSION`）を上げる必要がある。
- **年が分からない一次資料:** インディアン局（Office of Indian Affairs）の年次報告の抜粋には、年が抜粋に出てこないものがある。その場合は「年 不明」とし、推定できる範囲を書いた。
- **前作との関係:** robe の季節、1 束の大きさ、1830–50 年代の robe の値段、1860 年の Fort Laramie の交易品の一覧は前作（`price-events-and-seasons.md` §2.6、`up-corridor-1865-1870.md` §6・§8）にある。ここでは必要な行だけ再掲した。

---

## 0. 呼び名について

1860 年代の英語の記録は外から付けた名前を使っている。ゲームでは本人たちの名前を基本にし、当時の記録名を併記するのがよい（推定）。

| 当時の記録名（英語） | 本人たちの名前（例） | 注 | 出典 | 信頼度 |
|---|---|---|---|---|
| Sioux | Lakota（ラコタ）。全体は Oceti Sakowin（「七つの会議の火」） | 「Sioux」は外から付けた名（exonym）。オジブワ語の語がフランス語を通って短くなったもの。意味（「小さなヘビ」「敵」など）には異論がある | https://www.dictionary.com/e/sioux-article/ ; https://britannica.com/topic/Oceti-Sakowin/Introduction（抜粋） | 中-高 |
| Ogallala / Oglala Sioux | Oglála Lakȟóta Oyáte | Red Cloud の人々 | https://www.wikiwand.com/en/articles/Sioux（抜粋） | 中 |
| Brulé Sioux | Sicangu Lakota | 現在の Rosebud Sioux Tribe は Sicangu Lakota Band とも名のる。Spotted Tail の人々 | https://britannica.com/topic/Oceti-Sakowin/Introduction（抜粋） | 中 |
| Cheyenne | Tsétsėhéstȧhese（よく Tsitsistas と書かれる） | 語源ははっきりしない。北と南の集団に分かれていた | https://en.wikipedia.org/wiki/Arapaho 他の検索抜粋 ; https://fam.omeka.net/s/OKLAHOMMA-ONLINE/page/Cheyenne-Arapaho | 中 |
| Arapahoe / Arapaho | Hinono'eino（「私たちの人々」）。部族は Hinono'eiteen | 北と南に分かれていた | https://en.wikipedia.org/wiki/Arapaho（抜粋） | 中 |
| Snake / Shoshone | Newe（ニューウェ、「人々」） | 「Shoshone」の語源は草の名とする説がある。東 Shoshone（Washakie の人々）は平原式の暮らしをした唯一の集団 | https://www.ehec.utah.edu/research/indigenous-research/the-newe.php ; https://plainshumanities.unl.edu/encyclopedia/doc/egp.na.105.html（抜粋） | 中 |
| Ute / Utah | Núuchi-u（「人々」。綴りは Nuciu などもある） | Colorado 側に Tabeguache（Uncompahgre）、Yampa、Parianuche（のち White River Ute）など。Utah 側の諸集団は政府が「Uintah」とひとまとめにした | https://historytogo.utah.gov/ute-indians/ ; https://wikipedia.com/wiki/Ute_Tribe（抜粋） | 中 |
| Pawnee | Chaticks-si-Chaticks（「人の中の人」）とされる | 4 つのバンド：Chaui（Grand）、Kitkehahki（Republican）、Pitahauerat（Tappage）、Skidi（Wolf）。ただし Smithsonian の民族学局の文書は「4 つのバンド全体を指す自称はない」と書いており、異論がある | https://www.okhistory.org/publications/enc/entry.php?entry=PA022 ; https://repository.si.edu/server/api/core/bitstreams/6a628b79-3ea1-469b-ae6c-5a11f9e6e5dc/content（抜粋） | 中（自称は 低-中） |
| Bannock | 不明（この調査では未確認） | 1867 年には Fort Bridger の年金の配布に来ていた（§2） | — | — |

**使わない言葉:** 当時の記録には Fort Laramie 近くに住んだ Lakota の人々を「Laramie loafers（なまけ者）」と呼ぶ例がある（https://www.nps.gov/parkhistory/online_books/fola/high_plains.pdf 抜粋、中）。侮蔑語なので、ゲームの表示には使わない。なお 1866 年に危険な使いを引き受けて Red Cloud を Fort Laramie に連れて来たのは、この人々だった（同）。

---

## 1. 法の枠組み（1865–1871）

### 1.1 1834 年の交易・交際法（Trade and Intercourse Act、1834-06-30、4 Stat. 729）

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| 免許が必要 | 「Indian country」で交易する、住む、品物を持ち込むには免許が要った | https://www.govinfo.gov/link/statute/4/729 ; https://teachinglegalhistory.unl.edu/s/oer/item/2300（抜粋） | 中-高 |
| 免許を出す人 | 地域のインディアン監督官（superintendent）、インディアン代理人（agent）、副代理人（sub-agent）。出した・取り消した免許はインディアン局長官（Commissioner of Indian Affairs）に報告し、長官が認めるか認めないかを決めた | 同上 ; https://collections.lib.utah.edu/details?id=371506（抜粋） | 中 |
| 免許の期間 | Mississippi 川の東の部族は 2 年以内、西の部族は 3 年以内 | https://search.library.wisc.edu/digital/AEYQML7XLRVXUT8C/text/AHCEIUMAKIQ4LV87（抜粋） | 中 |
| 保証金（bond） | $5,000 以内。保証人 1 人以上。免許を出す人が保証人を認める | 同上（抜粋。文が途中で切れている） | 中 |
| 交易の場所 | 部族の土地の中では、監督官・代理人が決めて**免許に書き込んだ場所**でしか交易できない | 同上（抜粋） | 中 |
| 市民だけ | 免許は合衆国市民にしか出さない | https://search.library.wisc.edu/digital/AP2GGE5ZICFQ358H/text/AEAM3WACNKDVD48R（抜粋） | 中 |
| 拒否・取り消し | 監督官・代理人は人柄が悪い者の申請を断れた。規則を破れば免許を取り消し、保証金を没収できた | 同上 ; https://search.library.wisc.edu/digital/AEYQML7XLRVXUT8C/text/AHCEIUMAKIQ4LV87（抜粋） | 中 |
| 無免許の罰 | 品物の没収と罰金 $500。この $500 は 1874 年の改正法典（Revised Statutes）とその後の 25 U.S.C. §264 で確認できた。1834 年の原文での額は抜粋では確認できなかった | https://www.law.cornell.edu/uscode/text/25/264 ; https://www.govinfo.gov/link/statute/18/376（抜粋） | 中 |

### 1.2 「Indian country」とはどこか

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| 1834 年の定義 | Mississippi 川の西で、州（Missouri、Louisiana）と Arkansas 準州の外にあり、**先住民の土地の権利（Indian title）がまだ消えていない**ところ | https://law.resource.org/pub/us/case/reporter/F/0014/0014.f.0539.pdf ; https://teachinglegalhistory.unl.edu/s/oer/item/2300（抜粋） | 中 |
| 権利が消えたら | 部族が土地を手放すと、議会がさらに何かしなくても、その土地は Indian country でなくなる、とした判例がある | 同上（抜粋） | 中 |
| Colorado の例 | Colorado の Ute の保留地は 1834 年の「Indian country」の範囲に入らない、とした連邦の判例がある（年は抜粋に出てこない） | law.resource.org の連邦判例集（Federal Reporter）の検索抜粋。どの巻・どの判例かは特定できていない | 低 |
| 回廊の町に当てはめると | Omaha、Denver、Salt Lake City などの町は、土地の権利がすでに消えた（または消えたと扱われた）土地にあった、と推定する。そうなら町の中の普通の売り買いには**交易免許は要らなかった**。一方、保留地、条約で狩りの権利が残された土地、Fort Laramie 条約の「割譲していない土地」は Indian country に当たる可能性が高い（推定）。準州の成立が境界をどう変えたかは**不明** | 上の定義からの推定 | 推定 |

### 1.3 1866 年の変更：保証金を出せば誰でも交易できる

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| 法律 | 1866-07-26 承認の予算法の第 4 条（14 Stat. 280。章番号は 266 とする記述と 267 とする記述がある。267 は郵便路の法律とする抜粋があるので 266 が正しいとみられる） | https://www.govinfo.gov/link/statute/14/280 ; https://dheller.org/Timeline-files/US-Statutes/v14/c39/s1/pub/ch267-p280.pdf（抜粋） | 中-高 |
| 中身 | 「忠誠で（loyal）、品行のよい合衆国市民は、$5,000 以上 $10,000 以下の保証金を合衆国に出せば、どの部族とも交易できる」。保証金は**毎年更新**。交易・交際の法と規則を守ることが条件 | 同上 ; https://search.library.wisc.edu/digital/AP2GGE5ZICFQ358H/text/AEAM3WACNKDVD48R（抜粋） | 中-高 |
| 意味 | 代理人が商人を選ぶ仕組みから、条件を満たせば誰でも交易できる仕組みに近づいた。ただし「代理人は断れなかった」かどうかは**確認できなかった** | 同上 ; Gonzalez, "Regulation of Indian Traders: A Historical Perspective", *American Indian Law Review*（1977）。https://core.ac.uk/download/322511566.pdf（題名だけ確認、本文は未読） | 中（意味づけは 推定） |
| 1876 年に戻った | 1876-08-15 の法律で、インディアン局長官だけが商人を任命し、売る品と値段も決められるようになった（期間外） | https://search.library.wisc.edu/digital/AYPYZ7T5SW2ICO8D/text/AXWI7R3AMYZUAM87 ; https://www.govinfo.gov/link/uscode/25/261（抜粋） | 中-高 |

### 1.4 酒（ウイスキーなど）

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| 1834 年 第 20 条 | Indian country で先住民に酒を売った者に $500 の罰 | https://search.library.wisc.edu/digital/AFZWVMJ2YAVFXJ8T/text/AEIS4ISU3HIJWT8A（抜粋） | 中 |
| 1862-02-13 の改正（12 Stat. 338–339） | 第 20 条を書き直した。**インディアン監督官か代理人の管轄下にある先住民**に酒（spirituous liquor、ワイン）を売ること・与えること、それに Indian country へ酒を持ち込むことを禁止。目的は禁止を「Indian country の中」に限らないようにすることだった、と連邦地裁の判決が述べている。先住民を証人にできるようにもした | https://www.govinfo.gov/content/pkg/STATUTE-12/pdf/STATUTE-12-Pg338-5.pdf ; https://law.resource.org/pub/us/case/reporter/F.Cas/0027.f.cas/0027.f.cas.1049.pdf（抜粋） | 中-高 |
| 1864-03-15 の改正（13 Stat. 29） | 第 20 条をもう一度改正。罰は「2 年以下の禁固と $300 以下の罰金」とする判例要約サイトがあるが、原文では確認できなかった | https://dheller.org/Timeline-files/US-Statutes/v13/c38/s1/pub/ch34-p29.pdf ; https://www.studicata.com/case-briefs/case/u-s-v-43-gallons-of-whiskey-etc（抜粋） | 法律の存在 中-高 / 罰の額 低-中 |
| 最高裁 | 1876 年の *United States v. Forty-Three Gallons of Whiskey*（93 U.S. 188）は、この禁止を議会の通商規制の権限の内と認めた | https://supreme.justia.com/cases/federal/us/93/188 ; https://www.govinfo.gov/content/pkg/USREPORTS-93/pdf/USREPORTS-93-188.pdf（抜粋） | 中-高 |
| 実際の害 | Whetstone 代理所（Missouri 川）では、ウイスキーの取引から身を守るために、Spotted Tail と 300 ロッジを超える Sicangu（Brulé）が White River へ移る許可を得ていた（1870-11-18 以前）。Spotted Tail は川の船の行き来から離れた場所への移転を求めた | https://search.library.wisc.edu/digital/AGUE2MXEEDR2LD8B/text/ATRNBP3BBMXA478T ; https://history.sd.gov/archives/forms/indian%20archives/Indian%20Archives%20Project/rosebud.pdf（抜粋） | 中-高 |
| 実際の害（年 不明） | 「Missouri 川を上る船で、荷の大きな部分がウイスキーでない船はほとんどない」「商人が先住民の家まで運んで毛皮と交換する。この地方の争いの多くはこの取引から生まれる」とする局の報告 | https://search.library.wisc.edu/digital/ASDQ2JVRPCCT2N8T/text/A2EQK2SFJYM5R38M ほか（抜粋。年と場所 不明） | 低-中 |
| 1860 年の Fort Laramie | robe と道具・毛布・コーヒー・砂糖・小麦粉・鉛・火薬を交換し、酒は**隠れて**取引された | https://www.wyohistory.org/encyclopedia/frontier-census-fort-laramie-1860（抜粋。前作と同じ） | 高 |

### 1.5 武器・弾薬

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| 軍の命令（1866） | 1866-07-31、Platte 管区（Department of the Platte、本部 Omaha）の Cooke 将軍が、商人が先住民に武器と弾薬を売ることを禁じた。1866-07-23 付けの Grant の手紙への Sherman の指示に基づく | https://freepages.rootsweb.com/~familyinformation/history/fpk/cooke.html（抜粋） | 中 |
| インディアン局は反対 | 1867-02-04 の局の手紙は、この命令を「賢くないだけでなく残酷」で、とても悪い結果を生むと書いた | https://freepages.rootsweb.com/~familyinformation/history/fpk/secintrpt.html（抜粋） | 中 |
| 狩りへの影響 | Fort Phil Kearny の調査で、訪ねて来た先住民は「冬の狩りのための銃と弾薬がまったく足りず」、命令を取り消してほしいと頼みに来た、と証言された | 同上 ; https://www.govinfo.gov/content/pkg/SERIALSET-01277_00_00-010-0015-0000/pdf/SERIALSET-01277_00_00-010-0015-0000.pdf（抜粋） | 中 |
| 一般の禁止法はなかった | 後の局長官の報告は「先住民一般に武器弾薬を売ることを禁じる法律はない」と書いた。局は免許を持つ商人を止められたが、外の者を罰する法がなかった（報告の年 不明） | https://search.library.wisc.edu/digital/AZMFYFNKNNMHHT8J/text/A32C6WQR5AONOB8F（抜粋） | 中 |
| 改正法典 §2136 | 未開・敵対の先住民が住む地域で、内務長官の規則に反して武器弾薬を売った商人は**交易の権利を失う**（罰金ではない）。もとになった法律の年は**不明** | https://www.govinfo.gov/link/statute/18/376 ; https://www.law.cornell.edu/uscode/text/25/265（抜粋） | 中（起源 不明） |
| 1876 年の決議・1876–77 年の大統領令 | 敵対する先住民の地域での金属薬莢などの販売を禁止（期間外） | https://www.presidency.ucsb.edu/documents/executive-order-324 ; https://presidency.ucsb.edu/node/203553（抜粋） | 中（期間外） |
| 狩りに銃が要った | 1860 年の Fort Laramie の交易品に鉛と火薬が入っている（§1.4） | 同上 | 高 |

**読み方（推定）:** 1866 年夏から、少なくとも Platte 管区では、商人が弾薬を売ることは軍の命令で止められていた。それがいつ解かれたかは**不明**。ゲームで武器・弾薬を普通の商品として扱うのは誤り。

### 1.6 軍の駐屯地の商人（sutler → post trader）

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| sutler の廃止 | 南北戦争中の苦情が多かったので、1866 年に駐屯地の sutler の制度を廃止した | https://core.ac.uk/download/215310888.pdf ; https://www.govinfo.gov/link/statute/14/332（抜粋） | 中 |
| post trader として復活 | 1867 年、厳しい条件つきで、商人が駐屯地に残ることを軍が再び認めた（「post trader」） | 同上 ; https://www.armyheritage.org/wp-content/uploads/ref-bibs/subjects/Exchange%20Service/Sutlers.pdf（抜粋） | 中 |
| 1870 年の法律 | 陸軍長官（Belknap）だけが西部の駐屯地の商人を選び、免許を出せるようになった。これが 1876 年の「post trader 汚職事件」につながった | https://Www.Wikipedia.org/wiki/Trader_post_scandal（抜粋） | 中 |
| 意味（推定） | 駐屯地の中では、1 人の任命された商人がほぼ独占した。行商人が駐屯地の中で兵士や先住民に売るのは難しかった（推定） | 上の行からの推定 | 推定 |

### 1.7 条約による立ち入りの制限

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| 1868 年 Fort Laramie 条約 第 2 条 | 保留地（Great Sioux Reservation）を決め、許された人以外が「通ったり、住みついたり、住んだり」することを禁じた。政府の役人・代理人・雇い人は例外 | https://www.archives.gov/milestone-documents/fort-laramie-treaty ; https://indianlaw.mt.gov/_docs/fed_state/treaties/15Stat635.pdf（抜粋。OCR が不完全） | 中 |
| 第 11 条（狩り） | North Platte 川の北の土地と、Smoky Hill 川の Republican Fork で、「バッファローが狩りに見合うだけの数いる限り」狩りをする権利を残した | https://research.lewisandclarktrust.org/treaty-location/mt-ne-sd-wy/feed/（抜粋） | 中-高 |
| 意味（推定） | 保留地の中へ行商人が入って交易するのは条約違反。交易は代理所の、免許を持つ商人を通すのが筋（推定） | 上からの推定 | 推定 |

### 1.8 まとめ：行商人は合法的に先住民と交易できたか（推定）

| 場面 | 1865–1871 年の状態 | 根拠 | 信頼度 |
|---|---|---|---|
| 町（Omaha、Denver、Salt Lake City など）で、先住民の客に普通の品を売る | 交易免許は要らなかった可能性が高い。**ただし酒は、代理人の管轄下の先住民にはどこでも違法**（1862 年から） | §1.2、§1.4 | 推定（酒の禁止は 中-高） |
| Indian country（保留地、割譲していない土地）で無免許で交易 | 違法。品物の没収と罰金 $500 | §1.1 | 中 |
| 1866-07-26 以降、保証金 $5,000–10,000 を出して交易 | 合法（毎年更新。法と規則を守る条件つき） | §1.3 | 中-高 |
| Great Sioux Reservation（1869 年に条約が発効）に入って交易 | 許可なしでは条約違反 | §1.7 | 中 |
| 駐屯地の中で売る | 任命された sutler / post trader が独占（推定） | §1.6 | 推定 |
| 武器・弾薬を売る | 1866-07-31 から Platte 管区では軍の命令で禁止。解除時期 不明 | §1.5 | 中 |

---

## 2. 交易が実際に行われた場所（1865–1871）

### 2.1 Lakota・北 Cheyenne・北 Arapaho（North Platte 川〜Missouri 川）

| 場所 | 年 | 内容 | 出典 | 信頼度 |
|---|---|---|---|---|
| Fort Laramie（sutler の店） | 1857–1871 | Seth Ward が sutler（最初は Guerrier と共同。1857-04-30 に任命）。1871 年に任期が終わり Kansas City へ移った（1872 年とする記述もある）。在任中に sutler の制度が post trader に変わった | https://www.nps.gov/places/post-trader-s-store-1849-and-complex.htm ; https://worddisk.com/wiki/Seth_E._Ward ; https://wyocomet.wyo.gov/repositories/2/resources/1457（抜粋） | 中-高 |
| Fort Laramie（後任） | 1871 年以降 | Ward の後任の名前と任命日は**不明**。1874 年の絵に「J. S. Collins の交易所、Fort Laramie」とあるだけ | https://oac.cdlib.org/ark:/13030/tf0z09p06g/?brand=oac4（抜粋） | 低 |
| Fort Laramie（robe の交易） | 1860 年代まで | Cheyenne と Lakota は年に何度か砦の外に野営して毛皮を交換した。robe が砦の主な商品だった | https://npshistory.com/publications/fola/shs-fur-trade.pdf ; https://www.wyohistory.org/encyclopedia/frontier-census-fort-laramie-1860（抜粋） | 中-高 |
| Upper Platte 代理所（Fort Laramie） | 1866 | 1866-09-20 付けの手紙が「Agency of the Upper Platte, Fort Laramie」から出ている。T. Patrick が 1866-09-18 に Vital Jarrot と交代した | https://search.library.wisc.edu/digital/AP2GGE5ZICFQ358H/text/A5SZT3VH2ZKBRS84（抜粋） | 中-高 |
| Fort Laramie の和平会議 | 1866-03-12〜 | Red Cloud と Oglala が 1866-03-12 に砦に来た。1866 年は討伐ではなく和平の試みの年だった | https://www.nps.gov/parkhistory/online_books/fola/high_plains.pdf（抜粋） | 中-高 |
| Platte Bridge の店 | 1865 | Jules Ecoffey（1855 年に Fort Laramie へ来たスイス系の商人。1860 年代初めは Bissonette と Lajeunesse の店員）が 1865 年に Platte Bridge で店を開いていた | https://wyohistory.org/essays/wagon-train-attack-story-frontier-survival（抜粋） | 中 |
| North Platte の和平会議 | 1867-09 | 和平委員会（Indian Peace Commission）が 1867-09-11 に Omaha へ戻り、すぐ UP の終点 North Platte へ行き、Oglala・Sicangu と一部の北 Cheyenne と会った。Spotted Tail が中心人物 | https://en.wikisource.org/wiki/Report_to_the_President_by_the_Indian_Peace_Commission,_January_7,_1868 ; https://en.wikipedia.com/wiki/Indian_Peace_Commission（抜粋） | 中-高 |
| Platte の南での狩り（年 不明） | 1868 年ごろ（推定） | Spotted Tail、Two Strikes、Swift Bear、Big Mouth の人々が、和平委員の許可で Platte の南でバッファローを狩っていた。監督官が North Platte 川の野営地を訪ねた | https://collections.lib.utah.edu/details?id=368694（抜粋。年 不明） | 低-中 |
| Whetstone 代理所 | 1868–1871 | 1868 年条約で最初にできた代理所。Dakota 準州の Missouri 川、Fort Randall の北の Whetstone Creek。DeWitt Clinton Poole が 1869–70 年の代理人 | https://history.sd.gov/archives/forms/indian%20archives/Indian%20Archives%20Project/rosebud.pdf ; https://digitalcommons.unl.edu/greatplainsquarterly/450 ; https://core.tdar.org/document/152439/whetstone-indian-agency-1868-1872（抜粋） | 中-高 |
| Whetstone の移転 | 1871 | ウイスキーの取引を避けて、White River の Big White Clay Creek の河口へ移った。1874 年に Nebraska の Beaver Creek へ移り「Spotted Tail Agency」と改名（1875-01-01）。1878 年に Rosebud Creek | https://search.library.wisc.edu/digital/AGUE2MXEEDR2LD8B/text/ATRNBP3BBMXA478T ; https://deanebarker.net/other/sd-history/0294/（抜粋） | 中-高 |
| Red Cloud 代理所（North Platte 川） | 1871（1870 とする NPS の記述もある）〜1873 | Fort Laramie の下流 25 mi（NPS 公園史）または 30 mi（NPS ハンドブック、Nebraska の資料）。いまの Nebraska–Wyoming 州境。多くの Oglala が「Fort Laramie で交易する習慣」をやめることに反対したので、この場所になった。1873 年に White River（いまの Crawford 近く）へ移り、1878 年までに Pine Ridge になった | https://www.nps.gov/parkhistory/online_books/fola/history/part1-11.htm ; https://www.nps.gov/parkhistory/online_books/hh/20/hh20n.htm ; https://en.wikipedia.org/wiki/Red_Cloud_Agency（抜粋） | 場所・移転 中-高 / 開設年 中 |
| Red Cloud 代理所の人と店 | 1871 | 1871-08-10 付けで代理代理人 R. L. Smith の報告。代理人は J. W. Wham。代理所の隣に交易の店が 2 軒建った（年は抜粋に出てこない） | https://search.library.wisc.edu/digital/AGUE2MXEEDR2LD8B/text/AYEO725DQYDUZ78H ; https://en.wikipedia.org/wiki/Red_Cloud_Agency（抜粋） | 中（店は 低-中） |
| 北 Arapaho | 1868–1870 | Black Bear と Medicine Man が 1868 年の条約交渉で自分たちの保留地を Wyoming に求めた。保留地は約束されたが場所は決まらなかった。1870-02 に Shoshone の土地にとどまる許可を得たが長続きしなかった | https://www.wyohistory.org/encyclopedia/arapaho-arrive-two-nations-one-reservation ; https://Www.wikipedia.org/wiki/Black_Bear_(chief)（抜粋） | 中（1870 年は 低-中） |

### 2.2 東 Shoshone（Newe）と Bannock（Green River〜Fort Bridger〜Salt Lake）

| 場所 | 年 | 内容 | 出典 | 信頼度 |
|---|---|---|---|---|
| Fort Bridger 代理所 | 1860 年代〜1871 | 代理人は Luther Mann Jr.。1863-07-02 の条約による年 $10,000 の年金を、普通は品物で送った。1871 年に正式に廃止され、Wind River へ移った | https://collections.lib.utah.edu/ark:/87278/s62n7xvq ; https://search.library.wisc.edu/digital/AP2GGE5ZICFQ358H/text/AEC63P5JDMMIGO8C ; https://npgallery.nps.gov/GetAsset/1de9576a-ba71-426e-95af-6cbc7bc707b3（抜粋） | 中-高 |
| 年金の配布（1866） | 1866 秋 | Mann は「品物は間に合い、量も十分で、皆が満足した」と報告。人々が来るのが遅かったので、ほぼ全員がそろうまで配らなかった。Washakie ら首長が受領書に署名（1866-10-08 送付） | 同上（抜粋） | 中-高 |
| 年金の配布（1867） | 1867 夏 | 50 を超える Bannock のロッジが配布に来た。Mann は Washakie に分けるよう頼んだが、Washakie は「大いなる父が自分たちに贈り物をくれなかった」と感じる Bannock と分けることを断った | 同上（抜粋） | 中-高 |
| 季節の移動と交易 | 1860 年代（年 不明。1864–68 年と推定） | 東の集団は秋・冬・春にバッファローを狩り、**夏に Fort Bridger と Salt Lake City に戻って robe や毛皮を交易した** | https://collections.lib.utah.edu/details?id=368559（抜粋） | 中（年 推定） |
| Fort Bridger の商人 | 1857/58/59–1881 | William A. Carter。sutler、のち post trader。Shoshone と Ute の友人として知られた。開始年は資料で違う（1857 年に陸軍と来た、1858 年から、1859 年から）。「W.A. Carter, Post Trader, Ft. Bridger」と刻んだ 25¢・50¢ の「Indian trade money」（交易用の札）が残る | https://oac.cdlib.org/findaid/ark:/13030/kt6779q9cg/ ; https://archiveswest.orbiscascade.org/ark:80444/xv168388 ; https://www.hmdb.org/m.asp?m=90724（抜粋） | 中-高（札の使用時期 不明） |
| Fort Bridger 条約 | 1868-07-03 | Wind River 保留地（約 320 万 acre とする資料と約 270 万 acre とする報告がある）と、Bannock 用の保留地の約束。Shoshone and Bannock 代理所を Wind River に置いた | https://www.wyohistory.org/encyclopedia/coming-wind-river-eastern-shoshone-treaties-1863-and-1868 ; https://easternshoshone.org/?p=1758（抜粋） | 中-高 |
| Wind River の駐屯地 | 1869–1871 | Camp Augur が 1869-06-28 にでき、1870 年に Camp Brown と改名、1871-06-26 から代理所の近くへ移した。1878-12-30 に Fort Washakie | https://www.legendsofamerica.com/camp-augur-wyoming/ ; https://fortwiki.com/Fort_Washakie（抜粋） | 中 |

### 2.3 Ute（Núuchi-u）（Denver と Utah）

| 場所 | 年 | 内容 | 出典 | 信頼度 |
|---|---|---|---|---|
| Middle Park 代理所（実際は主に Denver で運営） | 1862–1869 | Grand River、Uinta、Yampa の Ute のため。1868 年条約の後、1869 年に White River へ移り White River 代理所になった | https://encyclopediastg.exemplifi.io/article/middle-park-indian-agency-0 ; https://encyclopediastg.exemplifi.io/article/denver-special-indian-agency（抜粋） | 中 |
| Denver 特別代理所 | 1871–1874/75/76（終わりの年は資料で違う） | 長く Denver で交易してきた Ute のための代理所。**Denver で Ute はバッファローの皮と鹿皮を一番よい値で売り、商人からいろいろな品を買った**。年金の品もここで配った。閉じた後も Ute は冬を Denver 近くで過ごした | 同上 ; https://search.library.wisc.edu/digital/AGUE2MXEEDR2LD8B/text/AL2CTAPU7ERYJ58Y（抜粋。1871-10-01 付けの報告） | 中-高（終わりの年 低） |
| Ute 条約 | 1868-03-02（上院 1868-07-25、布告 1868-11-06） | 北の集団の代理所を White River（いまの Meeker 近く）に、南の集団の代理所を「Los Pinos」に置くと決めた。Los Pinos 代理所は実際には Los Pinos 川ではなく Cochetopa Creek の支流に置かれた | https://treaties.okstate.edu/treaties/treaty-with-the-ute-1868-0990 ; https://www.nps.gov/parkhistory/online_books/blm/cultresser/co/12/chap3.htm（抜粋） | 条約日 高 / 代理所の開設年 不明 |
| Uintah Valley 保留地（Utah） | 1861（大統領令）、1864（議会が確認） | 1865-06 の Spanish Fork 条約で、Utah の Ute は Uintah Valley 以外の土地を手放して 1 年以内に移ることになったが、議会は批准しなかった | https://www.uen.org/utah_history_encyclopedia/u/UINTAH-OURAY_INDIAN_RESERVATION.shtml ; https://issuu.com/utah10/docs/uhq_volume39_1971_number2/s/109630（抜粋） | 中 |
| Uintah の代理所 | 1865〜1868 | 1865 年に Daniels Canyon の上手に最初の代理所。1868 年春に Rock Creek、同年秋に Whiterocks へ移した（代理人 Pardon Dodds）。Whiterocks は Uinta-ats の指導者 Antero が勧めた場所で、**Ute の交易と狩りの道の中心**だった | 同上（抜粋） | 中 |
| Black Hawk 戦争（Utah） | 1865–1869（1872 までとする資料もある） | Uintah への移住に対する抵抗。Utah 中南部が主な舞台（回廊の外） | 同上（抜粋） | 中 |

### 2.4 Pawnee（Nebraska、回廊の東の端）

| 場所 | 年 | 内容 | 出典 | 信頼度 |
|---|---|---|---|---|
| Pawnee 代理所（Genoa） | 1859–1875 | Loup 川沿いの保留地（いまの Platte 郡・Nance 郡）。1875 年に Indian Territory へ移された | https://en.wikipedia.com/wiki/List_of_Indian_agencies_in_Nebraska ; https://en.wikipedia.org/wiki/Pawnee_Reservation（抜粋） | 中-高 |
| 代理所の商人 | 1866 秋〜1867 春 | ある人物が 1866 年秋に Pawnee 代理所の post trader に任命され、1867 年春までいた。Frank North もかつて保留地の交易所の店員だった | https://gateway.okhistory.org/ark:/67531/metadc2031557/m2/1/high_res_d/1987-v65-n02_a02.pdf（抜粋） ; 前作 §8 | 中 |
| 人口の減少 | 1861→1870 | 3,414 人 → 2,325 人。攻撃・飢え・まずい統治で保留地は弱った | https://history.nebraska.gov/marker-monday-pawnee/（抜粋） | 中-高 |
| 合衆国との関係 | 1864–1869 | Pawnee Scouts が UP の建設を守り（1867–68）、1869-07-11 の Summit Springs の戦いにも加わった | 前作 §8 ; https://en.wikipedia.org/wiki/Battle_of_Summit_Springs（抜粋） | 中-高 |

### 2.5 回廊の町ごとの記録（見つかったものだけ）

| 町 | 先住民との交易の記録 | 信頼度 |
|---|---|---|
| Omaha | **不明**（この調査では見つからなかった） | — |
| Fort Kearny | **不明**。Pawnee の代理所は東へ約 100 mi の Genoa（距離は 推定） | — |
| North Platte | 1867-09 の和平会議の場所（§2.1）。交易の記録は**不明** | 中-高（会議） |
| Julesburg / Fort Sedgwick | 1865 年の攻撃の場所（前作）。1865–71 年の交易の記録は**不明** | — |
| Denver | Ute の交易の中心（§2.3） | 中-高 |
| Central City | **不明** | — |
| Cheyenne、Laramie | **不明** | — |
| Fort Laramie | 1860 年代の robe 交易の中心。1868 年の後は、交易の場所を Fort Laramie から代理所へ移す圧力があった（§2.1） | 中-高 |
| Green River | 東 Shoshone の行動範囲の中（推定）。交易の記録は**不明** | 推定 |
| Fort Bridger | Shoshone の代理所と年金の配布、Carter の店（§2.2） | 中-高 |
| Salt Lake City | Shoshone が夏に robe・毛皮を交易しに来た（§2.2） | 中 |
| Ogden | **不明**（北西 Shoshone については調べきれなかった） | — |

---

## 3. 何が交換されたか

### 3.1 先住民の側から出たもの

| 品物 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| バッファローの robe（毛の付いた、なめした冬の皮） | 平原の交易の中心の品。なめすのは先住民の女性の仕事で、冬の間に処理した。1 束（pack）は 10 枚（最大 12 枚）で約 80 lb | https://www.nps.gov/articles/000/beol_business-of-bison.htm ; https://www.nps.gov/articles/000/beol_packing-hides-for-trade.htm（抜粋。前作 §2.6） | 高 |
| バッファローの皮・鹿皮 | Denver で Ute が売った | §2.3 | 中-高 |
| ビーバー、エルク、山羊（mountain sheep）の皮 | 東 Shoshone のある年の狩り：robe 約 800 枚、ビーバー約 500 枚、エルクと山羊の皮約 400 枚（年 不明、1860 年代） | https://search.library.wisc.edu/digital/ADDFCXWM3EJOLH8J/text/AAYVF3ZLCZWDUZ9D（抜粋） | 中（年 不明） |
| 交易の総額 | 東 Shoshone と Bannock・Shoshone の混成の集団は「約 $20,000（の品）を出す。buffalo robe は価値ある交易品」（年 不明） | Utah 監督区の報告（同シリーズ、抜粋） | 低-中 |
| 馬 | 1865–71 年の回廊で先住民が馬を売った記録は**見つからなかった** | — | 不明 |

### 3.2 先住民の側が求めたもの

| 品物 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| 道具、毛布、コーヒー、砂糖、小麦粉、鉛、火薬 | 1860 年の Fort Laramie で robe と交換された品 | https://www.wyohistory.org/encyclopedia/frontier-census-fort-laramie-1860（抜粋） | 高 |
| 砂糖、コーヒー、キャラコ（calico） | ある商人が「欲しがられた品」として挙げた（NPS の robe 交易の記事が引用。時代は 1830–40 年代が中心） | https://www.nps.gov/articles/000/beol_packing-hides-for-trade.htm（抜粋） | 中（期間の前） |
| 銃と弾薬 | 冬の狩りに必要だった（§1.5） | §1.5 | 中 |
| 「いろいろな品」 | Denver で Ute が商人から買った（品目の内訳は**不明**） | §2.3 | 中 |

### 3.3 政府の年金（annuity）の品（需要を変えた）

| 条約・年 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| 1868 年 Sioux 条約 第 10 条（衣類） | 14 歳を超える男子：上着、ズボン、フランネルのシャツ、帽子、手編みの靴下 1 足からなる毛織りの服 1 そろい。女子：フランネルのシャツ（またはスカート。転写で違う）かその布、毛の靴下 1 足、キャラコ 12 yd、綿布（cotton domestics）12 yd。子どもには服を作るためのフランネルと綿の布 | https://teachingamericanhistory.org/document/fort-laramie-treaty/（抜粋） | 中-高 |
| 1868 年 Sioux 条約（食料） | 「4 歳を超える者 1 人に 1 日あたり肉 1 lb と小麦粉 1 lb」（1891 年の新聞の書評による説明。条約本文では未確認） | https://sheridanwyoming.com/?p=33616（抜粋） | 低-中 |
| 1868 年 Sioux 条約（現金相当の品） | 1 人あたりの年額と年数は**未確認**（検索で本文の該当箇所が取れなかった） | — | 不明 |
| 1868-05-10 北 Cheyenne・北 Arapaho 条約 | 移動して狩りをする者 1 人に年 $10、農業をする者 1 人に年 $20、10 年間（品物の購入用） | https://treaties.okstate.edu/treaties/treaty-with-the-northern-cheyenne-and-northern-arapaho-1868.-(1012)（抜粋） | 中-高 |
| 1863 年 Fort Bridger 条約（東 Shoshone） | 年 $10,000。普通は品物で送った | §2.2 | 中 |
| 1867-10-28 Medicine Lodge 条約（南 Cheyenne・南 Arapaho） | 食料と衣類の手当を約束。1 年以内に支払いが止められた | https://www.okhistory.org/publications/enc/entry.php?entry=ME005 ; https://Www.Wikipedia.org/wiki/Medicine_Lodge_Treaty（抜粋） | 中 |
| 品質と不正 | 1869-04-10 に Board of Indian Commissioners ができた。1870 年の予算法で、局長官は購入でこの委員会に相談することになったが、実際に相談したのは乾物・毛布などだけだった。1870-12-07 に William Welsh が局長官の不正を告発 | https://EN.wikipedia.com/wiki/Indian_Commissioner ; https://www.govinfo.gov/content/pkg/SERIALSET-02027_00_00-060-0079-0000/pdf/SERIALSET-02027_00_00-060-0079-0000.pdf（抜粋） | 中 |
| 牛肉の契約（年は 1870 年前後と推定） | Bosler の契約で、10-15 までに届けるはずの牛が 11-14 に届いたものがあり、2,000〜3,000 頭は質がずっと悪かった | 同上（抜粋） | 中（年 推定） |

**読み方（推定）:** 1868–69 年の条約の後、保留地の近くでは布・衣類・毛布・小麦粉・肉が年金で配られた。年金が届く場所と時期には、行商人がこれらの品を売っても需要は小さかったと考えられる。逆に、配布が遅れた・質が悪かった年や、年金の対象でない人々（1867 年の Bannock のような例）には需要が残った（推定）。

### 3.4 値段と交換比率

**1865–1871 年の回廊での robe の値段、または「robe 1 枚 = 品物いくつ」という比率は見つからなかった（不明）。** 下は期間の前後の値で、参考にしかならない。

| 項目 | 値 | 時期 | 出典 | 信頼度 |
|---|---|---|---|---|
| 東海岸の robe の値段（American Fur Co.） | $4.00–4.75 / 枚 | 1835–39 | https://www.nps.gov/articles/000/beol_business-of-bison.htm（前作） | 中 |
| Bent, St. Vrain & Co. への支払い | $2.70 / 枚 | 1842 | 同上 | 中 |
| ある会社の仕入れ | 品物で約 25¢ / 枚 | 1830–40 年代 | https://www.nps.gov/articles/000/beol_packing-hides-for-trade.htm（抜粋） | 中 |
| 商人のもうけ | 交換 1 回あたり 200〜2000%（William Gordon）。ただし品物の原価と robe の売値を比べただけで、事業全体の費用は入っていない、と NPS は注意している | 同上（抜粋） | 中 |
| 1850 年代 | robe 約 $3.00。1854 年、品物で払った robe の原価は現金で約 $1.35。St. Louis の卸値は 1851 年ごろ $2.00 以上 | Mattison, "The Upper Missouri Fur Trade", *Nebraska History* 42:1（1961）。https://npshistory.com/handbooks/cooperating_associations/fous/nh-v42n1-1961.pdf（抜粋） | 中 |
| Durfee & Peck（Missouri 川上流） | 年 25,000〜30,000 枚を扱い、平均約 $8.00 / 枚。年は 1868 年前後と推定（同じページに 1868-05 の Leavenworth の新聞の引用がある）。仕入れ値か売値かは**不明** | https://www.novanumismatics.com/durfee-pecks-indian-trader-tokens-of-forts-union-buford-dakota-territory/4/（抜粋） | 低 |
| 交易用の札（token） | Fort Bridger の Carter は 25¢・50¢ の札を使った。Missouri 川の Durfee & Peck も札を出した | §2.2 ; 同上 | 中（使い方の詳細 不明） |

**読み方（推定）:** 1850 年代の約 $3 と、1868 年前後とみられる「平均 $8」の間には、南北戦争中の物価上昇（グリーンバック）が入っている。ゲームで 1865–71 年の robe の値段が要るなら、前作の推定（$3–6 に戦時の上昇を足す）と同じく、**出典のない推定**として扱うこと。

---

## 4. 交易の可否と場所を変えた条約と出来事

| 日付 | 出来事 | 交易への影響 | 出典 | 信頼度 |
|---|---|---|---|---|
| 1865 年（通年） | Sand Creek（1864-11）への報復の戦い。Julesburg、Platte Bridge など（前作 §7） | Platte 路の交易は危険で、断続的に止まった（推定） | 前作 `up-corridor-1865-1870.md` §7.1 | 中 |
| 1865-06 | Spanish Fork 条約（Utah の Ute。批准されず） | Uintah への移住の圧力。Black Hawk 戦争（1865–69/72） | §2.3 | 中 |
| 1866-03-12〜 | Red Cloud が Fort Laramie に来て和平交渉 | Fort Laramie での交易と交渉が続いた | §2.1 | 中-高 |
| 1866 年 | Bozeman 路をめぐる Red Cloud の戦争が始まる | Powder River の地方は戦場（回廊の北） | 前作 §7.1 | 高 |
| 1866-07-26 | 保証金を出せば誰でも交易できる法律 | 交易への参入が開かれた | §1.3 | 中-高 |
| 1866-07-31 | Platte 管区で商人の武器・弾薬の販売を禁止 | 狩りに必要な弾薬が手に入らなくなった | §1.5 | 中 |
| 1866（年内）/ 1867 | sutler の廃止、post trader として復活 | 駐屯地の商人の制度が変わった | §1.6 | 中 |
| 1867-09 | North Platte の和平会議 | — | §2.1 | 中-高 |
| 1867-10-28 | Medicine Lodge 条約（南 Cheyenne・南 Arapaho） | 南の人々は Arkansas 川と Cimarron 川の間の保留地へ（1869 年に正式に設置）。回廊の南の端（Denver の東）から人が減っていく（推定） | §3.3 | 中-高 |
| 1868-03-02 | Ute 条約 | White River と Los Pinos に代理所 | §2.3 | 高 |
| 1868-04-29〜11-06 | Fort Laramie 条約（Red Cloud は 1868-11-06 に署名。上院批准 1869-02-16、布告 1869-02-24） | Great Sioux Reservation への立ち入り制限、年金、狩りの権利、交易の場所を代理所へ | §1.7、§3.3 | 高 |
| 1868-05-10 | 北 Cheyenne・北 Arapaho 条約 | 年金 $10/$20、10 年 | §3.3 | 中-高 |
| 1868-07-03 | Fort Bridger 条約（東 Shoshone・Bannock） | Wind River 保留地 | §2.2 | 高 |
| 1868 | Whetstone 代理所（Missouri 川） | Lakota の交易・配布の場所が Missouri 川へ | §2.1 | 中-高 |
| 1869-04-10 | Board of Indian Commissioners（Grant の「平和政策」） | 年金の品の購入の監督 | §3.3 | 中 |
| 1869-07-11 | Summit Springs の戦い（いまの Sterling, Colorado 近く） | Tall Bull の Dog Soldiers が分裂し、一部は北 Cheyenne、一部は南 Cheyenne に合流 | https://en.wikipedia.org/wiki/Battle_of_Summit_Springs ; https://plainshumanities.unl.edu/encyclopedia/doc/egp.war.047.html（抜粋） | 中-高 |
| 1869 | Middle Park 代理所が White River へ | Denver での Ute の交易の公式の窓口がいったんなくなる | §2.3 | 中 |
| 1870 | Red Cloud が Washington を訪問（Spotted Tail らも） | 代理所の場所の交渉 | https://teachingamericanhistory.org/document/the-visit-of-red-cloud-to-washington-d-c/（抜粋） | 中-高 |
| 1870 | 陸軍長官が post trader を任命する法律 | 駐屯地の商人の独占 | §1.6 | 中 |
| 1871 | Red Cloud 代理所（North Platte 川）。Whetstone が White River へ。Shoshone の代理所が Wind River へ。Denver 特別代理所（Ute） | 交易の場所が大きく動いた年 | §2 | 中-高 |
| 1871–72 年冬 | 英国のなめし業者が Leavenworth の皮商人に 500 枚の注文。バッファローの皮が機械のベルトなどの革になることがわかった | 皮（hide）狩りが始まり、robe の交易とは別の大量の市場が生まれた | https://www.historynet.com/?p=13734245 ; https://www.blackpowdercartridge.com/hide-hunting-tidbits（抜粋） | 中 |

---

## 5. robe の市場と鉄道

| 項目 | 内容 | 出典 | 信頼度 |
|---|---|---|---|
| 量（期間の前） | St. Louis の 2 社で年 98,000 枚（1840–50 年代）。1860 年の季節に 80,000 枚。Missouri 地方から年 40,000〜100,000 枚（1860–70 年代） | 前作 `up-corridor-1865-1870.md` §6 | 中 / 低-中 |
| 運び方（鉄道の前） | Bent's Fort では冬に集めた robe を春に荷車で東へ送った。Missouri 川では蒸気船で St. Louis へ | 前作 §2.6 | 中 |
| UP の貨物 | 1869-05-15 から Omaha–Sacramento の直通貨物が始まった。東行きの貨物列車は約 4 日 6 時間（1871 年ごろの案内書とみられる） | https://utahrails.net/pass/pass-early-1869-1870.php ; https://cdrhsites.unl.edu/westward_through_nebraska/CG1871w.4.html（抜粋。どちらの記述かは特定できていない） | 中-低 |
| UP で robe が運ばれた記録 | **見つからなかった（不明）**。UP の 1870 年の年次報告（uphs.org）に品目別の貨物があるかもしれないが、開けなかった | — | 不明 |
| 皮狩りの規模（期間の直後） | 1871–1883 年に約 600 万枚の皮が輸出され、殺されたバッファローは約 900 万頭と推計（ただし牛の皮も混じる。「引用しないで」と書かれた暫定の論文） | Taylor, NBER Working Paper 12969。https://www.nber.org/system/files/working_papers/w12969/w12969.pdf（抜粋） | 低-中 |
| 絶滅の時期 | 平原のバッファローの絶滅は主に 1870〜1885 年 | https://history.nebraska.gov/wp-content/uploads/2021/03/doc_1730am-B1F6-Chapter-11.pdf（抜粋） | 中 |
| 回廊への当てはめ（推定） | 1869 年以降、Fort Laramie や North Platte 川の代理所の robe は、荷車で UP の駅（Cheyenne など）へ出し、鉄道で Omaha・Chicago へ送るのが自然な経路になった、と推定する。実際にそうした記録は見つかっていない。また 1871 年までの大量の皮狩りは主に Kansas の鉄道沿いで始まった（UP 沿いの記録は**不明**） | 上からの推定 | 推定 |

---

## 6. ゲーム設計で間違えてはいけないこと

1. **酒を交易品にしない。** 1862 年からは、代理人の管轄下の先住民に酒を売ることは**場所を問わず**違法だった（§1.4）。当時の記録でも酒は「隠れて」取引され、害が大きかった。Spotted Tail は酒の取引を避けるために代理所の移転を求めた（§1.4）。酒を売ってもうける選択肢を入れると、史実の上でも表現の上でも誤る。
2. **無免許の行商人が保留地・Indian country で自由に交易できるようにしない。** 1834 年法では品物の没収と罰金 $500（§1.1）。1866-07-26 以降も、保証金 $5,000–10,000 と毎年の更新が必要だった（§1.3）。1869 年以降の Great Sioux Reservation には許可なしに入れない（§1.7）。ゲームで扱うなら「保証金・免許」と「町の中での売り買い」を分けること。
3. **武器・弾薬を普通の商品にしない。** 1866-07-31 から Platte 管区では軍の命令で商人の販売が禁じられた（§1.5）。一方で、銃と弾薬は狩りに欠かせなかった（§1.5）。どちらの面も単純化しないこと。
4. **先住民を「襲撃してくる敵」だけにしない。** 1865–68 年の戦いは Sand Creek への報復と土地をめぐる戦争だった（前作 §8）。同じ時期に Fort Laramie では交易と和平交渉が続き、東 Shoshone と Pawnee は合衆国と戦っていなかった（§2）。
5. **ひとまとめにしない。** Lakota、Cheyenne、Arapaho、Shoshone、Ute、Pawnee は別々の民族で、互いに敵対することもあった（Pawnee と Lakota など。前作 §8）。同じ Lakota でも Oglala と Sicangu は別の代理所を求めた（§2.1）。品物の好み、行動の季節、交易の場所も違う。
6. **本人たちの名前を使う。** §0 を参照。「Laramie loafers」のような当時の侮蔑語は使わない。
7. **robe は女性の労働の産物。** robe をなめすのは女性の仕事で、冬にしかできなかった（§3.1）。robe が無限に出てくる資源のように扱わない。
8. **年金の配布は「贈り物」ではない。** 年金は土地を手放す代わりに条約で約束された支払いで、遅れや不正が多かった（§3.3）。慈善のように描かない。
9. **交換比率をでっち上げない。** 「robe 1 枚 = 砂糖カップ何杯」のような比率は、1865–71 年の回廊について見つからなかった（§3.4）。使うなら推定と明記する。
10. **年ごとに状況が違う。** 1865 年（戦い）、1866–67 年（Fort Laramie の和平、Red Cloud の戦争、弾薬の禁止）、1868–69 年（条約、保留地）、1871 年（代理所の移動）で、交易の場所と可否が大きく変わった（§4）。ひとつの固定ルールにしない。
11. **特定の実在の部族のふりをした「本物らしい」記録・図柄を作らない。** 実在の部族の象徴や聖なるもの（Black Hills など）を商品やアイコンにしない（推定。表現上の注意）。

---

## 7. まとめの表

| 場所 | 年 | 民族 | 先住民 → 商人 | 商人・政府 → 先住民 | 法の状態 | 信頼度 |
|---|---|---|---|---|---|---|
| Fort Laramie（sutler・砦の外の野営） | 1865–1868 が中心（Ward は 1871 まで） | Lakota（Oglala・Sicangu）、Cheyenne、Arapaho | robe、毛皮 | 道具、毛布、コーヒー、砂糖、小麦粉、鉛、火薬（1860 の例）。酒は隠れて | 駐屯地の sutler（1867 から post trader、1870 から陸軍長官が任命）。1866-07-31 から弾薬の販売禁止 | 中-高 |
| Upper Platte 代理所（Fort Laramie） | 1866 | Lakota ほか | — | 年金（内訳 不明） | インディアン局の代理所 | 中-高 |
| North Platte（町） | 1867-09 会議 | Oglala、Sicangu、北 Cheyenne | 不明 | 不明 | 不明 | 会議 中-高 / 交易 不明 |
| Whetstone 代理所（Missouri 川） | 1868–1871（のち White River、1874 Beaver Creek） | Sicangu（Spotted Tail） | 不明 | 年金。違法なウイスキーが多かった | Great Sioux Reservation、免許の商人 | 中-高 |
| Red Cloud 代理所（North Platte 川） | 1871（または 1870）–1873 | Oglala、一部の Cheyenne・Arapaho | 不明 | 年金。隣に店 2 軒 | 代理所、免許の商人 | 中 |
| Fort Bridger | 1865–1871（代理所）、Carter は 1881 まで | 東 Shoshone、Bannock | robe、毛皮、皮（ビーバー・エルク・山羊） | 年金（年 $10,000 相当の品）、Carter の店の品（25¢・50¢ の札） | 代理所、post trader | 中-高 |
| Salt Lake City | 夏（1860 年代） | 東 Shoshone、Ute | robe、毛皮 | 不明 | 町の中（免許 不要と推定） | 中（法は 推定） |
| Denver | 1860 年代〜1874/76 | Ute（Grand River、Yampa、Uinta ほか） | バッファローの皮、鹿皮 | いろいろな品（内訳 不明）、年金（1871 から特別代理所） | 町の中（免許 不要と推定）。年金は代理所 | 中-高（法は 推定） |
| White River、Los Pinos 代理所（Colorado） | 1868 条約〜 | Ute | 不明 | 年金 | 保留地 | 中（開設年 不明） |
| Uintah（Whiterocks） | 1865〜（1868 Whiterocks） | Utah の Ute | 不明（Ute の交易路の中心とされる） | 年金 | 保留地 | 中 |
| Pawnee 代理所（Genoa） | 1859–1875 | Pawnee | 不明 | 代理所の店（1866–67 に post trader） | 保留地、代理所の商人 | 中 |
| Wind River（Shoshone and Bannock 代理所） | 1871〜 | 東 Shoshone | 不明 | 年金 | 保留地 | 中 |
| Omaha、Fort Kearny、Julesburg、Central City、Cheyenne、Laramie、Green River、Ogden | 1865–1871 | — | 記録なし | 記録なし | — | 不明 |

---

## 8. 見つからなかったもの

1. **1865–1871 年の回廊での robe の値段**と、「robe 1 枚 = 品物いくつ」という交換比率。Fort Laramie の Ward の帳簿（Wyoming State Archives の Fort Laramie Collection）、Carter の帳簿（American Heritage Center、Wyoming State Archives）、Rocky Mountain News・Deseret News の市況欄が次に見るべき資料。
2. **UP で robe・皮が東へ運ばれた量と時期。** UP の 1869–71 年の年次報告（uphs.org）、Omaha・Cheyenne の新聞。
3. **1868 年 Sioux 条約 第 10 条の金額と年数**（1 人あたりの年額、食料の配給の年数）。Avalon Project、Kappler 第 2 巻、15 Stat. 635 で確かめる必要がある。**同じく Fort Bridger 条約の年金の条文。**
4. **Platte 管区の武器・弾薬の禁止がいつ解かれたか**、改正法典 §2136 のもとになった法律の年。
5. **1834 年法での「Indian country」の境界が、Nebraska・Colorado・Dakota・Utah の準州の成立でどう変わったか。** 町の中の売り買いに免許が要らなかったという点は推定のまま。
6. **Ward の後の Fort Laramie の post trader の名前と任命日**（1871–72 年）。Red Cloud 代理所の店 2 軒の商人の名前と開業年。
7. **Red Cloud 代理所の開設が 1870 年か 1871 年か**（NPS の 2 つのページで違う）。
8. **Omaha 族・Otoe 族・Winnebago 族と Omaha の町との交易**、Ogden・Corinne 近くの北西 Shoshone との交易、Cheyenne と Laramie の町に先住民が交易に来た記録。今回は検索の上限で調べられなかった。
9. **馬の売り買い**（先住民から商人へ、またはその逆）の 1865–71 年の記録。
10. **Shoshone の「robe 800 枚・ビーバー 500 枚」の報告の年**と、「約 $20,000」の報告の年。インディアン局長官の年次報告（Wisconsin 大学のデジタル版）で確認できる。
11. **1866 年法（保証金で誰でも交易）が実際にどう運用されたか**（代理人が断れたか、行商人のような移動する商人に適用されたか）。Gonzalez（1977）と Prucha, *The Great Father* の該当章。
12. **robe をなめす女性の労働の量**（1 枚に何日かかったか）。今回は検索の上限で調べられなかった。
